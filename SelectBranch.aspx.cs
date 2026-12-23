using System;
using System.Data;
using Nexa_ERP.Security;

namespace Nexa_ERP
{
    public partial class SelectBranch : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            DataTable dt = BranchContext.GetAllowedBranches(Convert.ToInt32(Session["User_ID"]));
            if (dt.Rows.Count == 0)
            {
                lblMessage.Text = "You have no branch access. Please contact the administrator.";
                btnEnter.Enabled = false;
                return;
            }
            if (dt.Rows.Count == 1) { Enter(Convert.ToInt32(dt.Rows[0]["Branch_ID"])); return; }

            ddlBranch.DataSource = dt;
            ddlBranch.DataTextField = "Branch_Name";
            ddlBranch.DataValueField = "Branch_ID";
            ddlBranch.DataBind();
        }

        protected void btnEnter_Click(object sender, EventArgs e)
        {
            int id;
            if (int.TryParse(ddlBranch.SelectedValue, out id)) Enter(id);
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
