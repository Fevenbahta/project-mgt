using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using ExceedERP.ApplicationServices.ProjectManagement.Execution;
using ExceedERP.Core.Domain.ProjectManagement;
using ExceedERP.DataAccess.Context;

namespace ExceedERP.Web.Areas.ProjectManagement.Controllers
{
    /// <summary>
    /// Single, WBS-driven execution screen. Replaces the former Work Plan / Actual Work /
    /// Progress Update / Measuring-Book data-entry screens. The user opens a WBS activity,
    /// enters today's completed quantity (+ remarks / attachment) and saves — percent
    /// complete, status and earned value are all derived, never typed.
    /// </summary>
    public class WbsExecutionController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();
        private readonly IWbsProgressService _progress = new WbsProgressService();

        public ActionResult Index(int id = 0)
        {
            ViewData["Projects"] = db.ProjectInfos.ToList();
            ViewData["SelectedProjectId"] = id;
            return View();
        }

        // ── WBS tree with derived progress (read-only, the "dashboard") ─────────
        public ActionResult WbsProgress_Read([DataSourceRequest] DataSourceRequest request, int id = 0)
        {
            try
            {
                if (id <= 0)
                    return Json(new DataSourceResult { Total = 0, Data = new List<WbsElement>() },
                                JsonRequestBehavior.AllowGet);

                var elements = _progress.GetProjectProgress(id);
                return Json(elements.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("WbsProgress Read Error: " + ex.Message);
                return Json(new DataSourceResult { Total = 0, Data = new List<WbsElement>() },
                            JsonRequestBehavior.AllowGet);
            }
        }

        // ── Progress entries (the only execution input) ────────────────────────
        public ActionResult WbsProgressEntry_Read([DataSourceRequest] DataSourceRequest request, int id = 0, int wbsElementId = 0)
        {
            try
            {
                var q = db.WbsProgressEntries.Include(p => p.WbsElement).AsQueryable();

                if (id > 0) q = q.Where(p => p.ProjectInfoId == id);
                if (wbsElementId > 0) q = q.Where(p => p.WbsElementId == wbsElementId);

                var result = q.Select(p => new WbsProgressEntryViewModel
                {
                    WbsProgressEntryId = p.WbsProgressEntryId,
                    ProjectInfoId      = p.ProjectInfoId,
                    WbsElementId       = p.WbsElementId,
                    WbsDisplay         = p.WbsElement == null ? "" :
                                         p.WbsElement.WbsCode + " – " + p.WbsElement.WbsName,
                    EntryDate          = p.EntryDate,
                    CompletedQuantity  = p.CompletedQuantity,
                    Unit               = p.Unit,
                    Rate               = p.Rate,
                    Amount             = p.Amount,
                    Remarks            = p.Remarks,
                    AttachmentPath     = p.AttachmentPath,
                    RecordedBy         = p.RecordedBy
                });

                return Json(result.OrderByDescending(p => p.EntryDate).ToDataSourceResult(request),
                            JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("WbsProgressEntry Read Error: " + ex.Message);
                return Json(new DataSourceResult { Total = 0, Data = new List<WbsProgressEntryViewModel>() },
                            JsonRequestBehavior.AllowGet);
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult WbsProgressEntry_Create([DataSourceRequest] DataSourceRequest request, WbsProgressEntry item, int id = 0)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var wbs = db.WbsElements.Find(item.WbsElementId);
                    if (wbs == null)
                    {
                        ModelState.AddModelError("WbsElementId", "Select a WBS activity.");
                        return Json(new[] { item }.ToDataSourceResult(request, ModelState));
                    }

                    item.ProjectInfoId = wbs.ProjectInfoId;
                    if (item.EntryDate == default(DateTime)) item.EntryDate = DateTime.Now;
                    FillDerivedFields(item, wbs);

                    item.RecordedBy = User.Identity.Name;
                    item.DateCreated = item.LastModified = DateTime.Now;
                    item.CreatedBy = item.ModifiedBy = User.Identity.Name;

                    db.WbsProgressEntries.Add(item);
                    db.SaveChanges();

                    SyncWbsStatus(item.WbsElementId);
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult WbsProgressEntry_Update([DataSourceRequest] DataSourceRequest request, WbsProgressEntry item)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var wbs = db.WbsElements.Find(item.WbsElementId);
                    if (wbs != null)
                    {
                        item.ProjectInfoId = wbs.ProjectInfoId;
                        FillDerivedFields(item, wbs);
                    }

                    item.LastModified = DateTime.Now;
                    item.ModifiedBy = User.Identity.Name;

                    db.WbsProgressEntries.Attach(item);
                    db.Entry(item).State = EntityState.Modified;
                    db.Entry(item).Property(p => p.DateCreated).IsModified = false;
                    db.Entry(item).Property(p => p.CreatedBy).IsModified = false;
                    db.Entry(item).Property(p => p.RecordedBy).IsModified = false;
                    db.SaveChanges();

                    SyncWbsStatus(item.WbsElementId);
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult WbsProgressEntry_Destroy([DataSourceRequest] DataSourceRequest request, WbsProgressEntry item)
        {
            try
            {
                var entity = db.WbsProgressEntries.Find(item.WbsProgressEntryId);
                if (entity != null)
                {
                    int wbsId = entity.WbsElementId;
                    db.WbsProgressEntries.Remove(entity);
                    db.SaveChanges();
                    SyncWbsStatus(wbsId);
                }
            }
            catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        // ── Attachment upload (Kendo Upload async-save) ─────────────────────────
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult UploadAttachment(IEnumerable<System.Web.HttpPostedFileBase> files)
        {
            string savedRelativePath = null;
            if (files != null)
            {
                foreach (var file in files)
                {
                    if (file == null || file.ContentLength == 0) continue;
                    string folder = Server.MapPath("~/Content/Uploads/ProjectManagement/Execution/");
                    if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                    var name = Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName);
                    file.SaveAs(Path.Combine(folder, name));
                    savedRelativePath = "/Content/Uploads/ProjectManagement/Execution/" + name;
                }
            }
            return Json(new { path = savedRelativePath });
        }

        // Computes Unit / Rate / Amount from the WBS estimate so nothing is keyed twice.
        private void FillDerivedFields(WbsProgressEntry item, WbsElement wbs)
        {
            if (item.Rate <= 0m) item.Rate = _progress.GetRate(item.WbsElementId);
            if (string.IsNullOrWhiteSpace(item.Unit))
            {
                var unit = db.WbsEstimates.Where(e => e.WbsElementId == item.WbsElementId)
                                          .Select(e => e.Unit).FirstOrDefault();
                item.Unit = unit ?? wbs.Unit;
            }
            item.Amount = item.CompletedQuantity * item.Rate;
        }

        // Auto status: keeps the stored WbsElement.Status in sync with execution progress.
        private void SyncWbsStatus(int wbsElementId)
        {
            var wbs = db.WbsElements.Find(wbsElementId);
            if (wbs == null) return;

            var pct = _progress.GetPercentComplete(wbsElementId);
            var status = _progress.GetStatus(pct);

            WbsElementStatus mapped;
            switch (status)
            {
                case ExecutionStatus.Completed: mapped = WbsElementStatus.Completed; break;
                case ExecutionStatus.InProgress: mapped = WbsElementStatus.Active; break;
                default: mapped = wbs.Status == WbsElementStatus.Cancelled
                                    ? WbsElementStatus.Cancelled : WbsElementStatus.Active; break;
            }

            if (wbs.Status != mapped && wbs.Status != WbsElementStatus.Cancelled)
            {
                wbs.Status = mapped;
                wbs.LastModified = DateTime.Now;
                wbs.ModifiedBy = User.Identity.Name;
                db.Entry(wbs).Property(p => p.Status).IsModified = true;
                db.Entry(wbs).Property(p => p.LastModified).IsModified = true;
                db.Entry(wbs).Property(p => p.ModifiedBy).IsModified = true;
                db.SaveChanges();
            }
        }

        protected override void Dispose(bool disposing) { db.Dispose(); base.Dispose(disposing); }
    }

    public class WbsProgressEntryViewModel
    {
        public int      WbsProgressEntryId { get; set; }
        public int      ProjectInfoId      { get; set; }
        public int      WbsElementId       { get; set; }
        public string   WbsDisplay         { get; set; }
        public DateTime EntryDate          { get; set; }
        public decimal  CompletedQuantity  { get; set; }
        public string   Unit               { get; set; }
        public decimal  Rate               { get; set; }
        public decimal  Amount             { get; set; }
        public string   Remarks            { get; set; }
        public string   AttachmentPath     { get; set; }
        public string   RecordedBy         { get; set; }
    }
}
