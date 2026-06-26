using ExceedERP.Core.Domain.ProjectManagement.Setup;
using System.Collections.Generic;

namespace ExceedERP.ApplicationServices.ProjectManagement.Setup
{
    // ── Group 1 ───────────────────────────────────────────────────────────────
    public interface IProjectParameterService
    {
        ProjectParameter Get();
        bool Save(ProjectParameter entity);
    }

    // ── Group 2 ───────────────────────────────────────────────────────────────
    public interface IProjectTypeLookupService
    {
        List<ProjectTypeLookup> GetAll();
        ProjectTypeLookup GetById(int id);
        bool Insert(ProjectTypeLookup entity);
        bool Update(ProjectTypeLookup entity);
        bool Delete(ProjectTypeLookup entity);
    }

    public interface IProjectCategoryService
    {
        List<ProjectCategory> GetAll();
        ProjectCategory GetById(int id);
        bool Insert(ProjectCategory entity);
        bool Update(ProjectCategory entity);
        bool Delete(ProjectCategory entity);
    }

    // ── Group 3 ───────────────────────────────────────────────────────────────
    public interface ICostCategoryService
    {
        List<CostCategory> GetAll();
        CostCategory GetById(int id);
        bool Insert(CostCategory entity);
        bool Update(CostCategory entity);
        bool Delete(CostCategory entity);
    }

    public interface IBillingTypeLookupService
    {
        List<BillingTypeLookup> GetAll();
        BillingTypeLookup GetById(int id);
        bool Insert(BillingTypeLookup entity);
        bool Update(BillingTypeLookup entity);
        bool Delete(BillingTypeLookup entity);
    }

    // ── Group 4 ───────────────────────────────────────────────────────────────
    public interface IRiskCategoryLookupService
    {
        List<RiskCategoryLookup> GetAll();
        RiskCategoryLookup GetById(int id);
        bool Insert(RiskCategoryLookup entity);
        bool Update(RiskCategoryLookup entity);
        bool Delete(RiskCategoryLookup entity);
    }

    public interface IIssueCategoryLookupService
    {
        List<IssueCategoryLookup> GetAll();
        IssueCategoryLookup GetById(int id);
        bool Insert(IssueCategoryLookup entity);
        bool Update(IssueCategoryLookup entity);
        bool Delete(IssueCategoryLookup entity);
    }

    // ── Group 5 ───────────────────────────────────────────────────────────────
    public interface IProgressThresholdService
    {
        List<ProgressThreshold> GetAll();
        ProgressThreshold GetById(int id);
        bool Insert(ProgressThreshold entity);
        bool Update(ProgressThreshold entity);
        bool Delete(ProgressThreshold entity);
        /// <summary>Returns the threshold whose band [Min,Max] contains <paramref name="percent"/>.</summary>
        ProgressThreshold Evaluate(decimal percent, VarianceType varianceType);
    }

    // ── Group 6 ───────────────────────────────────────────────────────────────
    public interface IDocumentTypeLookupService
    {
        List<DocumentTypeLookup> GetAll();
        DocumentTypeLookup GetById(int id);
        bool Insert(DocumentTypeLookup entity);
        bool Update(DocumentTypeLookup entity);
        bool Delete(DocumentTypeLookup entity);
    }
}
