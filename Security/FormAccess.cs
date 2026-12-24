using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Nexa_ERP.Security
{
    public class FormAccess
    {
        public bool View, Add, Edit, Delete;
    }

    /// <summary>
    /// User → Branch → Role → Module → Menu → Form → Report যাচাইয়ের কেন্দ্র।
    /// ফলাফল শুধু একটি রিকোয়েস্টের জন্য রাখা হয়, তাই পারমিশন বাতিল করলে পরের রিকোয়েস্টেই কার্যকর হয়।
    /// </summary>
    public static class AccessControl
    {
        private const string FormsKey = "Nexa.EffectiveForms";

        public static int UserId
        {
            get
            {
                HttpContext ctx = HttpContext.Current;
                int id;
                return ctx != null && ctx.Session != null &&
                       int.TryParse(Convert.ToString(ctx.Session["User_ID"]), out id) ? id : 0;
            }
        }

        public static bool IsUserActive(int userId)
        {
            return Scalar("SELECT COUNT(*) FROM dbo.User_Information WHERE user_id=@U AND is_active=1",
                new SqlParameter("@U", userId)) > 0;
        }

        /// <summary>নির্বাচিত ব্রাঞ্চে ইউজারের প্রথম Role (পুরোনো পেজগুলো Session["RoleId"] পড়ে)। না থাকলে 0।</summary>
        public static int PrimaryRoleId(int userId, int branchId)
        {
            return Scalar(@"SELECT ISNULL(MIN(ur.Role_ID), 0) FROM dbo.UserToRolePermission ur
                            INNER JOIN dbo.Roles r ON r.role_id = ur.Role_ID AND ISNULL(r.is_active,1) = 1
                            WHERE ur.User_ID=@U AND ur.Branch_ID=@B AND ur.Permission_Status=1",
                new SqlParameter("@U", userId), new SqlParameter("@B", branchId));
        }

        /// <summary>বর্তমান ইউজার ও ব্রাঞ্চের অনুমোদিত সব ফর্ম (মডিউল ও মেনুর তথ্যসহ)।</summary>
        public static DataTable EffectiveForms()
        {
            HttpContext ctx = HttpContext.Current;
            DataTable dt = ctx.Items[FormsKey] as DataTable;
            if (dt != null) return dt;

            dt = Table(@"
                SELECT e.Module_ID, m.Module_Name, m.Icon_Class AS Module_Icon,
                       e.Menu_ID, mn.Menu_Name, mn.Icon_Class AS Menu_Icon,
                       e.Form_ID, f.Form_Name, f.Form_Url, f.Icon_Class AS Form_Icon,
                       e.Can_View, e.Can_Add, e.Can_Edit, e.Can_Delete
                FROM dbo.fn_EffectiveFormPermission(@U, @B) e
                INNER JOIN dbo.Module_Information m ON m.Module_ID = e.Module_ID
                INNER JOIN dbo.Menu_Information mn ON mn.Menu_ID = e.Menu_ID
                INNER JOIN dbo.Form_Information f ON f.Form_ID = e.Form_ID
                ORDER BY m.SortingNo, m.Module_ID, mn.SortingNo, mn.Menu_ID, f.SortingNo, f.Form_ID",
                new SqlParameter("@U", UserId),
                new SqlParameter("@B", BranchContext.VerifiedBranchId()));
            ctx.Items[FormsKey] = dt;
            return dt;
        }

        public static bool CanViewReport(long reportId)
        {
            return Scalar("SELECT COUNT(*) FROM dbo.fn_EffectiveReportPermission(@U,@B) WHERE Report_ID=@R",
                new SqlParameter("@U", UserId),
                new SqlParameter("@B", BranchContext.VerifiedBranchId()),
                new SqlParameter("@R", reportId)) > 0;
        }

        /// <summary>একটি পেজে বর্তমান ইউজারের View/Add/Edit/Delete।</summary>
        public static FormAccess ForPath(string appRelativePath)
        {
            string path = Normalize(appRelativePath);
            var access = new FormAccess();
            foreach (DataRow r in EffectiveForms().Rows)
            {
                if (!Same(Normalize(Convert.ToString(r["Form_Url"])), path)) continue;
                access.View = true;
                access.Add |= Convert.ToInt32(r["Can_Add"]) == 1;
                access.Edit |= Convert.ToInt32(r["Can_Edit"]) == 1;
                access.Delete |= Convert.ToInt32(r["Can_Delete"]) == 1;
            }
            return access;
        }

        public static FormAccess CurrentPage()
        {
            return ForPath(HttpContext.Current.Request.AppRelativeCurrentExecutionFilePath);
        }

        public static string Normalize(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return "";
            url = url.Trim().Replace('\\', '/');
            int cut = url.IndexOfAny(new[] { '?', '#' });
            if (cut >= 0) url = url.Substring(0, cut);
            return HttpUtility.UrlPathEncode(url.TrimStart('~', '/', '.'));
        }

        public static bool Same(string a, string b)
        {
            return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        }

        public static DataTable Table(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = BranchContext.OpenMaster())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parameters);
                var dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        public static int Scalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = BranchContext.OpenMaster())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parameters);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}
