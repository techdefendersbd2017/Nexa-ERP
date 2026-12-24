using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Nexa_ERP.Security
{
    // ফাইলের অবস্থান: Security/BranchMenuGuard.cs
    public static class BranchMenuGuard
    {
        // শুধু ডেভেলপার কোম্পানির জন্য
        private static readonly string[] DeveloperOnlyPages =
        {
            "DashboardNew.aspx",
            "Test.aspx",
            "Tools/TableViewer.aspx",
            "ERPConfiguration/UserAuthorization/BranchMenuPermission.aspx",
            "ERPConfiguration/UserAuthorization/DeveloperUser.aspx"
        };

        // ব্রাঞ্চ থাকলে Role ছাড়াও খোলা যায়
        private static readonly string[] OpenPages = { "Default.aspx", "SelectBranch.aspx", "Deahboard.aspx" };

        // মডিউল ড্যাশবোর্ড: Form_Information-এ নেই, তাই মডিউলের নাম দিয়ে যাচাই
        private static readonly Dictionary<string, string> ModuleDashboards =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "HRMPayroll/HRMDashboard.aspx", "HRM" },
                { "Procurement/ProcurementDashboard.aspx", "Procurement" }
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

            return AccessControl.Scalar(
                "SELECT COUNT(*) FROM dbo.Developer_User WHERE User_ID=@U AND Is_Active=1",
                new SqlParameter("@U", id)) > 0;
        }

        public static HashSet<int> AllowedFormIds(int branchId)
        {
            DataTable dt = AccessControl.Table(
                "SELECT Form_ID FROM dbo.Branch_Form_Permission WHERE Branch_ID=@B",
                new SqlParameter("@B", branchId));
            return new HashSet<int>(dt.Rows.Cast<DataRow>().Select(r => Convert.ToInt32(r[0])));
        }

        public static bool CanOpen(string appRelativePath, int branchId, object userId)
        {
            string path = AccessControl.Normalize(appRelativePath);
            if (OpenPages.Any(p => AccessControl.Same(p, path))) return true;
            if (IsDeveloper(userId)) return true;
            if (DeveloperOnlyPages.Any(p => AccessControl.Same(p, path))) return false;

            // ১) Form_Information-এ থাকা পেজ: পুরো chain লাগবে
            DataTable all = AccessControl.Table("SELECT Form_Url FROM dbo.Form_Information");
            if (all.Rows.Cast<DataRow>().Any(r => Matches(r["Form_Url"], path)))
                return AccessControl.ForPath(path).View;

            // ২) রিপোর্ট ডিজাইন পেজ: অন্তত একটি অনুমোদিত রিপোর্ট লাগবে
            DataTable designs = AccessControl.Table(
                "SELECT Report_ID, Design_Url, Compliance_Url FROM dbo.Report_Design");
            List<long> reportIds = designs.Rows.Cast<DataRow>()
                .Where(r => Matches(r["Design_Url"], path) || Matches(r["Compliance_Url"], path))
                .Select(r => Convert.ToInt64(r["Report_ID"]))
                .Distinct().ToList();
            if (reportIds.Count > 0)
                return reportIds.Any(AccessControl.CanViewReport);

            // ৩) রেজিস্টার না করা কনফিগারেশন পেজ কেউ খুলতে পারবে না
            if (path.StartsWith("ERPConfiguration/", StringComparison.OrdinalIgnoreCase))
                return false;

            DataTable mine = AccessControl.EffectiveForms();
            string module;
            if (ModuleDashboards.TryGetValue(path, out module))
                return mine.Rows.Cast<DataRow>().Any(r =>
                    Convert.ToString(r["Module_Name"]).IndexOf(module, StringComparison.OrdinalIgnoreCase) >= 0);

            // ৪) অন্য সহায়ক পেজ: অন্তত একটি ফর্মের অনুমতি থাকতে হবে
            return mine.Rows.Count > 0;
        }

        private static bool Matches(object url, string path)
        {
            return AccessControl.Same(AccessControl.Normalize(Convert.ToString(url)), path);
        }
    }
}
