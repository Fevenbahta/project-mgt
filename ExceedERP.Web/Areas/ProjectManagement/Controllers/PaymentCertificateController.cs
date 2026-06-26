using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using System.Collections.Generic;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using ExceedERP.Core.Domain.ProjectManagement;
using ExceedERP.DataAccess.Context;

namespace ExceedERP.Web.Areas.ProjectManagement.Controllers
{
    public class PaymentCertificateController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();

        public ActionResult Index(int id = 0)
        {
            ViewData["Projects"] = db.ProjectInfos.ToList();
            ViewData["ProjectId"] = id;
            return View();
        }

        // ── Read Action (Aligned to projectInfoId) ───────────────────────────
        public ActionResult PaymentCertificate_Read([DataSourceRequest] DataSourceRequest request, int projectInfoId = 0)
        {
            try
            {
                var query = db.PaymentCertificates.AsNoTracking().AsQueryable();

                if (projectInfoId > 0)
                {
                    query = query.Where(p => p.ProjectInfoId == projectInfoId);
                }

                var dataList = query.Include(p => p.MeasurementBook)
                                    .Include(p => p.WbsElement)
                                    .ToList();

                var result = dataList.Select(p => new PaymentCertificateViewModel
                {
                    PaymentCertificateId = p.PaymentCertificateId,
                    ProjectInfoId = p.ProjectInfoId,
                    MeasurementBookId = p.MeasurementBookId,
                    MbDisplay = p.MeasurementBook?.MbNumber ?? "",
                    WbsElementId = p.WbsElementId,
                    WbsDisplay = p.WbsElement != null ? $"{p.WbsElement.WbsCode} – {p.WbsElement.WbsName}" : "",
                    CertificateNo = p.CertificateNo,
                    CertificateDate = p.CertificateDate,
                    GrossWorkDoneAmount = p.GrossWorkDoneAmount,
                    RetentionAmount = p.RetentionAmount,
                    PreviousPaymentsAmount = p.PreviousPaymentsAmount,
                    NetPayableAmount = p.NetPayableAmount,
                    ContractRateReference = p.ContractRateReference,
                    Remarks = p.Remarks,
                    Status = p.Status,
                    PreparedBy = p.PreparedBy,
                    ApprovedBy = p.ApprovedBy,
                    ApprovedDate = p.ApprovedDate
                }).OrderByDescending(p => p.CertificateDate).ToList();

                return Json(result.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"PC Read Error: {ex.Message}");
                return Json(new DataSourceResult { Total = 0, Data = new List<PaymentCertificateViewModel>() }, JsonRequestBehavior.AllowGet);
            }
        }

