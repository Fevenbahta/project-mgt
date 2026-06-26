using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using ExceedERP.Core.Domain.ProjectManagement;
using ExceedERP.DataAccess.Context;
using System.Collections.Generic;

namespace ExceedERP.Web.Areas.ProjectManagement.Controllers
{
    public class RetentionController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();

        public ActionResult Index()
        {
            ViewData["Projects"] = db.ProjectInfos.ToList();
            ViewData["Payments"] = db.ProjectPayments.ToList();
            return View();
        }

        public ActionResult Retention_Read([DataSourceRequest] DataSourceRequest request, int id = 0)
        {
            try
            {
                IQueryable<RetentionRecord> items = id > 0
                    ? db.RetentionRecords.Where(q => q.ProjectInfoId == id)
                    : db.RetentionRecords;
                return Json(items.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Read Error: {ex.Message}");
                return Json(new DataSourceResult { Total = 0, Data = new List<RetentionRecord>() }, JsonRequestBehavior.AllowGet);
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Retention_Create([DataSourceRequest] DataSourceRequest request, RetentionRecord item, int id = 0)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    item.ProjectInfoId = id > 0 ? id : item.ProjectInfoId;
                    item.RetainedAmount = item.GrossAmount * (item.RetentionPercent / 100);
                    item.BalanceHeld = item.RetainedAmount - item.ReleasedAmount;
                    item.DateCreated = DateTime.Now;
                    item.LastModified = DateTime.Now;
                    item.CreatedBy = User.Identity.Name;
                    item.ModifiedBy = User.Identity.Name;
                    db.RetentionRecords.Add(item);
                    db.SaveChanges();
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Retention_Update([DataSourceRequest] DataSourceRequest request, RetentionRecord item)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    item.RetainedAmount = item.GrossAmount * (item.RetentionPercent / 100);
                    item.BalanceHeld = item.RetainedAmount - item.ReleasedAmount;
                    item.LastModified = DateTime.Now;
                    item.ModifiedBy = User.Identity.Name;
                    db.RetentionRecords.Attach(item);
                    db.Entry(item).State = EntityState.Modified;
                    db.Entry(item).Property(p => p.DateCreated).IsModified = false;
                    db.Entry(item).Property(p => p.CreatedBy).IsModified = false;
                    db.SaveChanges();
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Retention_Destroy([DataSourceRequest] DataSourceRequest request, RetentionRecord item)
        {
            var entity = db.RetentionRecords.Find(item.RetentionRecordId);
            if (entity != null) { db.RetentionRecords.Remove(entity); db.SaveChanges(); }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        protected override void Dispose(bool disposing) { db.Dispose(); base.Dispose(disposing); }
    }
}
