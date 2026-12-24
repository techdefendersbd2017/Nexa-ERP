using Nexa_ERP.Connection;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.ERPConfiguration.CompanyInformation
{
    public partial class UnitSetup : Nexa_ERP.Security.SecurePage
    {
        SqlConnection con;
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUnitInformation();
            }
        }

        // ---------- LOAD / SEARCH (sp_UnitSetup_GetAll) ----------
        private void LoadUnitInformation()
        {
            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("dbo.sp_UnitSetup_GetAll", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Search", txtSearch.Text.Trim());

                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    gvUnit.DataSource = dt;
                    gvUnit.DataBind();
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadUnitInformation();
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadUnitInformation();
        }

        // ---------- SAVE (sp_UnitSetup_SaveUpdate) ----------
        protected void btnSave_Click(object sender, EventArgs e)
        {
            string __pid = Convert.ToString(txtUnitID.Text) ?? "";
            __pid = __pid.Trim();
            if (!EnsureSave(__pid == "" || __pid == "0")) return;

            string unitName = txtUnitName.Text.Trim();
            if (string.IsNullOrEmpty(unitName))
            {
                ShowAlert("Please enter Unit Name.");
                return;
            }

            int unitId = 0;
            int.TryParse(txtUnitID.Text.Trim(), out unitId);   // 0 => Insert

            string shortCode = txtShortCode.Text.Trim().ToUpper();

            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("dbo.sp_UnitSetup_SaveUpdate", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UnitID", unitId == 0 ? (object)DBNull.Value : unitId);
                    cmd.Parameters.AddWithValue("@UnitName", unitName);
                    cmd.Parameters.AddWithValue("@ShortCode", string.IsNullOrEmpty(shortCode) ? (object)DBNull.Value : shortCode);
                    cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);
                    cmd.ExecuteNonQuery();
                }

                ShowAlert(unitId == 0 ? "Unit Saved Successfully!" : "Unit Updated Successfully!");
                ClearForm();
                LoadUnitInformation();
            }
            catch (SqlException ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }   // RAISERROR (duplicate etc.)
            catch (Exception ex) { ShowAlert("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }
        }

        // ---------- CANCEL ----------
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
            txtSearch.Text = string.Empty;
            LoadUnitInformation();
        }

        // ---------- EDIT (grid row থেকে form fill) ----------
        protected void gvUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int unitId = Convert.ToInt32(gvUnit.SelectedDataKey.Value);

                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT UnitId AS UnitID, UnitName, ShortCode, Status FROM dbo.ItemUnit WHERE UnitId = @UnitID", con))
                {
                    cmd.Parameters.AddWithValue("@UnitID", unitId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtUnitID.Text = reader["UnitID"].ToString();
                            txtUnitName.Text = reader["UnitName"].ToString();
                            txtShortCode.Text = reader["ShortCode"].ToString();   // NULL হলে ফাঁকা থাকবে

                            string status = reader["Status"].ToString().Trim();
                            ddlStatus.SelectedValue =
                                status.Equals("Inactive", StringComparison.OrdinalIgnoreCase) ? "Inactive" : "Active";

                            btnSave.Text = "Update";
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

        // ---------- DELETE (sp_UnitSetup_Delete) ----------
        protected void gvUnit_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DeleteRow") return;
            if (!EnsureDelete()) return;

            try
            {
                int id = Convert.ToInt32(e.CommandArgument);

                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("dbo.sp_UnitSetup_Delete", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UnitID", id);
                    cmd.ExecuteNonQuery();
                }

                ShowAlert("Unit Deleted Successfully!");
                ClearForm();
                LoadUnitInformation();
            }
            catch (SqlException ex)
            {
                // 547 = Foreign key / constraint error
                if (ex.Number == 547)
                    ShowAlert("Cannot delete: this unit is used in other records.");
                else
                    ShowAlert("Delete failed: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
            catch (Exception ex) { ShowAlert("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }
        }

        // ---------- HELPERS ----------
        private void ClearForm()
        {
            txtUnitID.Text = string.Empty;
            txtUnitName.Text = string.Empty;
            txtShortCode.Text = string.Empty;
            ddlStatus.SelectedValue = "Active";
            btnSave.Text = "Save";
            gvUnit.SelectedIndex = -1;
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
