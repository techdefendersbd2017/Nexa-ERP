using System;
using System.Configuration;
using System.IO;
using System.Web;
using System.Web.Caching;
using System.Web.Hosting;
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

    // Login ও User Entry দুই জায়গায় একই hashing
    public static class UserSecurity
    {
        private const int Iterations = 210000;

        // পুরোনো MD5 -> Base64 (username এবং desktop অ্যাপের জন্য)
        public static string Encrypt(string value)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] data = md5.ComputeHash(Encoding.UTF8.GetBytes(value));
                return Convert.ToBase64String(data);
            }
        }

        // Web.config এ Security.UpgradePasswordHash=true দিলে PBKDF2 ব্যবহার হবে।
        // desktop অ্যাপ আপডেট করার আগে true করবেন না।
        public static bool UpgradeEnabled
        {
            get { return string.Equals(ConfigurationManager.AppSettings["Security.UpgradePasswordHash"], "true", StringComparison.OrdinalIgnoreCase); }
        }

        public static string HashPassword(string password)
        {
            if (!UpgradeEnabled) return Encrypt(password);

            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            return "P2$" + Iterations + "$" + Convert.ToBase64String(salt) + "$" +
                   Convert.ToBase64String(Derive(password, salt, Iterations));
        }

        public static bool VerifyPassword(string password, string stored)
        {
            if (string.IsNullOrEmpty(stored)) return false;
            if (!stored.StartsWith("P2$", StringComparison.Ordinal))
                return SameText(Encrypt(password), stored.Trim());

            string[] p = stored.Trim().Split('$');
            int it;
            if (p.Length != 4 || !int.TryParse(p[1], out it)) return false;
            return SameText(Convert.ToBase64String(Derive(password, Convert.FromBase64String(p[2]), it)), p[3]);
        }

        private static byte[] Derive(string password, byte[] salt, int iterations)
        {
            using (var k = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
                return k.GetBytes(32);
        }

        private static bool SameText(string a, string b)
        {
            int diff = a.Length ^ b.Length;
            for (int i = 0; i < a.Length && i < b.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}

namespace Nexa_ERP.Security
{
    // ৫ বার ভুল পাসওয়ার্ড দিলে ১৫ মিনিট লক (username + IP)
    public static class LoginLimiter
    {
        private const int MaxFails = 5;
        private static readonly TimeSpan LockTime = TimeSpan.FromMinutes(15);

        private static string Key(string user)
        {
            return "login:" + user.ToLowerInvariant() + "|" + HttpContext.Current.Request.UserHostAddress;
        }

        public static bool IsLocked(string user)
        {
            object v = HttpRuntime.Cache[Key(user)];
            return v != null && (int)v >= MaxFails;
        }

        public static void Failed(string user)
        {
            lock (typeof(LoginLimiter))
            {
                string key = Key(user);
                int n = (HttpRuntime.Cache[key] as int? ?? 0) + 1;
                HttpRuntime.Cache.Insert(key, n, null, DateTime.UtcNow.Add(LockTime), Cache.NoSlidingExpiration);
            }
        }

        public static void Reset(string user)
        {
            HttpRuntime.Cache.Remove(Key(user));
        }
    }

    // আসল error লগে যাবে, ইউজার শুধু সাধারণ বার্তা দেখবে
    public static class ErrorHelper
    {
        public static string Safe(Exception ex)
        {
            // SP-র RAISERROR/THROW (50000+) এবং নিজের লেখা business বার্তা আগের মতো দেখাবে
            var sql = ex as SqlException;
            if ((sql != null && sql.Number >= 50000) ||
                ex.GetType() == typeof(Exception) || ex.GetType() == typeof(ApplicationException))
                return ex.Message;

            string id = Guid.NewGuid().ToString("N").Substring(0, 8);
            try
            {
                string dir = HostingEnvironment.MapPath("~/App_Data");
                Directory.CreateDirectory(dir);
                File.AppendAllText(Path.Combine(dir, "error.log"),
                    DateTime.Now.ToString("s") + " [" + id + "] " + ex + Environment.NewLine);
            }
            catch { /* লগ লিখতে না পারলেও পেজ চলবে */ }

            return "Operation failed. Error ID: " + id;
        }
    }
}
