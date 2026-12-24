using Nexa_ERP.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.ERPConfiguration.UserAuthorization
{
    public partial class UserToBranchPermission : Nexa_ERP.Security.SecurePage
    {
        SqlConnection con;
        Database_Connection conn = new Database_Connection();
        //SqlCommand cmd;

        protected void Page_Load(object sender, EventArgs e)
        {
            ApplyButtonPermissions(btnSave, null);
            if (!IsPostBack)
            {
                string user = Request.QueryString["user"];
                if (!string.IsNullOrEmpty(user))
                {
                    Label1.Text = "Welcome, " + Server.HtmlEncode(user);
                }
                Branchload();
                LoadUsersByBranch();
            }

        }
        // Developer সব সক্রিয় ব্রাঞ্চ পায়; অন্য Admin শুধু নিজের ব্রাঞ্চগুলোতে পারমিশন দিতে পারে
        private DataTable ManageableBranches()
        {
            if (Nexa_ERP.Security.BranchMenuGuard.IsDeveloper(Session["User_ID"]))
                return Nexa_ERP.Security.AccessControl.Table(
                    "SELECT Branch_ID, Branch_Name FROM Branch_Information WHERE Is_Active=1 ORDER BY Branch_Name");
            return Nexa_ERP.Security.BranchContext.GetAllowedBranches(Nexa_ERP.Security.AccessControl.UserId);
        }

        private void Branchload()
        {
            ddlbranch.DataSource = ManageableBranches();
            ddlbranch.DataTextField = "Branch_Name";
            ddlbranch.DataValueField = "Branch_ID";
            ddlbranch.DataBind();
            ddlbranch.Items.Insert(0, new ListItem("--Select--", "0"));
        }

        void LoadUsersByBranch()
        {
            con = conn.openConnection();

            using (SqlCommand cmd = new SqlCommand(@"
                SELECT 
                    u.user_id,
                    u.email,
                    u.full_name,
                    r.branch_id,
                    r.Branch_name,
                    ISNULL(urp.Permission_Status, 0) AS Permission_Status
                FROM User_Information u
                LEFT JOIN UserToBranchPermission urp 
                    ON u.user_id = urp.User_ID 
                    AND urp.branch_id = @BranchID
                LEFT JOIN Branch_Information r 
                    ON urp.branch_id = r.branch_id
                ORDER BY u.full_name
            ", con))
            {
                cmd.Parameters.AddWithValue("@BranchID", ddlbranch.SelectedValue);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvModule.DataSource = dt;
                gvModule.DataBind();
            }

            con.Close();

        }

        protected void gvModule_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Get the data item
                DataRowView drv = (DataRowView)e.Row.DataItem;

                // Find the checkboxes
                CheckBox chkView = (CheckBox)e.Row.FindControl("chkAction");

                // Set Checked = false if null or 0
                chkView.Checked = drv["Permission_Status"] != DBNull.Value && Convert.ToBoolean(drv["Permission_Status"]);
            }
        }

        protected void ddlbranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadUsersByBranch();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!EnsureAddOrEdit()) return;
            var access = Nexa_ERP.Security.AccessControl.CurrentPage();
            if (!access.Add && !access.Edit) { Alert("You do not have permission to save."); return; }

            int branchId;
            if (!int.TryParse(ddlbranch.SelectedValue, out branchId) || branchId <= 0 ||
                !ManageableBranches().Rows.Cast<DataRow>().Any(r => Convert.ToInt32(r["Branch_ID"]) == branchId))
            {
                Alert("Please select a branch you are allowed to manage.");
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

                        int userId = Convert.ToInt32(gvModule.DataKeys[row.RowIndex].Value);
                        bool allowed = ((CheckBox)row.FindControl("chkAction")).Checked;

                        using (var cmd = new SqlCommand("sp_UserToBranchPermission_InsertUpdate", c, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@User_ID", SqlDbType.BigInt).Value = userId;
                            cmd.Parameters.Add("@Branch_ID", SqlDbType.BigInt).Value = branchId;
                            cmd.Parameters.Add("@Permission_Status", SqlDbType.Bit).Value = allowed;
                            cmd.ExecuteNonQuery();
                        }

                        // ব্রাঞ্চ বাতিল হলে ঐ ব্রাঞ্চের Role-ও বাতিল
                        if (!allowed)
                        {
                            using (var cmd = new SqlCommand(
                                "DELETE FROM UserToRolePermission WHERE User_ID=@U AND Branch_ID=@B", c, tx))
                            {
                                cmd.Parameters.Add("@U", SqlDbType.BigInt).Value = userId;
                                cmd.Parameters.Add("@B", SqlDbType.Int).Value = branchId;
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                    tx.Commit();
                }
                LoadUsersByBranch();
                Alert("Save Successfully!");
            }
            catch
            {
                Alert("Save failed. No change was made.");
            }
        }
    }
}
