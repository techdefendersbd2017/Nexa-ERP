using Nexa_ERP.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.Procurement
{
    public partial class purchaseManager : Nexa_ERP.Security.SecurePage
    {
        SqlConnection con;
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();

        // ⚠ শুধু এই Role এই পেজে Purchase Manager বদলাতে পারবে — আপনার Admin Role Id বসান
        private const int AdminRoleId = 1;

        // ⚠ আপনার User টেবিল/ভিউ ও কলামের নাম এখানে বসান (AS এর পরের নাম বদলাবেন না)
        //    UserId = যে মান PurchaseManager.UserId তে সেভ হয়
        private const string UserSql =
            @"SELECT user_id   AS UserId,
                     username AS UserName,
                     full_name AS FullName
              FROM   dbo.View_User
              ORDER BY username";

        private string MyUserId
        {
            get { return Session["UserId"] != null ? Session["UserId"].ToString() : ""; }
        }

        private bool IsAdmin
        {
            get
            {
                int r;
                return Session["RoleId"] != null && int.TryParse(Session["RoleId"].ToString(), out r) && r == AdminRoleId;
            }
        }

        protected string StatusBadge(object v)
        {
            return (v != DBNull.Value && Convert.ToBoolean(v))
                ? "<span class='px-2 py-0.5 rounded-full text-xs font-medium bg-green-100 text-green-700'><i class='fa-solid fa-check'></i> Active</span>"
                : "<span class='px-2 py-0.5 rounded-full text-xs font-medium bg-red-100 text-red-700'><i class='fa-solid fa-ban'></i> Inactive</span>";
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsAdmin)
            {
                Response.Write("<div style='padding:20px;font-family:sans-serif;color:#991b1b'>Access denied. Only administrator can manage Purchase Managers.</div>");
                Response.End();
                return;
            }
            if (IsPostBack) return;

            LoadRoles();
            LoadUsers();
            LoadList();
        }

        private void LoadRoles()
        {
            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("SELECT role_id, role_name FROM dbo.View_Role ORDER BY role_name", con))
                {
                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    ddlRole.DataSource = dt;
                    ddlRole.DataTextField = "role_name";
                    ddlRole.DataValueField = "role_id";
                    ddlRole.DataBind();
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }
            ddlRole.Items.Insert(0, new ListItem("--Select Role--", ""));
        }

        private DataTable GetUsers()
        {
            DataTable dt = new DataTable();
            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand(UserSql, con))
                {
                    new SqlDataAdapter(cmd).Fill(dt);
                }
            }
            catch (Exception ex) { ShowAlert("User list load failed: " + Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }
            return dt;
        }

        private void LoadUsers()
        {
            ddlUser.Items.Clear();
            ddlUser.Items.Add(new ListItem("--Select User--", ""));

            foreach (DataRow r in GetUsers().Rows)
            {
                string id = r["UserId"].ToString().Trim();
                if (id.Length == 0 || ddlUser.Items.FindByValue(id) != null) continue;

                // Text = "UserName|Full Name|UserId"  (JavaScript এটা ভাগ করে দেখায়)
                string text = Clean(r["UserName"]) + "|" + Clean(r["FullName"]) + "|" + id;
                ddlUser.Items.Add(new ListItem(text, id));
            }
        }

        private static string Clean(object v)
        {
            return v.ToString().Replace("|", " ").Trim();
        }

        private void LoadList()
        {
            // User এর নাম দেখানোর জন্য
            var users = new Dictionary<string, DataRow>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow u in GetUsers().Rows)
                users[u["UserId"].ToString().Trim()] = u;

            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT m.ManagerId,
                             CASE WHEN m.UserId IS NOT NULL THEN 'User' ELSE 'Role' END AS PermType,
                             ISNULL(m.UserId, r.role_name) AS Target,
                             m.Remarks, m.IsActive
                      FROM   dbo.PurchaseManager m
                             LEFT JOIN dbo.View_Role r ON r.role_id = m.RoleId
                      ORDER BY CASE WHEN m.UserId IS NULL THEN 1 ELSE 0 END, ISNULL(m.UserId, r.role_name)", con))
                {
                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    // Target কলামে নাম বসানোর জন্য নতুন কলাম
                    dt.Columns.Add("SubText", typeof(string));
                    dt.Columns["Target"].ReadOnly = false;
                    dt.Columns["Target"].MaxLength = -1;

                    foreach (DataRow row in dt.Rows)
                    {
                        DataRow u;
                        if (row["PermType"].ToString() != "User") continue;

                        string id = row["Target"].ToString().Trim();
                        if (!users.TryGetValue(id, out u)) continue;

                        string userName = u["UserName"].ToString();
                        string fullName = u["FullName"].ToString();
                        row["Target"] = fullName.Length > 0 ? fullName : userName;
                        row["SubText"] = userName == id ? userName : userName + " · ID: " + id;
                    }

                    ListView1.DataSource = dt;
                    ListView1.DataBind();
                }
            }
            catch (SqlException ex) { if (ex.Number != 208) ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }
        }

        protected void rblType_Changed(object sender, EventArgs e)
        {
            bool byUser = rblType.SelectedValue == "U";
            pnlUser.Visible = byUser;
            pnlRole.Visible = !byUser;
        }

        // Edit মোডে ঐ সারি Update; নতুন হলে User/Role আগে থাকলে Update, না থাকলে Insert
        protected void btnSave_Click(object sender, EventArgs e)
        {
            string __mid = (hfManagerId.Value ?? "").Trim();
            if (!EnsureSave(__mid == "" || __mid == "0")) return;

            bool byUser = rblType.SelectedValue == "U";
            string user = ddlUser.SelectedValue;
            int roleId = 0;
            int managerId;
            int.TryParse(hfManagerId.Value, out managerId);

            if (byUser && user.Length == 0) { ShowAlert("Please select a User."); return; }
            if (!byUser && !int.TryParse(ddlRole.SelectedValue, out roleId)) { ShowAlert("Please select a Role."); return; }

            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand(
                    @"IF @Id > 0
                      BEGIN
                          IF EXISTS (SELECT 1 FROM dbo.PurchaseManager
                                     WHERE ManagerId <> @Id AND (UserId = @U OR RoleId = @Role))
                              SELECT 0;
                          ELSE
                          BEGIN
                              UPDATE dbo.PurchaseManager
                              SET    UserId = @U, RoleId = @Role, IsActive = @A, Remarks = @Rm
                              WHERE  ManagerId = @Id;
                              SELECT @@ROWCOUNT;
                          END
                      END
                      ELSE
                      BEGIN
                          IF EXISTS (SELECT 1 FROM dbo.PurchaseManager WHERE UserId = @U OR RoleId = @Role)
                              UPDATE dbo.PurchaseManager SET IsActive = @A, Remarks = @Rm
                              WHERE UserId = @U OR RoleId = @Role;
                          ELSE
                              INSERT dbo.PurchaseManager (UserId, RoleId, IsActive, Remarks, CreatedBy)
                              VALUES (@U, @Role, @A, @Rm, @By);
                          SELECT 1;
                      END", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = managerId;
                    cmd.Parameters.Add("@U", SqlDbType.NVarChar, 50).Value = byUser ? (object)user : DBNull.Value;
                    cmd.Parameters.Add("@Role", SqlDbType.Int).Value = byUser ? DBNull.Value : (object)roleId;
                    cmd.Parameters.Add("@A", SqlDbType.Bit).Value = chkActive.Checked;
                    cmd.Parameters.Add("@Rm", SqlDbType.NVarChar, 200).Value = txtRemarks.Text.Trim();
                    cmd.Parameters.Add("@By", SqlDbType.NVarChar, 50).Value = MyUserId;

                    if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                    {
                        ShowAlert("Not saved. This User/Role already exists in the list, or the record was removed.");
                        return;
                    }
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); return; }
            finally { CloseConnection(); }

            ClearForm();
            LoadList();
            ShowAlert("Purchase Manager saved.");
        }

        protected void btnClear_Click(object sender, EventArgs e) { ClearForm(); }

        private void ClearForm()
        {
            hfManagerId.Value = string.Empty;
            rblType.SelectedValue = "U";
            pnlUser.Visible = true; pnlRole.Visible = false;
            ddlUser.SelectedIndex = 0;
            txtRemarks.Text = string.Empty;
            ddlRole.SelectedIndex = 0;
            chkActive.Checked = true;
        }

        protected void ListView1_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "DelM")
            {
                if (!EnsureDelete()) return;
                try
                {
                    con = conn.openConnection();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.PurchaseManager WHERE ManagerId = @Id", con))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        cmd.ExecuteNonQuery();
                    }
                    if (hfManagerId.Value == id.ToString()) ClearForm();
                }
                catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
                finally { CloseConnection(); }
                LoadList();
            }
            else if (e.CommandName == "EditM")
            {
                try
                {
                    con = conn.openConnection();
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.PurchaseManager WHERE ManagerId = @Id", con))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        DataTable dt = new DataTable();
                        new SqlDataAdapter(cmd).Fill(dt);
                        if (dt.Rows.Count == 0) return;
                        DataRow r = dt.Rows[0];

                        ClearForm();
                        bool byUser = r["UserId"] != DBNull.Value;
                        hfManagerId.Value = id.ToString();
                        rblType.SelectedValue = byUser ? "U" : "R";
                        pnlUser.Visible = byUser; pnlRole.Visible = !byUser;

                        if (byUser)
                        {
                            string userId = r["UserId"].ToString().Trim();
                            // User লিস্টে না থাকলেও (বাতিল User) Edit করা যাবে
                            if (ddlUser.Items.FindByValue(userId) == null)
                                ddlUser.Items.Add(new ListItem(userId + "||" + userId, userId));
                            ddlUser.SelectedValue = userId;
                        }
                        else ddlRole.SelectedValue = r["RoleId"].ToString();

                        txtRemarks.Text = r["Remarks"] == DBNull.Value ? "" : r["Remarks"].ToString();
                        chkActive.Checked = Convert.ToBoolean(r["IsActive"]);
                    }
                }
                catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
                finally { CloseConnection(); }
            }
        }

        private void CloseConnection()
        {
            if (con != null && con.State == ConnectionState.Open) con.Close();
        }

        private void ShowAlert(string message)
        {
            string safe = (message ?? string.Empty).Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ");
            ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), "alert('" + safe + "');", true);
        }
    }
}
