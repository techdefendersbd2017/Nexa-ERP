using Nexa_ERP.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.MerchandisingMarketing.MerchandisingConfiguration
{
    public partial class ItemsInformation : Nexa_ERP.Security.SecurePage
    {
        SqlConnection con;
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();
        SqlCommand cmd;
        protected void Page_Load(object sender, EventArgs e)
        {
            ApplyButtonPermissions(LinkButton1, btnDelete);

            //if (!IsPostBack)
            //{
            //    string user = Request.QueryString["user"];
            //    if (!string.IsNullOrEmpty(user))
            //    {
            //        Label1.Text = "Welcome, " + user;
            //    }
            //    LoadgvItemsInformation();
            //}
        }

        private void LoadgvItemsInformation()
        {
            con = conn.openConnection();
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Items_Information", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvItemsInformation.DataSource = dt;
                gvItemsInformation.DataBind();
            }
            con.Close();
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            string __pid = Convert.ToString(txtItemsID.Text) ?? "";
            __pid = __pid.Trim();
            if (!EnsureSave(__pid == "" || __pid == "0")) return;

            try
            {
                con = conn.openConnection();

                using (SqlCommand cmd = new SqlCommand("sp_InsertUpdate_Items", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ItemsID", string.IsNullOrEmpty(txtItemsID.Text) ? 0 : Convert.ToInt64(txtItemsID.Text));
                    cmd.Parameters.AddWithValue("@ItemsName", txtItemsName.Text.Trim());
                    cmd.Parameters.AddWithValue("@IsActive", chkIsActive.Checked);
                    cmd.ExecuteNonQuery();
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Saved Successfully!');", true);
                }

                con.Close();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                    "alert('" + Nexa_ERP.Security.ErrorHelper.Safe(ex).Replace("'", "") + "');", true);
            }
            LoadgvItemsInformation();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            txtItemsID.Text = txtItemsName.Text = string.Empty;
            chkIsActive.Checked = false;
        }

        protected void gvItemsInformation_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtItemsID.Text = gvItemsInformation.SelectedRow.Cells[1].Text;
            try
            {
                string sql = "Select * from Items_Information where ItemsID =@p1";
                con = conn.openConnection();
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@p1", txtItemsID.Text);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        txtItemsID.Text = reader[0].ToString();
                        txtItemsName.Text = reader[1].ToString();
                        chkIsActive.Checked = reader[2] != DBNull.Value && Convert.ToBoolean(reader[2]); // ✅ CheckBox
                    }
                }
                else
                {
                    txtItemsID.Text = txtItemsName.Text = string.Empty;
                    chkIsActive.Checked = false;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('" + Nexa_ERP.Security.ErrorHelper.Safe(ex).Replace("'", "") + "');", true);
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (!EnsureDelete()) return;

            string __id = (Convert.ToString(txtItemsID.Text) ?? "").Trim();
            if (__id == "" || __id == "0")
            {
                Alert("Please select a saved item first.");
                return;
            }

            SqlConnection __c = null;
            try
            {
                __c = conn.openConnection();
                string __msg;
                bool __ok = DeleteRecord(__c, "Items_Information", "ItemsID", __id, out __msg);
                if (__c.State != ConnectionState.Closed) __c.Close();
                if (__ok)
                {
                    Button1_Click(sender, e);
                    LoadgvItemsInformation();
                }
                Alert(__msg);
            }
            catch (Exception ex)
            {
                Alert("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
            finally
            {
                if (__c != null && __c.State != ConnectionState.Closed) __c.Close();
            }
        }
    }
}
