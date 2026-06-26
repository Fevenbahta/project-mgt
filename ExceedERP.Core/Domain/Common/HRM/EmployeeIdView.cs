namespace ExceedERP.Core.Domain.Common.HRM
{
    public class EmployeeIdView
    {
        public int PersonId { get; set; }
        public string EmployeeCode { get; set; }
        public string FullName { get; set; }
        public string FullNameWithOutCode { get; set; }
        public string URL { get; set; }
        public bool IsActive { get; set; }
        public EmployeeStatus Status { get; set; }
    }
}