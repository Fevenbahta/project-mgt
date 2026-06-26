using ExceedERP.Core.Domain.Common;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ExceedERP.Core.Domain.ProjectManagement
{
    public enum MeasurementStatus { Draft = 0, Submitted = 1, Verified = 2, Approved = 3, Rejected = 4 }
    public enum RetentionType { Mobilization = 0, Advance = 1, Performance = 2, Defect = 3 }
    public enum RetentionStatus { Held = 0, PartiallyReleased = 1, FullyReleased = 2 }

    // Req 3.2 - Prepare measurement book / ME
    public class MeasurementBook : TrackUserSettingOperation
    {
        public int MeasurementBookId { get; set; }
        [DisplayName("Project")] public int ProjectInfoId { get; set; }
        [DisplayName("WBS Element")] public int? WbsElementId { get; set; }
        [Required][DisplayName("MB/ME Number")] public string MbNumber { get; set; }
        [DisplayName("Measurement Date")] public DateTime MeasurementDate { get; set; }
        [DisplayName("Description")] public string Description { get; set; }
        [DisplayName("Planned Quantity")] public decimal PlannedQty { get; set; }
        [DisplayName("Measured Quantity")] public decimal MeasuredQty { get; set; }
        [DisplayName("Unit")] public string Unit { get; set; }
        [DisplayName("Rate")] public decimal Rate { get; set; }
        // Req 3.3 - Identify variances (computed: MeasuredQty - PlannedQty)
        [DisplayName("Variance Qty")] public decimal VarianceQty { get; set; }
        [DisplayName("Variance Amount")] public decimal VarianceAmount { get; set; }
        [DisplayName("Status")] public MeasurementStatus Status { get; set; }
        [DisplayName("Verified By")] public string VerifiedBy { get; set; }
        [DisplayName("Verified Date")] public DateTime? VerifiedDate { get; set; }
        [DisplayName("Remarks")] public string Remarks { get; set; }

        // Navigation — optional FK to WBS deliverable this measurement covers
        public virtual WbsElement WbsElement { get; set; }
    }

    // Req 3.4 - Retention tracking
    public class RetentionRecord : TrackUserSettingOperation
    {
        public int RetentionRecordId { get; set; }
        [DisplayName("Project")] public int ProjectInfoId { get; set; }
        [DisplayName("Payment")] public int? ProjectPaymentId { get; set; }
        [DisplayName("Type")] public RetentionType RetentionType { get; set; }
        [DisplayName("Status")] public RetentionStatus Status { get; set; }
        [DisplayName("Retention %")] public decimal RetentionPercent { get; set; }
        [DisplayName("Gross Amount")] public decimal GrossAmount { get; set; }
        [DisplayName("Retained Amount")] public decimal RetainedAmount { get; set; }
        [DisplayName("Released Amount")] public decimal ReleasedAmount { get; set; }
        [DisplayName("Balance Held")] public decimal BalanceHeld { get; set; }
        [DisplayName("Request Date")] public DateTime? ReleaseRequestDate { get; set; }
        [DisplayName("Release Date")] public DateTime? ActualReleaseDate { get; set; }
        [DisplayName("Notes")] public string Notes { get; set; }
    }

    // Req 3.5 / Closure Workflow - financial and contractual closure
    public class ProjectClosure : TrackUserSettingOperation
    {
        public int ProjectClosureId { get; set; }
        [DisplayName("Project")] public int ProjectInfoId { get; set; }
        [DisplayName("Closure Date")] public DateTime ClosureDate { get; set; }
        [DisplayName("Final Invoice Amount")] public decimal FinalInvoiceAmount { get; set; }
        [DisplayName("Outstanding Retention")] public decimal OutstandingRetention { get; set; }
        [DisplayName("Contractual Closure Date")] public DateTime? ContractualClosureDate { get; set; }
        [DisplayName("Financial Closure Date")] public DateTime? FinancialClosureDate { get; set; }
        [DisplayName("Lessons Learned")] public string LessonsLearned { get; set; }
        [DisplayName("Closure Report")] public string ClosureReport { get; set; }
        [DisplayName("Approved By")] public string ApprovedBy { get; set; }
        [DisplayName("Approved Date")] public DateTime? ApprovedDate { get; set; }
        [DisplayName("Status")] public MeasurementStatus Status { get; set; }
    }
}
