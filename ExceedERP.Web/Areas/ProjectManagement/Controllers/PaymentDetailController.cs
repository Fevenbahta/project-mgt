using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using ExceedERP.Core.Domain.ProjectManagement;
using ExceedERP.DataAccess.Context;

namespace ExceedERP.Web.Areas.ProjectManagement.Controllers
{
    public class PaymentDetailController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult PaymentDetails_Read([DataSourceRequest]DataSourceRequest request, int id = 0)
        {
            var paymentDetails = db.ProjectPaymentDetails.Where(x => x.ProjectPaymentId == id);

            DataSourceResult result = paymentDetails.ToDataSourceResult(request, detail => new
            {
                ProjectPaymentDetailId = detail.ProjectPaymentDetailId,
                PaymentMethod = detail.PaymentMethod,
                RecieptRefNo = detail.RecieptRefNo,
                RecieptDate = detail.RecieptDate,
                Amount = detail.Amount,
                ProjectPaymentScheduleId = detail.ProjectPaymentScheduleId
            });
           
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult PaymentDetails_Create([DataSourceRequest]DataSourceRequest request, ProjectPaymentDetail paymentDetail, int id)
        {
            if (ModelState.IsValid)
            {
                var entity = new ProjectPaymentDetail
                {
                    PaymentMethod = paymentDetail.PaymentMethod,
                    RecieptRefNo = paymentDetail.RecieptRefNo,
                    RecieptDate = paymentDetail.RecieptDate,
                    Amount = paymentDetail.Amount,
                    ProjectPaymentId = id,
                    ProjectPaymentScheduleId = paymentDetail.ProjectPaymentScheduleId,
                    
                };
                
                db.ProjectPaymentDetails.Add(entity);
                db.SaveChanges();
                paymentDetail.ProjectPaymentDetailId = entity.ProjectPaymentDetailId;
            }

            return Json(new[] { paymentDetail }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult PaymentDetails_Update([DataSourceRequest]DataSourceRequest request, ProjectPaymentDetail paymentDetail)
        {
            if (ModelState.IsValid)
            {
                var entity = new ProjectPaymentDetail
                {
                    ProjectPaymentDetailId = paymentDetail.ProjectPaymentDetailId,
                    PaymentMethod = paymentDetail.PaymentMethod,
                    RecieptRefNo = paymentDetail.RecieptRefNo,
                    RecieptDate = paymentDetail.RecieptDate,
                    Amount = paymentDetail.Amount,
                    ProjectPaymentScheduleId = paymentDetail.ProjectPaymentScheduleId
                };

                db.ProjectPaymentDetails.Attach(entity);
                db.Entry(entity).State = EntityState.Modified;
                db.SaveChanges();
            }

            return Json(new[] { paymentDetail }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult PaymentDetails_Destroy([DataSourceRequest]DataSourceRequest request, ProjectPaymentDetail paymentDetail)
        {
            if (ModelState.IsValid)
            {
                var entity = new ProjectPaymentDetail
                {
                    ProjectPaymentDetailId = paymentDetail.ProjectPaymentDetailId,
                    PaymentMethod = paymentDetail.PaymentMethod,
                    RecieptRefNo = paymentDetail.RecieptRefNo,
                    RecieptDate = paymentDetail.RecieptDate,
                    Amount = paymentDetail.Amount,
                    ProjectPaymentScheduleId = paymentDetail.ProjectPaymentScheduleId
                };

                db.ProjectPaymentDetails.Attach(entity);
                db.ProjectPaymentDetails.Remove(entity);
                db.SaveChanges();
            }

            return Json(new[] { paymentDetail }.ToDataSourceResult(request, ModelState));
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}
