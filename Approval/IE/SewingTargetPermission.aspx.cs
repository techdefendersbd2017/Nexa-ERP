using Nexa_ERP.Connection;
using Nexa_ERP.Security;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace Nexa_ERP.Approval.IE
{
    public partial class SewingTargetPermission : System.Web.UI.Page
    {
        private const int AdminRoleId = 1;

        // অনুমতি পাবে: Developer, অথবা Admin Role (ইউজারের যেকোনো Role), অথবা এই ফর্মে Edit অনুমতি আছে এমন Role
        private bool IsAdmin
        {
            get
            {
                if (Session["User_ID"] == null) return false;
                if (BranchMenuGuard.IsDeveloper(Session["User_ID"])) return true;

                int adminRoles = AccessControl.Scalar(
                    @"SELECT COUNT(*) FROM dbo.UserToRolePermission
                      WHERE User_ID=@U AND Branch_ID=@B AND Role_ID=@R AND Permission_Status=1",
                    new SqlParameter("@U", Convert.ToInt32(Session["User_ID"])),
                    new SqlParameter("@B", Convert.ToInt32(Session["BranchId"])),
                    new SqlParameter("@R", AdminRoleId));

                return adminRoles > 0 || AccessControl.CurrentPage().Edit;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsAdmin)
            {
                Response.StatusCode = 403;
                Response.Write("Access denied. Only administrator can manage Sewing Target permission.");
                Response.End();
                return;
            }
            if (!IsPostBack) LoadUsers();
        }

        // User থাকে Master DB-তে, permission থাকে branch-এর Merchandising DB-তে
        private static DataTable RunTable(SqlConnection con, string sp, params SqlParameter[] ps)
        {
            using (var cmd = new SqlCommand(sp, con) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddRange(ps);
                var dt = new DataTable();
                using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
                return dt;
            }
        }

        private void LoadUsers()
        {
            try
            {
                DataTable users, rights;
                using (SqlConnection con = BranchContext.OpenMaster())
                    users = RunTable(con, "dbo.usp_SewingRight_Users",
                        new SqlParameter("@BranchId", Convert.ToInt32(Session["BranchId"])));

                using (SqlConnection con = new DatabaseConnectionMerchandising().openConnection())
                    rights = RunTable(con, "dbo.usp_SewingRight_List");

                users.Columns.Add("CanApprove", typeof(bool));
                users.Columns.Add("CanRevise", typeof(bool));
                users.Columns.Add("CanOverride", typeof(bool));
                foreach (DataRow u in users.Rows)
                {
                    DataRow[] found = rights.Select("UserId = " + Convert.ToInt32(u["UserId"]));
                    foreach (string col in new[] { "CanApprove", "CanRevise", "CanOverride" })
                        u[col] = found.Length > 0 && Convert.ToBoolean(found[0][col]);
                }

                gv.DataSource = users;
                gv.DataBind();
            }
            catch (Exception ex) { Message("Load failed: " + ex.Message, false); }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var rows = new DataTable();
                rows.Columns.Add("UserId", typeof(int));
                rows.Columns.Add("CanApprove", typeof(bool));
                rows.Columns.Add("CanRevise", typeof(bool));
                rows.Columns.Add("CanOverride", typeof(bool));
                foreach (GridViewRow row in gv.Rows)
                    rows.Rows.Add(Convert.ToInt32(gv.DataKeys[row.RowIndex].Value),
                        ((CheckBox)row.FindControl("chkApprove")).Checked,
                        ((CheckBox)row.FindControl("chkRevise")).Checked,
                        ((CheckBox)row.FindControl("chkOverride")).Checked);

                using (SqlConnection con = new DatabaseConnectionMerchandising().openConnection())
                using (var cmd = new SqlCommand("dbo.usp_SewingRight_Save", con) { CommandType = CommandType.StoredProcedure })
                {
                    cmd.Parameters.Add(new SqlParameter("@Rows", SqlDbType.Structured) { TypeName = "dbo.SewingRightType", Value = rows });
                    cmd.ExecuteNonQuery();
                }
                LoadUsers();
                Message("Permission saved successfully.", true);
            }
            catch (Exception ex) { Message("Save failed: " + ex.Message, false); }
        }

        private void Message(string text, bool ok)
        {
            lblMessage.CssClass = "alert d-block py-2 " + (ok ? "alert-success" : "alert-danger");
            lblMessage.Text = Server.HtmlEncode(text);
        }
    }
}
