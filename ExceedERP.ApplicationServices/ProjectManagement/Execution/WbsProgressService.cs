using System.Collections.Generic;
using System.Linq;
using ExceedERP.Core.Domain.ProjectManagement;
using ExceedERP.DataAccess.Context;

namespace ExceedERP.ApplicationServices.ProjectManagement.Execution
{
    /// <summary>
    /// Quantity / earned-value based progress calculation. Leaf WBS elements are scored
    /// from their own completed-vs-target quantity; parent elements roll their subtree up
    /// weighted by estimated amount so mixed units still aggregate correctly.
    /// </summary>
    public class WbsProgressService : IWbsProgressService
    {
        private struct Agg
        {
            public decimal Qty;
            public decimal Amt;
        }

        public decimal GetTargetQuantity(int wbsElementId)
        {
            using (var db = new ProjectDbContext())
                return db.WbsEstimates
                         .Where(e => e.WbsElementId == wbsElementId)
                         .Select(e => (decimal?)e.Quantity)
                         .Sum() ?? 0m;
        }

        public decimal GetRate(int wbsElementId)
        {
            using (var db = new ProjectDbContext())
                return db.WbsEstimates
                         .Where(e => e.WbsElementId == wbsElementId)
                         .OrderByDescending(e => e.WbsEstimateId)
                         .Select(e => (decimal?)e.Rate)
                         .FirstOrDefault() ?? 0m;
        }

        public decimal GetCompletedQuantity(int wbsElementId)
        {
            using (var db = new ProjectDbContext())
                return db.WbsProgressEntries
                         .Where(p => p.WbsElementId == wbsElementId)
                         .Select(p => (decimal?)p.CompletedQuantity)
                         .Sum() ?? 0m;
        }

        public decimal GetPercentComplete(int wbsElementId)
        {
            var target = GetTargetQuantity(wbsElementId);
            if (target <= 0m) return 0m;
            var pct = GetCompletedQuantity(wbsElementId) / target * 100m;
            return Clamp(pct);
        }

        public ExecutionStatus GetStatus(decimal percentComplete)
        {
            if (percentComplete <= 0m) return ExecutionStatus.NotStarted;
            if (percentComplete >= 100m) return ExecutionStatus.Completed;
            return ExecutionStatus.InProgress;
        }

        public List<WbsElement> GetProjectProgress(int projectInfoId)
        {
            using (var db = new ProjectDbContext())
            {
                var elements = db.WbsElements
                    .Where(w => w.ProjectInfoId == projectInfoId)
                    .OrderBy(w => w.SequenceNo)
                    .ToList();

                if (elements.Count == 0) return elements;

                var ids = elements.Select(e => e.WbsElementId).ToList();

                var targetByEl = db.WbsEstimates
                    .Where(e => ids.Contains(e.WbsElementId))
                    .GroupBy(e => e.WbsElementId)
                    .Select(g => new { Key = g.Key, Qty = g.Sum(x => (decimal?)x.Quantity), Amt = g.Sum(x => (decimal?)x.EstimatedAmount) })
                    .ToDictionary(x => x.Key, x => new Agg { Qty = x.Qty ?? 0m, Amt = x.Amt ?? 0m });

                var earnedByEl = db.WbsProgressEntries
                    .Where(p => ids.Contains(p.WbsElementId))
                    .GroupBy(p => p.WbsElementId)
                    .Select(g => new { Key = g.Key, Qty = g.Sum(x => (decimal?)x.CompletedQuantity), Amt = g.Sum(x => (decimal?)x.Amount) })
                    .ToDictionary(x => x.Key, x => new Agg { Qty = x.Qty ?? 0m, Amt = x.Amt ?? 0m });

                var childrenOf = elements
                    .Where(e => e.ParentWbsElementId.HasValue)
                    .GroupBy(e => e.ParentWbsElementId.Value)
                    .ToDictionary(g => g.Key, g => g.Select(x => x.WbsElementId).ToList());

                foreach (var el in elements)
                {
                    decimal subtreeTargetAmt = 0m, subtreeEarnedAmt = 0m;
                    AccumulateSubtree(el.WbsElementId, childrenOf, targetByEl, earnedByEl, ref subtreeTargetAmt, ref subtreeEarnedAmt);

                    Agg ownTarget; targetByEl.TryGetValue(el.WbsElementId, out ownTarget);
                    Agg ownEarned; earnedByEl.TryGetValue(el.WbsElementId, out ownEarned);

                    el.TargetQuantity = ownTarget.Qty;
                    el.CompletedQuantity = ownEarned.Qty;
                    el.EarnedAmount = subtreeEarnedAmt;

                    decimal pct;
                    if (subtreeTargetAmt > 0m)
                        pct = subtreeEarnedAmt / subtreeTargetAmt * 100m;     // amount-weighted (handles parents & mixed units)
                    else if (el.TargetQuantity > 0m)
                        pct = el.CompletedQuantity / el.TargetQuantity * 100m; // quantity fallback when no rates
                    else
                        pct = 0m;

                    el.ProgressPercent = Clamp(pct);
                    el.ProgressStatus = GetStatus(el.ProgressPercent);
                }

                return elements;
            }
        }

        public decimal GetProjectPercentComplete(int projectInfoId)
        {
            using (var db = new ProjectDbContext())
            {
                var ids = db.WbsElements.Where(w => w.ProjectInfoId == projectInfoId)
                                        .Select(w => w.WbsElementId).ToList();
                if (ids.Count == 0) return 0m;

                var targetAmt = db.WbsEstimates.Where(e => ids.Contains(e.WbsElementId))
                                  .Select(e => (decimal?)e.EstimatedAmount).Sum() ?? 0m;
                var earnedAmt = db.WbsProgressEntries.Where(p => ids.Contains(p.WbsElementId))
                                  .Select(p => (decimal?)p.Amount).Sum() ?? 0m;

                if (targetAmt <= 0m) return 0m;
                return Clamp(earnedAmt / targetAmt * 100m);
            }
        }

        private static void AccumulateSubtree(
            int elementId,
            Dictionary<int, List<int>> childrenOf,
            Dictionary<int, Agg> targetByEl,
            Dictionary<int, Agg> earnedByEl,
            ref decimal targetAmt,
            ref decimal earnedAmt)
        {
            Agg t; if (targetByEl.TryGetValue(elementId, out t)) targetAmt += t.Amt;
            Agg e; if (earnedByEl.TryGetValue(elementId, out e)) earnedAmt += e.Amt;

            List<int> children;
            if (childrenOf.TryGetValue(elementId, out children))
                foreach (var childId in children)
                    AccumulateSubtree(childId, childrenOf, targetByEl, earnedByEl, ref targetAmt, ref earnedAmt);
        }

        private static decimal Clamp(decimal pct)
        {
            if (pct < 0m) pct = 0m;
            if (pct > 100m) pct = 100m;
            return decimal.Round(pct, 2);
        }
    }
}
