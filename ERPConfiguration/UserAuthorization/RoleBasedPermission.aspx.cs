using Nexa_ERP.Connection;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.ERPConfiguration
{
    public partial class RoleBasedPermission : Nexa_ERP.Security.SecurePage
    {
        Database_Connection conn = new Database_Connection();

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
                // ক্রম গুরুত্বপূর্ণ: আগে ড্রপডাউনগুলো লোড, তারপর গ্রিড
                Roleload();
                Moduleload();
                Menuload();
                Formload();
                LoadForms();
            }
        }

        // ---------------------------------------------------------------
        // দুটো গ্রিডই একসাথে রিফ্রেশ
        // ---------------------------------------------------------------
        void LoadForms()
        {
            LoadFormGrid();
            LoadReportGrid();
        }

        // ---------------------------------------------------------------
        // Grid 1: নির্বাচিত Role-এর View / Add / Edit / Delete পারমিশনসহ ফর্মের তালিকা
        // ---------------------------------------------------------------
        void LoadFormGrid()
        {
            int roleId = ToInt(ddlRole.SelectedValue);
            if (roleId == 0)
            {
                // Role বাছাই না করা পর্যন্ত গ্রিড খালি থাকবে (যাতে ভুল Role-এ সেভ না হয়)
                gvModule.DataSource = null;
                gvModule.DataBind();
                return;
            }

            int moduleId = ToInt(ddlmodule.SelectedValue);
            int menuId = ToInt(ddlMenu.SelectedValue);
            int formId = ToInt(ddlForm.SelectedValue);

            using (SqlConnection con = conn.openConnection())
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT
                    m.Module_ID, m.Module_Name,
                    mn.Menu_ID, mn.Menu_Name,
                    f.Form_ID, f.Form_Name,
                    ISNULL(rb.Form_Permission, 0)   AS Form_Permission,
                    ISNULL(rb.View_Permission, 0)   AS View_Permission,
                    ISNULL(rb.Add_Permission, 0)    AS Add_Permission,
                    ISNULL(rb.Edit_Permission, 0)   AS Edit_Permission,
                    ISNULL(rb.Delete_Permission, 0) AS Delete_Permission
                FROM Form_Information f
                INNER JOIN Menu_Information mn ON f.Menu_ID = mn.Menu_ID
                INNER JOIN Module_Information m ON mn.Module_ID = m.Module_ID
                LEFT JOIN RoleBasedPermission rb ON f.Form_ID = rb.Form_ID AND rb.Role_ID = @RoleID
                WHERE (@ModuleID = 0 OR m.Module_ID = @ModuleID)
                  AND (@MenuID   = 0 OR mn.Menu_ID  = @MenuID)
                  AND (@FormID   = 0 OR f.Form_ID   = @FormID)
                ORDER BY m.Module_Name, mn.Menu_Name, f.Form_Name", con))
            {
                cmd.Parameters.AddWithValue("@RoleID", roleId);
                cmd.Parameters.AddWithValue("@ModuleID", moduleId);
                cmd.Parameters.AddWithValue("@MenuID", menuId);
                cmd.Parameters.AddWithValue("@FormID", formId);

                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                gvModule.DataSource = dt;
                gvModule.DataBind();
            }
        }

        // ---------------------------------------------------------------
        // Grid 2: নির্বাচিত Role-এর Report View পারমিশনসহ রিপোর্টের তালিকা
        // ---------------------------------------------------------------
        void LoadReportGrid()
        {
            int roleId = ToInt(ddlRole.SelectedValue);
            if (roleId == 0)
            {
                gvReport.DataSource = null;
                gvReport.DataBind();
                return;
            }

            int moduleId = ToInt(ddlmodule.SelectedValue);
            int menuId = ToInt(ddlMenu.SelectedValue);
            int formId = ToInt(ddlForm.SelectedValue);

            // Report_Information এ Module_ID / Menu_ID VARCHAR, তাই CAST করে তুলনা
            using (SqlConnection con = conn.openConnection())
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT
                    r.Report_ID, r.Report_Name, ISNULL(f.Form_Name, '') AS Form_Name,
                    CAST(CASE WHEN rp.Report_ID IS NULL THEN 0 ELSE 1 END AS BIT) AS Can_View
                FROM Report_Information r
                LEFT JOIN Form_Information f ON f.Form_ID = r.Form_ID
                LEFT JOIN Role_Report_Permission rp ON rp.Report_ID = r.Report_ID AND rp.Role_ID = @RoleID
                WHERE r.is_active = 1
                  AND (@ModuleID = 0 OR r.Module_ID = CAST(@ModuleID AS VARCHAR(50)))
                  AND (@MenuID   = 0 OR r.Menu_ID   = CAST(@MenuID   AS VARCHAR(50)))
                  AND (@FormID   = 0 OR r.Form_ID   = @FormID)
                ORDER BY f.Form_Name, r.SortingNo, r.Report_Name", con))
            {
                cmd.Parameters.AddWithValue("@RoleID", roleId);
                cmd.Parameters.AddWithValue("@ModuleID", moduleId);
                cmd.Parameters.AddWithValue("@MenuID", menuId);
                cmd.Parameters.AddWithValue("@FormID", formId);

                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                gvReport.DataSource = dt;
                gvReport.DataBind();
            }
        }

        void Roleload()
        {
            try
            {
                using (SqlConnection con = conn.openConnection())
                using (SqlCommand cmd = new SqlCommand("SELECT role_id, role_name FROM roles ORDER BY role_name", con))
                {
                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    ddlRole.DataSource = dt;
                    ddlRole.DataTextField = "role_name";
                    ddlRole.DataValueField = "role_id";
                    ddlRole.DataBind();
                    ddlRole.Items.Insert(0, new ListItem("--Select--", "0"));
                }
            }
            catch (Exception ex)
            {
                Alert("Error: " + ex.Message);
            }
        }

        void Moduleload()
        {
            try
            {
                using (SqlConnection con = conn.openConnection())
                using (SqlCommand cmd = new SqlCommand("SELECT Module_ID, Module_Name FROM Module_Information ORDER BY SortingNo", con))
                {
                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    ddlmodule.DataSource = dt;
                    ddlmodule.DataTextField = "Module_Name";
                    ddlmodule.DataValueField = "Module_ID";
                    ddlmodule.DataBind();
                    ddlmodule.Items.Insert(0, new ListItem("--Select--", "0"));
                }
            }
            catch (Exception ex)
            {
                Alert("Error: " + ex.Message);
            }
        }

        void Menuload()
        {
            try
            {
                using (SqlConnection con = conn.openConnection())
                using (SqlCommand cmd = new SqlCommand("SELECT Menu_ID, Menu_Name FROM Menu_Information WHERE Module_ID = @Module_ID ORDER BY Menu_Name", con))
                {
                    cmd.Parameters.AddWithValue("@Module_ID", ToInt(ddlmodule.SelectedValue));
                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    ddlMenu.DataSource = dt;
                    ddlMenu.DataTextField = "Menu_Name";
                    ddlMenu.DataValueField = "Menu_ID";
                    ddlMenu.DataBind();
                    ddlMenu.Items.Insert(0, new ListItem("--Select--", "0"));
                }
            }
            catch (Exception ex)
            {
                Alert("Error: " + ex.Message);
            }
        }

        // Module + Menu অনুযায়ী Form ড্রপডাউন
        void Formload()
        {
            try
            {
                using (SqlConnection con = conn.openConnection())
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT Form_ID, Form_Name FROM Form_Information
                    WHERE (@ModuleID = 0 OR Module_ID = @ModuleID)
                      AND (@MenuID   = 0 OR Menu_ID   = @MenuID)
                    ORDER BY Form_Name", con))
                {
                    cmd.Parameters.AddWithValue("@ModuleID", ToInt(ddlmodule.SelectedValue));
                    cmd.Parameters.AddWithValue("@MenuID", ToInt(ddlMenu.SelectedValue));
                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    ddlForm.DataSource = dt;
                    ddlForm.DataTextField = "Form_Name";
                    ddlForm.DataValueField = "Form_ID";
                    ddlForm.DataBind();
                    ddlForm.Items.Insert(0, new ListItem("--All Forms--", "0"));
                }
            }
            catch (Exception ex)
            {
                Alert("Error: " + ex.Message);
            }
        }

        protected void ddlRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadForms();
        }

        protected void ddlmodule_SelectedIndexChanged(object sender, EventArgs e)
        {
            Menuload();
            Formload();
            LoadForms();
        }

        protected void ddlMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            Formload();
            LoadForms();
        }

        protected void ddlForm_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadForms();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlRole.SelectedIndex = 0;
            ddlmodule.SelectedIndex = 0;
            Menuload();
            Formload();
            LoadForms();
        }

        // ---------------------------------------------------------------
        // Save: Form-এর ৪টি পারমিশন + Report-এর View পারমিশন, সব একটি ট্রানজাকশনে
        // ---------------------------------------------------------------
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!EnsureAddOrEdit()) return;

            int roleId = ToInt(ddlRole.SelectedValue);
            if (roleId == 0)
            {
                Alert("Please select a role first.");
                return;
            }

            try
            {
                using (SqlConnection con = conn.openConnection())
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    // ---------- ১) Form permission ----------
                    foreach (GridViewRow row in gvModule.Rows)
                    {
                        if (row.RowType != DataControlRowType.DataRow) continue;

                        int formId = Convert.ToInt32(gvModule.DataKeys[row.RowIndex].Value);

                        bool view = ((CheckBox)row.FindControl("chkViewAll")).Checked;
                        bool add = ((CheckBox)row.FindControl("chkAdd")).Checked;
                        bool edit = ((CheckBox)row.FindControl("chkEdit")).Checked;
                        bool delete = ((CheckBox)row.FindControl("chkDelete")).Checked;

                        // Add/Edit/Delete দেওয়া হলে View ছাড়া পেজই খোলা যাবে না, তাই View স্বয়ংক্রিয়ভাবে ধরা হয়।
                        // Form_Permission = মেনুতে ফর্মটি দেখাবে কি না (ড্যাশবোর্ড এটি দিয়েই মেনু বানায়)।
                        if (add || edit || delete) view = true;
                        bool formPermission = view;

                        using (SqlCommand cmd = new SqlCommand("sp_RolePermission_Upsert", con, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@Role_ID", roleId);
                            cmd.Parameters.AddWithValue("@Form_ID", formId);
                            cmd.Parameters.AddWithValue("@Form_Permission", formPermission);
                            cmd.Parameters.AddWithValue("@View_Permission", view);
                            cmd.Parameters.AddWithValue("@Add_Permission", add);
                            cmd.Parameters.AddWithValue("@Edit_Permission", edit);
                            cmd.Parameters.AddWithValue("@Delete_Permission", delete);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // ---------- ২) Report permission ----------
                    foreach (GridViewRow row in gvReport.Rows)
                    {
                        if (row.RowType != DataControlRowType.DataRow) continue;

                        long reportId = Convert.ToInt64(gvReport.DataKeys[row.RowIndex].Value);
                        bool canView = ((CheckBox)row.FindControl("chkRptView")).Checked;

                        using (SqlCommand cmd = new SqlCommand("sp_RoleReportPermission_Upsert", con, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@Role_ID", roleId);
                            cmd.Parameters.AddWithValue("@Report_ID", reportId);
                            cmd.Parameters.AddWithValue("@Can_View", canView);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    tx.Commit();
                }

                Nexa_ERP.Security.PermissionHelper.ClearUrlCache(); // ReportsEntry-তে যেমন ব্যবহার হয়েছে, cache থাকলে রিফ্রেশ

                LoadForms(); // সেভ হওয়া অবস্থা আবার দেখাতে
                Alert("Save Successfully!");
            }
            catch (Exception ex)
            {
                Alert("Error: " + ex.Message);
            }
        }

        protected void gvModule_RowDataBound1(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;

            DataRowView drv = (DataRowView)e.Row.DataItem;
            ((CheckBox)e.Row.FindControl("chkViewAll")).Checked = IsOn(drv["View_Permission"]);
            ((CheckBox)e.Row.FindControl("chkAdd")).Checked = IsOn(drv["Add_Permission"]);
            ((CheckBox)e.Row.FindControl("chkEdit")).Checked = IsOn(drv["Edit_Permission"]);
            ((CheckBox)e.Row.FindControl("chkDelete")).Checked = IsOn(drv["Delete_Permission"]);
        }

        protected void gvReport_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;

            DataRowView drv = (DataRowView)e.Row.DataItem;
            ((CheckBox)e.Row.FindControl("chkRptView")).Checked = IsOn(drv["Can_View"]);
        }

        static bool IsOn(object v)
        {
            return v != DBNull.Value && Convert.ToBoolean(v);
        }

        static int ToInt(string s)
        {
            int n;
            return int.TryParse(s, out n) ? n : 0;
        }
    }
}
