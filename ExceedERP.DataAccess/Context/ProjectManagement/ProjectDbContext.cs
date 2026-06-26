using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

using ExceedERP.Core.Domain.Common;
using ExceedERP.Core.Domain.Global;
using ExceedERP.Core.Domain.ProjectManagement;
using ExceedERP.Core.Domain.ProjectManagement.Setup;
using ProjectCategory = ExceedERP.Core.Domain.ProjectManagement.Setup.ProjectCategory;

namespace ExceedERP.DataAccess.Context
{
    public class ProjectDbContext : DbContext
    {
        public ProjectDbContext()
            : base("ProjectDbContext")
        {
            Database.SetInitializer(
                new CreateDatabaseIfNotExists<ProjectDbContext>()
            );
        }


        #region Global

        public DbSet<DefaultBranch> DefaultBranches { get; set; }

        public DbSet<OrgBranchUserMapping> OrgBranchUserMappings { get; set; }

        #endregion



        #region Project Management

        public DbSet<ProjectInfo> ProjectInfos { get; set; }

        public DbSet<ProjectTask> ProjectTasks { get; set; }

        public DbSet<TaskAssignment> TaskAssignments { get; set; }

        public DbSet<RiskManagement> RiskManagements { get; set; }

        public DbSet<RiskAssignment> RiskAssignments { get; set; }

        public DbSet<ProjectAgreement> ProjectAgreements { get; set; }

        public DbSet<ProjectPaymentSchedule> ProjectPaymentSchedules { get; set; }

        public DbSet<ProjectPayment> ProjectPayments { get; set; }

        public DbSet<ProjectPaymentDetail> ProjectPaymentDetails { get; set; }

        public DbSet<WbsElement> WbsElements { get; set; }

        public DbSet<WbsEstimate> WbsEstimates { get; set; }

        public DbSet<CostBaseline> CostBaselines { get; set; }

        public DbSet<CostBaselineDetail> CostBaselineDetails { get; set; }

        public DbSet<BillingMilestone> BillingMilestones { get; set; }

        public DbSet<ScheduleActivity> ScheduleActivities { get; set; }

        public DbSet<ScheduleDependency> ScheduleDependencies { get; set; }

        public DbSet<ScheduleBaseline> ScheduleBaselines { get; set; }

        public DbSet<ScheduleBaselineDetail> ScheduleBaselineDetails { get; set; }

        public DbSet<ResourceCalendarEntry> ResourceCalendarEntries { get; set; }

        // Resource availability date-range assignments (Req 4.7)
        public DbSet<ResourceAvailability> ResourceAvailabilities { get; set; }

        // Issue management (Req 6.2-6.4)
        public DbSet<IssueLog> IssueLogs { get; set; }
        public DbSet<IssueEscalation> IssueEscalations { get; set; }

        // Billing management (Req 3.2-3.5)
        public DbSet<MeasurementBook> MeasurementBooks { get; set; }
        public DbSet<RetentionRecord> RetentionRecords { get; set; }
        public DbSet<ProjectClosure> ProjectClosures { get; set; }

        // Monthly plans (Req 4.4)
        public DbSet<MonthlyPlan> MonthlyPlans { get; set; }

        // Progress Tracking (Req 4.4 / Monitoring & Control)
        public DbSet<ActualWork>     ActualWorks     { get; set; }
        public DbSet<ProgressUpdate> ProgressUpdates { get; set; }

        // Roles & Approval Hierarchy
        public DbSet<ProjectApprovalRequest> ProjectApprovalRequests { get; set; }

        // Project Initiation (Project Charter / Assigned Project Team)
        public DbSet<ProjectCharter> ProjectCharters { get; set; }
        public DbSet<ProjectTeamMember> ProjectTeamMembers { get; set; }

        // Document Management (Req 9)
        public DbSet<ProjectDocument> ProjectDocuments { get; set; }
        public DbSet<ProjectDocumentVersion> ProjectDocumentVersions { get; set; }

        // Resource Requests (Req 5.4)
        public DbSet<ResourceRequest> ResourceRequests { get; set; }

