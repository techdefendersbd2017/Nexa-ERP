using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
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

            BindTree();
        }

        private static DataTable LoadForms()
        {
            var dt = new DataTable();
            var conn = new Database_Connection();
            using (SqlConnection con = conn.openConnection())
            using (var cmd = new SqlCommand(
                @"SELECT f.Form_ID, f.Form_Name, m.Module_ID, m.Module_Name, n.Menu_ID, n.Menu_Name
                  FROM dbo.Form_Information f
                  INNER JOIN dbo.Module_Information m ON f.Module_ID = m.Module_ID
                  INNER JOIN dbo.Menu_Information n ON f.Menu_ID = n.Menu_ID
                  WHERE f.Is_Active=1 AND m.is_Active=1 AND n.Is_Active=1
                  ORDER BY m.SortingNo, m.Module_ID, n.Menu_ID, f.SortingNo", con))
            {
                new SqlDataAdapter(cmd).Fill(dt);
            }
            return dt;
        }

        // Module > Menu > Form ট্রি
        private void BindTree()
        {
            if (ddlBranch.SelectedValue == "")
            {
                ltrTree.Text = "";
                btnSave.Enabled = false;
                return;
            }

            HashSet<int> allowed = BranchMenuGuard.AllowedFormIds(int.Parse(ddlBranch.SelectedValue));
            var html = new StringBuilder();

            foreach (var module in LoadForms().AsRows().GroupBy(r => r["Module_ID"].ToString()))
            {
                OpenNode(html, "module", module.First()["Module_Name"]);
                foreach (var menu in module.GroupBy(r => r["Menu_ID"].ToString()))
                {
                    OpenNode(html, "menu", menu.First()["Menu_Name"]);
                    foreach (DataRow form in menu)
                    {
                        int id = Convert.ToInt32(form["Form_ID"]);
                        html.AppendFormat(
                            "<div class='leaf'><input type='checkbox' name='formIds' id='f{0}' value='{0}'{1} />" +
                            "<label for='f{0}'>{2}</label></div>",
                            id, allowed.Contains(id) ? " checked" : "",
                            Server.HtmlEncode(form["Form_Name"].ToString()));
                    }
                    html.Append("</div></details>");
                }
                html.Append("</div></details>");
            }

            ltrTree.Text = html.ToString();
        }

        private void OpenNode(StringBuilder html, string cssClass, object name)
        {
            html.AppendFormat(
                "<details class='{0}'><summary><input type='checkbox' /><label>{1}</label></summary><div class='children'>",
                cssClass, Server.HtmlEncode(name.ToString()));
        }

        protected void ddlBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            BindTree();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ddlBranch.SelectedValue == "") return;
            int branchId = int.Parse(ddlBranch.SelectedValue);
            int userId = Convert.ToInt32(Session["User_ID"]);

            // টিক দেওয়া ফর্মগুলো; তালিকার বাইরের কোনো ID গ্রহণ করা হবে না
            var valid = new HashSet<int>(LoadForms().AsRows().Select(r => Convert.ToInt32(r["Form_ID"])));
            var selected = (Request.Form.GetValues("formIds") ?? new string[0])
                .Select(x => int.Parse(x)).Where(valid.Contains).Distinct().ToList();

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
                    foreach (int formId in selected)
                    {
                        using (var ins = new SqlCommand(
                            "INSERT INTO dbo.Branch_Form_Permission (Branch_ID, Form_ID, Created_By) VALUES (@B,@F,@U)", con, tx))
                        {
                            ins.Parameters.AddWithValue("@B", branchId);
                            ins.Parameters.AddWithValue("@F", formId);
                            ins.Parameters.AddWithValue("@U", userId);
                            ins.ExecuteNonQuery();
                        }
                    }
                    tx.Commit();
                }
            }
            BindTree();
            lblMessage.Text = "সেভ হয়েছে।";
        }
    }

    internal static class DataTableRows
    {
        // System.Data.DataSetExtensions রেফারেন্স ছাড়াই LINQ
        public static IEnumerable<DataRow> AsRows(this DataTable table)
        {
            return table.Rows.Cast<DataRow>().ToList();
        }
    }
}