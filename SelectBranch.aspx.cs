using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Nexa_ERP.Security;

namespace Nexa_ERP
{
    public partial class SelectBranch : System.Web.UI.Page
    {
        private int UserId
        {
            get { return Convert.ToInt32(Session["User_ID"]); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            DataTable dt = BranchContext.GetAllowedBranches(UserId);
            if (dt.Rows.Count == 0)
            {
                lblMessage.Text = "You have no branch access. Please contact the administrator.";
                btnEnter.Enabled = false;
                chkDefault.Visible = false;
                return;
            }
            if (dt.Rows.Count == 1) { Enter(Convert.ToInt32(dt.Rows[0]["Branch_ID"])); return; }

            ddlBranch.DataSource = dt;
            ddlBranch.DataTextField = "Branch_Name";
            ddlBranch.DataValueField = "Branch_ID";
            ddlBranch.DataBind();

            // অনুমোদিত তালিকায় না থাকলে (অ্যাক্সেস বাতিল) ডিফল্ট কার্যকর হবে না
            int defaultId = GetDefaultBranch();
            ListItem item = ddlBranch.Items.FindByValue(defaultId.ToString());
            if (item == null) return;

            // লগইনের ঠিক পরে সরাসরি ঢুকবে; "Change" থেকে এলে তালিকা দেখাবে
            if (Session["BranchId"] == null) { Enter(defaultId); return; }

            ddlBranch.SelectedValue = item.Value;
            item.Text += " (ডিফল্ট)";
            btnClear.Visible = true;
        }

        protected void btnEnter_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(ddlBranch.SelectedValue, out id)) return;

            if (chkDefault.Checked && BranchContext.GetAllowedBranches(UserId, id).Rows.Count > 0)
                SaveDefaultBranch(id);

            Enter(id);
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            using (var con = BranchContext.OpenMaster())
            using (var cmd = new System.Data.SqlClient.SqlCommand(
                "DELETE FROM dbo.User_Default_Branch WHERE User_ID=@U", con))
            {
                cmd.Parameters.AddWithValue("@U", UserId);
                cmd.ExecuteNonQuery();
            }
            foreach (System.Web.UI.WebControls.ListItem item in ddlBranch.Items)
                item.Text = item.Text.Replace(" (ডিফল্ট)", "");
            btnClear.Visible = false;
        }

        private int GetDefaultBranch()
        {
            using (SqlConnection con = BranchContext.OpenMaster())
            using (var cmd = new SqlCommand("SELECT Branch_ID FROM dbo.User_Default_Branch WHERE User_ID=@U", con))
            {
                cmd.Parameters.AddWithValue("@U", UserId);
                object value = cmd.ExecuteScalar();
                return value == null ? 0 : Convert.ToInt32(value);
            }
        }

        private void SaveDefaultBranch(int branchId)
        {
            using (SqlConnection con = BranchContext.OpenMaster())
            using (var cmd = new SqlCommand(
                @"UPDATE dbo.User_Default_Branch SET Branch_ID=@B, Updated_At=GETDATE() WHERE User_ID=@U;
                  IF @@ROWCOUNT = 0
                      INSERT INTO dbo.User_Default_Branch (User_ID, Branch_ID) VALUES (@U, @B);", con))
            {
                cmd.Parameters.AddWithValue("@U", UserId);
                cmd.Parameters.AddWithValue("@B", branchId);
                cmd.ExecuteNonQuery();
            }
        }

        private void Enter(int branchId)
        {
            if (!BranchContext.TrySelect(branchId))
            {
                lblMessage.Text = "You do not have access to this branch.";
                return;
            }
            Response.Redirect("~/Deahboard.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}