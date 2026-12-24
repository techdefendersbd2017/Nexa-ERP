using Nexa_ERP.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.MasterConfiguration.ApprovalLayerSetup
{
    public partial class purchaseRequisitionApprovalSetup : Nexa_ERP.Security.SecurePage
    {
        SqlConnection con;
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();

        // ⚠ আপনার User টেবিল/ভিউ ও কলামের নাম (purchaseManager পেজের মতোই)
        //    UserId = যে মান PRApprovalLayer.UserId তে সেভ হয়
        private const string UserSql =
            @"SELECT user_id   AS UserId,
                     username  AS UserName,
                     full_name AS FullName
              FROM   dbo.View_User
              ORDER BY username";

        // একটি Department এ সর্বোচ্চ কতটি Level রাখা যাবে
        private const int MaxLevels = 4;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            if (Session["UserId"] != null)
                hfUserId.Value = Session["UserId"].ToString();

            // ⚠ Department টেবিলের নাম মিলিয়ে নিন
            BindDropDown(ddlDepartment,
                "SELECT DepartmentId, DepartmentName FROM dbo.Department ORDER BY DepartmentName",
                "DepartmentName", "DepartmentId", "--Select Department--");

            BindDropDown(ddlRole,
                "SELECT role_id AS RoleId, role_name AS RoleName FROM dbo.View_Role WHERE is_active = 1 ORDER BY role_name",
                "RoleName", "RoleId", "--Select Role--");

            LoadUsers();
            LoadLayers();
            LoadSummary();
        }

        protected void ddlDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadLayers();
        }

        protected void rblType_Changed(object sender, EventArgs e)
        {
            bool byUser = rblType.SelectedValue == "U";
            pnlUser.Visible = byUser;
            pnlRole.Visible = !byUser;
        }

        // =============================================================
        //  Users
        // =============================================================
        private DataTable GetUsers()
        {
            DataTable dt = new DataTable();
            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand(UserSql, con))
                    new SqlDataAdapter(cmd).Fill(dt);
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
                ddlUser.Items.Add(new ListItem(Clean(r["UserName"]) + "|" + Clean(r["FullName"]) + "|" + id, id));
            }
        }

        private static string Clean(object v)
        {
            return Convert.ToString(v).Replace("|", " ").Trim();
        }

        // =============================================================
        //  Layer List (নির্বাচিত Department)
        // =============================================================
        private int? SelectedDepartment()
        {
            int id;
            return int.TryParse(ddlDepartment.SelectedValue, out id) ? (int?)id : null;
        }

        private DataTable GetLayers(int dept)
        {
            DataTable dt = new DataTable();
            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT l.LayerId, l.LevelNo, l.RoleId, l.UserId, r.role_name AS RoleName
                      FROM   dbo.PRApprovalLayer l
                             LEFT JOIN dbo.View_Role r ON r.role_id = l.RoleId
                      WHERE  l.DepartmentId = @C
                      ORDER BY l.LevelNo, l.LayerId", con))
                {
                    cmd.Parameters.Add("@C", SqlDbType.Int).Value = dept;
                    new SqlDataAdapter(cmd).Fill(dt);
                }
            }
            catch (SqlException ex) { if (ex.Number != 208) ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }

            // দেখানোর জন্য Type / Name / SubText
            dt.Columns.Add("ApproverType", typeof(string));
            dt.Columns.Add("ApproverName", typeof(string));
            dt.Columns.Add("SubText", typeof(string));

            dt.Columns.Add("IsFirst", typeof(bool));
            int prevLv = int.MinValue;

            Dictionary<string, DataRow> users = null;
            foreach (DataRow row in dt.Rows)
            {
                int curLv = Convert.ToInt32(row["LevelNo"]);
                row["IsFirst"] = curLv != prevLv;
                prevLv = curLv;

                if (row["UserId"] == DBNull.Value)
                {
                    row["ApproverType"] = "Role";
                    row["ApproverName"] = row["RoleName"] == DBNull.Value ? "?" : row["RoleName"].ToString();
                    row["SubText"] = "";
                    continue;
                }

                if (users == null)
                {
                    users = new Dictionary<string, DataRow>(StringComparer.OrdinalIgnoreCase);
                    foreach (DataRow u in GetUsers().Rows)
                        users[u["UserId"].ToString().Trim()] = u;
                }

                string id = row["UserId"].ToString().Trim();
                row["ApproverType"] = "User";
                DataRow ur;
                if (users.TryGetValue(id, out ur))
                {
                    string userName = ur["UserName"].ToString();
                    string fullName = ur["FullName"].ToString();
                    row["ApproverName"] = fullName.Length > 0 ? fullName : userName;
                    row["SubText"] = userName == id ? userName : userName + " · ID: " + id;
                }
                else
                {
                    row["ApproverName"] = id;
                    row["SubText"] = "User not found";
                }
            }

            // শেষ Level = Final (শুধু দেখানোর জন্য; Approve এর সময় MAX(LevelNo) থেকেই নির্ধারিত হবে)
            dt.Columns.Add("IsFinal", typeof(bool));
            int maxLv = 0;
            foreach (DataRow row in dt.Rows) maxLv = Math.Max(maxLv, Convert.ToInt32(row["LevelNo"]));
            foreach (DataRow row in dt.Rows) row["IsFinal"] = Convert.ToInt32(row["LevelNo"]) == maxLv;

            return dt;
        }

        private void LoadLayers()
        {
            int? dept = SelectedDepartment();
            DataTable dt = dept == null ? new DataTable() : GetLayers(dept.Value);
            ListView1.DataSource = dt;
            ListView1.DataBind();
            BindLevelDropDown(dt);
        }

        // "Add To" : New Level + বিদ্যমান Level গুলো
        private void BindLevelDropDown(DataTable dt)
        {
            ddlLevel.Items.Clear();

            HashSet<int> seen = new HashSet<int>();
            List<ListItem> existing = new List<ListItem>();
            foreach (DataRow r in dt.Rows)
            {
                int lv = Convert.ToInt32(r["LevelNo"]);
                if (seen.Add(lv)) existing.Add(new ListItem("Level " + lv, lv.ToString()));
            }

            // সর্বোচ্চ Level এ পৌঁছালে "New Level" দেখানো হবে না
            if (existing.Count < MaxLevels)
                ddlLevel.Items.Add(new ListItem("New Level", ""));
            foreach (ListItem li in existing) ddlLevel.Items.Add(li);
        }

        // =============================================================
        //  সব Department এর সারাংশ  (Chain: A / B (একই Level, যেকোনো একজন) > C > ...)
        // =============================================================
        private void LoadSummary()
        {
            DataTable dt = new DataTable();
            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT d.DepartmentId, d.DepartmentName,
                             (SELECT COUNT(DISTINCT l.LevelNo) FROM dbo.PRApprovalLayer l WHERE l.DepartmentId = d.DepartmentId) AS TotalLevels,
                             STUFF((SELECT ' > ' +
                                           STUFF((SELECT ' / ' +
                                                         CASE WHEN l.UserId IS NOT NULL
                                                              THEN ISNULL(NULLIF(u.full_name, N''), ISNULL(u.username, l.UserId)) + N' (User)'
                                                              ELSE ISNULL(r.role_name, N'?') + N' (Role)' END
                                                  FROM   dbo.PRApprovalLayer l
                                                         LEFT JOIN dbo.View_Role r ON r.role_id = l.RoleId
                                                         LEFT JOIN dbo.View_User u
                                                                ON CAST(u.user_id AS NVARCHAR(50)) COLLATE DATABASE_DEFAULT = l.UserId COLLATE DATABASE_DEFAULT
                                                  WHERE  l.DepartmentId = d.DepartmentId AND l.LevelNo = lv.LevelNo
                                                  ORDER BY l.LayerId
                                                  FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 3, '')
                                    FROM   (SELECT DISTINCT LevelNo FROM dbo.PRApprovalLayer WHERE DepartmentId = d.DepartmentId) lv
                                    ORDER BY lv.LevelNo
                                    FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 3, '') AS Chain
                      FROM   dbo.Department d
                      ORDER BY d.DepartmentName", con))
                {
                    new SqlDataAdapter(cmd).Fill(dt);
                }
            }
            catch (SqlException ex) { if (ex.Number != 208) ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }

            ListView2.DataSource = dt;
            ListView2.DataBind();
        }

        protected void ListView2_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            if (e.CommandName != "Configure") return;

            ListItem li = ddlDepartment.Items.FindByValue(e.CommandArgument.ToString());
            if (li == null) return;

            ddlDepartment.ClearSelection();
            li.Selected = true;
            LoadLayers();
        }

        // =============================================================
        //  Add  —  New Level (শেষে) অথবা বিদ্যমান Level এ (Role অথবা User)
        // =============================================================
        protected void btnAddLayer_Click(object sender, EventArgs e)
        {
            if (!EnsureAdd()) return;

            int? dept = SelectedDepartment();
            bool byUser = rblType.SelectedValue == "U";
            string user = ddlUser.SelectedValue;
            int roleId = 0;

            if (dept == null) { ShowAlert("Please select a department."); return; }
            if (byUser && user.Length == 0) { ShowAlert("Please select a user."); return; }
            if (!byUser && !int.TryParse(ddlRole.SelectedValue, out roleId)) { ShowAlert("Please select a role."); return; }

            int chosenLevel;
            object pLevel = int.TryParse(ddlLevel.SelectedValue, out chosenLevel) ? (object)chosenLevel : DBNull.Value;
            string keepLevel = ddlLevel.SelectedValue;

            object pUser = byUser ? (object)user : DBNull.Value;
            object pRole = byUser ? DBNull.Value : (object)roleId;

            try
            {
                con = conn.openConnection();

                using (SqlCommand chk = new SqlCommand(
                    @"SELECT COUNT(*) FROM dbo.PRApprovalLayer
                      WHERE DepartmentId = @C
                        AND ((@R IS NOT NULL AND RoleId = @R) OR (@UID IS NOT NULL AND UserId = @UID))", con))
                {
                    chk.Parameters.Add("@C", SqlDbType.Int).Value = dept;
                    chk.Parameters.Add("@R", SqlDbType.Int).Value = pRole;
                    chk.Parameters.Add("@UID", SqlDbType.NVarChar, 50).Value = pUser;
                    if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
                    {
                        ShowAlert(byUser ? "This user is already added for this department."
                                         : "This role is already added for this department.");
                        return;
                    }
                }

                if (pLevel == DBNull.Value)
                {
                    using (SqlCommand mc = new SqlCommand(
                        "SELECT COUNT(DISTINCT LevelNo) FROM dbo.PRApprovalLayer WHERE DepartmentId = @C", con))
                    {
                        mc.Parameters.Add("@C", SqlDbType.Int).Value = dept;
                        if (Convert.ToInt32(mc.ExecuteScalar()) >= MaxLevels)
                        {
                            ShowAlert("Maximum " + MaxLevels + " levels are allowed. Select an existing level in 'Add To'.");
                            return;
                        }
                    }
                }

                if (pLevel != DBNull.Value)
                {
                    using (SqlCommand lc = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.PRApprovalLayer WHERE DepartmentId = @C AND LevelNo = @LV", con))
                    {
                        lc.Parameters.Add("@C", SqlDbType.Int).Value = dept;
                        lc.Parameters.Add("@LV", SqlDbType.Int).Value = pLevel;
                        if (Convert.ToInt32(lc.ExecuteScalar()) == 0)
                        {
                            ShowAlert("The selected level no longer exists.");
                            return;
                        }
                    }
                }

                using (SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO dbo.PRApprovalLayer (DepartmentId, LevelNo, RoleId, UserId, CreatedBy)
                      SELECT @C, ISNULL(@LV, ISNULL(MAX(LevelNo), 0) + 1), @R, @UID, @U
                      FROM   dbo.PRApprovalLayer WHERE DepartmentId = @C", con))
                {
                    cmd.Parameters.Add("@C", SqlDbType.Int).Value = dept;
                    cmd.Parameters.Add("@R", SqlDbType.Int).Value = pRole;
                    cmd.Parameters.Add("@UID", SqlDbType.NVarChar, 50).Value = pUser;
                    cmd.Parameters.Add("@LV", SqlDbType.Int).Value = pLevel;
                    cmd.Parameters.Add("@U", SqlDbType.NVarChar, 50).Value = hfUserId.Value ?? "";
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); return; }
            finally { CloseConnection(); }

            ddlRole.ClearSelection();
            ddlUser.ClearSelection();
            LoadLayers();

            // একই Level এ আরও যোগ করার সুবিধার্থে নির্বাচিত Level ধরে রাখা
            ListItem keep = ddlLevel.Items.FindByValue(keepLevel);
            if (keep != null) { ddlLevel.ClearSelection(); keep.Selected = true; }

            LoadSummary();
        }

        // =============================================================
        //  Delete / Move Up / Move Down
        // =============================================================
        protected void ListView1_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int? dept = SelectedDepartment();
            if (dept == null) return;

            int layerId = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "DeleteLayer" && !EnsureDelete()) return;
            if ((e.CommandName == "Up" || e.CommandName == "Down") && !EnsureEdit()) return;

            try
            {
                con = conn.openConnection();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    if (e.CommandName == "DeleteLayer")
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            "DELETE FROM dbo.PRApprovalLayer WHERE LayerId = @L AND DepartmentId = @C", con, tx))
                        {
                            cmd.Parameters.Add("@L", SqlDbType.Int).Value = layerId;
                            cmd.Parameters.Add("@C", SqlDbType.Int).Value = dept;
                            cmd.ExecuteNonQuery();
                        }
                        Renumber(dept.Value, tx);
                    }
                    else if (e.CommandName == "Up" || e.CommandName == "Down")
                    {
                        SwapWithNeighbour(dept.Value, layerId, e.CommandName == "Up" ? -1 : 1, tx);
                    }

                    tx.Commit();
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }

            LoadLayers();
            LoadSummary();
        }

        // Level গুলো আবার 1,2,3… করা (একই Level এর সারি একই নম্বর পায়)
        private void Renumber(int dept, SqlTransaction tx)
        {
            using (SqlCommand cmd = new SqlCommand(
                @"UPDATE l SET l.LevelNo = x.rn
                  FROM   dbo.PRApprovalLayer l
                         INNER JOIN (SELECT LayerId, DENSE_RANK() OVER (ORDER BY LevelNo) AS rn
                                     FROM   dbo.PRApprovalLayer WHERE DepartmentId = @C) x
                                ON x.LayerId = l.LayerId
                  WHERE  l.DepartmentId = @C;", con, tx))
            {
                cmd.Parameters.Add("@C", SqlDbType.Int).Value = dept;
                cmd.ExecuteNonQuery();
            }
        }

        // পুরো Level (তার সব Approver সহ) পাশের Level এর সাথে অদলবদল
        private void SwapWithNeighbour(int dept, int layerId, int direction, SqlTransaction tx)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand(
                "SELECT LayerId, LevelNo FROM dbo.PRApprovalLayer WHERE DepartmentId = @C ORDER BY LevelNo", con, tx))
            {
                cmd.Parameters.Add("@C", SqlDbType.Int).Value = dept;
                new SqlDataAdapter(cmd).Fill(dt);
            }

            int lvA = -1;
            List<int> levels = new List<int>();
            foreach (DataRow r in dt.Rows)
            {
                int lv = Convert.ToInt32(r["LevelNo"]);
                if (!levels.Contains(lv)) levels.Add(lv);
                if (Convert.ToInt32(r["LayerId"]) == layerId) lvA = lv;
            }

            int idx = levels.IndexOf(lvA);
            int other = idx + direction;
            if (idx < 0 || other < 0 || other >= levels.Count) return;

            int lvB = levels[other];

            using (SqlCommand cmd = new SqlCommand(
                @"UPDATE dbo.PRApprovalLayer
                  SET    LevelNo = CASE WHEN LevelNo = @LA THEN @LB ELSE @LA END
                  WHERE  DepartmentId = @C AND LevelNo IN (@LA, @LB);", con, tx))
            {
                cmd.Parameters.Add("@C", SqlDbType.Int).Value = dept;
                cmd.Parameters.Add("@LA", SqlDbType.Int).Value = lvA;
                cmd.Parameters.Add("@LB", SqlDbType.Int).Value = lvB;
                cmd.ExecuteNonQuery();
            }
        }

        // =============================================================
        //  Helpers
        // =============================================================
        private void BindDropDown(DropDownList ddl, string sql, string textField, string valueField, string placeholder)
        {
            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    ddl.DataSource = dt;
                    ddl.DataTextField = textField;
                    ddl.DataValueField = valueField;
                    ddl.DataBind();
                }
            }
            catch (Exception ex) { ddl.Items.Clear(); ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }

            ddl.Items.Insert(0, new ListItem(placeholder, ""));
        }

        private void CloseConnection()
        {
            if (con != null && con.State == ConnectionState.Open) con.Close();
        }

        private void ShowAlert(string message)
        {
            string safe = (message ?? string.Empty)
                                 .Replace("\\", "\\\\").Replace("'", "\\'")
                                 .Replace("\r", " ").Replace("\n", " ");
            ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(),
                "alert('" + safe + "');", true);
        }
    }
}
