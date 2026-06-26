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
    // Req 9 / Document Management Workflow - upload, categorize, version, approve, store, retrieve, archive.
    public class ProjectDocumentController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();
        private readonly IDocumentTypeLookupService _docTypeSvc = new DocumentTypeLookupService();

        public ActionResult Index()
        {
            ViewData["Projects"]          = db.ProjectInfos.ToList();
            ViewData["DocumentTypeLookups"] = _docTypeSvc.GetAll().Where(d => d.IsActive).ToList();
            return View();
        }

        public ActionResult ProjectDocument_Read([DataSourceRequest] DataSourceRequest request, int id = 0)
        {
            try
            {
                IQueryable<ProjectDocument> items = id > 0
                    ? db.ProjectDocuments.Where(q => q.ProjectInfoId == id)
                    : db.ProjectDocuments;
                return Json(items.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Read Error: {ex.Message}");
                return Json(new DataSourceResult { Total = 0, Data = new List<ProjectDocument>() }, JsonRequestBehavior.AllowGet);
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProjectDocument_Create([DataSourceRequest] DataSourceRequest request, ProjectDocument item, int id = 0)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    item.ProjectInfoId = id > 0 ? id : item.ProjectInfoId;
                    item.UploadedBy = User.Identity.Name;
                    item.UploadedDate = DateTime.Now;
                    item.CurrentVersionNo = 1;
                    item.Status = DocumentApprovalStatus.PendingReview;
                    item.DateCreated = DateTime.Now;
                    item.LastModified = DateTime.Now;
                    item.CreatedBy = User.Identity.Name;
                    item.ModifiedBy = User.Identity.Name;
                    db.ProjectDocuments.Add(item);
                    db.SaveChanges();

                    db.ProjectDocumentVersions.Add(new ProjectDocumentVersion
                    {
                        ProjectDocumentId = item.ProjectDocumentId,
                        VersionNo = 1,
                        FilePath = item.FilePath,
                        UploadedBy = item.UploadedBy,
                        UploadedDate = item.UploadedDate,
                        ChangeNotes = "Initial upload"
                    });
                    db.SaveChanges();
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProjectDocument_Update([DataSourceRequest] DataSourceRequest request, ProjectDocument item)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    item.LastModified = DateTime.Now;
                    item.ModifiedBy = User.Identity.Name;
                    db.ProjectDocuments.Attach(item);
                    db.Entry(item).State = EntityState.Modified;
                    db.Entry(item).Property(p => p.DateCreated).IsModified = false;
                    db.Entry(item).Property(p => p.CreatedBy).IsModified = false;
                    db.Entry(item).Property(p => p.UploadedBy).IsModified = false;
                    db.Entry(item).Property(p => p.UploadedDate).IsModified = false;
                    db.SaveChanges();
                }
                catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult ProjectDocument_Destroy([DataSourceRequest] DataSourceRequest request, ProjectDocument item)
        {
            try
            {
                db.ProjectDocuments.Attach(item);
                db.ProjectDocuments.Remove(item);
                db.SaveChanges();
            }
            catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
            return Json(new[] { item }.ToDataSourceResult(request, ModelState));
        }

        // New revision - "Version Control Validation" workflow step
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult NewVersion(int id, string filePath, string changeNotes)
        {
            var doc = db.ProjectDocuments.Find(id);
            if (doc == null) return HttpNotFound();
            doc.CurrentVersionNo += 1;
            doc.FilePath = filePath;
            doc.Status = DocumentApprovalStatus.PendingReview;
            db.ProjectDocumentVersions.Add(new ProjectDocumentVersion
            {
                ProjectDocumentId = doc.ProjectDocumentId,
                VersionNo = doc.CurrentVersionNo,
                FilePath = filePath,
                UploadedBy = User.Identity.Name,
                UploadedDate = DateTime.Now,
                ChangeNotes = changeNotes
            });
            db.SaveChanges();
            return Json(new { success = true, version = doc.CurrentVersionNo });
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult Approve(int id)
        {
            var doc = db.ProjectDocuments.Find(id);
            if (doc == null) return HttpNotFound();
            doc.Status = DocumentApprovalStatus.Approved;
            doc.ApprovedBy = User.Identity.Name;
            doc.ApprovedDate = DateTime.Now;
            db.SaveChanges();
            return Json(new { success = true });
        }
    }
}
