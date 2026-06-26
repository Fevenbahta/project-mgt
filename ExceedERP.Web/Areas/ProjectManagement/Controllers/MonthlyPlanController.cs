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
    public class MonthlyPlanController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();

        public ActionResult Index(int id = 0)
        {
            ViewData["Projects"]    = db.ProjectInfos.ToList();
            ViewData["WbsElements"] = db.WbsElements.OrderBy(w => w.WbsCode).ToList();
            ViewData["SelectedProjectId"] = id;
            return View();
        }

        // Read — include WbsElement so we can show WbsCode in the grid
        public ActionResult MonthlyPlan_Read([DataSourceRequest] DataSourceRequest request, int id = 0)
        {
            try
            {
                var q = db.MonthlyPlans
                          .Include(m => m.WbsElement)
                          .AsQueryable();

                if (id > 0) q = q.Where(m => m.ProjectInfoId == id);

                // Project to a flat ViewModel so Kendo serialises cleanly (avoids circular refs)
                var result = q.Select(m => new MonthlyPlanViewModel
                {
                    MonthlyPlanId       = m.MonthlyPlanId,
                    ProjectInfoId       = m.ProjectInfoId,
                    WbsElementId        = m.WbsElementId,
                    WbsDisplay          = m.WbsElement == null ? "" : m.WbsElement.WbsCode + " – " + m.WbsElement.WbsName,
                    ScheduleActivityId  = m.ScheduleActivityId,
                    PlanYear            = m.PlanYear,
                    PlanMonth           = m.PlanMonth,
                    PlannedPercent      = m.PlannedPercent,
                    ActualPercent       = m.ActualPercent,
                    PlannedAmount       = m.PlannedAmount,
                    ActualAmount        = m.ActualAmount,
                    Remarks             = m.Remarks,
                    Status              = m.Status,
                    ApprovedBy          = m.ApprovedBy
                });

                return Json(result.OrderBy(m => m.PlanYear).ThenBy(m => m.PlanMonth)
                                  .ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Read Error: {ex.Message}");
                return Json(new DataSourceResult { Total = 0, Data = new List<MonthlyPlanViewModel>() }, JsonRequestBehavior.AllowGet);
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MonthlyPlan_Create([DataSourceRequest] DataSourceRequest request, MonthlyPlan item, int id = 0)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    item.ProjectInfoId  = id > 0 ? id : item.ProjectInfoId;
                    item.DateCreated    = item.LastModified = DateTime.Now;
                    item.CreatedBy      = item.ModifiedBy   = User.Identity.Name;
                    db.MonthlyPlans.Add(item);
                    db.SaveChanges();
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult MonthlyPlan_Update([DataSourceRequest] DataSourceRequest request, MonthlyPlan item)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    item.LastModified = DateTime.Now;
                    item.ModifiedBy   = User.Identity.Name;
                    db.MonthlyPlans.Attach(item);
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
        public ActionResult MonthlyPlan_Destroy([DataSourceRequest] DataSourceRequest request, MonthlyPlan item)
        {
            var entity = db.MonthlyPlans.Find(item.MonthlyPlanId);
            if (entity != null) { db.MonthlyPlans.Remove(entity); db.SaveChanges(); }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        protected override void Dispose(bool disposing) { db.Dispose(); base.Dispose(disposing); }
    }

    // ── Flat read ViewModel (avoids EF navigation-property circular references) ──
    public class MonthlyPlanViewModel
    {
        public int              MonthlyPlanId      { get; set; }
        public int              ProjectInfoId      { get; set; }
        public int?             WbsElementId       { get; set; }
        public string           WbsDisplay         { get; set; }   // "1.2 – Excavation"
        public int?             ScheduleActivityId { get; set; }
        public int              PlanYear           { get; set; }
        public int              PlanMonth          { get; set; }
        public decimal          PlannedPercent     { get; set; }
        public decimal          ActualPercent      { get; set; }
        public decimal          PlannedAmount      { get; set; }
        public decimal          ActualAmount       { get; set; }
        public string           Remarks            { get; set; }
        public MonthlyPlanStatus Status            { get; set; }
        public string           ApprovedBy         { get; set; }
    }
}
