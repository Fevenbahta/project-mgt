using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using ExceedERP.Core.Domain.ProjectManagement;
using ExceedERP.DataAccess.Context;
using System.Collections.Generic;

namespace ExceedERP.Web.Areas.ProjectManagement.Controllers
{
    public class MeasurementBookController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();

        public ActionResult Index(int id = 0)
        {
            ViewData["Projects"]    = db.ProjectInfos.ToList();
            ViewData["WbsElements"] = db.WbsElements.OrderBy(w => w.WbsCode).ToList();
            ViewData["SelectedProjectId"] = id;
            return View();
        }

        public ActionResult MeasurementBook_Read([DataSourceRequest] DataSourceRequest request, int id = 0)
        {
            try
            {
                var q = db.MeasurementBooks
                          .Include(m => m.WbsElement)
                          .AsQueryable();

                if (id > 0) q = q.Where(m => m.ProjectInfoId == id);

                // Flat ViewModel avoids EF circular-ref serialisation issues
                var result = q.Select(m => new MeasurementBookViewModel
                {
                    MeasurementBookId = m.MeasurementBookId,
                    ProjectInfoId     = m.ProjectInfoId,
                    WbsElementId      = m.WbsElementId,
                    WbsDisplay        = m.WbsElement == null ? "" : m.WbsElement.WbsCode + " – " + m.WbsElement.WbsName,
                    MbNumber          = m.MbNumber,
                    MeasurementDate   = m.MeasurementDate,
                    Description       = m.Description,
                    PlannedQty        = m.PlannedQty,
                    MeasuredQty       = m.MeasuredQty,
                    Unit              = m.Unit,
                    Rate              = m.Rate,
                    VarianceQty       = m.VarianceQty,
                    VarianceAmount    = m.VarianceAmount,
                    Status            = m.Status,
                    VerifiedBy        = m.VerifiedBy,
                    VerifiedDate      = m.VerifiedDate,
                    Remarks           = m.Remarks
                });

                return Json(result.OrderByDescending(m => m.MeasurementDate)
                                  .ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Read Error: {ex.Message}");
                return Json(new DataSourceResult { Total = 0, Data = new List<MeasurementBookViewModel>() },
                            JsonRequestBehavior.AllowGet);
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MeasurementBook_Create([DataSourceRequest] DataSourceRequest request, MeasurementBook item, int id = 0)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    item.ProjectInfoId  = id > 0 ? id : item.ProjectInfoId;
                    item.VarianceQty    = item.MeasuredQty - item.PlannedQty;
                    item.VarianceAmount = item.VarianceQty * item.Rate;
                    item.DateCreated    = item.LastModified = DateTime.Now;
                    item.CreatedBy      = item.ModifiedBy = User.Identity.Name;
                    db.MeasurementBooks.Add(item);
                    db.SaveChanges();
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MeasurementBook_Update([DataSourceRequest] DataSourceRequest request, MeasurementBook item)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    item.VarianceQty    = item.MeasuredQty - item.PlannedQty;
                    item.VarianceAmount = item.VarianceQty * item.Rate;
                    item.LastModified   = DateTime.Now;
                    item.ModifiedBy     = User.Identity.Name;
                    db.MeasurementBooks.Attach(item);
                    db.Entry(item).State = EntityState.Modified;
                    db.Entry(item).Property(p => p.DateCreated).IsModified = false;
                    db.Entry(item).Property(p => p.CreatedBy).IsModified   = false;
                    db.SaveChanges();
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MeasurementBook_Destroy([DataSourceRequest] DataSourceRequest request, MeasurementBook item)
        {
            var entity = db.MeasurementBooks.Find(item.MeasurementBookId);
            if (entity != null) { db.MeasurementBooks.Remove(entity); db.SaveChanges(); }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        protected override void Dispose(bool disposing) { db.Dispose(); base.Dispose(disposing); }
    }

    // Flat read ViewModel — avoids EF navigation-property circular reference during JSON serialisation
    public class MeasurementBookViewModel
    {
        public int               MeasurementBookId { get; set; }
        public int               ProjectInfoId     { get; set; }
        public int?              WbsElementId      { get; set; }
        public string            WbsDisplay        { get; set; }  // "1.2 – Earthworks"
        public string            MbNumber          { get; set; }
        public DateTime          MeasurementDate   { get; set; }
        public string            Description       { get; set; }
        public decimal           PlannedQty        { get; set; }
        public decimal           MeasuredQty       { get; set; }
        public string            Unit              { get; set; }
        public decimal           Rate              { get; set; }
        public decimal           VarianceQty       { get; set; }
        public decimal           VarianceAmount    { get; set; }
        public MeasurementStatus Status            { get; set; }
        public string            VerifiedBy        { get; set; }
        public DateTime?         VerifiedDate      { get; set; }
        public string            Remarks           { get; set; }
    }
}
