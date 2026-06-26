using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using ExceedERP.Core.Domain.ProjectManagement;
using ExceedERP.DataAccess.Context;
using ExceedERP.ApplicationServices.ProjectManagement.Setup;

namespace ExceedERP.Web.Areas.ProjectManagement.Controllers
{
    // [AuthorizeRoles(ProjectManagementRole.ProjectManagementEmployee)]
    public class WbsEstimateController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();
        private readonly ICostCategoryService _costCatSvc = new CostCategoryService();

        public ActionResult Index()
        {
            ViewData["Projects"]       = db.ProjectInfos.ToList();
            ViewData["WbsElements"]    = db.WbsElements.ToList();
            ViewData["CostCategories"] = _costCatSvc.GetAll().Where(c => c.IsActive).ToList();
            return View();
        }

        public ActionResult WbsEstimate_Read([DataSourceRequest]DataSourceRequest request, int id = 0)
        {
            IQueryable<WbsEstimate> wbsEstimates = id > 0 ? db.WbsEstimates.Where(q => q.WbsElementId == id) : db.WbsEstimates;

            DataSourceResult result = wbsEstimates.ToDataSourceResult(request, wbsEstimate => new
            {
                WbsEstimateId = wbsEstimate.WbsEstimateId,
                WbsElementId = wbsEstimate.WbsElementId,
                ItemDescription = wbsEstimate.ItemDescription,
                ResourceType = wbsEstimate.ResourceType,
                CostCategoryId = wbsEstimate.CostCategoryId,
                Unit = wbsEstimate.Unit,
                Quantity = wbsEstimate.Quantity,
                Rate = wbsEstimate.Rate,
                EstimatedAmount = wbsEstimate.EstimatedAmount,
                DateCreated = wbsEstimate.DateCreated,
                LastModified = wbsEstimate.LastModified,
                CreatedBy = wbsEstimate.CreatedBy,
                ModifiedBy = wbsEstimate.ModifiedBy
            });

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult WbsEstimate_Create([DataSourceRequest]DataSourceRequest request, WbsEstimate wbsEstimate, int id = 0)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    int effectiveWbsElementId = id > 0 ? id : wbsEstimate.WbsElementId;

                    if (effectiveWbsElementId <= 0)
                    {
                        ModelState.AddModelError("WbsElementId", "Please select a WBS element.");
                        return Json(new[] { wbsEstimate }.ToDataSourceResult(request, ModelState));
                    }

                    // Resolve project from WBS element
                    var wbsElement = db.WbsElements.Find(effectiveWbsElementId);
                    if (wbsElement == null)
                    {
                        ModelState.AddModelError("WbsElementId", "WBS element not found.");
                        return Json(new[] { wbsEstimate }.ToDataSourceResult(request, ModelState));
                    }

                    decimal newItemAmount = wbsEstimate.Quantity * wbsEstimate.Rate;

                    // Validate that adding this estimate does not exceed the project's agreed price
                    var agreementError = ValidateEstimateAgainstAgreement(wbsElement.ProjectInfoId, newItemAmount, excludeEstimateId: null);
                    if (agreementError != null)
                    {
                        ModelState.AddModelError("EstimatedAmount", agreementError);
                        return Json(new[] { wbsEstimate }.ToDataSourceResult(request, ModelState));
                    }

                    var entity = (WbsEstimate)GetObject(wbsEstimate);
                    entity.WbsElementId = effectiveWbsElementId;
                    entity.EstimatedAmount = newItemAmount;
                    entity.DateCreated = DateTime.Now;
                    entity.LastModified = DateTime.Now;
                    entity.CreatedBy = User.Identity.Name;
                    entity.ModifiedBy = User.Identity.Name;

                    db.WbsEstimates.Add(entity);
                    db.SaveChanges();

                    wbsEstimate.WbsEstimateId = entity.WbsEstimateId;
                    wbsEstimate.WbsElementId = entity.WbsElementId;
                    wbsEstimate.EstimatedAmount = entity.EstimatedAmount;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            return Json(new[] { wbsEstimate }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult WbsEstimate_Update([DataSourceRequest]DataSourceRequest request, WbsEstimate wbsEstimate)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var existing = db.WbsEstimates.Find(wbsEstimate.WbsEstimateId);
                    if (existing == null)
                    {
                        ModelState.AddModelError("", "Estimate not found.");
                        return Json(new[] { wbsEstimate }.ToDataSourceResult(request, ModelState));
                    }

                    var wbsElement = db.WbsElements.Find(existing.WbsElementId);
                    decimal newItemAmount = wbsEstimate.Quantity * wbsEstimate.Rate;

                    // Validate against agreement, excluding this record's current amount
                    var agreementError = ValidateEstimateAgainstAgreement(wbsElement.ProjectInfoId, newItemAmount, excludeEstimateId: wbsEstimate.WbsEstimateId);
                    if (agreementError != null)
                    {
                        ModelState.AddModelError("EstimatedAmount", agreementError);
                        return Json(new[] { wbsEstimate }.ToDataSourceResult(request, ModelState));
                    }

                    var entity = (WbsEstimate)GetObject(wbsEstimate);
                    entity.EstimatedAmount = newItemAmount;
                    entity.LastModified = DateTime.Now;
                    entity.ModifiedBy = User.Identity.Name;

                    db.WbsEstimates.Attach(entity);
                    db.Entry(entity).State = EntityState.Modified;
                    db.Entry(entity).Property(p => p.DateCreated).IsModified = false;
                    db.Entry(entity).Property(p => p.CreatedBy).IsModified = false;
                    db.SaveChanges();

                    wbsEstimate.EstimatedAmount = entity.EstimatedAmount;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            return Json(new[] { wbsEstimate }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult WbsEstimate_Destroy([DataSourceRequest]DataSourceRequest request, WbsEstimate wbsEstimate)
        {
            if (ModelState.IsValid)
            {
                var entity = db.WbsEstimates.Find(wbsEstimate.WbsEstimateId);
                if (entity != null)
                {
                    db.WbsEstimates.Remove(entity);
                    db.SaveChanges();
                }
            }

            return Json(new[] { wbsEstimate }.ToDataSourceResult(request, ModelState));
        }

        /// <summary>
        /// Returns null if the new amount is within the agreed price ceiling, 
        /// or an error message string if the total would exceed it.
        /// Pass excludeEstimateId when updating so the existing row's amount is excluded from the running total.
        /// </summary>
        private string ValidateEstimateAgainstAgreement(int projectInfoId, decimal newAmount, int? excludeEstimateId)
        {
            var agreement = db.ProjectAgreements.FirstOrDefault(a => a.ProjectInfoId == projectInfoId);
            if (agreement == null)
                return null; // No agreement yet — allow entry; the UI already warns the user.

            var wbsElementIds = db.WbsElements
                .Where(w => w.ProjectInfoId == projectInfoId)
                .Select(w => w.WbsElementId)
                .ToList();

            var currentTotal = db.WbsEstimates
                .Where(e => wbsElementIds.Contains(e.WbsElementId)
                         && (excludeEstimateId == null || e.WbsEstimateId != excludeEstimateId))
                .Select(e => (decimal?)e.EstimatedAmount)
                .Sum() ?? 0m;

            decimal projectedTotal = currentTotal + newAmount;

            if (projectedTotal > agreement.AgreedPrice)
            {
                return string.Format(
                    "Total estimates ({0:N2}) would exceed the project agreed price ({1:N2} {2}). " +
                    "Current running total: {3:N2}. This item: {4:N2}.",
                    projectedTotal, agreement.AgreedPrice, agreement.Currency,
                    currentTotal, newAmount);
            }

            return null;
        }

        private object GetObject(WbsEstimate wbsEstimate)
        {
            var entity = new WbsEstimate
            {
                WbsEstimateId = wbsEstimate.WbsEstimateId,
                WbsElementId = wbsEstimate.WbsElementId,
                ItemDescription = wbsEstimate.ItemDescription,
                ResourceType = wbsEstimate.ResourceType,
                CostCategoryId = wbsEstimate.CostCategoryId,
                Unit = wbsEstimate.Unit,
                Quantity = wbsEstimate.Quantity,
                Rate = wbsEstimate.Rate,
                EstimatedAmount = wbsEstimate.EstimatedAmount,
                DateCreated = wbsEstimate.DateCreated,
                LastModified = wbsEstimate.LastModified,
                CreatedBy = wbsEstimate.CreatedBy,
                ModifiedBy = wbsEstimate.ModifiedBy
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