        // Payment Certificate (Req 7)
        public DbSet<PaymentCertificate> PaymentCertificates { get; set; }
        public DbSet<PaymentCertificateChecklistItem> PaymentCertificateChecklistItems { get; set; }

        // Risk escalation (Req 6.3, mirrors IssueEscalation)
        public DbSet<RiskEscalation> RiskEscalations { get; set; }

        #endregion


        #region Project Management — Setup (RAD MOTI_RAD_PM_SYSTEM_SETUP Groups 1-6)

        // Group 1 — Project Parameter
        public DbSet<ProjectParameter> ProjectParameters { get; set; }

        // Group 2 — Project Classification
        public DbSet<ProjectTypeLookup> ProjectTypeLookups { get; set; }
        public DbSet<ProjectCategory> ProjectCategories { get; set; }

        // Group 3 — Cost & Billing Setup
        public DbSet<CostCategory> CostCategories { get; set; }
        public DbSet<BillingTypeLookup> BillingTypeLookups { get; set; }

        // Group 4 — Risk & Issue Setup
        public DbSet<RiskCategoryLookup> RiskCategoryLookups { get; set; }
        public DbSet<IssueCategoryLookup> IssueCategoryLookups { get; set; }

        // Group 5 — Monitoring & Analytics Setup
        public DbSet<ProgressThreshold> ProgressThresholds { get; set; }

        // Group 6 — Document Management Setup
        public DbSet<DocumentTypeLookup> DocumentTypeLookups { get; set; }

        #endregion



        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {

            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();


            #region Project Management Mapping


            modelBuilder.Configurations.Add(
                new ProjectInfoEntityTypeConfiguration()
            );


            modelBuilder.Configurations.Add(
                new TasksEntityTypeConfiguration()
            );


            modelBuilder.Configurations.Add(
                new TaskAssignmentEntityTypeConfiguration()
            );


            modelBuilder.Configurations.Add(
                new RiskManagementEntityTypeConfiguration()
            );


            modelBuilder.Configurations.Add(
                new RiskAssignmentEntityTypeConfiguration()
            );


            modelBuilder.Configurations.Add(
                new ProjectAgreementEntityTypeConfiguration()
            );


            modelBuilder.Configurations.Add(
                new ProjectPaymentScheduleEntityTypeConfiguration()
            );


            modelBuilder.Configurations.Add(
                new ProjectPaymentEntityTypeConfiguration()
            );


            modelBuilder.Configurations.Add(
                new ProjectPaymentDetailEntityTypeConfiguration()
            );


            modelBuilder.Configurations.Add(
                new WbsElementEntityTypeConfiguration()
            );


            modelBuilder.Configurations.Add(
                new WbsEstimateEntityTypeConfiguration()
            );


            modelBuilder.Configurations.Add(
                new CostBaselineEntityTypeConfiguration()
            );


            modelBuilder.Configurations.Add(
                new CostBaselineDetailEntityTypeConfiguration()
            );


            modelBuilder.Configurations.Add(
                new BillingMilestoneEntityTypeConfiguration()
            );

            modelBuilder.Configurations.Add(
                new ResourceAvailabilityEntityTypeConfiguration()
            );

            modelBuilder.Configurations.Add(
                new MonthlyPlanEntityTypeConfiguration()
            );

            modelBuilder.Configurations.Add(
                new MeasurementBookEntityTypeConfiguration()
            );

            modelBuilder.Configurations.Add(new ActualWorkEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new ProgressUpdateEntityTypeConfiguration());

            modelBuilder.Configurations.Add(
                new PaymentCertificateEntityTypeConfiguration()
            );

            // ── Setup Group Configurations (RAD MOTI_RAD_PM_SYSTEM_SETUP Groups 1-6) ──
            modelBuilder.Configurations.Add(new ProjectParameterEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new ProjectTypeLookupEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new ProjectCategoryEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new CostCategoryEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new BillingTypeLookupEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new RiskCategoryLookupEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new IssueCategoryLookupEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new ProgressThresholdEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new DocumentTypeLookupEntityTypeConfiguration());

            #endregion


            base.OnModelCreating(modelBuilder);
        }
    }
}