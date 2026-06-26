using System;
using System.ComponentModel.DataAnnotations;

namespace ExceedERP.Core.Domain.ProjectManagement
{
    public class ProjectAgreement
    {
        public int ProjectAgreementId { get; set; }
        [Display(Name ="Project Name")]
        public string ProjectName { get; set; }
        public string Currency { get; set; }
        [Display(Name ="Agreed Price")]
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
        public decimal AgreedPrice { get; set; }
        public int PaymentRound { get; set; }
        public string TaxType { get; set; }

        // Nav
        public int ProjectInfoId { get; set; }
        public ProjectInfo ProjectInfo { get; set; }

        //based on payment round generate x amount of paymentschedules equally divided 
        //public ICollection<ProjectPaymentSchedule> ProjectPaymentSchedules { get; set; }


    }

    public class ProjectPaymentSchedule //: IEquatable<ProjectPaymentSchedule>
    {
        public int ProjectPaymentScheduleId { get; set; }
        [Display(Name ="Payment Round")]
        public string PaymentRoundName { get; set; }
        [Display(Name ="%")]
        [DisplayFormat(DataFormatString = "{0:P4}")]
        public decimal Percentage { get; set; }

        [DisplayFormat(DataFormatString = "{0:C4}", ApplyFormatInEditMode = true)]
        public decimal Amount { get; set; }

        [DataType(DataType.Date), Display(Name ="Due Date")]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime DueDate { get; set; }
        public string Description { get; set; }

        // Nav 
        public int ProjectAgreementId { get; set; }

        //public bool Equals(ProjectPaymentSchedule other)
        //{
        //    if (other is null)
        //        return false;
        //    return this.ProjectPaymentScheduleId == other.ProjectPaymentScheduleId;
        //}

        //public override bool Equals(object obj) => Equals(obj as ProjectPaymentSchedule);
        //public override int GetHashCode() => (ProjectPaymentScheduleId).GetHashCode();

        //public ProjectAgreement ProjectAgreement { get; set; }

    }

    public enum Numbers
    {
        Advance,
        First_Payment,
        Second_Payment,
        Third_Payment

    }
}
