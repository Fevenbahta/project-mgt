using ExceedERP.Core.Domain.Common;
using System;
using System.ComponentModel;


namespace ExceedERP.Core.Domain.ProjectManagement
{
    public class RiskManagement : TrackUserSettingOperation
    {
        public int RiskManagementId { get; set; }
        [DisplayName("Project")]
        public int ProjectInfoId { get; set; }
        [DisplayName("Risk")]
        public string Risk { get; set; }
        [DisplayName("Mitigation Plan")]
        public string MitigationPlan { get; set; }
        [DisplayName("Contigency Plan")]
        public string ContigencyPlan { get; set; }
        [DisplayName("Risk Start Name")]
        public DateTime? RiskStartDate { get; set; }
        [DisplayName("Risk End Name")]
        public DateTime? RiskEndDate { get; set; }
        [DisplayName("Responsible")]
        public string EmployeeId { get; set; }

        [DisplayName("Risk Summary")]
        public string RiskSummary { get; set; }
        [DisplayName("Risk Status")]
        public RiskStatuses RiskStatus { get; set; }

        // --- Req 6.1 - Risk registers: Assess Impact & Probability workflow step ---
        [DisplayName("Risk Category")]
        public RiskCategory RiskCategory { get; set; }
        /// <summary>FK to RiskCategoryLookup (Setup) — user must select from registered risk categories.</summary>
        [DisplayName("Risk Category")]
        public int? RiskCategoryLookupId { get; set; }
        [DisplayName("Probability")]
        public RiskLevel Probability { get; set; }
        [DisplayName("Impact")]
        public RiskLevel Impact { get; set; }
        // Computed: Probability x Impact, stored for fast sorting/filtering on the risk register grid
        [DisplayName("Risk Score")]
        public int RiskScore { get; set; }
        [DisplayName("Identified Date")]
        public DateTime? IdentifiedDate { get; set; }
        [DisplayName("Identified By")]
        public string IdentifiedBy { get; set; }
        [DisplayName("Closed Date")]
        public DateTime? ClosedDate { get; set; }
    }
    public class RiskAssignment : TrackUserSettingOperation
    {
        public int RiskAssignmentId { get; set; }
        public int ProjectInfoId { get; set; }
        [DisplayName("Risk")]
        public int RiskManagementId { get; set; }

        [DisplayName("Progress(%)")]
        public decimal Percent { get; set; }
        [DisplayName("Risk Status")]
        public RiskStatuses RiskStatus { get; set; }


    }

    // Req 6.3 - Escalation tracking (risk side - mirrors IssueEscalation for issues)
    public class RiskEscalation : TrackUserSettingOperation
    {
        public int RiskEscalationId { get; set; }
        [DisplayName("Risk")]
        public int RiskManagementId { get; set; }
        [DisplayName("Project")]
        public int ProjectInfoId { get; set; }
        [DisplayName("Escalated To")]
        public string EscalatedTo { get; set; }
        [DisplayName("Escalation Reason")]
        public string EscalationReason { get; set; }
        [DisplayName("Escalation Date")]
        public DateTime EscalationDate { get; set; }
        [DisplayName("Response")]
        public string Response { get; set; }
        [DisplayName("Response Date")]
        public DateTime? ResponseDate { get; set; }
        [DisplayName("Resolved")]
        public bool IsResolved { get; set; }
    }

    public enum RiskStatuses
    {
        OnProgress,
        Closed
    }

    public enum RiskCategory
    {
        Technical,
        Financial,
        Schedule,
        Resource,
        Contractual,
        External,
        Safety,
        Other
    }

    public enum RiskLevel
    {
        Low = 1,
        Medium = 2,
        High = 3,
        Critical = 4
    }
}
