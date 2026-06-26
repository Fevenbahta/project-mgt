
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using Address = ExceedERP.Core.Domain.Common.HRM.Address;
using Attachment = ExceedERP.Core.Domain.Common.Attachment;
using Bank = ExceedERP.Core.Domain.Common.HRM.Bank;
using BankReference = ExceedERP.Core.Domain.Common.HRM.BankReference;
//using BinCardLine = ExceedERP.Core.Domain.Inventory.BinCardLine;
using Configuration = ExceedERP.Core.Domain.Common.HRM.Configuration;
//using ContractManagement = ExceedERP.Core.Domain.Procurement.Contract.ContractManagement;
using Country = ExceedERP.Core.Domain.Common.HRM.Country;
using Identification = ExceedERP.Core.Domain.Common.HRM.Identification;
using IndustryInvolved = ExceedERP.Core.Domain.Common.HRM.IndustryInvolved;
using Language = ExceedERP.Core.Domain.Common.HRM.Language;
using LanguageProficiency = ExceedERP.Core.Domain.Common.HRM.LanguageProficiency;
using Lookup = ExceedERP.Core.Domain.Common.HRM.Lookup;
using Period = ExceedERP.Core.Domain.Common.HRM.Period;
using Relation = ExceedERP.Core.Domain.Common.HRM.Relation;
using ExceedERP.Core.Domain.Common;
using ExceedERP.Core.Domain.Global;

namespace ExceedERP.DataAccess.Context
{
    public class ExceedDbContext : DbContext
    {
        public ExceedDbContext()
            : base("ExceedDbContext")
        {
        }

        #region global
        /*
        public DbSet<Core.Domain.Global.OrgBranchUserMapping> OrgBranchUserMappings { get; set; }
        public DbSet<Core.Domain.Global.GlobalUserAccessLog> GlobalUserAccessLog { get; set; }
        public DbSet<Core.Domain.Global.GlobalDeleteLog> GlobalDeleteLogs { get; set; }
        public DbSet<Core.Domain.Global.GlobalExportLog> GlobalExportLog { get; set; }
        public DbSet<Core.Domain.Global.GlobalBranchsetup> GlobalBranchsetups { get; set; }
        public DbSet<Core.Domain.Global.GlobalNotification> GlobalNotifications { get; set; }
        */
        public DbSet<DefaultBranch> DefaultBranches { get; set; }
        //public System.Data.Entity.DbSet<Branch> Branches { get; set; }
        //public DbSet<OrgBranch> OrgBranches { get; set; }
        public DbSet<OrgBranchUserMapping> OrgBranchUserMappings { get; set; }
        #endregion


        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {


            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
            //Configure default schema
            //  modelBuilder.HasDefaultSchema("EXCEED");

            // other code 
            Database.SetInitializer<ExceedDbContext>(null);

            #region common
            modelBuilder.Configurations.Add(new ConfigurationEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new AddressEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new LookupEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new PeriodEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new IndustryInvolvedEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new AttachmentEntityTypeConfiguration());
            //modelBuilder.Configurations.Add(new IdentificationEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new LanguageEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new LanguageProficiencyEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new RelationEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new CountryEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new BankEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new BankReferenceEntityTypeConfiguration());
            #endregion



           
            #region Check print
            modelBuilder.Configurations.Add(new Context.CPBankEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new Context.CPBankAccountEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new Context.CPCheckBookEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new Context.CPCheckBookCheckNumberEntityTypeConfiguration());
            //modelBuilder.Configurations.Add(new Context.CheckTemplateEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new Context.CheckEntityTypeConfiguration());
            modelBuilder.Configurations.Add(new Context.CPPaymentVoucherEntityTypeConfiguration());
            #endregion




  



        }
        #region Common

        public DbSet<Configuration> Configurations { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Lookup> Lookups { get; set; }

        public DbSet<Period> Periods { get; set; }

        public DbSet<IndustryInvolved> IndustryInvolveds { get; set; }

        public DbSet<Attachment> Attachments { get; set; }

        public DbSet<Identification> Identifications { get; set; }
        public DbSet<Language> Languages { get; set; }
        public DbSet<LanguageProficiency> LanguageOfProficiencies { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<Bank> Banks { get; set; }

        public DbSet<Relation> Relations { get; set; }

        public DbSet<BankReference> BankReferences { get; set; }


        #endregion

       

        #region Check print
        public DbSet<Core.Domain.CheckPrint.CPBank> CPBanks { get; set; }
        public DbSet<Core.Domain.CheckPrint.CPBankAccount> CPBankAccounts { get; set; }
        public DbSet<Core.Domain.CheckPrint.CPCheckBook> CPCheckBooks { get; set; }
        public DbSet<Core.Domain.CheckPrint.CPCheckBookCheckNumber> CPCheckBookCheckNumbers { get; set; }
        public DbSet<Core.Domain.CheckPrint.Check> Checks { get; set; }
        public DbSet<Core.Domain.CheckPrint.CPPaymentVoucher> CPPaymentVouchers { get; set; }
        public DbSet<GlobalOperationLog> GlobalOperationLogs { get; set; }
        #endregion






        
    }
}
