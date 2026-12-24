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

namespace Nexa_ERP.Inventory
{
    /// <summary>
    /// Store Requisition (Purchase Order পেজের আদলে)
    ///   1) Issuing Store বাছাই করলে সেই Store এর Stock সহ Item তালিকা আসে
    ///   2) Item এর Stock না থাকলে (0 বা কম) সেই Item Requisition এ যুক্ত হয় না
    ///   3) Req. Qty কখনো Available Stock এর বেশি হতে পারে না (Add, Save — দুই জায়গাতেই যাচাই)
    ///   4) Save / Cancel Stored Procedure এ; Stock ও Permission চূড়ান্তভাবে DB তেও যাচাই হবে
    /// </summary>
    public partial class StoreRequisition : System.Web.UI.Page
    {
        private static SqlConnection OpenDb()
        {
            return new DatabaseConnectionMerchandising().openConnection();
        }

        // Issuing Store এর Stock সহ Item (vw_StoreStock : StoreId, ItemId, StockQty, Rate)
        private const string StockListSql =
            @"SELECT s.ItemId,
                     i.ItemName + N'  |  ' +
                     CASE WHEN s.StockQty > 0
                          THEN N'Stock: ' + CONVERT(NVARCHAR(30), CAST(s.StockQty AS DECIMAL(18,2))) + ISNULL(N' ' + u.UnitName, N'')
                          ELSE N'NO STOCK' END AS ItemText
              FROM   dbo.vw_StoreStock s
                     INNER JOIN dbo.ItemName i ON i.ItemId = s.ItemId
                     LEFT  JOIN dbo.ItemUnit u ON u.UnitId = i.UnitId
              WHERE  s.StoreId = @StoreId
              ORDER BY i.ItemName";

        private const string StockOneSql =
            @"SELECT s.ItemId, i.ItemName, ISNULL(u.UnitName, N'') AS UnitName,
                     CAST(s.StockQty AS DECIMAL(18,4)) AS Stock,
                     CAST(ISNULL(s.Rate, 0) AS DECIMAL(18,4)) AS Rate
              FROM   dbo.vw_StoreStock s
                     INNER JOIN dbo.ItemName i ON i.ItemId = s.ItemId
                     LEFT  JOIN dbo.ItemUnit u ON u.UnitId = i.UnitId
              WHERE  s.StoreId = @StoreId AND s.ItemId = @ItemId";

        [Serializable]
        public class ReqLine
        {
            public int ItemId { get; set; }
            public string ItemName { get; set; }
            public string UnitName { get; set; }
            public decimal Stock { get; set; }
            public decimal Rate { get; set; }
            public decimal Qty { get; set; }
            public string Remarks { get; set; }
        }

        #region Session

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

