using ExceedERP.ApplicationServices.ProjectManagement.Setup;
using ExceedERP.Core.Domain.ProjectManagement.Setup;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;
using System.Linq;
using System.Web.Mvc;

namespace ExceedERP.Web.Areas.ProjectManagement.Controllers.Setup
{
    /// <summary>
    ///   Single controller handling ALL setup groups (RAD MOTI_RAD_PM_SYSTEM_SETUP Groups 1-6).
    ///   Each group has an Index action + CRUD data-source actions for the Kendo Grid.
    /// </summary>
    public class ProjectSetupController : Controller
    {
        // ── service instances ─────────────────────────────────────────────────
        private readonly IProjectParameterService _paramSvc = new ProjectParameterService();
        private readonly IProjectTypeLookupService _typeSvc = new ProjectTypeLookupService();
        private readonly IProjectCategoryService _catSvc = new ProjectCategoryService();
        private readonly ICostCategoryService _costSvc = new CostCategoryService();
        private readonly IBillingTypeLookupService _billSvc = new BillingTypeLookupService();
        private readonly IRiskCategoryLookupService _riskCatSvc = new RiskCategoryLookupService();
        private readonly IIssueCategoryLookupService _issCatSvc = new IssueCategoryLookupService();
        private readonly IProgressThresholdService _thrSvc = new ProgressThresholdService();
        private readonly IDocumentTypeLookupService _docTypeSvc = new DocumentTypeLookupService();

        // ══════════════════════════════════════════════════════════════════════
        // INDEX — unified setup dashboard
        // ══════════════════════════════════════════════════════════════════════
        public ActionResult Index()
        {
            ViewBag.Parameter = _paramSvc.Get();
            return View();
        }

        // ══════════════════════════════════════════════════════════════════════
        // GROUP 1 — Project Parameter  (single-row save)
        // ══════════════════════════════════════════════════════════════════════
        [HttpPost]
        public ActionResult SaveParameter(ProjectParameter model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Validation failed." });

            model.ModifiedBy = User.Identity.Name;
            model.LastModified = DateTime.Now;
            _paramSvc.Save(model);
            return Json(new { success = true });
        }

        // ✅ GET DEFAULT PARAMETERS FOR PROJECT CREATION
        public JsonResult GetDefaultParameters()
        {
            var param = _paramSvc.Get() ?? new ProjectParameter();
            return Json(new
            {
                defaultStatus = (int)param.DefaultProjectStatus,
                defaultPriority = (int)param.DefaultPriority,
                progressMethod = (int)param.ProgressCalculationMethod,
                autoClose = param.AutoCloseActivities,
                allowBaselineRevision = param.AllowBaselineRevision
            }, JsonRequestBehavior.AllowGet);
        }

