using ExceedERP.Core.Domain.ProjectManagement;
using System.Data.Entity.ModelConfiguration;
namespace ExceedERP.DataAccess.Context
{
    class RiskAssignmentEntityTypeConfiguration : EntityTypeConfiguration<RiskAssignment>
    {
        public RiskAssignmentEntityTypeConfiguration()
        {
            this.ToTable("RiskAssignment", "ProjectManagement");
            this.HasKey<int>(t => t.RiskAssignmentId);
        }
    }
    class RiskManagementEntityTypeConfiguration : EntityTypeConfiguration<RiskManagement>
    {
        public RiskManagementEntityTypeConfiguration()
        {
            this.ToTable("RiskManagement", "ProjectManagement");
            this.HasKey<int>(t => t.RiskManagementId);
        }
    }

    class TaskAssignmentEntityTypeConfiguration : EntityTypeConfiguration<TaskAssignment>
    {
        public TaskAssignmentEntityTypeConfiguration()
        {
            this.ToTable("TaskAssignment", "ProjectManagement");
            this.HasKey<int>(t => t.TaskAssignmentId);
        }
    }
    class TasksEntityTypeConfiguration : EntityTypeConfiguration<ProjectTask>
    {
        public TasksEntityTypeConfiguration()
        {
            this.ToTable("ProjectTask", "ProjectManagement");
            this.HasKey<int>(t => t.ProjectTaskId);
        }
    }
    class ProjectInfoEntityTypeConfiguration : EntityTypeConfiguration<ProjectInfo>
    {
        public ProjectInfoEntityTypeConfiguration()
        {
            this.ToTable("ProjectInfo", "ProjectManagement");
            this.HasKey<int>(t => t.ProjectInfoId);
        }
    }


    // new
    class ProjectAgreementEntityTypeConfiguration : EntityTypeConfiguration<ProjectAgreement>
    {
        public ProjectAgreementEntityTypeConfiguration()
        {
            this.ToTable("ProjectAgreement", "ProjectManagement");
            this.HasKey<int>(t => t.ProjectAgreementId);
        }
    }

    class ProjectPaymentScheduleEntityTypeConfiguration : EntityTypeConfiguration<ProjectPaymentSchedule>
    {
        public ProjectPaymentScheduleEntityTypeConfiguration()
        {
            this.ToTable("ProjectPaymentSchedule", "ProjectManagement");
            this.HasKey<int>(t => t.ProjectPaymentScheduleId);
        }
    }

    class ProjectPaymentEntityTypeConfiguration : EntityTypeConfiguration<ProjectPayment>
    {
        public ProjectPaymentEntityTypeConfiguration()
        {
            this.ToTable("ProjectPayment", "ProjectManagement");
            this.HasKey<int>(t => t.ProjectPaymentId);
        }
    }

    class ProjectPaymentDetailEntityTypeConfiguration : EntityTypeConfiguration<ProjectPaymentDetail>
    {
        public ProjectPaymentDetailEntityTypeConfiguration()
        {
            this.ToTable("ProjectPaymentDetail", "ProjectManagement");
            this.HasKey<int>(t => t.ProjectPaymentDetailId);
        }
    }

    // WBS, Estimation & Cost Baseline
    class WbsElementEntityTypeConfiguration : EntityTypeConfiguration<WbsElement>
    {
        public WbsElementEntityTypeConfiguration()
        {
            this.ToTable("WbsElement", "ProjectManagement");
            this.HasKey<int>(t => t.WbsElementId);
        }
    }

    class WbsEstimateEntityTypeConfiguration : EntityTypeConfiguration<WbsEstimate>
    {
        public WbsEstimateEntityTypeConfiguration()
        {
            this.ToTable("WbsEstimate", "ProjectManagement");
            this.HasKey<int>(t => t.WbsEstimateId);
        }
    }

    class CostBaselineEntityTypeConfiguration : EntityTypeConfiguration<CostBaseline>
    {
        public CostBaselineEntityTypeConfiguration()
        {
            this.ToTable("CostBaseline", "ProjectManagement");
            this.HasKey<int>(t => t.CostBaselineId);
        }
    }

    class CostBaselineDetailEntityTypeConfiguration : EntityTypeConfiguration<CostBaselineDetail>
    {
        public CostBaselineDetailEntityTypeConfiguration()
        {
            this.ToTable("CostBaselineDetail", "ProjectManagement");
            this.HasKey<int>(t => t.CostBaselineDetailId);
        }
    }

