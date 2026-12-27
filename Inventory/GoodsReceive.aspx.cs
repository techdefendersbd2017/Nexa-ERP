using Nexa_ERP.Connection;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.Inventory
{
    /// <summary>
    /// Goods Receive — এখন Purchase Order (PO) এর বিপরীতে।
    ///   Requisition → (Purchase Manager) PO → (Store) Goods Receive → Stock Ledger
    /// শুধু সেই PO দেখা ও Receive করা যায় যার Receiving Store এ লগইন User এর CanReceive Permission আছে।
    /// </summary>
    public partial class GoodsReceive : Nexa_ERP.Security.SecurePage
    {
        SqlConnection con;
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();

        private const int PoConfirmedStatusId = 1;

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

        // এই PO এর Store এ আমার Receive Permission আছে কিনা (ListView2/3 থেকে ব্যবহৃত)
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
            LoadPoList();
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
            catch (Exception ex) { ddlStore.Items.Clear(); ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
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
        //  List : আমার Store এর Confirmed PO
        // =============================================================
        protected void btnSearch_Click(object sender, EventArgs e) { LoadPoList(); }

        private void LoadPoList()
        {
            int storeId;
            int? pStore = int.TryParse(ddlStore.SelectedValue, out storeId) ? (int?)storeId : null;

            const string sql = @"
                SELECT TOP 500
                        s.PoId, s.PoNo, s.PoDate, s.SupplierName, s.RequisitionNo, s.StoreName, s.DeliveryDate,
                        s.PoQty, s.ReceivedQty, s.BalanceQty
                FROM    dbo.vw_PoSummary s
                        INNER JOIN dbo.fn_EffectiveStorePermission(@U, @R) p ON p.StoreId = s.StoreId AND p.CanReceive = 1
                WHERE   s.StatusId = @Confirmed
                  AND   (@StoreId IS NULL OR s.StoreId = @StoreId)
                  AND   (@PoNo = N'' OR s.PoNo LIKE N'%' + @PoNo + N'%')
                  AND   (@Sup  = N'' OR s.SupplierName LIKE N'%' + @Sup + N'%')
                  AND   (@RS = ''
                         OR (@RS = 'O' AND s.BalanceQty > 0)
                         OR (@RS = 'P' AND s.ReceivedQty = 0)
                         OR (@RS = 'H' AND s.ReceivedQty > 0 AND s.BalanceQty > 0)
                         OR (@RS = 'C' AND s.BalanceQty <= 0))
                ORDER BY s.PoId DESC";

            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@U", SqlDbType.NVarChar, 50).Value = MyUserId;
                    cmd.Parameters.Add("@R", SqlDbType.Int).Value = MyRoleId;
                    cmd.Parameters.Add("@Confirmed", SqlDbType.Int).Value = PoConfirmedStatusId;
                    cmd.Parameters.Add("@StoreId", SqlDbType.Int).Value = (object)pStore ?? DBNull.Value;
                    cmd.Parameters.Add("@PoNo", SqlDbType.NVarChar, 30).Value = txtSearchPoNo.Text.Trim();
                    cmd.Parameters.Add("@Sup", SqlDbType.NVarChar, 100).Value = txtSearchSupplier.Text.Trim();
                    cmd.Parameters.Add("@RS", SqlDbType.VarChar, 1).Value = ddlRcvStatus.SelectedValue;

                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    ListView1.DataSource = dt;
                    ListView1.DataBind();
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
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
        private void LoadDetail(int poId)
        {
            DataTable master = new DataTable(), items = new DataTable(), history = new DataTable();
            bool allowed = false;

            try
            {
                con = conn.openConnection();

                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT PoNo, PoDate, StatusId, SupplierName, RequisitionNo, StoreId, StoreName,
                             CurrencyName, ConvRate, CreatedBy, Remarks
                      FROM   dbo.vw_PoSummary
                      WHERE  PoId = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = poId;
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
                        cmd.Parameters.Add("@S", SqlDbType.Int).Value = master.Rows[0]["StoreId"] == DBNull.Value ? 0 : Convert.ToInt32(master.Rows[0]["StoreId"]);
                        allowed = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    }
                }

                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT d.ItemId, i.ItemName, u.UnitName, v.PoQty, v.ReceivedQty, v.BalanceQty
                      FROM   dbo.PurchaseOrderDetails d
                             INNER JOIN dbo.vw_PoReceiveStatus v ON v.PoId = d.PoId AND v.ItemId = d.ItemId
                             INNER JOIN dbo.ItemName i ON i.ItemId = d.ItemId
                             LEFT  JOIN dbo.ItemUnit u ON u.UnitId = i.UnitId
                      WHERE  d.PoId = @Id
                      ORDER BY d.PoDetailId", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = poId;
                    new SqlDataAdapter(cmd).Fill(items);
                }

                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT g.ReceiveId, g.ReceiveNo, g.ReceiveDate, g.ChallanNo, g.Remarks, g.ReceivedBy, g.StatusId,
                             (SELECT SUM(x.ReceiveQty) FROM dbo.GoodsReceiveDetails x WHERE x.ReceiveId = g.ReceiveId) AS TotalQty
                      FROM   dbo.GoodsReceiveMaster g
                      WHERE  g.PoId = @Id
                      ORDER BY g.ReceiveId DESC", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = poId;
                    new SqlDataAdapter(cmd).Fill(history);
                }
            }
            catch (Exception ex) { CloseConnection(); ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); return; }
            finally { CloseConnection(); }

            if (master.Rows.Count == 0) { ShowAlert("Purchase Order not found."); LoadPoList(); return; }
            if (!allowed) { ShowAlert("Your role does not have Receive permission for this store."); LoadPoList(); return; }

            DataRow m = master.Rows[0];
            bool confirmed = Convert.ToInt32(m["StatusId"]) == PoConfirmedStatusId;
            decimal balance = 0;
            foreach (DataRow r in items.Rows) balance += Convert.ToDecimal(r["BalanceQty"]);

            CanReceiveNow = allowed && confirmed;     // bind এর আগে ঠিক করা

            lblPoNo.Text = Convert.ToString(m["PoNo"]);
            lblPoDate.Text = Convert.ToDateTime(m["PoDate"]).ToString("dd-MMM-yyyy");
            lblSupplier.Text = Convert.ToString(m["SupplierName"]);
            lblReqNo.Text = Convert.ToString(m["RequisitionNo"]);
            lblStore.Text = Convert.ToString(m["StoreName"]);
            lblCurrency.Text = Convert.ToString(m["CurrencyName"]) + " (Rate " + Convert.ToDecimal(m["ConvRate"]).ToString("0.######") + ")";
            lblPoBy.Text = Convert.ToString(m["CreatedBy"]);
            lblMasterRemarks.Text = Convert.ToString(m["Remarks"]);

            ListView2.DataSource = items; ListView2.DataBind();
            ListView3.DataSource = history; ListView3.DataBind();

            hfPoId.Value = poId.ToString();
            ViewState["SaveToken"] = Guid.NewGuid();     // একই ফর্ম দুইবার Save ঠেকানোর জন্য
            lblFormTitle.Text = "Goods Receive (" + lblPoNo.Text + ")";
            txtReceiveDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtChallan.Text = string.Empty;
            txtRemarks.Text = string.Empty;

            bool canEntry = CanReceiveNow && balance > 0;
            pnlEntry.Visible = CanReceiveNow;
            btnReceive.Visible = canEntry;

            pnlMsg.Visible = true;
            const string box = "mt-4 rounded border px-3 py-2 text-sm ";
            if (!confirmed)
            {
                lblMsg.Text = "This Purchase Order is cancelled, so it cannot be received.";
                pnlMsg.CssClass = box + "bg-red-50 border-red-300 text-red-800";
            }
            else if (balance <= 0)
            {
                lblMsg.Text = "All quantity of this Purchase Order has been received.";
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
            hfPoId.Value = string.Empty;
            pnlDetail.Visible = false;
            pnlList.Visible = true;
            LoadPoList();
        }

        // =============================================================
        //  Receive (Insert)
        // =============================================================
        protected void btnReceive_Click(object sender, EventArgs e)
        {
            if (!EnsureAdd()) return;

            int poId;
            if (!int.TryParse(hfPoId.Value, out poId)) { ShowAlert("No purchase order selected."); return; }

            DateTime rd;
            if (!DateTime.TryParseExact(txtReceiveDate.Text.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out rd))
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
                if (!decimal.TryParse(txt, NumberStyles.Number, CultureInfo.InvariantCulture, out q) || q < 0 || q >= 1000000000m)
                { ShowAlert("Receive Qty must be a valid number."); return; }
                if (q == 0 || !int.TryParse(h.Value, out itemId)) continue;

                xml.Append("<row i=\"" + itemId + "\" q=\"" + Math.Round(q, 4).ToString(CultureInfo.InvariantCulture) + "\"/>");
                count++;
            }
            xml.Append("</rows>");

            if (count == 0) { ShowAlert("Enter at least one Receive Qty."); return; }

            Guid token = ViewState["SaveToken"] is Guid ? (Guid)ViewState["SaveToken"] : Guid.NewGuid();

            RunProc("dbo.sp_GoodsReceive_Save", poId, cmd =>
            {
                cmd.Parameters.Add("@PoId", SqlDbType.Int).Value = poId;
                cmd.Parameters.Add("@ReceiveDate", SqlDbType.Date).Value = rd;
                cmd.Parameters.Add("@ChallanNo", SqlDbType.NVarChar, 50).Value = txtChallan.Text.Trim();
                cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, 500).Value = txtRemarks.Text.Trim();
                cmd.Parameters.Add("@UserId", SqlDbType.NVarChar, 50).Value = MyUserId;
                cmd.Parameters.Add("@RoleId", SqlDbType.Int).Value = MyRoleId;
                cmd.Parameters.Add("@DetailXml", SqlDbType.Xml).Value = xml.ToString();
                cmd.Parameters.Add("@SaveToken", SqlDbType.UniqueIdentifier).Value = token;
            });
        }

        // =============================================================
        //  Cancel (Update — Stock reverse)
        // =============================================================
        protected void ListView3_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            if (e.CommandName != "CancelRcv") return;
            if (!EnsureDelete()) return;

            int poId;
            if (!int.TryParse(hfPoId.Value, out poId)) return;

            if (string.IsNullOrWhiteSpace(txtRemarks.Text))
            { ShowAlert("Please write the reason in Remarks to cancel."); return; }

            int receiveId = Convert.ToInt32(e.CommandArgument);
            RunProc("dbo.sp_GoodsReceive_Cancel", poId, cmd =>
            {
                cmd.Parameters.Add("@ReceiveId", SqlDbType.Int).Value = receiveId;
                cmd.Parameters.Add("@UserId", SqlDbType.NVarChar, 50).Value = MyUserId;
                cmd.Parameters.Add("@RoleId", SqlDbType.Int).Value = MyRoleId;
                cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, 500).Value = txtRemarks.Text.Trim();
            });
        }

        // Stored procedure চালিয়ে ফলাফল দেখায়, তারপর Detail রিফ্রেশ করে
        private void RunProc(string procName, int poId, Action<SqlCommand> addParams)
        {
            string message = "";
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
                    message = Convert.ToString(pMsg.Value);
                }
            }
            catch (Exception ex) { message = Nexa_ERP.Security.ErrorHelper.Safe(ex); }
            finally { CloseConnection(); }

            LoadDetail(poId);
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
            string safe = HttpUtility.JavaScriptStringEncode(message ?? string.Empty);
            ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), "alert('" + safe + "');", true);
        }
    }
}