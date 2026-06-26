using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using ExceedERP.Core.Domain.ProjectManagement;
using ExceedERP.DataAccess.Context;

namespace ExceedERP.Web.Areas.ProjectManagement.Controllers
{
    public class PaymentScheduleController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();

        public ActionResult Index()
        {
            
            return View();
        }

        public ActionResult PaymentSchedules_Read([DataSourceRequest]DataSourceRequest request, int projectAgreementId = 0)
        {
            IQueryable<ProjectPaymentSchedule> paymentschedules = db.ProjectPaymentSchedules.Where(x => x.ProjectAgreementId == projectAgreementId);
            DataSourceResult result = paymentschedules.ToDataSourceResult(request, paymentSchedule => new {
                ProjectPaymentScheduleId = paymentSchedule.ProjectPaymentScheduleId,
                PaymentRoundName = paymentSchedule.PaymentRoundName,
                Percentage = paymentSchedule.Percentage,
                Amount = paymentSchedule.Amount,
                DueDate = paymentSchedule.DueDate,
                Description = paymentSchedule.Description,
                ProjectAgreementId = paymentSchedule.ProjectAgreementId
            });

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult PaymentSchedules_Update([DataSourceRequest]DataSourceRequest request, ProjectPaymentSchedule paymentSchedule, int projectAgreementId)
        {
                      
            if (paymentSchedule != null && ModelState.IsValid)
            {
                if(paymentSchedule.Percentage >= 1.0m)
                {
                    ModelState.AddModelError(string.Empty, "Percentage can't exceed 1 which represents 100% mathematically");
                }
                if(paymentSchedule.Amount < db.ProjectPaymentSchedules.Sum(x => x.Amount) && paymentSchedule.Percentage < 1)
                {
                    var projectAgreement = db.ProjectAgreements.Find(projectAgreementId);
                    decimal total = projectAgreement.AgreedPrice;
                    decimal percentage = paymentSchedule.Amount/total;
                    decimal percentageEdited = paymentSchedule.Percentage;
                    decimal actualValue = CalculateValueFromPercentage(percentageEdited * 100.0m, total);

                    var entity = new ProjectPaymentSchedule
                    {
                        ProjectPaymentScheduleId = paymentSchedule.ProjectPaymentScheduleId,
                        PaymentRoundName = paymentSchedule.PaymentRoundName,
                        Percentage = percentageEdited,
                        Amount = actualValue,//paymentSchedule.Amount,
                        DueDate = paymentSchedule.DueDate,
                        Description = paymentSchedule.Description,
                        ProjectAgreementId = projectAgreementId // add projectAgreementId foreign key
                    };
                   
                    db.ProjectPaymentSchedules.Attach(entity);
                    db.Entry(entity).State = EntityState.Modified;
                    db.SaveChanges();
                    //CalculateTotalAmount(paymentSchedule, projectAgreementId);
                }
                


            }
            
            return Json(new[] { paymentSchedule }.ToDataSourceResult(request, ModelState));
        } 

        
        private void CalculateTotalAmount(ProjectPaymentSchedule paymentSchedule, int? projectAgreementId)
        {
            //
            var exceptEdited = db.ProjectPaymentSchedules
                .Where(x => x.ProjectPaymentScheduleId != paymentSchedule.ProjectPaymentScheduleId && x.ProjectAgreementId == projectAgreementId).ToList();


            var projectAgreement = db.ProjectAgreements.Find(projectAgreementId);

            decimal agreedPrice = projectAgreement.AgreedPrice;
            decimal paymentRound = projectAgreement.PaymentRound;

            decimal editedAmount = paymentSchedule.Amount;

            decimal editedPercentage = paymentSchedule.Percentage;

            decimal remainigPrecentage = 100.0m - (editedPercentage * 100.0m);

            decimal dividedPercentage = remainigPrecentage / (exceptEdited.Count());

            decimal eachAmount = CalculateValueFromPercentage(dividedPercentage, agreedPrice);

            decimal remainingTotalAmount = agreedPrice - editedAmount;

            decimal dividedAmount = remainingTotalAmount / exceptEdited.Count();

            decimal percentage = dividedAmount / agreedPrice;
            

            foreach (var item in exceptEdited)
            {
                item.Amount = eachAmount;
                item.Percentage = dividedPercentage/100.0m;
                db.Entry(item).State = EntityState.Modified;
                db.SaveChanges();

            }
        }
        public decimal CalculatePercentage(decimal value, decimal total)
        {
            return (value / total) * 100.0m;
        }
        public decimal CalculateValueFromPercentage(decimal percentage, decimal total)
        {
            return (percentage / 100.0m) * total;
        }


        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult PaymentSchedules_Destroy([DataSourceRequest]DataSourceRequest request, ProjectPaymentSchedule paymentSchedule)
        {
            if (ModelState.IsValid)
            {
                var entity = new ProjectPaymentSchedule
                {
                    ProjectPaymentScheduleId = paymentSchedule.ProjectPaymentScheduleId,
                    PaymentRoundName = paymentSchedule.PaymentRoundName,
                    Percentage = paymentSchedule.Percentage,
                    Amount = paymentSchedule.Amount,
                    DueDate = paymentSchedule.DueDate,
                    Description = paymentSchedule.Description
                };
                db.ProjectPaymentSchedules.Attach(entity);
                db.ProjectPaymentSchedules.Remove(entity);
                db.SaveChanges();
            }
            return Json(new[] { paymentSchedule }.ToDataSourceResult(request, ModelState));
        }


        


        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}
