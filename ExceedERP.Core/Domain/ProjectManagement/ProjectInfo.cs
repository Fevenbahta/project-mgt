using ExceedERP.Core.Domain.Common;
using ExceedERP.Core.Domain.ProjectManagement.Setup;
using System;
using System.ComponentModel;

namespace ExceedERP.Core.Domain.ProjectManagement
{
    public class ProjectInfo : TrackUserSettingOperation
    {
        public int ProjectInfoId { get; set; }

        [DisplayName("Project Name")]
        public string ProjectName { get; set; }

        [DisplayName("Project Code")]
        public string ProjectCode { get; set; }

        [DisplayName("Project Location")]
        public string ProjectLocation { get; set; }

        [DisplayName("Project Start Date")]
        public DateTime ProjectStartDate { get; set; }

        [DisplayName("Project End Date")]
        public DateTime ProjectEndDate { get; set; }

        // ── Classification (RAD § 2) ──────────────────────────────────────
        /// <summary>FK to ProjectTypeLookup (replaces old ProjectType enum).</summary>
        [DisplayName("Project Type")]
        public int? ProjectTypeLookupId { get; set; }

        /// <summary>FK to ProjectCategory (RAD § 2.2).</summary>
        [DisplayName("Project Category")]
        public int? ProjectCategoryId { get; set; }

        /// <summary>Project Phase (RAD § 2.5).</summary>
        [DisplayName("Project Phase")]
        public ProjectPhase ProjectPhase { get; set; }

        /// <summary>Project Priority (RAD § 2.4).</summary>
        [DisplayName("Priority")]
        public ProjectPriority Priority { get; set; }

        [DisplayName("Client")]
        public string Client { get; set; }

        [DisplayName("Contract Amount")]
        public decimal ContractAmount { get; set; }

        [DisplayName("Project Summary")]
        public string ProjectSummary { get; set; }

        [DisplayName("Progress (%)")]
        public decimal ProgressPercent { get; }

        [DisplayName("Project Status")]
        public ProjectStatuses ProjectStatus { get; set; }
    }

    public class ProjectTask : TrackUserSettingOperation
    {
        public int ProjectTaskId { get; set; }
        public int ProjectInfoId { get; set; }

        [DisplayName("Task Name")]
        public string TaskName { get; set; }

        [DisplayName("Task Code")]
        public string TaskCode { get; set; }

        [DisplayName("Task Start Date")]
        public DateTime TaskStartDate { get; set; }

        [DisplayName("Task End Date")]
        public DateTime TaskEndDate { get; set; }

        [DisplayName("Responsible")]
        public string EmployeeId { get; set; }

        [DisplayName("Task Description")]
        public string TaskDescription { get; set; }
    }

    public class TaskAssignment : TrackUserSettingOperation
    {
        public int TaskAssignmentId { get; set; }
        public int ProjectInfoId { get; set; }

        [DisplayName("Task")]
        public int ProjectTaskId { get; set; }

        [DisplayName("Progress (%)")]
        public decimal Percent { get; set; }

        [DisplayName("Task Status")]
        public PMTaskStatus TaskStatus { get; set; }
    }

    // ── Enums (kept; new enums added in Setup/ProjectSetup.cs) ───────────

    public enum PMTaskStatus
    {
        New,
        Started,
        Finished,
        Pending
    }

    public enum ProjectStatuses
    {
        New,
        Started,
        Estimation,
        Pending,
        Finished
    }
}
