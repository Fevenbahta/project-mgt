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
    public class ProjectClosureController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();

        public ActionResult Index()
        {
            ViewData["Projects"] = db.ProjectInfos.ToList();
            return View();
        }

        public ActionResult ProjectClosure_Read([DataSourceRequest] DataSourceRequest request, int id = 0)
        {
            try
            {
                IQueryable<ProjectClosure> items = id > 0
                    ? db.ProjectClosures.Where(q => q.ProjectInfoId == id)
                    : db.ProjectClosures;
                return Json(items.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Read Error: {ex.Message}");
                return Json(new DataSourceResult { Total = 0, Data = new List<ProjectClosure>() }, JsonRequestBehavior.AllowGet);
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProjectClosure_Create([DataSourceRequest] DataSourceRequest request, ProjectClosure item, int id = 0)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    item.ProjectInfoId = id > 0 ? id : item.ProjectInfoId;
                    item.DateCreated = DateTime.Now;
                    item.LastModified = DateTime.Now;
                    item.CreatedBy = User.Identity.Name;
                    item.ModifiedBy = User.Identity.Name;
                    db.ProjectClosures.Add(item);
                    db.SaveChanges();
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProjectClosure_Update([DataSourceRequest] DataSourceRequest request, ProjectClosure item)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    item.LastModified = DateTime.Now;
                    item.ModifiedBy = User.Identity.Name;
                    db.ProjectClosures.Attach(item);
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
        public ActionResult ProjectClosure_Destroy([DataSourceRequest] DataSourceRequest request, ProjectClosure item)
        {
            var entity = db.ProjectClosures.Find(item.ProjectClosureId);
            if (entity != null) { db.ProjectClosures.Remove(entity); db.SaveChanges(); }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        protected override void Dispose(bool disposing) { db.Dispose(); base.Dispose(disposing); }
    }
}
