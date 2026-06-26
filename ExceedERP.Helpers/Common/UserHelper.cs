using ExceedERP.Core.Domain.Global;
using ExceedERP.DataAccess.Context;
using System;

namespace ExceedERP.Helpers.Common
{
    public class UserHelper
    {

            public static void DeleteLog(string ip, string type, string status, string user, string description)
            { }

        public static void OperationLog(string ip, string type, string status, string user, string description, Modules module)
        {
            ExceedDbContext db = new ExceedDbContext();
            GlobalOperationLog log = new GlobalOperationLog
            {
                IpAddress = ip,
                UserName = user,
                TimeAccessed = DateTime.Now,
                Type = type,
                Status = status,
                Description = description,
                Module = module
            };
            db.GlobalOperationLogs.Add(log);
            db.SaveChanges();
        }
    }
}
