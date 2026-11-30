using Nexa_ERP.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.Procurement
{
    public partial class purchaseOrder : System.Web.UI.Page
    {
        // প্রতিবার নতুন object, কারণ using শেষে Dispose হলে পুরনো connection এর ConnectionString মুছে যায়
        private static SqlConnection OpenDb()
        {
            return new DatabaseConnectionMerchandising().openConnection();
        }

        private const int StatusConfirmed = 1;
        private const int StatusCancelled = 2;

        // একটি Requisition Item এর Approved, আগের PO ও বাকি Qty
        private const string ReqItemSql =
            @"SELECT i.ReqDetailId, i.ItemId, i.ItemName, i.UnitName,
                     CAST(i.ApprovedQty AS DECIMAL(18,4))                       AS ApprovedQty,
                     CAST(ISNULL(p.Qty, 0) AS DECIMAL(18,4))                    AS PoQty,
                     CAST(i.ApprovedQty - ISNULL(p.Qty, 0) AS DECIMAL(18,4))    AS BalanceQty,
                     CAST(ISNULL(i.Rate, 0) AS DECIMAL(18,4))                   AS Rate
              FROM   dbo.vw_PO_RequisitionItem i
                     OUTER APPLY (SELECT SUM(d.PoQty) AS Qty
                                  FROM   dbo.PurchaseOrderDetail d
                                         INNER JOIN dbo.PurchaseOrderMaster m ON m.PoId = d.PoId
                                  WHERE  d.ReqDetailId = i.ReqDetailId AND m.StatusId = 1) p
              WHERE  i.ReqId = @ReqId AND i.ApprovedQty - ISNULL(p.Qty, 0) > 0
              ORDER BY i.ReqDetailId";

        private class PoLine
        {
            public int ReqDetailId;
            public int ItemId;
            public string ItemName;
            public string UnitName;
            public decimal Qty;
            public decimal Rate;
            public string Remarks;
        }

        #region Permission

        private string MyUserId
        {
            get { return Session["UserId"] != null ? Session["UserId"].ToString().Trim() : ""; }
        }

        private bool? canManage;

        // User এর নিজের সারি থাকলে সেটাই চূড়ান্ত, না থাকলে Role এর সারি
        private bool CanManage
        {
            get
            {
                if (canManage.HasValue) return canManage.Value;
                if (MyUserId.Length == 0) return false;

                int roleId;
                bool hasRole = int.TryParse(Convert.ToString(Session["RoleId"]), out roleId);

                try
                {
                    DataTable dt = Query(
                        @"SELECT TOP 1 IsActive FROM dbo.PurchaseManager
                          WHERE  UserId = @U OR RoleId = @R
                          ORDER BY CASE WHEN UserId IS NOT NULL THEN 0 ELSE 1 END",
                        P("@U", SqlDbType.NVarChar, MyUserId),
                        P("@R", SqlDbType.Int, hasRole ? (object)roleId : DBNull.Value));

                    canManage = dt.Rows.Count > 0 && Convert.ToBoolean(dt.Rows[0]["IsActive"]);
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
            LoadList();
        }

        // বাটন দেখানো ও উপরের বার্তা
        protected void Page_PreRender(object sender, EventArgs e)
        {
            bool manager = CanManage;
            btnNew.Visible = manager;
            lblWho.Text = manager
                ? "আপনি <b>Purchase Manager</b> — Purchase Order তৈরি ও Cancel করতে পারবেন।"
                : "আপনি শুধু দেখতে পারবেন। Purchase Order তৈরি বা Cancel করতে পারে শুধু Purchase Manager।";
            pnlWho.CssClass = "flex items-center gap-2 rounded-lg border-l-4 px-4 py-2.5 text-sm " +
                (manager ? "bg-blue-50 border-blue-500 text-blue-900" : "bg-amber-50 border-amber-500 text-amber-900");
        }

        #region PO List

        private void LoadList()
        {
            int supplierId, statusId;
            DateTime from, to;

            object supplier = int.TryParse(ddlSearchSupplier.SelectedValue, out supplierId) ? (object)supplierId : DBNull.Value;
            object status = int.TryParse(ddlPoStatus.SelectedValue, out statusId) ? (object)statusId : DBNull.Value;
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
                    @"SELECT TOP 500 m.PoId, m.PoNo, m.PoDate, m.SupplierName, m.RequisitionNo,
                             m.CurrencyName, m.CreatedBy, m.StatusId,
                             COUNT(d.PoDetailId)      AS TotalItems,
                             ISNULL(SUM(d.Amount), 0) AS TotalAmount
                      FROM   dbo.PurchaseOrderMaster m
                             LEFT JOIN dbo.PurchaseOrderDetail d ON d.PoId = m.PoId
                      WHERE  (@Supplier IS NULL OR m.SupplierId = @Supplier)
                        AND  (@Status   IS NULL OR m.StatusId   = @Status)
                        AND  (@From     IS NULL OR m.PoDate    >= @From)
                        AND  (@To       IS NULL OR m.PoDate    <= @To)
                        AND  (@PoNo = N'' OR CHARINDEX(@PoNo, m.PoNo) > 0)
                      GROUP BY m.PoId, m.PoNo, m.PoDate, m.SupplierName, m.RequisitionNo,
                               m.CurrencyName, m.CreatedBy, m.StatusId
                      ORDER BY m.PoId DESC",
                    P("@Supplier", SqlDbType.Int, supplier),
                    P("@Status", SqlDbType.Int, status),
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
            LoadList();
        }

        #endregion

        #region New PO

        protected void btnNew_Click(object sender, EventArgs e)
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
            txtConvRate.Text = "1";
            txtRemarks.Text = string.Empty;
            ClearRequisition();
            ShowPanel(pnlNew);
        }

        // যে Approved Requisition এর বাকি Qty আছে শুধু সেগুলো
        private void LoadRequisitions()
        {
            BindDropDown(ddlRequisition,
                @"SELECT r.ReqId,
                         r.ReqNo + ISNULL(N'  |  ' + CONVERT(NVARCHAR(11), r.ReqDate, 106), N'')
                                 + ISNULL(N'  |  ' + r.StoreName, N'') AS ReqText
                  FROM   dbo.vw_PO_Requisition r
                  WHERE  EXISTS (SELECT 1
                                 FROM   dbo.vw_PO_RequisitionItem i
                                 WHERE  i.ReqId = r.ReqId
                                   AND  i.ApprovedQty > ISNULL((SELECT SUM(d.PoQty)
                                                                FROM   dbo.PurchaseOrderDetail d
                                                                       INNER JOIN dbo.PurchaseOrderMaster m ON m.PoId = d.PoId
                                                                WHERE  d.ReqDetailId = i.ReqDetailId AND m.StatusId = 1), 0))
                  ORDER BY r.ReqId DESC",
                "ReqText", "ReqId", "--Search Requisition No--");
        }

        private void ClearRequisition()
        {
            hfLoadedReq.Value = string.Empty;
            ViewState["SaveToken"] = null;
            lblReqType.Text = lblStore.Text = lblPriority.Text = lblPurchaseType.Text = string.Empty;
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

            try
            {
                DataTable head = Query(
                    "SELECT ReqType, StoreName, PriorityType, PurchaseType FROM dbo.vw_PO_Requisition WHERE ReqId = @ReqId",
                    P("@ReqId", SqlDbType.Int, reqId));
                if (head.Rows.Count == 0)
                {
                    ClearRequisition();
                    ShowAlert("This Requisition is no longer approved.");
                    return;
                }

                DataRow r = head.Rows[0];
                lblReqType.Text = Encode(r["ReqType"]);
                lblStore.Text = Encode(r["StoreName"]);
                lblPriority.Text = Encode(r["PriorityType"]);
                lblPurchaseType.Text = Encode(r["PurchaseType"]);

                ListView2.DataSource = Query(ReqItemSql, P("@ReqId", SqlDbType.Int, reqId));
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
            DateTime poDate;
            decimal convRate;

            if (!int.TryParse(hfLoadedReq.Value, out reqId) || ViewState["SaveToken"] == null) { ShowAlert("Select a Requisition and press Load."); return; }
            if (ddlRequisition.SelectedValue != hfLoadedReq.Value) { ShowAlert("Requisition changed. Please press Load again."); return; }
            if (!int.TryParse(ddlSupplier.SelectedValue, out supplierId)) { ShowAlert("Please select a Supplier."); return; }
            if (!TryDate(txtPoDate.Text, out poDate)) { ShowAlert("PO Date is required."); return; }
            if (!int.TryParse(ddlCurrency.SelectedValue, out currencyId)) { ShowAlert("Please select a Currency."); return; }
            if (!TryNumber(txtConvRate.Text, out convRate) || convRate <= 0) { ShowAlert("Conv. Rate must be greater than 0."); return; }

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
                    ReqDetailId = Convert.ToInt32(((HiddenField)item.FindControl("hfReqDetailId")).Value),
                    Qty = qty,
                    Rate = Math.Round(rate, 4),
                    Remarks = ((TextBox)item.FindControl("txtItemRemarks")).Text.Trim()
                });
            }
            if (lines.Count == 0) { ShowAlert("Enter PO Qty for at least one item."); return; }

            string poNo;
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlTransaction tran = con.BeginTransaction())
                {
                    // একই Requisition এ একসাথে দুইজন Save করলে Balance যেন না ছাড়ায়
                    object locked = Scalar(con, tran,
                        @"DECLARE @r INT;
                          EXEC @r = sp_getapplock @Resource = @Res, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 10000;
                          SELECT @r;",
                        P("@Res", SqlDbType.NVarChar, "PO_REQ_" + reqId));
                    if (Convert.ToInt32(locked) < 0) { ShowAlert("Requisition is busy. Please try again."); return; }

                    Guid token = (Guid)ViewState["SaveToken"];
                    if (Convert.ToInt32(Scalar(con, tran, "SELECT COUNT(*) FROM dbo.PurchaseOrderMaster WHERE SaveToken = @T",
                            P("@T", SqlDbType.UniqueIdentifier, token))) > 0)
                    {
                        ShowAlert("This Purchase Order is already saved.");
                        return;
                    }

                    DataTable req = Query(con, tran, "SELECT ReqNo FROM dbo.vw_PO_Requisition WHERE ReqId = @ReqId", P("@ReqId", SqlDbType.Int, reqId));
                    if (req.Rows.Count == 0) { ShowAlert("This Requisition is no longer approved."); return; }

                    object supplierName = Scalar(con, tran, "SELECT SupplierName FROM dbo.vw_PO_Supplier WHERE SupplierId = @Id", P("@Id", SqlDbType.Int, supplierId));
                    object currencyName = Scalar(con, tran, "SELECT CurrencyName FROM dbo.vw_PO_Currency WHERE CurrencyId = @Id", P("@Id", SqlDbType.Int, currencyId));
                    if (supplierName == null || currencyName == null) { ShowAlert("Supplier or Currency not found."); return; }

                    // ডাটাবেস থেকে বর্তমান Balance যাচাই
                    var balance = new Dictionary<int, DataRow>();
                    foreach (DataRow row in Query(con, tran, ReqItemSql, P("@ReqId", SqlDbType.Int, reqId)).Rows)
                        balance[Convert.ToInt32(row["ReqDetailId"])] = row;

                    foreach (PoLine line in lines)
                    {
                        DataRow row;
                        if (!balance.TryGetValue(line.ReqDetailId, out row)) { ShowAlert("An item has no balance left. Please press Load again."); return; }

                        decimal bal = Convert.ToDecimal(row["BalanceQty"]);
                        line.ItemId = Convert.ToInt32(row["ItemId"]);
                        line.ItemName = Convert.ToString(row["ItemName"]);
                        line.UnitName = Convert.ToString(row["UnitName"]);
                        if (line.Qty > bal) { ShowAlert(line.ItemName + ": PO Qty cannot exceed Balance " + bal.ToString("0.####")); return; }
                    }

                    int poId = Convert.ToInt32(Scalar(con, tran,
                        @"INSERT dbo.PurchaseOrderMaster
                                (PoDate, ReqId, RequisitionNo, SupplierId, SupplierName, CurrencyId, CurrencyName, ConvRate, Remarks, StatusId, CreatedBy, SaveToken)
                          VALUES (@Date, @ReqId, @ReqNo, @SupId, @SupName, @CurId, @CurName, @Conv, @Rm, @Status, @By, @T);
                          SELECT CAST(SCOPE_IDENTITY() AS INT);",
                        P("@Date", SqlDbType.Date, poDate),
                        P("@ReqId", SqlDbType.Int, reqId),
                        P("@ReqNo", SqlDbType.NVarChar, Convert.ToString(req.Rows[0]["ReqNo"])),
                        P("@SupId", SqlDbType.Int, supplierId),
                        P("@SupName", SqlDbType.NVarChar, Convert.ToString(supplierName)),
                        P("@CurId", SqlDbType.Int, currencyId),
                        P("@CurName", SqlDbType.NVarChar, Convert.ToString(currencyName)),
                        Dec("@Conv", convRate, 6),
                        P("@Rm", SqlDbType.NVarChar, Cut(txtRemarks.Text.Trim(), 500)),
                        P("@Status", SqlDbType.TinyInt, StatusConfirmed),
                        P("@By", SqlDbType.NVarChar, MyUserId),
                        P("@T", SqlDbType.UniqueIdentifier, token)));

                    foreach (PoLine line in lines)
                    {
                        Scalar(con, tran,
                            @"INSERT dbo.PurchaseOrderDetail (PoId, ReqDetailId, ItemId, ItemName, UnitName, PoQty, Rate, Remarks)
                              VALUES (@PoId, @ReqDetailId, @ItemId, @ItemName, @Unit, @Qty, @Rate, @Rm)",
                            P("@PoId", SqlDbType.Int, poId),
                            P("@ReqDetailId", SqlDbType.Int, line.ReqDetailId),
                            P("@ItemId", SqlDbType.Int, line.ItemId),
                            P("@ItemName", SqlDbType.NVarChar, line.ItemName),
                            P("@Unit", SqlDbType.NVarChar, line.UnitName),
                            Dec("@Qty", line.Qty, 4),
                            Dec("@Rate", line.Rate, 4),
                            P("@Rm", SqlDbType.NVarChar, Cut(line.Remarks, 300)));
                    }

                    poNo = Convert.ToString(Scalar(con, tran, "SELECT PoNo FROM dbo.PurchaseOrderMaster WHERE PoId = @Id", P("@Id", SqlDbType.Int, poId)));
                    tran.Commit();   // Commit না হলে using শেষে নিজে থেকেই Rollback হয়
                }
            }
            catch (Exception ex) { ShowAlert(ex.Message); return; }

            ClearRequisition();
            ShowPanel(pnlList);
            LoadList();
            ShowAlert("Purchase Order " + poNo + " created.");
        }

        #endregion

        #region View / Cancel

        private void ShowPo(int poId)
        {
            try
            {
                DataTable head = Query("SELECT * FROM dbo.PurchaseOrderMaster WHERE PoId = @Id", P("@Id", SqlDbType.Int, poId));
                if (head.Rows.Count == 0) { ShowAlert("Purchase Order not found."); return; }

                DataRow r = head.Rows[0];
                bool confirmed = Convert.ToInt32(r["StatusId"]) == StatusConfirmed;

                hfPoId.Value = poId.ToString();
                lblViewTitle.Text = "Purchase Order : " + Encode(r["PoNo"]);
                lblVPoNo.Text = Encode(r["PoNo"]);
                lblVPoDate.Text = Convert.ToDateTime(r["PoDate"]).ToString("dd-MMM-yyyy");
                lblVSupplier.Text = Encode(r["SupplierName"]);
                lblVReq.Text = Encode(r["RequisitionNo"]);
                lblVCurrency.Text = Encode(r["CurrencyName"]) + " (Rate " + Convert.ToDecimal(r["ConvRate"]).ToString("0.######") + ")";
                lblVBy.Text = Encode(r["CreatedBy"]) + ", " + Convert.ToDateTime(r["CreatedDate"]).ToString("dd-MMM-yyyy hh:mm tt");
                lblVRemarks.Text = Encode(r["Remarks"]);

                if (confirmed)
                    lblVStatus.Text = "<span class='px-2 py-0.5 rounded-full text-xs font-medium bg-green-100 text-green-700'>Confirmed</span>";
                else
                {
                    string info = Encode(r["CancelledBy"]);
                    if (r["CancelledDate"] != DBNull.Value) info += ", " + Convert.ToDateTime(r["CancelledDate"]).ToString("dd-MMM-yyyy hh:mm tt");
                    lblVStatus.Text = "<span class='px-2 py-0.5 rounded-full text-xs font-medium bg-red-100 text-red-700'>Cancelled</span>" +
                                      "<span class='ml-2 text-xs text-gray-600'>" + info + "<br/>" + Encode(r["CancelRemarks"]) + "</span>";
                }

                DataTable items = Query(
                    "SELECT ItemName, UnitName, PoQty, Rate, Amount, Remarks FROM dbo.PurchaseOrderDetail WHERE PoId = @Id ORDER BY PoDetailId",
                    P("@Id", SqlDbType.Int, poId));
                ListView3.DataSource = items;
                ListView3.DataBind();

                decimal total = 0;
                foreach (DataRow row in items.Rows) total += Convert.ToDecimal(row["Amount"]);
                lblVTotal.Text = total.ToString("N2");

                txtCancelRemarks.Text = string.Empty;
                pnlCancelBox.Visible = btnCancelPo.Visible = confirmed && CanManage;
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

            int affected;
            try
            {
                affected = Convert.ToInt32(Query(
                    @"UPDATE dbo.PurchaseOrderMaster
                      SET    StatusId = @Cancelled, CancelledBy = @By, CancelledDate = GETDATE(), CancelRemarks = @Rm
                      WHERE  PoId = @Id AND StatusId = @Confirmed;
                      SELECT @@ROWCOUNT;",
                    P("@Cancelled", SqlDbType.TinyInt, StatusCancelled),
                    P("@Confirmed", SqlDbType.TinyInt, StatusConfirmed),
                    P("@By", SqlDbType.NVarChar, MyUserId),
                    P("@Rm", SqlDbType.NVarChar, Cut(reason, 500)),
                    P("@Id", SqlDbType.Int, poId)).Rows[0][0]);
            }
            catch (Exception ex) { ShowAlert(ex.Message); return; }

            ShowPo(poId);
            ShowAlert(affected > 0 ? "Purchase Order cancelled." : "This Purchase Order is already cancelled.");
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
                return Query(con, null, sql, parameters);
        }

        private static DataTable Query(SqlConnection con, SqlTransaction tran, string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand cmd = new SqlCommand(sql, con, tran))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddRange(parameters);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                cmd.Parameters.Clear();
                return dt;
            }
        }

        private static object Scalar(SqlConnection con, SqlTransaction tran, string sql, params SqlParameter[] parameters)
        {
            using (SqlCommand cmd = new SqlCommand(sql, con, tran))
            {
                cmd.Parameters.AddRange(parameters);
                object result = cmd.ExecuteScalar();
                cmd.Parameters.Clear();
                return result;
            }
        }

        private static bool TryDate(string text, out DateTime date)
        {
            return DateTime.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
        }

        // Decimal(18,x) এর সীমার বাইরের সংখ্যা বাতিল
        private static bool TryNumber(string text, out decimal number)
        {
            return decimal.TryParse((text ?? "").Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out number)
                   && Math.Abs(number) < 1000000000m;
        }

        private static string Cut(string text, int max)
        {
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
