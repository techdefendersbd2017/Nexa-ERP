using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using Nexa_ERP.Connection;

namespace Nexa_ERP.Security
{
    // ফাইলের অবস্থান: Security/BranchMenuGuard.cs
    public static class BranchMenuGuard
    {
        // শুধু ডেভেলপার কোম্পানির জন্য
        private static readonly string[] DeveloperOnlyPages =
        {
            "DashboardNew.aspx",
            "Tools/TableViewer.aspx",
            "ERPConfiguration/UserAuthorization/BranchMenuPermission.aspx",
            "ERPConfiguration/UserAuthorization/DeveloperUser.aspx"
        };

        public static string MasterConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["NexaMaster"].ConnectionString; }
        }

        // ডেভেলপার কারা, তা NexaMaster-এর Developer_User টেবিল থেকে আসে
        public static bool IsDeveloper(object userId)
        {
            int id;
            if (userId == null || !int.TryParse(userId.ToString(), out id)) return false;

            using (var con = new SqlConnection(MasterConnectionString))
            using (var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Developer_User WHERE User_ID=@U AND Is_Active=1", con))
            {
                cmd.Parameters.AddWithValue("@U", id);
                con.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public static HashSet<int> AllowedFormIds(int branchId)
        {
            var set = new HashSet<int>();
            using (var con = new SqlConnection(MasterConnectionString))
            using (var cmd = new SqlCommand(
                "SELECT Form_ID FROM dbo.Branch_Form_Permission WHERE Branch_ID=@B", con))
            {
                cmd.Parameters.AddWithValue("@B", branchId);
                con.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) set.Add(r.GetInt32(0));
            }
            return set;
        }

        public static bool CanOpen(string appRelativePath, int branchId, object userId)
        {
            if (IsDeveloper(userId)) return true;

            string path = Normalize(appRelativePath);
            if (DeveloperOnlyPages.Any(p => p.Equals(path, StringComparison.OrdinalIgnoreCase)))
                return false;

            var formIds = new List<int>();
            var conn = new Database_Connection();
            using (SqlConnection con = conn.openConnection())
            using (var cmd = new SqlCommand("SELECT Form_ID, Form_Url FROM dbo.Form_Information", con))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    if (Normalize(r["Form_Url"].ToString()).Equals(path, StringComparison.OrdinalIgnoreCase))
                        formIds.Add(Convert.ToInt32(r["Form_ID"]));
                }
            }

            // Form_Information-এ নেই এমন পেজ (ড্যাশবোর্ড, রিপোর্ট ভিউয়ার) এখানে আটকানো হয় না
            if (formIds.Count == 0) return true;

            HashSet<int> allowed = AllowedFormIds(branchId);
            return formIds.Any(allowed.Contains);
        }

        private static string Normalize(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return "";
            url = url.Trim().Replace('\\', '/');
            int cut = url.IndexOfAny(new[] { '?', '#' });
            if (cut >= 0) url = url.Substring(0, cut);
            return HttpUtility.UrlPathEncode(url.TrimStart('~', '/', '.'));
        }
    }
}