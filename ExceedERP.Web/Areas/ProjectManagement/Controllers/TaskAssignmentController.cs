using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using ExceedERP.Core.Domain.ProjectManagement;
using ExceedERP.DataAccess.Context;

namespace ExceedERP.Web.Areas.ProjectManagement.Controllers
{
    // [AuthorizeRoles(ProjectManagementRole.ProjectManagementEmployee)]
    public class TaskAssignmentController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();

        public ActionResult Index()
        {
            ViewData["Projects"] = db.ProjectInfos.ToList();
            ViewData["Tasks"] = db.ProjectTasks.ToList();
            return View();
        }



        public ActionResult TaskAssignments_Read([DataSourceRequest]DataSourceRequest request, int id = 0)
        {
            IQueryable<TaskAssignment> taskassignments = id > 0 ? db.TaskAssignments.Where(q=>q.ProjectInfoId == id) : db.TaskAssignments;
            DataSourceResult result = taskassignments.ToDataSourceResult(request, taskAssignment => new {
                TaskAssignmentId = taskAssignment.TaskAssignmentId,
                ProjectTaskId = taskAssignment.ProjectTaskId,
                ProjectInfoId = taskAssignment.ProjectInfoId,
                TaskStatus = taskAssignment.TaskStatus,
                Percent = taskAssignment.Percent,
                DateCreated = taskAssignment.DateCreated,
                LastModified = taskAssignment.LastModified,
                CreatedBy = taskAssignment.CreatedBy,
                ModifiedBy = taskAssignment.ModifiedBy
            });

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult TaskAssignments_Create([DataSourceRequest]DataSourceRequest request, TaskAssignment TaskAssignment, int id)
        {
            if (ModelState.IsValid)
            {
                var entity = (TaskAssignment)this.GetObject(TaskAssignment, true, id);
                db.TaskAssignments.Add(entity);
                db.SaveChanges();
                TaskAssignment.TaskAssignmentId = entity.TaskAssignmentId;
            }

            return Json(new[] { TaskAssignment }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult TaskAssignments_Update([DataSourceRequest]DataSourceRequest request, TaskAssignment TaskAssignment)
        {
            if (ModelState.IsValid)
            {
                var projectCount = db.TaskAssignments.Where(q => q.ProjectInfoId == TaskAssignment.ProjectInfoId)
                    .Where(q => q.TaskStatus != PMTaskStatus.Finished).Count();
                if(projectCount==1 && TaskAssignment.TaskStatus == PMTaskStatus.Finished)
                {
                    var project = db.ProjectInfos.Find(TaskAssignment.ProjectInfoId);
                    project.ProjectStatus = ProjectStatuses.Finished;
                    db.ProjectInfos.Attach(project);
                    db.Entry(project).State = EntityState.Modified;
                }
                var entity = (TaskAssignment)this.GetObject(TaskAssignment, false);

                db.TaskAssignments.Attach(entity);
                db.Entry(entity).State = EntityState.Modified;
                db.SaveChanges();
            }

            return Json(new[] { TaskAssignment }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult TaskAssignments_Destroy([DataSourceRequest]DataSourceRequest request, TaskAssignment TaskAssignment)
        {

            if (ModelState.IsValid)
            {
                var entity = (TaskAssignment)this.GetObject(TaskAssignment, false);

                db.TaskAssignments.Attach(entity);
                db.TaskAssignments.Remove(entity);
                db.SaveChanges();
            }

            return Json(new[] { TaskAssignment }.ToDataSourceResult(request, ModelState));
        }

        private object GetObject(TaskAssignment taskAssignment, bool status, int id = 0)
        {
            if (status)
            {
                taskAssignment.ProjectInfoId = id;
            }
            var entity = new TaskAssignment
            {
                TaskAssignmentId = taskAssignment.TaskAssignmentId,
                ProjectTaskId = taskAssignment.ProjectTaskId,
                ProjectInfoId = taskAssignment.ProjectInfoId,
                Percent = taskAssignment.Percent,
                TaskStatus = taskAssignment.TaskStatus,
                DateCreated = taskAssignment.DateCreated,
                LastModified = taskAssignment.LastModified,
                CreatedBy = taskAssignment.CreatedBy,
                ModifiedBy = taskAssignment.ModifiedBy

            };
            return entity;
        }
        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}
