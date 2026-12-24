using Nexa_ERP.Connection;
using Nexa_ERP.Security;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI.WebControls;

namespace Nexa_ERP.ERPConfiguration.UserAuthorization
{
    public partial class UserToRolePermission : Nexa_ERP.Security.SecurePage
    {
        Database_Connection conn = new Database_Connection();

        protected void Page_Load(object sender, EventArgs e)
        {
            ApplyButtonPermissions(btnSave, null);
            if (IsPostBack) return;

            string user = Request.QueryString["user"];
            if (!string.IsNullOrEmpty(user)) Label1.Text = "Welcome, " + Server.HtmlEncode(user);

            Bind(ddlBranch, ManageableBranches(), "Branch_Name", "Branch_ID");
            Bind(ddlRole, AccessControl.Table(
                "SELECT role_id, role_name FROM roles WHERE ISNULL(is_active,1)=1 ORDER BY role_name"),
                "role_name", "role_id");
            LoadUsers();
        }

        private DataTable ManageableBranches()
        {
            if (BranchMenuGuard.IsDeveloper(Session["User_ID"]))
                return AccessControl.Table(
                    "SELECT Branch_ID, Branch_Name FROM Branch_Information WHERE Is_Active=1 ORDER BY Branch_Name");
            return BranchContext.GetAllowedBranches(AccessControl.UserId);
        }

        private static void Bind(DropDownList ddl, DataTable data, string text, string value)
        {
            ddl.DataSource = data;
            ddl.DataTextField = text;
            ddl.DataValueField = value;
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));
        }

        private bool TryGetSelection(out int branchId, out int roleId)
        {
            roleId = 0;
            if (!int.TryParse(ddlBranch.SelectedValue, out branchId) ||
                !int.TryParse(ddlRole.SelectedValue, out roleId) || branchId <= 0 || roleId <= 0)
                return false;

            int selected = branchId;
            return ManageableBranches().Rows.Cast<DataRow>().Any(r => Convert.ToInt32(r["Branch_ID"]) == selected);
        }

        private void LoadUsers()
        {
            int branchId, roleId;
            if (!TryGetSelection(out branchId, out roleId))
            {
                gvModule.DataSource = null;
                gvModule.DataBind();
                return;
            }

            gvModule.DataSource = AccessControl.Table(@"
                SELECT u.user_id, u.full_name, u.email,
                       CAST(CASE WHEN EXISTS (SELECT 1 FROM UserToRolePermission p
                                              WHERE p.User_ID=u.user_id AND p.Branch_ID=@B AND p.Role_ID=@R
                                                AND p.Permission_Status=1) THEN 1 ELSE 0 END AS bit) AS Assigned
                FROM User_Information u
                INNER JOIN UserToBranchPermission b
                        ON b.User_ID=u.user_id AND b.Branch_ID=@B AND b.Permission_Status=1
                WHERE u.is_active=1
                ORDER BY u.full_name",
                new SqlParameter("@B", branchId), new SqlParameter("@R", roleId));
            gvModule.DataBind();
        }

        protected void Selection_Changed(object sender, EventArgs e)
        {
            LoadUsers();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!EnsureAddOrEdit()) return;
            FormAccess access = AccessControl.CurrentPage();
            if (!access.Add && !access.Edit) { Alert("You do not have permission to save."); return; }

            int branchId, roleId;
            if (!TryGetSelection(out branchId, out roleId))
            {
                Alert("Please select a branch and a role.");
                return;
            }

            try
            {
                using (SqlConnection c = conn.openConnection())
                using (SqlTransaction tx = c.BeginTransaction())
                {
                    foreach (GridViewRow row in gvModule.Rows)
                    {
                        if (row.RowType != DataControlRowType.DataRow) continue;

                        using (var cmd = new SqlCommand("sp_UserToRolePermission_InsertUpdate", c, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@User_ID", SqlDbType.BigInt).Value =
                                Convert.ToInt32(gvModule.DataKeys[row.RowIndex].Value);
                            cmd.Parameters.Add("@Role_ID", SqlDbType.BigInt).Value = roleId;
                            cmd.Parameters.Add("@Branch_ID", SqlDbType.Int).Value = branchId;
                            cmd.Parameters.Add("@Permission_Status", SqlDbType.Bit).Value =
                                ((CheckBox)row.FindControl("chkAcction")).Checked;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    tx.Commit();
                }
                LoadUsers();
                Alert("Save Successfully!");
            }
            catch
            {
                Alert("Save failed. No change was made.");
            }
        }
    }
}
