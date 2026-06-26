using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using ExceedERP.Core.Domain.ProjectManagement;
using ExceedERP.DataAccess.Context;
using ExceedERP.ApplicationServices.ProjectManagement.Setup;
using System.Collections.Generic;

namespace ExceedERP.Web.Areas.ProjectManagement.Controllers
{
    public class IssueLogController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();
        private readonly IIssueCategoryLookupService _issCatSvc = new IssueCategoryLookupService();

        public ActionResult Index()
        {
            ViewData["Projects"]              = db.ProjectInfos.ToList();
            ViewData["IssueCategoryLookups"]  = _issCatSvc.GetAll().Where(c => c.IsActive).ToList();
            return View();
        }

        // ---- Issue Logs ----
        public ActionResult IssueLog_Read([DataSourceRequest] DataSourceRequest request, int id = 0)
        {
            try
            {
                IQueryable<IssueLog> items = id > 0
                    ? db.IssueLogs.Where(q => q.ProjectInfoId == id)
                    : db.IssueLogs;
                return Json(items.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Read Error: {ex.Message}");
                return Json(new DataSourceResult { Total = 0, Data = new List<IssueLog>() }, JsonRequestBehavior.AllowGet);
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult IssueLog_Create([DataSourceRequest] DataSourceRequest request, IssueLog item, int id = 0)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    item.ProjectInfoId = id > 0 ? id : item.ProjectInfoId;
                    item.RaisedBy = User.Identity.Name;
                    item.DateCreated = DateTime.Now;
                    item.LastModified = DateTime.Now;
                    item.CreatedBy = User.Identity.Name;
                    item.ModifiedBy = User.Identity.Name;
                    db.IssueLogs.Add(item);
                    db.SaveChanges();
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult IssueLog_Update([DataSourceRequest] DataSourceRequest request, IssueLog item)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    item.LastModified = DateTime.Now;
                    item.ModifiedBy = User.Identity.Name;
                    db.IssueLogs.Attach(item);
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
        public ActionResult IssueLog_Destroy([DataSourceRequest] DataSourceRequest request, IssueLog item)
        {
            if (db.IssueEscalations.Any(e => e.IssueLogId == item.IssueLogId))
            {
                ModelState.AddModelError("", "This issue has escalation records. Remove escalations first.");
                return Json(new[] { item }.ToDataSourceResult(request, ModelState));
            }
            var entity = db.IssueLogs.Find(item.IssueLogId);
            if (entity != null) { db.IssueLogs.Remove(entity); db.SaveChanges(); }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        // ---- Escalations ----
        public ActionResult IssueEscalation_Read([DataSourceRequest] DataSourceRequest request, int issueId = 0)
        {
            IQueryable<IssueEscalation> items = issueId > 0
                ? db.IssueEscalations.Where(q => q.IssueLogId == issueId)
                : db.IssueEscalations;
            return Json(items.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult IssueEscalation_Create([DataSourceRequest] DataSourceRequest request, IssueEscalation item, int issueId = 0)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    item.IssueLogId = issueId > 0 ? issueId : item.IssueLogId;
                    // Cascade project from parent issue
                    var parentIssue = db.IssueLogs.Find(item.IssueLogId);
                    if (parentIssue != null) item.ProjectInfoId = parentIssue.ProjectInfoId;
                    // Auto-escalate parent status
                    if (parentIssue != null && parentIssue.Status < IssueStatus.Escalated)
                    {
                        parentIssue.Status = IssueStatus.Escalated;
                        db.Entry(parentIssue).State = EntityState.Modified;
                    }
                    item.DateCreated = DateTime.Now;
                    item.LastModified = DateTime.Now;
                    item.CreatedBy = User.Identity.Name;
                    item.ModifiedBy = User.Identity.Name;
                    db.IssueEscalations.Add(item);
                    db.SaveChanges();
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult IssueEscalation_Update([DataSourceRequest] DataSourceRequest request, IssueEscalation item)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    item.LastModified = DateTime.Now;
                    item.ModifiedBy = User.Identity.Name;
                    db.IssueEscalations.Attach(item);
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
        public ActionResult IssueEscalation_Destroy([DataSourceRequest] DataSourceRequest request, IssueEscalation item)
        {
            var entity = db.IssueEscalations.Find(item.IssueEscalationId);
            if (entity != null) { db.IssueEscalations.Remove(entity); db.SaveChanges(); }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        protected override void Dispose(bool disposing) { db.Dispose(); base.Dispose(disposing); }
    }
}
