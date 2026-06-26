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
    public class ProjectTaskController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();

        public ActionResult Index()
        {
            return View();
        }
        public JsonResult GetProjectTasks(int id)
        {
            var ProjectTask = db.ProjectTasks.Where(q => q.ProjectInfoId == id).ToList();
            return Json(ProjectTask,JsonRequestBehavior.AllowGet);

        }
        public ActionResult ProjectTasks_Read([DataSourceRequest]DataSourceRequest request, int id = 0)
        {
            IQueryable<ProjectTask> ProjectTask = id > 0 ? db.ProjectTasks.Where(q=>q.ProjectInfoId == id) : db.ProjectTasks;
            DataSourceResult result = ProjectTask.ToDataSourceResult(request, task => new {
                ProjectTaskId = task.ProjectTaskId,
                ProjectInfoId = task.ProjectInfoId,
                TaskName = task.TaskName,
                TaskCode = task.TaskCode,
                TaskStartDate = task.TaskStartDate,
                TaskEndDate = task.TaskEndDate,
                EmployeeId = task.EmployeeId,
                TaskDescription = task.TaskDescription,
                DateCreated = task.DateCreated,
                LastModified = task.LastModified,
                CreatedBy = task.CreatedBy,
                ModifiedBy = task.ModifiedBy
            });

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ProjectTasks_Create([DataSourceRequest]DataSourceRequest request, ProjectTask ProjectTask, int id)
        {
            if (ModelState.IsValid)
            {
                var entity = (ProjectTask)this.GetObject(ProjectTask, true, id);
                TaskAssignment taskAssignment = new TaskAssignment();
                var project = db.ProjectInfos.Find(id);
               
                db.ProjectTasks.Add(entity);
                using (var dbContextTransaction = db.Database.BeginTransaction())
                {
                    db.SaveChanges();
                    taskAssignment.ProjectInfoId = id;
                   taskAssignment.ProjectTaskId = entity.ProjectTaskId;
                    taskAssignment.TaskStatus = PMTaskStatus.New;
                    project.ProjectStatus = ProjectStatuses.Started;
                    if(project!=null)
                    {
                        project.ProjectStatus = ProjectStatuses.Started;
                        db.ProjectInfos.Attach(project);
                        db.Entry(project).State = EntityState.Modified;
                    }
                    
                    taskAssignment.Percent = 0;
                    db.TaskAssignments.Add(taskAssignment);
                    db.SaveChanges();
                    dbContextTransaction.Commit();

                }


                ProjectTask.ProjectTaskId = entity.ProjectTaskId;
            }

            return Json(new[] { ProjectTask }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProjectTasks_Update([DataSourceRequest]DataSourceRequest request, ProjectTask ProjectTask)
        {
            if (ModelState.IsValid)
            {
                var entity = (ProjectTask)this.GetObject(ProjectTask, false);

                db.ProjectTasks.Attach(entity);
                db.Entry(entity).State = EntityState.Modified;
                db.SaveChanges();
            }

            return Json(new[] { ProjectTask }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProjectTasks_Destroy([DataSourceRequest]DataSourceRequest request, ProjectTask ProjectTask)
        {

            if (ModelState.IsValid)
            {
                var entity = (ProjectTask)this.GetObject(ProjectTask, false);

                db.ProjectTasks.Attach(entity);
                db.ProjectTasks.Remove(entity);
                db.SaveChanges();
            }

            return Json(new[] { ProjectTask }.ToDataSourceResult(request, ModelState));
        }

        private object GetObject(ProjectTask task, bool status, int id = 0)
        {
            if (status)
            {
                task.ProjectInfoId = id;
            }
            var entity = new ProjectTask
            {
                ProjectTaskId = task.ProjectTaskId,
                ProjectInfoId = task.ProjectInfoId,
                TaskName = task.TaskName,
                TaskCode = task.TaskCode,
                TaskStartDate = task.TaskStartDate,
                TaskEndDate = task.TaskEndDate,
                EmployeeId = task.EmployeeId,
                TaskDescription = task.TaskDescription,
                DateCreated = task.DateCreated,
                LastModified = task.LastModified,
                CreatedBy = task.CreatedBy,
                ModifiedBy = task.ModifiedBy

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
