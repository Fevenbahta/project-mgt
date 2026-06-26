using System;

using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using ExceedERP.Core.Domain.ProjectManagement;
using ExceedERP.DataAccess.Context;

namespace ExceedERP.Web.Areas.ProjectManagement.Controllers
{
    public class PaymentController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();

        public ActionResult Index()
        {
            ViewData["ProjectAgreement"] = db.ProjectAgreements.Select(s => new { s.ProjectAgreementId, s.ProjectName });
            ViewData["ProjectPaymentSchedule"] = db.ProjectPaymentSchedules.Select(s => new { s.ProjectPaymentScheduleId, s.PaymentRoundName });
            return View();
        }

        public ActionResult Payments_Read([DataSourceRequest]DataSourceRequest request)
        {
            IQueryable<ProjectPayment> payments = db.ProjectPayments;
            DataSourceResult result = payments.ToDataSourceResult(request, payment => new {
                ProjectPaymentId = payment.ProjectPaymentId,
                ProjectName = payment.ProjectName,
                FsNo = payment.FsNo,
                Date = payment.Date,
                AmountUSD = payment.AmountUSD,
                AmountETB = payment.AmountETB,
                ProjectAgreementId = payment.ProjectAgreementId,
                Status = payment.Status,
                OnlineApprovedBy = payment.OnlineApprovedBy,
                OnlineApprovedTime = payment.OnlineApprovedTime,
                IsOnlineApproved = payment.IsOnlineApproved,
                IsSendForApproval = payment.IsSendForApproval,
                SendForApprovalBy = payment.SendForApprovalBy,
                SendForApprovalTime = payment.SendForApprovalTime,

            });

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Payments_Create([DataSourceRequest]DataSourceRequest request, ProjectPayment payment)
        {
            if (ModelState.IsValid)
            {
                var entity = new ProjectPayment
                {
                    ProjectName = payment.ProjectName,
                    FsNo = payment.FsNo,
                    Date = payment.Date,
                    AmountUSD = payment.AmountUSD,
                    AmountETB = payment.AmountETB,
                    ProjectAgreementId = payment.ProjectAgreementId,
                    Status = payment.Status,
                    OnlineApprovedBy = payment.OnlineApprovedBy,
                    OnlineApprovedTime = payment.OnlineApprovedTime,
                    IsOnlineApproved = payment.IsOnlineApproved,
                    IsSendForApproval = payment.IsSendForApproval,
                    SendForApprovalBy = payment.SendForApprovalBy,
                    SendForApprovalTime = payment.SendForApprovalTime,                  
                   

                };

                db.ProjectPayments.Add(entity);
                db.SaveChanges();
                payment.ProjectPaymentId = entity.ProjectPaymentId;
            }

            return Json(new[] { payment }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Payments_Update([DataSourceRequest]DataSourceRequest request, ProjectPayment payment)
        {
            if (ModelState.IsValid)
            {
                var entity = new ProjectPayment
                {
                    ProjectPaymentId = payment.ProjectPaymentId,
                    ProjectName = payment.ProjectName,
                    FsNo = payment.FsNo,
                    Date = payment.Date,
                    AmountUSD = payment.AmountUSD,
                    AmountETB = payment.AmountETB,
                    ProjectAgreementId = payment.ProjectAgreementId,
                    Status = payment.Status,
                    OnlineApprovedBy = payment.OnlineApprovedBy,
                    OnlineApprovedTime = payment.OnlineApprovedTime,
                    IsOnlineApproved = payment.IsOnlineApproved,
                    IsSendForApproval = payment.IsSendForApproval,
                    SendForApprovalBy = payment.SendForApprovalBy,
                    SendForApprovalTime = payment.SendForApprovalTime,
                };

                db.ProjectPayments.Attach(entity);
                db.Entry(entity).State = EntityState.Modified;
                db.SaveChanges();
            }

            return Json(new[] { payment }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Payments_Destroy([DataSourceRequest]DataSourceRequest request, ProjectPayment payment)
        {
           
            if (ModelState.IsValid)
            {
                
                var paymentIncludedDetail = db.ProjectPayments.OrderBy(x => x.ProjectPaymentId).Include(e => e.ProjectPaymentDetails).First();
                paymentIncludedDetail.ProjectPaymentDetails.Clear();
                
                db.ProjectPayments.Remove(paymentIncludedDetail);
                db.SaveChanges();
            }

            return Json(new[] { payment }.ToDataSourceResult(request, ModelState));
        }



        public ActionResult SendForApproval(int paymentId)
        {
            var payment = db.ProjectPayments.Find(paymentId);
            
            if(payment != null)
            {
                var paymentDetails = db.ProjectPaymentDetails.Where(x => x.ProjectPaymentId == paymentId);
                if (!paymentDetails.Any())
                    return Json("No Payment Detail to transfer");

                payment.IsSendForApproval = true;
                payment.SendForApprovalBy = User.Identity.Name;
                payment.SendForApprovalTime = DateTime.Now;
                payment.Status = "Waiting for approval";
                db.Entry(payment).State = EntityState.Modified;
                db.SaveChanges();
                return Json("Transferred successfully");
            }
            else
            {
                return Json("Payment Not Found!");
            }
           
        }

        public ActionResult PaymentValidations_Read([DataSourceRequest]DataSourceRequest request, int id = 0)
        {
            var payments = db.ProjectPayments.Where(x => x.ProjectPaymentId == id);
            if (payments.Any())
            {
                DataSourceResult result = payments.ToDataSourceResult(request, Payment => new ProjectPayment
                {
                    ProjectPaymentId = Payment.ProjectPaymentId,
                    Status = Payment.Status,
                    IsOnlineApproved = Payment.IsOnlineApproved,
                    IsSendForApproval = Payment.IsSendForApproval,
                    SendForApprovalBy = Payment.SendForApprovalBy,
                    SendForApprovalTime = Payment.SendForApprovalTime,
                    OnlineApprovedBy = Payment.OnlineApprovedBy,
                    OnlineApprovedTime = DateTime.Now
                    
                });
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            return Json("Error", JsonRequestBehavior.AllowGet);

        }

        public ActionResult PaymentValidation(int id)
        {
            var payment = db.ProjectPayments.Find(id);

            if(payment != null && payment.IsSendForApproval)
            {
                payment.IsOnlineApproved = true;
                payment.Status = "Approved";
                payment.OnlineApprovedBy = User.Identity.Name;
                payment.OnlineApprovedTime = DateTime.Now;
                db.ProjectPayments.Attach(payment);
                db.Entry(payment).State = EntityState.Modified;
                db.SaveChanges();

                return Json("Payment approved successfully");
            }
            return Json("Not Found");
        }

        public ActionResult PaymentRejection(int id)
        {
            var payment = db.ProjectPayments.Find(id);

            if (payment != null && payment.IsSendForApproval)
            {
                payment.IsOnlineApproved = false;
                payment.Status = "Rejected";
                payment.OnlineApprovedBy = User.Identity.Name;
                payment.OnlineApprovedTime = DateTime.Now;
                db.ProjectPayments.Attach(payment);
                db.Entry(payment).State = EntityState.Modified;
                db.SaveChanges();

                return Json("Payment Rejected successfully");
            }
            return Json("Not Found");
        }
        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}
