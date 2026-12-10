using Nexa_ERP.Connection;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Nexa_ERP.Security
{
    /// <summary>
    /// Role অনুযায়ী Report দেখার অনুমতি চেক করার helper।
    /// ব্যবহার (Report খোলার পেজের Page_Load বা লিংক বানানোর জায়গায়):
    ///   if (!ReportPermissionHelper.CanViewReport(roleId, reportId)) { Response.Redirect("~/AccessDenied.aspx"); return; }
    /// roleId আপনার SecurePage / Session থেকে নিন (যেখানে লগইন করা ইউজারের Role রাখা হয়)।
    /// </summary>
    public static class ReportPermissionHelper
    {
        public static bool CanViewReport(int roleId, long reportId)
        {
            Database_Connection c = new Database_Connection();
            using (SqlConnection con = c.openConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Role_Report_Permission WHERE Role_ID=@Role_ID AND Report_ID=@Report_ID", con))
            {
                cmd.Parameters.Add("@Role_ID", SqlDbType.Int).Value = roleId;
                cmd.Parameters.Add("@Report_ID", SqlDbType.BigInt).Value = reportId;
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        /// <summary>এই Role যে Report-গুলো দেখতে পারবে শুধু সেগুলোর তালিকা (মেনু/লিস্ট বানাতে)।</summary>
        public static DataTable GetAllowedReports(int roleId, int moduleId, int menuId)
        {
            Database_Connection c = new Database_Connection();
            using (SqlConnection con = c.openConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(@"
                SELECT r.Report_ID, r.Report_Name, r.Form_ID
                FROM Report_Information r
                INNER JOIN Role_Report_Permission rp ON rp.Report_ID = r.Report_ID AND rp.Role_ID = @Role_ID
                WHERE r.is_active = 1
                  AND (@ModuleID = 0 OR r.Module_ID = CAST(@ModuleID AS VARCHAR(50)))
                  AND (@MenuID   = 0 OR r.Menu_ID   = CAST(@MenuID   AS VARCHAR(50)))
                ORDER BY r.SortingNo, r.Report_Name", con))
            {
                da.SelectCommand.Parameters.AddWithValue("@Role_ID", roleId);
                da.SelectCommand.Parameters.AddWithValue("@ModuleID", moduleId);
                da.SelectCommand.Parameters.AddWithValue("@MenuID", menuId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
