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
    // [AuthorizeRoles(ProjectManagementRole.ProjectManagementEmployee)]
    public class ResourceCalendarController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();

        // ─── Tab 1: Working-day calendar ───────────────────────────────────

        public ActionResult Index(int id = 0)
        {
            ViewData["Projects"] = db.ProjectInfos.ToList();
            ViewData["SelectedProjectId"] = id;
            return View();
        }

        public ActionResult ResourceCalendar_Read([DataSourceRequest] DataSourceRequest request, int id = 0)
        {
            IQueryable<ResourceCalendarEntry> entries = id > 0
                ? db.ResourceCalendarEntries.Where(e => e.ProjectInfoId == id)
                : db.ResourceCalendarEntries;

            return Json(entries.OrderBy(e => e.CalendarDate).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ResourceCalendar_Create([DataSourceRequest] DataSourceRequest request, ResourceCalendarEntry entry, int id = 0)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    int pid = id > 0 ? id : entry.ProjectInfoId;
                    if (pid <= 0) { ModelState.AddModelError("ProjectInfoId", "Please select a project."); return Json(new[] { entry }.ToDataSourceResult(request, ModelState)); }
                    entry.ProjectInfoId = pid;
                    entry.DateCreated = entry.LastModified = DateTime.Now;
                    entry.CreatedBy = entry.ModifiedBy = User.Identity.Name;
                    db.ResourceCalendarEntries.Add(entry);
                    db.SaveChanges();
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { entry }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ResourceCalendar_Update([DataSourceRequest] DataSourceRequest request, ResourceCalendarEntry entry)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    entry.LastModified = DateTime.Now;
                    entry.ModifiedBy = User.Identity.Name;
                    db.ResourceCalendarEntries.Attach(entry);
                    db.Entry(entry).State = EntityState.Modified;
                    db.Entry(entry).Property(p => p.DateCreated).IsModified = false;
                    db.Entry(entry).Property(p => p.CreatedBy).IsModified = false;
                    db.SaveChanges();
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { entry }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ResourceCalendar_Destroy([DataSourceRequest] DataSourceRequest request, ResourceCalendarEntry entry)
        {
            var dbEntry = db.ResourceCalendarEntries.Find(entry.ResourceCalendarEntryId);
            if (dbEntry != null) { db.ResourceCalendarEntries.Remove(dbEntry); db.SaveChanges(); }
            return Json(new[] { entry }.ToDataSourceResult(request, ModelState));
        }

        // ─── Tab 2: Resource availability (date ranges) ────────────────────

        public ActionResult ResourceAvailability_Read([DataSourceRequest] DataSourceRequest request, int id = 0)
        {
            IQueryable<ResourceAvailability> items = id > 0
                ? db.ResourceAvailabilities.Where(r => r.ProjectInfoId == id)
                : db.ResourceAvailabilities;

            return Json(
                items.OrderBy(r => r.ResourceName).ThenBy(r => r.AvailableFrom)
                     .ToDataSourceResult(request),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ResourceAvailability_Create([DataSourceRequest] DataSourceRequest request, ResourceAvailability item, int id = 0)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    int pid = id > 0 ? id : item.ProjectInfoId;
                    if (pid <= 0) { ModelState.AddModelError("ProjectInfoId", "Please select a project."); return Json(new[] { item }.ToDataSourceResult(request, ModelState)); }

                    if (item.AvailableTo < item.AvailableFrom)
                    {
                        ModelState.AddModelError("AvailableTo", "\"Available To\" must be on or after \"Available From\".");
                        return Json(new[] { item }.ToDataSourceResult(request, ModelState));
                    }

                    item.ProjectInfoId = pid;
                    item.DateCreated = item.LastModified = DateTime.Now;
                    item.CreatedBy = item.ModifiedBy = User.Identity.Name;
                    db.ResourceAvailabilities.Add(item);
                    db.SaveChanges();
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ResourceAvailability_Update([DataSourceRequest] DataSourceRequest request, ResourceAvailability item)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (item.AvailableTo < item.AvailableFrom)
                    {
                        ModelState.AddModelError("AvailableTo", "\"Available To\" must be on or after \"Available From\".");
                        return Json(new[] { item }.ToDataSourceResult(request, ModelState));
                    }

                    item.LastModified = DateTime.Now;
                    item.ModifiedBy = User.Identity.Name;
                    db.ResourceAvailabilities.Attach(item);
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
        public ActionResult ResourceAvailability_Destroy([DataSourceRequest] DataSourceRequest request, ResourceAvailability item)
        {
            var dbItem = db.ResourceAvailabilities.Find(item.ResourceAvailabilityId);
            if (dbItem != null) { db.ResourceAvailabilities.Remove(dbItem); db.SaveChanges(); }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}