        // ── Create Action ─────────────────────────────────────────────────────
        [HttpPost]
        public ActionResult PaymentCertificate_Create([DataSourceRequest] DataSourceRequest request, PaymentCertificateViewModel model, int projectInfoId = 0)
        {
            if (model == null)
            {
                ModelState.AddModelError("", "Certificate data is required.");
                return Json(new[] { new PaymentCertificateViewModel() }.ToDataSourceResult(request, ModelState));
            }

            if (projectInfoId > 0) model.ProjectInfoId = projectInfoId;
            else if (model.ProjectInfoId <= 0)
            {
                ModelState.AddModelError("", "Please select a project.");
                return Json(new[] { model }.ToDataSourceResult(request, ModelState));
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var item = new PaymentCertificate
                    {
                        ProjectInfoId = model.ProjectInfoId,
                        MeasurementBookId = model.MeasurementBookId,
                        WbsElementId = model.WbsElementId,
                        CertificateDate = model.CertificateDate,
                        GrossWorkDoneAmount = model.GrossWorkDoneAmount,
                        RetentionAmount = model.RetentionAmount,
                        PreviousPaymentsAmount = model.PreviousPaymentsAmount,
                        ContractRateReference = model.ContractRateReference,
                        Remarks = model.Remarks,
                        NetPayableAmount = model.GrossWorkDoneAmount - model.RetentionAmount - model.PreviousPaymentsAmount,
                        CertificateNo = string.IsNullOrEmpty(model.CertificateNo) ? GenerateCertificateNumber() : model.CertificateNo,
                        PreparedBy = User.Identity.Name ?? "System",
                        Status = PaymentCertificateStatus.Draft,
                        DateCreated = DateTime.Now,
                        LastModified = DateTime.Now,
                        CreatedBy = User.Identity.Name ?? "System",
                        ModifiedBy = User.Identity.Name ?? "System"
                    };

                    db.PaymentCertificates.Add(item);
                    db.SaveChanges();

                    model.PaymentCertificateId = item.PaymentCertificateId;
                    model.CertificateNo = item.CertificateNo;
                    model.NetPayableAmount = item.NetPayableAmount;
                    model.Status = item.Status;
                    model.PreparedBy = item.PreparedBy;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            return Json(new[] { model }.ToDataSourceResult(request, ModelState));
        }

        // ── Update Action ─────────────────────────────────────────────────────
        [HttpPost]
        public ActionResult PaymentCertificate_Update([DataSourceRequest] DataSourceRequest request, PaymentCertificateViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var existing = db.PaymentCertificates.Find(model.PaymentCertificateId);
                    if (existing == null)
                        return Json(new[] { model }.ToDataSourceResult(request, ModelState));

                    existing.CertificateDate = model.CertificateDate;
                    existing.MeasurementBookId = model.MeasurementBookId;
                    existing.WbsElementId = model.WbsElementId;
                    existing.GrossWorkDoneAmount = model.GrossWorkDoneAmount;
                    existing.RetentionAmount = model.RetentionAmount;
                    existing.PreviousPaymentsAmount = model.PreviousPaymentsAmount;
                    existing.ContractRateReference = model.ContractRateReference;
                    existing.Remarks = model.Remarks;

                    existing.NetPayableAmount = model.GrossWorkDoneAmount - model.RetentionAmount - model.PreviousPaymentsAmount;
                    existing.LastModified = DateTime.Now;
                    existing.ModifiedBy = User.Identity.Name ?? "System";

                    db.SaveChanges();

                    model.NetPayableAmount = existing.NetPayableAmount;
                    model.CertificateNo = existing.CertificateNo;
                    model.Status = existing.Status;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            return Json(new[] { model }.ToDataSourceResult(request, ModelState));
        }

        // ── Delete Action ─────────────────────────────────────────────────────
        [HttpPost]
        public ActionResult PaymentCertificate_Delete([DataSourceRequest] DataSourceRequest request, PaymentCertificateViewModel model)
        {
            try
            {
                var entity = db.PaymentCertificates.Find(model.PaymentCertificateId);
                if (entity != null)
                {
                    db.PaymentCertificateChecklistItems
                      .RemoveRange(db.PaymentCertificateChecklistItems
                                   .Where(c => c.PaymentCertificateId == model.PaymentCertificateId));
                    db.PaymentCertificates.Remove(entity);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
            return Json(new[] { model }.ToDataSourceResult(request, ModelState));
        }

        // ── Checklist Actions ─────────────────────────────────────────────────
        public ActionResult Checklist_Read([DataSourceRequest] DataSourceRequest request, int id)
        {
            var items = db.PaymentCertificateChecklistItems.Where(c => c.PaymentCertificateId == id);
            return Json(items.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Checklist_Create([DataSourceRequest] DataSourceRequest request, PaymentCertificateChecklistItem item, int id)
        {
            if (ModelState.IsValid)
            {
                item.PaymentCertificateId = id;
                db.PaymentCertificateChecklistItems.Add(item);
                db.SaveChanges();
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        [HttpPost]
        public ActionResult Checklist_Update([DataSourceRequest] DataSourceRequest request, PaymentCertificateChecklistItem item)
        {
            if (ModelState.IsValid)
            {
                var existing = db.PaymentCertificateChecklistItems.Find(item.PaymentCertificateChecklistItemId);
                if (existing != null)
                {
                    existing.ChecklistItem = item.ChecklistItem;
                    existing.Notes = item.Notes;
                    existing.IsVerified = item.IsVerified;
                    if (item.IsVerified && string.IsNullOrEmpty(existing.VerifiedBy))
                        existing.VerifiedBy = User.Identity.Name ?? "System";
                    db.SaveChanges();
                }
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        // ── Smart Approve Action (Handles UI errors safely) ───────────────────
        [HttpPost]
        public ActionResult Approve(int id)
        {
            var item = db.PaymentCertificates.Find(id);
            if (item == null)
            {
                return Json(new { success = false, message = "The payment certificate tracking record could not be found." });
            }

            bool allVerified = !db.PaymentCertificateChecklistItems.Any(c => c.PaymentCertificateId == id)
                               || db.PaymentCertificateChecklistItems
                                    .Where(c => c.PaymentCertificateId == id)
                                    .All(c => c.IsVerified);

            if (!allVerified)
                return Json(new { success = false, message = "All required checklist items must be verified prior to signing off approval." });

            item.Status = PaymentCertificateStatus.Approved;
            item.ApprovedBy = User.Identity.Name ?? "System";
            item.ApprovedDate = DateTime.Now;
            item.LastModified = DateTime.Now;
            item.ModifiedBy = User.Identity.Name ?? "System";
            db.SaveChanges();

            return Json(new { success = true });
        }

        private string GenerateCertificateNumber()
        {
            var year = DateTime.Now.Year;
            var count = db.PaymentCertificates.Count() + 1;
            return $"PC-{year}-{count:D4}";
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }

    public class PaymentCertificateViewModel
    {
        public int PaymentCertificateId { get; set; }
        public int ProjectInfoId { get; set; }
        public int? MeasurementBookId { get; set; }
        public string MbDisplay { get; set; }
        public int? WbsElementId { get; set; }
        public string WbsDisplay { get; set; }
        public string CertificateNo { get; set; }
        public DateTime CertificateDate { get; set; }
        public decimal GrossWorkDoneAmount { get; set; }
        public decimal RetentionAmount { get; set; }
        public decimal PreviousPaymentsAmount { get; set; }
        public decimal NetPayableAmount { get; set; }
        public string ContractRateReference { get; set; }
        public string Remarks { get; set; }
        public PaymentCertificateStatus Status { get; set; }
        public string PreparedBy { get; set; }
        public string ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
    }
}