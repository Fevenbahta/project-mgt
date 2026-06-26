using ExceedERP.Core.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ExceedERP.Core.Domain.ProjectManagement
{
    public class ProjectPayment : Operations
    {
        public int ProjectPaymentId { get; set; }

        [Display(Name = "Project Name")]
        public string ProjectName { get; set; }

        public int FsNo { get; set; }

        [DataType(DataType.Date), Display(Name = "Date")]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime Date { get; set; }

        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true), Display(Name = "Amount in USD")]
        public decimal AmountUSD { get; set; }

        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true), Display(Name = "Amount in ETB")]
        public decimal AmountETB { get; set; }

        // Nav
        //public int ProjectInfoId { get; set; }
        //public ProjectInfo ProjectInfo { get; set; }

        public int ProjectAgreementId { get; set; }        
        //public ProjectAgreement ProjectAgreement { get; set; }
        public ICollection<ProjectPaymentDetail> ProjectPaymentDetails { get; set; }
        
    }
    public class ProjectPaymentDetail
    {
        public int ProjectPaymentDetailId { get; set; }

        public string PaymentMethod { get; set; } // comes from finance module

        public int RecieptRefNo { get; set; }

        [DataType(DataType.Date), Display(Name = "Reciept Date")]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime RecieptDate { get; set; }

        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = true)]
        public decimal Amount { get; set; }
        public int? ProjectPaymentId { get; set; }
        public ProjectPayment ProjectPayment { get; set; }

        [Display(Name ="Payment Schedule")]
        public int ProjectPaymentScheduleId { get; set; }
    }
}