    class BillingMilestoneEntityTypeConfiguration : EntityTypeConfiguration<BillingMilestone>
    {
        public BillingMilestoneEntityTypeConfiguration()
        {
            this.ToTable("BillingMilestone", "ProjectManagement");
            this.HasKey<int>(t => t.BillingMilestoneId);
        }
    }

    class ResourceAvailabilityEntityTypeConfiguration : EntityTypeConfiguration<ResourceAvailability>
    {
        public ResourceAvailabilityEntityTypeConfiguration()
        {
            this.ToTable("ResourceAvailability", "ProjectManagement");
            this.HasKey(t => t.ResourceAvailabilityId);
            this.Property(t => t.ResourceName).IsRequired().HasMaxLength(200);
            this.Property(t => t.Unit).HasMaxLength(50);
            this.Property(t => t.Note).HasMaxLength(500);
        }
    }

    class MeasurementBookEntityTypeConfiguration : EntityTypeConfiguration<MeasurementBook>
    {
        public MeasurementBookEntityTypeConfiguration()
        {
            this.ToTable("MeasurementBook", "ProjectManagement");
            this.HasKey(t => t.MeasurementBookId);
            this.HasOptional(t => t.WbsElement)
                .WithMany()
                .HasForeignKey(t => t.WbsElementId)
                .WillCascadeOnDelete(false);
        }
    }

    class PaymentCertificateEntityTypeConfiguration : EntityTypeConfiguration<PaymentCertificate>
    {
        public PaymentCertificateEntityTypeConfiguration()
        {
            this.ToTable("PaymentCertificate", "ProjectManagement");
            this.HasKey(t => t.PaymentCertificateId);
            this.HasOptional(t => t.MeasurementBook)
                .WithMany()
                .HasForeignKey(t => t.MeasurementBookId)
                .WillCascadeOnDelete(false);
            this.HasOptional(t => t.WbsElement)
                .WithMany()
                .HasForeignKey(t => t.WbsElementId)
                .WillCascadeOnDelete(false);
        }
    }

        class MonthlyPlanEntityTypeConfiguration : EntityTypeConfiguration<MonthlyPlan>
    {
        public MonthlyPlanEntityTypeConfiguration()
        {
            this.ToTable("MonthlyPlan", "ProjectManagement");
            this.HasKey(t => t.MonthlyPlanId);
            // Optional FK to WbsElement — a monthly plan line can be tied to a WBS deliverable
            this.HasOptional(t => t.WbsElement)
                .WithMany()
                .HasForeignKey(t => t.WbsElementId)
                .WillCascadeOnDelete(false);
        }
    }

    class ActualWorkEntityTypeConfiguration : EntityTypeConfiguration<ActualWork>
    {
        public ActualWorkEntityTypeConfiguration()
        {
            this.ToTable("ActualWork", "ProjectManagement");
            this.HasKey(t => t.ActualWorkId);
            this.Property(t => t.Description).HasMaxLength(500);
            this.Property(t => t.Unit).HasMaxLength(50);
            this.Property(t => t.RecordedBy).HasMaxLength(200);
            this.Property(t => t.Remarks).HasMaxLength(500);
            // FK: ActualWork → MonthlyPlan  (many-to-one; plan is the parent)
            this.HasRequired(t => t.MonthlyPlan)
                .WithMany()
                .HasForeignKey(t => t.MonthlyPlanId)
                .WillCascadeOnDelete(false);
            // FK: ActualWork → WbsElement  (optional shortcut; usually inherited from the plan)
            this.HasOptional(t => t.WbsElement)
                .WithMany()
                .HasForeignKey(t => t.WbsElementId)
                .WillCascadeOnDelete(false);
        }
    }

    class ProgressUpdateEntityTypeConfiguration : EntityTypeConfiguration<ProgressUpdate>
    {
        public ProgressUpdateEntityTypeConfiguration()
        {
            this.ToTable("ProgressUpdate", "ProjectManagement");
            this.HasKey(t => t.ProgressUpdateId);
            this.Property(t => t.SubmittedBy).HasMaxLength(200);
            this.Property(t => t.ReviewedBy).HasMaxLength(200);
            this.Property(t => t.Notes).HasMaxLength(1000);
            // FK: ProgressUpdate → MonthlyPlan
            this.HasRequired(t => t.MonthlyPlan)
                .WithMany()
                .HasForeignKey(t => t.MonthlyPlanId)
                .WillCascadeOnDelete(false);
            // FK: ProgressUpdate → WbsElement (optional)
            this.HasOptional(t => t.WbsElement)
                .WithMany()
                .HasForeignKey(t => t.WbsElementId)
                .WillCascadeOnDelete(false);
        }
    }

}