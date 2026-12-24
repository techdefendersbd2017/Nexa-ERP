using CrystalDecisions.Shared;
using Nexa_ERP.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.ERPConfiguration
{
    public partial class FormEntry : Nexa_ERP.Security.SecurePage
    {
        SqlConnection con;
        Database_Connection conn = new Database_Connection();
        SqlCommand cmd;

        protected void Page_Load(object sender, EventArgs e)
        {
            ApplyButtonPermissions(btnSave, null);
            if (!IsPostBack)
            {
                string user = Request.QueryString["user"];
                if (!string.IsNullOrEmpty(user))
                {
                    Label1.Text = "Welcome, " + HttpUtility.HtmlEncode(user);
                }
                LoadForms();
                Moduleload();
                Menuload();
                LoadNextMenuID();
            }
        }

        void LoadNextMenuID()
        {
            con = conn.openConnection();
            {
                SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(Form_ID),0)+1 FROM Form_Information", con);
                txtformID.Text = cmd.ExecuteScalar().ToString();
            }
            con.Close();
        }

        void LoadForms()
        {
            con = conn.openConnection();
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Form_Information where Module_ID=@Module_ID and Menu_ID=@Menu_ID order By SortingNo Asc", con);
                da.SelectCommand.Parameters.AddWithValue("@Module_ID", ddlmodule.SelectedValue);
                da.SelectCommand.Parameters.AddWithValue("@Menu_ID", ddlMenu.SelectedValue);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvModule.DataSource = dt;
                gvModule.DataBind();
            }
            con.Close();
        }

        void Moduleload()
        {
            try
            {
                con = conn.openConnection();
                {
                    string query = "SELECT * FROM Module_Information order By SortingNo Asc";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        ddlmodule.DataSource = ds.Tables[0];
                        ddlmodule.DataTextField = "Module_Name";
                        ddlmodule.DataValueField = "Module_ID";
                        ddlmodule.DataBind();

                        ddlmodule.Items.Insert(0, new ListItem("--Select--", "0"));
                    }
                }
                con.Close();
            }
            catch (Exception ex)
            {
                Response.Write("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
        }

        void Menuload()
        {
            try
            {
                con = conn.openConnection();
                {
                    string query = "SELECT * FROM Menu_Information where Module_ID=@Module_ID order By SortingNo Asc";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Module_ID", ddlmodule.SelectedValue);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        ddlMenu.DataSource = ds.Tables[0];
                        ddlMenu.DataTextField = "Menu_Name";
                        ddlMenu.DataValueField = "Menu_ID";
                        ddlMenu.DataBind();

                        ddlMenu.Items.Insert(0, new ListItem("--Select--", "0"));
                    }
                }
                con.Close();
            }
            catch (Exception ex)
            {
                Response.Write("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
        }

        protected void ddlMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadForms();
        }

        protected void ddlmodule_SelectedIndexChanged(object sender, EventArgs e)
        {
            Menuload();
            LoadForms();   // Module বদলালে গ্রিডও আপডেট হবে
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!EnsureSave(!RecordExists("Form_Information", "Form_ID", txtformID.Text))) return;

            try
            {
                con = conn.openConnection();
                {
                    using (SqlCommand cmd = new SqlCommand("sp_FormInformation_Upsert", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@Form_ID", SqlDbType.BigInt).Value = txtformID.Text;
                        cmd.Parameters.Add("@Module_ID", SqlDbType.VarChar).Value = ddlmodule.Text;
                        cmd.Parameters.Add("@Menu_ID", SqlDbType.VarChar).Value = ddlMenu.Text;
                        cmd.Parameters.Add("@Form_Name", SqlDbType.VarChar).Value = txtForm.Text;
                        cmd.Parameters.Add("@Menu_description", SqlDbType.VarChar).Value = txtFormdiscription.Text;
                        cmd.Parameters.Add("@is_active", SqlDbType.Bit).Value = chkIsActive.Checked;
                        cmd.Parameters.Add("@Form_Url", SqlDbType.VarChar).Value = txturl.Text;
                        cmd.Parameters.Add("@Icon_Class", SqlDbType.VarChar).Value = txtCss.Text;
                        cmd.Parameters.Add("@WorkingStage", SqlDbType.VarChar).Value = ddlWorkingStage.Text;
                        cmd.Parameters.Add("@WorkUnder", SqlDbType.VarChar).Value = ddlUIDesigner.Text;
                        cmd.Parameters.Add("@SortingNo", SqlDbType.VarChar).Value = txtSortingNo.Text;
                        cmd.ExecuteNonQuery();
                        Nexa_ERP.Security.PermissionHelper.ClearUrlCache();
                        ShowAlert("Save Successfully!");
                    }
                }
                con.Close();
            }
            catch (Exception ex)
            {
                ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
            LoadForms();
            LoadNextMenuID();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        protected void gvModule_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtformID.Text = gvModule.SelectedDataKey.Value.ToString();
            try
            {
                string sql = "Select * from Form_Information where Form_ID=@Form_ID";
                con = conn.openConnection();
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.Add("@Form_ID", SqlDbType.BigInt).Value = Convert.ToInt64(txtformID.Text);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        txtForm.Text = reader[3].ToString();
                        txtFormdiscription.Text = reader[4].ToString();
                        txturl.Text = reader[6].ToString();
                        txtCss.Text = reader[7].ToString();
                        txtSortingNo.Text = reader[10].ToString();
                        chkIsActive.Checked = reader[5] != DBNull.Value && Convert.ToBoolean(reader[5]); // ✅ CheckBox
                    }
                }
                reader.Close();
                con.Close();
            }
            catch (Exception ex)
            {
                ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
        }

        protected void gvModule_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (!EnsureDelete()) return;

            long formId = Convert.ToInt64(gvModule.DataKeys[e.RowIndex].Value);

            try
            {
                int rows;

                using (SqlConnection delCon = conn.openConnection())
                using (SqlCommand delCmd = new SqlCommand("SET XACT_ABORT ON; BEGIN TRAN; DELETE FROM RoleBasedPermission WHERE Form_ID = @Form_ID; DELETE FROM Form_Information WHERE Form_ID = @Form_ID; COMMIT;", delCon))
                {
                    delCmd.Parameters.Add("@Form_ID", SqlDbType.BigInt).Value = formId;
                    rows = delCmd.ExecuteNonQuery();
                }

                Nexa_ERP.Security.PermissionHelper.ClearUrlCache();
                ClearForm();
                LoadForms();
                ShowAlert(rows > 0 ? "Deleted Successfully!" : "Form not found.");
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                // Foreign key: অন্য টেবিলে এই ফর্ম ব্যবহার হচ্ছে
                ShowAlert("This form cannot be deleted because it is used in other records.");
            }
            catch (Exception ex)
            {
                ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
        }

        void ClearForm()
        {
            txtForm.Text = "";
            txtFormdiscription.Text = "";
            txturl.Text = "";
            txtCss.Text = "";
            txtSortingNo.Text = "";
            chkIsActive.Checked = false;
            ddlWorkingStage.SelectedIndex = 0;
            ddlUIDesigner.SelectedIndex = 0;
            gvModule.SelectedIndex = -1;
            LoadNextMenuID();   // Form ID আবার নতুন নম্বরে যাবে
        }

        void ShowAlert(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                "alert('" + HttpUtility.JavaScriptStringEncode(message) + "');", true);
        }
    }
}
