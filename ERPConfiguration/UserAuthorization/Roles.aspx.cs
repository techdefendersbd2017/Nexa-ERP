using Nexa_ERP.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.ERPConfiguration
{
    public partial class Roles : Nexa_ERP.Security.SecurePage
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
                LoadRoles();
            }
        }

        void LoadRoles()
        {
            con = conn.openConnection();
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM roles", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvRoles.DataSource = dt;
                gvRoles.DataBind();
            }
            con.Close();

        }

        protected void gvRoles_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string rid = txtroleid.Text.Trim();
            if (!EnsureSave(rid == "" || rid == "0")) return;

            try
            {
                con = conn.openConnection();
                {
                    using (SqlCommand cmd = new SqlCommand("sp_roles_save", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@role_id", SqlDbType.Int).Value = txtroleid.Text;
                        cmd.Parameters.Add("@role_name", SqlDbType.NVarChar).Value = txtRoleName.Text;
                        cmd.Parameters.Add("@description", SqlDbType.NVarChar).Value = txtRolediscription.Text;
                        cmd.Parameters.Add("@is_active", SqlDbType.Bit).Value = chkIsActive.Checked;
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
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtroleid.Text = "0"; txtRoleName.Text = txtRolediscription.Text = ""; chkIsActive.Checked = false;
        }

        protected void gvUsers_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void gvRoles_SelectedIndexChanged1(object sender, EventArgs e)
        {
            txtroleid.Text = gvRoles.SelectedRow.Cells[1].Text;
            try
            {
                string sql = "Select * from roles where role_id=@p1";
                con = conn.openConnection();
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@p1", txtroleid.Text);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        txtroleid.Text = reader[0].ToString();
                        txtRoleName.Text = reader[1].ToString();
                        txtRolediscription.Text = reader[2].ToString();
                        chkIsActive.Checked = reader[3] != DBNull.Value && Convert.ToBoolean(reader[3]); // ✅ CheckBox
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

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (!EnsureDelete()) return;

            int id;
            if (!int.TryParse(txtroleid.Text.Trim(), out id) || id == 0)
            {
                Alert("Please select a role from the list first.");
                return;
            }
            if (Convert.ToString(Session["RoleId"]) == id.ToString())
            {
                Alert("You cannot delete the role you are currently logged in with.");
                return;
            }

            try
            {
                using (SqlConnection c = conn.openConnection())
                using (SqlTransaction tx = c.BeginTransaction())
                {
                    if (DbCount(c, tx, "SELECT COUNT(1) FROM UserToRolePermission WHERE Role_ID = @id AND Permission_Status = 1", id) > 0)
                    {
                        Alert("This role is assigned to one or more users. Remove it from those users first.");
                        return; // ট্রানজাকশন স্বয়ংক্রিয়ভাবে rollback হয়
                    }

                    // এই Role-এর মডিউল ও ফর্ম পারমিশনও মুছে ফেলা হয়, নাহলে এতিম রেকর্ড থেকে যায়
                    DbExec(c, tx, "DELETE FROM UserToRolePermission WHERE Role_ID = @id", id);
                    DbExec(c, tx, "DELETE FROM Role_Menu_Permission WHERE Role_ID = @id", id);
                    DbExec(c, tx, "DELETE FROM Role_Report_Permission WHERE Role_ID = @id", id);
                    DbExec(c, tx, "DELETE FROM RoleToBranchPermission WHERE Role_ID = @id", id);
                    DbExec(c, tx, "DELETE FROM RoleBasedPermission WHERE Role_ID = @id", id);
                    DbExec(c, tx, "DELETE FROM User_Module_Access_Information WHERE Role_ID = @id", id);
                    int rows = DbExec(c, tx, "DELETE FROM roles WHERE role_id = @id", id);
                    tx.Commit();

                    btnClear_Click(sender, e);
                    LoadRoles();
                    Alert(rows > 0 ? "Deleted Successfully!" : "Role not found.");
                }
            }
            catch (Exception ex)
            {
                Alert("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
        }
    }
}