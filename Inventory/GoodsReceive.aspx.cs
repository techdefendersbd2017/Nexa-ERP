using Nexa_ERP.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.Inventory
{
    public partial class GoodsReceive : System.Web.UI.Page
    {
        SqlConnection con;
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();

        private const int ApprovedStatusId = 3;

        // ⚠ User সবসময় Session থেকে (hidden field ভরসা করা যায় না)
        private string MyUserId
        {
            get { return Session["UserId"] != null ? Session["UserId"].ToString() : ""; }
        }

        // ⚠ Permission User অথবা Role অনুযায়ী (User সারি থাকলে Role বাদ) — দুটোই Session থেকে
        private int MyRoleId
        {
            get
            {
                int r;
                return (Session["RoleId"] != null && int.TryParse(Session["RoleId"].ToString(), out r)) ? r : 0;
            }
        }

        // এই Requisition এর Store এ আমার Receive Permission আছে কিনা (ListView2/3 থেকে ব্যবহৃত)
        protected bool CanReceiveNow
        {
            get { return ViewState["CanReceiveNow"] != null && (bool)ViewState["CanReceiveNow"]; }
            set { ViewState["CanReceiveNow"] = value; }
        }

        // =============================================================
        //  Page Load
        // =============================================================
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            BindStores();
            ShowWhoAmI();
            LoadRequisitionList();
        }

        // শুধু যে Store এ আমার CanReceive = 1
        private void BindStores()
        {
            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT s.StoreId, s.StoreName
                      FROM   dbo.CrateStore s
                             INNER JOIN dbo.fn_EffectiveStorePermission(@U, @R) p ON p.StoreId = s.StoreId
                      WHERE  p.CanReceive = 1
                      ORDER BY s.StoreName", con))
                {
                    cmd.Parameters.Add("@U", SqlDbType.NVarChar, 50).Value = MyUserId;
                    cmd.Parameters.Add("@R", SqlDbType.Int).Value = MyRoleId;
                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    ddlStore.DataSource = dt;
                    ddlStore.DataTextField = "StoreName";
                    ddlStore.DataValueField = "StoreId";
                    ddlStore.DataBind();
                }
            }
            catch (Exception ex) { ddlStore.Items.Clear(); ShowAlert(ex.Message); }
            finally { CloseConnection(); }

            ddlStore.Items.Insert(0, new ListItem("--All My Stores--", ""));
        }

        private void ShowWhoAmI()
        {
            string user = string.IsNullOrEmpty(MyUserId) ? "(unknown user)" : MyUserId;
            if (ddlStore.Items.Count <= 1)
            {
                lblWho.Text = "User: " + user + " | Role Id: " + MyRoleId + " — You do not have Receive permission for any store. Please contact the administrator.";
                pnlWho.CssClass = "flex items-center gap-2 rounded border px-3 py-2 text-sm bg-red-50 border-red-300 text-red-800";
            }
            else
            {
                lblWho.Text = "User: " + user + " | Role Id: " + MyRoleId + " | Receive permission: " + (ddlStore.Items.Count - 1) + " store(s)";
            }
        }

        // =============================================================
        //  Badge helpers
        // =============================================================
        protected string GetRcvText(object rcv, object bal)
        {
            if (Convert.ToDecimal(bal) <= 0) return "Completed";
            return Convert.ToDecimal(rcv) > 0 ? "Partial" : "Pending";
        }

        protected string GetRcvBadge(object rcv, object bal)
        {
            if (Convert.ToDecimal(bal) <= 0) return "bg-green-100 text-green-700";
            return Convert.ToDecimal(rcv) > 0 ? "bg-blue-100 text-blue-700" : "bg-amber-100 text-amber-700";
        }

        // =============================================================
        //  List
        // =============================================================
        protected void btnSearch_Click(object sender, EventArgs e) { LoadRequisitionList(); }

        private void LoadRequisitionList()
        {
            int storeId;
            int? pStore = int.TryParse(ddlStore.SelectedValue, out storeId) ? (int?)storeId : null;

            const string sql = @"
                SELECT  m.RequisitionId, m.RequisitionNo, m.RequisitionDate, b.BranchName, s.StoreName, m.RequisitionBy,
                        SUM(v.ApprovedQty) AS AppQty, SUM(v.ReceivedQty) AS RcvQty, SUM(v.BalanceQty) AS BalQty
                FROM    dbo.PurchaseRequisitionMaster m
                        INNER JOIN dbo.fn_EffectiveStorePermission(@U, @R) p ON p.StoreId = m.ReceivingStoreId
                               AND p.CanReceive = 1
                        INNER JOIN dbo.vw_PRReceiveStatus v ON v.RequisitionId = m.RequisitionId
                        LEFT JOIN dbo.BranchInformation b ON b.BranchID = m.BranchId
                        LEFT JOIN dbo.CrateStore s ON s.StoreId = m.ReceivingStoreId
                WHERE   m.StatusId = @Approved
                  AND   (@StoreId IS NULL OR m.ReceivingStoreId = @StoreId)
                  AND   (@ReqNo = '' OR m.RequisitionNo LIKE '%' + @ReqNo + '%')
                GROUP BY m.RequisitionId, m.RequisitionNo, m.RequisitionDate, b.BranchName, s.StoreName, m.RequisitionBy
                HAVING  (@RS = ''
                         OR (@RS = 'O' AND SUM(v.BalanceQty) > 0)
                         OR (@RS = 'P' AND SUM(v.ReceivedQty) = 0)
                         OR (@RS = 'H' AND SUM(v.ReceivedQty) > 0 AND SUM(v.BalanceQty) > 0)
                         OR (@RS = 'C' AND SUM(v.BalanceQty) <= 0))
                ORDER BY m.RequisitionId DESC";

            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@U", SqlDbType.NVarChar, 50).Value = MyUserId;
                    cmd.Parameters.Add("@R", SqlDbType.Int).Value = MyRoleId;
                    cmd.Parameters.Add("@Approved", SqlDbType.Int).Value = ApprovedStatusId;
                    cmd.Parameters.Add("@StoreId", SqlDbType.Int).Value = (object)pStore ?? DBNull.Value;
                    cmd.Parameters.Add("@ReqNo", SqlDbType.NVarChar, 30).Value = txtSearchReqNo.Text.Trim();
                    cmd.Parameters.Add("@RS", SqlDbType.VarChar, 1).Value = ddlRcvStatus.SelectedValue;

                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    ListView1.DataSource = dt;
                    ListView1.DataBind();
                }
            }
            catch (SqlException ex) { if (ex.Number != 208) ShowAlert(ex.Message); }
            catch (Exception ex) { ShowAlert(ex.Message); }
            finally { CloseConnection(); }
        }

        protected void ListView1_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            if (e.CommandName != "Open") return;
            LoadDetail(Convert.ToInt32(e.CommandArgument));
        }

        // =============================================================
        //  Detail
        // =============================================================
        private void LoadDetail(int reqId)
        {
            DataTable master = new DataTable(), items = new DataTable(), history = new DataTable();
            bool allowed = false;

            try
            {
                con = conn.openConnection();

                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT m.RequisitionNo, m.RequisitionDate, m.RequisitionBy, m.Remarks, m.StatusId, m.ReceivingStoreId,
                             b.BranchName, dp.DepartmentName, s.StoreName
                      FROM   dbo.PurchaseRequisitionMaster m
                             LEFT JOIN dbo.BranchInformation b  ON b.BranchID = m.BranchId
                             LEFT JOIN dbo.Department        dp ON dp.DepartmentId = m.DepartmentId
                             LEFT JOIN dbo.CrateStore        s  ON s.StoreId = m.ReceivingStoreId
                      WHERE  m.RequisitionId = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = reqId;
                    new SqlDataAdapter(cmd).Fill(master);
                }

                if (master.Rows.Count > 0)
                {
                    using (SqlCommand cmd = new SqlCommand(
                        @"SELECT COUNT(*) FROM dbo.fn_EffectiveStorePermission(@U, @R)
                          WHERE StoreId = @S AND CanReceive = 1", con))
                    {
                        cmd.Parameters.Add("@U", SqlDbType.NVarChar, 50).Value = MyUserId;
                        cmd.Parameters.Add("@R", SqlDbType.Int).Value = MyRoleId;
                        cmd.Parameters.Add("@S", SqlDbType.Int).Value = master.Rows[0]["ReceivingStoreId"] == DBNull.Value ? 0 : Convert.ToInt32(master.Rows[0]["ReceivingStoreId"]);
                        allowed = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    }
                }

                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT d.ItemId, i.ItemName, u.UnitName, v.ApprovedQty, v.ReceivedQty, v.BalanceQty
                      FROM   dbo.PurchaseRequisitionDetails d
                             INNER JOIN dbo.vw_PRReceiveStatus v ON v.RequisitionId = d.RequisitionId AND v.ItemId = d.ItemId
                             INNER JOIN dbo.ItemName i ON i.ItemId = d.ItemId
                             LEFT JOIN  dbo.ItemUnit u ON u.UnitId = i.UnitId
                      WHERE  d.RequisitionId = @Id
                      ORDER BY d.ItemId", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = reqId;
                    new SqlDataAdapter(cmd).Fill(items);
                }

                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT g.ReceiveId, g.ReceiveNo, g.ReceiveDate, g.ChallanNo, g.Remarks, g.ReceivedBy, g.StatusId,
                             (SELECT SUM(x.ReceiveQty) FROM dbo.GoodsReceiveDetails x WHERE x.ReceiveId = g.ReceiveId) AS TotalQty
                      FROM   dbo.GoodsReceiveMaster g
                      WHERE  g.RequisitionId = @Id
                      ORDER BY g.ReceiveId DESC", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = reqId;
                    new SqlDataAdapter(cmd).Fill(history);
                }
            }
            catch (Exception ex) { CloseConnection(); ShowAlert(ex.Message); return; }
            finally { CloseConnection(); }

            if (master.Rows.Count == 0) { ShowAlert("Requisition not found."); LoadRequisitionList(); return; }
            if (!allowed) { ShowAlert("Your role does not have Receive permission for this store."); LoadRequisitionList(); return; }

            DataRow m = master.Rows[0];
            bool approved = Convert.ToInt32(m["StatusId"]) == ApprovedStatusId;
            decimal balance = 0;
            foreach (DataRow r in items.Rows) balance += Convert.ToDecimal(r["BalanceQty"]);

            CanReceiveNow = allowed && approved;     // bind এর আগে ঠিক করা

            lblReqNo.Text = m["RequisitionNo"].ToString();
            lblReqDate.Text = Convert.ToDateTime(m["RequisitionDate"]).ToString("dd-MMM-yyyy");
            lblBranch.Text = m["BranchName"].ToString();
            lblDepartment.Text = m["DepartmentName"].ToString();
            lblStore.Text = m["StoreName"].ToString();
            lblReqBy.Text = m["RequisitionBy"].ToString();
            lblMasterRemarks.Text = m["Remarks"].ToString();

            ListView2.DataSource = items; ListView2.DataBind();
            ListView3.DataSource = history; ListView3.DataBind();

            hfRequisitionId.Value = reqId.ToString();
            lblFormTitle.Text = "Goods Receive (" + lblReqNo.Text + ")";
            txtReceiveDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtChallan.Text = string.Empty;
            txtRemarks.Text = string.Empty;

            bool canEntry = CanReceiveNow && balance > 0;
            pnlEntry.Visible = CanReceiveNow;
            btnReceive.Visible = canEntry;

            pnlMsg.Visible = true;
            const string box = "mt-4 rounded border px-3 py-2 text-sm ";
            if (!approved)
            {
                lblMsg.Text = "This requisition is not fully approved yet, so it cannot be received.";
                pnlMsg.CssClass = box + "bg-red-50 border-red-300 text-red-800";
            }
            else if (balance <= 0)
            {
                lblMsg.Text = "All approved quantity has been received.";
                pnlMsg.CssClass = box + "bg-green-50 border-green-300 text-green-800";
            }
            else
            {
                lblMsg.Text = "Enter the Receive Qty for each item (cannot exceed Balance). Partial receive is allowed.";
                pnlMsg.CssClass = box + "bg-blue-50 border-blue-300 text-blue-800";
            }

            pnlList.Visible = false;
            pnlDetail.Visible = true;
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            hfRequisitionId.Value = string.Empty;
            pnlDetail.Visible = false;
            pnlList.Visible = true;
            LoadRequisitionList();
        }

        // =============================================================
        //  Receive (Insert)
        // =============================================================
        protected void btnReceive_Click(object sender, EventArgs e)
        {
            int reqId;
            if (!int.TryParse(hfRequisitionId.Value, out reqId)) { ShowAlert("No requisition selected."); return; }

            DateTime rd;
            if (!DateTime.TryParse(txtReceiveDate.Text, CultureInfo.InvariantCulture, DateTimeStyles.None, out rd))
            { ShowAlert("Please select a valid Receive Date."); return; }

            StringBuilder xml = new StringBuilder("<rows>");
            int count = 0;
            foreach (ListViewDataItem it in ListView2.Items)
            {
                TextBox t = it.FindControl("txtRcvQty") as TextBox;
                HiddenField h = it.FindControl("hfItemId") as HiddenField;
                if (t == null || h == null || !t.Enabled) continue;

                string txt = t.Text.Trim();
                if (txt.Length == 0) continue;

                decimal q; int itemId;
                if (!decimal.TryParse(txt, out q) || q < 0) { ShowAlert("Receive Qty must be a valid number."); return; }
                if (q == 0 || !int.TryParse(h.Value, out itemId)) continue;

                xml.Append("<row i=\"" + itemId + "\" q=\"" + q.ToString(CultureInfo.InvariantCulture) + "\"/>");
                count++;
            }
            xml.Append("</rows>");

            if (count == 0) { ShowAlert("Enter at least one Receive Qty."); return; }

            RunProc("dbo.sp_GoodsReceive_Save", reqId, cmd =>
            {
                cmd.Parameters.Add("@RequisitionId", SqlDbType.Int).Value = reqId;
                cmd.Parameters.Add("@ReceiveDate", SqlDbType.Date).Value = rd;
                cmd.Parameters.Add("@ChallanNo", SqlDbType.NVarChar, 50).Value = txtChallan.Text.Trim();
                cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, 500).Value = txtRemarks.Text.Trim();
                cmd.Parameters.Add("@UserId", SqlDbType.NVarChar, 50).Value = MyUserId;
                cmd.Parameters.Add("@RoleId", SqlDbType.Int).Value = MyRoleId;
                cmd.Parameters.Add("@DetailXml", SqlDbType.Xml).Value = xml.ToString();
            });
        }

        // =============================================================
        //  Cancel (Update — Stock reverse)
        // =============================================================
        protected void ListView3_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            if (e.CommandName != "CancelRcv") return;

            int reqId;
            if (!int.TryParse(hfRequisitionId.Value, out reqId)) return;

            if (string.IsNullOrWhiteSpace(txtRemarks.Text))
            { ShowAlert("Please write the reason in Remarks to cancel."); return; }

            int receiveId = Convert.ToInt32(e.CommandArgument);
            RunProc("dbo.sp_GoodsReceive_Cancel", reqId, cmd =>
            {
                cmd.Parameters.Add("@ReceiveId", SqlDbType.Int).Value = receiveId;
                cmd.Parameters.Add("@UserId", SqlDbType.NVarChar, 50).Value = MyUserId;
                cmd.Parameters.Add("@RoleId", SqlDbType.Int).Value = MyRoleId;
                cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, 500).Value = txtRemarks.Text.Trim();
            });
        }

        // Stored procedure চালিয়ে ফলাফল দেখায়, তারপর Detail রিফ্রেশ করে
        private void RunProc(string procName, int reqId, Action<SqlCommand> addParams)
        {
            int code = -1; string message = "";
            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand(procName, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    addParams(cmd);
                    var pCode = new SqlParameter("@ResultCode", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    var pMsg = new SqlParameter("@ResultMessage", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(pCode);
                    cmd.Parameters.Add(pMsg);
                    cmd.ExecuteNonQuery();
                    code = Convert.ToInt32(pCode.Value);
                    message = Convert.ToString(pMsg.Value);
                }
            }
            catch (Exception ex) { message = ex.Message; }
            finally { CloseConnection(); }

            LoadDetail(reqId);
            ShowAlert(message);
        }

        // =============================================================
        //  Helpers
        // =============================================================
        private void CloseConnection()
        {
            if (con != null && con.State == ConnectionState.Open) con.Close();
        }

        private void ShowAlert(string message)
        {
            string safe = (message ?? string.Empty).Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ");
            ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), "alert('" + safe + "');", true);
        }
    }
}
