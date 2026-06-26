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
    public class ProgressUpdateController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();

        // ── Index ─────────────────────────────────────────────────────────────

        public ActionResult Index(int id = 0)
        {
            ViewData["Projects"] = db.ProjectInfos.ToList();
            ViewData["SelectedProjectId"] = id;
            return View();
        }

        // ── Read ──────────────────────────────────────────────────────────────

        public ActionResult ProgressUpdate_Read([DataSourceRequest] DataSourceRequest request, int id = 0)
        {
            try
            {
                var q = db.ProgressUpdates
                          .Include(p => p.MonthlyPlan)
                          .Include(p => p.WbsElement)
                          .AsQueryable();

                if (id > 0)
                    q = q.Where(p => p.MonthlyPlan.ProjectInfoId == id);

                var result = q.Select(p => new ProgressUpdateViewModel
                {
                    ProgressUpdateId     = p.ProgressUpdateId,
                    MonthlyPlanId        = p.MonthlyPlanId,
                    PlanDisplay          = p.MonthlyPlan == null ? "" :
                                           p.MonthlyPlan.PlanYear.ToString() + "-" +
                                           (p.MonthlyPlan.PlanMonth < 10 ? "0" : "") +
                                           p.MonthlyPlan.PlanMonth.ToString(),
                    WbsElementId         = p.WbsElementId,
                    WbsDisplay           = p.WbsElement == null ? "" :
                                           p.WbsElement.WbsCode + " – " + p.WbsElement.WbsName,
                    ProjectInfoId        = p.MonthlyPlan != null ? p.MonthlyPlan.ProjectInfoId : 0,
                    PeriodFrom           = p.PeriodFrom,
                    PeriodTo             = p.PeriodTo,
                    PlannedPercent       = p.PlannedPercent,
                    PeriodPercent        = p.PeriodPercent,
                    CumulativePercent    = p.CumulativePercent,
                    VariancePercent      = p.VariancePercent,
                    PeriodActualCost     = p.PeriodActualCost,
                    CumulativeActualCost = p.CumulativeActualCost,
                    Status               = p.Status,
                    SubmittedBy          = p.SubmittedBy,
                    ReviewedBy           = p.ReviewedBy,
                    ReviewedDate         = p.ReviewedDate,
                    Notes                = p.Notes
                });

                return Json(result.OrderByDescending(p => p.PeriodTo)
                                  .ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("ProgressUpdate Read Error: " + ex.Message);
                return Json(new DataSourceResult { Total = 0, Data = new List<ProgressUpdateViewModel>() },
                            JsonRequestBehavior.AllowGet);
            }
        }

        // ── Create ────────────────────────────────────────────────────────────

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProgressUpdate_Create([DataSourceRequest] DataSourceRequest request, ProgressUpdate item)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Auto-compute variance
                    item.VariancePercent = item.CumulativePercent - item.PlannedPercent;
                    item.SubmittedBy     = User.Identity.Name;
                    item.Status          = ProgressUpdateStatus.Draft;
                    item.DateCreated     = item.LastModified = DateTime.Now;
                    item.CreatedBy       = item.ModifiedBy = User.Identity.Name;
                    db.ProgressUpdates.Add(item);
                    db.SaveChanges();
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        // ── Update ────────────────────────────────────────────────────────────

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProgressUpdate_Update([DataSourceRequest] DataSourceRequest request, ProgressUpdate item)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var existing = db.ProgressUpdates.Find(item.ProgressUpdateId);
                    if (existing == null)
                        return Json(new[] { item }.ToDataSourceResult(request, ModelState));

                    existing.MonthlyPlanId        = item.MonthlyPlanId;
                    existing.WbsElementId          = item.WbsElementId;
                    existing.PeriodFrom            = item.PeriodFrom;
                    existing.PeriodTo              = item.PeriodTo;
                    existing.PlannedPercent        = item.PlannedPercent;
                    existing.PeriodPercent         = item.PeriodPercent;
                    existing.CumulativePercent     = item.CumulativePercent;
                    existing.VariancePercent       = item.CumulativePercent - item.PlannedPercent;
                    existing.PeriodActualCost      = item.PeriodActualCost;
                    existing.CumulativeActualCost  = item.CumulativeActualCost;
                    existing.Notes                 = item.Notes;
                    existing.LastModified          = DateTime.Now;
                    existing.ModifiedBy            = User.Identity.Name;
                    db.SaveChanges();
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        // ── Destroy ───────────────────────────────────────────────────────────

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProgressUpdate_Destroy([DataSourceRequest] DataSourceRequest request, ProgressUpdate item)
        {
            var entity = db.ProgressUpdates.Find(item.ProgressUpdateId);
            if (entity != null) { db.ProgressUpdates.Remove(entity); db.SaveChanges(); }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        // ── Roll-up from ActualWork ───────────────────────────────────────────
        // Aggregates all ActualWork entries for the MonthlyPlan between PeriodFrom/To
        // and returns suggested values the user can accept or adjust before saving.

        public ActionResult RollUpFromActualWork(int monthlyPlanId, DateTime periodFrom, DateTime periodTo)
        {
            var works = db.ActualWorks
                .Where(a => a.MonthlyPlanId == monthlyPlanId
                         && a.WorkDate >= periodFrom
                         && a.WorkDate <= periodTo)
                .ToList();

            var plan = db.MonthlyPlans.Find(monthlyPlanId);

            decimal periodCost      = works.Sum(w => w.Amount);
            decimal totalActualQty  = works.Sum(w => w.ActualQuantity);
            decimal totalPlannedQty = works.Sum(w => w.PlannedQuantity);

            // Simple progress estimate: if we have quantities use them,
            // otherwise fall back to cost ratio vs plan amount
            decimal periodPct = 0;
            if (totalPlannedQty > 0)
                periodPct = Math.Min(100, totalActualQty / totalPlannedQty * 100);
            else if (plan != null && plan.PlannedAmount > 0)
                periodPct = Math.Min(100, periodCost / plan.PlannedAmount * 100);

            // Cumulative: sum of all previous approved ProgressUpdates + this period
            decimal prevCumulative = db.ProgressUpdates
                .Where(p => p.MonthlyPlanId == monthlyPlanId
                         && p.PeriodTo < periodFrom
                         && p.Status == ProgressUpdateStatus.Approved)
                .Select(p => (decimal?)p.PeriodPercent)
                .Sum() ?? 0;

            decimal prevCumCost = db.ProgressUpdates
                .Where(p => p.MonthlyPlanId == monthlyPlanId
                         && p.PeriodTo < periodFrom
                         && p.Status == ProgressUpdateStatus.Approved)
                .Select(p => (decimal?)p.PeriodActualCost)
                .Sum() ?? 0;

            return Json(new
            {
                periodActualCost     = periodCost,
                periodPercent        = Math.Round(periodPct, 2),
                cumulativePercent    = Math.Round(Math.Min(100, prevCumulative + periodPct), 2),
                cumulativeActualCost = prevCumCost + periodCost,
                plannedPercent       = plan != null ? plan.PlannedPercent : 0,
                workEntryCount       = works.Count
            }, JsonRequestBehavior.AllowGet);
        }

        // ── Approve — pushes values back to MonthlyPlan ──────────────────────

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Approve(int id)
        {
            var update = db.ProgressUpdates.Include(p => p.MonthlyPlan).FirstOrDefault(p => p.ProgressUpdateId == id);
            if (update == null) return HttpNotFound();

            if (update.Status == ProgressUpdateStatus.Approved)
                return Json(new { success = false, message = "Already approved." });

            update.Status       = ProgressUpdateStatus.Approved;
            update.ReviewedBy   = User.Identity.Name;
            update.ReviewedDate = DateTime.Now;
            update.LastModified = DateTime.Now;
            update.ModifiedBy   = User.Identity.Name;

            // ── Push progress back to the MonthlyPlan ──
            var plan = update.MonthlyPlan;
            if (plan != null)
            {
                plan.ActualPercent = update.CumulativePercent;
                plan.ActualAmount  = update.CumulativeActualCost;
                plan.LastModified  = DateTime.Now;
                plan.ModifiedBy    = User.Identity.Name;
            }

            db.SaveChanges();
            return Json(new { success = true });
        }

        // ── Reject ────────────────────────────────────────────────────────────

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Reject(int id, string reason)
        {
            var update = db.ProgressUpdates.Find(id);
            if (update == null) return HttpNotFound();

            update.Status       = ProgressUpdateStatus.Rejected;
            update.Notes        = (update.Notes ?? "") + $"\n[Rejected by {User.Identity.Name}: {reason}]";
            update.LastModified = DateTime.Now;
            update.ModifiedBy   = User.Identity.Name;
            db.SaveChanges();

            return Json(new { success = true });
        }

        protected override void Dispose(bool disposing) { db.Dispose(); base.Dispose(disposing); }
    }

    // Flat read ViewModel
    public class ProgressUpdateViewModel
    {
        public int                  ProgressUpdateId     { get; set; }
        public int                  MonthlyPlanId        { get; set; }
        public string               PlanDisplay          { get; set; }
        public int?                 WbsElementId         { get; set; }
        public string               WbsDisplay           { get; set; }
        public int                  ProjectInfoId        { get; set; }
        public DateTime             PeriodFrom           { get; set; }
        public DateTime             PeriodTo             { get; set; }
        public decimal              PlannedPercent       { get; set; }
        public decimal              PeriodPercent        { get; set; }
        public decimal              CumulativePercent    { get; set; }
        public decimal              VariancePercent      { get; set; }
        public decimal              PeriodActualCost     { get; set; }
        public decimal              CumulativeActualCost { get; set; }
        public ProgressUpdateStatus Status               { get; set; }
        public string               SubmittedBy          { get; set; }
        public string               ReviewedBy           { get; set; }
        public DateTime?            ReviewedDate         { get; set; }
        public string               Notes                { get; set; }
    }
}
