using System;
using System.Data;
using System.Data.SqlClient;

namespace Nexa_ERP.Security
{
    /// <summary>
    /// Report দেখার অনুমতি: বর্তমান ইউজার + নির্বাচিত ব্রাঞ্চ + সেই ব্রাঞ্চের সব Role।
    /// roleId প্যারামিটার শুধু পুরোনো কোডের সাথে মিল রাখতে আছে; client/Session-এর Role বিশ্বাস করা হয় না।
    /// </summary>
    public static class ReportPermissionHelper
    {
        public static bool CanViewReport(int roleId, long reportId)
        {
            return AccessControl.CanViewReport(reportId);
        }

        public static DataTable GetAllowedReports(int roleId, int moduleId, int menuId)
        {
            return AccessControl.Table(@"
                SELECT r.Report_ID, r.Report_Name, r.Form_ID
                FROM dbo.Report_Information r
                INNER JOIN dbo.fn_EffectiveReportPermission(@U, @B) p ON p.Report_ID = r.Report_ID
                WHERE (@ModuleID = 0 OR r.Module_ID = CAST(@ModuleID AS VARCHAR(50)))
                  AND (@MenuID   = 0 OR r.Menu_ID   = CAST(@MenuID   AS VARCHAR(50)))
                ORDER BY r.SortingNo, r.Report_Name",
                new SqlParameter("@U", AccessControl.UserId),
                new SqlParameter("@B", BranchContext.VerifiedBranchId()),
                new SqlParameter("@ModuleID", moduleId),
                new SqlParameter("@MenuID", menuId));
        }
    }
}
