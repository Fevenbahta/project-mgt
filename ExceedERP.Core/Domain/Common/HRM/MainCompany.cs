using System.ComponentModel.DataAnnotations;

namespace ExceedERP.Core.Domain.Common.HRM
{
    public class MainCompany :TrackUserOperation 
    {

        [Key]
        public int MainCompanyId { get; set; }
        [Required]
        [Display(Name = "Common_Company_MainCompany_TradeName", ResourceType = typeof(Localization.Resources))]
        public string TradeName { get; set; }
        [Display(Name = "Common_Company_MainCompany_BrandName", ResourceType = typeof(Localization.Resources))]
        public string BrandName { get; set; }
        [Required]
        [Display(Name = "Common_Company_MainCompany_BusinessType", ResourceType = typeof(Localization.Resources))]
        public BusinessType BusinessType { get; set; }
        [Display(Name = "Common_Company_MainCompany_Category", ResourceType = typeof(Localization.Resources))]
        public string Category { get; set; }

        [Display(Name = "Common_Company_MainCompany_AmharicName", ResourceType = typeof(Localization.Resources))]
        public string AmharicName { get; set; }
        [Display(Name = "Common_Company_MainCompany_Abbrevation", ResourceType = typeof(Localization.Resources))]
        public string Abbreviation { get; set; }
        [Display(Name = "Common_Company_MainCompany_IsActive", ResourceType = typeof(Localization.Resources))]
        public bool IsActive { get; set; }


    }
}