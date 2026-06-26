using System;

namespace ExceedERP.Core.Domain.Common
{
    public class NotifModels
    {
        public string UserId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string URL { get; set; }
        public DateTime DeadLine { get; set; }
    }
}
