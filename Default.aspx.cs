using Nexa_ERP.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP
{
    public partial class Default : System.Web.UI.Page
    {
        Database_Connection conn = new Database_Connection();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCompanyInfo();
            }
        }

        private void LoadCompanyInfo()
        {
            // ডাটা না পেলে এই ডিফল্ট দেখাবে
            lblCompanyName.Text = "Nexa ERP";
            lblCompanyAddress.Text = "";

            try
            {
                PayrollDB payrollDb = new PayrollDB();
                using (SqlConnection c = payrollDb.openConnection())
                using (SqlCommand cm = new SqlCommand(
                    "SELECT TOP 1 Branch_Name, Address FROM TB_Branch ORDER BY Branch_Code", c))
                using (SqlDataReader r = cm.ExecuteReader())
                {
                    if (r.Read())
                    {
                        string name = r["Branch_Name"] == DBNull.Value ? "" : r["Branch_Name"].ToString().Trim();
                        string addr = r["Address"] == DBNull.Value ? "" : r["Address"].ToString().Trim();

                        if (name != "") lblCompanyName.Text = Server.HtmlEncode(name);
                        lblCompanyAddress.Text = Server.HtmlEncode(
                            System.Text.RegularExpressions.Regex.Replace(addr, @"\s+", " ")); // নতুন লাইন/বাড়তি স্পেস বাদ → এক লাইন
                    }
                }
            }
            catch
            {
                // লগইন পেজ যেন কোনোভাবেই না ভাঙে
            }
        }

        // Desktop version-এর মতোই: MD5 -> Base64
        static string Encrypt(string value)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] data = md5.ComputeHash(Encoding.UTF8.GetBytes(value));
                return Convert.ToBase64String(data);
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text;

            if (user == "" || pass == "")
            {
                lblMessage.Text = "Please enter user name and password.";
                return;
            }

            string userHash = Encrypt(user);
            string passHash = Encrypt(pass);
            string userId = null;

            try
            {
                using (SqlConnection c = conn.openConnection())
                using (SqlCommand cm = new SqlCommand(
                    "SELECT TOP 1 * FROM User_Information WHERE username=@u AND password_hash=@p", c))
                {
                    cm.Parameters.Add("@u", SqlDbType.VarChar, 100).Value = userHash;
                    cm.Parameters.Add("@p", SqlDbType.VarChar, 100).Value = passHash;

                    using (SqlDataReader r = cm.ExecuteReader())
                    {
                        if (r.Read())
                            userId = r[0].ToString();
                    }
                }
            }
            catch
            {
                lblMessage.Text = "Login failed. Please try again.";
                return;
            }

            if (userId != null)
            {
                Session["Username"] = user;   // আসল নাম, hash না
                Session["User_ID"] = userId;
                Response.Redirect("Deahboard.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            else
            {
                lblMessage.Text = "Invalid username or password!";
            }
        }
    }
}