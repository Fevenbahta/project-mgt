using ExceedERP.Core.Domain.Common;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ExceedERP.Core.Domain.ProjectManagement.Setup
{
    // ══════════════════════════════════════════════════════════════════
    // GROUP 1 — Project Parameter  (RAD § 1)
    // Single-row system-wide defaults; seed one record at startup.
    // ══════════════════════════════════════════════════════════════════

    /// <summary>System-wide project management parameter defaults (RAD Group 1).</summary>
    public class ProjectParameter : TrackUserSettingOperation
    {
        public int ProjectParameterId { get; set; }

        [DisplayName("Default Project Status")]
        public ProjectStatuses DefaultProjectStatus { get; set; }

        [DisplayName("Default Priority")]
        public ProjectPriority DefaultPriority { get; set; }

        [DisplayName("Progress Calculation Method")]
        public ProgressCalculationMethod ProgressCalculationMethod { get; set; }

        [DisplayName("Auto-close Activities")]
        public bool AutoCloseActivities { get; set; }

        [DisplayName("Allow Baseline Revision")]
        public bool AllowBaselineRevision { get; set; }
    }

    public enum ProgressCalculationMethod
    {
        [Description("Quantity Based")]  QuantityBased = 0,
        [Description("Cost Based")]      CostBased     = 1,
        [Description("Time Based")]      TimeBased     = 2
    }

    // ══════════════════════════════════════════════════════════════════
    // GROUP 2 — Project Classification Setup  (RAD § 2)
    // ══════════════════════════════════════════════════════════════════

    /// <summary>Lookup: Project Type (RAD § 2.1) — replaces the old hard-coded Supplier/Client enum.</summary>
    public class ProjectTypeLookup : TrackUserSettingOperation
    {
        public int ProjectTypeLookupId { get; set; }

        [Required]
        [DisplayName("Project Type Code")]
        [MaxLength(20)]
        public string ProjectTypeCode { get; set; }

        [Required]
        [DisplayName("Description")]
        [MaxLength(200)]
        public string Description { get; set; }

        [DisplayName("Is Active")]
        public bool IsActive { get; set; } = true;
    }

    /// <summary>Lookup: Project Category (RAD § 2.2).</summary>
    public class ProjectCategory : TrackUserSettingOperation
    {
        public int ProjectCategoryId { get; set; }

        [Required]
        [DisplayName("Category Code")]
        [MaxLength(20)]
        public string CategoryCode { get; set; }

        [Required]
        [DisplayName("Description")]
        [MaxLength(200)]
        public string Description { get; set; }

        [DisplayName("Is Active")]
        public bool IsActive { get; set; } = true;
    }

    // § 2.3 — Project Status  (used as enum on ProjectInfo; included here as seed reference)
    // Draft | Approved | Active | Suspended | Closed
    public enum ProjectStatusSetup
    {
        [Description("Draft")]     Draft     = 0,
        [Description("Approved")]  Approved  = 1,
        [Description("Active")]    Active    = 2,
        [Description("Suspended")] Suspended = 3,
        [Description("Closed")]    Closed    = 4
    }

    // § 2.4 — Project Priority  (enum; used as default in ProjectParameter and on ProjectInfo)
    public enum ProjectPriority
    {
        [Description("Critical")] Critical = 0,
        [Description("High")]     High     = 1,
        [Description("Medium")]   Medium   = 2,
        [Description("Low")]      Low      = 3
    }

    // § 2.5 — Project Phase  (enum; carried on ScheduleActivity and ProjectInfo)
    public enum ProjectPhase
    {
        [Description("Initiation")] Initiation = 0,
        [Description("Planning")]   Planning   = 1,
        [Description("Execution")]  Execution  = 2,
        [Description("Monitoring")] Monitoring = 3,
        [Description("Closure")]    Closure    = 4
    }

    // ══════════════════════════════════════════════════════════════════
    // GROUP 3 — Cost & Billing Setup  (RAD § 3)
    // ══════════════════════════════════════════════════════════════════

    /// <summary>Lookup: Cost Category (RAD § 3.1).</summary>
    public class CostCategory : TrackUserSettingOperation
    {
        public int CostCategoryId { get; set; }

        [Required]
        [DisplayName("Category Code")]
        [MaxLength(20)]
        public string CategoryCode { get; set; }

        [Required]
        [DisplayName("Description")]
        [MaxLength(200)]
        public string Description { get; set; }

        [DisplayName("Cost Category Type")]
        public CostCategoryType CostCategoryType { get; set; }

        [DisplayName("Is Active")]
        public bool IsActive { get; set; } = true;
    }

    public enum CostCategoryType
    {
        [Description("Labor")]       Labor       = 0,
        [Description("Material")]    Material    = 1,
        [Description("Equipment")]   Equipment   = 2,
        [Description("Direct Cost")] DirectCost  = 3,
        [Description("Indirect Cost")]IndirectCost = 4,
        [Description("Other")]       Other       = 5
    }

    /// <summary>Lookup: Billing Type (RAD § 3.2) — now a configurable table, not an enum.</summary>
    public class BillingTypeLookup : TrackUserSettingOperation
    {
        public int BillingTypeLookupId { get; set; }

        [Required]
        [DisplayName("Billing Type Code")]
        [MaxLength(20)]
        public string BillingTypeCode { get; set; }

        [Required]
        [DisplayName("Description")]
        [MaxLength(200)]
        public string Description { get; set; }

        // Account codes per billing type — used by finance integration
        [DisplayName("Asset Account Code")]
        [MaxLength(50)]
        public string AssetAccountCode { get; set; }

        [DisplayName("Revenue Account Code")]
        [MaxLength(50)]
        public string RevenueAccountCode { get; set; }

        [DisplayName("Payable Account Code")]
        [MaxLength(50)]
        public string PayableAccountCode { get; set; }

        [DisplayName("Retention Account Code")]
        [MaxLength(50)]
        public string RetentionAccountCode { get; set; }

        [DisplayName("Cost Account Code")]
        [MaxLength(50)]
        public string CostAccountCode { get; set; }

        [DisplayName("Is Active")]
        public bool IsActive { get; set; } = true;
    }

    // ══════════════════════════════════════════════════════════════════
    // GROUP 4 — Risk & Issue Setup  (RAD § 4)
    // ══════════════════════════════════════════════════════════════════

    /// <summary>Lookup: Risk Category lookup (RAD § 4.1) — extends the RiskCategory enum with DB rows.</summary>
    public class RiskCategoryLookup : TrackUserSettingOperation
    {
        public int RiskCategoryLookupId { get; set; }

        [Required]
        [DisplayName("Category Code")]
        [MaxLength(30)]
        public string CategoryCode { get; set; }

        [Required]
        [DisplayName("Description")]
        [MaxLength(200)]
        public string Description { get; set; }

        [DisplayName("Default Probability")]
        public RiskLevel DefaultProbability { get; set; }

        [DisplayName("Default Impact")]
        public RiskLevel DefaultImpact { get; set; }

        [DisplayName("Is Active")]
        public bool IsActive { get; set; } = true;
    }

    /// <summary>Lookup: Issue Category (RAD § 4.2).</summary>
    public class IssueCategoryLookup : TrackUserSettingOperation
    {
        public int IssueCategoryLookupId { get; set; }

        [Required]
        [DisplayName("Category Code")]
        [MaxLength(30)]
        public string CategoryCode { get; set; }

        [Required]
        [DisplayName("Description")]
        [MaxLength(200)]
        public string Description { get; set; }

        [DisplayName("Sub-category")]
        [MaxLength(200)]
        public string SubCategory { get; set; }

        [DisplayName("Is Active")]
        public bool IsActive { get; set; } = true;
    }

    // ══════════════════════════════════════════════════════════════════
    // GROUP 5 — Monitoring & Analytics Setup  (RAD § 5)
    // ══════════════════════════════════════════════════════════════════

    /// <summary>Threshold setup (RAD § 5.1): Green / Yellow / Red bands for KPI dashboards.</summary>
    public class ProgressThreshold : TrackUserSettingOperation
    {
        public int ProgressThresholdId { get; set; }

        [Required]
        [DisplayName("Threshold Name")]
        [MaxLength(50)]
        public string ThresholdName { get; set; }

        /// <summary>Lower bound inclusive (e.g. 70 for Yellow).</summary>
        [DisplayName("Minimum (%)")]
        public decimal MinPercent { get; set; }

        /// <summary>Upper bound inclusive (e.g. 89 for Yellow).</summary>
        [DisplayName("Maximum (%)")]
        public decimal MaxPercent { get; set; }

        [DisplayName("Color Code")]
        [MaxLength(20)]
        public string ColorCode { get; set; }     // e.g. "Green", "#28a745"

        [DisplayName("Status Label")]
        [MaxLength(50)]
        public string StatusLabel { get; set; }   // e.g. "On Track", "At Risk", "Critical"

        [DisplayName("Variance Type")]
        public VarianceType VarianceType { get; set; }
    }

    public enum VarianceType
    {
        [Description("Schedule Variance")] ScheduleVariance = 0,
        [Description("Cost Variance")]     CostVariance     = 1
    }

    // ══════════════════════════════════════════════════════════════════
    // GROUP 6 — Document Management Setup  (RAD § 6)
    // ══════════════════════════════════════════════════════════════════

    /// <summary>
    ///   Configurable document type lookup (RAD § 6) — supplements the DocumentCategory enum.
    ///   Allows administrators to add new document types without code changes.
    /// </summary>
    public class DocumentTypeLookup : TrackUserSettingOperation
    {
        public int DocumentTypeLookupId { get; set; }

        [Required]
        [DisplayName("Document Type Code")]
        [MaxLength(30)]
        public string DocumentTypeCode { get; set; }

        [Required]
        [DisplayName("Description")]
        [MaxLength(200)]
        public string Description { get; set; }

        /// <summary>Whether major/minor versioning is enforced for this document type.</summary>
        [DisplayName("Version Control Required")]
        public bool VersionControlRequired { get; set; }

        [DisplayName("Major Version")]
        public int DefaultMajorVersion { get; set; } = 1;

        [DisplayName("Minor Version")]
        public int DefaultMinorVersion { get; set; } = 0;

        [DisplayName("Is Active")]
        public bool IsActive { get; set; } = true;
    }
}
