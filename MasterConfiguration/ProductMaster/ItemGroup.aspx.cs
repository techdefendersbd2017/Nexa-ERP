using Nexa_ERP.Connection;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.TrimsAccessories.MsterSetup
{
    public partial class ItemGroup : Nexa_ERP.Security.SecurePage
    {
        SqlConnection con;
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadGroupInformation();
            }
        }

        // ---------- LOAD / SEARCH (sp_ItemGroup_GetAll) ----------
        private void LoadGroupInformation()
        {
            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("dbo.sp_ItemGroup_GetAll", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Search", txtSearch.Text.Trim());

                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    gvGroup.DataSource = dt;
                    gvGroup.DataBind();
                }
            }
            catch (Exception ex)
            {
                ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
            finally
            {
                CloseConnection();
            }
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadGroupInformation();
        }

        // ---------- SAVE (sp_ItemGroup_Save) ----------
        protected void btnSave_Click(object sender, EventArgs e)
        {
            string __pid = Convert.ToString(txtGroupId.Text) ?? "";
            __pid = __pid.Trim();
            if (!EnsureSave(__pid == "" || __pid == "0")) return;

            string name = txtGroupName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                ShowAlert("Please enter Group Name.");
                return;
            }

            int id = 0;
            int.TryParse(txtGroupId.Text.Trim(), out id);   // 0 => Insert

            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("dbo.sp_ItemGroup_Save", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GroupId", id);
                    cmd.Parameters.AddWithValue("@GroupName", name);
                    cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);
                    cmd.ExecuteNonQuery();
                }

                ShowAlert(id == 0 ? "Group Saved Successfully!" : "Group Updated Successfully!");
                clearform();
                LoadGroupInformation();
            }
            catch (SqlException ex)
            {
                // Includes "Group name already exists." from RAISERROR
                ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
            catch (Exception ex)
            {
                ShowAlert("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
            finally
            {
                CloseConnection();
            }
        }

        // ---------- CANCEL / REFRESH ----------
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            clearform();
            txtSearch.Text = string.Empty;
            LoadGroupInformation();
        }

        // ---------- EDIT (fill form from selected row) ----------
        protected void gvGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = gvGroup.SelectedRow;
                txtGroupId.Text = gvGroup.DataKeys[row.RowIndex].Value.ToString();
                txtGroupName.Text = Server.HtmlDecode(row.Cells[1].Text);

                string status = Server.HtmlDecode(row.Cells[2].Text).Trim();
                ddlStatus.SelectedValue = (status == "Inactive") ? "Inactive" : "Active";

                btnSave.Text = "Update";
            }
            catch (Exception ex)
            {
                ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
        }

        // ---------- DELETE (sp_ItemGroup_Delete) ----------
        protected void gvGroup_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DeleteRow") return;
            if (!EnsureDelete()) return;

            try
            {
                int id = Convert.ToInt32(e.CommandArgument);

                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("dbo.sp_ItemGroup_Delete", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GroupId", id);
                    cmd.ExecuteNonQuery();
                }

                ShowAlert("Group Deleted Successfully!");
                clearform();
                LoadGroupInformation();
            }
            catch (SqlException ex)
            {
                // e.g. FK constraint if the group is used in another table
                ShowAlert("Cannot delete: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
            catch (Exception ex)
            {
                ShowAlert("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
            finally
            {
                CloseConnection();
            }
        }

        // ---------- HELPERS ----------
        private void clearform()
        {
            txtGroupId.Text = txtGroupName.Text = string.Empty;
            ddlStatus.SelectedValue = "Active";
            btnSave.Text = "Save";
        }

        private void CloseConnection()
        {
            if (con != null && con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }

        private void ShowAlert(string message)
        {
            string safe = message.Replace("\\", "\\\\")
                                 .Replace("'", "\\'")
                                 .Replace("\r", " ")
                                 .Replace("\n", " ");
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                "alert('" + safe + "');", true);
        }
    }
}
