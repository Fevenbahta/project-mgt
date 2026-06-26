using System;

namespace ExceedERP.Web.Helpers
{
    public static class UserInformationHelper
    {
        public static string GetUserDefaultBranch(string user)
        {
            string defaultBranch = "1";

            return defaultBranch;
        }

        internal static object GetEmployeeId(string userName)
        {
            throw new NotImplementedException();
        }
    }
}