using System.ComponentModel.DataAnnotations;

namespace ExceedERP.Core.Domain.Common
{
    public class VoucherDistribution : TrackUserOperation
    {
       // [Required] do later
        [Display(Name = "Account Code")]
        public string AccountCode { get; set; }
        [Display(Name = "Account Description")]
        public string AccountDesc { get; set; }

        [Display(Name = "Additional Description")]
        public string AdditionalDescription { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
    }
}
