using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using ExceedERP.Core.Domain.ProjectManagement;
using ExceedERP.DataAccess.Context;
using ExceedERP.Web.Areas.ProjectManagement.Models;
using System.Collections.Generic;

namespace ExceedERP.Web.Areas.ProjectManagement.Controllers
{
    // [AuthorizeRoles(ProjectManagementRole.ProjectManagementEmployee)]
    public class ScheduleActivityController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();

        public ActionResult Index()
        {
            ViewData["Projects"] = db.ProjectInfos.ToList();
            return View();
        }

        // ---- Activities (Gantt tasks) ----

        public ActionResult ScheduleActivity_Read([DataSourceRequest] DataSourceRequest request, int id = 0)
        {
            try
            {
                IQueryable<ScheduleActivity> activities = id > 0
                    ? db.ScheduleActivities.Where(a => a.ProjectInfoId == id)
                    : db.ScheduleActivities;

                var viewModels = activities.OrderBy(a => a.OrderId).ToList()
                    .Select(GanttTaskViewModel.FromEntity).ToList();

                var result = viewModels.ToDataSourceResult(request);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Read Error: {ex.Message}");
                return Json(new DataSourceResult { Total = 0, Data = new List<GanttTaskViewModel>() }, JsonRequestBehavior.AllowGet);
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ScheduleActivity_Create([DataSourceRequest] DataSourceRequest request, GanttTaskViewModel task, int id = 0)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    int effectiveProjectInfoId = id > 0 ? id : task.ProjectInfoId;
                    if (effectiveProjectInfoId <= 0)
                    {
                        ModelState.AddModelError("ProjectInfoId", "Please select a project.");
                        return Json(new[] { task }.ToDataSourceResult(request, ModelState));
                    }

                    // Validate WBS assignment for non-milestone tasks
                    if (!task.Summary && !task.WbsElementId.HasValue)
                    {
                        ModelState.AddModelError("WbsElementId", "WBS Element is required for activities. Please select a WBS element.");
                        return Json(new[] { task }.ToDataSourceResult(request, ModelState));
                    }

                    // Validate WBS belongs to the project
                    if (task.WbsElementId.HasValue)
                    {
                        var wbsExists = db.WbsElements.Any(w => w.WbsElementId == task.WbsElementId.Value &&
                                                                w.ProjectInfoId == effectiveProjectInfoId);
                        if (!wbsExists)
                        {
                            ModelState.AddModelError("WbsElementId", "Selected WBS element does not belong to this project.");
                            return Json(new[] { task }.ToDataSourceResult(request, ModelState));
                        }
                    }

                    // Create new entity
                    var entity = new ScheduleActivity();
                    task.ToEntity(entity);
                    entity.ProjectInfoId = effectiveProjectInfoId;
                    entity.DurationDays = CalculateDurationDays(entity.PlannedStartDate, entity.PlannedEndDate);
                    entity.DateCreated = DateTime.Now;
                    entity.LastModified = DateTime.Now;
                    entity.CreatedBy = User.Identity.Name;
                    entity.ModifiedBy = User.Identity.Name;

                    if (entity.OrderId <= 0)
                    {
                        entity.OrderId = (db.ScheduleActivities.Where(a => a.ProjectInfoId == effectiveProjectInfoId)
                                            .Select(a => (int?)a.OrderId).Max() ?? 0) + 1;
                    }

                    db.ScheduleActivities.Add(entity);
                    db.SaveChanges();

                    // Update the task with the new ID
                    task.Id = entity.ScheduleActivityId;
                    task.ProjectInfoId = entity.ProjectInfoId;
                    task.OrderId = entity.OrderId;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            return Json(new[] { task }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ScheduleActivity_Update([DataSourceRequest] DataSourceRequest request, GanttTaskViewModel task)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var existing = db.ScheduleActivities.Find(task.Id);
                    if (existing == null)
                    {
                        ModelState.AddModelError("", "Activity not found.");
                        return Json(new[] { task }.ToDataSourceResult(request, ModelState));
                    }

                    // Validate WBS assignment for non-milestone tasks
                    if (!task.Summary && !task.WbsElementId.HasValue)
                    {
                        ModelState.AddModelError("WbsElementId", "WBS Element is required for activities. Please select a WBS element.");
                        return Json(new[] { task }.ToDataSourceResult(request, ModelState));
                    }

                    // Validate WBS belongs to the project
                    if (task.WbsElementId.HasValue)
                    {
                        var wbsExists = db.WbsElements.Any(w => w.WbsElementId == task.WbsElementId.Value &&
                                                                w.ProjectInfoId == existing.ProjectInfoId);
                        if (!wbsExists)
                        {
                            ModelState.AddModelError("WbsElementId", "Selected WBS element does not belong to this project.");
                            return Json(new[] { task }.ToDataSourceResult(request, ModelState));
                        }
                    }

                    var dateCreated = existing.DateCreated;
                    var createdBy = existing.CreatedBy;

                    task.ToEntity(existing);
                    existing.DurationDays = CalculateDurationDays(existing.PlannedStartDate, existing.PlannedEndDate);
                    existing.DateCreated = dateCreated;
                    existing.CreatedBy = createdBy;
                    existing.LastModified = DateTime.Now;
                    existing.ModifiedBy = User.Identity.Name;

                    db.Entry(existing).State = EntityState.Modified;
                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            return Json(new[] { task }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ScheduleActivity_Destroy([DataSourceRequest] DataSourceRequest request, GanttTaskViewModel task)
        {
            bool hasChildren = db.ScheduleActivities.Any(a => a.ParentScheduleActivityId == task.Id);
            bool hasDependencies = db.ScheduleDependencies.Any(d => d.PredecessorActivityId == task.Id || d.SuccessorActivityId == task.Id);
            if (hasChildren || hasDependencies)
            {
                ModelState.AddModelError("", "This activity has child activities or dependencies and cannot be deleted. Remove them first.");
                return Json(new[] { task }.ToDataSourceResult(request, ModelState));
            }

            var entity = db.ScheduleActivities.Find(task.Id);
            if (entity != null)
            {
                db.ScheduleActivities.Remove(entity);
                db.SaveChanges();
            }

            return Json(new[] { task }.ToDataSourceResult(request, ModelState));
        }

        // ---- Dependencies (Gantt links) ----

        public ActionResult ScheduleDependency_Read([DataSourceRequest] DataSourceRequest request, int id = 0)
        {
            IQueryable<ScheduleDependency> deps = id > 0
                ? db.ScheduleDependencies.Where(d => d.ProjectInfoId == id)
                : db.ScheduleDependencies;

            var viewModels = deps.ToList().Select(GanttDependencyViewModel.FromEntity).ToList();
            return Json(viewModels.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ScheduleDependency_Create([DataSourceRequest] DataSourceRequest request, GanttDependencyViewModel dependency, int id = 0)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var entity = dependency.ToEntity();
                    entity.ProjectInfoId = id > 0 ? id : dependency.ProjectInfoId;
                    entity.DateCreated = DateTime.Now;
                    entity.LastModified = DateTime.Now;
                    entity.CreatedBy = User.Identity.Name;
                    entity.ModifiedBy = User.Identity.Name;

                    db.ScheduleDependencies.Add(entity);
                    db.SaveChanges();

                    dependency.Id = entity.ScheduleDependencyId;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            return Json(new[] { dependency }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ScheduleDependency_Destroy([DataSourceRequest] DataSourceRequest request, GanttDependencyViewModel dependency)
        {
            var entity = db.ScheduleDependencies.Find(dependency.Id);
            if (entity != null)
            {
                db.ScheduleDependencies.Remove(entity);
                db.SaveChanges();
            }

            return Json(new[] { dependency }.ToDataSourceResult(request, ModelState));
        }

        // ---- Baseline ----

        [HttpPost]
        public JsonResult GenerateBaseline(int projectInfoId, string revisionReason)
        {
            try
            {
                var activities = db.ScheduleActivities.Where(a => a.ProjectInfoId == projectInfoId).ToList();
                if (!activities.Any())
                {
                    return Json(new { success = false, message = "No schedule activities found for this project." });
                }

                // Check for activities without WBS (excluding milestones)
                var activitiesWithoutWbs = activities.Where(a => !a.WbsElementId.HasValue && !a.IsMilestone).ToList();
                if (activitiesWithoutWbs.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = $"Cannot generate baseline. {activitiesWithoutWbs.Count()} activities are not linked to WBS elements. Please assign WBS to all activities first."
                    });
                }

                int nextBaselineNo = (db.ScheduleBaselines.Where(b => b.ProjectInfoId == projectInfoId)
                                        .Select(b => (int?)b.BaselineNo).Max() ?? 0) + 1;

                var previous = db.ScheduleBaselines
                    .Where(b => b.ProjectInfoId == projectInfoId && b.Status == ScheduleBaselineStatus.Approved)
                    .OrderByDescending(b => b.BaselineNo).FirstOrDefault();

                if (previous != null)
                {
                    previous.Status = ScheduleBaselineStatus.Superseded;
                }

                var baseline = new ScheduleBaseline
                {
                    ProjectInfoId = projectInfoId,
                    BaselineNo = nextBaselineNo,
                    BaselineDate = DateTime.Now,
                    Status = ScheduleBaselineStatus.Approved,
                    RevisionReason = revisionReason,
                    PreviousScheduleBaselineId = previous?.ScheduleBaselineId,
                    ApprovedBy = User.Identity.Name,
                    ApprovedDate = DateTime.Now,
                    DateCreated = DateTime.Now,
                    LastModified = DateTime.Now,
                    CreatedBy = User.Identity.Name,
                    ModifiedBy = User.Identity.Name
                };
                db.ScheduleBaselines.Add(baseline);
                db.SaveChanges();

                // Store baseline details
                foreach (var activity in activities)
                {
                    db.ScheduleBaselineDetails.Add(new ScheduleBaselineDetail
                    {
                        ScheduleBaselineId = baseline.ScheduleBaselineId,
                        ScheduleActivityId = activity.ScheduleActivityId,
                        ActivityName = activity.ActivityName,
                        BaselineStartDate = activity.PlannedStartDate,
                        BaselineEndDate = activity.PlannedEndDate,
                        BaselineDurationDays = activity.DurationDays
                    });
                }
                db.SaveChanges();

                return Json(new
                {
                    success = true,
                    baselineNo = baseline.BaselineNo,
                    activityCount = activities.Count
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public ActionResult ScheduleBaseline_Read([DataSourceRequest] DataSourceRequest request, int id = 0)
        {
            IQueryable<ScheduleBaseline> baselines = id > 0
                ? db.ScheduleBaselines.Where(b => b.ProjectInfoId == id)
                : db.ScheduleBaselines;

            return Json(baselines.OrderByDescending(b => b.BaselineNo).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        // ---- WBS Linking (Deprecated - kept for backward compatibility) ----

        [HttpPost]
        [Obsolete("Use the WBS dropdown in the Gantt editor for assigning WBS to activities.")]
        public JsonResult LinkActivityToWbs(int scheduleActivityId, int wbsElementId)
        {
            try
            {
                var activity = db.ScheduleActivities.Find(scheduleActivityId);
                if (activity == null)
                    return Json(new { success = false, message = "Activity not found." });

                var wbs = db.WbsElements.Find(wbsElementId);
                if (wbs == null)
                    return Json(new { success = false, message = "WBS element not found." });

                if (wbs.ProjectInfoId != activity.ProjectInfoId)
                    return Json(new { success = false, message = "WBS element does not belong to the same project as the activity." });

                activity.WbsElementId = wbsElementId;
                activity.LastModified = DateTime.Now;
                activity.ModifiedBy = User.Identity.Name;
                db.Entry(activity).State = EntityState.Modified;
                db.SaveChanges();

                return Json(new { success = true, scheduleActivityId = scheduleActivityId, wbsElementId = wbsElementId });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ---- Helpers ----

        private static int CalculateDurationDays(DateTime start, DateTime end)
        {
            var days = (end.Date - start.Date).Days + 1;
            return days > 0 ? days : 1;
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}