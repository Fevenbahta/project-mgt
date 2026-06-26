using ExceedERP.Core.Domain.Common;
using ExceedERP.Core.Domain.ProjectManagement;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ExceedERP.Core.Domain.ProjectManagement
{
    public enum MonthlyPlanStatus { Draft = 0, Submitted = 1, Approved = 2, Superseded = 3 }

    // Req 4.4 - Select & save monthly plans
    // One record per WBS activity per month, storing planned vs actual for that month.
    public class MonthlyPlan : TrackUserSettingOperation
    {
        public int MonthlyPlanId { get; set; }
        [DisplayName("Project")] public int ProjectInfoId { get; set; }
        [DisplayName("Schedule Activity")] public int? ScheduleActivityId { get; set; }
        [DisplayName("WBS Element")] public int? WbsElementId { get; set; }
        [DisplayName("Plan Year")] public int PlanYear { get; set; }
        [DisplayName("Plan Month")] public int PlanMonth { get; set; }
        [DisplayName("Planned %")] public decimal PlannedPercent { get; set; }
        [DisplayName("Actual %")] public decimal ActualPercent { get; set; }
        [DisplayName("Planned Amount")] public decimal PlannedAmount { get; set; }
        [DisplayName("Actual Amount")] public decimal ActualAmount { get; set; }
        [DisplayName("Remarks")] public string Remarks { get; set; }
        [DisplayName("Status")] public MonthlyPlanStatus Status { get; set; }
        [DisplayName("Approved By")] public string ApprovedBy { get; set; }

        // Navigation — loaded on demand; lets views display WbsCode/WbsName
        public virtual WbsElement WbsElement { get; set; }
    }
}
