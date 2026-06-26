using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using ExceedERP.Core.Domain.ProjectManagement;
using ExceedERP.DataAccess.Context;

namespace ExceedERP.Web.Areas.ProjectManagement.Controllers
{
    // [AuthorizeRoles(ProjectManagementRole.ProjectManagementEmployee)]
    public class CostBaselineController : Controller
    {
        private ProjectDbContext db = new ProjectDbContext();

        public ActionResult Index()
        {
            ViewData["Projects"] = db.ProjectInfos.ToList();

            return View();
        }

        public ActionResult CostBaselineDetail_Read([DataSourceRequest]DataSourceRequest request, int id = 0)
        {
            var details = from d in db.CostBaselineDetails
                          join w in db.WbsElements on d.WbsElementId equals w.WbsElementId
                          where id == 0 || d.CostBaselineId == id
                          select new CostBaselineDetail // Target the original domain entity directly
                          {
                              CostBaselineDetailId = d.CostBaselineDetailId,
                              CostBaselineId = d.CostBaselineId,
                              WbsElementId = d.WbsElementId,
                              BaselineQuantity = d.BaselineQuantity,
                              BaselineRate = d.BaselineRate,
                              BaselineAmount = d.BaselineAmount,
                              WbsElement = new WbsElement // Instantiate the navigation property object
                              {
                                  WbsCode = w.WbsCode,
                                  WbsName = w.WbsName
                              }
                          };

            DataSourceResult result = details.ToDataSourceResult(request);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public ActionResult CostBaseline_Read([DataSourceRequest]DataSourceRequest request, int id = 0)
        {
            // Filter by project ID if one is selected, otherwise get everything
            var baselines = db.CostBaselines
                              .Where(b => id == 0 || b.ProjectInfoId == id);

            return Json(baselines.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        // Req 2.3 - Generate cost baselines & revisions.
        // Snapshots every current WbsEstimate under the project into CostBaselineDetail rows,
        // and supersedes the prior Approved baseline (if any), keeping an auditable chain.
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult GenerateBaseline(int projectInfoId, string revisionReason)
        {
            if (projectInfoId <= 0)
            {
                return Json(new { success = false, message = "Please select a project." });
            }

            try
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    var previousBaseline = db.CostBaselines
                        .Where(b => b.ProjectInfoId == projectInfoId && b.Status == CostBaselineStatus.Approved)
                        .OrderByDescending(b => b.BaselineNo)
                        .FirstOrDefault();

                    var wbsElementIds = db.WbsElements
                        .Where(w => w.ProjectInfoId == projectInfoId)
                        .Select(w => w.WbsElementId)
                        .ToList();

                    var estimates = db.WbsEstimates
                        .Where(e => wbsElementIds.Contains(e.WbsElementId))
                        .ToList();

                    if (!estimates.Any())
                    {
                        return Json(new { success = false, message = "No WBS estimates found for this project. Add estimates before generating a baseline." });
                    }

                    int nextBaselineNo = (db.CostBaselines.Where(b => b.ProjectInfoId == projectInfoId)
                        .Select(b => (int?)b.BaselineNo).Max() ?? 0) + 1;

                    var newBaseline = new CostBaseline
                    {
                        ProjectInfoId = projectInfoId,
                        BaselineNo = nextBaselineNo,
                        BaselineDate = DateTime.Now,
                        TotalBaselineAmount = estimates.Sum(e => e.EstimatedAmount),
                        Status = CostBaselineStatus.Approved,
                        RevisionReason = nextBaselineNo == 1 ? "Initial baseline" : revisionReason,
                        PreviousCostBaselineId = previousBaseline != null ? previousBaseline.CostBaselineId : (int?)null,
                        DateCreated = DateTime.Now,
                        LastModified = DateTime.Now,
                        CreatedBy = User.Identity.Name,
                        ModifiedBy = User.Identity.Name
                    };

                    db.CostBaselines.Add(newBaseline);
                    db.SaveChanges();

                    // group by WBS element so estimates of the same element roll up into one baseline line
                    var detailLines = estimates
                        .GroupBy(e => e.WbsElementId)
                        .Select(g => new CostBaselineDetail
                        {
                            CostBaselineId = newBaseline.CostBaselineId,
                            WbsElementId = g.Key,
                            BaselineQuantity = g.Sum(x => x.Quantity),
                            BaselineRate = g.Sum(x => x.Quantity) != 0 ? g.Sum(x => x.EstimatedAmount) / g.Sum(x => x.Quantity) : 0,
                            BaselineAmount = g.Sum(x => x.EstimatedAmount)
                        });

                    db.CostBaselineDetails.AddRange(detailLines);

                    if (previousBaseline != null)
                    {
                        previousBaseline.Status = CostBaselineStatus.Superseded;
                        previousBaseline.LastModified = DateTime.Now;
                        previousBaseline.ModifiedBy = User.Identity.Name;
                        db.Entry(previousBaseline).State = EntityState.Modified;
                    }

                    db.SaveChanges();
                    transaction.Commit();

                    return Json(new { success = true, message = "Baseline #" + nextBaselineNo + " generated.", baselineId = newBaseline.CostBaselineId });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult CostBaseline_Update([DataSourceRequest]DataSourceRequest request, CostBaseline costBaseline)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var entity = db.CostBaselines.Find(costBaseline.CostBaselineId);
                    if (entity != null)
                    {
                        entity.Status = costBaseline.Status;
                        entity.RevisionReason = costBaseline.RevisionReason;
                        entity.LastModified = DateTime.Now;
                        entity.ModifiedBy = User.Identity.Name;
                        db.SaveChanges();
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            return Json(new[] { costBaseline }.ToDataSourceResult(request, ModelState));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult CostBaseline_Destroy([DataSourceRequest]DataSourceRequest request, CostBaseline costBaseline)
        {
            if (ModelState.IsValid)
            {
                var details = db.CostBaselineDetails.Where(d => d.CostBaselineId == costBaseline.CostBaselineId);
                if (details.Any())
                {
                    db.CostBaselineDetails.RemoveRange(details);
                    db.SaveChanges();
                }

                var entity = db.CostBaselines.Find(costBaseline.CostBaselineId);
                if (entity != null)
                {
                    db.CostBaselines.Remove(entity);
                    db.SaveChanges();
                }
            }

            return Json(new[] { costBaseline }.ToDataSourceResult(request, ModelState));
        }

        protected override void Dispose(bool disposing)
        {
            db.Dispose();
            base.Dispose(disposing);
        }
    }
}
