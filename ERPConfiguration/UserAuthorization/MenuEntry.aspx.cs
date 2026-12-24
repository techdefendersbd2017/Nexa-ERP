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
    public partial class MenuEntry : Nexa_ERP.Security.SecurePage
    {
        SqlConnection con;
        Database_Connection conn = new Database_Connection();
        SqlCommand cmd;

        protected void Page_Load(object sender, EventArgs e)
        {
            ApplyButtonPermissions(btnSave, btnDelete);
            if (!IsPostBack)
            {
                string user = Request.QueryString["user"];
                if (!string.IsNullOrEmpty(user))
                {
                    Label1.Text = "Welcome, " + user;
                }
                LoadMenus();
                Menudataload();
                LoadNextMenuID();
            }
        }
        void LoadNextMenuID()
        {
            con = conn.openConnection();
            {
                SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(Menu_ID),0)+1 FROM Menu_Information", con);
                txtMenuID.Text = cmd.ExecuteScalar().ToString();
            }
            con.Close();
        }
        void LoadMenus()
        {
            con = conn.openConnection();
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Menu_Information where Module_ID=@p1 order By SortingNo Asc", con);
                da.SelectCommand.Parameters.AddWithValue("@p1", ddlmodule.SelectedValue);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvModule.DataSource = dt;
                gvModule.DataBind();
            }
            con.Close();

        }
        void Menudataload()
        {
            try
            {
                con = conn.openConnection();
                {
                    string query = "SELECT * FROM Module_Information";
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

        protected void gvModule_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtMenuID.Text = gvModule.SelectedRow.Cells[1].Text;
            try
            {
                string sql = "Select * from Menu_Information where Menu_ID=@p1";
                con = conn.openConnection();
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@p1", txtMenuID.Text);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        ddlmodule.SelectedValue = reader[1].ToString();
                        txtmenu.Text = reader[2].ToString();
                        txtMenudiscription.Text = reader[3].ToString();
                        txtCss.Text = reader[5].ToString();
                        chkIsActive.Checked = reader[4] != DBNull.Value && Convert.ToBoolean(reader[4]); // ✅ CheckBox
                        txtSortingNo.Text = reader[6].ToString();
                    }
                }
                else
                {
                    //User_ID = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('" + Nexa_ERP.Security.ErrorHelper.Safe(ex).Replace("'", "") + "');", true);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!EnsureSave(!RecordExists("Menu_Information", "Menu_ID", txtMenuID.Text))) return;

            try
            {
                con = conn.openConnection();
                {
                    using (SqlCommand cmd = new SqlCommand("sp_MenuInformation_Upsert", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@Menu_ID", SqlDbType.BigInt).Value = txtMenuID.Text;
                        cmd.Parameters.Add("@Module_ID", SqlDbType.VarChar).Value = ddlmodule.Text;
                        cmd.Parameters.Add("@Menu_Name", SqlDbType.VarChar).Value = txtmenu.Text;
                        cmd.Parameters.Add("@Menu_description", SqlDbType.VarChar).Value = txtMenudiscription.Text;
                        cmd.Parameters.Add("@is_active", SqlDbType.Bit).Value = chkIsActive.Checked;
                        cmd.Parameters.Add("@Icon_Class", SqlDbType.VarChar).Value = txtCss.Text;
                        cmd.Parameters.Add("@SortingNo", SqlDbType.VarChar).Value = txtSortingNo.Text;
                        cmd.ExecuteNonQuery();
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Save Successfully!');", true);
                    }
                }
                con.Close();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('" + Nexa_ERP.Security.ErrorHelper.Safe(ex) + "');", true);
            }
            LoadMenus();
            LoadNextMenuID();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {

        }

        protected void ddlmodule_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadMenus();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (!EnsureDelete()) return;

            long id;
            if (!long.TryParse(txtMenuID.Text.Trim(), out id) || !RecordExists("Menu_Information", "Menu_ID", txtMenuID.Text))
            {
                Alert("Please select a menu from the list first.");
                return;
            }

            try
            {
                using (SqlConnection c = conn.openConnection())
                using (SqlTransaction tx = c.BeginTransaction())
                {
                    if (DbCount(c, tx, "SELECT COUNT(1) FROM Form_Information WHERE Menu_ID = CAST(@id AS varchar(500))", id) > 0)
                    {
                        Alert("This menu has forms under it. Delete or move those forms first.");
                        return;
                    }

                    int rows = DbExec(c, tx, "DELETE FROM Menu_Information WHERE Menu_ID = @id", id);
                    tx.Commit();

                    txtmenu.Text = txtMenudiscription.Text = txtCss.Text = string.Empty;
                    txtSortingNo.Text = "0";
                    chkIsActive.Checked = false;
                    LoadMenus();
                    LoadNextMenuID();
                    Alert(rows > 0 ? "Deleted Successfully!" : "Menu not found.");
                }
            }
            catch (Exception ex)
            {
                Alert("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
        }
    }
}
