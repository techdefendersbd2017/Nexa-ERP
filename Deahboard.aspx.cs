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

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_ID"] == null)
            {
                Response.Redirect("~/Default.aspx");
                return;
            }
            User_ID = Session["User_ID"].ToString();

            // /dashboard/... ঠিকানা থেকেও Logout postback যেন ঠিক থাকে
            Form.Action = Request.RawUrl;

            try
            {
                con = conn.openConnection();
                cmd = new SqlCommand("SELECT * FROM User_Information WHERE User_ID = @UserID", con);
                cmd.Parameters.AddWithValue("@UserID", User_ID);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lblUser.Text = Server.HtmlEncode(reader[4].ToString());
                        lblUserName.Text = Server.HtmlEncode(reader[4].ToString());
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
            if (!IsPostBack)
            {
                LoadFullTreeMenu();
            }
        }

        // শুধু নির্বাচিত ব্রাঞ্চের অনুমোদিত Module > Menu > Form; অননুমোদিত লিংক render-ই হয় না
        private void LoadFullTreeMenu()
        {
            DataTable forms = AccessControl.EffectiveForms();

            var dtModules = new DataTable();
            dtModules.Columns.Add("Module_ID", typeof(long));
            dtModules.Columns.Add("Module_Name", typeof(string));
            dtModules.Columns.Add("Icon_Class", typeof(string));
            dtModules.Columns.Add("Menus", typeof(DataTable));

            foreach (var module in forms.Rows.Cast<DataRow>().GroupBy(r => Convert.ToInt64(r["Module_ID"])))
            {
                var dtMenus = new DataTable();
                dtMenus.Columns.Add("Menu_ID", typeof(long));
                dtMenus.Columns.Add("Menu_Name", typeof(string));
                dtMenus.Columns.Add("Icon_Class", typeof(string));
                dtMenus.Columns.Add("Forms", typeof(DataTable));

                foreach (var menu in module.GroupBy(r => Convert.ToInt64(r["Menu_ID"])))
                {
                    var dtForms = new DataTable();
                    dtForms.Columns.Add("Form_Name", typeof(string));
                    dtForms.Columns.Add("Form_Url", typeof(string));
                    dtForms.Columns.Add("Icon_Class", typeof(string));
                    foreach (DataRow f in menu)
                        dtForms.Rows.Add(f["Form_Name"].ToString(), f["Form_Url"].ToString(), f["Form_Icon"].ToString());

                    dtMenus.Rows.Add(menu.Key, menu.First()["Menu_Name"].ToString(),
                                     menu.First()["Menu_Icon"].ToString(), dtForms);
                }
                dtModules.Rows.Add(module.Key, module.First()["Module_Name"].ToString(),
                                   module.First()["Module_Icon"].ToString(), dtMenus);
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
            Response.Cookies.Add(new System.Web.HttpCookie("ASP.NET_SessionId", "")
            {
                Expires = DateTime.Now.AddDays(-1),
                HttpOnly = true
            });
            Response.Redirect("~/Default.aspx");
        }

        private void ShowError(Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "alert",
                "alert('" + System.Web.HttpUtility.JavaScriptStringEncode(Nexa_ERP.Security.ErrorHelper.Safe(ex)) + "');", true);
        }

        private void CloseConnection()
        {
            if (con != null && con.State == ConnectionState.Open)
                con.Close();
        }
    }
}