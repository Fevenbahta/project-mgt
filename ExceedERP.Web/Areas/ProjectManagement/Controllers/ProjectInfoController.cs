using ExceedERP.ApplicationServices.ProjectManagement.Setup;
using ExceedERP.Core.Domain.ProjectManagement;
using ExceedERP.Core.Domain.ProjectManagement.Setup;
using ExceedERP.DataAccess.Context;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace ExceedERP.Web.Areas.ProjectManagement.Controllers
{
    // [AuthorizeRoles(ProjectManagementRole.ProjectManagementEmployee)]
    public class ProjectInfoController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();
        private readonly IProjectTypeLookupService _typeSvc = new ProjectTypeLookupService();
        private readonly IProjectCategoryService _catSvc = new ProjectCategoryService();
        private readonly IRiskCategoryLookupService _riskCatSvc = new RiskCategoryLookupService();
        private readonly IProjectParameterService _paramSvc = new ProjectParameterService();

        public ActionResult Index()
        {
            ViewData["Tasks"] = db.ProjectTasks.ToList();
            ViewData["Risks"] = db.RiskManagements.ToList();
            ViewData["ProjectTypes"] = _typeSvc.GetAll().Where(t => t.IsActive).ToList();
            ViewData["ProjectCategories"] = _catSvc.GetAll().Where(c => c.IsActive).ToList();
            ViewData["RiskCategoryLookups"] = _riskCatSvc.GetAll().Where(r => r.IsActive).ToList();

            var param = _paramSvc.Get() ?? new ProjectParameter();
            ViewData["DefaultStatus"] = (int)param.DefaultProjectStatus;
            ViewData["DefaultPriority"] = (int)param.DefaultPriority;
            ViewData["ProgressMethod"] = (int)param.ProgressCalculationMethod;

            return View();
        }

        public JsonResult GetProjects()
        {
            var tasks = db.ProjectInfos.Select(s => new { s.ProjectInfoId, s.ProjectName });
            return Json(tasks, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ProjectInfo_Read([DataSourceRequest] DataSourceRequest request)
        {
            IQueryable<ProjectInfo> ProjectInfos = db.ProjectInfos;
            DataSourceResult result = ProjectInfos.ToDataSourceResult(request, ProjectInfo => new
            {
                ProjectInfoId = ProjectInfo.ProjectInfoId,
                ProjectName = ProjectInfo.ProjectName,
                ProjectCode = ProjectInfo.ProjectCode,
                ProjectLocation = ProjectInfo.ProjectLocation,
                ProjectStartDate = ProjectInfo.ProjectStartDate,
                ProjectEndDate = ProjectInfo.ProjectEndDate,
                ProjectTypeLookupId = ProjectInfo.ProjectTypeLookupId,
                ProjectCategoryId = ProjectInfo.ProjectCategoryId,
                Priority = ProjectInfo.Priority,
                ProjectPhase = ProjectInfo.ProjectPhase,
                Client = ProjectInfo.Client,
                ContractAmount = ProjectInfo.ContractAmount,
                ProjectSummary = ProjectInfo.ProjectSummary,
                ProgressPercent = db.TaskAssignments.Where(q => q.ProjectInfoId.Equals(ProjectInfo.ProjectInfoId)).Select(x => x.Percent).DefaultIfEmpty().Average(),
                ProjectStatus = ProjectInfo.ProjectStatus
            });

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ProjectInfo_Create([DataSourceRequest] DataSourceRequest request, ProjectInfo ProjectInfo)
        {
            if (ModelState.IsValid)
            {
                var param = _paramSvc.Get() ?? new ProjectParameter();

                var entity = (ProjectInfo)this.GetObject(ProjectInfo);

                // ✅ APPLY DEFAULT VALUES FROM PROJECT PARAMETER
                entity.ProjectStatus = param.DefaultProjectStatus;
                entity.Priority = param.DefaultPriority;

                db.ProjectInfos.Add(entity);
                db.SaveChanges();
                ProjectInfo.ProjectInfoId = entity.ProjectInfoId;
            }

            return Json(new[] { ProjectInfo }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProjectInfo_Update([DataSourceRequest] DataSourceRequest request, ProjectInfo ProjectInfo)
        {
            if (ModelState.IsValid)
            {
                var entity = (ProjectInfo)this.GetObject(ProjectInfo);
                db.ProjectInfos.Attach(entity);
                db.Entry(entity).State = EntityState.Modified;
                db.SaveChanges();
            }

            return Json(new[] { ProjectInfo }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProjectInfo_Destroy([DataSourceRequest] DataSourceRequest request, ProjectInfo ProjectInfo)
        {
            if (ModelState.IsValid)
            {
                var entity = (ProjectInfo)this.GetObject(ProjectInfo);
                db.ProjectInfos.Attach(entity);
                db.ProjectInfos.Remove(entity);
                db.SaveChanges();
            }

            return Json(new[] { ProjectInfo }.ToDataSourceResult(request, ModelState));
        }

        private object GetObject(ProjectInfo ProjectInfo)
        {
            var entity = new ProjectInfo
            {
                ProjectInfoId = ProjectInfo.ProjectInfoId,
                ProjectName = ProjectInfo.ProjectName,
                ProjectCode = ProjectInfo.ProjectCode,
                ProjectLocation = ProjectInfo.ProjectLocation,
                ProjectStartDate = ProjectInfo.ProjectStartDate,
                ProjectEndDate = ProjectInfo.ProjectEndDate,
                ProjectTypeLookupId = ProjectInfo.ProjectTypeLookupId,
                ProjectCategoryId = ProjectInfo.ProjectCategoryId,
                Priority = ProjectInfo.Priority,
                ProjectPhase = ProjectInfo.ProjectPhase,
                Client = ProjectInfo.Client,
                ContractAmount = ProjectInfo.ContractAmount,
                ProjectSummary = ProjectInfo.ProjectSummary,
                ProjectStatus = ProjectInfo.ProjectStatus
            };
            return entity;
        }

        // ✅ FIXED: DateTime is NOT nullable (no ?)
        public decimal CalculateProjectProgress(int projectId)
        {
            var param = _paramSvc.Get() ?? new ProjectParameter();
            var tasks = db.TaskAssignments.Where(t => t.ProjectInfoId == projectId).ToList();

            if (!tasks.Any()) return 0;

            switch (param.ProgressCalculationMethod)
            {
                case ProgressCalculationMethod.QuantityBased:
                    return (decimal)tasks.Average(t => t.Percent);

                case ProgressCalculationMethod.CostBased:
                    var taskDurations = db.ProjectTasks
                        .Where(t => t.ProjectInfoId == projectId)
                        .ToDictionary(t => t.ProjectTaskId, t => (double)(t.TaskEndDate - t.TaskStartDate).TotalDays);

                    decimal totalWeighted = 0;
                    double totalDuration = 0;

                    foreach (var assignment in tasks)
                    {
                        if (taskDurations.TryGetValue(assignment.ProjectTaskId, out double duration))
                        {
                            totalWeighted += (decimal)((double)assignment.Percent * duration);
                            totalDuration += duration;
                        }
                    }

                    return totalDuration > 0 ? totalWeighted / (decimal)totalDuration : 0;

                case ProgressCalculationMethod.TimeBased:
                    // ✅ FIXED: DateTime is NOT nullable, use directly (no .HasValue, no .Value)
                    var project = db.ProjectInfos.Find(projectId);

                    if (project != null)
                    {
                        // Direct access - no .Value needed
                        DateTime startDate = project.ProjectStartDate;
                        DateTime endDate = project.ProjectEndDate;

                        double totalDays = (endDate - startDate).TotalDays;
                        double elapsedDays = (DateTime.Now - startDate).TotalDays;

                        if (totalDays > 0)
                        {
                            double timeProgress = (elapsedDays / totalDays) * 100;
                            return (decimal)Math.Min(timeProgress, 100);
                        }
                    }
                    return 0;

                default:
                    return (decimal)tasks.Average(t => t.Percent);
            }
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}