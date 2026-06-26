using ExceedERP.ApplicationServices.ProjectManagement.Execution;
using ExceedERP.Core.Domain.ProjectManagement;
using ExceedERP.DataAccess.Context;
using ExceedERP.Web.Areas.ProjectManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace ExceedERP.Web.Areas.ProjectManagement.Controllers
{
    // [AuthorizeRoles(ProjectManagementRole.ProjectManagementEmployee)]
    public class ProjectManagementDashboardController : Controller
    {
        // GET: ProjectManagement/Dashboard
        private ProjectDbContext db = new ProjectDbContext();
        private readonly IWbsProgressService _progress = new WbsProgressService();

        public ActionResult Index()
        {
            return View();
        }
        public JsonResult GetCount()
        {
            var count = new Dictionary<string, int>(){
                {"Project",db.ProjectInfos.ToList().Count()},
                {"Task", db.ProjectTasks.ToList().Count()},
                {"Risk", db.RiskManagements.ToList().Count()}
             
            };

            return Json(count, JsonRequestBehavior.AllowGet);
        }

            public JsonResult GetProjectProgress()
        {
           // var projects = db.ProjectInfos.ToList();
            var completed = db.ProjectInfos.Where(q => q.ProjectStatus == ProjectStatuses.Finished).Count();
            var onProgress = db.ProjectInfos.Where(q => q.ProjectStatus == ProjectStatuses.Started).Count();
            var notStarted = db.ProjectInfos.Where(q => q.ProjectStatus == ProjectStatuses.New).Count();
            var pending = db.ProjectInfos.Where(q => q.ProjectStatus == ProjectStatuses.Pending).Count();

            var labels = new List<string>();
            labels.Add("Completed");
            labels.Add("OnProgress");
            labels.Add("NotStarted");
            labels.Add("Pending");
            var datas = new List<int>();
            datas.Add(completed);
            datas.Add(onProgress);
            datas.Add(notStarted);
            datas.Add(pending);

            var projectProgress = new Mapper();
            projectProgress.labels = labels;
            projectProgress.datas = datas;
            var projects = db.ProjectInfos.ToList();
            var labelList  = new  List<string>();
            var dataList  = new  List<decimal>();
            foreach (var project in projects)
            {
                Column projectinfo = new Column();
                labelList.Add(project.ProjectName);
                // Progress now comes from WBS execution (auto-derived from measurements),
                // not from manually-entered task percentages.
                var projectAvg = _progress.GetProjectPercentComplete(project.ProjectInfoId);
                dataList.Add(projectAvg);


            }
            var projectObjects = new Mapper();
            projectObjects.labels = labelList;
            projectObjects.datas = dataList;
            var result = new Dictionary<string, Object>();

            result.Add("ProjectProgress", projectProgress);
            result.Add("ProjectPercent", projectObjects);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public class Mapper
        {
            public object labels;
            public object datas;

        }
        public JsonResult GetProjectTaskDetails(int projectId)
        {
            var tasks = db.ProjectTasks.Where(q=>q.ProjectInfoId==projectId).ToList();
            var risks = db.RiskManagements.Where(q=>q.ProjectInfoId==projectId).ToList();
            var taskAssignments = db.TaskAssignments.Where(q=>q.ProjectInfoId==projectId).ToList();
            var completed = taskAssignments.Where(q => q.TaskStatus == PMTaskStatus.Finished).Count();
            var onProgress = taskAssignments.Where(q => q.TaskStatus == PMTaskStatus.Started).Count();
            var notStarted = taskAssignments.Where(q => q.TaskStatus == PMTaskStatus.New).Count();
            var pending = taskAssignments.Where(q => q.TaskStatus == PMTaskStatus.Pending).Count();
            //task Progress
            var labels = new List<string>();
            labels.Add("Completed");
            labels.Add("OnProgress");
            labels.Add("NotStarted");
            labels.Add("Pending");
            var datas = new List<int>();
            datas.Add(completed);
            datas.Add(onProgress);
            datas.Add(notStarted);
            datas.Add(pending);

            var taskProgress = new Mapper();
            taskProgress.labels = labels;
            taskProgress.datas = datas;
            //Tasks in Percent
            var projectTaskObjects = new Mapper();
            var labelList = new List<string>();
            var dataList = new List<decimal>();
            foreach (var task in tasks)
            {
                var taskAss = db.TaskAssignments.Where(q=>q.ProjectTaskId==task.ProjectTaskId).FirstOrDefault();
                labelList.Add( task.TaskName);
                if (taskAss!=null)
                {
                    dataList.Add(taskAss.Percent);

                }
                projectTaskObjects.datas  = dataList;
                projectTaskObjects.labels  = labelList;

            }
            //Risk
            var projectRiskObjects = new Mapper();
            var riskLabels = new List<string>();
            var riskDatas = new List<int>();
            riskLabels.Add("OnProgress");
            riskLabels.Add("Completed");
            riskDatas.Add(db.RiskAssignments.Where(q => q.ProjectInfoId == projectId).Where(q=>q.RiskStatus==RiskStatuses.OnProgress).Count());
            riskDatas.Add(db.RiskAssignments.Where(q => q.ProjectInfoId == projectId).Where(q => q.RiskStatus == RiskStatuses.Closed).Count());
            //foreach (var risk in risks)
            //{
            //    var riskAss = db.RiskAssignments.Where(q => q.RiskManagementId == risk.RiskManagementId).FirstOrDefault();
            //    riskLabels.Add(risk.Risk);
            //    if (riskAss != null)
            //    {
            //        riskDatas.Add(riskAss.Percent);

            //    }
            projectRiskObjects.labels = riskLabels;
            projectRiskObjects.datas = riskDatas;

            //}
            var result = new Dictionary<string, Object>();

           result.Add("TaskProgress", taskProgress);
           result.Add("TaskPercent", projectTaskObjects);
           result.Add("RiskPercent", projectRiskObjects);

            return Json(result, JsonRequestBehavior.AllowGet);
        }
    }
}