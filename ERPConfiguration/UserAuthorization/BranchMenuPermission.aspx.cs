using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Nexa_ERP.Connection;
using Nexa_ERP.Security;

namespace Nexa_ERP.ERPConfiguration.UserAuthorization
{
    public partial class BranchMenuPermission : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!BranchMenuGuard.IsDeveloper(Session["User_ID"]))
            {
                Response.StatusCode = 403;
                Response.End();
                return;
            }
            if (IsPostBack) return;

            // ডেভেলপার ইউজারের যে ব্রাঞ্চগুলোতে অ্যাক্সেস আছে
            ddlBranch.DataSource = BranchContext.GetAllowedBranches(Convert.ToInt32(Session["User_ID"]));
            ddlBranch.DataTextField = "Branch_Name";
            ddlBranch.DataValueField = "Branch_ID";
            ddlBranch.DataBind();

            LoadForms();
            MarkAllowed();
        }

        private void LoadForms()
        {
            var dt = new DataTable();
            var conn = new Database_Connection();
            using (SqlConnection con = conn.openConnection())
            using (var cmd = new SqlCommand(
                @"SELECT f.Form_ID,
                         m.Module_Name + N' › ' + n.Menu_Name + N' › ' + f.Form_Name AS Title
                  FROM dbo.Form_Information f
                  INNER JOIN dbo.Module_Information m ON f.Module_ID = m.Module_ID
                  INNER JOIN dbo.Menu_Information n ON f.Menu_ID = n.Menu_ID
                  WHERE f.Is_Active=1 AND m.is_Active=1 AND n.Is_Active=1
                  ORDER BY m.SortingNo, n.Menu_ID, f.SortingNo", con))
            {
                new SqlDataAdapter(cmd).Fill(dt);
            }
            cblForms.DataSource = dt;
            cblForms.DataTextField = "Title";
            cblForms.DataValueField = "Form_ID";
            cblForms.DataBind();
        }

        private void MarkAllowed()
        {
            chkAll.Checked = false;
            if (ddlBranch.SelectedValue == "") return;

            HashSet<int> allowed = BranchMenuGuard.AllowedFormIds(int.Parse(ddlBranch.SelectedValue));
            foreach (ListItem item in cblForms.Items)
                item.Selected = allowed.Contains(int.Parse(item.Value));
        }

        protected void ddlBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            MarkAllowed();
        }

        protected void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            foreach (ListItem item in cblForms.Items) item.Selected = chkAll.Checked;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ddlBranch.SelectedValue == "") return;
            int branchId = int.Parse(ddlBranch.SelectedValue);
            int userId = Convert.ToInt32(Session["User_ID"]);

            using (var con = new SqlConnection(BranchMenuGuard.MasterConnectionString))
            {
                con.Open();
                // কোনো ধাপ ব্যর্থ হলে পুরোনো পারমিশন অক্ষত থাকবে
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    using (var del = new SqlCommand(
                        "DELETE FROM dbo.Branch_Form_Permission WHERE Branch_ID=@B", con, tx))
                    {
                        del.Parameters.AddWithValue("@B", branchId);
                        del.ExecuteNonQuery();
                    }
                    foreach (ListItem item in cblForms.Items)
                    {
                        if (!item.Selected) continue;
                        using (var ins = new SqlCommand(
                            "INSERT INTO dbo.Branch_Form_Permission (Branch_ID, Form_ID, Created_By) VALUES (@B,@F,@U)", con, tx))
                        {
                            ins.Parameters.AddWithValue("@B", branchId);
                            ins.Parameters.AddWithValue("@F", int.Parse(item.Value));
                            ins.Parameters.AddWithValue("@U", userId);
                            ins.ExecuteNonQuery();
                        }
                    }
                    tx.Commit();
                }
            }
            lblMessage.Text = "সেভ হয়েছে।";
        }
    }
}