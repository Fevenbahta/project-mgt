using ExceedERP.Core.Domain.Common;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ExceedERP.Core.Domain.ProjectManagement
{
    public enum PaymentCertificateStatus { Draft = 0, ChecklistVerified = 1, SubmittedForApproval = 2, Approved = 3, Rejected = 4, Paid = 5 }

    // Req 7 "Payment Certificate" module - Checklist preparation, Access to contract pricing,
    // Payment request preparation. None of this existed; only the downstream ProjectPayment
    // (receipt-side) record was present.
    public class PaymentCertificate : TrackUserSettingOperation
    {
        public int PaymentCertificateId { get; set; }
        [DisplayName("Project")] public int ProjectInfoId { get; set; }
        [DisplayName("Measurement Book")] public int? MeasurementBookId { get; set; }
        [DisplayName("WBS Element")] public int? WbsElementId { get; set; }
        [Required][DisplayName("Certificate No")] public string CertificateNo { get; set; }
        [DisplayName("Certificate Date")] public DateTime CertificateDate { get; set; }

        // Req 7.2 - Access to contract pricing (pulled from ProjectAgreement at the time of issue)
        [DisplayName("Contract Rate Reference")] public string ContractRateReference { get; set; }
        [DisplayName("Gross Work Done Amount")] public decimal GrossWorkDoneAmount { get; set; }
        [DisplayName("Retention Amount")] public decimal RetentionAmount { get; set; }
        [DisplayName("Previous Payments")] public decimal PreviousPaymentsAmount { get; set; }
        [DisplayName("Net Payable Amount")] public decimal NetPayableAmount { get; set; }

        [DisplayName("Status")] public PaymentCertificateStatus Status { get; set; }
        [DisplayName("Prepared By")] public string PreparedBy { get; set; }
        [DisplayName("Approved By")] public string ApprovedBy { get; set; }
        [DisplayName("Approved Date")] public DateTime? ApprovedDate { get; set; }
        [DisplayName("Remarks")] public string Remarks { get; set; }

        public virtual WbsElement WbsElement { get; set; }
        public virtual MeasurementBook MeasurementBook { get; set; }
    }

    // Req 7.1 - Checklist preparation. Generic per-certificate checklist so the items can be
    // configured rather than hard-coded (e.g. "MB verified", "Retention calculated",
    // "Variations approved", "Tax computed").
    public class PaymentCertificateChecklistItem
    {
        public int PaymentCertificateChecklistItemId { get; set; }
        public int PaymentCertificateId { get; set; }
        [DisplayName("Item")] public string ChecklistItem { get; set; }
        [DisplayName("Verified")] public bool IsVerified { get; set; }
        [DisplayName("Verified By")] public string VerifiedBy { get; set; }
        [DisplayName("Notes")] public string Notes { get; set; }
    }
}
