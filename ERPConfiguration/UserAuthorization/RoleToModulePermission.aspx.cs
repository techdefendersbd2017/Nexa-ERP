using Nexa_ERP.Connection;
using Nexa_ERP.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web.UI.WebControls;

namespace Nexa_ERP.ERPConfiguration.UserAuthorization
{
    public partial class RoleToModulePermission : System.Web.UI.Page
    {
        // এই ব্রাঞ্চকে দেওয়া সক্রিয় ফর্ম, সাথে Branch+Role-এর বর্তমান পারমিশন
        private const string TreeSql = @"
            SELECT m.Module_ID, m.Module_Name, mn.Menu_ID, mn.Menu_Name, f.Form_ID, f.Form_Name, f.Form_Url,
                   CAST(ISNULL(ma.Permission_Status,0) AS int) AS Mod_On,
                   CAST(ISNULL(mp.Permission_Status,0) AS int) AS Menu_On,
                   CAST(ISNULL(p.Form_Permission,0) AS int)   AS Form_On,
                   CAST(ISNULL(p.Add_Permission,0) AS int)    AS Add_On,
                   CAST(ISNULL(p.Edit_Permission,0) AS int)   AS Edit_On,
                   CAST(ISNULL(p.Delete_Permission,0) AS int) AS Del_On
            FROM Branch_Form_Permission bf
            INNER JOIN Form_Information f ON f.Form_ID = bf.Form_ID AND f.Is_Active = 1
            INNER JOIN Menu_Information mn ON mn.Menu_ID = TRY_CONVERT(bigint, f.Menu_ID) AND mn.Is_Active = 1
            INNER JOIN Module_Information m ON m.Module_ID = TRY_CONVERT(bigint, mn.Module_ID) AND m.is_Active = 1
            LEFT JOIN User_Module_Access_Information ma
                   ON ma.Branch_ID=@B AND ma.Role_ID=@R AND ma.Module_ID=m.Module_ID
            LEFT JOIN Role_Menu_Permission mp ON mp.Branch_ID=@B AND mp.Role_ID=@R AND mp.Menu_ID=mn.Menu_ID
            LEFT JOIN RoleBasedPermission p ON p.Branch_ID=@B AND p.Role_ID=@R AND p.Form_ID=f.Form_ID
            WHERE bf.Branch_ID=@B
            ORDER BY m.SortingNo, m.Module_ID, mn.SortingNo, mn.Menu_ID, f.SortingNo, f.Form_ID";

        private const string ReportSql = @"
            SELECT r.Report_ID, r.Report_Name, r.Form_ID, TRY_CONVERT(bigint, r.Menu_ID) AS Menu_ID,
                   CAST(CASE WHEN rp.Report_ID IS NULL THEN 0 ELSE 1 END AS int) AS Rpt_On
            FROM Report_Information r
            LEFT JOIN Role_Report_Permission rp ON rp.Report_ID=r.Report_ID AND rp.Branch_ID=@B AND rp.Role_ID=@R
            WHERE r.is_active=1
            ORDER BY r.SortingNo, r.Report_Name";

        private static readonly string[] DeveloperPages =
        {
            "ERPConfiguration/UserAuthorization/BranchMenuPermission.aspx",
            "ERPConfiguration/UserAuthorization/DeveloperUser.aspx"
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            btnSave.Visible = CanSave();
            if (IsPostBack) return;

            try
            {
                Bind(ddlBranch, ManageableBranches(), "Branch_Name", "Branch_ID");
                Bind(ddlRole, AccessControl.Table(
                    "SELECT role_id, role_name FROM roles WHERE ISNULL(is_active,1)=1 ORDER BY role_name"),
                    "role_name", "role_id");
            }
            catch (SqlException ex) { ShowSqlError("Branch / Role load করা যায়নি।", ex); }
        }

        private bool CanSave()
        {
            if (BranchMenuGuard.IsDeveloper(Session["User_ID"])) return true;
            FormAccess a = AccessControl.CurrentPage();
            return a.Add || a.Edit;
        }

        private DataTable ManageableBranches()
        {
            if (BranchMenuGuard.IsDeveloper(Session["User_ID"]))
                return AccessControl.Table(
                    "SELECT Branch_ID, Branch_Name FROM Branch_Information WHERE Is_Active=1 ORDER BY Branch_Name");
            return BranchContext.GetAllowedBranches(AccessControl.UserId);
        }