        // ══════════════════════════════════════════════════════════════════════
        // GROUP 2 — Project Type Lookup
        // ══════════════════════════════════════════════════════════════════════
        public ActionResult ProjectType_Read([DataSourceRequest] DataSourceRequest request)
            => Json(db_ProjectTypeLookups().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        private System.Linq.IQueryable<ProjectTypeLookup> db_ProjectTypeLookups()
            => _typeSvc.GetAll().AsQueryable();

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProjectType_Create([DataSourceRequest] DataSourceRequest request, ProjectTypeLookup entity)
        {
            if (ModelState.IsValid)
            {
                entity.CreatedBy = entity.ModifiedBy = User.Identity.Name;
                entity.DateCreated = entity.LastModified = DateTime.Now;
                _typeSvc.Insert(entity);
            }
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProjectType_Update([DataSourceRequest] DataSourceRequest request, ProjectTypeLookup entity)
        {
            if (ModelState.IsValid)
            {
                entity.ModifiedBy = User.Identity.Name;
                entity.LastModified = DateTime.Now;
                _typeSvc.Update(entity);
            }
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProjectType_Destroy([DataSourceRequest] DataSourceRequest request, ProjectTypeLookup entity)
        {
            if (ModelState.IsValid) _typeSvc.Delete(entity);
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        // ══════════════════════════════════════════════════════════════════════
        // GROUP 2 — Project Category
        // ══════════════════════════════════════════════════════════════════════
        public ActionResult ProjectCategory_Read([DataSourceRequest] DataSourceRequest request)
            => Json(_catSvc.GetAll().AsQueryable().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProjectCategory_Create([DataSourceRequest] DataSourceRequest request, ProjectCategory entity)
        {
            if (ModelState.IsValid)
            {
                entity.CreatedBy = entity.ModifiedBy = User.Identity.Name;
                entity.DateCreated = entity.LastModified = DateTime.Now;
                _catSvc.Insert(entity);
            }
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProjectCategory_Update([DataSourceRequest] DataSourceRequest request, ProjectCategory entity)
        {
            if (ModelState.IsValid) { entity.ModifiedBy = User.Identity.Name; entity.LastModified = DateTime.Now; _catSvc.Update(entity); }
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProjectCategory_Destroy([DataSourceRequest] DataSourceRequest request, ProjectCategory entity)
        {
            if (ModelState.IsValid) _catSvc.Delete(entity);
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        // ══════════════════════════════════════════════════════════════════════
        // GROUP 3 — Cost Category
        // ══════════════════════════════════════════════════════════════════════
        public ActionResult CostCategory_Read([DataSourceRequest] DataSourceRequest request)
            => Json(_costSvc.GetAll().AsQueryable().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult CostCategory_Create([DataSourceRequest] DataSourceRequest request, CostCategory entity)
        {
            if (ModelState.IsValid)
            {
                entity.CreatedBy = entity.ModifiedBy = User.Identity.Name;
                entity.DateCreated = entity.LastModified = DateTime.Now;
                _costSvc.Insert(entity);
            }
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult CostCategory_Update([DataSourceRequest] DataSourceRequest request, CostCategory entity)
        {
            if (ModelState.IsValid) { entity.ModifiedBy = User.Identity.Name; entity.LastModified = DateTime.Now; _costSvc.Update(entity); }
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult CostCategory_Destroy([DataSourceRequest] DataSourceRequest request, CostCategory entity)
        {
            if (ModelState.IsValid) _costSvc.Delete(entity);
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        // ══════════════════════════════════════════════════════════════════════
        // GROUP 3 — Billing Type Lookup
        // ══════════════════════════════════════════════════════════════════════
        public ActionResult BillingType_Read([DataSourceRequest] DataSourceRequest request)
            => Json(_billSvc.GetAll().AsQueryable().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult BillingType_Create([DataSourceRequest] DataSourceRequest request, BillingTypeLookup entity)
        {
            if (ModelState.IsValid)
            {
                entity.CreatedBy = entity.ModifiedBy = User.Identity.Name;
                entity.DateCreated = entity.LastModified = DateTime.Now;
                _billSvc.Insert(entity);
            }
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult BillingType_Update([DataSourceRequest] DataSourceRequest request, BillingTypeLookup entity)
        {
            if (ModelState.IsValid) { entity.ModifiedBy = User.Identity.Name; entity.LastModified = DateTime.Now; _billSvc.Update(entity); }
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult BillingType_Destroy([DataSourceRequest] DataSourceRequest request, BillingTypeLookup entity)
        {
            if (ModelState.IsValid) _billSvc.Delete(entity);
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        // ══════════════════════════════════════════════════════════════════════
        // GROUP 4 — Risk Category Lookup
        // ══════════════════════════════════════════════════════════════════════
        public ActionResult RiskCategory_Read([DataSourceRequest] DataSourceRequest request)
            => Json(_riskCatSvc.GetAll().AsQueryable().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult RiskCategory_Create([DataSourceRequest] DataSourceRequest request, RiskCategoryLookup entity)
        {
            if (ModelState.IsValid)
            {
                entity.CreatedBy = entity.ModifiedBy = User.Identity.Name;
                entity.DateCreated = entity.LastModified = DateTime.Now;
                _riskCatSvc.Insert(entity);
            }
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult RiskCategory_Update([DataSourceRequest] DataSourceRequest request, RiskCategoryLookup entity)
        {
            if (ModelState.IsValid) { entity.ModifiedBy = User.Identity.Name; entity.LastModified = DateTime.Now; _riskCatSvc.Update(entity); }
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult RiskCategory_Destroy([DataSourceRequest] DataSourceRequest request, RiskCategoryLookup entity)
        {
            if (ModelState.IsValid) _riskCatSvc.Delete(entity);
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        // ══════════════════════════════════════════════════════════════════════
        // GROUP 4 — Issue Category Lookup
        // ══════════════════════════════════════════════════════════════════════
        public ActionResult IssueCategory_Read([DataSourceRequest] DataSourceRequest request)
            => Json(_issCatSvc.GetAll().AsQueryable().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult IssueCategory_Create([DataSourceRequest] DataSourceRequest request, IssueCategoryLookup entity)
        {
            if (ModelState.IsValid)
            {
                entity.CreatedBy = entity.ModifiedBy = User.Identity.Name;
                entity.DateCreated = entity.LastModified = DateTime.Now;
                _issCatSvc.Insert(entity);
            }
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult IssueCategory_Update([DataSourceRequest] DataSourceRequest request, IssueCategoryLookup entity)
        {
            if (ModelState.IsValid) { entity.ModifiedBy = User.Identity.Name; entity.LastModified = DateTime.Now; _issCatSvc.Update(entity); }
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult IssueCategory_Destroy([DataSourceRequest] DataSourceRequest request, IssueCategoryLookup entity)
        {
            if (ModelState.IsValid) _issCatSvc.Delete(entity);
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        // ══════════════════════════════════════════════════════════════════════
        // GROUP 5 — Progress Threshold
        // ══════════════════════════════════════════════════════════════════════
        public ActionResult ProgressThreshold_Read([DataSourceRequest] DataSourceRequest request)
            => Json(_thrSvc.GetAll().AsQueryable().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProgressThreshold_Create([DataSourceRequest] DataSourceRequest request, ProgressThreshold entity)
        {
            if (ModelState.IsValid)
            {
                entity.CreatedBy = entity.ModifiedBy = User.Identity.Name;
                entity.DateCreated = entity.LastModified = DateTime.Now;
                _thrSvc.Insert(entity);
            }
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProgressThreshold_Update([DataSourceRequest] DataSourceRequest request, ProgressThreshold entity)
        {
            if (ModelState.IsValid) { entity.ModifiedBy = User.Identity.Name; entity.LastModified = DateTime.Now; _thrSvc.Update(entity); }
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProgressThreshold_Destroy([DataSourceRequest] DataSourceRequest request, ProgressThreshold entity)
        {
            if (ModelState.IsValid) _thrSvc.Delete(entity);
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        // ══════════════════════════════════════════════════════════════════════
        // GROUP 6 — Document Type Lookup
        // ══════════════════════════════════════════════════════════════════════
        public ActionResult DocumentType_Read([DataSourceRequest] DataSourceRequest request)
            => Json(_docTypeSvc.GetAll().AsQueryable().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult DocumentType_Create([DataSourceRequest] DataSourceRequest request, DocumentTypeLookup entity)
        {
            if (ModelState.IsValid)
            {
                entity.CreatedBy = entity.ModifiedBy = User.Identity.Name;
                entity.DateCreated = entity.LastModified = DateTime.Now;
                _docTypeSvc.Insert(entity);
            }
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult DocumentType_Update([DataSourceRequest] DataSourceRequest request, DocumentTypeLookup entity)
        {
            if (ModelState.IsValid) { entity.ModifiedBy = User.Identity.Name; entity.LastModified = DateTime.Now; _docTypeSvc.Update(entity); }
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult DocumentType_Destroy([DataSourceRequest] DataSourceRequest request, DocumentTypeLookup entity)
        {
            if (ModelState.IsValid) _docTypeSvc.Delete(entity);
            return Json(new[] { entity }.ToDataSourceResult(request, ModelState));
        }

        // ── JSON helpers used by other controllers ────────────────────────────
        public JsonResult GetProjectTypes()
            => Json(_typeSvc.GetAll().Where(t => t.IsActive)
                            .Select(t => new { t.ProjectTypeLookupId, t.Description }),
                    JsonRequestBehavior.AllowGet);

        public JsonResult GetProjectCategories()
            => Json(_catSvc.GetAll().Where(t => t.IsActive)
                            .Select(t => new { t.ProjectCategoryId, t.Description }),
                    JsonRequestBehavior.AllowGet);

        public JsonResult GetCostCategories()
            => Json(_costSvc.GetAll().Where(t => t.IsActive)
                            .Select(t => new { t.CostCategoryId, t.Description, t.CostCategoryType }),
                    JsonRequestBehavior.AllowGet);

        public JsonResult GetBillingTypes()
            => Json(_billSvc.GetAll().Where(t => t.IsActive)
                            .Select(t => new { t.BillingTypeLookupId, t.Description }),
                    JsonRequestBehavior.AllowGet);

        public JsonResult GetRiskCategories()
            => Json(_riskCatSvc.GetAll().Where(t => t.IsActive)
                               .Select(t => new { t.RiskCategoryLookupId, t.Description }),
                    JsonRequestBehavior.AllowGet);

        public JsonResult GetIssueCategories()
            => Json(_issCatSvc.GetAll().Where(t => t.IsActive)
                              .Select(t => new { t.IssueCategoryLookupId, t.Description, t.SubCategory }),
                    JsonRequestBehavior.AllowGet);

        public JsonResult GetDocumentTypes()
            => Json(_docTypeSvc.GetAll().Where(t => t.IsActive)
                               .Select(t => new { t.DocumentTypeLookupId, t.Description }),
                    JsonRequestBehavior.AllowGet);
    }
}