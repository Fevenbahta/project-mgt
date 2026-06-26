using ExceedERP.Core.Domain.Common;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ExceedERP.Core.Domain.ProjectManagement
{
    public enum ProjectCharterStatus { Draft = 0, SubmittedForApproval = 1, Approved = 2, Rejected = 3 }

    // Project Initiation Workflow key output "Project Charter Preparation" - did not exist.
    public class ProjectCharter : TrackUserSettingOperation
    {
        public int ProjectCharterId { get; set; }
        [DisplayName("Project")] public int ProjectInfoId { get; set; }
        [Required][DisplayName("Charter Title")] public string CharterTitle { get; set; }
        [DisplayName("Business Case")] public string BusinessCase { get; set; }
        [DisplayName("Objectives")] public string Objectives { get; set; }
        [DisplayName("Scope Statement")] public string ScopeStatement { get; set; }
        [DisplayName("Key Deliverables")] public string KeyDeliverables { get; set; }
        [DisplayName("Assumptions")] public string Assumptions { get; set; }
        [DisplayName("Constraints")] public string Constraints { get; set; }
        [DisplayName("Sponsor")] public string Sponsor { get; set; }
        [DisplayName("Project Manager")] public string ProjectManagerName { get; set; }
        [DisplayName("Status")] public ProjectCharterStatus Status { get; set; }
        [DisplayName("Approved By")] public string ApprovedBy { get; set; }
        [DisplayName("Approved Date")] public DateTime? ApprovedDate { get; set; }
        // "Project Kick-Off" step in the workflow
        [DisplayName("Kick-Off Date")] public DateTime? KickOffDate { get; set; }
    }

    // Project Initiation Workflow key output "Assigned Project Team" - the existing
    // TaskAssignment class only links a person to a single ProjectTask, there was no
    // record of who is on the project team overall, with what PM-specific role.
    public class ProjectTeamMember : TrackUserSettingOperation
    {
        public int ProjectTeamMemberId { get; set; }
        [DisplayName("Project")] public int ProjectInfoId { get; set; }
        [DisplayName("Employee")] public string EmployeeId { get; set; }
        [DisplayName("Project Role")] public ProjectRole ProjectRole { get; set; }
        [DisplayName("Allocation (%)")] public decimal AllocationPercent { get; set; }
        [DisplayName("Start Date")] public DateTime StartDate { get; set; }
        [DisplayName("End Date")] public DateTime? EndDate { get; set; }
        [DisplayName("Is Active")] public bool IsActive { get; set; }
        [DisplayName("Department")] public string Department { get; set; }
        [DisplayName("Notes")] public string Notes { get; set; }
    }
}
