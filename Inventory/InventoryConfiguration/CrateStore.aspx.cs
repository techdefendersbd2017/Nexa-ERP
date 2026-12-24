using Nexa_ERP.Connection;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.Inventory.InventoryConfiguration
{
    public partial class CrateStore : System.Web.UI.Page
    {
        SqlConnection con;
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Load_BranchInformation();
                LoadStoreInformation();
            }
        }

        // ---------- BRANCH DROPDOWN ----------
        private void Load_BranchInformation()
        {
            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT BranchID, BranchName FROM BranchInformation ORDER BY BranchName", con))
                {
                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    // "-- Select Branch --" .aspx এ আছে (AppendDataBoundItems=true)
                    ddlBranchName.DataSource = dt;
                    ddlBranchName.DataTextField = "BranchName";
                    ddlBranchName.DataValueField = "BranchID";
                    ddlBranchName.DataBind();
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }
        }

        // ---------- LOAD / SEARCH (sp_CrateStore_GetAll) ----------
        private void LoadStoreInformation()
        {
            try
            {
                string branchId = ddlBranchName.SelectedValue;
                if (string.IsNullOrWhiteSpace(branchId)) branchId = "0";

                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("dbo.sp_CrateStore_GetAll", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Search", txtSearch.Text.Trim());
                    cmd.Parameters.AddWithValue("@BranchId", branchId);

                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    gvCrateStore.DataSource = dt;
                    gvCrateStore.DataBind();
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            gvCrateStore.SelectedIndex = -1;
            LoadStoreInformation();
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            gvCrateStore.SelectedIndex = -1;
            LoadStoreInformation();
        }

        protected void ddlBranchName_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvCrateStore.SelectedIndex = -1;
            LoadStoreInformation();
        }

        // ---------- SAVE (sp_CrateStore_SaveUpdate) ----------
        protected void btnSaveStoreName_Click(object sender, EventArgs e)
        {
            Page.Validate("vgStore");
            if (!Page.IsValid) return;

            string branchId = (ddlBranchName.SelectedValue ?? string.Empty).Trim();
            if (branchId.Length == 0 || branchId == "0")
            {
                ShowAlert("[CS] Please select a branch. Selected value = [" + ddlBranchName.SelectedValue + "], items = " + ddlBranchName.Items.Count);
                return;
            }

            string storeName = txtStoreName.Text.Trim();
            if (string.IsNullOrEmpty(storeName))
            {
                ShowAlert("Please enter Store Name.");
                return;
            }

            int storeId = 0;
            int.TryParse(txtStoreId.Text.Trim(), out storeId);   // 0 => Insert

            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("dbo.sp_CrateStore_SaveUpdate", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@StoreId", storeId == 0 ? (object)DBNull.Value : storeId);
                    cmd.Parameters.AddWithValue("@BranchId", branchId);
                    cmd.Parameters.AddWithValue("@StoreName", storeName);
                    cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);
                    cmd.ExecuteNonQuery();
                }

                ShowAlert(storeId == 0 ? "Crate Store Saved Successfully!" : "Crate Store Updated Successfully!");
                ClearForm();            // Branch ঠিক থাকবে, পরপর একই branch-এ store যোগ করা যাবে
                LoadStoreInformation();
            }
            catch (SqlException ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }   // RAISERROR (duplicate etc.)
            catch (Exception ex) { ShowAlert("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }
        }

        // ---------- CANCEL ----------
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
            ddlBranchName.SelectedValue = "0";
            txtSearch.Text = string.Empty;
            LoadStoreInformation();
        }

        // ---------- EDIT (grid row থেকে form fill) ----------
        protected void gvCrateStore_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int storeId = Convert.ToInt32(gvCrateStore.SelectedDataKey.Value);

                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT StoreId, BranchId, StoreName, Status FROM dbo.CrateStore WHERE StoreId = @StoreId", con))
                {
                    cmd.Parameters.AddWithValue("@StoreId", storeId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtStoreId.Text = reader["StoreId"].ToString();
                            txtStoreName.Text = reader["StoreName"].ToString();

                            ListItem br = ddlBranchName.Items.FindByValue(reader["BranchId"].ToString());
                            if (br != null)
                            {
                                ddlBranchName.ClearSelection();
                                br.Selected = true;
                            }

                            string status = reader["Status"].ToString().Trim();
                            ddlStatus.SelectedValue =
                                status.Equals("Inactive", StringComparison.OrdinalIgnoreCase) ? "Inactive" : "Active";

                            btnSaveStoreName.Text = "Update";
                        }
                        else
                        {
                            ClearForm();
                        }
                    }
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }
        }

        // ---------- DELETE (sp_CrateStore_Delete) ----------
        protected void gvCrateStore_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DeleteRow") return;

            try
            {
                int id = Convert.ToInt32(e.CommandArgument);

                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("dbo.sp_CrateStore_Delete", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@StoreId", id);
                    cmd.ExecuteNonQuery();
                }

                ShowAlert("Crate Store Deleted Successfully!");
                ClearForm();
                LoadStoreInformation();
            }
            catch (SqlException ex)
            {
                // 547 = Foreign key / constraint error
                if (ex.Number == 547)
                    ShowAlert("Cannot delete: this store is used in other records.");
                else
                    ShowAlert("Delete failed: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
            catch (Exception ex) { ShowAlert("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }
        }

        // ---------- HELPERS ----------
        private void ClearForm()
        {
            txtStoreId.Text = string.Empty;
            txtStoreName.Text = string.Empty;
            ddlStatus.SelectedValue = "Active";
            btnSaveStoreName.Text = "Save";
            gvCrateStore.SelectedIndex = -1;
        }

        private void CloseConnection()
        {
            if (con != null && con.State == ConnectionState.Open)
                con.Close();
        }

        private void ShowAlert(string message)
        {
            string safe = (message ?? string.Empty)
                                 .Replace("\\", "\\\\")
                                 .Replace("'", "\\'")
                                 .Replace("\r", " ")
                                 .Replace("\n", " ");
            ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(),
                "alert('" + safe + "');", true);
        }
    }
}
