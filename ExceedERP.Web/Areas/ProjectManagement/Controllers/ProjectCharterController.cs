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
    // Project Initiation Workflow outputs: "Project Charter" and "Assigned Project Team".
    public class ProjectCharterController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();

        public ActionResult Index()
        {
            ViewData["Projects"] = db.ProjectInfos.ToList();
            return View();
        }

        // ---- Project Charter ----
        public ActionResult ProjectCharter_Read([DataSourceRequest] DataSourceRequest request, int id = 0)
        {
            try
            {
                IQueryable<ProjectCharter> items = id > 0
                    ? db.ProjectCharters.Where(q => q.ProjectInfoId == id)
                    : db.ProjectCharters;
                return Json(items.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Read Error: {ex.Message}");
                return Json(new DataSourceResult { Total = 0, Data = new List<ProjectCharter>() }, JsonRequestBehavior.AllowGet);
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProjectCharter_Create([DataSourceRequest] DataSourceRequest request, ProjectCharter item, int id = 0)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    item.ProjectInfoId = id > 0 ? id : item.ProjectInfoId;
                    item.Status = ProjectCharterStatus.Draft;
                    item.DateCreated = DateTime.Now;
                    item.LastModified = DateTime.Now;
                    item.CreatedBy = User.Identity.Name;
                    item.ModifiedBy = User.Identity.Name;
                    db.ProjectCharters.Add(item);
                    db.SaveChanges();
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProjectCharter_Update([DataSourceRequest] DataSourceRequest request, ProjectCharter item)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    item.LastModified = DateTime.Now;
                    item.ModifiedBy = User.Identity.Name;
                    db.ProjectCharters.Attach(item);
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
        public ActionResult ProjectCharter_Destroy([DataSourceRequest] DataSourceRequest request, ProjectCharter item)
        {
            try
            {
                db.ProjectCharters.Attach(item);
                db.ProjectCharters.Remove(item);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Approve(int id)
        {
            var item = db.ProjectCharters.Find(id);
            if (item == null) return HttpNotFound();
            item.Status = ProjectCharterStatus.Approved;
            item.ApprovedBy = User.Identity.Name;
            item.ApprovedDate = DateTime.Now;
            db.SaveChanges();
            return Json(new { success = true });
        }

        // ---- Project Team Members ----
        public ActionResult ProjectTeamMember_Read([DataSourceRequest] DataSourceRequest request, int id = 0)
        {
            try
            {
                IQueryable<ProjectTeamMember> items = id > 0
                    ? db.ProjectTeamMembers.Where(q => q.ProjectInfoId == id)
                    : db.ProjectTeamMembers;
                return Json(items.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Read Error: {ex.Message}");
                return Json(new DataSourceResult { Total = 0, Data = new List<ProjectTeamMember>() }, JsonRequestBehavior.AllowGet);
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProjectTeamMember_Create([DataSourceRequest] DataSourceRequest request, ProjectTeamMember item, int id = 0)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    item.ProjectInfoId = id > 0 ? id : item.ProjectInfoId;
                    item.IsActive = true;
                    item.DateCreated = DateTime.Now;
                    item.LastModified = DateTime.Now;
                    item.CreatedBy = User.Identity.Name;
                    item.ModifiedBy = User.Identity.Name;
                    db.ProjectTeamMembers.Add(item);
                    db.SaveChanges();
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProjectTeamMember_Update([DataSourceRequest] DataSourceRequest request, ProjectTeamMember item)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    item.LastModified = DateTime.Now;
                    item.ModifiedBy = User.Identity.Name;
                    db.ProjectTeamMembers.Attach(item);
                    db.Entry(item).State = EntityState.Modified;
                    db.SaveChanges();
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProjectTeamMember_Destroy([DataSourceRequest] DataSourceRequest request, ProjectTeamMember item)
        {
            try
            {
                db.ProjectTeamMembers.Attach(item);
                db.ProjectTeamMembers.Remove(item);
                db.SaveChanges();
            }
            catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }
    }
}