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
    public class RiskAssignmentController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();

        public ActionResult Index()
        {
            return View();
        }
      
        public ActionResult RiskAssignments_Read([DataSourceRequest]DataSourceRequest request, int id = 0)
        {
            IQueryable<RiskAssignment> riskAssignments = id > 0 ? db.RiskAssignments.Where(q=>q.ProjectInfoId == id) : db.RiskAssignments;
            DataSourceResult result = riskAssignments.ToDataSourceResult(request, riskAssignment => new {
                RiskAssignmentId = riskAssignment.RiskAssignmentId,
                RiskManagementId = riskAssignment.RiskManagementId,
                ProjectInfoId = riskAssignment.ProjectInfoId,
                RiskStatus = riskAssignment.RiskStatus,
                Percent = riskAssignment.Percent,
                DateCreated = riskAssignment.DateCreated,
                LastModified = riskAssignment.LastModified,
                CreatedBy = riskAssignment.CreatedBy,
                ModifiedBy = riskAssignment.ModifiedBy
            });

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult RiskAssignments_Create([DataSourceRequest]DataSourceRequest request, RiskAssignment RiskAssignment, int id)
        {
            if (ModelState.IsValid)
            {
                var entity = (RiskAssignment)this.GetObject(RiskAssignment, true, id);
                db.RiskAssignments.Add(entity);
                db.SaveChanges();
                RiskAssignment.RiskAssignmentId = entity.RiskAssignmentId;
            }

            return Json(new[] { RiskAssignment }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult RiskAssignments_Update([DataSourceRequest]DataSourceRequest request, RiskAssignment RiskAssignment)
        {
            if (ModelState.IsValid)
            {
                var projectCount = db.RiskAssignments.Where(q => q.ProjectInfoId == RiskAssignment.ProjectInfoId)
                    .Where(q => q.RiskStatus != RiskStatuses.Closed).Count();
                if(projectCount==1 && RiskAssignment.RiskStatus == RiskStatuses.Closed)
                {
                    var project = db.ProjectInfos.Find(RiskAssignment.ProjectInfoId);
                    project.ProjectStatus = ProjectStatuses.Finished;
                    db.ProjectInfos.Attach(project);
                    db.Entry(project).State = EntityState.Modified;
                }
                var entity = (RiskAssignment)this.GetObject(RiskAssignment, false);

                db.RiskAssignments.Attach(entity);
                db.Entry(entity).State = EntityState.Modified;
                db.SaveChanges();
            }

            return Json(new[] { RiskAssignment }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult RiskAssignments_Destroy([DataSourceRequest]DataSourceRequest request, RiskAssignment RiskAssignment)
        {

            if (ModelState.IsValid)
            {
                var entity = (RiskAssignment)this.GetObject(RiskAssignment, false);

                db.RiskAssignments.Attach(entity);
                db.RiskAssignments.Remove(entity);
                db.SaveChanges();
            }

            return Json(new[] { RiskAssignment }.ToDataSourceResult(request, ModelState));
        }

        private object GetObject(RiskAssignment riskAssignment, bool status, int id = 0)
        {
            if (status)
            {
                riskAssignment.ProjectInfoId = id;
            }
            var entity = new RiskAssignment
            {
                RiskAssignmentId = riskAssignment.RiskAssignmentId,
                RiskManagementId = riskAssignment.RiskManagementId,
                ProjectInfoId = riskAssignment.ProjectInfoId,
                Percent = riskAssignment.Percent,
                RiskStatus = riskAssignment.RiskStatus,
                DateCreated = riskAssignment.DateCreated,
                LastModified = riskAssignment.LastModified,
                CreatedBy = riskAssignment.CreatedBy,
                ModifiedBy = riskAssignment.ModifiedBy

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
