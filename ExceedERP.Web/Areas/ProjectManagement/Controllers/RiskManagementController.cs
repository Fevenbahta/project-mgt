using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using ExceedERP.Core.Domain.ProjectManagement;
using ExceedERP.DataAccess.Context;
using ExceedERP.ApplicationServices.ProjectManagement.Setup;
using System;

namespace ExceedERP.Web.Areas.ProjectManagement.Controllers
{
    // [AuthorizeRoles(ProjectManagementRole.ProjectManagementEmployee)]
    public class RiskManagementController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();
        private readonly IRiskCategoryLookupService _riskCatSvc = new RiskCategoryLookupService();

        public ActionResult Index()
        {
            ViewData["Projects"]          = db.ProjectInfos.ToList();
            ViewData["RiskCategoryLookups"] = _riskCatSvc.GetAll().Where(r => r.IsActive).ToList();
            return View();
        }

        public ActionResult RiskManagement_Read([DataSourceRequest]DataSourceRequest request, int id = 0)
        {
            IQueryable<RiskManagement> riskmanagements = id > 0 ? db.RiskManagements.Where(q=>q.ProjectInfoId ==id) : db.RiskManagements;
            DataSourceResult result = riskmanagements.ToDataSourceResult(request, riskManagement => new {
                RiskManagementId = riskManagement.RiskManagementId,
                ProjectInfoId = riskManagement.ProjectInfoId,
                Risk = riskManagement.Risk,
                MitigationPlan = riskManagement.MitigationPlan,
                ContigencyPlan = riskManagement.ContigencyPlan,
                RiskCategoryLookupId = riskManagement.RiskCategoryLookupId,
                RiskStatus = riskManagement.RiskStatus,
                RiskSummary = riskManagement.RiskSummary,
                RiskStartDate = riskManagement.RiskStartDate,
                RiskEndDate = riskManagement.RiskEndDate,
                EmployeeId = riskManagement.EmployeeId,
                DateCreated = riskManagement.DateCreated,
                LastModified = riskManagement.LastModified,
                CreatedBy = riskManagement.CreatedBy,
                ModifiedBy = riskManagement.ModifiedBy
            });

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult RiskManagement_Create([DataSourceRequest]DataSourceRequest request, RiskManagement riskManagement, int id = 0)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Determine the project ID
                    int effectiveProjectInfoId = id > 0 ? id : riskManagement.ProjectInfoId;

                    // Validate project ID
                    if (effectiveProjectInfoId <= 0)
                    {
                        ModelState.AddModelError("ProjectInfoId", "Please select a project.");
                        return Json(new[] { riskManagement }.ToDataSourceResult(request, ModelState));
                    }

                    // Create new RiskManagement entity
                    var entity = new RiskManagement
                    {
                        ProjectInfoId = effectiveProjectInfoId,

                        Risk = riskManagement.Risk,

                        MitigationPlan = riskManagement.MitigationPlan,

                        ContigencyPlan = riskManagement.ContigencyPlan,


                        RiskCategoryLookupId = riskManagement.RiskCategoryLookupId,


                        RiskStatus =
        riskManagement.RiskStatus,


                        RiskSummary =
        riskManagement.RiskSummary,


                        RiskStartDate =
        riskManagement.RiskStartDate,


                        RiskEndDate =
        riskManagement.RiskEndDate,


                        EmployeeId =
        riskManagement.EmployeeId,


                        // fix date problem
                        IdentifiedDate = DateTime.Now,


                        IdentifiedBy =
        User.Identity.Name,


                        DateCreated =
        DateTime.Now,


                        LastModified =
        DateTime.Now,


                        CreatedBy =
        User.Identity.Name,


                        ModifiedBy =
        User.Identity.Name
                    };
                    using (var dbContextTransaction = db.Database.BeginTransaction())
                    {
                        db.RiskManagements.Add(entity);
                        db.SaveChanges();

                        // Create RiskAssignment
                        var riskAssignment = new RiskAssignment
                        {
                            ProjectInfoId = effectiveProjectInfoId,
                            RiskManagementId = entity.RiskManagementId,
                            RiskStatus = RiskStatuses.OnProgress,
                            Percent = 0,
                            DateCreated = DateTime.Now,
                            LastModified = DateTime.Now,
                            CreatedBy = User.Identity.Name,
                            ModifiedBy = User.Identity.Name
                        };
                        db.RiskAssignments.Add(riskAssignment);
                        db.SaveChanges();

                        dbContextTransaction.Commit();
                    }

                    riskManagement.RiskManagementId = entity.RiskManagementId;
                    riskManagement.ProjectInfoId = entity.ProjectInfoId;

                    return Json(new[] { riskManagement }.ToDataSourceResult(request, ModelState));
                }
                catch (Exception ex)
                {
                    string error = ex.Message;

                    if (ex.InnerException != null)
                    {
                        error += " | INNER: " + ex.InnerException.Message;

                        if (ex.InnerException.InnerException != null)
                        {
                            error += " | SQL: " + ex.InnerException.InnerException.Message;
                        }
                    }

                    ModelState.AddModelError("", error);

                    return Json(
                        new[] { riskManagement }
                        .ToDataSourceResult(request, ModelState)
                    );
                }
            }

            return Json(new[] { riskManagement }.ToDataSourceResult(request, ModelState));
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult RiskManagement_Update([DataSourceRequest]DataSourceRequest request, RiskManagement RiskManagement)
        {
            if (ModelState.IsValid)
            {
                var entity = (RiskManagement)this.GetObject(RiskManagement, false);

                db.RiskManagements.Attach(entity);
                db.Entry(entity).State = EntityState.Modified;
                db.SaveChanges();
            }

            return Json(new[] { RiskManagement }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult RiskManagement_Destroy([DataSourceRequest]DataSourceRequest request, RiskManagement RiskManagement)
        {

            if (ModelState.IsValid)
            {
                var entity = (RiskManagement)this.GetObject(RiskManagement,false);

                db.RiskManagements.Attach(entity);
                db.RiskManagements.Remove(entity);
                db.SaveChanges();
            }

            return Json(new[] { RiskManagement }.ToDataSourceResult(request, ModelState));
        }

        private object GetObject(RiskManagement riskManagement, bool status, int id=0)
        {

            if (status)
            {
                riskManagement.ProjectInfoId = id;
            }
            var entity = new RiskManagement
            {
                RiskManagementId = riskManagement.RiskManagementId,
                ProjectInfoId = riskManagement.ProjectInfoId,
                Risk = riskManagement.Risk,
                MitigationPlan = riskManagement.MitigationPlan,
                ContigencyPlan = riskManagement.ContigencyPlan,
                RiskCategoryLookupId = riskManagement.RiskCategoryLookupId,
                RiskStatus = riskManagement.RiskStatus,
                RiskSummary = riskManagement.RiskSummary,
                RiskStartDate = riskManagement.RiskStartDate,
                RiskEndDate = riskManagement.RiskEndDate,
                EmployeeId = riskManagement.EmployeeId,
                DateCreated = riskManagement.DateCreated,
                LastModified = riskManagement.LastModified,
                CreatedBy = riskManagement.CreatedBy,
                ModifiedBy = riskManagement.ModifiedBy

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
