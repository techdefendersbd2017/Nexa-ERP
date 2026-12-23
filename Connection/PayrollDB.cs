using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using Nexa_ERP.Security;

namespace Nexa_ERP.Connection
{
    public class PayrollDB
    {
        public SqlConnection openConnection()
        {
            return BranchContext.OpenBranch("Payroll");
        }
    }

    public class Database_SchoolConnection
    {
        public SqlConnection openConnection()
        {
            return BranchContext.OpenBranch("School");
        }
    }

    // কেন্দ্রীয় ডাটাবেজ: User, Role, Branch, Menu, Permission
    public class Database_Connection
    {
        public SqlConnection openConnection()
        {
            return BranchContext.OpenMaster();
        }
    }

    public class zkDatabaseConnection
    {
        public SqlConnection openConnection()
        {
            return BranchContext.OpenBranch("ZK");
        }
    }

    public class HikDatabaseConnection
    {
        public SqlConnection openConnection()
        {
            return BranchContext.OpenBranch("Hik");
        }
    }

    // Login ও User Entry দুই জায়গায় একই hash (MD5 -> Base64), desktop এর মতো
    public static class UserSecurity
    {
        public static string Encrypt(string value)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] data = md5.ComputeHash(Encoding.UTF8.GetBytes(value));
                return Convert.ToBase64String(data);
            }
        }
    }
}
