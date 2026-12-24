using Nexa_ERP.Connection;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.TrimsAccessories.MsterSetup
{
    public partial class ItemSubGroup : Nexa_ERP.Security.SecurePage
    {
        SqlConnection con;
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadGroupDropdown();
                LoadSubGroupInformation();
            }
        }

        // ---------- DROPDOWN (sp_ItemSubGroup_GetGroups) ----------
        private void LoadGroupDropdown()
        {
            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("dbo.sp_ItemSubGroup_GetGroups", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    ddlItemGroup.DataSource = dt;
                    ddlItemGroup.DataTextField = "GroupName";
                    ddlItemGroup.DataValueField = "GroupId";
                    ddlItemGroup.DataBind();
                    ddlItemGroup.Items.Insert(0, new ListItem("-- Select Group --", "0"));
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

        // ---------- LOAD GRID (sp_ItemSubGroup_GetAll) ----------
        private void LoadSubGroupInformation()
        {
            try
            {
                int groupId = 0;
                int.TryParse(ddlItemGroup.SelectedValue, out groupId);

                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("dbo.sp_ItemSubGroup_GetAll", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GroupId", groupId);
                    cmd.Parameters.AddWithValue("@Search", txtSearch.Text.Trim());

                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    gvSubGroup.DataSource = dt;
                    gvSubGroup.DataBind();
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

        // Group dropdown বদলালে grid সেই Group অনুযায়ী filter হবে
        protected void ddlItemGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSubGroupInformation();
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadSubGroupInformation();
        }

        // ---------- SAVE (sp_ItemSubGroup_Save) ----------
        protected void btnSave_Click(object sender, EventArgs e)
        {
            string __pid = Convert.ToString(txtSubGroupId.Text) ?? "";
            __pid = __pid.Trim();
            if (!EnsureSave(__pid == "" || __pid == "0")) return;

            int groupId = 0;
            int.TryParse(ddlItemGroup.SelectedValue, out groupId);

            if (groupId == 0)
            {
                ShowAlert("Please select an Item Group.");
                return;
            }

            string name = txtSubGroupName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                ShowAlert("Please enter Sub Group Name.");
                return;
            }

            int id = 0;
            int.TryParse(txtSubGroupId.Text.Trim(), out id);   // 0 => Insert

            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("dbo.sp_ItemSubGroup_Save", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SubGroupId", id);
                    cmd.Parameters.AddWithValue("@GroupId", groupId);
                    cmd.Parameters.AddWithValue("@SubGroupName", name);
                    cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);
                    cmd.ExecuteNonQuery();
                }

                ShowAlert(id == 0 ? "Sub Group Saved Successfully!" : "Sub Group Updated Successfully!");
                clearform();
                LoadSubGroupInformation();
            }
            catch (SqlException ex)
            {
                // RAISERROR message (যেমন duplicate name) এখানে আসবে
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
            LoadSubGroupInformation();
        }

        // ---------- EDIT (grid row থেকে form fill) ----------
        protected void gvSubGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = gvSubGroup.SelectedRow;
                string subGroupId = gvSubGroup.DataKeys[row.RowIndex].Values["SubGroupId"].ToString();
                string groupId = gvSubGroup.DataKeys[row.RowIndex].Values["GroupId"].ToString();

                txtSubGroupId.Text = subGroupId;
                txtSubGroupName.Text = Server.HtmlDecode(row.Cells[2].Text);

                // Group inactive হলে dropdown এ না থাকতে পারে, তাই যোগ করে নেওয়া হচ্ছে
                if (ddlItemGroup.Items.FindByValue(groupId) == null)
                {
                    ddlItemGroup.Items.Add(new ListItem(Server.HtmlDecode(row.Cells[1].Text), groupId));
                }
                ddlItemGroup.SelectedValue = groupId;

                string status = Server.HtmlDecode(row.Cells[3].Text).Trim();
                ddlStatus.SelectedValue = (status == "Inactive") ? "Inactive" : "Active";

                btnSave.Text = "Update";
            }
            catch (Exception ex)
            {
                ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
        }

        // ---------- DELETE (sp_ItemSubGroup_Delete) ----------
        protected void gvSubGroup_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DeleteRow") return;
            if (!EnsureDelete()) return;

            try
            {
                int id = Convert.ToInt32(e.CommandArgument);

                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("dbo.sp_ItemSubGroup_Delete", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SubGroupId", id);
                    cmd.ExecuteNonQuery();
                }

                ShowAlert("Sub Group Deleted Successfully!");
                clearform();
                LoadSubGroupInformation();
            }
            catch (SqlException ex)
            {
                // অন্য table এ ব্যবহার হলে FK error আসবে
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
            txtSubGroupId.Text = txtSubGroupName.Text = string.Empty;
            ddlItemGroup.SelectedValue = "0";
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