        private List<ReqLine> Lines
        {
            get
            {
                var l = ViewState["Lines"] as List<ReqLine>;
                if (l == null) { l = new List<ReqLine>(); ViewState["Lines"] = l; }
                return l;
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

            lblWho.Text = "Create a Store Requisition. Items without stock in the Issuing Store cannot be added.";
            LoadDashboard();
            LoadList();
        }

        #region Badge

        protected string GetStatusBadge(object status)
        {
            switch (Convert.ToString(status))
            {
                case "Approved": return "bg-sky-100 text-sky-700";
                case "Issued": return "bg-green-100 text-green-700";
                case "Completed": return "bg-slate-200 text-slate-700";
                case "Cancelled": return "bg-red-100 text-red-700";
                case "Draft": return "bg-gray-100 text-gray-700";
                default: return "bg-amber-100 text-amber-700";   // Pending
            }
        }

        #endregion

        #region Dashboard + List

        private void LoadDashboard()
        {
            try
            {
                DataTable dt = Query("SELECT StatusText, COUNT(*) AS Cnt, SUM(TotalValue) AS Val FROM dbo.vw_StoreRequisitionSummary WHERE StatusText <> N'Cancelled' GROUP BY StatusText");
                int draft = 0, pending = 0, approved = 0, issued = 0, completed = 0;
                decimal total = 0;
                foreach (DataRow r in dt.Rows)
                {
                    int c = Convert.ToInt32(r["Cnt"]);
                    total += r["Val"] == DBNull.Value ? 0 : Convert.ToDecimal(r["Val"]);
                    switch (Convert.ToString(r["StatusText"]))
                    {
                        case "Draft": draft = c; break;
                        case "Pending": pending = c; break;
                        case "Approved": approved = c; break;
                        case "Issued": issued = c; break;
                        case "Completed": completed = c; break;
                    }
                }
                litDraft.Text = draft.ToString(); litPending.Text = pending.ToString(); litApproved.Text = approved.ToString();
                litIssued.Text = issued.ToString(); litCompleted.Text = completed.ToString(); litTotalValue.Text = total.ToString("N2");
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
        }

        private void LoadList()
        {
            DateTime from, to;
            object fromDate = TryDate(txtFromDate.Text, out from) ? (object)from : DBNull.Value;
            object toDate = TryDate(txtToDate.Text, out to) ? (object)to : DBNull.Value;

            if (fromDate != DBNull.Value && toDate != DBNull.Value && from > to)
            {
                ShowAlert("From date cannot be after To date.");
                return;
            }

            try
            {
                lvList.DataSource = Query(
                    @"SELECT TOP 500 ReqId, ReqNo, ReqDate, ReqCategory, IssuingStoreName, ReceivingStoreName, RequiredDate,
                             TotalItems, TotalQty, TotalValue, CreatedBy, StatusText
                      FROM   dbo.vw_StoreRequisitionSummary
                      WHERE  (@ReqNo = N'' OR CHARINDEX(@ReqNo, ReqNo) > 0)
                        AND  (@Cat = N'' OR ReqCategoryCode = @Cat)
                        AND  (@Status = N'' OR StatusText = @Status)
                        AND  (@From IS NULL OR ReqDate >= @From)
                        AND  (@To   IS NULL OR ReqDate <= @To)
                      ORDER BY ReqId DESC",
                    P("@ReqNo", SqlDbType.NVarChar, txtSearchReqNo.Text.Trim()),
                    P("@Cat", SqlDbType.NVarChar, ddlSearchCategory.SelectedValue),
                    P("@Status", SqlDbType.NVarChar, ddlSearchStatus.SelectedValue),
                    P("@From", SqlDbType.Date, fromDate),
                    P("@To", SqlDbType.Date, toDate));
                lvList.DataBind();
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
        }

        protected void btnSearch_Click(object sender, EventArgs e) { LoadList(); }

        protected void lvList_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int id;
            if (e.CommandName == "ViewReq" && int.TryParse(Convert.ToString(e.CommandArgument), out id))
                ShowReq(id);
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            ShowPanel(pnlList);
            LoadDashboard();
            LoadList();
        }

        #endregion

        #region New Requisition

        protected void btnNew_Click(object sender, EventArgs e)
        {
            Lines.Clear();
            BindLines();

            BindDropDown(ddlCompany, "SELECT CompanyId, CompanyName FROM dbo.vw_SR_Company ORDER BY CompanyName", "CompanyName", "CompanyId", "--Select Company--");
            BindDropDown(ddlBranch, null, "BranchName", "BranchId", "--Select Branch--");
            BindDropDown(ddlBuilding, null, "BuildingName", "BuildingId", "--Select Building--");
            BindDropDown(ddlFloor, null, "FloorName", "FloorId", "--Select Floor--");
            BindDropDown(ddlCostCenter, "SELECT CostCenterId, CostCenterName FROM dbo.vw_SR_CostCenter ORDER BY CostCenterName", "CostCenterName", "CostCenterId", "--Select Cost Center--");
            BindDropDown(ddlIssuingStore, "SELECT StoreId, StoreName FROM dbo.vw_SR_Store ORDER BY StoreName", "StoreName", "StoreId", "--Select Issuing Store--");
            BindDropDown(ddlReceivingStore, "SELECT StoreId, StoreName FROM dbo.vw_SR_Store ORDER BY StoreName", "StoreName", "StoreId", "--Select Receiving Store--");
            ResetItemPicker();

            ddlCategory.SelectedValue = "GIR";
            pnlProd.Visible = false;
            ClearProduction();

            txtReqDate.Text = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            txtRequiredDate.Text = string.Empty;
            txtRemarks.Text = string.Empty;
            ViewState["SaveToken"] = Guid.NewGuid();
            ShowPanel(pnlNew);
        }

        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool pmr = ddlCategory.SelectedValue == "PMR";
            pnlProd.Visible = pmr;
            if (pmr)
            {
                BindDropDown(ddlCustomer, "SELECT CustomerId, CustomerName FROM dbo.vw_SR_Customer ORDER BY CustomerName", "CustomerName", "CustomerId", "--Select Customer--");
                BindDropDown(ddlWOReceiveRef, null, "RefNo", "WoReceiveId", "--Select WO Receive Ref No--");
                BindDropDown(ddlWorkOrder, null, "WorkOrderNo", "WorkOrderId", "--Select Work Order No--");
                BindDropDown(ddlWoItem, null, "ItemName", "WoItemId", "--Select Style Item--");
                lblOrderQty.Text = string.Empty;
            }
        }

        // ---- Company → Branch → Building → Floor ----
        protected void ddlCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindDropDown(ddlBranch, "SELECT BranchId, BranchName FROM dbo.vw_SR_Branch WHERE CompanyId = @Id ORDER BY BranchName", "BranchName", "BranchId", "--Select Branch--", IdParam(ddlCompany));
            BindDropDown(ddlBuilding, null, "BuildingName", "BuildingId", "--Select Building--");
            BindDropDown(ddlFloor, null, "FloorName", "FloorId", "--Select Floor--");
        }

