using System.Collections.Generic;
using ExceedERP.Core.Domain.ProjectManagement;

namespace ExceedERP.ApplicationServices.ProjectManagement.Execution
{
    /// <summary>
    /// Derives execution figures (completed qty, % complete, status, earned value)
    /// from recorded <see cref="WbsProgressEntry"/> rows against the planned
    /// <see cref="WbsEstimate"/> quantities. The WBS is the single source of truth —
    /// nothing here is keyed in by the user, it is all calculated.
    /// </summary>
    public interface IWbsProgressService
    {
        /// <summary>Planned (target) quantity for a WBS element, summed from its estimates.</summary>
        decimal GetTargetQuantity(int wbsElementId);

        /// <summary>Latest estimate rate for a WBS element (used to snapshot entry amounts).</summary>
        decimal GetRate(int wbsElementId);

        /// <summary>Total completed quantity recorded against a WBS element.</summary>
        decimal GetCompletedQuantity(int wbsElementId);

        /// <summary>0–100 % complete for a single WBS element (leaf-level, quantity based).</summary>
        decimal GetPercentComplete(int wbsElementId);

        /// <summary>Auto status: 0% = NotStarted, 1–99% = InProgress, 100% = Completed.</summary>
        ExecutionStatus GetStatus(decimal percentComplete);

        /// <summary>
        /// Returns every WBS element of a project with its derived figures populated
        /// (TargetQuantity, CompletedQuantity, ProgressPercent, EarnedAmount, ProgressStatus),
        /// rolling parent elements up from their children weighted by estimated amount.
        /// </summary>
        List<WbsElement> GetProjectProgress(int projectInfoId);

        /// <summary>Overall % complete for a whole project (amount-weighted roll-up).</summary>
        decimal GetProjectPercentComplete(int projectInfoId);
    }
}
