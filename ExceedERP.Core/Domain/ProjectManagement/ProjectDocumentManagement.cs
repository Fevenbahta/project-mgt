using ExceedERP.Core.Domain.Common;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ExceedERP.Core.Domain.ProjectManagement
{
    // Req 9 / "Document Management" module listed the document types the system must support
    // (contracts, proposals, technical specs, procurement docs, drawings, correspondence) and a
    // full "Document Management Workflow" (upload -> categorize -> version control -> approval
    // -> repository -> retrieval -> archive), but no domain entity existed for any of it.
    public enum DocumentCategory
    {
        ContractDocument = 0,
        ProjectProposal = 1,
        TechnicalSpecification = 2,
        ProcurementDocument = 3,
        EngineeringDrawing = 4,
        CustomerCorrespondence = 5,
        Other = 6
    }

    public enum DocumentApprovalStatus { PendingReview = 0, Approved = 1, Rejected = 2, Archived = 3 }

    public class ProjectDocument : TrackUserSettingOperation
    {
        public int ProjectDocumentId { get; set; }
        [DisplayName("Project")] public int ProjectInfoId { get; set; }
        [Required][DisplayName("Document Title")] public string DocumentTitle { get; set; }
        [DisplayName("Category")] public DocumentCategory Category { get; set; }
        [DisplayName("File Path")] public string FilePath { get; set; }
        [DisplayName("File Name")] public string FileName { get; set; }
        // Latest version number; full history kept in ProjectDocumentVersion (version control validation step)
        [DisplayName("Current Version")] public int CurrentVersionNo { get; set; }
        [DisplayName("Uploaded By")] public string UploadedBy { get; set; }
        [DisplayName("Uploaded Date")] public DateTime UploadedDate { get; set; }
        [DisplayName("Status")] public DocumentApprovalStatus Status { get; set; }
        [DisplayName("Approved By")] public string ApprovedBy { get; set; }
        [DisplayName("Approved Date")] public DateTime? ApprovedDate { get; set; }
        // Document Closure Workflow has a retention step; this lets archival jobs find expired docs
        [DisplayName("Retention Until")] public DateTime? RetentionUntilDate { get; set; }
        [DisplayName("Description")] public string Description { get; set; }
    }

    // "Version Control Validation" workflow step - one row per uploaded revision, preserves the
    // audit trail the workflow's key outputs call for ("Controlled Versions", "Audit Trail").
    public class ProjectDocumentVersion
    {
        public int ProjectDocumentVersionId { get; set; }
        public int ProjectDocumentId { get; set; }
        [DisplayName("Version No")] public int VersionNo { get; set; }
        [DisplayName("File Path")] public string FilePath { get; set; }
        [DisplayName("Uploaded By")] public string UploadedBy { get; set; }
        [DisplayName("Uploaded Date")] public DateTime UploadedDate { get; set; }
        [DisplayName("Change Notes")] public string ChangeNotes { get; set; }
    }
}
