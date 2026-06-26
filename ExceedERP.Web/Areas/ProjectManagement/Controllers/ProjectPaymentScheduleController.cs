using System.Collections.Generic;

using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using ExceedERP.Core.Domain.ProjectManagement;
using ExceedERP.DataAccess.Context;

namespace ExceedERP.Web.Areas.ProjectManagement.Controllers
{
    public class ProjectPaymentScheduleController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();

        public ActionResult Index()
        {
            var projectAgreements = db.ProjectAgreements.Select(s => new
            {
                s.ProjectAgreementId,
                s.ProjectName
            }).ToList();

            ViewData["ProjectAgreements"] = projectAgreements;
            return View();
        }

        public ActionResult ProjectPaymentSchedules_Read([DataSourceRequest]DataSourceRequest request, int projectAgreementId = 0)
        {
            IQueryable<ProjectPaymentSchedule> projectpaymentschedules = projectAgreementId > 0
                ? db.ProjectPaymentSchedules.Where(x => x.ProjectAgreementId == projectAgreementId)
                : db.ProjectPaymentSchedules;
            
            DataSourceResult result = projectpaymentschedules.ToDataSourceResult(request, projectPaymentSchedule => new {
                ProjectPaymentScheduleId = projectPaymentSchedule.ProjectPaymentScheduleId,
                PaymentRoundName = projectPaymentSchedule.PaymentRoundName,
                Percentage = projectPaymentSchedule.Percentage,
                Amount = projectPaymentSchedule.Amount,
                DueDate = projectPaymentSchedule.DueDate,
                Description = projectPaymentSchedule.Description,
                ProjectAgreementId = projectPaymentSchedule.ProjectAgreementId
            });

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProjectPaymentSchedules_Create([DataSourceRequest]DataSourceRequest request, [Bind(Prefix = "models")]IEnumerable<ProjectPaymentSchedule> projectpaymentschedules, int projectAgreementId = 0)
        {
            var entities = new List<ProjectPaymentSchedule>();

            if (projectpaymentschedules == null || !projectpaymentschedules.Any())
            {
                return Json(entities.ToDataSourceResult(request, ModelState));
            }

            // New rows are grouped by the agreement they belong to. When the grid is opened
            // from inside a specific Project Agreement, that id comes from the route value above.
            // When created from the standalone Payment Schedule screen, each row carries its own
            // ProjectAgreementId, selected by the user from the "Project Agreement" column.
            var groups = projectpaymentschedules.GroupBy(p => projectAgreementId > 0 ? projectAgreementId : p.ProjectAgreementId);

            foreach (var group in groups)
            {
                var currentAgreementId = group.Key;
                var projectAgreement = db.ProjectAgreements.Find(currentAgreementId);

                if (currentAgreementId <= 0 || projectAgreement == null)
                {
                    ModelState.AddModelError(string.Empty, "Please select a project agreement before adding a payment round.");
                    continue;
                }

                var existingPercentageSum = db.ProjectPaymentSchedules
                    .Where(x => x.ProjectAgreementId == currentAgreementId)
                    .Select(x => x.Percentage)
                    .ToList()
                    .Sum();

                var newPercentageSum = group.Sum(x => x.Percentage);

                if (existingPercentageSum + newPercentageSum > 1)
                {
                    ModelState.AddModelError(string.Empty, "Total percentage can not be greater than 100%");
                    continue;
                }

                foreach (var projectPaymentSchedule in group)
                {
                    decimal actualValue = CalculateValueFromPercentage(projectPaymentSchedule.Percentage * 100.0m, projectAgreement.AgreedPrice);

                    var entity = new ProjectPaymentSchedule
                    {
                        PaymentRoundName = projectPaymentSchedule.PaymentRoundName,
                        Percentage = projectPaymentSchedule.Percentage,
                        Amount = actualValue,
                        DueDate = projectPaymentSchedule.DueDate,
                        Description = projectPaymentSchedule.Description,
                        ProjectAgreementId = currentAgreementId
                    };

                    db.ProjectPaymentSchedules.Add(entity);
                    entities.Add(entity);
                }
            }

            if (ModelState.IsValid)
            {
                db.SaveChanges();
            }

            return Json(entities.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProjectPaymentSchedules_Update([DataSourceRequest]DataSourceRequest request, [Bind(Prefix = "models")]IEnumerable<ProjectPaymentSchedule> projectpaymentschedules, int projectAgreementId = 0)
        {
            var entities = new List<ProjectPaymentSchedule>();

            if (projectpaymentschedules == null || !projectpaymentschedules.Any())
            {
                return Json(entities.ToDataSourceResult(request, ModelState));
            }

            // Group edited rows by the agreement they belong to (route value wins when present,
            // e.g. editing inside a specific Project Agreement's Payment Schedule tab; otherwise
            // each row's own ProjectAgreementId is used, e.g. editing from the standalone grid).
            var groups = projectpaymentschedules.GroupBy(p => projectAgreementId > 0 ? projectAgreementId : p.ProjectAgreementId);

            foreach (var group in groups)
            {
                var currentAgreementId = group.Key;
                var projectAgreement = db.ProjectAgreements.Find(currentAgreementId);

                if (currentAgreementId <= 0 || projectAgreement == null)
                {
                    ModelState.AddModelError(string.Empty, "Please select a valid project agreement.");
                    continue;
                }

                var editedRows = group.ToList();
                var editableIds = new HashSet<int>(editedRows.Select(s => s.ProjectPaymentScheduleId));
                var percentSumForUnedited = db.ProjectPaymentSchedules
                    .Where(x => x.ProjectAgreementId == currentAgreementId && !editableIds.Contains(x.ProjectPaymentScheduleId))
                    .Select(x => x.Percentage)
                    .ToList()
                    .Sum();

                var percentSumForEdited = editedRows.Sum(x => x.Percentage);

                if (percentSumForEdited + percentSumForUnedited > 1)
                {
                    ModelState.AddModelError(string.Empty, "Total percentage can not be greater than 100%");
                    continue;
                }
                if (percentSumForEdited + percentSumForUnedited < 1)
                {
                    ModelState.AddModelError(string.Empty, "Total percentage can not be less than 100%");
                    continue;
                }

                foreach (var projectPaymentSchedule in editedRows)
                {
                    decimal actualValue = CalculateValueFromPercentage(projectPaymentSchedule.Percentage * 100.0m, projectAgreement.AgreedPrice);
                    var entity = new ProjectPaymentSchedule
                    {
                        ProjectPaymentScheduleId = projectPaymentSchedule.ProjectPaymentScheduleId,
                        PaymentRoundName = projectPaymentSchedule.PaymentRoundName,
                        Percentage = projectPaymentSchedule.Percentage,
                        Amount = actualValue,
                        DueDate = projectPaymentSchedule.DueDate,
                        Description = projectPaymentSchedule.Description,
                        ProjectAgreementId = currentAgreementId
                    };

                    entities.Add(entity);
                    db.ProjectPaymentSchedules.Attach(entity);
                    db.Entry(entity).State = EntityState.Modified;
                }
            }

            if (ModelState.IsValid)
            {
                db.SaveChanges();
            }

            return Json(entities.ToDataSourceResult(request, ModelState));
        } 

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProjectPaymentSchedules_Destroy([DataSourceRequest]DataSourceRequest request, [Bind(Prefix = "models")]IEnumerable<ProjectPaymentSchedule> projectpaymentschedules)
        {
            var entities = new List<ProjectPaymentSchedule>();
            if (ModelState.IsValid)
            {
                foreach(var projectPaymentSchedule in projectpaymentschedules)
                {
                    var entity = new ProjectPaymentSchedule
                    {
                        ProjectPaymentScheduleId = projectPaymentSchedule.ProjectPaymentScheduleId,
                        PaymentRoundName = projectPaymentSchedule.PaymentRoundName,
                        Percentage = projectPaymentSchedule.Percentage,
                        Amount = projectPaymentSchedule.Amount,
                        DueDate = projectPaymentSchedule.DueDate,
                        Description = projectPaymentSchedule.Description,
                    };

                    entities.Add(entity);
                    db.ProjectPaymentSchedules.Attach(entity);
                    db.ProjectPaymentSchedules.Remove(entity);
                }
                db.SaveChanges();
            }

            return Json(entities.ToDataSourceResult(request, ModelState));
        }
        public decimal CalculatePercentage(decimal value, decimal total)
        {
            return (value / total) * 100.0m;
        }
        public decimal CalculateValueFromPercentage(decimal percentage, decimal total)
        {
            return (percentage / 100.0m) * total;
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}
