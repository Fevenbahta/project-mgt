using ExceedERP.Core.Domain.Common;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExceedERP.Core.Domain.ProjectManagement
{
    // Req 2.1 - Prepare initial Work Breakdown Structure (WBS) & Estimates
    // Req 4.1 - Sequence WBS elements
    public class WbsElement : TrackUserSettingOperation
    {
        public int WbsElementId { get; set; }

        [DisplayName("Project")]
        public int ProjectInfoId { get; set; }

        [DisplayName("Parent WBS Element")]
        public int? ParentWbsElementId { get; set; }

        [DisplayName("WBS Code")]
        public string WbsCode { get; set; }

        [DisplayName("WBS Name")]
        public string WbsName { get; set; }

        [DisplayName("Level")]
        public int Level { get; set; }

        [DisplayName("Sequence No")]
        public int SequenceNo { get; set; }

        [DisplayName("Unit")]
        public string Unit { get; set; }

        [DisplayName("Description")]
        public string Description { get; set; }

        [DisplayName("Status")]
        public WbsElementStatus Status { get; set; }

        // ── Derived execution figures (NOT stored) ───────────────────────────
        // Populated on read by WbsProgressService from planned WbsEstimate quantities
        // and recorded WbsProgressEntry quantities. Kept off the table so progress is
        // always live and never needs a manual percentage or a migration.

        [NotMapped]
        [DisplayName("Target Qty")]
        public decimal TargetQuantity { get; set; }

        [NotMapped]
        [DisplayName("Completed Qty")]
        public decimal CompletedQuantity { get; set; }

        [NotMapped]
        [DisplayName("Progress %")]
        public decimal ProgressPercent { get; set; }

        [NotMapped]
        [DisplayName("Earned Amount")]
        public decimal EarnedAmount { get; set; }

        // Auto status: 0% = NotStarted, 1–99% = InProgress, 100% = Completed.
        [NotMapped]
        [DisplayName("Execution Status")]
        public ExecutionStatus ProgressStatus { get; set; }
    }

    // Req 2.2 - Define quantities & rates
    public class WbsEstimate : TrackUserSettingOperation
    {
        public int WbsEstimateId { get; set; }

        [DisplayName("WBS Element")]
        public int WbsElementId { get; set; }

        [DisplayName("Item Description")]
        public string ItemDescription { get; set; }

        [DisplayName("Resource Type")]
        public EstimateResourceType ResourceType { get; set; }

        /// <summary>FK to CostCategory (Setup) — user must select from registered cost categories.</summary>
        [DisplayName("Cost Category")]
        public int? CostCategoryId { get; set; }

        [DisplayName("Unit")]
        public string Unit { get; set; }

        [DisplayName("Quantity")]
        public decimal Quantity { get; set; }

        [DisplayName("Rate")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal Rate { get; set; }

        // Quantity * Rate - computed server-side on save, stored for fast baseline snapshotting / reporting
        [DisplayName("Estimated Amount")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal EstimatedAmount { get; set; }
    }

    // Req 2.3 - Generate cost baselines & revisions
    public class CostBaseline : TrackUserSettingOperation
    {
        public int CostBaselineId { get; set; }

        [DisplayName("Project")]
        public int ProjectInfoId { get; set; }

        [DisplayName("Baseline No")]
        public int BaselineNo { get; set; }

        [DataType(DataType.Date)]
        [DisplayName("Baseline Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime BaselineDate { get; set; }

        [DisplayName("Total Baseline Amount")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal TotalBaselineAmount { get; set; }

        [DisplayName("Status")]
        public CostBaselineStatus Status { get; set; }

        [DisplayName("Revision Reason")]
        public string RevisionReason { get; set; }

        // Self-reference so revisions keep an auditable chain back to the baseline they superseded
        [DisplayName("Previous Baseline")]
        public int? PreviousCostBaselineId { get; set; }
    }

    // Snapshot of WbsEstimate quantities/rates at the time a baseline was generated/approved
    public class CostBaselineDetail
    {
        public int CostBaselineDetailId { get; set; }

        [DisplayName("Cost Baseline")]
        public int CostBaselineId { get; set; }

        [DisplayName("WBS Element")]
        public int WbsElementId { get; set; }

        [DisplayName("Baselined Quantity")]
        public decimal BaselineQuantity { get; set; }

        [DisplayName("Baselined Rate")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal BaselineRate { get; set; }

        [DisplayName("Baselined Amount")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal BaselineAmount { get; set; }

        public virtual WbsElement WbsElement { get; set; }
    
}

    // Req 2.4 - Assign billing delivery & milestones
    public class BillingMilestone : TrackUserSettingOperation
    {
        public int BillingMilestoneId { get; set; }

        [DisplayName("WBS Element")]
        public int WbsElementId { get; set; }

        [DisplayName("Milestone Name")]
        public string MilestoneName { get; set; }

        [DisplayName("Milestone %")]
        public decimal MilestonePercent { get; set; }

        [DisplayName("Milestone Amount")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal MilestoneAmount { get; set; }

        [DataType(DataType.Date)]
        [DisplayName("Due Date")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime DueDate { get; set; }

        [DisplayName("Status")]
        public BillingMilestoneStatus Status { get; set; }
    }

    public enum WbsElementStatus
    {
        Draft,
        Active,
        Completed,
        Cancelled
    }

    public enum EstimateResourceType
    {
        Material,
        Labor,
        Equipment,
        Subcontract,
        Other
    }

    public enum CostBaselineStatus
    {
        Draft,
        Approved,
        Revised,
        Superseded
    }

    public enum BillingMilestoneStatus
    {
        Pending,
        Achieved,
        Billed,
        Cancelled
    }
}
