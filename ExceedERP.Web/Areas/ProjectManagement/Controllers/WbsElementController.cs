using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using ExceedERP.Core.Domain.ProjectManagement;
using ExceedERP.DataAccess.Context;
using ExceedERP.ApplicationServices.ProjectManagement.Execution;
using System.Collections.Generic;
namespace ExceedERP.Web.Areas.ProjectManagement.Controllers
{
    // [AuthorizeRoles(ProjectManagementRole.ProjectManagementEmployee)]
    public class WbsElementController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();
        private readonly IWbsProgressService _progress = new WbsProgressService();

        public ActionResult Index()
        {
            ViewData["Projects"] = db.ProjectInfos.ToList();

            return View();
        }

        public ActionResult WbsElement_Read([DataSourceRequest]DataSourceRequest request, int id = 0)
        {
            try
            {
                IQueryable<WbsElement> wbsElements = id > 0
                    ? db.WbsElements.Where(q => q.ProjectInfoId == id)
                    : db.WbsElements;

                var list = wbsElements.ToList();

                // Derive progress/status from recorded measurements (WBS = single source of truth).
                var derived = list.Select(e => e.ProjectInfoId).Distinct()
                    .SelectMany(pid => _progress.GetProjectProgress(pid))
                    .GroupBy(e => e.WbsElementId)
                    .ToDictionary(g => g.Key, g => g.First());

                foreach (var e in list)
                {
                    WbsElement p;
                    if (derived.TryGetValue(e.WbsElementId, out p))
                    {
                        e.TargetQuantity = p.TargetQuantity;
                        e.CompletedQuantity = p.CompletedQuantity;
                        e.ProgressPercent = p.ProgressPercent;
                        e.EarnedAmount = p.EarnedAmount;
                        e.ProgressStatus = p.ProgressStatus;
                    }
                }

                var result = list.AsQueryable().ToDataSourceResult(request);

                // For debugging - use System.Diagnostics.Debug
                System.Diagnostics.Debug.WriteLine($"Total items: {result.Total}");

                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Read Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");

                return Json(new DataSourceResult
                {
                    Total = 0,
                    Data = new List<WbsElement>()
                }, JsonRequestBehavior.AllowGet);
            }
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult WbsElement_Create([DataSourceRequest]DataSourceRequest request, WbsElement wbsElement, int id = 0)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    int effectiveProjectInfoId = id > 0 ? id : wbsElement.ProjectInfoId;

                    if (effectiveProjectInfoId <= 0)
                    {
                        ModelState.AddModelError("ProjectInfoId", "Please select a project.");
                        return Json(new[] { wbsElement }.ToDataSourceResult(request, ModelState));
                    }

                    var entity = (WbsElement)GetObject(wbsElement);
                    entity.ProjectInfoId = effectiveProjectInfoId;
                    entity.Level = CalculateLevel(entity.ParentWbsElementId);
                    entity.DateCreated = DateTime.Now;
                    entity.LastModified = DateTime.Now;
                    entity.CreatedBy = User.Identity.Name;
                    entity.ModifiedBy = User.Identity.Name;

                    db.WbsElements.Add(entity);
                    db.SaveChanges();

                    wbsElement.WbsElementId = entity.WbsElementId;
                    wbsElement.ProjectInfoId = entity.ProjectInfoId;
                    wbsElement.Level = entity.Level;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            return Json(new[] { wbsElement }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult WbsElement_Update([DataSourceRequest]DataSourceRequest request, WbsElement wbsElement)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var entity = (WbsElement)GetObject(wbsElement);
                    entity.Level = CalculateLevel(entity.ParentWbsElementId);
                    entity.LastModified = DateTime.Now;
                    entity.ModifiedBy = User.Identity.Name;

                    db.WbsElements.Attach(entity);
                    db.Entry(entity).State = EntityState.Modified;
                    db.Entry(entity).Property(p => p.DateCreated).IsModified = false;
                    db.Entry(entity).Property(p => p.CreatedBy).IsModified = false;
                    db.SaveChanges();

                    wbsElement.Level = entity.Level;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            return Json(new[] { wbsElement }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult WbsElement_Destroy([DataSourceRequest]DataSourceRequest request, WbsElement wbsElement)
        {
            if (ModelState.IsValid)
            {
                bool hasChildren = db.WbsElements.Any(q => q.ParentWbsElementId == wbsElement.WbsElementId);
                bool hasEstimates = db.WbsEstimates.Any(q => q.WbsElementId == wbsElement.WbsElementId);

                if (hasChildren || hasEstimates)
                {
                    ModelState.AddModelError("", "This WBS element has child elements or estimates and cannot be deleted. Remove them first.");
                    return Json(new[] { wbsElement }.ToDataSourceResult(request, ModelState));
                }

                var entity = db.WbsElements.Find(wbsElement.WbsElementId);
                if (entity != null)
                {
                    db.WbsElements.Remove(entity);
                    db.SaveChanges();
                }
            }

            return Json(new[] { wbsElement }.ToDataSourceResult(request, ModelState));
        }

        private int CalculateLevel(int? parentWbsElementId)
        {
            if (!parentWbsElementId.HasValue || parentWbsElementId.Value <= 0)
            {
                return 0;
            }

            var parent = db.WbsElements.Find(parentWbsElementId.Value);
            return parent != null ? parent.Level + 1 : 0;
        }

        private object GetObject(WbsElement wbsElement)
        {
            var entity = new WbsElement
            {
                WbsElementId = wbsElement.WbsElementId,
                ProjectInfoId = wbsElement.ProjectInfoId,
                ParentWbsElementId = wbsElement.ParentWbsElementId > 0 ? wbsElement.ParentWbsElementId : null,
                WbsCode = wbsElement.WbsCode,
                WbsName = wbsElement.WbsName,
                Level = wbsElement.Level,
                SequenceNo = wbsElement.SequenceNo,
                Unit = wbsElement.Unit,
                Description = wbsElement.Description,
                Status = wbsElement.Status,
                DateCreated = wbsElement.DateCreated,
                LastModified = wbsElement.LastModified,
                CreatedBy = wbsElement.CreatedBy,
                ModifiedBy = wbsElement.ModifiedBy
            };
            return entity;
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}
