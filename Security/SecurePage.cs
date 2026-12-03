using System;
using System.Collections.Generic;
using System.Data;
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
    ///   - Add/Edit/Delete -> বাটনের server-side হ্যান্ডলারে Ensure...() দিয়ে চেক করা হয়
    ///   - UI: পারমিশন না থাকলে সংশ্লিষ্ট বাটন নিজে থেকে লুকিয়ে যায় (OnPreRender, শুধু লুকায়, কখনো দেখায় না)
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

        // =====================================================================
        //  Server-side গার্ড: false রিটার্ন করলে হ্যান্ডলার থেকে return করতে হবে
        // =====================================================================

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

        /// <summary>
        /// SP-তে @Action (INSERT / UPDATE / DELETE) ড্রপডাউন থেকে যায় এমন পেজের জন্য:
        /// INSERT -> Add, UPDATE -> Edit, DELETE -> Delete। অচেনা মান অগ্রাহ্য।
        /// </summary>
        protected bool EnsureAction(string action)
        {
            switch ((action ?? "").Trim().ToUpperInvariant())
            {
                case "INSERT": return EnsureAdd();
                case "UPDATE": return EnsureEdit();
                case "DELETE": return EnsureDelete();
                default:
                    Alert("Invalid action.");
                    return false;
            }
        }

        // =====================================================================
        //  UI: বাটন দেখানো/লুকানো
        // =====================================================================

        protected void ApplyButtonPermissions(WebControl saveButton, WebControl deleteButton)
        {
            if (saveButton != null) saveButton.Visible = Perm.CanAdd || Perm.CanEdit;
            if (deleteButton != null) deleteButton.Visible = Perm.CanDelete;
        }

        /// <summary>
        /// পেজ রেন্ডারের ঠিক আগে নাম/কমান্ড দেখে পারমিশনহীন বাটন লুকায়।
        /// নামের নিয়ম: btnDelete*, lnkDelete* বা CommandName = DeleteRow/DeleteLayer/DeleteBuyer/Delete -> Delete;
        /// btnAddNew*, btnAddLayer -> Add; btnSave*, btnUpdate -> Add অথবা Edit।
        /// </summary>
        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            if (!Perm.FormRegistered) return;
            HideDeniedControls(this);
            FilterActionDropDown(this);
        }

        private void HideDeniedControls(Control root)
        {
            foreach (Control c in root.Controls)
            {
                IButtonControl b = c as IButtonControl;
                if (b != null)
                {
                    string id = c.ID ?? "";
                    string cmd = b.CommandName ?? "";

                    bool isDelete = id.StartsWith("btnDelete", StringComparison.OrdinalIgnoreCase)
                                 || id.StartsWith("lnkDelete", StringComparison.OrdinalIgnoreCase)
                                 || cmd == "DeleteRow" || cmd == "DeleteLayer" || cmd == "DeleteBuyer" || cmd == "Delete";
                    bool isAdd = id.StartsWith("btnAddNew", StringComparison.OrdinalIgnoreCase)
                              || id.Equals("btnAddLayer", StringComparison.OrdinalIgnoreCase);
                    bool isSave = id.StartsWith("btnSave", StringComparison.OrdinalIgnoreCase)
                               || id.Equals("btnUpdate", StringComparison.OrdinalIgnoreCase);

                    if (isDelete && !Perm.CanDelete) c.Visible = false;
                    else if (isAdd && !Perm.CanAdd) c.Visible = false;
                    else if (isSave && !(Perm.CanAdd || Perm.CanEdit)) c.Visible = false;
                }
                if (c.HasControls()) HideDeniedControls(c);
            }
        }

        // ddlAction ড্রপডাউন থেকে পারমিশনহীন অপশন সরিয়ে দেয়
        private void FilterActionDropDown(Control root)
        {
            foreach (Control c in root.Controls)
            {
                DropDownList ddl = c as DropDownList;
                if (ddl != null && string.Equals(ddl.ID, "ddlAction", StringComparison.OrdinalIgnoreCase))
                {
                    for (int i = ddl.Items.Count - 1; i >= 0; i--)
                    {
                        string v = (ddl.Items[i].Value ?? "").Trim().ToUpperInvariant();
                        if ((v == "INSERT" && !Perm.CanAdd) || (v == "UPDATE" && !Perm.CanEdit) || (v == "DELETE" && !Perm.CanDelete))
                            ddl.Items.RemoveAt(i);
                    }
                }
                if (c.HasControls()) FilterActionDropDown(c);
            }
        }

        // =====================================================================
        //  ডেটাবেস হেল্পার (কানেকশন পেজ থেকে দিতে হয়; এখানে Dispose করা হয় না)
        // =====================================================================

        /// <summary>ERP Configuration পেজের জন্য: Database_Connection (NexaMaster) ব্যবহার করে।</summary>
        protected bool RecordExists(string table, string keyColumn, string id)
        {
            using (SqlConnection con = new Database_Connection().openConnection())
            {
                return RecordExists(con, table, keyColumn, id);
            }
        }

        /// <summary>নির্দিষ্ট কানেকশনে (যে ডাটাবেসে পেজের টেবিল আছে) key-এর মান আছে কি না।</summary>
        protected bool RecordExists(SqlConnection con, string table, string keyColumn, string id)
        {
            string qTable = QuoteTable(table);
            string qKey = QuoteName(keyColumn);
            if (string.IsNullOrWhiteSpace(id)) return false;

            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(1) FROM " + qTable + " WHERE " + qKey + " = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", id.Trim());
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        protected int DbExec(SqlConnection con, SqlTransaction tx, string sql, long id)
        {
            using (SqlCommand cmd = new SqlCommand(sql, con, tx))
            {
                cmd.Parameters.AddWithValue("@id", id);
                return cmd.ExecuteNonQuery();
            }
        }

        protected int DbCount(SqlConnection con, SqlTransaction tx, string sql, long id)
        {
            using (SqlCommand cmd = new SqlCommand(sql, con, tx))
            {
                cmd.Parameters.AddWithValue("@id", id);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        /// <summary>
        /// নিরাপদ ডিলিট: রেকর্ড আছে কি না দেখে, একই ডাটাবেসের অন্য কোনো টেবিলে একই নামের key কলামে
        /// এই মান ব্যবহৃত হচ্ছে কি না দেখে, কোথাও ব্যবহৃত হলে মোছে না। একটি transaction-এ চলে।
        /// ownedChildTables: এই রেকর্ডের নিজস্ব ডিটেইল টেবিল (একই key কলামসহ, যেমন Master -> Line)। এগুলো "ব্যবহৃত" ধরা হয় না,
        ///                   বরং মূল রেকর্ড মোছার আগে এদের সারি মুছে ফেলা হয়।
        /// con বন্ধ/ডিসপোজ করা কলারের দায়িত্ব। message সরাসরি Alert()-এ দেখানো যাবে।
        /// </summary>
        protected bool DeleteRecord(SqlConnection con, string table, string keyColumn, string id, out string message, params string[] ownedChildTables)
        {
            string qTable = QuoteTable(table);
            string qKey = QuoteName(keyColumn);
            id = (id ?? "").Trim();

            try
            {
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    using (SqlCommand c1 = new SqlCommand("SELECT COUNT(1) FROM " + qTable + " WHERE " + qKey + " = @id", con, tx))
                    {
                        c1.Parameters.AddWithValue("@id", id);
                        if (Convert.ToInt32(c1.ExecuteScalar()) == 0)
                        {
                            message = "Record not found.";
                            return false;
                        }
                    }

                    string usedIn = FindReference(con, tx, table, keyColumn, id, ownedChildTables);
                    if (usedIn != null)
                    {
                        message = "This record is already in use (" + usedIn + ") and cannot be deleted. Remove or change those records first.";
                        return false;
                    }

                    if (ownedChildTables != null)
                    {
                        foreach (string child in ownedChildTables)
                        {
                            using (SqlCommand cc = new SqlCommand("DELETE FROM " + QuoteTable(child) + " WHERE " + qKey + " = @id", con, tx))
                            {
                                cc.Parameters.AddWithValue("@id", id);
                                cc.ExecuteNonQuery();
                            }
                        }
                    }

                    int rows;
                    using (SqlCommand c2 = new SqlCommand("DELETE FROM " + qTable + " WHERE " + qKey + " = @id", con, tx))
                    {
                        c2.Parameters.AddWithValue("@id", id);
                        rows = c2.ExecuteNonQuery();
                    }
                    tx.Commit();

                    message = rows > 0 ? "Deleted Successfully!" : "Record not found.";
                    return rows > 0;
                }
            }
            catch (SqlException ex)
            {
                // 547 = Foreign key conflict (ডাটাবেসে FK থাকলে)
                message = ex.Number == 547
                    ? "This record is already in use and cannot be deleted."
                    : "Error: " + ex.Message;
                return false;
            }
        }

        /// <summary>
        /// একই ডাটাবেসের অন্য কোনো টেবিলে একই নামের কলামে এই মান আছে কি না খোঁজে।
        /// ফেরত দেয় "schema.table" (পেলে) অথবা null। নাম-ভিত্তিক অনুমান, তাই নিরাপদ দিকে ভুল করে (বেশি আটকায়, কম নয়)।
        /// Log/Audit/History টেবিল বাদ।
        /// </summary>
        private string FindReference(SqlConnection con, SqlTransaction tx, string table, string keyColumn, string id, string[] ignoreTables)
        {
            string schema = "dbo", name = table;
            int dot = table.IndexOf('.');
            if (dot > 0) { schema = table.Substring(0, dot); name = table.Substring(dot + 1); }

            List<string[]> candidates = new List<string[]>();
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT s.name, t.name, c.name
                FROM sys.columns c
                JOIN sys.tables  t ON t.object_id = c.object_id
                JOIN sys.schemas s ON s.schema_id = t.schema_id
                WHERE c.name = @col
                  AND t.object_id <> ISNULL(OBJECT_ID(@own), 0)
                  AND t.name NOT LIKE '%Log%' AND t.name NOT LIKE '%Audit%' AND t.name NOT LIKE '%History%'
                  AND t.name NOT LIKE 'sys%'", con, tx))
            {
                cmd.Parameters.AddWithValue("@col", keyColumn);
                cmd.Parameters.AddWithValue("@own", "[" + schema + "].[" + name + "]");
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        candidates.Add(new[] { r.GetString(0), r.GetString(1), r.GetString(2) });
                }
            }

            foreach (string[] t in candidates)
            {
                if (ignoreTables != null && Array.Exists(ignoreTables, x =>
                        string.Equals(x, t[1], StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(x, t[0] + "." + t[1], StringComparison.OrdinalIgnoreCase)))
                    continue;
                try
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT TOP 1 1 FROM " + QuoteName(t[0]) + "." + QuoteName(t[1]) +
                        " WHERE CAST(" + QuoteName(t[2]) + " AS nvarchar(100)) = @id", con, tx))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        if (cmd.ExecuteScalar() != null) return t[0] + "." + t[1];
                    }
                }
                catch (SqlException)
                {
                    // তুলনা করা যায় না এমন টাইপ হলে ওই টেবিল বাদ
                }
            }
            return null;
        }

        private static string QuoteName(string name)
        {
            if (!Regex.IsMatch(name ?? "", @"^[A-Za-z0-9_]+$"))
                throw new ArgumentException("Invalid identifier: " + name);
            return "[" + name + "]";
        }

        private static string QuoteTable(string table)
        {
            if (!Regex.IsMatch(table ?? "", @"^[A-Za-z0-9_]+(\.[A-Za-z0-9_]+)?$"))
                throw new ArgumentException("Invalid table name: " + table);
            string[] p = table.Split('.');
            return p.Length == 2 ? "[" + p[0] + "].[" + p[1] + "]" : "[" + p[0] + "]";
        }

        // =====================================================================

        protected void Alert(string message)
        {
            string safe = (message ?? "").Replace("\\", "\\\\").Replace("'", "\\'")
                                         .Replace("\r", " ").Replace("\n", " ");
            ScriptManager.RegisterStartupScript(this, GetType(), "permAlert" + Guid.NewGuid().ToString("N"), "alert('" + safe + "');", true);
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