/* =============================================================================
   Unified WBS Execution refactor
   -----------------------------------------------------------------------------
   The fragmented execution tables (MonthlyPlan, ActualWork, ProgressUpdate) are
   replaced by a single WbsProgressEntry table linked directly to WbsElement.
   Progress and status are no longer stored as manual percentages; they are
   derived at runtime from the recorded quantities (see WbsProgressService).

   Run once against the ProjectDbContext database.

   NOTE: This project normally manages schema via EF Code-First migrations
   (the Migrations folder is git-ignored). This script is provided so the change
   can be applied to environments where running Update-Database is not practical.
   If you use EF migrations instead, run:
       Add-Migration UnifiedWbsExecution -Context ProjectDbContext
       Update-Database -Context ProjectDbContext
============================================================================= */

SET XACT_ABORT ON;
BEGIN TRANSACTION;

/* ---------------------------------------------------------------------------
   1. New unified execution table
--------------------------------------------------------------------------- */
IF OBJECT_ID(N'[ProjectManagement].[WbsProgressEntry]', N'U') IS NULL
BEGIN
    CREATE TABLE [ProjectManagement].[WbsProgressEntry]
    (
        [WbsProgressEntryId] INT IDENTITY(1,1) NOT NULL,
        [ProjectInfoId]      INT            NOT NULL,
        [WbsElementId]       INT            NOT NULL,
        [EntryDate]          DATETIME       NOT NULL,
        [CompletedQuantity]  DECIMAL(18,2)  NOT NULL DEFAULT(0),
        [Unit]               NVARCHAR(50)   NULL,
        [Rate]               DECIMAL(18,2)  NOT NULL DEFAULT(0),
        [Amount]             DECIMAL(18,2)  NOT NULL DEFAULT(0),
        [Remarks]            NVARCHAR(1000) NULL,
        [AttachmentPath]     NVARCHAR(500)  NULL,
        [RecordedBy]         NVARCHAR(200)  NULL,
        [DateCreated]        DATETIME       NULL,
        [CreatedBy]          NVARCHAR(MAX)  NULL,
        [LastModified]       DATETIME       NULL,
        [ModifiedBy]         NVARCHAR(MAX)  NULL,
        CONSTRAINT [PK_ProjectManagement.WbsProgressEntry] PRIMARY KEY CLUSTERED ([WbsProgressEntryId] ASC)
    );

    CREATE INDEX [IX_WbsProgressEntry_WbsElementId]
        ON [ProjectManagement].[WbsProgressEntry] ([WbsElementId]);
    CREATE INDEX [IX_WbsProgressEntry_ProjectInfoId]
        ON [ProjectManagement].[WbsProgressEntry] ([ProjectInfoId]);

    ALTER TABLE [ProjectManagement].[WbsProgressEntry]
        ADD CONSTRAINT [FK_WbsProgressEntry_WbsElement]
        FOREIGN KEY ([WbsElementId])
        REFERENCES [ProjectManagement].[WbsElement] ([WbsElementId]);
END
GO

/* ---------------------------------------------------------------------------
   2. Drop the old fragmented execution tables.
      Drop FKs first so the DROP TABLE statements succeed regardless of order.
--------------------------------------------------------------------------- */
DECLARE @sql NVARCHAR(MAX) = N'';

SELECT @sql += N'ALTER TABLE ' + QUOTENAME(SCHEMA_NAME(t.schema_id)) + N'.' + QUOTENAME(t.name)
             + N' DROP CONSTRAINT ' + QUOTENAME(fk.name) + N';' + CHAR(10)
FROM sys.foreign_keys fk
JOIN sys.tables t ON t.object_id = fk.parent_object_id
WHERE OBJECT_NAME(fk.referenced_object_id) IN (N'MonthlyPlan', N'ActualWork', N'ProgressUpdate')
   OR t.name IN (N'MonthlyPlan', N'ActualWork', N'ProgressUpdate');

IF LEN(@sql) > 0 EXEC sp_executesql @sql;

IF OBJECT_ID(N'[ProjectManagement].[ProgressUpdate]', N'U') IS NOT NULL DROP TABLE [ProjectManagement].[ProgressUpdate];
IF OBJECT_ID(N'[ProjectManagement].[ActualWork]',     N'U') IS NOT NULL DROP TABLE [ProjectManagement].[ActualWork];
IF OBJECT_ID(N'[ProjectManagement].[MonthlyPlan]',    N'U') IS NOT NULL DROP TABLE [ProjectManagement].[MonthlyPlan];
GO

COMMIT TRANSACTION;
GO
