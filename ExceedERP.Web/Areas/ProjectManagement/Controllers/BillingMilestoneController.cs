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
    public class BillingMilestoneController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();
        private readonly IBillingTypeLookupService _billTypeSvc = new BillingTypeLookupService();

        public ActionResult Index()
        {
            ViewData["Projects"]          = db.ProjectInfos.ToList();
            ViewData["WbsElements"]       = db.WbsElements.ToList();
            ViewData["BillingTypeLookups"] = _billTypeSvc.GetAll().Where(b => b.IsActive).ToList();
            return View();
        }

        public ActionResult BillingMilestone_Read([DataSourceRequest]DataSourceRequest request, int id = 0)
        {
            IQueryable<BillingMilestone> milestones = id > 0 ? db.BillingMilestones.Where(q => q.WbsElementId == id) : db.BillingMilestones;

            DataSourceResult result = milestones.ToDataSourceResult(request, milestone => new
            {
                BillingMilestoneId = milestone.BillingMilestoneId,
                WbsElementId = milestone.WbsElementId,
                MilestoneName = milestone.MilestoneName,
                MilestonePercent = milestone.MilestonePercent,
                MilestoneAmount = milestone.MilestoneAmount,
                DueDate = milestone.DueDate,
                Status = milestone.Status,
                DateCreated = milestone.DateCreated,
                LastModified = milestone.LastModified,
                CreatedBy = milestone.CreatedBy,
                ModifiedBy = milestone.ModifiedBy
            });

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult BillingMilestone_Create([DataSourceRequest]DataSourceRequest request, BillingMilestone billingMilestone, int id = 0)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    int effectiveWbsElementId = id > 0 ? id : billingMilestone.WbsElementId;

                    if (effectiveWbsElementId <= 0)
                    {
                        ModelState.AddModelError("WbsElementId", "Please select a WBS element.");
                        return Json(new[] { billingMilestone }.ToDataSourceResult(request, ModelState));
                    }

                    // Auto-compute MilestoneAmount from % if not supplied, using WBS estimate total
                    ResolveAmountAndPercent(billingMilestone, effectiveWbsElementId);

                    var entity = (BillingMilestone)GetObject(billingMilestone);
                    entity.WbsElementId = effectiveWbsElementId;
                    entity.DateCreated = DateTime.Now;
                    entity.LastModified = DateTime.Now;
                    entity.CreatedBy = User.Identity.Name;
                    entity.ModifiedBy = User.Identity.Name;

                    db.BillingMilestones.Add(entity);
                    db.SaveChanges();

                    billingMilestone.BillingMilestoneId = entity.BillingMilestoneId;
                    billingMilestone.WbsElementId = entity.WbsElementId;
                    billingMilestone.MilestoneAmount = entity.MilestoneAmount;
                    billingMilestone.MilestonePercent = entity.MilestonePercent;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            return Json(new[] { billingMilestone }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult BillingMilestone_Update([DataSourceRequest]DataSourceRequest request, BillingMilestone billingMilestone)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var existing = db.BillingMilestones.Find(billingMilestone.BillingMilestoneId);
                    if (existing == null)
                    {
                        ModelState.AddModelError("", "Milestone not found.");
                        return Json(new[] { billingMilestone }.ToDataSourceResult(request, ModelState));
                    }

                    ResolveAmountAndPercent(billingMilestone, billingMilestone.WbsElementId);

                    var entity = (BillingMilestone)GetObject(billingMilestone);
                    entity.LastModified = DateTime.Now;
                    entity.ModifiedBy = User.Identity.Name;

                    db.BillingMilestones.Attach(entity);
                    db.Entry(entity).State = EntityState.Modified;
                    db.Entry(entity).Property(p => p.DateCreated).IsModified = false;
                    db.Entry(entity).Property(p => p.CreatedBy).IsModified = false;
                    db.SaveChanges();

                    billingMilestone.MilestoneAmount = entity.MilestoneAmount;
                    billingMilestone.MilestonePercent = entity.MilestonePercent;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            return Json(new[] { billingMilestone }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult BillingMilestone_Destroy([DataSourceRequest]DataSourceRequest request, BillingMilestone billingMilestone)
        {
            if (ModelState.IsValid)
            {
                var entity = db.BillingMilestones.Find(billingMilestone.BillingMilestoneId);
                if (entity != null)
                {
                    db.BillingMilestones.Remove(entity);
                    db.SaveChanges();
                }
            }

            return Json(new[] { billingMilestone }.ToDataSourceResult(request, ModelState));
        }

        /// <summary>
        /// Derives MilestoneAmount from MilestonePercent (or vice-versa) using the
        /// WBS element's total estimate, which in turn must be within the project agreement.
        /// Rules:
        ///   1. If MilestoneAmount == 0 and MilestonePercent > 0  → compute amount from % × wbs estimate total
        ///   2. If MilestoneAmount > 0 and MilestonePercent == 0  → compute % = amount / wbs estimate total
        ///   3. If both provided                                   → keep them as-is (user overriding)
        /// </summary>
        private void ResolveAmountAndPercent(BillingMilestone milestone, int wbsElementId)
        {
            // Get the WBS element's estimate total (sum of all WbsEstimate.EstimatedAmount for this element)
            decimal wbsEstimateTotal = db.WbsEstimates
                .Where(e => e.WbsElementId == wbsElementId)
                .Select(e => (decimal?)e.EstimatedAmount)
                .Sum() ?? 0m;

            // Fall back to agreement agreed price if no estimates exist yet
            if (wbsEstimateTotal == 0)
            {
                var wbsElement = db.WbsElements.Find(wbsElementId);
                if (wbsElement != null)
                {
                    var agreement = db.ProjectAgreements.FirstOrDefault(a => a.ProjectInfoId == wbsElement.ProjectInfoId);
                    if (agreement != null) wbsEstimateTotal = agreement.AgreedPrice;
                }
            }

            if (wbsEstimateTotal == 0) return; // Nothing to compute

            if (milestone.MilestoneAmount == 0 && milestone.MilestonePercent > 0)
            {
                milestone.MilestoneAmount = Math.Round(milestone.MilestonePercent / 100m * wbsEstimateTotal, 2);
            }
            else if (milestone.MilestoneAmount > 0 && milestone.MilestonePercent == 0)
            {
                milestone.MilestonePercent = Math.Round(milestone.MilestoneAmount / wbsEstimateTotal * 100m, 4);
            }
        }

        private object GetObject(BillingMilestone billingMilestone)
        {
            var entity = new BillingMilestone
            {
                BillingMilestoneId = billingMilestone.BillingMilestoneId,
                WbsElementId = billingMilestone.WbsElementId,
                MilestoneName = billingMilestone.MilestoneName,
                MilestonePercent = billingMilestone.MilestonePercent,
                MilestoneAmount = billingMilestone.MilestoneAmount,
                DueDate = billingMilestone.DueDate,
                Status = billingMilestone.Status,
                DateCreated = billingMilestone.DateCreated,
                LastModified = billingMilestone.LastModified,
                CreatedBy = billingMilestone.CreatedBy,
                ModifiedBy = billingMilestone.ModifiedBy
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
