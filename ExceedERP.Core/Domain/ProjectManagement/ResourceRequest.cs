using ExceedERP.Core.Domain.Common;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ExceedERP.Core.Domain.ProjectManagement
{
    public enum ResourceRequestType { Material = 0, Labor = 1, Service = 2, Equipment = 3 }
    public enum ResourceRequestStatus { Draft = 0, SubmittedToStore = 1, ReviewedByProcurement = 2, ApprovedByPM = 3, Fulfilled = 4, Rejected = 5 }

    // Req 5.4 "Request for material services/Labor" + Execution Workflow step.
    // Also backs the "Material Request" row in the Approval Hierarchy table:
    // Requestor = Site Engineer, Reviewer = Store/Procurement, Approver = Project Manager.
    public class ResourceRequest : TrackUserSettingOperation
    {
        public int ResourceRequestId { get; set; }
        [DisplayName("Project")] public int ProjectInfoId { get; set; }
        [DisplayName("WBS Element")] public int? WbsElementId { get; set; }
        [DisplayName("Schedule Activity")] public int? ScheduleActivityId { get; set; }

        [DisplayName("Request Type")] public ResourceRequestType RequestType { get; set; }
        [Required][DisplayName("Item Description")] public string ItemDescription { get; set; }
        [DisplayName("Unit")] public string Unit { get; set; }
        [DisplayName("Requested Quantity")] public decimal RequestedQuantity { get; set; }
        [DisplayName("Approved Quantity")] public decimal? ApprovedQuantity { get; set; }
        [DisplayName("Required By Date")] public DateTime RequiredByDate { get; set; }

        // Approval Hierarchy chain
        [DisplayName("Requested By (Site Engineer)")] public string RequestedBy { get; set; }
        [DisplayName("Requested Date")] public DateTime RequestedDate { get; set; }
        [DisplayName("Reviewed By (Store/Procurement)")] public string ReviewedBy { get; set; }
        [DisplayName("Reviewed Date")] public DateTime? ReviewedDate { get; set; }
        [DisplayName("Approved By (Project Manager)")] public string ApprovedBy { get; set; }
        [DisplayName("Approved Date")] public DateTime? ApprovedDate { get; set; }

        [DisplayName("Status")] public ResourceRequestStatus Status { get; set; }
        [DisplayName("Remarks")] public string Remarks { get; set; }
    }
}
