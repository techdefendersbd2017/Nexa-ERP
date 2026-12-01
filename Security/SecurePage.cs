using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Nexa_ERP.Connection;

namespace Nexa_ERP.Security
{
    /// <summary>
    /// Role-based Permission প্রয়োগ করা সব পেজের বেস ক্লাস।
    ///   - View নেই  -> পেজ খোলাই যায় না (OnInit-এ আটকে দেওয়া হয়)
    ///   - Add/Edit/Delete -> বাটনের server-side হ্যান্ডলারে Ensure...() দিয়ে চেক করতে হয়
    /// শুধু বাটন লুকালে যথেষ্ট নয়; আসল সুরক্ষা server-side চেক।
    /// </summary>
    public class SecurePage : Page
    {
        protected FormPermission Perm
        {
            get { return PermissionHelper.GetCurrent(Context); }
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            if (!Perm.IsLoggedIn)
                DenyAndEnd("Session expired. Please log in again.");
            else if (!Perm.FormRegistered)
                DenyAndEnd("This page is not registered in Form Information (Form_Url does not match).");
            else if (!Perm.CanView)
                DenyAndEnd("You do not have permission to view this page.");
        }

        // ---------- Server-side গার্ড: false রিটার্ন করলে হ্যান্ডলার থেকে return করতে হবে ----------

        protected bool EnsureAdd()
        {
            if (Perm.CanAdd) return true;
            Alert("You do not have permission to add/save records on this page.");
            return false;
        }

        protected bool EnsureEdit()
        {
            if (Perm.CanEdit) return true;
            Alert("You do not have permission to edit/update records on this page.");
            return false;
        }

        protected bool EnsureDelete()
        {
            if (Perm.CanDelete) return true;
            Alert("You do not have permission to delete records on this page.");
            return false;
        }

        /// <summary>একটাই Save বাটন Insert ও Update দুটোই করলে: নতুন হলে Add, পুরোনো হলে Edit লাগবে।</summary>
        protected bool EnsureSave(bool isNewRecord)
        {
            return isNewRecord ? EnsureAdd() : EnsureEdit();
        }

        /// <summary>Upsert ধরনের পেজ (শুধু চেকবক্স সেভ): Add অথবা Edit — যেকোনো একটি থাকলেই চলবে।</summary>
        protected bool EnsureAddOrEdit()
        {
            if (Perm.CanAdd || Perm.CanEdit) return true;
            Alert("You do not have permission to save on this page.");
            return false;
        }

        // ---------- UI: বাটন দেখানো/লুকানো (Page_Load এ কল করুন) ----------

        protected void ApplyButtonPermissions(WebControl saveButton, WebControl deleteButton)
        {
            if (saveButton != null) saveButton.Visible = Perm.CanAdd || Perm.CanEdit;
            if (deleteButton != null) deleteButton.Visible = Perm.CanDelete;
        }

        // ---------- Helpers ----------

        /// <summary>Key কলামের মান টেবিলে আছে কি না — Save বাটন Insert না Update করবে তা বোঝার জন্য।</summary>
        protected bool RecordExists(string table, string keyColumn, string id)
        {
            if (!Regex.IsMatch(table, @"^[A-Za-z0-9_]+$") || !Regex.IsMatch(keyColumn, @"^[A-Za-z0-9_]+$"))
                throw new ArgumentException("Invalid table/column name.");
            if (string.IsNullOrWhiteSpace(id)) return false;

            using (SqlConnection con = new Database_Connection().openConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(1) FROM [" + table + "] WHERE [" + keyColumn + "] = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", id.Trim());
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        /// <summary>DELETE/UPDATE চালিয়ে প্রভাবিত সারির সংখ্যা ফেরত দেয় (একটি ট্রানজাকশনের ভেতরে)।</summary>
        protected int DbExec(SqlConnection con, SqlTransaction tx, string sql, long id)
        {
            using (SqlCommand cmd = new SqlCommand(sql, con, tx))
            {
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>COUNT কোয়েরি চালায় (ডিলিটের আগে নির্ভরশীল ডেটা আছে কি না দেখতে)।</summary>
        protected int DbCount(SqlConnection con, SqlTransaction tx, string sql, long id)
        {
            using (SqlCommand cmd = new SqlCommand(sql, con, tx))
            {
                cmd.Parameters.AddWithValue("@id", id);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        protected void Alert(string message)
        {
            string safe = message.Replace("\\", "\\\\").Replace("'", "\\'")
                                 .Replace("\r", " ").Replace("\n", " ");
            ScriptManager.RegisterStartupScript(this, GetType(), "permAlert", "alert('" + safe + "');", true);
        }

        private void DenyAndEnd(string message)
        {
            Response.Clear();
            Response.StatusCode = 403;
            Response.TrySkipIisCustomErrors = true;
            Response.ContentType = "text/html";
            Response.Write(
                "<!DOCTYPE html><html><head><meta charset='utf-8'><title>Access Denied</title>" +
                "<link href='https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css' rel='stylesheet'/></head>" +
                "<body style='background:#f4f6f9'><div class='container mt-5'>" +
                "<div class='alert alert-danger shadow-sm'><h5 class='mb-1'>Access Denied</h5>" +
                System.Web.HttpUtility.HtmlEncode(message) + "</div></div></body></html>");
            Response.End();
        }
    }
}
