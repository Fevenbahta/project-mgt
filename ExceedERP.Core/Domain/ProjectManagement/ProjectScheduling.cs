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
    // Req 4.4 / Monitoring & Control — Progress Tracking
    //
    // Flow:  MonthlyPlan  ←──  ActualWork (daily execution log)
    //                     ←──  ProgressUpdate (period roll-up / sign-off)
    //
    // ActualWork:    granular execution diary — who did what, when, how many hours/units
    // ProgressUpdate: weekly/monthly summary that rolls up ActualWork and updates
    //                 MonthlyPlan.ActualPercent + MonthlyPlan.ActualAmount
    // ─────────────────────────────────────────────────────────────────────────

    public enum ActualWorkType
    {
        [Description("Labour")]    Labour    = 0,
        [Description("Equipment")] Equipment = 1,
        [Description("Material")]  Material  = 2,
        [Description("Other")]     Other     = 3
    }

    public enum ProgressUpdateStatus
    {
        [Description("Draft")]     Draft     = 0,
        [Description("Submitted")] Submitted = 1,
        [Description("Reviewed")]  Reviewed  = 2,
        [Description("Approved")]  Approved  = 3,
        [Description("Rejected")]  Rejected  = 4
    }

    /// <summary>
    /// One execution diary entry — a single day's work recorded against a Monthly Plan line.
    /// Multiple ActualWork entries roll up into a ProgressUpdate.
    /// </summary>
    public class ActualWork : TrackUserSettingOperation
    {
        public int ActualWorkId { get; set; }

        [DisplayName("Monthly Plan")]
        public int MonthlyPlanId { get; set; }

        [DisplayName("WBS Element")]
        public int? WbsElementId { get; set; }

        [DisplayName("Work Date")]
        [DataType(DataType.Date)]
        public DateTime WorkDate { get; set; }

        [DisplayName("Work Type")]
        public ActualWorkType WorkType { get; set; }

        [DisplayName("Description")]
        [MaxLength(500)]
        public string Description { get; set; }

        [DisplayName("Planned Qty")]
        public decimal PlannedQuantity { get; set; }

        [DisplayName("Actual Qty")]
        public decimal ActualQuantity { get; set; }

        [DisplayName("Unit")]
        [MaxLength(50)]
        public string Unit { get; set; }

        [DisplayName("Hours Spent")]
        public decimal HoursSpent { get; set; }

        [DisplayName("Amount")]
        public decimal Amount { get; set; }

        [DisplayName("Recorded By")]
        [MaxLength(200)]
        public string RecordedBy { get; set; }

        [DisplayName("Remarks")]
        [MaxLength(500)]
        public string Remarks { get; set; }

        // Navigation
        public virtual MonthlyPlan MonthlyPlan { get; set; }
        public virtual WbsElement  WbsElement  { get; set; }
    }

    /// <summary>
    /// Period progress roll-up (weekly / monthly). Aggregates ActualWork entries under
    /// a MonthlyPlan line and records the cumulative % complete + actual spend.
    /// On approval, MonthlyPlan.ActualPercent and MonthlyPlan.ActualAmount are updated.
    /// </summary>
    public class ProgressUpdate : TrackUserSettingOperation
    {
        public int ProgressUpdateId { get; set; }

        [DisplayName("Monthly Plan")]
        public int MonthlyPlanId { get; set; }

        [DisplayName("WBS Element")]
        public int? WbsElementId { get; set; }

        [DisplayName("Report Period From")]
        [DataType(DataType.Date)]
        public DateTime PeriodFrom { get; set; }

        [DisplayName("Report Period To")]
        [DataType(DataType.Date)]
        public DateTime PeriodTo { get; set; }

        [DisplayName("Cumulative % Complete")]
        public decimal CumulativePercent { get; set; }

        [DisplayName("Period % Achieved")]
        public decimal PeriodPercent { get; set; }

        [DisplayName("Planned % (this period)")]
        public decimal PlannedPercent { get; set; }

        [DisplayName("Variance %")]
        public decimal VariancePercent { get; set; }    // CumulativePercent - PlannedPercent

        [DisplayName("Actual Cost (period)")]
        public decimal PeriodActualCost { get; set; }

        [DisplayName("Cumulative Actual Cost")]
        public decimal CumulativeActualCost { get; set; }

        [DisplayName("Status")]
        public ProgressUpdateStatus Status { get; set; }

        [DisplayName("Submitted By")]
        [MaxLength(200)]
        public string SubmittedBy { get; set; }

        [DisplayName("Reviewed By")]
        [MaxLength(200)]
        public string ReviewedBy { get; set; }

        [DisplayName("Reviewed Date")]
        public DateTime? ReviewedDate { get; set; }

        [DisplayName("Notes")]
        [MaxLength(1000)]
        public string Notes { get; set; }

        // Navigation
        public virtual MonthlyPlan MonthlyPlan { get; set; }
        public virtual WbsElement  WbsElement  { get; set; }
    }
}
