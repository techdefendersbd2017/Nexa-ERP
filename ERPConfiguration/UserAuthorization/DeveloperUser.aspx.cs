using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Nexa_ERP.Connection;
using Nexa_ERP.Security;

namespace Nexa_ERP.ERPConfiguration.UserAuthorization
{
    public partial class DeveloperUser : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!BranchMenuGuard.IsDeveloper(Session["User_ID"]))
            {
                Response.StatusCode = 403;
                Response.End();
                return;
            }
            if (!IsPostBack) LoadUsers();
        }

        private void LoadUsers()
        {
            var developers = new HashSet<int>();
            using (var con = new SqlConnection(BranchMenuGuard.MasterConnectionString))
            using (var cmd = new SqlCommand("SELECT User_ID FROM dbo.Developer_User WHERE Is_Active=1", con))
            {
                con.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) developers.Add(r.GetInt32(0));
            }

            cblUsers.Items.Clear();
            var conn = new Database_Connection();
            using (SqlConnection con = conn.openConnection())
            using (var cmd = new SqlCommand("SELECT * FROM dbo.User_Information ORDER BY User_ID", con))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    int id = Convert.ToInt32(r["User_ID"]);
                    // ড্যাশবোর্ডের মতোই ৫ নম্বর কলাম থেকে ইউজারের নাম
                    string text = id + " - " + Server.HtmlEncode(r[4].ToString());
                    cblUsers.Items.Add(new ListItem(text, id.ToString()) { Selected = developers.Contains(id) });
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string me = Session["User_ID"].ToString();
            ListItem mine = cblUsers.Items.FindByValue(me);
            if (mine == null || !mine.Selected)
            {
                lblMessage.Text = "নিজের ডেভেলপার অ্যাক্সেস বাদ দেওয়া যাবে না।";
                return;
            }

            using (var con = new SqlConnection(BranchMenuGuard.MasterConnectionString))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    foreach (ListItem item in cblUsers.Items)
                    {
                        using (var cmd = new SqlCommand(
                            @"UPDATE dbo.Developer_User SET Is_Active=@A WHERE User_ID=@U;
                              IF @@ROWCOUNT = 0 AND @A = 1
                                  INSERT INTO dbo.Developer_User (User_ID, Is_Active) VALUES (@U, 1);", con, tx))
                        {
                            cmd.Parameters.AddWithValue("@U", int.Parse(item.Value));
                            cmd.Parameters.AddWithValue("@A", item.Selected);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    tx.Commit();
                }
            }
            lblMessage.Text = "সেভ হয়েছে।";
        }
    }
}