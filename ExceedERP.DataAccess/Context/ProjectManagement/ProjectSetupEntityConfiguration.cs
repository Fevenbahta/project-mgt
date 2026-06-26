using ExceedERP.Core.Domain.ProjectManagement.Setup;
using System.Data.Entity.ModelConfiguration;

namespace ExceedERP.DataAccess.Context
{
    // ── GROUP 1: Project Parameter ─────────────────────────────────────────
    class ProjectParameterEntityTypeConfiguration : EntityTypeConfiguration<ProjectParameter>
    {
        public ProjectParameterEntityTypeConfiguration()
        {
            this.ToTable("ProjectParameter", "ProjectManagement");
            this.HasKey(t => t.ProjectParameterId);
        }
    }

    // ── GROUP 2: Project Classification ───────────────────────────────────
    class ProjectTypeLookupEntityTypeConfiguration : EntityTypeConfiguration<ProjectTypeLookup>
    {
        public ProjectTypeLookupEntityTypeConfiguration()
        {
            this.ToTable("ProjectTypeLookup", "ProjectManagement");
            this.HasKey(t => t.ProjectTypeLookupId);
            this.Property(t => t.ProjectTypeCode).IsRequired().HasMaxLength(20);
            this.Property(t => t.Description).IsRequired().HasMaxLength(200);
        }
    }

    class ProjectCategoryEntityTypeConfiguration : EntityTypeConfiguration<ProjectCategory>
    {
        public ProjectCategoryEntityTypeConfiguration()
        {
            this.ToTable("ProjectCategory", "ProjectManagement");
            this.HasKey(t => t.ProjectCategoryId);
            this.Property(t => t.CategoryCode).IsRequired().HasMaxLength(20);
            this.Property(t => t.Description).IsRequired().HasMaxLength(200);
        }
    }

    // ── GROUP 3: Cost & Billing ────────────────────────────────────────────
    class CostCategoryEntityTypeConfiguration : EntityTypeConfiguration<CostCategory>
    {
        public CostCategoryEntityTypeConfiguration()
        {
            this.ToTable("CostCategory", "ProjectManagement");
            this.HasKey(t => t.CostCategoryId);
            this.Property(t => t.CategoryCode).IsRequired().HasMaxLength(20);
            this.Property(t => t.Description).IsRequired().HasMaxLength(200);
        }
    }

    class BillingTypeLookupEntityTypeConfiguration : EntityTypeConfiguration<BillingTypeLookup>
    {
        public BillingTypeLookupEntityTypeConfiguration()
        {
            this.ToTable("BillingTypeLookup", "ProjectManagement");
            this.HasKey(t => t.BillingTypeLookupId);
            this.Property(t => t.BillingTypeCode).IsRequired().HasMaxLength(20);
            this.Property(t => t.Description).IsRequired().HasMaxLength(200);
            this.Property(t => t.AssetAccountCode).HasMaxLength(50);
            this.Property(t => t.RevenueAccountCode).HasMaxLength(50);
            this.Property(t => t.PayableAccountCode).HasMaxLength(50);
            this.Property(t => t.RetentionAccountCode).HasMaxLength(50);
            this.Property(t => t.CostAccountCode).HasMaxLength(50);
        }
    }

    // ── GROUP 4: Risk & Issue ─────────────────────────────────────────────
    class RiskCategoryLookupEntityTypeConfiguration : EntityTypeConfiguration<RiskCategoryLookup>
    {
        public RiskCategoryLookupEntityTypeConfiguration()
        {
            this.ToTable("RiskCategoryLookup", "ProjectManagement");
            this.HasKey(t => t.RiskCategoryLookupId);
            this.Property(t => t.CategoryCode).IsRequired().HasMaxLength(30);
            this.Property(t => t.Description).IsRequired().HasMaxLength(200);
        }
    }

    class IssueCategoryLookupEntityTypeConfiguration : EntityTypeConfiguration<IssueCategoryLookup>
    {
        public IssueCategoryLookupEntityTypeConfiguration()
        {
            this.ToTable("IssueCategoryLookup", "ProjectManagement");
            this.HasKey(t => t.IssueCategoryLookupId);
            this.Property(t => t.CategoryCode).IsRequired().HasMaxLength(30);
            this.Property(t => t.Description).IsRequired().HasMaxLength(200);
            this.Property(t => t.SubCategory).HasMaxLength(200);
        }
    }

    // ── GROUP 5: Monitoring & Analytics ──────────────────────────────────
    class ProgressThresholdEntityTypeConfiguration : EntityTypeConfiguration<ProgressThreshold>
    {
        public ProgressThresholdEntityTypeConfiguration()
        {
            this.ToTable("ProgressThreshold", "ProjectManagement");
            this.HasKey(t => t.ProgressThresholdId);
            this.Property(t => t.ThresholdName).IsRequired().HasMaxLength(50);
            this.Property(t => t.MinPercent).HasPrecision(5, 2);
            this.Property(t => t.MaxPercent).HasPrecision(5, 2);
            this.Property(t => t.ColorCode).HasMaxLength(20);
            this.Property(t => t.StatusLabel).HasMaxLength(50);
        }
    }

    // ── GROUP 6: Document Management ─────────────────────────────────────
    class DocumentTypeLookupEntityTypeConfiguration : EntityTypeConfiguration<DocumentTypeLookup>
    {
        public DocumentTypeLookupEntityTypeConfiguration()
        {
            this.ToTable("DocumentTypeLookup", "ProjectManagement");
            this.HasKey(t => t.DocumentTypeLookupId);
            this.Property(t => t.DocumentTypeCode).IsRequired().HasMaxLength(30);
            this.Property(t => t.Description).IsRequired().HasMaxLength(200);
        }
    }
}
