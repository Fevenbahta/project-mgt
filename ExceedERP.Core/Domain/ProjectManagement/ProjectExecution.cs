using ExceedERP.Core.Domain.Common;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ExceedERP.Core.Domain.ProjectManagement
{
    // ─────────────────────────────────────────────────────────────────────────
    // Unified Execution — single source of truth for "work done".
    //
    // Replaces the fragmented MonthlyPlan / ActualWork / ProgressUpdate / Measuring
    // Book data-entry chain. A WbsProgressEntry is the ONLY thing a user records on
    // the execution side: "on this date, this much quantity was completed for this
    // WBS element, with these remarks / attachment".
    //
    // Everything else (percent complete, status, earned amount, dashboards, reports)
    // is DERIVED from these entries against the planned WbsEstimate quantities —
    // nothing is keyed in twice and no percentages are entered by hand.
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Auto-derived execution status, driven purely by % complete:
    /// 0% = NotStarted, 1–99% = InProgress, 100% = Completed.
    /// </summary>
    public enum ExecutionStatus
    {
        [Description("Not Started")] NotStarted = 0,
        [Description("In Progress")] InProgress = 1,
        [Description("Completed")]   Completed  = 2
    }

    /// <summary>
    /// One execution record against a WBS element: the completed quantity for a day,
    /// with remarks and an optional attachment. This is the single execution input.
    /// </summary>
    public class WbsProgressEntry : TrackUserSettingOperation
    {
        public int WbsProgressEntryId { get; set; }

        [DisplayName("Project")]
        public int ProjectInfoId { get; set; }

        // Required link straight to the WBS element being executed — no intermediate
        // "monthly plan" line to recreate.
        [DisplayName("WBS Element")]
        public int WbsElementId { get; set; }

        [DisplayName("Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime EntryDate { get; set; }

        [DisplayName("Completed Quantity")]
        public decimal CompletedQuantity { get; set; }

        [DisplayName("Unit")]
        [MaxLength(50)]
        public string Unit { get; set; }

        // Rate snapshot taken from the WBS estimate at the time of entry so the earned
        // amount stays stable even if the estimate is later revised.
        [DisplayName("Rate")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal Rate { get; set; }

        // CompletedQuantity * Rate — computed server-side on save.
        [DisplayName("Amount")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal Amount { get; set; }

        [DisplayName("Remarks")]
        [MaxLength(1000)]
        public string Remarks { get; set; }

        [DisplayName("Attachment")]
        [MaxLength(500)]
        public string AttachmentPath { get; set; }

        [DisplayName("Recorded By")]
        [MaxLength(200)]
        public string RecordedBy { get; set; }

        public virtual WbsElement WbsElement { get; set; }
    }
}
