using Nexa_ERP.Connection;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.Procurement
{
    /// <summary>
    /// Procurement Group (Consolidation) তালিকা ও অবস্থা পরিবর্তন।
    /// Confirm / PO Raised / Cancel -> Edit পারমিশন; Delete -> Delete পারমিশন।
    /// Centralized Group-এর ক্ষেত্রে SP আলাদাভাবে Purchase Manager যাচাই করে।
    /// </summary>
    public partial class ProcurementConsolidation : Nexa_ERP.Security.SecurePage
    {
        private static SqlConnection OpenDb()
        {
            return new DatabaseConnectionMerchandising().openConnection();
        }

        private string MyUserId
        {
            get { return Session["UserId"] != null ? Session["UserId"].ToString() : ""; }
        }

        private int MyRoleId
        {
            get
            {
                int r;
                return Session["RoleId"] != null && int.TryParse(Session["RoleId"].ToString(), out r) ? r : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            LoadBranches();
            BindList();
        }

        private void LoadBranches()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand("SELECT BranchID, BranchName FROM dbo.BranchInformation ORDER BY BranchName", con))
                {
                    new SqlDataAdapter(cmd).Fill(dt);
                }
            }
            catch (Exception ex) { Alert("Branch list load failed: " + Nexa_ERP.Security.ErrorHelper.Safe(ex)); }

            ddlBranch.Items.Clear();
            ddlBranch.Items.Add(new ListItem("-- All Branches --", ""));
            foreach (DataRow r in dt.Rows)
                ddlBranch.Items.Add(new ListItem(Convert.ToString(r["BranchName"]), Convert.ToString(r["BranchID"])));
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            pnlLines.Visible = false;
            BindList();
        }

        private void BindList()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand("sp_Consolidation_List", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    int status, branch;
                    cmd.Parameters.Add("@StatusId", SqlDbType.Int).Value =
                        int.TryParse(ddlStatus.SelectedValue, out status) ? (object)status : DBNull.Value;
                    cmd.Parameters.Add("@BranchId", SqlDbType.Int).Value =
                        int.TryParse(ddlBranch.SelectedValue, out branch) ? (object)branch : DBNull.Value;

                    new SqlDataAdapter(cmd).Fill(dt);
                }
            }
            catch (SqlException ex)
            {
                // 2812 = SP নেই (SQL স্ক্রিপ্ট এখনো চালানো হয়নি)
                Alert(ex.Number == 2812 ? "Run procurement_demand_consolidation.sql first." : Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
            catch (Exception ex) { Alert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }

            gvList.DataSource = dt;
            gvList.DataBind();
        }

        protected void gvList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            switch (e.CommandName)
            {
                case "ViewG":
                    ShowLines(id);
                    break;
                case "Confirm":
                    if (!EnsureEdit()) return;
                    SetStatus(id, 2);
                    break;
                case "PoRaised":
                    if (!EnsureEdit()) return;
                    SetStatus(id, 3);
                    break;
                case "CancelG":
                    if (!EnsureEdit()) return;
                    SetStatus(id, 4);
                    break;
                case "DeleteG":
                    if (!EnsureDelete()) return;
                    DeleteGroup(id);
                    break;
            }
        }

        private void SetStatus(int id, int newStatus)
        {
            string message;
            int code;
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand("sp_Consolidation_SetStatus", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@ConsolidationId", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@NewStatus", SqlDbType.TinyInt).Value = newStatus;
                    cmd.Parameters.Add("@UserId", SqlDbType.NVarChar, 50).Value = MyUserId;
                    cmd.Parameters.Add("@RoleId", SqlDbType.Int).Value = MyRoleId;
                    cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, 500).Value = txtReason.Text.Trim();
                    SqlParameter pc = cmd.Parameters.Add("@ResultCode", SqlDbType.Int); pc.Direction = ParameterDirection.Output;
                    SqlParameter pm = cmd.Parameters.Add("@ResultMessage", SqlDbType.NVarChar, 200); pm.Direction = ParameterDirection.Output;
                    cmd.ExecuteNonQuery();
                    code = Convert.ToInt32(pc.Value);
                    message = Convert.ToString(pm.Value);
                }
            }
            catch (Exception ex) { Alert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); return; }

            if (code == 0) txtReason.Text = string.Empty;
            BindList();
            Alert(message);
        }

        private void DeleteGroup(int id)
        {
            string message;
            int code;
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand("sp_Consolidation_Delete", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@ConsolidationId", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@UserId", SqlDbType.NVarChar, 50).Value = MyUserId;
                    cmd.Parameters.Add("@RoleId", SqlDbType.Int).Value = MyRoleId;
                    SqlParameter pc = cmd.Parameters.Add("@ResultCode", SqlDbType.Int); pc.Direction = ParameterDirection.Output;
                    SqlParameter pm = cmd.Parameters.Add("@ResultMessage", SqlDbType.NVarChar, 200); pm.Direction = ParameterDirection.Output;
                    cmd.ExecuteNonQuery();
                    code = Convert.ToInt32(pc.Value);
                    message = Convert.ToString(pm.Value);
                }
            }
            catch (Exception ex) { Alert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); return; }

            if (code == 0) pnlLines.Visible = false;
            BindList();
            Alert(message);
        }

        private void ShowLines(int id)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand("sp_Consolidation_GetLines", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@ConsolidationId", SqlDbType.Int).Value = id;
                    new SqlDataAdapter(cmd).Fill(ds);
                }
            }
            catch (Exception ex) { Alert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); return; }

            if (ds.Tables.Count < 2) return;

            gvLines.DataSource = ds.Tables[0];
            gvLines.DataBind();
            gvItems.DataSource = ds.Tables[1];
            gvItems.DataBind();

            lblLinesTitle.Text = "Group lines  -  " + ds.Tables[0].Rows.Count + " line(s), " + ds.Tables[1].Rows.Count + " item(s)";
            pnlLines.Visible = true;
        }
    }
}
