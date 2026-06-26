using ExceedERP.Core.Domain.ProjectManagement.Setup;
using ExceedERP.DataAccess.Context;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;


namespace ExceedERP.ApplicationServices.ProjectManagement.Setup
{
    // ════════════════════════════════════════════════════════════════════════
    // GROUP 1 — Project Parameter
    // ════════════════════════════════════════════════════════════════════════
    public class ProjectParameterService : IProjectParameterService
    {
        public ProjectParameter Get()
        {
            using (var db = new ProjectDbContext())
                return db.ProjectParameters.FirstOrDefault() ?? new ProjectParameter
                {
                    DefaultProjectStatus      = Core.Domain.ProjectManagement.ProjectStatuses.New,
                    DefaultPriority           = ProjectPriority.Medium,
                    ProgressCalculationMethod = ProgressCalculationMethod.QuantityBased,
                    AutoCloseActivities       = false,
                    AllowBaselineRevision     = true
                };
        }

        public bool Save(ProjectParameter entity)
        {
            using (var db = new ProjectDbContext())
            {
                var existing = db.ProjectParameters.FirstOrDefault();
                if (existing == null)
                    db.ProjectParameters.Add(entity);
                else
                {
                    existing.DefaultProjectStatus      = entity.DefaultProjectStatus;
                    existing.DefaultPriority           = entity.DefaultPriority;
                    existing.ProgressCalculationMethod = entity.ProgressCalculationMethod;
                    existing.AutoCloseActivities       = entity.AutoCloseActivities;
                    existing.AllowBaselineRevision     = entity.AllowBaselineRevision;
                    db.Entry(existing).State = EntityState.Modified;
                }
                return db.SaveChanges() > 0;
            }
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // GROUP 2 — Project Classification
    // ════════════════════════════════════════════════════════════════════════
    public class ProjectTypeLookupService : IProjectTypeLookupService
    {
        public List<ProjectTypeLookup> GetAll()
        {
            using (var db = new ProjectDbContext())
                return db.ProjectTypeLookups.ToList();
        }
        public ProjectTypeLookup GetById(int id)
        {
            using (var db = new ProjectDbContext())
                return db.ProjectTypeLookups.Find(id);
        }
        public bool Insert(ProjectTypeLookup entity)
        {
            using (var db = new ProjectDbContext())
            { db.ProjectTypeLookups.Add(entity); return db.SaveChanges() > 0; }
        }
        public bool Update(ProjectTypeLookup entity)
        {
            using (var db = new ProjectDbContext())
            { db.Entry(entity).State = EntityState.Modified; return db.SaveChanges() > 0; }
        }
        public bool Delete(ProjectTypeLookup entity)
        {
            using (var db = new ProjectDbContext())
            { db.ProjectTypeLookups.Attach(entity); db.ProjectTypeLookups.Remove(entity); return db.SaveChanges() > 0; }
        }
    }

    public class ProjectCategoryService : IProjectCategoryService
    {
        public List<ProjectCategory> GetAll()
        {
            using (var db = new ProjectDbContext())
                return db.ProjectCategories.ToList();
        }
        public ProjectCategory GetById(int id)
        {
            using (var db = new ProjectDbContext())
                return db.ProjectCategories.Find(id);
        }
        public bool Insert(ProjectCategory entity)
        {
            using (var db = new ProjectDbContext())
            { db.ProjectCategories.Add(entity); return db.SaveChanges() > 0; }
        }
        public bool Update(ProjectCategory entity)
        {
            using (var db = new ProjectDbContext())
            { db.Entry(entity).State = EntityState.Modified; return db.SaveChanges() > 0; }
        }
        public bool Delete(ProjectCategory entity)
        {
            using (var db = new ProjectDbContext())
            { db.ProjectCategories.Attach(entity); db.ProjectCategories.Remove(entity); return db.SaveChanges() > 0; }
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // GROUP 3 — Cost & Billing Setup
    // ════════════════════════════════════════════════════════════════════════
    public class CostCategoryService : ICostCategoryService
    {
        public List<CostCategory> GetAll()
        {
            using (var db = new ProjectDbContext())
                return db.CostCategories.ToList();
        }
        public CostCategory GetById(int id)
        {
            using (var db = new ProjectDbContext())
                return db.CostCategories.Find(id);
        }
        public bool Insert(CostCategory entity)
        {
            using (var db = new ProjectDbContext())
            { db.CostCategories.Add(entity); return db.SaveChanges() > 0; }
        }
        public bool Update(CostCategory entity)
        {
            using (var db = new ProjectDbContext())
            { db.Entry(entity).State = EntityState.Modified; return db.SaveChanges() > 0; }
        }
        public bool Delete(CostCategory entity)
        {
            using (var db = new ProjectDbContext())
            { db.CostCategories.Attach(entity); db.CostCategories.Remove(entity); return db.SaveChanges() > 0; }
        }
    }

    public class BillingTypeLookupService : IBillingTypeLookupService
    {
        public List<BillingTypeLookup> GetAll()
        {
            using (var db = new ProjectDbContext())
                return db.BillingTypeLookups.ToList();
        }
        public BillingTypeLookup GetById(int id)
        {
            using (var db = new ProjectDbContext())
                return db.BillingTypeLookups.Find(id);
        }
        public bool Insert(BillingTypeLookup entity)
        {
            using (var db = new ProjectDbContext())
            { db.BillingTypeLookups.Add(entity); return db.SaveChanges() > 0; }
        }
        public bool Update(BillingTypeLookup entity)
        {
            using (var db = new ProjectDbContext())
            { db.Entry(entity).State = EntityState.Modified; return db.SaveChanges() > 0; }
        }
        public bool Delete(BillingTypeLookup entity)
        {
            using (var db = new ProjectDbContext())
            { db.BillingTypeLookups.Attach(entity); db.BillingTypeLookups.Remove(entity); return db.SaveChanges() > 0; }
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // GROUP 4 — Risk & Issue Setup
    // ════════════════════════════════════════════════════════════════════════
    public class RiskCategoryLookupService : IRiskCategoryLookupService
    {
        public List<RiskCategoryLookup> GetAll()
        {
            using (var db = new ProjectDbContext())
                return db.RiskCategoryLookups.ToList();
        }
        public RiskCategoryLookup GetById(int id)
        {
            using (var db = new ProjectDbContext())
                return db.RiskCategoryLookups.Find(id);
        }
        public bool Insert(RiskCategoryLookup entity)
        {
            using (var db = new ProjectDbContext())
            { db.RiskCategoryLookups.Add(entity); return db.SaveChanges() > 0; }
        }
        public bool Update(RiskCategoryLookup entity)
        {
            using (var db = new ProjectDbContext())
            { db.Entry(entity).State = EntityState.Modified; return db.SaveChanges() > 0; }
        }
        public bool Delete(RiskCategoryLookup entity)
        {
            using (var db = new ProjectDbContext())
            { db.RiskCategoryLookups.Attach(entity); db.RiskCategoryLookups.Remove(entity); return db.SaveChanges() > 0; }
        }
    }

    public class IssueCategoryLookupService : IIssueCategoryLookupService
    {
        public List<IssueCategoryLookup> GetAll()
        {
            using (var db = new ProjectDbContext())
                return db.IssueCategoryLookups.ToList();
        }
        public IssueCategoryLookup GetById(int id)
        {
            using (var db = new ProjectDbContext())
                return db.IssueCategoryLookups.Find(id);
        }
        public bool Insert(IssueCategoryLookup entity)
        {
            using (var db = new ProjectDbContext())
            { db.IssueCategoryLookups.Add(entity); return db.SaveChanges() > 0; }
        }
        public bool Update(IssueCategoryLookup entity)
        {
            using (var db = new ProjectDbContext())
            { db.Entry(entity).State = EntityState.Modified; return db.SaveChanges() > 0; }
        }
        public bool Delete(IssueCategoryLookup entity)
        {
            using (var db = new ProjectDbContext())
            { db.IssueCategoryLookups.Attach(entity); db.IssueCategoryLookups.Remove(entity); return db.SaveChanges() > 0; }
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // GROUP 5 — Monitoring & Analytics Setup
    // ════════════════════════════════════════════════════════════════════════
    public class ProgressThresholdService : IProgressThresholdService
    {
        public List<ProgressThreshold> GetAll()
        {
            using (var db = new ProjectDbContext())
                return db.ProgressThresholds.OrderBy(t => t.MinPercent).ToList();
        }
        public ProgressThreshold GetById(int id)
        {
            using (var db = new ProjectDbContext())
                return db.ProgressThresholds.Find(id);
        }
        public bool Insert(ProgressThreshold entity)
        {
            using (var db = new ProjectDbContext())
            { db.ProgressThresholds.Add(entity); return db.SaveChanges() > 0; }
        }
        public bool Update(ProgressThreshold entity)
        {
            using (var db = new ProjectDbContext())
            { db.Entry(entity).State = EntityState.Modified; return db.SaveChanges() > 0; }
        }
        public bool Delete(ProgressThreshold entity)
        {
            using (var db = new ProjectDbContext())
            { db.ProgressThresholds.Attach(entity); db.ProgressThresholds.Remove(entity); return db.SaveChanges() > 0; }
        }
        public ProgressThreshold Evaluate(decimal percent, VarianceType varianceType)
        {
            using (var db = new ProjectDbContext())
                return db.ProgressThresholds
                         .Where(t => t.VarianceType == varianceType
                                  && t.MinPercent <= percent
                                  && t.MaxPercent >= percent)
                         .FirstOrDefault();
        }
    }

    // ════════════════════════════════════════════════════════════════════════
    // GROUP 6 — Document Management Setup
    // ════════════════════════════════════════════════════════════════════════
    public class DocumentTypeLookupService : IDocumentTypeLookupService
    {
        public List<DocumentTypeLookup> GetAll()
        {
            using (var db = new ProjectDbContext())
                return db.DocumentTypeLookups.ToList();
        }
        public DocumentTypeLookup GetById(int id)
        {
            using (var db = new ProjectDbContext())
                return db.DocumentTypeLookups.Find(id);
        }
        public bool Insert(DocumentTypeLookup entity)
        {
            using (var db = new ProjectDbContext())
            { db.DocumentTypeLookups.Add(entity); return db.SaveChanges() > 0; }
        }
        public bool Update(DocumentTypeLookup entity)
        {
            using (var db = new ProjectDbContext())
            { db.Entry(entity).State = EntityState.Modified; return db.SaveChanges() > 0; }
        }
        public bool Delete(DocumentTypeLookup entity)
        {
            using (var db = new ProjectDbContext())
            { db.DocumentTypeLookups.Attach(entity); db.DocumentTypeLookups.Remove(entity); return db.SaveChanges() > 0; }
        }
    }
}
