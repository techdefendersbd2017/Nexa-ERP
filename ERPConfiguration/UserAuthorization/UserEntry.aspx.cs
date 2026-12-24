using Nexa_ERP.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Security.Cryptography;
using System.Text;

namespace Nexa_ERP.ERPConfiguration
{
    public partial class UserEntry : Nexa_ERP.Security.SecurePage
    {
        Database_Connection conn = new Database_Connection();

        protected void Page_Load(object sender, EventArgs e)
        {
            ApplyButtonPermissions(btnSave, btnDelete);
            if (!IsPostBack)
            {
                string user = Request.QueryString["user"];
                if (!string.IsNullOrEmpty(user))
                {
                    Label1.Text = "Welcome, " + Server.HtmlEncode(user);
                }
                chkIsActive.Checked = true;
                roledataload();
                gridviewdataload();
            }
        }

        void gridviewdataload()
        {
            try
            {
                // password_hash গ্রিডে আনা হয় না
                string query = @"SELECT TOP 1000 user_id, username, email, full_name, user_type, is_active
                                 FROM User_Information";

                using (SqlConnection c = conn.openConnection())
                using (SqlCommand cm = new SqlCommand(query, c))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cm);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvUsers.DataSource = dt;
                    gvUsers.DataBind();
                }
            }
            catch
            {
                Alert("Could not load user list.");
            }
        }

        void roledataload()
        {
            try
            {
                string query = "SELECT role_id, role_name FROM roles where is_active=1";
                using (SqlConnection c = conn.openConnection())
                using (SqlCommand cm = new SqlCommand(query, c))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cm);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    ddlUserType.DataSource = ds.Tables[0];
                    ddlUserType.DataTextField = "role_name";
                    ddlUserType.DataValueField = "role_id";
                    ddlUserType.DataBind();

                    ddlUserType.Items.Insert(0, new ListItem("--Select--", "0"));
                }
            }
            catch
            {
                Alert("Could not load roles.");
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string uid = txtuserid.Text.Trim();
            bool isNew = (uid == "" || uid == "0");
            if (!EnsureSave(isNew)) return;

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "")
            {
                Alert("Username is required.");
                return;
            }
            if (isNew && password == "")
            {
                Alert("Password is required for a new user.");
                return;
            }

            int userId = 0;
            if (!isNew && !int.TryParse(uid, out userId))
            {
                Alert("Invalid user id.");
                return;
            }

            if (!isNew && IsProtectedUser(userId))
            {
                Alert("Only a developer can change a developer account.");
                return;
            }

            try
            {
                using (SqlConnection c = conn.openConnection())
                {
                    // এডিট হলে আগের hash গুলো আনা হয়
                    string oldUserHash = null;
                    string oldPassHash = null;
                    if (!isNew)
                    {
                        using (SqlCommand q = new SqlCommand(
                            "SELECT username, password_hash FROM User_Information WHERE user_id=@id", c))
                        {
                            q.Parameters.Add("@id", SqlDbType.Int).Value = userId;
                            using (SqlDataReader r = q.ExecuteReader())
                            {
                                if (r.Read())
                                {
                                    oldUserHash = r[0].ToString();
                                    oldPassHash = r[1].ToString();
                                }
                            }
                        }
                        if (oldUserHash == null)
                        {
                            Alert("User not found.");
                            return;
                        }
                    }

                    // Username: না বদলালে (গ্রিড থেকে আসা hash-ই থাকলে) আগেরটাই, নইলে নতুন করে hash
                    string userHash;
                    if (!isNew && username == oldUserHash)
                        userHash = oldUserHash;
                    else
                        userHash = UserSecurity.Encrypt(username);

                    // Password: এডিটে খালি রাখলে আগেরটাই থাকবে
                    string passHash;
                    if (!isNew && password == "")
                        passHash = oldPassHash;
                    else
                        passHash = UserSecurity.HashPassword(password);

                    // একই username আগে থেকে আছে কিনা
                    using (SqlCommand chk = new SqlCommand(
                        "SELECT COUNT(*) FROM User_Information WHERE username=@u AND user_id<>@id", c))
                    {
                        chk.Parameters.Add("@u", SqlDbType.VarChar, 100).Value = userHash;
                        chk.Parameters.Add("@id", SqlDbType.Int).Value = userId;
                        if ((int)chk.ExecuteScalar() > 0)
                        {
                            Alert("This username already exists.");
                            return;
                        }
                    }

                    int createdBy = 0;
                    int.TryParse(Convert.ToString(Session["User_ID"]), out createdBy);

                    using (SqlCommand cm = new SqlCommand("sp_User_Information_Save", c))
                    {
                        cm.CommandType = CommandType.StoredProcedure;

                        cm.Parameters.Add("@user_id", SqlDbType.Int).Value = userId;
                        cm.Parameters.Add("@username", SqlDbType.NVarChar).Value = userHash;
                        cm.Parameters.Add("@email", SqlDbType.NVarChar).Value = txtEmail.Text.Trim();
                        cm.Parameters.Add("@password_hash", SqlDbType.NVarChar).Value = passHash;
                        cm.Parameters.Add("@full_name", SqlDbType.NVarChar).Value = txtFullName.Text.Trim();
                        cm.Parameters.Add("@phone", SqlDbType.NVarChar).Value = txtPhone.Text.Trim();
                        cm.Parameters.Add("@user_type", SqlDbType.NVarChar).Value = ddlUserType.SelectedValue;
                        cm.Parameters.Add("@is_active", SqlDbType.Bit).Value = chkIsActive.Checked;
                        cm.Parameters.Add("@created_by", SqlDbType.Int).Value = createdBy;

                        cm.ExecuteNonQuery();
                    }
                }

                Alert("Save Successfully!");
                ClearFild();
                gridviewdataload();
            }
            catch
            {
                Alert("Save failed. Please try again.");
            }
        }

        private bool IsProtectedUser(int targetUserId)
        {
            return Nexa_ERP.Security.BranchMenuGuard.IsDeveloper(targetUserId)
                && !Nexa_ERP.Security.BranchMenuGuard.IsDeveloper(Session["User_ID"]);
        }

        protected void gvUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = gvUsers.SelectedRow;
            int id;
            if (!int.TryParse(row.Cells[1].Text, out id)) return;

            try
            {
                using (SqlConnection c = conn.openConnection())
                using (SqlCommand cm = new SqlCommand("SELECT * FROM User_Information WHERE user_id=@id", c))
                {
                    cm.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    using (SqlDataReader reader = cm.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtuserid.Text = reader[0].ToString();
                            txtUsername.Text = reader[1].ToString();   // hash করা মান, না বদলালে একই থাকবে
                            txtEmail.Text = reader[2].ToString();
                            txtPassword.Text = "";                      // খালি রাখলে আগের password থাকবে
                            txtFullName.Text = reader[4].ToString();
                            txtPhone.Text = reader[5].ToString();

                            string type = reader[6].ToString();
                            ddlUserType.ClearSelection();
                            ListItem li = ddlUserType.Items.FindByValue(type);
                            if (li != null) li.Selected = true;

                            chkIsActive.Checked = reader[7] != DBNull.Value && Convert.ToBoolean(reader[7]);
                        }
                    }
                }
            }
            catch
            {
                Alert("Could not load the selected user.");
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearFild();
        }

        private void ClearFild()
        {
            txtuserid.Text = txtUsername.Text = txtEmail.Text = txtPassword.Text = txtFullName.Text = txtPhone.Text = "";
            ddlUserType.ClearSelection();
            chkIsActive.Checked = false;
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (!EnsureDelete()) return;

            int id;
            if (!int.TryParse(txtuserid.Text.Trim(), out id) || id == 0)
            {
                Alert("Please select a user from the list first.");
                return;
            }
            if (Convert.ToString(Session["User_ID"]) == id.ToString())
            {
                Alert("You cannot delete the user you are currently logged in as.");
                return;
            }
            if (IsProtectedUser(id))
            {
                Alert("Only a developer can delete a developer account.");
                return;
            }

            try
            {
                using (SqlConnection c = conn.openConnection())
                using (SqlTransaction tx = c.BeginTransaction())
                {
                    // ইউজারের Role ও Branch অ্যাসাইনমেন্টও মোছা হয়
                    DbExec(c, tx, "DELETE FROM UserToRolePermission WHERE User_ID = @id", id);
                    DbExec(c, tx, "DELETE FROM UserToBranchPermission WHERE User_ID = @id", id);
                    DbExec(c, tx, "DELETE FROM User_Default_Branch WHERE User_ID = @id", id);
                    int rows = DbExec(c, tx, "DELETE FROM User_Information WHERE user_id = @id", id);
                    tx.Commit();

                    ClearFild();
                    gridviewdataload();
                    Alert(rows > 0 ? "Deleted Successfully!" : "User not found.");
                }
            }
            catch
            {
                Alert("Delete failed. Please try again.");
            }
        }
    }
}
