using Nexa_ERP.Connection;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.Procurement
{
    /// <summary>
    /// আইটেম অনুযায়ী Requisition চাহিদা: একই আইটেম কত ব্রাঞ্চ/বিভাগ কতগুলো Requisition-এ চেয়েছে।
    /// ViewMode: A = সেটিং অনুযায়ী (Centralized ব্রাঞ্চ একসাথে, Branch-wise আলাদা), C = সব একসাথে, B = ব্রাঞ্চ ধরে।
    /// View পারমিশনে শুধু দেখা যায়; Procurement Group তৈরিতে Add পারমিশন লাগে।
    /// </summary>
    public partial class RequisitionDemand : Nexa_ERP.Security.SecurePage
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
            ApplyButtonPermissions(btnSaveGroup, null);
            if (IsPostBack) return;

            LoadDropDown(ddlBranch, "SELECT BranchID AS Id, BranchName AS Name FROM dbo.BranchInformation ORDER BY BranchName", "-- All Branches --");
            LoadDropDown(ddlDepartment, "SELECT DepartmentId AS Id, DepartmentName AS Name FROM dbo.Department ORDER BY DepartmentName", "-- All Departments --");
            LoadDropDown(ddlItem, "SELECT ItemId AS Id, ItemName AS Name FROM dbo.ItemName ORDER BY ItemName", "-- All Items --");
        }

        private void LoadDropDown(DropDownList ddl, string sql, string firstText)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    new SqlDataAdapter(cmd).Fill(dt);
                }
            }
            catch (Exception ex) { Alert("Load failed: " + Nexa_ERP.Security.ErrorHelper.Safe(ex)); }

            ddl.Items.Clear();
            ddl.Items.Add(new ListItem(firstText, ""));
            foreach (DataRow r in dt.Rows)
                ddl.Items.Add(new ListItem(Convert.ToString(r["Name"]), Convert.ToString(r["Id"])));
        }

        // ---------------------------------------------------------------
        //  ফিল্টার প্যারামিটার
        // ---------------------------------------------------------------
        private static object IntOrNull(string s)
        {
            int n;
            return int.TryParse(s, out n) && n > 0 ? (object)n : DBNull.Value;
        }

        private static object DateOrNull(string s)
        {
            DateTime d;
            return DateTime.TryParse(s, out d) ? (object)d.Date : DBNull.Value;
        }

        private void AddFilterParams(SqlCommand cmd)
        {
            cmd.Parameters.Add("@BranchId", SqlDbType.Int).Value = IntOrNull(ddlBranch.SelectedValue);
            cmd.Parameters.Add("@DepartmentId", SqlDbType.Int).Value = IntOrNull(ddlDepartment.SelectedValue);
            cmd.Parameters.Add("@FromDate", SqlDbType.Date).Value = DateOrNull(txtFrom.Text);
            cmd.Parameters.Add("@ToDate", SqlDbType.Date).Value = DateOrNull(txtTo.Text);
            cmd.Parameters.Add("@ViewMode", SqlDbType.Char, 1).Value = rblView.SelectedValue;
            cmd.Parameters.Add("@OpenOnly", SqlDbType.Bit).Value = chkOpenOnly.Checked;
            cmd.Parameters.Add("@IncludePending", SqlDbType.Bit).Value = chkPending.Checked;
        }

        // ---------------------------------------------------------------
        //  সারাংশ
        // ---------------------------------------------------------------
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            pnlDetail.Visible = false;
            lblResult.Text = string.Empty;
            BindSummary();
        }

        private void BindSummary()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand("sp_PRDemand_Summary", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@ItemId", SqlDbType.Int).Value = IntOrNull(ddlItem.SelectedValue);
                    AddFilterParams(cmd);
                    new SqlDataAdapter(cmd).Fill(dt);
                }
            }
            catch (Exception ex)
            {
                Alert("Demand load failed: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
                return;
            }

            gvSummary.DataSource = dt;
            gvSummary.DataBind();

            object total = dt.Rows.Count > 0 ? dt.Compute("SUM(AvailableQty)", "") : 0;
            lblSummaryInfo.Text = dt.Rows.Count + " row(s)  |  Total available: "
                + Convert.ToDecimal(total == DBNull.Value ? 0 : total).ToString("N2");
        }

        protected void gvSummary_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Detail") return;

            string[] a = Convert.ToString(e.CommandArgument).Split('|');
            if (a.Length < 2) return;

            hfItemId.Value = a[0];
            hfScopeKey.Value = a[1];

            GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;
            Label lbl = (Label)row.FindControl("lblItem");
            hfItemName.Value = lbl == null ? "" : lbl.Text;

            lblResult.Text = string.Empty;
            BindDetail();
        }

        // ---------------------------------------------------------------
        //  একটি আইটেমের Requisition লাইন
        // ---------------------------------------------------------------
        private void BindDetail()
        {
            int itemId, scopeKey;
            if (!int.TryParse(hfItemId.Value, out itemId)) return;
            int.TryParse(hfScopeKey.Value, out scopeKey);

            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand("sp_PRDemand_Detail", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@ItemId", SqlDbType.Int).Value = itemId;
                    cmd.Parameters.Add("@ScopeKey", SqlDbType.Int).Value = scopeKey;
                    AddFilterParams(cmd);
                    new SqlDataAdapter(cmd).Fill(dt);
                }
            }
            catch (Exception ex)
            {
                Alert("Detail load failed: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
                return;
            }

            gvDetail.DataSource = dt;
            gvDetail.DataBind();
            pnlDetail.Visible = true;
            lblDetailTitle.Text = Server.HtmlEncode(hfItemName.Value) + "  -  " + dt.Rows.Count + " requisition line(s)";
        }

        protected void gvDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;

            DataRowView drv = (DataRowView)e.Row.DataItem;
            CheckBox chk = (CheckBox)e.Row.FindControl("chkSel");
            TextBox txt = (TextBox)e.Row.FindControl("txtQty");

            decimal avail = drv["AvailQty"] == DBNull.Value ? 0 : Convert.ToDecimal(drv["AvailQty"]);
            bool approved = Convert.ToInt32(drv["StatusId"]) == 3;

            // শুধু Approved লাইন এবং বাকি পরিমাণ থাকলে Group-এ নেওয়া যায়
            bool selectable = approved && avail > 0;
            chk.Enabled = selectable;
            txt.Enabled = selectable;
            txt.Text = selectable ? avail.ToString("0.####", CultureInfo.InvariantCulture) : string.Empty;
        }

        // ---------------------------------------------------------------
        //  Procurement Group তৈরি
        // ---------------------------------------------------------------
        protected void btnSaveGroup_Click(object sender, EventArgs e)
        {
            if (!EnsureAdd()) return;

            int itemId;
            if (!int.TryParse(hfItemId.Value, out itemId))
            {
                Alert("Open an item's details first.");
                return;
            }

            DataTable lines = new DataTable();
            lines.Columns.Add("RequisitionId", typeof(int));
            lines.Columns.Add("ItemId", typeof(int));
            lines.Columns.Add("Qty", typeof(decimal));

            foreach (GridViewRow row in gvDetail.Rows)
            {
                if (row.RowType != DataControlRowType.DataRow) continue;

                CheckBox chk = (CheckBox)row.FindControl("chkSel");
                if (chk == null || !chk.Enabled || !chk.Checked) continue;

                int reqId = int.Parse(((HiddenField)row.FindControl("hfReqId")).Value);
                string txt = ((TextBox)row.FindControl("txtQty")).Text.Trim();

                decimal qty;
                if (!decimal.TryParse(txt, NumberStyles.Number, CultureInfo.InvariantCulture, out qty) || qty <= 0)
                {
                    Alert("Enter a valid quantity (greater than 0) for every ticked line.");
                    return;
                }
                lines.Rows.Add(reqId, itemId, qty);
            }

            if (lines.Rows.Count == 0)
            {
                Alert("Tick at least one requisition line.");
                return;
            }

            int code;
            string message, groupNo;
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand("sp_Consolidation_Create", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@ConsolidationDate", SqlDbType.Date).Value = DateTime.Today;
                    cmd.Parameters.Add("@ProcurementBranchId", SqlDbType.Int).Value = DBNull.Value;
                    cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, 500).Value = txtGroupRemarks.Text.Trim();
                    cmd.Parameters.Add("@UserId", SqlDbType.NVarChar, 50).Value = MyUserId;
                    cmd.Parameters.Add("@RoleId", SqlDbType.Int).Value = MyRoleId;

                    SqlParameter pl = cmd.Parameters.AddWithValue("@Lines", lines);
                    pl.SqlDbType = SqlDbType.Structured;
                    pl.TypeName = "dbo.PurchaseConsolidationLineType";

                    SqlParameter pId = cmd.Parameters.Add("@ConsolidationId", SqlDbType.Int); pId.Direction = ParameterDirection.Output;
                    SqlParameter pNo = cmd.Parameters.Add("@ConsolidationNo", SqlDbType.NVarChar, 30); pNo.Direction = ParameterDirection.Output;
                    SqlParameter pMode = cmd.Parameters.Add("@Mode", SqlDbType.Char, 1); pMode.Direction = ParameterDirection.Output;
                    SqlParameter pCode = cmd.Parameters.Add("@ResultCode", SqlDbType.Int); pCode.Direction = ParameterDirection.Output;
                    SqlParameter pMsg = cmd.Parameters.Add("@ResultMessage", SqlDbType.NVarChar, 200); pMsg.Direction = ParameterDirection.Output;

                    cmd.ExecuteNonQuery();

                    code = Convert.ToInt32(pCode.Value);
                    message = Convert.ToString(pMsg.Value);
                    groupNo = Convert.ToString(pNo.Value);
                }
            }
            catch (Exception ex)
            {
                Alert(Nexa_ERP.Security.ErrorHelper.Safe(ex));
                return;
            }

            if (code != 0)
            {
                Alert(message);
                return;
            }

            txtGroupRemarks.Text = string.Empty;
            BindSummary();
            BindDetail();
            lblResult.Text = "<div class='rounded bg-green-100 text-green-800 px-4 py-2'>"
                + Server.HtmlEncode(message)
                + " <a class='underline text-[#255C8C]' href='ProcurementConsolidation.aspx'>Open Procurement Groups</a></div>";
        }
    }
}
