using Nexa_ERP.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.Inventory.InventoryConfiguration
{
    public partial class StorePermission : System.Web.UI.Page
    {
        SqlConnection con;
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();

        // ⚠ শুধু এই Role এই পেজে Permission বদলাতে পারবে — আপনার Admin Role Id বসান
        private const int AdminRoleId = 1;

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

        protected string Yes(object v)
        {
            return (v != DBNull.Value && Convert.ToBoolean(v)) ? "<i class='fa-solid fa-check text-green-600'></i>" : "<i class='fa-solid fa-xmark text-gray-300'></i>";
        }

        // CSRF সুরক্ষা: ViewState-কে বর্তমান Session-এর সাথে বেঁধে দেওয়া
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            ViewStateUserKey = Session.SessionID;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsAdmin)
            {
                Response.Write("<div style='padding:20px;font-family:sans-serif;color:#991b1b'>Access denied. Only administrator can manage Store Permission.</div>");
                Response.End();
                return;
            }
            if (IsPostBack) return;

            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("SELECT StoreId, StoreName FROM dbo.CrateStore ORDER BY StoreName", con))
                {
                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    ddlStore.DataSource = dt;
                    ddlStore.DataTextField = "StoreName";
                    ddlStore.DataValueField = "StoreId";
                    ddlStore.DataBind();
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }
            ddlStore.Items.Insert(0, new ListItem("--Select Store--", ""));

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

            LoadList();
        }

        private void LoadList()
        {
            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT p.PermissionId,
                             CASE WHEN p.UserId IS NOT NULL THEN 'User' ELSE 'Role' END AS PermType,
                             ISNULL(ISNULL(u.username, p.UserId), r.role_name) AS Target,
                             s.StoreName, p.CanRequisition, p.CanReceive, p.CanIssue, p.IsActive
                      FROM   dbo.StorePermission p
                             LEFT JOIN dbo.CrateStore s ON s.StoreId = p.StoreId
                             LEFT JOIN dbo.View_Role  r ON r.role_id = p.RoleId
                             LEFT JOIN dbo.View_User  u ON CONVERT(NVARCHAR(50), u.user_id) = p.UserId
                      ORDER BY CASE WHEN p.UserId IS NULL THEN 1 ELSE 0 END, ISNULL(ISNULL(u.username, p.UserId), r.role_name), s.StoreName", con))
                {
                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    ListView1.DataSource = dt;
                    ListView1.DataBind();
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }
        }

        protected void rblType_Changed(object sender, EventArgs e)
        {
            bool byUser = rblType.SelectedValue == "U";
            pnlUser.Visible = byUser;
            pnlRole.Visible = !byUser;
        }

        // Insert + Update একসাথে (User/Role + Store জোড়া থাকলে Update, না থাকলে Insert)
        protected void btnSave_Click(object sender, EventArgs e)
        {
            bool byUser = rblType.SelectedValue == "U";
            string user = txtUserId.Text.Trim();
            int roleId, storeId;

            if (byUser && user.Length == 0) { ShowAlert("User Id is required."); return; }
            if (!byUser && !int.TryParse(ddlRole.SelectedValue, out roleId)) { ShowAlert("Please select a Role."); return; }
            if (!int.TryParse(ddlStore.SelectedValue, out storeId)) { ShowAlert("Please select a Store."); return; }
            int.TryParse(ddlRole.SelectedValue, out roleId);

            int editId;
            int.TryParse(hfPermissionId.Value, out editId);

            try
            {
                con = conn.openConnection();

                // Permission মিলানো হয় numeric user_id দিয়ে, তাই username দিলে id-তে রূপান্তর
                if (byUser)
                {
                    user = ResolveUserId(user);
                    if (user == null) { ShowAlert("User not found."); return; }
                }

                using (SqlCommand cmd = new SqlCommand(
                    @"IF @Id > 0 AND EXISTS (SELECT 1 FROM dbo.StorePermission WHERE PermissionId = @Id)
                          UPDATE dbo.StorePermission
                          SET UserId = @U, RoleId = @Role, StoreId = @S,
                              CanRequisition = @Q, CanReceive = @R, CanIssue = @I, IsActive = @A
                          WHERE PermissionId = @Id
                      ELSE IF EXISTS (SELECT 1 FROM dbo.StorePermission
                                 WHERE StoreId = @S AND ((@U IS NOT NULL AND UserId = @U) OR (@Role IS NOT NULL AND RoleId = @Role)))
                          UPDATE dbo.StorePermission
                          SET CanRequisition = @Q, CanReceive = @R, CanIssue = @I, IsActive = @A
                          WHERE StoreId = @S AND ((@U IS NOT NULL AND UserId = @U) OR (@Role IS NOT NULL AND RoleId = @Role))
                      ELSE
                          INSERT dbo.StorePermission (UserId, RoleId, StoreId, CanRequisition, CanReceive, CanIssue, IsActive, CreatedBy)
                          VALUES (@U, @Role, @S, @Q, @R, @I, @A, @By)", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = editId;
                    cmd.Parameters.Add("@U", SqlDbType.NVarChar, 50).Value = byUser ? (object)user : DBNull.Value;
                    cmd.Parameters.Add("@Role", SqlDbType.Int).Value = byUser ? DBNull.Value : (object)roleId;
                    cmd.Parameters.Add("@S", SqlDbType.Int).Value = storeId;
                    cmd.Parameters.Add("@Q", SqlDbType.Bit).Value = chkReq.Checked;
                    cmd.Parameters.Add("@R", SqlDbType.Bit).Value = chkRcv.Checked;
                    cmd.Parameters.Add("@I", SqlDbType.Bit).Value = chkIss.Checked;
                    cmd.Parameters.Add("@A", SqlDbType.Bit).Value = chkActive.Checked;
                    cmd.Parameters.Add("@By", SqlDbType.NVarChar, 50).Value = MyUserId;
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                ShowAlert("Permission already exists for this User/Role and Store. Edit that row instead.");
                return;
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); return; }
            finally { CloseConnection(); }

            ClearForm();
            LoadList();
            ShowAlert("Permission saved.");
        }

        // user_id বা username দুটোই গ্রহণ করে; না পেলে null
        private string ResolveUserId(string input)
        {
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT TOP 1 CONVERT(NVARCHAR(50), user_id) FROM dbo.View_User
                  WHERE CONVERT(NVARCHAR(50), user_id) = @V OR username = @V
                  ORDER BY CASE WHEN CONVERT(NVARCHAR(50), user_id) = @V THEN 0 ELSE 1 END", con))
            {
                cmd.Parameters.Add("@V", SqlDbType.NVarChar, 50).Value = input;
                return cmd.ExecuteScalar() as string;
            }
        }

        protected void btnClear_Click(object sender, EventArgs e) { ClearForm(); }

        private void ClearForm()
        {
            hfPermissionId.Value = string.Empty;
            rblType.SelectedValue = "R";
            pnlRole.Visible = true; pnlUser.Visible = false;
            txtUserId.Text = string.Empty;
            ddlRole.SelectedIndex = 0;
            ddlStore.SelectedIndex = 0;
            chkReq.Checked = true; chkRcv.Checked = false; chkIss.Checked = false; chkActive.Checked = true;
        }

        protected void ListView1_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "DelP")
            {
                try
                {
                    con = conn.openConnection();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.StorePermission WHERE PermissionId = @Id", con))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
                finally { CloseConnection(); }
                LoadList();
            }
            else if (e.CommandName == "EditP")
            {
                try
                {
                    con = conn.openConnection();
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.StorePermission WHERE PermissionId = @Id", con))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        DataTable dt = new DataTable();
                        new SqlDataAdapter(cmd).Fill(dt);
                        if (dt.Rows.Count == 0) return;
                        DataRow r = dt.Rows[0];
                        hfPermissionId.Value = id.ToString();
                        bool byUser = r["UserId"] != DBNull.Value;
                        rblType.SelectedValue = byUser ? "U" : "R";
                        pnlUser.Visible = byUser; pnlRole.Visible = !byUser;
                        txtUserId.Text = byUser ? r["UserId"].ToString() : "";
                        if (!byUser) ddlRole.SelectedValue = r["RoleId"].ToString();
                        ddlStore.SelectedValue = r["StoreId"].ToString();
                        chkReq.Checked = Convert.ToBoolean(r["CanRequisition"]);
                        chkRcv.Checked = Convert.ToBoolean(r["CanReceive"]);
                        chkIss.Checked = Convert.ToBoolean(r["CanIssue"]);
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