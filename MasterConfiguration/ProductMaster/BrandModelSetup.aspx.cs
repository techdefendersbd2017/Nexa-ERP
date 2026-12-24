using Nexa_ERP.Connection;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.TrimsAccessories.MsterSetup
{
    public partial class ModelSetup : Nexa_ERP.Security.SecurePage
    {
        SqlConnection con;
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();
        SqlCommand cmd;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadBrandModelInformation();
            }
        }

        // গ্রিডভিউতে মডেলের তালিকা লোড করার মেথড
        private void LoadBrandModelInformation()
        {
            try
            {
                con = conn.openConnection();
                string query = "SELECT BrandModelID, ROW_NUMBER() OVER(ORDER BY BrandName, ModelName) AS SlNo, BrandName, ModelName, Status FROM BrandModelSetup ORDER BY BrandName, ModelName";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvBrandModels.DataSource = dt;
                gvBrandModels.DataBind();
                con.Close();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('" + Nexa_ERP.Security.ErrorHelper.Safe(ex).Replace("'", "\\'") + "');", true);
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open) con.Close();
            }
        }

        // ফর্ম ক্লিয়ার বা রিসেট করার মেথড
        private void clearform()
        {
            txtBrandModelID.Text = string.Empty;
            txtBrandName.Text = string.Empty;
            txtModelName.Text = string.Empty;
            ddlStatus.SelectedValue = "Active";
            btnSave.Text = "Save";
        }

        // গ্রিডভিউ থেকে এডিট (Select) করার জন্য
        protected void gvBrandModels_SelectedIndexChanged(object sender, EventArgs e)
        {
            // GridView-এর DataKeyNames এ "BrandModelID" সেট থাকতে হবে
            string brandModelId = gvBrandModels.SelectedDataKey.Value.ToString();
            txtBrandModelID.Text = brandModelId;

            try
            {
                string sql = "SELECT BrandName, ModelName, Status FROM BrandModelSetup WHERE BrandModelID = @BrandModelID";
                con = conn.openConnection();
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@BrandModelID", brandModelId);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            txtBrandName.Text = reader["BrandName"].ToString();
                            txtModelName.Text = reader["ModelName"].ToString();
                            ddlStatus.SelectedValue = reader["Status"].ToString();
                            btnSave.Text = "Update"; // এডিট মোডে আসলে বাটন টেক্সট Update হয়ে যাবে
                            break;
                        }
                    }
                    else
                    {
                        clearform();
                    }
                }
                con.Close();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('" + Nexa_ERP.Security.ErrorHelper.Safe(ex).Replace("'", "") + "');", true);
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        // রিফ্রেশ বা ক্যানসেল বাটন ক্লিক
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearform();
        }

        // সেভ অথবা আপডেট বাটন ক্লিক
        protected void btnSave_Click(object sender, EventArgs e)
        {
            string __pid = Convert.ToString(txtBrandModelID.Text) ?? "";
            __pid = __pid.Trim();
            if (!EnsureSave(__pid == "" || __pid == "0")) return;

            string brandName = txtBrandName.Text.Trim();
            string modelName = txtModelName.Text.Trim();

            if (brandName.Length == 0 || modelName.Length == 0)
            {
                ShowAlert("Brand Name and Model Name are required.");
                return;
            }

            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("sp_BrandModelSetup_SaveUpdate", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    int brandModelId = 0;
                    if (!string.IsNullOrEmpty(txtBrandModelID.Text.Trim()))
                    {
                        int.TryParse(txtBrandModelID.Text.Trim(), out brandModelId);
                    }

                    cmd.Parameters.AddWithValue("@BrandModelID", brandModelId == 0 ? (object)DBNull.Value : brandModelId);
                    cmd.Parameters.AddWithValue("@BrandName", brandName);
                    cmd.Parameters.AddWithValue("@ModelName", modelName);
                    cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);

                    cmd.ExecuteNonQuery();

                    ShowAlert(brandModelId == 0 ? "Brand/Model Saved Successfully!" : "Brand/Model Updated Successfully!");

                    clearform();
                    LoadBrandModelInformation();
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open) con.Close();
            }
        }

        // গ্রিডভিউ থেকে ডিলেট করার জন্য
        protected void gvBrandModels_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (!EnsureDelete()) return;

            int brandModelId = Convert.ToInt32(gvBrandModels.DataKeys[e.RowIndex].Value);

            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("sp_BrandModelSetup_Delete", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@BrandModelID", brandModelId);
                    cmd.ExecuteNonQuery();
                }

                ShowAlert("Brand/Model Deleted Successfully!");
                clearform();
                LoadBrandModelInformation();
            }
            catch (SqlException ex)
            {
                // 547 = অন্য টেবিলে ব্যবহৃত হলে (Foreign Key)
                ShowAlert(ex.Number == 547
                    ? "This Brand/Model is already in use and cannot be deleted."
                    : "Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
            catch (Exception ex)
            {
                ShowAlert("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open) con.Close();
            }
        }

        // অ্যালার্ট দেখানোর মেথড
        private void ShowAlert(string message)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                "alert('" + System.Web.HttpUtility.JavaScriptStringEncode(message) + "');", true);
        }
    }
}
