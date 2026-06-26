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
    // Req 5.4 - Request for material services/Labor.
    // Approval chain: Requestor = Site Engineer, Reviewer = Store/Procurement, Approver = Project Manager.
    public class ResourceRequestController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();

        public ActionResult Index()
        {
            ViewData["Projects"] = db.ProjectInfos.ToList();
            return View();
        }

        public ActionResult ResourceRequest_Read([DataSourceRequest] DataSourceRequest request, int id = 0)
        {
            try
            {
                IQueryable<ResourceRequest> items = id > 0
                    ? db.ResourceRequests.Where(q => q.ProjectInfoId == id)
                    : db.ResourceRequests;
                return Json(items.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Read Error: {ex.Message}");
                return Json(new DataSourceResult { Total = 0, Data = new List<ResourceRequest>() }, JsonRequestBehavior.AllowGet);
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ResourceRequest_Create([DataSourceRequest] DataSourceRequest request, ResourceRequest item, int id = 0)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    item.ProjectInfoId = id > 0 ? id : item.ProjectInfoId;
                    item.RequestedBy = User.Identity.Name;
                    item.RequestedDate = DateTime.Now;
                    item.Status = ResourceRequestStatus.Draft;
                    item.DateCreated = DateTime.Now;
                    item.LastModified = DateTime.Now;
                    item.CreatedBy = User.Identity.Name;
                    item.ModifiedBy = User.Identity.Name;
                    db.ResourceRequests.Add(item);
                    db.SaveChanges();
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ResourceRequest_Update([DataSourceRequest] DataSourceRequest request, ResourceRequest item)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    item.LastModified = DateTime.Now;
                    item.ModifiedBy = User.Identity.Name;
                    db.ResourceRequests.Attach(item);
                    db.Entry(item).State = EntityState.Modified;
                    db.Entry(item).Property(p => p.DateCreated).IsModified = false;
                    db.Entry(item).Property(p => p.CreatedBy).IsModified = false;
                    db.Entry(item).Property(p => p.RequestedBy).IsModified = false;
                    db.Entry(item).Property(p => p.RequestedDate).IsModified = false;
                    db.SaveChanges();
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ResourceRequest_Destroy([DataSourceRequest] DataSourceRequest request, ResourceRequest item)
        {
            try
            {
                db.ResourceRequests.Attach(item);
                db.ResourceRequests.Remove(item);
                db.SaveChanges();
            }
            catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        // Approval Hierarchy step actions
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Review(int id)
        {
            var item = db.ResourceRequests.Find(id);
            if (item == null) return HttpNotFound();
            item.ReviewedBy = User.Identity.Name;
            item.ReviewedDate = DateTime.Now;
            item.Status = ResourceRequestStatus.ReviewedByProcurement;
            db.SaveChanges();
            return Json(new { success = true });
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Approve(int id, decimal approvedQuantity)
        {
            var item = db.ResourceRequests.Find(id);
            if (item == null) return HttpNotFound();
            item.ApprovedBy = User.Identity.Name;
            item.ApprovedDate = DateTime.Now;
            item.ApprovedQuantity = approvedQuantity;
            item.Status = ResourceRequestStatus.ApprovedByPM;
            db.SaveChanges();
            return Json(new { success = true });
        }
    }
}
