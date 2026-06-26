using ExceedERP.Core.Domain.Common;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ExceedERP.Core.Domain.ProjectManagement
{
    public enum IssueStatus  { Open = 0, InProgress = 1, Escalated = 2, Resolved = 3, Closed = 4 }
    public enum IssuePriority { Low = 0, Medium = 1, High = 2, Critical = 3 }
    public enum IssueCategory { Technical = 0, Resource = 1, Scope = 2, Financial = 3, External = 4, Other = 5 }

    // Req 6.2 - Issue logs
    public class IssueLog : TrackUserSettingOperation
    {
        public int IssueLogId { get; set; }

        [DisplayName("Project")] public int ProjectInfoId { get; set; }
        [Required][DisplayName("Issue Title")] public string IssueTitle { get; set; }
        [DisplayName("Category")] public IssueCategory Category { get; set; }
        /// <summary>FK to IssueCategoryLookup (Setup) — user must select from registered issue categories.</summary>
        [DisplayName("Category")] public int? IssueCategoryLookupId { get; set; }
        [DisplayName("Priority")] public IssuePriority Priority { get; set; }
        [DisplayName("Status")] public IssueStatus Status { get; set; }
        [DisplayName("Date Raised")] public DateTime DateRaised { get; set; }
        [DisplayName("Raised By")] public string RaisedBy { get; set; }
        [DisplayName("Assigned To")] public string AssignedTo { get; set; }
        [DisplayName("Description")] public string Description { get; set; }
        [DisplayName("Resolution Action")] public string ResolutionAction { get; set; }  // Req 6.4
        [DisplayName("Date Resolved")] public DateTime? DateResolved { get; set; }
        [DisplayName("Root Cause")] public string RootCause { get; set; }
    }

    // Req 6.3 - Escalation tracking
    public class IssueEscalation : TrackUserSettingOperation
    {
        public int IssueEscalationId { get; set; }

        [DisplayName("Issue")] public int IssueLogId { get; set; }
        [DisplayName("Project")] public int ProjectInfoId { get; set; }
        [DisplayName("Escalated To")] public string EscalatedTo { get; set; }
        [DisplayName("Escalation Reason")] public string EscalationReason { get; set; }
        [DisplayName("Escalation Date")] public DateTime EscalationDate { get; set; }
        [DisplayName("Response")] public string Response { get; set; }
        [DisplayName("Response Date")] public DateTime? ResponseDate { get; set; }
        [DisplayName("Resolved")] public bool IsResolved { get; set; }
    }
}