        protected void ddlBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindDropDown(ddlBuilding, "SELECT BuildingId, BuildingName FROM dbo.vw_SR_Building WHERE BranchId = @Id ORDER BY BuildingName", "BuildingName", "BuildingId", "--Select Building--", IdParam(ddlBranch));
            BindDropDown(ddlFloor, null, "FloorName", "FloorId", "--Select Floor--");
        }

        protected void ddlBuilding_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindDropDown(ddlFloor, "SELECT FloorId, FloorName FROM dbo.vw_SR_Floor WHERE BuildingId = @Id ORDER BY FloorName", "FloorName", "FloorId", "--Select Floor--", IdParam(ddlBuilding));
        }

        // ---- Customer → WO Receive Ref → Work Order → Style Item ----
        protected void ddlCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindDropDown(ddlWOReceiveRef, "SELECT WoReceiveId, RefNo FROM dbo.vw_SR_WoReceive WHERE CustomerId = @Id ORDER BY RefNo", "RefNo", "WoReceiveId", "--Select WO Receive Ref No--", IdParam(ddlCustomer));
            BindDropDown(ddlWorkOrder, null, "WorkOrderNo", "WorkOrderId", "--Select Work Order No--");
            BindDropDown(ddlWoItem, null, "ItemName", "WoItemId", "--Select Style Item--");
            lblOrderQty.Text = string.Empty;
        }

        protected void ddlWOReceiveRef_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindDropDown(ddlWorkOrder, "SELECT WorkOrderId, WorkOrderNo FROM dbo.vw_SR_WorkOrder WHERE WoReceiveId = @Id ORDER BY WorkOrderNo", "WorkOrderNo", "WorkOrderId", "--Select Work Order No--", IdParam(ddlWOReceiveRef));
            BindDropDown(ddlWoItem, null, "ItemName", "WoItemId", "--Select Style Item--");
            lblOrderQty.Text = string.Empty;
        }

        protected void ddlWorkOrder_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindDropDown(ddlWoItem, "SELECT WoItemId, ItemName FROM dbo.vw_SR_WoItem WHERE WorkOrderId = @Id ORDER BY ItemName", "ItemName", "WoItemId", "--Select Style Item--", IdParam(ddlWorkOrder));
            lblOrderQty.Text = string.Empty;
        }

        protected void ddlWoItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblOrderQty.Text = string.Empty;
            int id;
            if (!int.TryParse(ddlWoItem.SelectedValue, out id)) return;
            try
            {
                object v = Scalar("SELECT OrderQty FROM dbo.vw_SR_WoItem WHERE WoItemId = @Id", P("@Id", SqlDbType.Int, id));
                if (v != null && v != DBNull.Value) lblOrderQty.Text = Convert.ToDecimal(v).ToString("N2");
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
        }

        // ---- Issuing Store বদলালে Stock বদলে যায়, তাই আগের Item গুলো সরিয়ে নতুন Store এর Item তালিকা আনা হয় ----
        protected void ddlIssuingStore_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool had = Lines.Count > 0;
            Lines.Clear();
            BindLines();
            ResetItemPicker();
            if (had) ShowAlert("Issuing Store changed. The item list was cleared because stock is different in each store.");
        }

        private void ResetItemPicker()
        {
            int storeId;
            if (int.TryParse(ddlIssuingStore.SelectedValue, out storeId))
                BindDropDown(ddlItem, StockListSql, "ItemText", "ItemId", "--Select Item--", P("@StoreId", SqlDbType.Int, storeId));
            else
            {
                ddlItem.Items.Clear();
                ddlItem.Items.Add(new ListItem("--Select Issuing Store first--", ""));
            }
            lblStockInfo.Text = "Select an item to see stock.";
        }

        // Item বাছাই করলেই Stock আছে কিনা দেখানো হয়
        protected void ddlItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowStockInfo();
        }

        private ReqLine GetStock(int storeId, int itemId)
        {
            DataTable dt = Query(StockOneSql, P("@StoreId", SqlDbType.Int, storeId), P("@ItemId", SqlDbType.Int, itemId));
            if (dt.Rows.Count == 0) return null;
            DataRow r = dt.Rows[0];
            return new ReqLine
            {
                ItemId = itemId,
                ItemName = Convert.ToString(r["ItemName"]),
                UnitName = Convert.ToString(r["UnitName"]),
                Stock = Convert.ToDecimal(r["Stock"]),
                Rate = Convert.ToDecimal(r["Rate"])
            };
        }

        private void ShowStockInfo()
        {
            int storeId, itemId;
            if (!int.TryParse(ddlIssuingStore.SelectedValue, out storeId) || !int.TryParse(ddlItem.SelectedValue, out itemId))
            {
                lblStockInfo.Text = "Select an item to see stock.";
                return;
            }
            try
            {
                ReqLine s = GetStock(storeId, itemId);
                if (s == null || s.Stock <= 0)
                    lblStockInfo.Text = "<span class='text-red-600 font-semibold'><i class='fa-solid fa-circle-xmark mr-1'></i>Stock not available</span>";
                else
                    lblStockInfo.Text = "<span class='text-green-700 font-semibold'><i class='fa-solid fa-circle-check mr-1'></i>In stock: " +
                        s.Stock.ToString("N2") + " " + Encode(s.UnitName) + "</span>";
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
        }

        // Item যুক্ত করা : Stock না থাকলে যুক্ত হবে না
        protected void btnAddItem_Click(object sender, EventArgs e)
        {
            int storeId, itemId;
            if (!int.TryParse(ddlIssuingStore.SelectedValue, out storeId)) { ShowAlert("Please select an Issuing Store first."); return; }
            if (!int.TryParse(ddlItem.SelectedValue, out itemId)) { ShowAlert("Please select an Item."); return; }

            SyncLines();
            foreach (ReqLine l in Lines)
                if (l.ItemId == itemId) { ShowAlert("This item is already added."); return; }

            try
            {
                ReqLine s = GetStock(storeId, itemId);
                if (s == null || s.Stock <= 0)
                {
                    ShowStockInfo();
                    ShowAlert("Stock not available for this item in the selected Issuing Store. It cannot be added to the requisition.");
                    return;
                }
                s.Qty = 0;
                s.Remarks = string.Empty;
                Lines.Add(s);
                BindLines();
                ddlItem.ClearSelection();
                ddlItem.SelectedIndex = 0;
                lblStockInfo.Text = "Select an item to see stock.";
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
        }

        protected void lvLines_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int idx;
            if (e.CommandName == "RemoveLine" && int.TryParse(Convert.ToString(e.CommandArgument), out idx))
            {
                SyncLines();
                if (idx >= 0 && idx < Lines.Count) Lines.RemoveAt(idx);
                BindLines();
            }
        }

        private void BindLines()
        {
            lvLines.DataSource = Lines;
            lvLines.DataBind();
        }

        // Grid এর TextBox এর মান Lines এ ফিরিয়ে আনা
        private void SyncLines()
        {
            foreach (ListViewDataItem item in lvLines.Items)
            {
                int idx = item.DataItemIndex;
                if (idx < 0 || idx >= Lines.Count) continue;
                decimal q;
                string t = ((TextBox)item.FindControl("txtReqQty")).Text.Trim();
                Lines[idx].Qty = (t.Length > 0 && TryNumber(t, out q)) ? Math.Round(q, 4) : 0;
                Lines[idx].Remarks = Cut(((TextBox)item.FindControl("txtLineRemarks")).Text.Trim(), 200);
            }
        }

        private void ClearProduction()
        {
            foreach (DropDownList d in new[] { ddlCustomer, ddlWOReceiveRef, ddlWorkOrder, ddlWoItem })
                d.Items.Clear();
            lblOrderQty.Text = string.Empty;
        }

        protected void btnSaveDraft_Click(object sender, EventArgs e) { Save(false); }
        protected void btnSubmit_Click(object sender, EventArgs e) { Save(true); }

        private void Save(bool submit)
        {
            int companyId, costCenterId, issuingId, receivingId;
            DateTime reqDate, requiredDate;
            string category = ddlCategory.SelectedValue;

            if (!int.TryParse(ddlCompany.SelectedValue, out companyId)) { ShowAlert("Please select a Company."); return; }
            if (!int.TryParse(ddlCostCenter.SelectedValue, out costCenterId)) { ShowAlert("Please select a Cost Center."); return; }
            if (!int.TryParse(ddlIssuingStore.SelectedValue, out issuingId)) { ShowAlert("Please select an Issuing Store."); return; }
            if (!int.TryParse(ddlReceivingStore.SelectedValue, out receivingId)) { ShowAlert("Please select a Receiving Store."); return; }
            if (issuingId == receivingId) { ShowAlert("Issuing Store and Receiving Store cannot be the same."); return; }
            if (!TryDate(txtReqDate.Text, out reqDate)) { ShowAlert("Requisition Date is invalid."); return; }
            if (!TryDate(txtRequiredDate.Text, out requiredDate)) { ShowAlert("Required Date is required."); return; }
            if (requiredDate < reqDate) { ShowAlert("Required Date cannot be earlier than Requisition Date."); return; }
            if (ViewState["SaveToken"] == null) { ShowAlert("Please open a new requisition."); return; }

            object customer = DBNull.Value, woReceive = DBNull.Value, workOrder = DBNull.Value, woItem = DBNull.Value;
            if (category == "PMR")
            {
                int c, r, w, i;
                if (!int.TryParse(ddlCustomer.SelectedValue, out c)) { ShowAlert("Please select a Customer."); return; }
                if (!int.TryParse(ddlWOReceiveRef.SelectedValue, out r)) { ShowAlert("Please select a WO Receive Ref No."); return; }
                if (!int.TryParse(ddlWorkOrder.SelectedValue, out w)) { ShowAlert("Please select a Work Order No."); return; }
                if (!int.TryParse(ddlWoItem.SelectedValue, out i)) { ShowAlert("Please select a Style Item."); return; }
                customer = c; woReceive = r; workOrder = w; woItem = i;
            }

            SyncLines();
            if (Lines.Count == 0) { ShowAlert("Add at least one item to the requisition."); return; }

            // Stock আবার যাচাই (অন্য কেউ এর মধ্যে Stock খরচ করে ফেলতে পারে)
            var xml = new StringBuilder("<rows>");
            int rowNo = 0;
            try
            {
                foreach (ReqLine l in Lines)
                {
                    rowNo++;
                    if (l.Qty <= 0) { ShowAlert("Row " + rowNo + " (" + l.ItemName + "): Req. Qty must be greater than 0."); return; }

                    ReqLine s = GetStock(issuingId, l.ItemId);
                    if (s == null || s.Stock <= 0) { ShowAlert("Row " + rowNo + " (" + l.ItemName + "): Stock not available."); return; }
                    if (l.Qty > s.Stock) { ShowAlert("Row " + rowNo + " (" + l.ItemName + "): Req. Qty " + l.Qty.ToString("N2") + " is more than available stock " + s.Stock.ToString("N2") + "."); return; }

                    l.Stock = s.Stock; l.Rate = s.Rate;
                    xml.Append("<row i=\"" + l.ItemId + "\" q=\"" + l.Qty.ToString(CultureInfo.InvariantCulture) +
                               "\" r=\"" + l.Rate.ToString(CultureInfo.InvariantCulture) +
                               "\" m=\"" + SecurityElement.Escape(l.Remarks ?? string.Empty) + "\"/>");
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); return; }
            xml.Append("</rows>");

            int code = 1, reqId = 0;
            string message;
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand("dbo.sp_StoreRequisition_Save", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 10).Value = category;
                    cmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = companyId;
                    cmd.Parameters.Add("@BranchId", SqlDbType.Int).Value = NullableId(ddlBranch);
                    cmd.Parameters.Add("@BuildingId", SqlDbType.Int).Value = NullableId(ddlBuilding);
                    cmd.Parameters.Add("@FloorId", SqlDbType.Int).Value = NullableId(ddlFloor);
                    cmd.Parameters.Add("@CostCenterId", SqlDbType.Int).Value = costCenterId;
                    cmd.Parameters.Add("@IssuingStoreId", SqlDbType.Int).Value = issuingId;
                    cmd.Parameters.Add("@ReceivingStoreId", SqlDbType.Int).Value = receivingId;
                    cmd.Parameters.Add("@ReqDate", SqlDbType.Date).Value = reqDate;
                    cmd.Parameters.Add("@RequiredDate", SqlDbType.Date).Value = requiredDate;
                    cmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customer;
                    cmd.Parameters.Add("@WoReceiveId", SqlDbType.Int).Value = woReceive;
                    cmd.Parameters.Add("@WorkOrderId", SqlDbType.Int).Value = workOrder;
                    cmd.Parameters.Add("@WoItemId", SqlDbType.Int).Value = woItem;
                    cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, 500).Value = Cut(txtRemarks.Text.Trim(), 500);
                    cmd.Parameters.Add("@Submit", SqlDbType.Bit).Value = submit;
                    cmd.Parameters.Add("@UserId", SqlDbType.NVarChar, 50).Value = MyUserId;
                    cmd.Parameters.Add("@RoleId", SqlDbType.Int).Value = MyRoleId;
                    cmd.Parameters.Add("@DetailXml", SqlDbType.Xml).Value = xml.ToString();
                    cmd.Parameters.Add("@SaveToken", SqlDbType.UniqueIdentifier).Value = (Guid)ViewState["SaveToken"];

                    var pCode = new SqlParameter("@ResultCode", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    var pMsg = new SqlParameter("@ResultMessage", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output };
                    var pReq = new SqlParameter("@ReqId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(pCode);
                    cmd.Parameters.Add(pMsg);
                    cmd.Parameters.Add(pReq);

                    cmd.ExecuteNonQuery();

                    code = Convert.ToInt32(pCode.Value);
                    message = Convert.ToString(pMsg.Value);
                    if (pReq.Value != DBNull.Value && pReq.Value != null) reqId = Convert.ToInt32(pReq.Value);
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); return; }

            if (code != 0) { ShowAlert(message); return; }

            Lines.Clear();
            ViewState["SaveToken"] = null;
            ShowReq(reqId);
            ShowAlert(message);
        }

        #endregion

        #region View / Cancel

        private void ShowReq(int id)
        {
            try
            {
                DataTable head = Query("SELECT * FROM dbo.vw_StoreRequisitionSummary WHERE ReqId = @Id", P("@Id", SqlDbType.Int, id));
                if (head.Rows.Count == 0) { ShowAlert("Requisition not found."); return; }

                DataRow r = head.Rows[0];
                string state = Convert.ToString(r["StatusText"]);

                hfReqId.Value = id.ToString();
                lblViewTitle.Text = "Store Requisition : " + Encode(r["ReqNo"]);
                lblVReqNo.Text = Encode(r["ReqNo"]);
                lblVDate.Text = Convert.ToDateTime(r["ReqDate"]).ToString("dd-MMM-yyyy");
                lblVCategory.Text = Encode(r["ReqCategory"]);
                lblVBranch.Text = Encode(r["CompanyName"]) + " / " + Encode(r["BranchName"]);
                lblVCostCenter.Text = Encode(r["CostCenterName"]);
                lblVIssuing.Text = Encode(r["IssuingStoreName"]);
                lblVReceiving.Text = Encode(r["ReceivingStoreName"]);
                lblVRequired.Text = Convert.ToDateTime(r["RequiredDate"]).ToString("dd-MMM-yyyy");
                lblVBy.Text = Encode(r["CreatedBy"]) + ", " + Convert.ToDateTime(r["CreatedDate"]).ToString("dd-MMM-yyyy hh:mm tt");
                lblVRemarks.Text = Encode(r["Remarks"]);
                lblVStatus.Text = "<span class='px-2 py-0.5 rounded-full text-xs font-medium " + GetStatusBadge(state) + "'>" + Encode(state) + "</span>" +
                    (state == "Cancelled" ? "<span class='ml-2 text-xs text-gray-600'>" + Encode(r["CancelRemarks"]) + "</span>" : "");

                DataTable items = Query(
                    @"SELECT i.ItemName, u.UnitName, d.ReqQty, d.Rate, d.ReqQty * d.Rate AS Amount, d.Remarks
                      FROM   dbo.StoreRequisitionDetails d
                             INNER JOIN dbo.ItemName i ON i.ItemId = d.ItemId
                             LEFT  JOIN dbo.ItemUnit u ON u.UnitId = i.UnitId
                      WHERE  d.ReqId = @Id
                      ORDER BY d.ReqDetailId",
                    P("@Id", SqlDbType.Int, id));
                lvView.DataSource = items;
                lvView.DataBind();

                decimal total = 0;
                foreach (DataRow row in items.Rows) total += Convert.ToDecimal(row["Amount"]);
                lblVTotal.Text = total.ToString("N2");

                // নিজের Draft / Pending Requisition ই শুধু Cancel করা যাবে (DB ও যাচাই করবে)
                bool mine = string.Equals(Convert.ToString(r["CreatedBy"]), MyUserId, StringComparison.OrdinalIgnoreCase);
                txtCancelRemarks.Text = string.Empty;
                pnlCancelBox.Visible = btnCancelReq.Visible = mine && (state == "Draft" || state == "Pending");
                ShowPanel(pnlView);
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
        }

        protected void btnCancelReq_Click(object sender, EventArgs e)
        {
            int id;
            string reason = txtCancelRemarks.Text.Trim();
            if (!int.TryParse(hfReqId.Value, out id)) return;
            if (reason.Length == 0) { ShowAlert("Cancel Reason is required."); return; }

            string message;
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand("dbo.sp_StoreRequisition_Cancel", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@ReqId", SqlDbType.Int).Value = id;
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
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); return; }

            ShowReq(id);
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

        // sql null হলে শুধু প্রথম "--Select--" লাইন থাকবে (খালি Dropdown)
        private void BindDropDown(DropDownList ddl, string sql, string textField, string valueField, string firstText, params SqlParameter[] parameters)
        {
            ddl.Items.Clear();
            if (sql != null)
            {
                try
                {
                    ddl.DataSource = Query(sql, parameters);
                    ddl.DataTextField = textField;
                    ddl.DataValueField = valueField;
                    ddl.DataBind();
                }
                catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            }
            ddl.Items.Insert(0, new ListItem(firstText, ""));
        }

        private static SqlParameter IdParam(DropDownList parent)
        {
            int id;
            return P("@Id", SqlDbType.Int, int.TryParse(parent.SelectedValue, out id) ? (object)id : -1);
        }

        private static object NullableId(DropDownList ddl)
        {
            int id;
            return int.TryParse(ddl.SelectedValue, out id) && id > 0 ? (object)id : DBNull.Value;
        }

        private static SqlParameter P(string name, SqlDbType type, object value)
        {
            return new SqlParameter(name, type) { Value = value ?? DBNull.Value };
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
