using ExceedERP.DataAccess.Context;
using System.Linq;
using System.Web.Mvc;

namespace ExceedERP.Web.Areas.ProjectManagement.Controllers
{
    public class ProjectManagementDataProviderController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();

        public JsonResult GetAllProjectInfos()
        {
            var projectInfo = db.ProjectInfos.Select(s => new
            {
                s.ProjectInfoId,
                s.ProjectName
            });
            return Json(projectInfo, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllProjectAgreements()
        {
            var projectAgreements = db.ProjectAgreements.Select(s => new
            {
                s.ProjectAgreementId,
                s.ProjectName
            });
            return Json(projectAgreements, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectAgreementItems(int projectAgreementId)
        {
            var projectAgreement = db.ProjectAgreements.Find(projectAgreementId);

            var data = new
            {
                AmountUSD = projectAgreement.AgreedPrice
            };

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult getPaymentSchedule(int projectPaymentScheduleId)
        {
            var projectPaymentSchedules = db.ProjectPaymentSchedules.Find(projectPaymentScheduleId);

            var entity = new
            {
                Amount = projectPaymentSchedules.Amount,
            };

            return Json(projectPaymentSchedules, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetProjectSchedulse()
        {
            var projectSchedules = db.ProjectPaymentSchedules.Select(s => new
            {
                s.ProjectPaymentScheduleId,
                s.PaymentRoundName
            });
            return Json(projectSchedules, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllWbsElements()
        {
            var wbsElements = db.WbsElements.Select(s => new
            {
                s.WbsElementId,
                s.WbsCode,
                s.WbsName,
                s.ProjectInfoId
            });
            return Json(wbsElements, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetWbsElementsByProject(int projectInfoId)
        {
            var wbsElements = db.WbsElements
                .Where(w => w.ProjectInfoId == projectInfoId)
                .Select(s => new
                {
                    s.WbsElementId,
                    s.WbsCode,
                    s.WbsName
                });
            return Json(wbsElements, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Returns the agreed price and currency for a project's agreement.
        /// Used by WbsEstimate, BillingMilestone, and CostBaseline screens
        /// to display the contract ceiling and auto-compute milestone amounts.
        /// </summary>
        public JsonResult GetAgreedPriceByProject(int projectInfoId)
        {
            var agreement = db.ProjectAgreements
                .Where(a => a.ProjectInfoId == projectInfoId)
                .Select(a => new
                {
                    a.ProjectAgreementId,
                    a.AgreedPrice,
                    a.Currency
                })
                .FirstOrDefault();

            if (agreement == null)
                return Json(new { found = false, agreedPrice = 0m, currency = "" }, JsonRequestBehavior.AllowGet);

            return Json(new
            {
                found = true,
                agreedPrice = agreement.AgreedPrice,
                currency = agreement.Currency,
                projectAgreementId = agreement.ProjectAgreementId
            }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Returns the running total of all WbsEstimate amounts for a project.
        /// Used to check whether estimates still match the agreed price.
        /// </summary>
        public JsonResult GetEstimateTotalByProject(int projectInfoId)
        {
            var wbsElementIds = db.WbsElements
                .Where(w => w.ProjectInfoId == projectInfoId)
                .Select(w => w.WbsElementId)
                .ToList();

            var total = db.WbsEstimates
                .Where(e => wbsElementIds.Contains(e.WbsElementId))
                .Select(e => (decimal?)e.EstimatedAmount)
                .Sum() ?? 0m;

            return Json(new { total = total }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Returns the running total of BillingMilestone amounts for a WBS element.
        /// Used to validate that milestone % / amounts stay within the element's estimate.
        /// </summary>
        public JsonResult GetMilestoneTotalByWbs(int wbsElementId)
        {
            var total = db.BillingMilestones
                .Where(m => m.WbsElementId == wbsElementId)
                .Select(m => (decimal?)m.MilestoneAmount)
                .Sum() ?? 0m;

            return Json(new { total = total }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Returns the sum of WbsEstimate amounts for a single WBS element.
        /// </summary>
        public JsonResult GetEstimateTotalByWbs(int wbsElementId)
        {
            var total = db.WbsEstimates
                .Where(e => e.WbsElementId == wbsElementId)
                .Select(e => (decimal?)e.EstimatedAmount)
                .Sum() ?? 0m;

            return Json(new { total = total }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Returns WBS elements for a given project — used to cascade WBS dropdown
        /// in MonthlyPlan and ResourceCalendar editors when the user changes Project.
        /// </summary>
        public JsonResult GetWbsByProject(int projectInfoId)
        {
            var wbs = db.WbsElements
                .Where(w => w.ProjectInfoId == projectInfoId)
                .OrderBy(w => w.WbsCode)
                .Select(w => new
                {
                    w.WbsElementId,
                    Display = w.WbsCode + " – " + w.WbsName
                });
            return Json(wbs, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Returns MeasurementBooks for a given project — used to cascade the MB
        /// dropdown in the PaymentCertificate editor.
        /// </summary>
        public JsonResult GetMbByProject(int projectInfoId)
        {
            var items = db.MeasurementBooks
                .Where(m => m.ProjectInfoId == projectInfoId)
                .OrderByDescending(m => m.MeasurementDate)
                .Select(m => new
                {
                    m.MeasurementBookId,
                    m.WbsElementId,
                    Display = m.MbNumber + " (" + System.Data.Entity.DbFunctions.TruncateTime(m.MeasurementDate).ToString() + ")"
                });
            return Json(items, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Returns the planned (target) figures for a WBS element — used by the
        /// WBS Execution editor to show target quantity / unit / rate while the user
        /// enters the completed quantity, and to auto-fill the unit and rate.
        /// </summary>
        public JsonResult GetWbsExecutionContext(int wbsElementId)
        {
            var estimates = db.WbsEstimates
                .Where(e => e.WbsElementId == wbsElementId)
                .ToList();

            var element = db.WbsElements
                .Where(w => w.WbsElementId == wbsElementId)
                .Select(w => new { w.WbsCode, w.WbsName, w.Unit })
                .FirstOrDefault();

            var targetQty = estimates.Select(e => (decimal?)e.Quantity).Sum() ?? 0m;
            var rate = estimates.OrderByDescending(e => e.WbsEstimateId)
                                .Select(e => (decimal?)e.Rate).FirstOrDefault() ?? 0m;
            var unit = estimates.Select(e => e.Unit).FirstOrDefault()
                       ?? (element != null ? element.Unit : null);

            var completedQty = db.WbsProgressEntries
                .Where(p => p.WbsElementId == wbsElementId)
                .Select(p => (decimal?)p.CompletedQuantity).Sum() ?? 0m;

            var pct = targetQty > 0m ? completedQty / targetQty * 100m : 0m;
            if (pct > 100m) pct = 100m;
            if (pct < 0m) pct = 0m;

            return Json(new
            {
                wbsElementId = wbsElementId,
                wbsCode = element != null ? element.WbsCode : "",
                wbsName = element != null ? element.WbsName : "",
                unit = unit,
                rate = rate,
                targetQuantity = targetQty,
                completedQuantity = completedQty,
                remainingQuantity = targetQty - completedQty < 0m ? 0m : targetQty - completedQty,
                percentComplete = decimal.Round(pct, 2)
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetMbDetail(int measurementBookId)
        {
            var mb = db.MeasurementBooks
                .Where(m => m.MeasurementBookId == measurementBookId)
                .Select(m => new { m.MeasurementBookId, m.WbsElementId, m.MbNumber, m.Description })
                .FirstOrDefault();
            return Json(mb, JsonRequestBehavior.AllowGet);
        }
    }
}
