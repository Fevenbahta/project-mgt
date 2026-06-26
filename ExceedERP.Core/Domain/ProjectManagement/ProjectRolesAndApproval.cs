using ExceedERP.Core.Domain.Common;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ExceedERP.Core.Domain.ProjectManagement
{
    // The requirement doc's "Standard User Roles" table names roles that do not exist anywhere
    // in the uploaded ApplicationRole/Identity setup. This enum gives the PM module a single,
    // authoritative list to seed ApplicationRole records from and to assign on ProjectTeamMember.
    // (User Classes section only covered PMO / Project Manager / Report Viewer - the rest below
    // were missing entirely.)
    public enum ProjectRole
    {
        [Description("Project Manager")] ProjectManager = 0,
        [Description("Planning Engineer")] PlanningEngineer = 1,
        [Description("Quantity Surveyor")] QuantitySurveyor = 2,
        [Description("Site Engineer")] SiteEngineer = 3,
        [Description("Finance Officer")] FinanceOfficer = 4,
        [Description("PMO")] PMO = 5,
        [Description("Procurement Officer")] ProcurementOfficer = 6,
        [Description("Management")] Management = 7,
        [Description("Client/User")] ClientUser = 8,
        [Description("Report Viewer")] ReportViewer = 9
    }

    // Generic process types referenced in the "Approval Hierarchy" table - kept as its own
    // entity rather than hard-coded per-module so any new workflow can reuse the same
    // Requestor -> Reviewer -> Approver chain that the doc specifies.
    public enum ApprovalProcessType
    {
        ProjectInitiation = 0,
        CostBaseline = 1,
        ScheduleBaseline = 2,
        MaterialRequest = 3,
        Billing = 4,
        RiskEscalation = 5,
        Closure = 6,
        Document = 7
    }

    public enum ApprovalStepStatus
    {
        Pending = 0,
        Reviewed = 1,
        Approved = 2,
        Rejected = 3
    }

    // One row per process instance (e.g. one Cost Baseline submission). Drives the
    // Requestor -> Reviewer -> Approver chain laid out in the "Approval Hierarchy" table,
    // which previously had no supporting data model at all.
    public class ProjectApprovalRequest : TrackUserSettingOperation
    {
        public int ProjectApprovalRequestId { get; set; }
        [DisplayName("Project")] public int ProjectInfoId { get; set; }
        [DisplayName("Process Type")] public ApprovalProcessType ProcessType { get; set; }
        // Id of the record being approved (CostBaselineId, ScheduleBaselineId, ResourceRequestId, etc.)
        [DisplayName("Reference Id")] public int ReferenceId { get; set; }

        [DisplayName("Requested By")] public string RequestedBy { get; set; }
        [DisplayName("Requested Date")] public DateTime RequestedDate { get; set; }

        [DisplayName("Reviewer")] public string ReviewerName { get; set; }
        [DisplayName("Reviewed Date")] public DateTime? ReviewedDate { get; set; }
        [DisplayName("Review Comment")] public string ReviewComment { get; set; }

        [DisplayName("Approver")] public string ApproverName { get; set; }
        [DisplayName("Approved Date")] public DateTime? ApprovedDate { get; set; }
        [DisplayName("Approval Comment")] public string ApprovalComment { get; set; }

        [DisplayName("Status")] public ApprovalStepStatus Status { get; set; }
    }
}
