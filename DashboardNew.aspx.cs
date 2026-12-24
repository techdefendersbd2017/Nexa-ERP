using Nexa_ERP.Connection;
using Nexa_ERP.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP
{
    public partial class Deahboard : System.Web.UI.Page
    {
        SqlConnection con;
        Database_Connection conn = new Database_Connection();
        SqlCommand cmd;

        string User_ID;
        string Role_ID;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_ID"] == null)
            {
                Response.Redirect("~/Default.aspx");
                return;
            }
            User_ID = Session["User_ID"].ToString();
            try
            {
                con = conn.openConnection();
                cmd = new SqlCommand("SELECT * FROM User_Information WHERE User_ID = @UserID", con);
                cmd.Parameters.AddWithValue("@UserID", User_ID);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lblUser.Text = reader[4].ToString();
                        lblUserName.Text = reader[4].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
            finally
            {
                CloseConnection();
            }
            UserToRolePermission();

            // iframe-এর পেজগুলো একই Session ব্যবহার করে
            Session["UserId"] = User_ID;
            if (!string.IsNullOrEmpty(Role_ID))
                Session["RoleId"] = Role_ID;
            else
                Session.Remove("RoleId");

            if (!IsPostBack)
            {
                LoadFullTreeMenu();
            }
        }

        private void UserToRolePermission()
        {
            try
            {
                con = conn.openConnection();
                cmd = new SqlCommand("SELECT * FROM UserToRolePermission WHERE User_ID = @UserID AND Permission_Status = 1", con);
                cmd.Parameters.AddWithValue("@UserID", User_ID);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Role_ID = reader[1].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
            finally
            {
                CloseConnection();
            }
        }

        private void LoadFullTreeMenu()
        {
            object roleId = string.IsNullOrEmpty(Role_ID) ? (object)DBNull.Value : Role_ID;
            DataTable dtModules = new DataTable();
            DataTable dtMenus = new DataTable();
            DataTable dtForms = new DataTable();

            using (SqlConnection c = conn.openConnection())
            {
                using (SqlCommand cmdModule = new SqlCommand(
                    @"SELECT r.role_id, m.Module_ID, m.Module_Name, m.Icon_Class, m.is_Active, m.SortingNo, a.Permission_Status
                      FROM dbo.User_Module_Access_Information a
                      INNER JOIN dbo.Module_Information m ON a.Module_ID = m.Module_ID
                      INNER JOIN dbo.roles r ON a.Role_ID = r.role_id
                      WHERE r.role_id=@RoleID AND m.is_Active=1 AND a.Permission_Status=1
                      ORDER BY m.SortingNo", c))
                {
                    cmdModule.Parameters.AddWithValue("@RoleID", roleId);
                    new SqlDataAdapter(cmdModule).Fill(dtModules);
                }
                using (SqlCommand cmdMenu = new SqlCommand(
                    "SELECT Menu_ID, Module_ID, Menu_Name, Icon_Class FROM Menu_Information WHERE Is_Active=1 ORDER BY Menu_ID", c))
                {
                    new SqlDataAdapter(cmdMenu).Fill(dtMenus);
                }
                using (SqlCommand cmdForm = new SqlCommand(
                    @"SELECT f.Form_ID, f.Module_ID, f.Menu_ID, f.Form_Name, f.Form_Url, f.Icon_Class, f.Is_Active,
                             r.role_id, p.Form_Permission, f.SortingNo
                      FROM dbo.RoleBasedPermission p
                      INNER JOIN dbo.roles r ON p.Role_ID = r.role_id
                      INNER JOIN dbo.Form_Information f ON p.Form_ID = f.Form_ID
                      WHERE r.role_id=@RoleID AND p.Form_Permission=1 AND f.Is_Active=1
                      ORDER BY f.SortingNo", c))
                {
                    cmdForm.Parameters.AddWithValue("@RoleID", roleId);
                    new SqlDataAdapter(cmdForm).Fill(dtForms);
                }
            }

            // রোল পারমিশন ∩ ব্রাঞ্চ পারমিশন
            if (!BranchMenuGuard.IsDeveloper(User_ID))
            {
                HashSet<int> allowed = BranchMenuGuard.AllowedFormIds(BranchContext.VerifiedBranchId());
                for (int i = dtForms.Rows.Count - 1; i >= 0; i--)
                {
                    if (!allowed.Contains(Convert.ToInt32(dtForms.Rows[i]["Form_ID"])))
                        dtForms.Rows.RemoveAt(i);
                }
            }

            dtModules.Columns.Add("Menus", typeof(DataTable));
            dtMenus.Columns.Add("Forms", typeof(DataTable));

            foreach (DataRow menuRow in dtMenus.Rows)
            {
                DataTable forms = dtForms.Clone();
                foreach (DataRow f in dtForms.Rows)
                {
                    if (f["Menu_ID"].ToString() == menuRow["Menu_ID"].ToString())
                        forms.ImportRow(f);
                }
                menuRow["Forms"] = forms;
            }

            // ফাঁকা মেনু ও মডিউল দেখানো হবে না
            for (int i = dtModules.Rows.Count - 1; i >= 0; i--)
            {
                DataTable menus = dtMenus.Clone();
                foreach (DataRow m in dtMenus.Rows)
                {
                    if (m["Module_ID"].ToString() == dtModules.Rows[i]["Module_ID"].ToString()
                        && ((DataTable)m["Forms"]).Rows.Count > 0)
                        menus.ImportRow(m);
                }
                if (menus.Rows.Count == 0)
                    dtModules.Rows.RemoveAt(i);
                else
                    dtModules.Rows[i]["Menus"] = menus;
            }

            rptModules.DataSource = dtModules;
            rptModules.DataBind();
        }

        protected void rptModules_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            BindChild(e, "rptMenus", "Menus");
        }

        protected void rptMenus_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            BindChild(e, "rptForms", "Forms");
        }

        private static void BindChild(RepeaterItemEventArgs e, string repeaterId, string column)
        {
            if (e.Item.ItemType != ListItemType.Item && e.Item.ItemType != ListItemType.AlternatingItem) return;

            DataRowView drv = (DataRowView)e.Item.DataItem;
            Repeater rpt = (Repeater)e.Item.FindControl(repeaterId);
            if (rpt != null && drv[column] != DBNull.Value)
            {
                rpt.DataSource = (DataTable)drv[column];
                rpt.DataBind();
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Default.aspx");
        }

        private void ShowError(Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                "alert('" + ex.Message.Replace("'", "") + "');", true);
        }

        private void CloseConnection()
        {
            if (con != null && con.State == ConnectionState.Open)
                con.Close();
        }
    }
}