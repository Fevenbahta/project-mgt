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
    public class ActualWorkController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();

        // ── Index ─────────────────────────────────────────────────────────────

        public ActionResult Index(int id = 0)
        {
            ViewData["Projects"]    = db.ProjectInfos.ToList();
            ViewData["SelectedProjectId"] = id;
            return View();
        }

        // ── Read ──────────────────────────────────────────────────────────────

        public ActionResult ActualWork_Read([DataSourceRequest] DataSourceRequest request, int id = 0)
        {
            try
            {
                var q = db.ActualWorks
                          .Include(a => a.MonthlyPlan)
                          .Include(a => a.WbsElement)
                          .AsQueryable();

                if (id > 0)
                    q = q.Where(a => a.MonthlyPlan.ProjectInfoId == id);

                var result = q.Select(a => new ActualWorkViewModel
                {
                    ActualWorkId    = a.ActualWorkId,
                    MonthlyPlanId   = a.MonthlyPlanId,
                    PlanDisplay     = a.MonthlyPlan == null ? "" :
                                      a.MonthlyPlan.PlanYear.ToString() + "-" +
                                      (a.MonthlyPlan.PlanMonth < 10 ? "0" : "") +
                                      a.MonthlyPlan.PlanMonth.ToString(),
                    WbsElementId    = a.WbsElementId,
                    WbsDisplay      = a.WbsElement == null ? "" :
                                      a.WbsElement.WbsCode + " – " + a.WbsElement.WbsName,
                    WorkDate        = a.WorkDate,
                    WorkType        = a.WorkType,
                    Description     = a.Description,
                    PlannedQuantity = a.PlannedQuantity,
                    ActualQuantity  = a.ActualQuantity,
                    Unit            = a.Unit,
                    HoursSpent      = a.HoursSpent,
                    Amount          = a.Amount,
                    RecordedBy      = a.RecordedBy,
                    Remarks         = a.Remarks,
                    ProjectInfoId   = a.MonthlyPlan != null ? a.MonthlyPlan.ProjectInfoId : 0
                });

                return Json(result.OrderByDescending(a => a.WorkDate)
                                  .ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("ActualWork Read Error: " + ex.Message);
                return Json(new DataSourceResult { Total = 0, Data = new List<ActualWorkViewModel>() },
                            JsonRequestBehavior.AllowGet);
            }
        }

        // ── Create ────────────────────────────────────────────────────────────

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ActualWork_Create([DataSourceRequest] DataSourceRequest request, ActualWork item, int id = 0)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    item.RecordedBy  = User.Identity.Name;
                    item.DateCreated = item.LastModified = DateTime.Now;
                    item.CreatedBy   = item.ModifiedBy = User.Identity.Name;
                    db.ActualWorks.Add(item);
                    db.SaveChanges();
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        // ── Update ────────────────────────────────────────────────────────────

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ActualWork_Update([DataSourceRequest] DataSourceRequest request, ActualWork item)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    item.LastModified = DateTime.Now;
                    item.ModifiedBy   = User.Identity.Name;
                    db.ActualWorks.Attach(item);
                    db.Entry(item).State = EntityState.Modified;
                    db.Entry(item).Property(p => p.DateCreated).IsModified = false;
                    db.Entry(item).Property(p => p.CreatedBy).IsModified   = false;
                    db.SaveChanges();
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        // ── Destroy ───────────────────────────────────────────────────────────

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ActualWork_Destroy([DataSourceRequest] DataSourceRequest request, ActualWork item)
        {
            var entity = db.ActualWorks.Find(item.ActualWorkId);
            if (entity != null) { db.ActualWorks.Remove(entity); db.SaveChanges(); }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        protected override void Dispose(bool disposing) { db.Dispose(); base.Dispose(disposing); }
    }

    // Flat read ViewModel
    public class ActualWorkViewModel
    {
        public int            ActualWorkId    { get; set; }
        public int            MonthlyPlanId   { get; set; }
        public string         PlanDisplay     { get; set; }  // "2025-06 | 1.2 Earthworks"
        public int?           WbsElementId    { get; set; }
        public string         WbsDisplay      { get; set; }
        public int            ProjectInfoId   { get; set; }  // for filter only
        public DateTime       WorkDate        { get; set; }
        public ActualWorkType WorkType        { get; set; }
        public string         Description     { get; set; }
        public decimal        PlannedQuantity { get; set; }
        public decimal        ActualQuantity  { get; set; }
        public string         Unit            { get; set; }
        public decimal        HoursSpent      { get; set; }
        public decimal        Amount          { get; set; }
        public string         RecordedBy      { get; set; }
        public string         Remarks         { get; set; }
    }
}