        private static void Bind(DropDownList ddl, DataTable data, string text, string value)
        {
            ddl.DataSource = data;
            ddl.DataTextField = text;
            ddl.DataValueField = value;
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));
        }

        private bool IsValidSelection(int branchId, int roleId)
        {
            return branchId > 0 && roleId > 0
                && ManageableBranches().Rows.Cast<DataRow>().Any(r => Convert.ToInt32(r["Branch_ID"]) == branchId)
                && AccessControl.Scalar("SELECT COUNT(*) FROM roles WHERE role_id=@R AND ISNULL(is_active,1)=1",
                       new SqlParameter("@R", roleId)) > 0;
        }

        private static List<DataRow> LoadRows(string sql, int branchId, int roleId)
        {
            return AccessControl.Table(sql, new SqlParameter("@B", branchId), new SqlParameter("@R", roleId))
                .Rows.Cast<DataRow>().ToList();
        }

        private static List<DataRow> LoadForms(int branchId, int roleId)
        {
            return LoadRows(TreeSql, branchId, roleId)
                .Where(r => !DeveloperPages.Any(p =>
                    AccessControl.Same(AccessControl.Normalize(Convert.ToString(r["Form_Url"])), p)))
                .ToList();
        }

        protected void btnLoad_Click(object sender, EventArgs e)
        {
            int branchId, roleId;
            int.TryParse(ddlBranch.SelectedValue, out branchId);
            int.TryParse(ddlRole.SelectedValue, out roleId);

            try
            {
                if (!IsValidSelection(branchId, roleId))
                {
                    pnlMatrix.Visible = false;
                    ShowMessage("Please select a branch and a role.", "warning");
                    return;
                }

                ViewState["Branch"] = branchId;
                ViewState["Role"] = roleId;
                BindTree(branchId, roleId);
            }
            catch (SqlException ex)
            {
                pnlMatrix.Visible = false;
                ShowSqlError("Permission load করা যায়নি।", ex);
            }
        }

        private void BindTree(int branchId, int roleId)
        {
            List<DataRow> forms = LoadForms(branchId, roleId);
            List<DataRow> reports = LoadRows(ReportSql, branchId, roleId);
            var html = new StringBuilder();

            foreach (var module in forms.GroupBy(r => Convert.ToInt64(r["Module_ID"])))
            {
                string modId = "mod_" + module.Key;
                OpenNode(html, modId, "mod", module.Key, module.First()["Module_Name"], null, "Mod_On", module.First());

                foreach (var menu in module.GroupBy(r => Convert.ToInt64(r["Menu_ID"])))
                {
                    string menuId = "menu_" + menu.Key;
                    OpenNode(html, menuId, "menu", menu.Key, menu.First()["Menu_Name"], modId, "Menu_On", menu.First());

                    foreach (DataRow f in menu)
                    {
                        long id = Convert.ToInt64(f["Form_ID"]);
                        string formId = "form_" + id;
                        html.AppendFormat("<div class='leaf' data-node='1' data-name='{0}'><span class='name'>",
                            Server.HtmlEncode(f["Form_Name"].ToString()));
                        Box(html, formId, "form", id, menuId, Flag(f, "Form_On"), "form", f["Form_Name"].ToString());
                        html.Append("</span>");
                        Box(html, "add_" + id, "add", id, formId, Flag(f, "Add_On"), null, "Add");
                        Box(html, "edit_" + id, "edit", id, formId, Flag(f, "Edit_On"), null, "Edit");
                        Box(html, "del_" + id, "del", id, formId, Flag(f, "Del_On"), null, "Delete");

                        var own = reports.Where(r => r["Form_ID"] != DBNull.Value && Convert.ToInt64(r["Form_ID"]) == id).ToList();
                        if (own.Count > 0) ReportBoxes(html, own, formId);
                        html.Append("</div>");
                    }

                    // Form ছাড়া রিপোর্ট সরাসরি মেনুর নিচে
                    var menuReports = reports.Where(r => r["Form_ID"] == DBNull.Value &&
                        r["Menu_ID"] != DBNull.Value && Convert.ToInt64(r["Menu_ID"]) == menu.Key).ToList();
                    if (menuReports.Count > 0)
                    {
                        html.Append("<div class='leaf' data-node='1' data-name='report'>");
                        ReportBoxes(html, menuReports, menuId);
                        html.Append("</div>");
                    }
                    html.Append("</div></details>");
                }
                html.Append("</div></details>");
            }

            if (forms.Count == 0)
                html.Append("<div class='alert alert-warning'>এই ব্রাঞ্চকে কোনো ফর্ম দেওয়া হয়নি। আগে Branch Menu Permission দিন।</div>");

            ltrTree.Text = html.ToString();
            lblLoaded.Text = Server.HtmlEncode("Editing only: Branch = " + ddlBranch.SelectedItem.Text +
                                               ", Role = " + ddlRole.SelectedItem.Text);
            pnlMatrix.Visible = true;
        }

        private void OpenNode(StringBuilder html, string domId, string name, long value, object text,
                              string parent, string flag, DataRow row)
        {
            html.AppendFormat("<details class='node' data-node='1' data-name='{0}'><summary>",
                Server.HtmlEncode(text.ToString()));
            Box(html, domId, name, value, parent, Flag(row, flag), name, text.ToString());
            html.Append("</summary><div class='children'>");
        }

        private void ReportBoxes(StringBuilder html, List<DataRow> reports, string parent)
        {
            html.Append("<div class='reports'>Reports: ");
            foreach (DataRow r in reports)
            {
                long id = Convert.ToInt64(r["Report_ID"]);
                Box(html, "rpt_" + id, "rpt", id, parent, Flag(r, "Rpt_On"), null, r["Report_Name"].ToString());
            }
            html.Append("</div>");
        }

        private void Box(StringBuilder html, string domId, string name, long value, string parent,
                         bool isChecked, string level, string text)
        {
            html.AppendFormat(
                "<label class='me-3'><input type='checkbox' class='form-check-input me-1' id='{0}' name='{1}' value='{2}'{3}{4}{5} />{6}</label>",
                domId, name, value,
                parent == null ? "" : " data-parent='" + parent + "'",
                level == null ? "" : " data-level='" + level + "'",
                isChecked ? " checked" : "",
                Server.HtmlEncode(text));
        }

        private static bool Flag(DataRow row, string column)
        {
            return Convert.ToInt32(row[column]) == 1;
        }

        private HashSet<long> Posted(string name)
        {
            var set = new HashSet<long>();
            foreach (string s in Request.Form.GetValues(name) ?? new string[0])
            {
                long n;
                if (long.TryParse(s, out n)) set.Add(n);
            }
            return set;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!CanSave())
            {
                ShowMessage("You do not have permission to save.", "danger");
                return;
            }

            int branchId = Convert.ToInt32(ViewState["Branch"] ?? 0);
            int roleId = Convert.ToInt32(ViewState["Role"] ?? 0);
            if (!IsValidSelection(branchId, roleId) ||
                ddlBranch.SelectedValue != branchId.ToString() || ddlRole.SelectedValue != roleId.ToString())
            {
                pnlMatrix.Visible = false;
                ShowMessage("Branch বা Role বদলেছে। আবার Load Permission চাপুন।", "warning");
                return;
            }

            // Server-side parent-child যাচাই: ব্রাঞ্চের তালিকার বাইরের বা বন্ধ parent-এর কিছু সেভ হবে না
            List<DataRow> tree = LoadForms(branchId, roleId);
            var modules = Posted("mod");
            modules.IntersectWith(tree.Select(r => Convert.ToInt64(r["Module_ID"])));

            var menuTicks = Posted("menu");
            var menus = new HashSet<long>(tree
                .Where(r => modules.Contains(Convert.ToInt64(r["Module_ID"])) && menuTicks.Contains(Convert.ToInt64(r["Menu_ID"])))
                .Select(r => Convert.ToInt64(r["Menu_ID"])));

            var formTicks = Posted("form");
            var forms = new HashSet<long>(tree
                .Where(r => menus.Contains(Convert.ToInt64(r["Menu_ID"])) && formTicks.Contains(Convert.ToInt64(r["Form_ID"])))
                .Select(r => Convert.ToInt64(r["Form_ID"])));

            var reportTicks = Posted("rpt");
            var reports = LoadRows(ReportSql, branchId, roleId)
                .Where(r => reportTicks.Contains(Convert.ToInt64(r["Report_ID"])) &&
                            (r["Form_ID"] != DBNull.Value
                                ? forms.Contains(Convert.ToInt64(r["Form_ID"]))
                                : r["Menu_ID"] != DBNull.Value && menus.Contains(Convert.ToInt64(r["Menu_ID"]))))
                .Select(r => Convert.ToInt64(r["Report_ID"]))
                .ToList();

            var adds = Posted("add");
            var edits = Posted("edit");
            var deletes = Posted("del");

            try
            {
                using (SqlConnection con = new Database_Connection().openConnection())
                using (SqlTransaction tx = con.BeginTransaction(IsolationLevel.Serializable))
                {
                    Action<string, long, bool, bool, bool> run = (sql, id, a, ed, d) =>
                    {
                        using (var cmd = new SqlCommand(sql, con, tx))
                        {
                            cmd.Parameters.Add("@B", SqlDbType.Int).Value = branchId;
                            cmd.Parameters.Add("@R", SqlDbType.BigInt).Value = roleId;
                            cmd.Parameters.Add("@Id", SqlDbType.BigInt).Value = id;
                            cmd.Parameters.Add("@A", SqlDbType.Bit).Value = a;
                            cmd.Parameters.Add("@E", SqlDbType.Bit).Value = ed;
                            cmd.Parameters.Add("@D", SqlDbType.Bit).Value = d;
                            cmd.ExecuteNonQuery();
                        }
                    };

                    // শুধু এই Branch + Role; অন্য ব্রাঞ্চের রেকর্ডে হাত পড়ে না
                    foreach (string table in new[] { "User_Module_Access_Information", "Role_Menu_Permission",
                                                     "RoleBasedPermission", "Role_Report_Permission" })
                        run("DELETE FROM dbo." + table + " WHERE Branch_ID=@B AND Role_ID=@R", 0, false, false, false);

                    foreach (long id in modules)
                        run(@"INSERT INTO User_Module_Access_Information (Branch_ID, Role_ID, Module_ID, Module_Name, Permission_Status)
                              SELECT TOP 1 @B, @R, Module_ID, Module_Name, 1 FROM Module_Information WHERE Module_ID=@Id",
                            id, false, false, false);

                    foreach (long id in menus)
                        run("INSERT INTO Role_Menu_Permission (Branch_ID, Role_ID, Menu_ID, Permission_Status) VALUES (@B,@R,@Id,1)",
                            id, false, false, false);

                    foreach (long id in forms)
                        run(@"INSERT INTO RoleBasedPermission (Branch_ID, Role_ID, Form_ID, Form_Permission, View_Permission,
                                                               Add_Permission, Edit_Permission, Delete_Permission)
                              VALUES (@B,@R,@Id,1,1,@A,@E,@D)",
                            id, adds.Contains(id), edits.Contains(id), deletes.Contains(id));

                    foreach (long id in reports)
                        run("INSERT INTO Role_Report_Permission (Branch_ID, Role_ID, Report_ID) VALUES (@B,@R,@Id)",
                            id, false, false, false);

                    tx.Commit();
                }
                BindTree(branchId, roleId);
                ShowMessage("Save Successfully!", "success");
            }
            catch (SqlException ex)
            {
                // transaction rollback হয়েছে; আসল কারণটি দেখানো হয়
                ShowSqlError("Save failed. No change was made.", ex);
            }
        }

        // আসল SQL error শুধু Developer দেখবে
        private void ShowSqlError(string text, SqlException ex)
        {
            System.Diagnostics.Trace.TraceError(ex.ToString());
            if (IsDeveloperSafe(Session["User_ID"]))
                text += " SQL " + ex.Number + " (" + ex.Procedure + "): " + ex.Message;
            ShowMessage(text, "danger");
        }

        private static bool IsDeveloperSafe(object userId)
        {
            try { return BranchMenuGuard.IsDeveloper(userId); }
            catch (SqlException) { return false; }
        }

        private void ShowMessage(string text, string type)
        {
            lblMessage.CssClass = "alert alert-" + type + " d-block mt-3 mb-0";
            lblMessage.Text = Server.HtmlEncode(text);
        }
    }
}
