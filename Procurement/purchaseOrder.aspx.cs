using Nexa_ERP.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.Procurement
{
    /// <summary>
    /// Purchase Order
    ///   1) Approved Requisition (StatusId = 3) গুলো Purchase Manager এর Worklist এ আসে
    ///   2) Purchase Manager Worklist থেকে "Create PO" চাপলে সেই Requisition এর Item সহ PO ফর্ম খোলে
    ///   3) PO Save / Cancel সবই Stored Procedure এ (Permission, Balance, Lock সব DB তে যাচাই হয়)
    ///   4) PO হয়ে গেলে Store এর লোক Goods Receive পেজ থেকে PO অনুযায়ী মাল Receive করে
    /// </summary>
    public partial class purchaseOrder : System.Web.UI.Page
    {
        // প্রতিবার নতুন object, কারণ using শেষে Dispose হলে পুরনো connection এর ConnectionString মুছে যায়
        private static SqlConnection OpenDb()
        {
            return new DatabaseConnectionMerchandising().openConnection();
        }

        // Requisition এর Item : Approved, আগের PO ও বাকি Qty
        private const string ReqItemSql =
            @"SELECT v.ItemId, i.ItemName, u.UnitName,
                     CAST(v.ApprovedQty AS DECIMAL(18,4)) AS ApprovedQty,
                     CAST(v.PoQty       AS DECIMAL(18,4)) AS PoQty,
                     CAST(v.BalanceQty  AS DECIMAL(18,4)) AS BalanceQty,
                     CAST(ISNULL(v.Rate, 0) AS DECIMAL(18,4)) AS Rate
              FROM   dbo.vw_PRPoStatus v
                     INNER JOIN dbo.ItemName i ON i.ItemId = v.ItemId
                     LEFT  JOIN dbo.ItemUnit u ON u.UnitId = i.UnitId
              WHERE  v.RequisitionId = @ReqId AND v.BalanceQty > 0
              ORDER BY i.ItemName";

        private class PoLine
        {
            public int ItemId;
            public decimal Qty;
            public decimal Rate;
            public string Remarks;
        }

        #region Session / Permission

        private string MyUserId
        {
            get { return Session["UserId"] != null ? Session["UserId"].ToString().Trim() : ""; }
        }

        private int MyRoleId
        {
            get
            {
                int r;
                return (Session["RoleId"] != null && int.TryParse(Session["RoleId"].ToString(), out r)) ? r : 0;
            }
        }

        private bool? canManage;

        // Purchase Manager কিনা — DB ফাংশনই চূড়ান্ত (User এর নিজের সারি থাকলে সেটা, না থাকলে Role এর সারি)
        private bool CanManage
        {
            get
            {
                if (canManage.HasValue) return canManage.Value;
                if (MyUserId.Length == 0) return false;

                try
                {
                    object v = Scalar("SELECT dbo.fn_IsPurchaseManager(@U, @R)",
                        P("@U", SqlDbType.NVarChar, MyUserId),
                        P("@R", SqlDbType.Int, MyRoleId));
                    canManage = v != null && v != DBNull.Value && Convert.ToBoolean(v);
                }
                catch (Exception ex)
                {
                    ShowAlert(ex.Message);
                    canManage = false;
                }
                return canManage.Value;
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (MyUserId.Length == 0)
            {
                Response.Write("<div style='padding:20px;font-family:sans-serif;color:#991b1b'>Session expired. Please log in again.</div>");
                Response.End();
                return;
            }
            if (IsPostBack) return;

            BindDropDown(ddlSearchSupplier,
                "SELECT SupplierId, SupplierName FROM dbo.vw_PO_Supplier ORDER BY SupplierName",
                "SupplierName", "SupplierId", "--Select Supplier--");
            LoadWork();
            LoadList();
        }

        // বাটন দেখানো ও উপরের বার্তা
        protected void Page_PreRender(object sender, EventArgs e)
        {
            bool manager = CanManage;
            btnNew.Visible = manager;
            pnlWork.Visible = manager;
            lblWho.Text = manager
                ? "আপনি <b>Purchase Manager</b> — Approved Requisition থেকে Purchase Order তৈরি ও Cancel করতে পারবেন।"
                : "আপনি শুধু দেখতে পারবেন। Purchase Order তৈরি বা Cancel করতে পারে শুধু Purchase Manager।";
            pnlWho.CssClass = "flex items-center gap-2 rounded-lg border-l-4 px-4 py-2.5 text-sm " +
                (manager ? "bg-blue-50 border-blue-500 text-blue-900" : "bg-amber-50 border-amber-500 text-amber-900");
        }

        #region Badges (aspx থেকে ব্যবহৃত)

        protected string GetPoBadge(object status)
        {
            switch (Convert.ToString(status))
            {
                case "Completed": return "bg-green-100 text-green-700";
                case "Partial": return "bg-blue-100 text-blue-700";
                case "Cancelled": return "bg-red-100 text-red-700";
                default: return "bg-amber-100 text-amber-700";   // Pending
            }
        }

        protected string GetPriorityBadge(object priority)
        {
            string p = (Convert.ToString(priority) ?? "").ToLowerInvariant();
            if (p.Contains("urgent") || p.Contains("high") || p.Contains("emergency")) return "bg-red-100 text-red-700";
            return "bg-slate-100 text-slate-700";
        }

        #endregion

        #region Worklist (Approved Requisition — PO বাকি)

        private void LoadWork()
        {
            if (!CanManage) return;
            try
            {
                lvWork.DataSource = Query(
                    @"SELECT TOP 200 RequisitionId, RequisitionNo, RequisitionDate, BranchName, DepartmentName, StoreName,
                             PriorityType, TotalItems, ApprovedQty, PoQty, BalanceQty, EstAmount, PoStatusText
                      FROM   dbo.vw_PR_PoWorklist
                      WHERE  BalanceQty > 0
                        AND  (@Req = N'' OR CHARINDEX(@Req, RequisitionNo) > 0)
                      ORDER BY ISNULL(ApprovedDate, RequisitionDate), RequisitionId",
                    P("@Req", SqlDbType.NVarChar, txtSearchReq.Text.Trim()));
                lvWork.DataBind();
            }
            catch (Exception ex) { ShowAlert(ex.Message); }
        }

        protected void btnSearchReq_Click(object sender, EventArgs e) { LoadWork(); }

        protected void lvWork_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int reqId;
            if (e.CommandName == "CreatePo" && int.TryParse(Convert.ToString(e.CommandArgument), out reqId))
                OpenNew(reqId);
        }

        #endregion

        #region PO List

        private void LoadList()
        {
            int supplierId;
            DateTime from, to;

            object supplier = int.TryParse(ddlSearchSupplier.SelectedValue, out supplierId) ? (object)supplierId : DBNull.Value;
            object fromDate = TryDate(txtFromDate.Text, out from) ? (object)from : DBNull.Value;
            object toDate = TryDate(txtToDate.Text, out to) ? (object)to : DBNull.Value;

            if (fromDate != DBNull.Value && toDate != DBNull.Value && from > to)
            {
                ShowAlert("From date cannot be after To date.");
                return;
            }

            try
            {
                ListView1.DataSource = Query(
                    @"SELECT TOP 500 PoId, PoNo, PoDate, SupplierName, RequisitionNo, StoreName, CurrencyName, CreatedBy,
                             TotalItems, PoAmount, PoQty, ReceivedQty, PoStatusText
                      FROM   dbo.vw_PoSummary
                      WHERE  (@Supplier IS NULL OR SupplierId = @Supplier)
                        AND  (@Status = N'' OR PoStatusText = @Status)
                        AND  (@From IS NULL OR PoDate >= @From)
                        AND  (@To   IS NULL OR PoDate <= @To)
                        AND  (@PoNo = N'' OR CHARINDEX(@PoNo, PoNo) > 0)
                      ORDER BY PoId DESC",
                    P("@Supplier", SqlDbType.Int, supplier),
                    P("@Status", SqlDbType.NVarChar, ddlPoStatus.SelectedValue),
                    P("@From", SqlDbType.Date, fromDate),
                    P("@To", SqlDbType.Date, toDate),
                    P("@PoNo", SqlDbType.NVarChar, txtSearchPoNo.Text.Trim()));
                ListView1.DataBind();
            }
            catch (Exception ex) { ShowAlert(ex.Message); }
        }

        protected void btnSearch_Click(object sender, EventArgs e) { LoadList(); }

        protected void ListView1_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int poId;
            if (e.CommandName == "ViewPo" && int.TryParse(Convert.ToString(e.CommandArgument), out poId))
                ShowPo(poId);
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            ShowPanel(pnlList);
            LoadWork();
            LoadList();
        }

        #endregion

        #region New PO

        protected void btnNew_Click(object sender, EventArgs e)
        {
            OpenNew(null);
        }

        // reqId দিলে (Worklist থেকে) সরাসরি সেই Requisition এর Item লোড হয়ে PO ফর্ম খোলে
        private void OpenNew(int? reqId)
        {
            if (!CanManage) { ShowAlert("Only a Purchase Manager can create a Purchase Order."); return; }

            LoadRequisitions();
            BindDropDown(ddlSupplier,
                "SELECT SupplierId, SupplierName FROM dbo.vw_PO_Supplier ORDER BY SupplierName",
                "SupplierName", "SupplierId", "--Select Supplier--");
            BindDropDown(ddlCurrency,
                "SELECT CurrencyId, CurrencyName FROM dbo.vw_PO_Currency ORDER BY CurrencyName",
                "CurrencyName", "CurrencyId", "--Select Currency--");

            txtPoDate.Text = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            txtDeliveryDate.Text = string.Empty;
            txtConvRate.Text = "1";
            txtPaymentTerms.Text = string.Empty;
            txtRemarks.Text = string.Empty;
            ClearRequisition();
            ShowPanel(pnlNew);

            if (reqId.HasValue)
            {
                ListItem li = ddlRequisition.Items.FindByValue(reqId.Value.ToString());
                if (li == null)
                {
                    ShowAlert("This requisition has no PO balance left.");
                    ShowPanel(pnlList);
                    LoadWork();
                    return;
                }
                ddlRequisition.ClearSelection();
                li.Selected = true;
                LoadRequisitionItems(reqId.Value);
            }
        }

        // যে Approved Requisition এর PO-বাকি Qty আছে শুধু সেগুলো
        private void LoadRequisitions()
        {
            BindDropDown(ddlRequisition,
                @"SELECT RequisitionId,
                         RequisitionNo + ISNULL(N'  |  ' + CONVERT(NVARCHAR(11), RequisitionDate, 106), N'')
                                       + ISNULL(N'  |  ' + StoreName, N'') AS ReqText
                  FROM   dbo.vw_PR_PoWorklist
                  WHERE  BalanceQty > 0
                  ORDER BY RequisitionId DESC",
                "ReqText", "RequisitionId", "--Search Requisition No--");
        }

        private void ClearRequisition()
        {
            hfLoadedReq.Value = string.Empty;
            ViewState["SaveToken"] = null;
            lblReqType.Text = lblBranch.Text = lblDept.Text = lblStore.Text = string.Empty;
            lblPriority.Text = lblPurchaseType.Text = lblReqBy.Text = lblApproved.Text = string.Empty;
            ListView2.DataSource = new DataTable();
            ListView2.DataBind();
        }

        protected void btnLoad_Click(object sender, EventArgs e)
        {
            int reqId;
            if (!int.TryParse(ddlRequisition.SelectedValue, out reqId))
            {
                ClearRequisition();
                ShowAlert("Please select a Requisition.");
                return;
            }
            LoadRequisitionItems(reqId);
        }

        private void LoadRequisitionItems(int reqId)
        {
            try
            {
                DataTable head = Query(
                    @"SELECT ReqType, BranchName, DepartmentName, StoreName, PriorityType, PurchaseType, RequisitionBy, ApprovedBy, ApprovedDate
                      FROM   dbo.vw_PR_PoWorklist WHERE RequisitionId = @ReqId",
                    P("@ReqId", SqlDbType.Int, reqId));
                if (head.Rows.Count == 0)
                {
                    ClearRequisition();
                    ShowAlert("This Requisition is no longer approved.");
                    return;
                }

                DataRow r = head.Rows[0];
                lblReqType.Text = Encode(r["ReqType"]);
                lblBranch.Text = Encode(r["BranchName"]);
                lblDept.Text = Encode(r["DepartmentName"]);
                lblStore.Text = Encode(r["StoreName"]);
                lblPriority.Text = Encode(r["PriorityType"]);
                lblPurchaseType.Text = Encode(r["PurchaseType"]);
                lblReqBy.Text = Encode(r["RequisitionBy"]);
                lblApproved.Text = r["ApprovedDate"] == DBNull.Value
                    ? string.Empty
                    : Encode(Convert.ToDateTime(r["ApprovedDate"]).ToString("dd-MMM-yyyy") + (Convert.ToString(r["ApprovedBy"]).Length > 0 ? " (" + r["ApprovedBy"] + ")" : ""));

                DataTable items = Query(ReqItemSql, P("@ReqId", SqlDbType.Int, reqId));
                if (items.Rows.Count == 0)
                {
                    ClearRequisition();
                    ShowAlert("All quantity of this requisition is already ordered.");
                    return;
                }

                ListView2.DataSource = items;
                ListView2.DataBind();

                hfLoadedReq.Value = reqId.ToString();
                ViewState["SaveToken"] = Guid.NewGuid();
            }
            catch (Exception ex)
            {
                ClearRequisition();
                ShowAlert(ex.Message);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!CanManage) { ShowAlert("Only a Purchase Manager can create a Purchase Order."); return; }

            int reqId, supplierId, currencyId;
            DateTime poDate, deliveryDate;
            decimal convRate;

            if (!int.TryParse(hfLoadedReq.Value, out reqId) || ViewState["SaveToken"] == null) { ShowAlert("Select a Requisition and press Load."); return; }
            if (ddlRequisition.SelectedValue != hfLoadedReq.Value) { ShowAlert("Requisition changed. Please press Load again."); return; }
            if (!int.TryParse(ddlSupplier.SelectedValue, out supplierId)) { ShowAlert("Please select a Supplier."); return; }
            if (!TryDate(txtPoDate.Text, out poDate)) { ShowAlert("PO Date is required."); return; }
            if (!int.TryParse(ddlCurrency.SelectedValue, out currencyId)) { ShowAlert("Please select a Currency."); return; }
            if (!TryNumber(txtConvRate.Text, out convRate) || convRate <= 0) { ShowAlert("Conv. Rate must be greater than 0."); return; }

            object delivery = DBNull.Value;
            if (txtDeliveryDate.Text.Trim().Length > 0)
            {
                if (!TryDate(txtDeliveryDate.Text, out deliveryDate)) { ShowAlert("Expected Delivery Date is invalid."); return; }
                if (deliveryDate < poDate) { ShowAlert("Delivery Date cannot be earlier than PO Date."); return; }
                delivery = deliveryDate;
            }

            // Grid থেকে Line পড়া (Qty ফাঁকা বা 0 হলে সেই Item বাদ)
            var lines = new List<PoLine>();
            int rowNo = 0;
            foreach (ListViewDataItem item in ListView2.Items)
            {
                rowNo++;
                string qtyText = ((TextBox)item.FindControl("txtPoQty")).Text.Trim();
                string rateText = ((TextBox)item.FindControl("txtRate")).Text.Trim();
                decimal qty = 0, rate;

                if (qtyText.Length > 0 && (!TryNumber(qtyText, out qty) || qty < 0)) { ShowAlert("Row " + rowNo + ": invalid PO Qty."); return; }
                qty = Math.Round(qty, 4);
                if (qty == 0) continue;
                if (!TryNumber(rateText, out rate) || Math.Round(rate, 4) <= 0) { ShowAlert("Row " + rowNo + ": Rate must be greater than 0."); return; }

                lines.Add(new PoLine
                {
                    ItemId = Convert.ToInt32(((HiddenField)item.FindControl("hfItemId")).Value),
                    Qty = qty,
                    Rate = Math.Round(rate, 4),
                    Remarks = Cut(((TextBox)item.FindControl("txtItemRemarks")).Text.Trim(), 200)
                });
            }
            if (lines.Count == 0) { ShowAlert("Enter PO Qty for at least one item."); return; }

            // Detail XML (Special character যেন XML ভাঙতে না পারে, তাই Escape করা)
            var xml = new StringBuilder("<rows>");
            foreach (PoLine l in lines)
                xml.Append("<row i=\"" + l.ItemId + "\" q=\"" + l.Qty.ToString(CultureInfo.InvariantCulture) +
                           "\" r=\"" + l.Rate.ToString(CultureInfo.InvariantCulture) +
                           "\" m=\"" + SecurityElement.Escape(l.Remarks ?? string.Empty) + "\"/>");
            xml.Append("</rows>");

            int code = 1, poId = 0;
            string message;
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand("dbo.sp_PurchaseOrder_Save", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@RequisitionId", SqlDbType.Int).Value = reqId;
                    cmd.Parameters.Add("@PoDate", SqlDbType.Date).Value = poDate;
                    cmd.Parameters.Add("@SupplierId", SqlDbType.Int).Value = supplierId;
                    cmd.Parameters.Add("@CurrencyId", SqlDbType.Int).Value = currencyId;
                    cmd.Parameters.Add(Dec("@ConvRate", convRate, 4));
                    cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, 500).Value = Cut(txtRemarks.Text.Trim(), 500);
                    cmd.Parameters.Add("@UserId", SqlDbType.NVarChar, 50).Value = MyUserId;
                    cmd.Parameters.Add("@RoleId", SqlDbType.Int).Value = MyRoleId;
                    cmd.Parameters.Add("@DetailXml", SqlDbType.Xml).Value = xml.ToString();
                    cmd.Parameters.Add("@DeliveryDate", SqlDbType.Date).Value = delivery;
                    cmd.Parameters.Add("@PaymentTerms", SqlDbType.NVarChar, 200).Value = Cut(txtPaymentTerms.Text.Trim(), 200);
                    cmd.Parameters.Add("@SaveToken", SqlDbType.UniqueIdentifier).Value = (Guid)ViewState["SaveToken"];

                    var pCode = new SqlParameter("@ResultCode", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    var pMsg = new SqlParameter("@ResultMessage", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output };
                    var pPo = new SqlParameter("@PoId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(pCode);
                    cmd.Parameters.Add(pMsg);
                    cmd.Parameters.Add(pPo);

                    cmd.ExecuteNonQuery();

                    code = Convert.ToInt32(pCode.Value);
                    message = Convert.ToString(pMsg.Value);
                    if (pPo.Value != DBNull.Value && pPo.Value != null) poId = Convert.ToInt32(pPo.Value);
                }
            }
            catch (Exception ex) { ShowAlert(ex.Message); return; }

            if (code != 0) { ShowAlert(message); return; }

            // সফল : তৈরি হওয়া PO টাই সরাসরি দেখানো হয় (Print করা যাবে)
            ClearRequisition();
            ShowPo(poId);
            ShowAlert(message);
        }

        #endregion

        #region View / Cancel

        private void ShowPo(int poId)
        {
            try
            {
                DataTable head = Query("SELECT * FROM dbo.vw_PoSummary WHERE PoId = @Id", P("@Id", SqlDbType.Int, poId));
                if (head.Rows.Count == 0) { ShowAlert("Purchase Order not found."); return; }

                DataRow r = head.Rows[0];
                bool confirmed = Convert.ToInt32(r["StatusId"]) == 1;
                string state = Convert.ToString(r["PoStatusText"]);

                hfPoId.Value = poId.ToString();
                lblViewTitle.Text = "Purchase Order : " + Encode(r["PoNo"]);
                lblVPoNo.Text = Encode(r["PoNo"]);
                lblVPoDate.Text = Convert.ToDateTime(r["PoDate"]).ToString("dd-MMM-yyyy");
                lblVSupplier.Text = Encode(r["SupplierName"]);
                lblVReq.Text = Encode(r["RequisitionNo"]);
                lblVStore.Text = Encode(r["StoreName"]);
                lblVCurrency.Text = Encode(r["CurrencyName"]) + " (Rate " + Convert.ToDecimal(r["ConvRate"]).ToString("0.######") + ")";
                lblVDelivery.Text = r["DeliveryDate"] == DBNull.Value ? "" : Convert.ToDateTime(r["DeliveryDate"]).ToString("dd-MMM-yyyy");
                lblVPayment.Text = Encode(r["PaymentTerms"]);
                lblVBy.Text = Encode(r["CreatedBy"]) + ", " + Convert.ToDateTime(r["CreatedDate"]).ToString("dd-MMM-yyyy hh:mm tt");
                lblVRemarks.Text = Encode(r["Remarks"]);

                if (confirmed)
                    lblVStatus.Text = "<span class='px-2 py-0.5 rounded-full text-xs font-medium " + GetPoBadge(state) + "'>" + Encode(state) + "</span>";
                else
                {
                    string info = Encode(r["CancelledBy"]);
                    if (r["CancelledDate"] != DBNull.Value) info += ", " + Convert.ToDateTime(r["CancelledDate"]).ToString("dd-MMM-yyyy hh:mm tt");
                    lblVStatus.Text = "<span class='px-2 py-0.5 rounded-full text-xs font-medium bg-red-100 text-red-700'>Cancelled</span>" +
                                      "<span class='ml-2 text-xs text-gray-600'>" + info + "<br/>" + Encode(r["CancelRemarks"]) + "</span>";
                }

                DataTable items = Query(
                    @"SELECT i.ItemName, u.UnitName, d.PoQty, d.Rate, d.Amount, d.Remarks,
                             ISNULL(v.ReceivedQty, 0) AS ReceivedQty,
                             d.PoQty - ISNULL(v.ReceivedQty, 0) AS BalanceQty
                      FROM   dbo.PurchaseOrderDetails d
                             INNER JOIN dbo.ItemName i ON i.ItemId = d.ItemId
                             LEFT  JOIN dbo.ItemUnit u ON u.UnitId = i.UnitId
                             LEFT  JOIN dbo.vw_PoReceiveStatus v ON v.PoId = d.PoId AND v.ItemId = d.ItemId
                      WHERE  d.PoId = @Id
                      ORDER BY d.PoDetailId",
                    P("@Id", SqlDbType.Int, poId));
                ListView3.DataSource = items;
                ListView3.DataBind();

                decimal total = 0;
                foreach (DataRow row in items.Rows) total += Convert.ToDecimal(row["Amount"]);
                lblVTotal.Text = total.ToString("N2") + " " + Encode(r["CurrencyName"]);

                lvGrn.DataSource = Query(
                    @"SELECT g.ReceiveNo, g.ReceiveDate, g.ChallanNo, g.ReceivedBy, g.StatusId,
                             (SELECT SUM(x.ReceiveQty) FROM dbo.GoodsReceiveDetails x WHERE x.ReceiveId = g.ReceiveId) AS TotalQty
                      FROM   dbo.GoodsReceiveMaster g
                      WHERE  g.PoId = @Id
                      ORDER BY g.ReceiveId DESC",
                    P("@Id", SqlDbType.Int, poId));
                lvGrn.DataBind();

                // মাল Receive হয়ে গেলে Cancel বাটন দেখানোর মানে নেই (DB ও আটকাবে)
                bool anyReceived = Convert.ToDecimal(r["ReceivedQty"]) > 0;
                txtCancelRemarks.Text = string.Empty;
                pnlCancelBox.Visible = btnCancelPo.Visible = confirmed && !anyReceived && CanManage;
                ShowPanel(pnlView);
            }
            catch (Exception ex) { ShowAlert(ex.Message); }
        }

        protected void btnCancelPo_Click(object sender, EventArgs e)
        {
            if (!CanManage) { ShowAlert("Only a Purchase Manager can cancel a Purchase Order."); return; }

            int poId;
            string reason = txtCancelRemarks.Text.Trim();
            if (!int.TryParse(hfPoId.Value, out poId)) return;
            if (reason.Length == 0) { ShowAlert("Cancel Reason is required."); return; }

            string message;
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand("dbo.sp_PurchaseOrder_Cancel", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@PoId", SqlDbType.Int).Value = poId;
                    cmd.Parameters.Add("@UserId", SqlDbType.NVarChar, 50).Value = MyUserId;
                    cmd.Parameters.Add("@RoleId", SqlDbType.Int).Value = MyRoleId;
                    cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, 500).Value = Cut(reason, 500);
                    var pCode = new SqlParameter("@ResultCode", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    var pMsg = new SqlParameter("@ResultMessage", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(pCode);
                    cmd.Parameters.Add(pMsg);
                    cmd.ExecuteNonQuery();
                    message = Convert.ToString(pMsg.Value);
                }
            }
            catch (Exception ex) { ShowAlert(ex.Message); return; }

            ShowPo(poId);
            ShowAlert(message);
        }

        #endregion

        #region Helpers

        private void ShowPanel(Panel panel)
        {
            pnlList.Visible = panel == pnlList;
            pnlNew.Visible = panel == pnlNew;
            pnlView.Visible = panel == pnlView;
        }

        private void BindDropDown(DropDownList ddl, string sql, string textField, string valueField, string firstText)
        {
            ddl.Items.Clear();
            try
            {
                ddl.DataSource = Query(sql);
                ddl.DataTextField = textField;
                ddl.DataValueField = valueField;
                ddl.DataBind();
            }
            catch (Exception ex) { ShowAlert(ex.Message); }
            ddl.Items.Insert(0, new ListItem(firstText, ""));
        }

        private static SqlParameter P(string name, SqlDbType type, object value)
        {
            return new SqlParameter(name, type) { Value = value ?? DBNull.Value };
        }

        private static SqlParameter Dec(string name, decimal value, byte scale)
        {
            return new SqlParameter(name, SqlDbType.Decimal) { Precision = 18, Scale = scale, Value = value };
        }

        private DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = OpenDb())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddRange(parameters);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                cmd.Parameters.Clear();
                return dt;
            }
        }

        private object Scalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = OpenDb())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parameters);
                object result = cmd.ExecuteScalar();
                cmd.Parameters.Clear();
                return result;
            }
        }

        private static bool TryDate(string text, out DateTime date)
        {
            return DateTime.TryParseExact((text ?? "").Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
        }

        // Decimal(18,x) এর সীমার বাইরের সংখ্যা বাতিল
        private static bool TryNumber(string text, out decimal number)
        {
            return decimal.TryParse((text ?? "").Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out number)
                   && Math.Abs(number) < 1000000000m;
        }

        private static string Cut(string text, int max)
        {
            text = text ?? string.Empty;
            return text.Length > max ? text.Substring(0, max) : text;
        }

        private static string Encode(object value)
        {
            return HttpUtility.HtmlEncode(Convert.ToString(value));
        }

        private void ShowAlert(string message)
        {
            string safe = HttpUtility.JavaScriptStringEncode(message ?? string.Empty);
            ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), "alert('" + safe + "');", true);
        }

        #endregion
    }
}
