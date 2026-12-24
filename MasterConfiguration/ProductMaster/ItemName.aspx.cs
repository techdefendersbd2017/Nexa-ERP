using Nexa_ERP.Connection;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.TrimsAccessories.MsterSetup
{
    public partial class ItemName : Nexa_ERP.Security.SecurePage
    {
        SqlConnection con;
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadGroupDropdown();
                ResetSubGroupDropdown();
                LoadUnitDropdown();
                LoadItemInformation();
            }
        }

        // ---------- DROPDOWNS ----------
        private void LoadGroupDropdown()
        {
            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("dbo.sp_ItemName_GetGroups", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    ddlItemGroup.DataSource = dt;
                    ddlItemGroup.DataTextField = "GroupName";
                    ddlItemGroup.DataValueField = "GroupId";
                    ddlItemGroup.DataBind();
                    ddlItemGroup.Items.Insert(0, new ListItem("--Select Group--", "0"));
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }
        }

        private void ResetSubGroupDropdown()
        {
            ddlSubGroup.Items.Clear();
            ddlSubGroup.Items.Add(new ListItem("--Select Sub Group--", "0"));
        }

        private void LoadSubGroupDropdown(int groupId)
        {
            ResetSubGroupDropdown();
            if (groupId == 0) return;

            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("dbo.sp_ItemName_GetSubGroups", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GroupId", groupId);

                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    foreach (DataRow r in dt.Rows)
                        ddlSubGroup.Items.Add(new ListItem(r["SubGroupName"].ToString(), r["SubGroupId"].ToString()));
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }
        }

        private void LoadUnitDropdown()
        {
            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("dbo.sp_ItemName_GetUnits", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    ddlUnit.DataSource = dt;
                    ddlUnit.DataTextField = "UnitName";
                    ddlUnit.DataValueField = "UnitId";
                    ddlUnit.DataBind();
                    ddlUnit.Items.Insert(0, new ListItem("--Select Unit--", "0"));
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }
        }

        // ---------- LOAD GRID (sp_ItemName_GetAll) ----------
        private void LoadItemInformation()
        {
            try
            {
                int groupId = 0, subGroupId = 0;
                int.TryParse(ddlItemGroup.SelectedValue, out groupId);
                int.TryParse(ddlSubGroup.SelectedValue, out subGroupId);

                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("dbo.sp_ItemName_GetAll", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@GroupId", groupId);
                    cmd.Parameters.AddWithValue("@SubGroupId", subGroupId);
                    cmd.Parameters.AddWithValue("@Search", txtSearch.Text.Trim());

                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    gvItemName.DataSource = dt;
                    gvItemName.DataBind();
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }
        }

        // Group বদলালে Sub Group reload + grid filter
        protected void ddlItemGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            int groupId = 0;
            int.TryParse(ddlItemGroup.SelectedValue, out groupId);
            LoadSubGroupDropdown(groupId);
            LoadItemInformation();
        }

        protected void ddlSubGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadItemInformation();
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadItemInformation();
        }

        // ---------- SAVE (sp_ItemName_Save) ----------
        protected void btnSave_Click(object sender, EventArgs e)
        {
            string __pid = Convert.ToString(txtItemID.Text) ?? "";
            __pid = __pid.Trim();
            if (!EnsureSave(__pid == "" || __pid == "0")) return;

            int groupId = 0, subGroupId = 0, itemType = 0, unitId = 0, id = 0;
            int.TryParse(ddlItemGroup.SelectedValue, out groupId);
            int.TryParse(ddlSubGroup.SelectedValue, out subGroupId);
            int.TryParse(ddlItemsType.SelectedValue, out itemType);
            int.TryParse(ddlUnit.SelectedValue, out unitId);
            int.TryParse(txtItemID.Text.Trim(), out id);   // 0 => Insert

            string name = txtItemName.Text.Trim();

            if (groupId == 0) { ShowAlert("Please select an Item Group."); return; }
            if (subGroupId == 0) { ShowAlert("Please select a Sub Group."); return; }
            if (string.IsNullOrEmpty(name)) { ShowAlert("Please enter Item Name."); return; }
            if (itemType == 0) { ShowAlert("Please select Item Type."); return; }
            if (unitId == 0) { ShowAlert("Please select a Unit."); return; }

            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("dbo.sp_ItemName_Save", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ItemId", id);
                    cmd.Parameters.AddWithValue("@GroupId", groupId);
                    cmd.Parameters.AddWithValue("@SubGroupId", subGroupId);
                    cmd.Parameters.AddWithValue("@ItemName", name);
                    cmd.Parameters.AddWithValue("@ItemType", itemType);
                    cmd.Parameters.AddWithValue("@UnitId", unitId);
                    cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);
                    cmd.ExecuteNonQuery();
                }

                ShowAlert(id == 0 ? "Item Saved Successfully!" : "Item Updated Successfully!");
                clearform();
                LoadItemInformation();
            }
            catch (SqlException ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }   // RAISERROR messages
            catch (Exception ex) { ShowAlert("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }
        }

        // ---------- CANCEL / REFRESH ----------
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            clearform();
            txtSearch.Text = string.Empty;
            LoadItemInformation();
        }

        // ---------- EDIT (grid row থেকে form fill) ----------
        protected void gvItemName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GridViewRow row = gvItemName.SelectedRow;
                DataKey key = gvItemName.DataKeys[row.RowIndex];

                string groupId = key.Values["GroupId"].ToString();
                string subGroupId = key.Values["SubGroupId"].ToString();
                string unitId = key.Values["UnitId"].ToString();

                txtItemID.Text = key.Values["ItemId"].ToString();
                txtItemName.Text = key.Values["ItemName"].ToString();
                ddlItemsType.SelectedValue = key.Values["ItemType"].ToString();

                // Group (inactive হলে dropdown এ না থাকতে পারে)
                if (ddlItemGroup.Items.FindByValue(groupId) == null)
                    ddlItemGroup.Items.Add(new ListItem(Server.HtmlDecode(row.Cells[1].Text), groupId));
                ddlItemGroup.SelectedValue = groupId;

                // Sub Group: ওই Group এর list load করে select
                LoadSubGroupDropdown(Convert.ToInt32(groupId));
                if (ddlSubGroup.Items.FindByValue(subGroupId) == null)
                    ddlSubGroup.Items.Add(new ListItem(Server.HtmlDecode(row.Cells[2].Text), subGroupId));
                ddlSubGroup.SelectedValue = subGroupId;

                // Unit
                if (ddlUnit.Items.FindByValue(unitId) == null)
                    ddlUnit.Items.Add(new ListItem(Server.HtmlDecode(row.Cells[5].Text), unitId));
                ddlUnit.SelectedValue = unitId;

                string status = key.Values["Status"].ToString().Trim();
                ddlStatus.SelectedValue = (status == "Inactive") ? "Inactive" : "Active";

                btnSave.Text = "Update";
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
        }

        // ---------- DELETE (sp_ItemName_Delete) ----------
        protected void gvItemName_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DeleteRow") return;
            if (!EnsureDelete()) return;

            try
            {
                int id = Convert.ToInt32(e.CommandArgument);

                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("dbo.sp_ItemName_Delete", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ItemId", id);
                    cmd.ExecuteNonQuery();
                }

                ShowAlert("Item Deleted Successfully!");
                clearform();
                LoadItemInformation();
            }
            catch (SqlException ex) { ShowAlert("Cannot delete: " + Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            catch (Exception ex) { ShowAlert("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }
        }

        // ---------- HELPERS ----------
        private void clearform()
        {
            txtItemID.Text = txtItemName.Text = string.Empty;
            ddlItemGroup.SelectedValue = "0";
            ResetSubGroupDropdown();
            ddlItemsType.SelectedValue = "0";
            ddlUnit.SelectedValue = "0";
            ddlStatus.SelectedValue = "Active";
            btnSave.Text = "Save";
        }

        private void CloseConnection()
        {
            if (con != null && con.State == ConnectionState.Open)
                con.Close();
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
