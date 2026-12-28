using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;

namespace Nexa_ERP.Security
{
    /// <summary>
    /// নির্বাচিত ব্রাঞ্চ, ব্রাঞ্চ অ্যাক্সেস চেক এবং ব্রাঞ্চ অনুযায়ী ডাটাবেজ কানেকশন।
    /// অ্যাক্সেস = শুধু User-এর নিজের ব্রাঞ্চ পারমিশন (Role থেকে ব্রাঞ্চ পাওয়া যায় না)।
    /// </summary>
    public static class BranchContext
    {
        private const string ItemKey = "Nexa.VerifiedBranchId";

        private const string AllowedSql = @"
            SELECT b.Branch_ID, b.Branch_Name
            FROM Branch_Information b
            WHERE b.Is_Active = 1
              AND (@Branch_ID = 0 OR b.Branch_ID = @Branch_ID)
              AND EXISTS (SELECT 1 FROM User_Information ui WHERE ui.user_id = @User_ID AND ui.is_active = 1)
              AND EXISTS (SELECT 1 FROM UserToBranchPermission u
                          WHERE u.User_ID = @User_ID AND u.Branch_ID = b.Branch_ID AND u.Permission_Status = 1)
            ORDER BY b.Branch_Name";

        public static SqlConnection OpenMaster()
        {
            return Open(GetConnectionString("NexaMaster"));
        }

        /// <summary>branchId = 0 দিলে ইউজারের সব অনুমোদিত ব্রাঞ্চ।</summary>
        public static DataTable GetAllowedBranches(int userId, int branchId = 0)
        {
            using (SqlConnection con = OpenMaster())
            using (SqlDataAdapter da = new SqlDataAdapter(AllowedSql, con))
            {
                da.SelectCommand.Parameters.Add("@User_ID", SqlDbType.BigInt).Value = userId;
                da.SelectCommand.Parameters.Add("@Branch_ID", SqlDbType.BigInt).Value = branchId;
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        /// <summary>ইউজারের অ্যাক্সেস থাকলেই ব্রাঞ্চটি Session-এ বসে।</summary>
        public static bool TrySelect(int branchId)
        {
            HttpContext ctx = HttpContext.Current;
            int userId;
            if (branchId <= 0 || !int.TryParse(Convert.ToString(ctx.Session["User_ID"]), out userId))
                return false;

            DataTable dt = GetAllowedBranches(userId, branchId);
            if (dt.Rows.Count == 0) return false;

            ctx.Session["BranchId"] = branchId;
            ctx.Session["BranchName"] = Convert.ToString(dt.Rows[0]["Branch_Name"]);
            ctx.Items.Remove(ItemKey);
            ctx.Items.Remove("Nexa.EffectiveForms");
            return true;
        }

        /// <summary>
        /// প্রতি রিকোয়েস্টে একবার DB থেকে যাচাই হয়, তাই অ্যাক্সেস বাতিল করলে সঙ্গে সঙ্গে কার্যকর হয়।
        /// অ্যাক্সেস না থাকলে 0।
        /// </summary>
        public static int VerifiedBranchId()
        {
            HttpContext ctx = HttpContext.Current;
            if (ctx == null || ctx.Session == null) return 0;
            if (ctx.Items[ItemKey] is int) return (int)ctx.Items[ItemKey];

            int userId, branchId;
            if (!int.TryParse(Convert.ToString(ctx.Session["User_ID"]), out userId) ||
                !int.TryParse(Convert.ToString(ctx.Session["BranchId"]), out branchId) ||
                branchId <= 0 ||
                GetAllowedBranches(userId, branchId).Rows.Count == 0)
                return 0;

            ctx.Items[ItemKey] = branchId;
            return branchId;
        }

        /// <summary>
        /// নির্বাচিত ব্রাঞ্চের ডাটাবেজ। কোনো fallback নেই: কনফিগ না থাকলে অন্য ব্রাঞ্চে যাবে না।
        /// </summary>
        public static SqlConnection OpenBranch(string dbKey)
        {
            return Open(BranchConnectionString(dbKey));
        }

        public static string BranchConnectionString(string dbKey)
        {
            int branchId = VerifiedBranchId();
            if (branchId == 0)
                throw new UnauthorizedAccessException("No branch selected, or you have no access to it.");
            return GetConnectionString("Branch" + branchId + "." + dbKey);
        }

        private static string GetConnectionString(string name)
        {
            ConnectionStringSettings cs = ConfigurationManager.ConnectionStrings[name];
            if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
                // ApplicationException হলে ErrorHelper বার্তাটি ইউজারকে দেখায়
                throw new ApplicationException("Connection string '" + name + "' is missing in ConnectionStrings.config");
            return cs.ConnectionString;
        }

        private static SqlConnection Open(string connectionString)
        {
            SqlConnection con = new SqlConnection(connectionString);
            try
            {
                con.Open();
                return con;
            }
            catch (SqlException ex)
            {
                string database = con.Database;
                con.Dispose();
                // আসল error App_Data/error.log এ যায়, পেজে শুধু ডাটাবেজের নাম ও error নম্বর
                throw new ApplicationException("Cannot connect to database '" + database +
                    "' (SQL error " + ex.Number + "). " + ErrorHelper.Safe(ex), ex);
            }
        }
    }
}