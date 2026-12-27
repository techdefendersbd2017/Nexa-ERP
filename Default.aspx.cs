using Nexa_ERP.Connection;
using Nexa_ERP.Security;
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

        const string RememberCookie = "NexaRememberUser";
        protected string RememberChecked = "";   // চেক বক্সে টিক থাকবে কিনা

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCompanyInfo();
                LoadRememberedUser();
            }
            else if (Request.Form["chkRemember"] != null)
            {
                RememberChecked = "checked";   // ভুল পাসওয়ার্ড দিলেও টিক থাকবে
            }
        }

        private void LoadCompanyInfo()
        {
            // ডাটা না পেলে এই ডিফল্ট দেখাবে
            lblCompanyName.Text = "Nexa ERP";
            lblCompanyAddress.Text = "";

            try
            {
                using (SqlConnection c = conn.openConnection())
                using (SqlCommand cm = new SqlCommand(
                    "SELECT TOP 1 Branch_Name, Address FROM Branch_Information WHERE Is_Active=1 ORDER BY Branch_ID", c))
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

        // আগে Remember করা থাকলে User name বসিয়ে দেবে
        private void LoadRememberedUser()
        {
            HttpCookie cookie = Request.Cookies[RememberCookie];
            if (cookie != null && !string.IsNullOrEmpty(cookie.Value))
            {
                txtUser.Text = Server.UrlDecode(cookie.Value);
                RememberChecked = "checked";
            }
        }

        // টিক থাকলে ৩০ দিনের জন্য User name রাখবে, না থাকলে মুছে দেবে
        private void SaveRememberedUser(string user)
        {
            bool remember = Request.Form["chkRemember"] != null;

            HttpCookie cookie = new HttpCookie(RememberCookie, remember ? Server.UrlEncode(user) : "");
            cookie.Expires = DateTime.Now.AddDays(remember ? 30 : -1);
            cookie.HttpOnly = true;
            cookie.Secure = Request.IsSecureConnection;
            Response.Cookies.Add(cookie);
        }

        // লগইনের সময় নতুন গোপন টোকেন; Global.asax প্রতি রিকোয়েস্টে মিলিয়ে দেখে
        private void IssueAuthToken()
        {
            string token = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
            Session["AuthToken"] = token;
            Response.Cookies.Add(new HttpCookie("NexaAuth", token)
            {
                HttpOnly = true,
                Secure = Request.IsSecureConnection,
                SameSite = SameSiteMode.Lax
            });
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

            if (LoginLimiter.IsLocked(user))
            {
                lblMessage.Text = "Too many failed attempts. Try again after 15 minutes.";
                return;
            }

            string userHash = UserSecurity.Encrypt(user);
            string userId = null;

            try
            {
                using (SqlConnection c = conn.openConnection())
                {
                    string stored = null, foundId = null;
                    using (SqlCommand cm = new SqlCommand(
                        "SELECT TOP 1 * FROM User_Information WHERE username=@u AND is_active=1", c))
                    {
                        cm.Parameters.Add("@u", SqlDbType.VarChar, 100).Value = userHash;
                        using (SqlDataReader r = cm.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                foundId = r[0].ToString();
                                stored = r["password_hash"].ToString();
                            }
                        }
                    }

                    if (UserSecurity.VerifyPassword(pass, stored))
                    {
                        userId = foundId;

                        // শেষ কখন লগইন করেছে তা রাখা
                        using (SqlCommand last = new SqlCommand(
                            "UPDATE User_Information SET last_login=GETDATE() WHERE user_id=@id", c))
                        {
                            last.Parameters.Add("@id", SqlDbType.Int).Value = Convert.ToInt32(foundId);
                            last.ExecuteNonQuery();
                        }

                        // পুরোনো MD5 হলে লগইনের সময় নতুন hash-এ বদলে দেবে
                        if (UserSecurity.UpgradeEnabled && !stored.StartsWith("P2$"))
                        {
                            using (SqlCommand up = new SqlCommand(
                                "UPDATE User_Information SET password_hash=@p WHERE user_id=@id", c))
                            {
                                up.Parameters.Add("@p", SqlDbType.VarChar, 100).Value = UserSecurity.HashPassword(pass);
                                up.Parameters.Add("@id", SqlDbType.VarChar, 20).Value = foundId;
                                up.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorHelper.Safe(ex);   // App_Data/error.log-এ কারণ লেখা থাকবে
                lblMessage.Text = "Login failed. Please try again.";
                return;
            }

            if (userId != null)
            {
                LoginLimiter.Reset(user);
                Session.Clear();               // আগের ইউজারের Branch/Role যেন না থাকে
                Session["Username"] = user;   // আসল নাম, hash না
                Session["User_ID"] = userId;
                IssueAuthToken();             // session fixation বন্ধ
                SaveRememberedUser(user);
                Response.Redirect("SelectBranch.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            else
            {
                LoginLimiter.Failed(user);
                lblMessage.Text = "Invalid username or password!";
            }
        }
    }
}