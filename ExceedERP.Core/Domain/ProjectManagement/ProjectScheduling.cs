using ExceedERP.Core.Domain.Common;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ExceedERP.Core.Domain.ProjectManagement
{
    public enum ScheduleActivityStatus
    {
        NotStarted = 0,
        InProgress = 1,
        Completed = 2,
        Delayed = 3
    }

    public enum DependencyType
    {
        [Description("Finish-to-Start")]
        FinishToStart = 0,
        [Description("Start-to-Start")]
        StartToStart = 1,
        [Description("Finish-to-Finish")]
        FinishToFinish = 2,
        [Description("Start-to-Finish")]
        StartToFinish = 3
    }

    public enum ScheduleBaselineStatus
    {
        Draft = 0,
        Approved = 1,
        Superseded = 2
    }

    // Req 4.1 - Sequence WBS elements
    // Req 4.2 - Define activity dates & timelines
    // Req 4.3 - Edit through plans
    public class ScheduleActivity : TrackUserSettingOperation
    {
        public int ScheduleActivityId { get; set; }

        [DisplayName("Project")]
        public int ProjectInfoId { get; set; }

        // Optional link back to the costed WBS element this activity executes.
        // Nullable because not every scheduling line needs a cost line (e.g. milestones).
        [DisplayName("WBS Element")]
        public int? WbsElementId { get; set; }

        [DisplayName("Parent Activity")]
        public int? ParentScheduleActivityId { get; set; }

        [DisplayName("Activity Name")]
        [Required]
        public string ActivityName { get; set; }

        [DisplayName("Order")]
        public int OrderId { get; set; }

        [DisplayName("Planned Start")]
        public DateTime PlannedStartDate { get; set; }

        [DisplayName("Planned End")]
        public DateTime PlannedEndDate { get; set; }

        [DisplayName("Actual Start")]
        public DateTime? ActualStartDate { get; set; }

        [DisplayName("Actual End")]
        public DateTime? ActualEndDate { get; set; }

        // Stored (not computed live) so the Gantt and reports don't need to recompute on every read.
        [DisplayName("Duration (days)")]
        public int DurationDays { get; set; }

        [DisplayName("% Complete")]
        public int PercentComplete { get; set; }

        [DisplayName("Status")]
        public ScheduleActivityStatus Status { get; set; }

        [DisplayName("Milestone")]
        public bool IsMilestone { get; set; }
    }

    // Req 4.5 - Define dependencies for WBS / activities
    public class ScheduleDependency : TrackUserSettingOperation
    {
        public int ScheduleDependencyId { get; set; }

        [DisplayName("Project")]
        public int ProjectInfoId { get; set; }

        [DisplayName("Predecessor")]
        public int PredecessorActivityId { get; set; }

        [DisplayName("Successor")]
        public int SuccessorActivityId { get; set; }

        [DisplayName("Type")]
        public DependencyType DependencyType { get; set; }

        // Working days of lag/lead between the two activities. Negative = lead time.
        [DisplayName("Lag (days)")]
        public int LagDays { get; set; }
    }

    // Req 4.6 - Generate schedule baseline
    // Req 4.8 - Revise schedule baseline
    public class ScheduleBaseline : TrackUserSettingOperation
    {
        public int ScheduleBaselineId { get; set; }

        [DisplayName("Project")]
        public int ProjectInfoId { get; set; }

        [DisplayName("Baseline No")]
        public int BaselineNo { get; set; }

        [DisplayName("Baseline Date")]
        public DateTime BaselineDate { get; set; }

        [DisplayName("Status")]
        public ScheduleBaselineStatus Status { get; set; }

        [DisplayName("Revision Reason")]
        public string RevisionReason { get; set; }

        // Self-reference, same pattern as CostBaseline.PreviousCostBaselineId
        [DisplayName("Previous Baseline")]
        public int? PreviousScheduleBaselineId { get; set; }

        [DisplayName("Approved By")]
        public string ApprovedBy { get; set; }

        [DisplayName("Approved Date")]
        public DateTime? ApprovedDate { get; set; }
    }

    // Frozen snapshot of each activity's dates at the moment a baseline was generated -
    // this is what "actual vs baseline" variance reporting (Req 5.2 / 5.3) compares against.
    public class ScheduleBaselineDetail
    {
        public int ScheduleBaselineDetailId { get; set; }

        public int ScheduleBaselineId { get; set; }

        public int ScheduleActivityId { get; set; }

        public string ActivityName { get; set; }

        public DateTime BaselineStartDate { get; set; }

        public DateTime BaselineEndDate { get; set; }

        public int BaselineDurationDays { get; set; }
    }

    // Req 4.7 - Verify resource calendar
    // Simple working/non-working day calendar per project (holidays, weekends override, etc.)
    // The Gantt and duration calculations use this to skip non-working days.
    public class ResourceCalendarEntry : TrackUserSettingOperation
    {
        public int ResourceCalendarEntryId { get; set; }

        [DisplayName("Project")]
        public int ProjectInfoId { get; set; }

        [DisplayName("Date")]
        public DateTime CalendarDate { get; set; }

        [DisplayName("Working Day")]
        public bool IsWorkingDay { get; set; }

        [DisplayName("Note")]
        public string Note { get; set; }
    }

    // Req 4.7 - Resource availability windows (date ranges per resource)
    // e.g. "Crane available January–February", "Electrician available May"
    public enum ResourceAvailabilityType
    {
        [Description("Labor")]     Labor = 0,
        [Description("Equipment")] Equipment = 1,
        [Description("Material")]  Material = 2,
        [Description("Other")]     Other = 3
    }

    public class ResourceAvailability : TrackUserSettingOperation
    {
        public int ResourceAvailabilityId { get; set; }

        [DisplayName("Project")]
        public int ProjectInfoId { get; set; }

        [DisplayName("Resource Name")]
        [Required]
        [MaxLength(200)]
        public string ResourceName { get; set; }

        [DisplayName("Resource Type")]
        public ResourceAvailabilityType ResourceType { get; set; }

        [DisplayName("Available From")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime AvailableFrom { get; set; }

        [DisplayName("Available To")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime AvailableTo { get; set; }

        [DisplayName("Units Available")]
        public decimal UnitsAvailable { get; set; }

        [DisplayName("Unit")]
        [MaxLength(50)]
        public string Unit { get; set; }

        [DisplayName("Note")]
        [MaxLength(500)]
        public string Note { get; set; }
    }
    // ─────────────────────────────────────────────────────────────────────────
    // Progress tracking moved to the unified execution model.
    //
    // The former MonthlyPlan / ActualWork / ProgressUpdate chain (manual plan lines,
    // a separate daily diary, and a hand-keyed percentage roll-up) duplicated the WBS
    // and the measurements. It has been replaced by a single WbsProgressEntry recorded
    // straight against the WBS element (see ProjectExecution.cs), from which percent
    // complete, status and earned value are derived automatically.
    // ─────────────────────────────────────────────────────────────────────────
}
