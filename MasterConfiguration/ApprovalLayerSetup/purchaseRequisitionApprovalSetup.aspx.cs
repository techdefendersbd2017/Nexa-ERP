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
    public partial class purchaseRequisitionApprovalSetup : System.Web.UI.Page
    {
        SqlConnection con;
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();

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
                // Role আছে NexaMaster এ; NexaDBs এর dbo.View_Role (Approval পেজের মতোই) থেকে শুধু Active Role
                "SELECT role_id AS RoleId, role_name AS RoleName FROM dbo.View_Role WHERE is_active = 1 ORDER BY role_name",
                "RoleName", "RoleId", "--Select Role--");

            LoadLayers();
            LoadSummary();
        }

        protected void ddlDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadLayers();
        }

        // =============================================================
        //  Layer List (নির্বাচিত Department)
        // =============================================================
        private int? SelectedDepartment()
        {
            int id;
            return int.TryParse(ddlDepartment.SelectedValue, out id) ? (int?)id : null;
        }

        private DataTable GetLayers(int deptId)
        {
            DataTable dt = new DataTable();
            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT l.LayerId, l.LevelNo, l.RoleId, r.role_name AS RoleName
                      FROM   dbo.PRApprovalLayer l
                             LEFT JOIN dbo.View_Role r ON r.role_id = l.RoleId
                      WHERE  l.DepartmentId = @D
                      ORDER BY l.LevelNo", con))
                {
                    cmd.Parameters.Add("@D", SqlDbType.Int).Value = deptId;
                    new SqlDataAdapter(cmd).Fill(dt);
                }
            }
            catch (SqlException ex) { if (ex.Number != 208) ShowAlert(ex.Message); }
            catch (Exception ex) { ShowAlert(ex.Message); }
            finally { CloseConnection(); }
            return dt;
        }

        private void LoadLayers()
        {
            int? dept = SelectedDepartment();
            ListView1.DataSource = dept == null ? new DataTable() : GetLayers(dept.Value);
            ListView1.DataBind();
        }

        // =============================================================
        //  সব Department এর সারাংশ  (Chain: Role1 > Role2 > Role3)
        // =============================================================
        private void LoadSummary()
        {
            DataTable dt = new DataTable();
            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT d.DepartmentId, d.DepartmentName,
                             (SELECT COUNT(*) FROM dbo.PRApprovalLayer l WHERE l.DepartmentId = d.DepartmentId) AS TotalLevels,
                             STUFF((SELECT ' > ' + ISNULL(r.role_name, '?')
                                    FROM   dbo.PRApprovalLayer l
                                           LEFT JOIN dbo.View_Role r ON r.role_id = l.RoleId
                                    WHERE  l.DepartmentId = d.DepartmentId
                                    ORDER BY l.LevelNo
                                    FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 3, '') AS Chain
                      FROM   dbo.Department d
                      ORDER BY d.DepartmentName", con))
                {
                    new SqlDataAdapter(cmd).Fill(dt);
                }
            }
            catch (SqlException ex) { if (ex.Number != 208) ShowAlert(ex.Message); }
            catch (Exception ex) { ShowAlert(ex.Message); }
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
        //  Add Level  —  সবসময় শেষ Level এর পরে যোগ হবে
        // =============================================================
        protected void btnAddLayer_Click(object sender, EventArgs e)
        {
            int? dept = SelectedDepartment();
            int roleId;

            if (dept == null) { ShowAlert("Please select a department."); return; }
            if (!int.TryParse(ddlRole.SelectedValue, out roleId)) { ShowAlert("Please select a role."); return; }

            try
            {
                con = conn.openConnection();

                using (SqlCommand chk = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.PRApprovalLayer WHERE DepartmentId = @D AND RoleId = @R", con))
                {
                    chk.Parameters.Add("@D", SqlDbType.Int).Value = dept.Value;
                    chk.Parameters.Add("@R", SqlDbType.Int).Value = roleId;
                    if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
                    {
                        ShowAlert("This role is already added for this department.");
                        return;
                    }
                }

                using (SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO dbo.PRApprovalLayer (DepartmentId, LevelNo, RoleId, CreatedBy)
                      SELECT @D, ISNULL(MAX(LevelNo), 0) + 1, @R, @U
                      FROM   dbo.PRApprovalLayer WHERE DepartmentId = @D", con))
                {
                    cmd.Parameters.Add("@D", SqlDbType.Int).Value = dept.Value;
                    cmd.Parameters.Add("@R", SqlDbType.Int).Value = roleId;
                    cmd.Parameters.Add("@U", SqlDbType.NVarChar, 50).Value = hfUserId.Value ?? "";
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex) { ShowAlert(ex.Message); return; }
            finally { CloseConnection(); }

            ddlRole.ClearSelection();
            LoadLayers();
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

            try
            {
                con = conn.openConnection();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    if (e.CommandName == "DeleteLayer")
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            "DELETE FROM dbo.PRApprovalLayer WHERE LayerId = @L AND DepartmentId = @D", con, tx))
                        {
                            cmd.Parameters.Add("@L", SqlDbType.Int).Value = layerId;
                            cmd.Parameters.Add("@D", SqlDbType.Int).Value = dept.Value;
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
            catch (Exception ex) { ShowAlert(ex.Message); }
            finally { CloseConnection(); }

            LoadLayers();
            LoadSummary();
        }

        // Level গুলো আবার 1,2,3… করা (UNIQUE এ সংঘর্ষ এড়াতে দুই ধাপে)
        private void Renumber(int deptId, SqlTransaction tx)
        {
            using (SqlCommand cmd = new SqlCommand(
                @"UPDATE dbo.PRApprovalLayer SET LevelNo = -LevelNo WHERE DepartmentId = @D;

                  UPDATE l SET l.LevelNo = x.rn
                  FROM   dbo.PRApprovalLayer l
                         INNER JOIN (SELECT LayerId, ROW_NUMBER() OVER (ORDER BY LevelNo DESC) AS rn
                                     FROM   dbo.PRApprovalLayer WHERE DepartmentId = @D) x
                                ON x.LayerId = l.LayerId
                  WHERE  l.DepartmentId = @D;", con, tx))
            {
                cmd.Parameters.Add("@D", SqlDbType.Int).Value = deptId;
                cmd.ExecuteNonQuery();
            }
        }

        private void SwapWithNeighbour(int deptId, int layerId, int direction, SqlTransaction tx)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand(
                "SELECT LayerId, LevelNo FROM dbo.PRApprovalLayer WHERE DepartmentId = @D ORDER BY LevelNo", con, tx))
            {
                cmd.Parameters.Add("@D", SqlDbType.Int).Value = deptId;
                new SqlDataAdapter(cmd).Fill(dt);
            }

            int idx = -1;
            for (int i = 0; i < dt.Rows.Count; i++)
                if (Convert.ToInt32(dt.Rows[i]["LayerId"]) == layerId) { idx = i; break; }

            int other = idx + direction;
            if (idx < 0 || other < 0 || other >= dt.Rows.Count) return;

            int idA = layerId, lvA = Convert.ToInt32(dt.Rows[idx]["LevelNo"]);
            int idB = Convert.ToInt32(dt.Rows[other]["LayerId"]), lvB = Convert.ToInt32(dt.Rows[other]["LevelNo"]);

            // A কে সাময়িক -1 এ সরিয়ে তারপর অদলবদল
            using (SqlCommand cmd = new SqlCommand(
                @"UPDATE dbo.PRApprovalLayer SET LevelNo = -1  WHERE LayerId = @A;
                  UPDATE dbo.PRApprovalLayer SET LevelNo = @LA WHERE LayerId = @B;
                  UPDATE dbo.PRApprovalLayer SET LevelNo = @LB WHERE LayerId = @A;", con, tx))
            {
                cmd.Parameters.Add("@A", SqlDbType.Int).Value = idA;
                cmd.Parameters.Add("@B", SqlDbType.Int).Value = idB;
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
            catch (Exception ex) { ddl.Items.Clear(); ShowAlert(ex.Message); }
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