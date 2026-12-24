using Nexa_ERP.Connection;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.Procurement
{
    public partial class purchaseRequisition : Nexa_ERP.Security.SecurePage
    {
        // প্রতিবার নতুন object, কারণ using শেষে Dispose হলে পুরনো connection এর ConnectionString মুছে যায়
        private static SqlConnection OpenDb()
        {
            return new DatabaseConnectionMerchandising().openConnection();
        }

        // শুধু Draft অবস্থার রিকুইজিশন Edit করা যাবে
        private const int DraftStatusId = 1;
        private const int SubmittedStatusId = 2;

        // Add করা আইটেমগুলো Save করার আগ পর্যন্ত ViewState এ থাকবে
        private DataTable RequisitionItems
        {
            get
            {
                var dt = ViewState["RequisitionItems"] as DataTable;
                if (dt == null)
                {
                    dt = CreateItemTable();
                    ViewState["RequisitionItems"] = dt;
                }
                return dt;
            }
        }

        private string MyUserId
        {
            get { return Session["UserId"] != null ? Session["UserId"].ToString() : ""; }
        }

        // =============================================================
        //  Page Load
        // =============================================================
        protected void Page_Load(object sender, EventArgs e)
        {
            // readonly এভাবে দিলে JavaScript এ বসানো value postback এ হারায় না
            txtRequisitionNo.Attributes["readonly"] = "readonly";
            txtUnit.Attributes["readonly"] = "readonly";

            if (!IsPostBack)
            {
                // Login এর সময় Session এ যে UserId রাখেন সেটা এখানে বসবে
                if (Session["UserId"] != null)
                    hfUserId.Value = Session["UserId"].ToString();

                LoadBranches(ddlSearchBranch);   // List পেজের filter
                LoadBranches(ddlBranch);         // Master Information
                LoadDepartments();               // Master Information (Approval Layer এর ভিত্তি)
                LoadStatuses();                  // List পেজের Status filter
                LoadStores(null);                // Branch সিলেক্ট না করা পর্যন্ত খালি
                LoadRequisitionTypes();
                LoadItems();
                LoadCurrencies();
                BindItemList();
                LoadRequisitionList();           // List পেজের ডাটা

                txtRequisitionNo.Text = GenerateRequisitionNo();
                txtRequisitionDate.Text = DateTime.Today.ToString("yyyy-MM-dd");   // type="date" এর format
            }
            else
            {
                // ListItem এর data-unit attribute postback এ থাকে না, তাই আবার লোড করতে হয়
                string selectedItem = ddlItemName.SelectedValue;
                LoadItems();

                ListItem li = ddlItemName.Items.FindByValue(selectedItem);
                if (li != null)
                {
                    ddlItemName.ClearSelection();
                    li.Selected = true;
                }
            }
        }

        // =============================================================
        //  Branch পরিবর্তন করলে শুধু ওই Branch এর Store দেখাবে
        // =============================================================
        protected void ddlBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            int branchId;
            LoadStores(int.TryParse(ddlBranch.SelectedValue, out branchId) ? (int?)branchId : null);
        }

        // =============================================================
        //  List এর রো তে ডবল ক্লিক  =>  Edit mode
        // =============================================================
        protected void btnLoadEdit_Click(object sender, EventArgs e)
        {
            int reqId;
            if (!int.TryParse(hfEditId.Value, out reqId))
            {
                SwitchPage("List");
                return;
            }

            LoadRequisitionForEdit(reqId);
        }

        private void LoadRequisitionForEdit(int reqId)
        {
            DataTable master = new DataTable();
            DataTable src = new DataTable();

            try
            {
                using (SqlConnection con = OpenDb())
                {
                    using (SqlCommand cmd = new SqlCommand(
                        @"SELECT RequisitionId, RequisitionNo, RequisitionDate, BranchId, DepartmentId, RequisitionTypeId,
                                 ReceivingStoreId, PurchaseType, PriorityType, RequisitionBy, Remarks, StatusId
                          FROM   dbo.PurchaseRequisitionMaster
                          WHERE  RequisitionId = @Id", con))
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = reqId;
                        adapter.Fill(master);
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        @"SELECT d.ItemId, i.ItemName, d.ReqQty, d.StockQty, u.UnitName, d.Rate,
                                 d.CurrencyId, c.CurrencyCode + ' - ' + c.CurrencyName AS CurrencyText,
                                 d.Origin, d.ItemSpecification, d.Remarks
                          FROM   dbo.PurchaseRequisitionDetails d
                                 INNER JOIN dbo.ItemName i ON i.ItemId = d.ItemId
                                 LEFT JOIN  dbo.ItemUnit u ON u.UnitId = i.UnitId
                                 LEFT JOIN  dbo.Currency c ON c.CurrencyId = d.CurrencyId
                          WHERE  d.RequisitionId = @Id
                          ORDER BY d.ItemId", con))
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = reqId;
                        adapter.Fill(src);
                    }
                }
            }
            catch (Exception ex)
            {
                SwitchPage("List");
                ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex));
                return;
            }

            if (master.Rows.Count == 0)
            {
                SwitchPage("List");
                ShowAlert("Requisition not found.");
                return;
            }

            DataRow m = master.Rows[0];

            if (Convert.ToInt32(m["StatusId"]) != DraftStatusId)
            {
                SwitchPage("List");
                ShowAlert("Only a Draft requisition can be edited.");
                return;
            }

            // ---- Details => ViewState DataTable ----
            DataTable items = CreateItemTable();
            foreach (DataRow r in src.Rows)
            {
                DataRow row = items.NewRow();
                row["ItemId"] = Convert.ToInt32(r["ItemId"]);
                row["ItemName"] = r["ItemName"].ToString();
                row["ReqQty"] = r["ReqQty"] == DBNull.Value ? 0m : Convert.ToDecimal(r["ReqQty"]);
                row["StockQty"] = r["StockQty"] == DBNull.Value ? 0m : Convert.ToDecimal(r["StockQty"]);
                row["UnitName"] = r["UnitName"] == DBNull.Value ? "" : r["UnitName"].ToString();
                row["Rate"] = r["Rate"] == DBNull.Value ? 0m : Convert.ToDecimal(r["Rate"]);

                if (r["CurrencyId"] == DBNull.Value)
                {
                    row["CurrencyId"] = DBNull.Value;
                    row["CurrencyText"] = "";
                }
                else
                {
                    row["CurrencyId"] = Convert.ToInt32(r["CurrencyId"]);
                    row["CurrencyText"] = r["CurrencyText"].ToString();
                }

                row["Origin"] = r["Origin"] == DBNull.Value ? "" : r["Origin"].ToString();
                row["ItemSpecification"] = r["ItemSpecification"] == DBNull.Value ? "" : r["ItemSpecification"].ToString();
                row["Remarks"] = r["Remarks"] == DBNull.Value ? "" : r["Remarks"].ToString();
                items.Rows.Add(row);
            }
            ViewState["RequisitionItems"] = items;
            BindItemList();
            ClearItemFields();

            // ---- Master => ফর্ম ----
            SetSelected(ddlBranch, m["BranchId"]);
            SetSelected(ddlDepartment, m["DepartmentId"]);

            int branchId;
            LoadStores(int.TryParse(ddlBranch.SelectedValue, out branchId) ? (int?)branchId : null);
            SetSelected(ddlReceivingStore, m["ReceivingStoreId"]);

            SetSelected(ddlRequisitionType, m["RequisitionTypeId"]);
            SetSelected(ddlPurchaseType, m["PurchaseType"]);
            SetSelected(ddlPriorityType, m["PriorityType"]);

            txtRequisitionNo.Text = m["RequisitionNo"].ToString();
            txtRequisitionDate.Text = Convert.ToDateTime(m["RequisitionDate"]).ToString("yyyy-MM-dd");
            txtRequisitionBy.Text = m["RequisitionBy"] == DBNull.Value ? "" : m["RequisitionBy"].ToString();
            txtMasterRemarks.Text = m["Remarks"] == DBNull.Value ? "" : m["Remarks"].ToString();

            hfRequisitionId.Value = reqId.ToString();
            lblFormTitle.Text = "Edit Purchase Requisition (" + txtRequisitionNo.Text + ")";

            SwitchPage("Requisition");
        }

        private static void SetSelected(DropDownList ddl, object value)
        {
            ddl.ClearSelection();
            if (value == null || value == DBNull.Value) return;

            ListItem li = ddl.Items.FindByValue(value.ToString());
            if (li != null) li.Selected = true;
        }

        // =============================================================
        //  Add Item  —  একই আইটেম এক রিকুইজিশনে দুইবার যোগ হবে না
        // =============================================================
        protected void btnAddItem_Click(object sender, EventArgs e)
        {
            string __rid = (hfRequisitionId.Value ?? "").Trim();
            bool __isNew = (__rid == "" || __rid == "0");
            if (!EnsureSave(__isNew)) return;

            int itemId;
            if (!int.TryParse(ddlItemName.SelectedValue, out itemId))
            {
                ShowAlert("Please select an item.");
                return;
            }

            DataTable dt = RequisitionItems;

            if (dt.Select("ItemId = " + itemId).Length > 0)
            {
                ShowAlert("This item is already added in this requisition: " + ddlItemName.SelectedItem.Text);
                return;
            }

            decimal reqQty;
            if (!decimal.TryParse(txtRequisitionQty.Text.Trim(), out reqQty) || reqQty <= 0)
            {
                ShowAlert("Please enter a valid Req. Qty (greater than 0).");
                return;
            }

            decimal stockQty = 0;
            if (txtStockQty.Text.Trim().Length > 0 &&
                (!decimal.TryParse(txtStockQty.Text.Trim(), out stockQty) || stockQty < 0))
            {
                ShowAlert("Please enter a valid Stock Qty.");
                return;
            }

            decimal rate = 0;
            if (txtRate.Text.Trim().Length > 0 &&
                (!decimal.TryParse(txtRate.Text.Trim(), out rate) || rate < 0))
            {
                ShowAlert("Please enter a valid Rate.");
                return;
            }

            WarnIfItemAlreadyRequested(itemId);

            DataRow row = dt.NewRow();
            row["ItemId"] = itemId;
            row["ItemName"] = ddlItemName.SelectedItem.Text;
            row["ReqQty"] = reqQty;
            row["StockQty"] = stockQty;
            row["UnitName"] = ddlItemName.SelectedItem.Attributes["data-unit"] ?? "";
            row["Rate"] = rate;

            if (string.IsNullOrEmpty(ddlCurrency.SelectedValue))
            {
                row["CurrencyId"] = DBNull.Value;
                row["CurrencyText"] = "";
            }
            else
            {
                row["CurrencyId"] = Convert.ToInt32(ddlCurrency.SelectedValue);
                row["CurrencyText"] = ddlCurrency.SelectedItem.Text;
            }

            row["Origin"] = txtOrigin.Text.Trim();
            row["ItemSpecification"] = txtItemSpecification.Text.Trim();
            row["Remarks"] = txtRemarks.Text.Trim();
            dt.Rows.Add(row);

            BindItemList();
            ClearItemFields();
        }

        // Grid থেকে আইটেম Remove
        protected void ListView2_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            if (e.CommandName != "RemoveItem") return;
            string __rid = (hfRequisitionId.Value ?? "").Trim();
            bool __isNew = (__rid == "" || __rid == "0");
            if (!EnsureSave(__isNew)) return;

            int itemId = Convert.ToInt32(e.CommandArgument);
            foreach (DataRow row in RequisitionItems.Select("ItemId = " + itemId))
                RequisitionItems.Rows.Remove(row);

            BindItemList();
            txtUnit.Text = ddlItemName.SelectedItem.Attributes["data-unit"] ?? "";
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ClearItemFields();
        }

        // =============================================================
        //  Save (Draft = 1)  /  Submitted (Submitted = 2)
        //  hfRequisitionId এ মান থাকলে Update, না থাকলে নতুন Insert
        // =============================================================
        protected void btnSave_Click(object sender, EventArgs e)
        {
            SaveRequisition(1);
        }

        protected void btnSubmitted_Click(object sender, EventArgs e)
        {
            SaveRequisition(2);
        }

        private void SaveRequisition(int statusId)
        {
            string __rid = (hfRequisitionId.Value ?? "").Trim();
            bool __isNew = (__rid == "" || __rid == "0");
            if (!EnsureSave(__isNew)) return;

            if (string.IsNullOrEmpty(ddlBranch.SelectedValue))
            { ShowAlert("Please select a branch."); return; }

            if (string.IsNullOrEmpty(ddlDepartment.SelectedValue))
            { ShowAlert("Please select a department."); return; }

            if (string.IsNullOrEmpty(ddlRequisitionType.SelectedValue))
            { ShowAlert("Please select a requisition type."); return; }

            if (string.IsNullOrEmpty(txtRequisitionDate.Text))
            { ShowAlert("Please select requisition date."); return; }

            if (string.IsNullOrEmpty(ddlPurchaseType.SelectedValue))
            { ShowAlert("Please select a purchase type."); return; }

            if (string.IsNullOrEmpty(ddlReceivingStore.SelectedValue))
            { ShowAlert("Please select a receiving store."); return; }

            if (string.IsNullOrEmpty(ddlPriorityType.SelectedValue))
            { ShowAlert("Please select a priority type."); return; }

            if (RequisitionItems.Rows.Count == 0)
            { ShowAlert("Please add at least one item."); return; }

            // Submit করতে হলে ঐ Department এর Approval Layer থাকতে হবে
            if (statusId == SubmittedStatusId &&
                !HasApprovalLayer(Convert.ToInt32(ddlDepartment.SelectedValue)))
            {
                ShowAlert("No approval layer is configured for this department. Please configure it first.");
                return;
            }

            DateTime reqDate;
            if (!DateTime.TryParseExact(txtRequisitionDate.Text.Trim(), "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out reqDate))
            { ShowAlert("Invalid requisition date."); return; }

            int editId;
            bool isEdit = int.TryParse(hfRequisitionId.Value, out editId);

            string newNo = null;
            bool notDraft = false;

            // Master, Details, Department ও Approval Chain একটি Transaction এ।
            // কোনো ধাপ ব্যর্থ হলে কিছুই সেভ হবে না (Commit না হলে using শেষে Rollback)।
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlTransaction tran = con.BeginTransaction())
                {
                    // অন্য ট্যাব/ইউজার ইতিমধ্যে Submit করে ফেললে পুরোনো ফর্ম দিয়ে overwrite করা যাবে না
                    if (isEdit && !IsRequisitionDraft(con, tran, editId))
                    {
                        notDraft = true;
                    }
                    else
                    {
                        string procName = isEdit ? "dbo.sp_PurchaseRequisition_Update"
                                                 : "dbo.sp_PurchaseRequisition_Save";

                        using (SqlCommand cmd = new SqlCommand(procName, con, tran))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            if (isEdit)
                                cmd.Parameters.Add("@RequisitionId", SqlDbType.Int).Value = editId;

                            cmd.Parameters.Add("@BranchId", SqlDbType.Int).Value = Convert.ToInt32(ddlBranch.SelectedValue);
                            cmd.Parameters.Add("@RequisitionTypeId", SqlDbType.Int).Value = Convert.ToInt32(ddlRequisitionType.SelectedValue);
                            cmd.Parameters.Add("@RequisitionDate", SqlDbType.Date).Value = reqDate;
                            cmd.Parameters.AddWithValue("@PurchaseType", ddlPurchaseType.SelectedValue);
                            cmd.Parameters.Add("@ReceivingStoreId", SqlDbType.Int).Value = Convert.ToInt32(ddlReceivingStore.SelectedValue);
                            cmd.Parameters.AddWithValue("@PriorityType", ddlPriorityType.SelectedValue);
                            cmd.Parameters.AddWithValue("@RequisitionBy", txtRequisitionBy.Text.Trim());
                            cmd.Parameters.AddWithValue("@Remarks", txtMasterRemarks.Text.Trim());
                            cmd.Parameters.Add("@StatusId", SqlDbType.Int).Value = statusId;

                            if (!isEdit)
                                cmd.Parameters.AddWithValue("@CreatedBy", MyUserId);

                            // Detail এর সব row একসাথে Table-Valued Parameter হিসেবে যাবে
                            DataTable items = RequisitionItems.DefaultView.ToTable(false,
                                "ItemId", "ReqQty", "StockQty", "Rate", "CurrencyId",
                                "Origin", "ItemSpecification", "Remarks");

                            SqlParameter pItems = cmd.Parameters.Add("@Items", SqlDbType.Structured);
                            pItems.TypeName = "dbo.PurchaseRequisitionItemType";
                            pItems.Value = items;

                            var outNo = new SqlParameter("@NewRequisitionNo", SqlDbType.NVarChar, 30)
                            {
                                Direction = ParameterDirection.Output
                            };
                            cmd.Parameters.Add(outNo);

                            cmd.ExecuteNonQuery();

                            newNo = Convert.ToString(outNo.Value);
                        }

                        // ---- Department বসানো + Submit হলে Approval Chain তৈরি ----
                        int savedId = editId;
                        if (!isEdit)
                        {
                            using (SqlCommand f = new SqlCommand(
                                "SELECT RequisitionId FROM dbo.PurchaseRequisitionMaster WHERE RequisitionNo = @No", con, tran))
                            {
                                f.Parameters.Add("@No", SqlDbType.NVarChar, 30).Value = newNo;
                                object id = f.ExecuteScalar();
                                if (id == null) throw new InvalidOperationException("Saved requisition was not found.");
                                savedId = Convert.ToInt32(id);
                            }
                        }

                        using (SqlCommand d = new SqlCommand(
                            "UPDATE dbo.PurchaseRequisitionMaster SET DepartmentId = @Dept, CurrentLevel = NULL WHERE RequisitionId = @Id", con, tran))
                        {
                            d.Parameters.Add("@Dept", SqlDbType.Int).Value = Convert.ToInt32(ddlDepartment.SelectedValue);
                            d.Parameters.Add("@Id", SqlDbType.Int).Value = savedId;
                            d.ExecuteNonQuery();
                        }

                        if (statusId == SubmittedStatusId)
                        {
                            using (SqlCommand init = new SqlCommand("dbo.sp_PRApproval_Init", con, tran))
                            {
                                init.CommandType = CommandType.StoredProcedure;
                                init.Parameters.Add("@RequisitionId", SqlDbType.Int).Value = savedId;
                                init.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex));
                return;
            }

            if (notDraft)
            {
                ShowAlert("Only a Draft requisition can be edited. This requisition is no longer a Draft.");
                ResetForm();
                LoadRequisitionList();
                SwitchPage("List");
                return;
            }

            // Update এ SP নম্বর ফেরত না দিলে ফর্মের নম্বরটাই দেখাবে (ResetForm এর আগে ধরে রাখা)
            string shownNo = string.IsNullOrEmpty(newNo) ? txtRequisitionNo.Text : newNo;

            string action = statusId == SubmittedStatusId ? "Submitted" : (isEdit ? "Updated" : "Saved");
            ResetForm();
            LoadRequisitionList();

            // Edit শেষে List এ ফিরে যাবে
            if (isEdit) SwitchPage("List");

            ShowAlert(action + " successfully. Requisition No: " + shownNo);
        }

        // শুধু Draft (StatusId = 1) হলে true। Transaction শেষ না হওয়া পর্যন্ত সারিটি lock থাকে
        private static bool IsRequisitionDraft(SqlConnection con, SqlTransaction tran, int reqId)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT StatusId FROM dbo.PurchaseRequisitionMaster WITH (UPDLOCK, HOLDLOCK) WHERE RequisitionId = @Id", con, tran))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = reqId;
                object o = cmd.ExecuteScalar();
                return o != null && o != DBNull.Value && Convert.ToInt32(o) == DraftStatusId;
            }
        }

        // ঐ Department এ অন্তত একটি Approval Level আছে কিনা
        private bool HasApprovalLayer(int departmentId)
        {
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM dbo.PRApprovalLayer WHERE DepartmentId = @D", con))
                {
                    cmd.Parameters.Add("@D", SqlDbType.Int).Value = departmentId;
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); return false; }
        }

        // =============================================================
        //  Create New / Cancel  —  পুরো ফর্ম খালি করে নতুন নম্বর
        // =============================================================
        protected void btnCreateNew_Click(object sender, EventArgs e)
        {
            if (!EnsureAdd()) return;

            ResetForm();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "printPage", "window.print();", true);
        }

        private void ResetForm()
        {
            ViewState["RequisitionItems"] = null;
            BindItemList();
            ClearItemFields();

            hfRequisitionId.Value = string.Empty;
            hfEditId.Value = string.Empty;
            lblFormTitle.Text = "Purchase Requisition";

            ddlBranch.ClearSelection();
            ddlDepartment.ClearSelection();
            LoadStores(null);
            ddlRequisitionType.ClearSelection();
            ddlPurchaseType.ClearSelection();
            ddlPriorityType.ClearSelection();

            txtRequisitionBy.Text = string.Empty;
            txtMasterRemarks.Text = string.Empty;
            txtRequisitionDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtRequisitionNo.Text = GenerateRequisitionNo();
        }

        // =============================================================
        //  List পেজ — Search ও List bind
        // =============================================================
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadRequisitionList();
        }

        // =============================================================
        //  Submitted => Draft
        //  শুধু যতক্ষণ কোনো Approver Action নেননি। Action শুরু হলে আর ফেরানো যাবে না।
        // =============================================================
        protected void ListView1_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteReq")
            {
                if (!EnsureDelete()) return;
                DeleteRequisition(Convert.ToInt32(e.CommandArgument));
                return;
            }

            if (e.CommandName != "ReturnToDraft") return;
            if (!EnsureEdit()) return;

            ReturnToDraft(Convert.ToInt32(e.CommandArgument));
        }

        private void ReturnToDraft(int reqId)
        {
            int affected = 0;

            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlTransaction tran = con.BeginTransaction())
                {
                    // WHERE এ StatusId = Submitted থাকায় Approved/Rejected/Draft রিকুইজিশনে কিছু বদলাবে না।
                    // কোনো Level এ Approve/Reject হয়ে গেলে (ApprovalStatus <> 0) আর ফেরানো যাবে না।
                    using (SqlCommand cmd = new SqlCommand(
                        @"UPDATE m
                             SET StatusId = @Draft, CurrentLevel = NULL
                            FROM dbo.PurchaseRequisitionMaster m
                           WHERE m.RequisitionId = @Id
                             AND m.StatusId = @Submitted
                             AND NOT EXISTS (SELECT 1 FROM dbo.PurchaseRequisitionApproval a
                                              WHERE a.RequisitionId = m.RequisitionId AND a.ApprovalStatus <> 0);

                          IF @@ROWCOUNT > 0
                              DELETE FROM dbo.PurchaseRequisitionApproval WHERE RequisitionId = @Id;", con, tran))
                    {
                        cmd.Parameters.Add("@Draft", SqlDbType.Int).Value = DraftStatusId;
                        cmd.Parameters.Add("@Submitted", SqlDbType.Int).Value = SubmittedStatusId;
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = reqId;
                        affected = cmd.ExecuteNonQuery();
                    }

                    tran.Commit();
                }
            }
            catch (Exception ex)
            {
                ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex));
                return;
            }

            LoadRequisitionList();

            ShowAlert(affected > 0
                ? "Requisition returned to Draft successfully."
                : "Only a Submitted requisition that no approver has acted on yet can be returned to Draft.");
        }

        private void LoadRequisitionList()
        {
            int branchId, statusId;
            DateTime fromDate, toDate;

            int? pBranch = int.TryParse(ddlSearchBranch.SelectedValue, out branchId) ? (int?)branchId : null;
            int? pStatus = int.TryParse(ddlRequisitionStatus.SelectedValue, out statusId) ? (int?)statusId : null;
            DateTime? pFrom = DateTime.TryParse(txtFromDate.Text, CultureInfo.InvariantCulture, DateTimeStyles.None, out fromDate)
                                ? (DateTime?)fromDate : null;
            DateTime? pTo = DateTime.TryParse(txtToDate.Text, CultureInfo.InvariantCulture, DateTimeStyles.None, out toDate)
                                ? (DateTime?)toDate : null;

            const string sql = @"
                SELECT  m.RequisitionId,
                        m.RequisitionNo,
                        m.RequisitionDate,
                        b.BranchName,
                        dp.DepartmentName,
                        t.RequisitionTypeName,
                        s.StoreName,
                        m.PurchaseType,
                        m.PriorityType,
                        m.RequisitionBy,
                        st.StatusName,
                        m.StatusId,
                        (SELECT COUNT(*) FROM dbo.PurchaseRequisitionDetails d
                          WHERE d.RequisitionId = m.RequisitionId) AS TotalItems
                FROM    dbo.PurchaseRequisitionMaster m
                        LEFT JOIN dbo.BranchInformation   b  ON b.BranchID = m.BranchId
                        LEFT JOIN dbo.Department          dp ON dp.DepartmentId = m.DepartmentId
                        LEFT JOIN dbo.RequisitionType     t  ON t.RequisitionTypeId = m.RequisitionTypeId
                        LEFT JOIN dbo.CrateStore          s  ON s.StoreId = m.ReceivingStoreId
                        LEFT JOIN dbo.RequisitionStatus   st ON st.StatusId = m.StatusId
                WHERE   (@BranchId IS NULL OR m.BranchId = @BranchId)
                  AND   (@StatusId IS NULL OR m.StatusId = @StatusId)
                  AND   (@ReqNo = '' OR m.RequisitionNo LIKE '%' + @ReqNo + '%')
                  AND   (@FromDate IS NULL OR m.RequisitionDate >= @FromDate)
                  AND   (@ToDate   IS NULL OR m.RequisitionDate <= @ToDate)
                ORDER BY m.RequisitionId DESC";

            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@BranchId", SqlDbType.Int).Value = (object)pBranch ?? DBNull.Value;
                    cmd.Parameters.Add("@StatusId", SqlDbType.Int).Value = (object)pStatus ?? DBNull.Value;
                    cmd.Parameters.Add("@ReqNo", SqlDbType.NVarChar, 30).Value = txtSearchRequisitionNo.Text.Trim();
                    cmd.Parameters.Add("@FromDate", SqlDbType.Date).Value = (object)pFrom ?? DBNull.Value;
                    cmd.Parameters.Add("@ToDate", SqlDbType.Date).Value = (object)pTo ?? DBNull.Value;

                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    ListView1.DataSource = dt;
                    ListView1.DataBind();
                }
            }
            catch (SqlException ex)
            {
                // 208 = টেবিল এখনও তৈরি হয়নি (SQL script চালানোর আগে)
                if (ex.Number != 208) ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
        }

        // =============================================================
        //  Item Table / Bind / Clear
        // =============================================================
        private static DataTable CreateItemTable()
        {
            var dt = new DataTable("RequisitionItems");   // ViewState এর জন্য TableName লাগে
            dt.Columns.Add("ItemId", typeof(int));
            dt.Columns.Add("ItemName", typeof(string));
            dt.Columns.Add("ReqQty", typeof(decimal));
            dt.Columns.Add("StockQty", typeof(decimal));
            dt.Columns.Add("UnitName", typeof(string));
            dt.Columns.Add("Rate", typeof(decimal));
            dt.Columns.Add("CurrencyId", typeof(int));
            dt.Columns.Add("CurrencyText", typeof(string));
            dt.Columns.Add("Origin", typeof(string));
            dt.Columns.Add("ItemSpecification", typeof(string));
            dt.Columns.Add("Remarks", typeof(string));
            return dt;
        }

        private void BindItemList()
        {
            ListView2.DataSource = RequisitionItems;
            ListView2.DataBind();
        }

        private void ClearItemFields()
        {
            ddlItemName.ClearSelection();
            ddlCurrency.ClearSelection();
            txtRequisitionQty.Text = string.Empty;
            txtStockQty.Text = string.Empty;
            txtUnit.Text = string.Empty;
            txtRate.Text = string.Empty;
            txtOrigin.Text = string.Empty;
            txtItemSpecification.Text = string.Empty;
            txtRemarks.Text = string.Empty;
        }

        // =============================================================
        //  Dropdown Loaders
        // =============================================================
        private void LoadBranches(DropDownList ddl)
        {
            BindDropDown(ddl,
                "SELECT BranchID, BranchName FROM dbo.BranchInformation ORDER BY BranchName",
                "BranchName", "BranchID", "--Select Branch--");
        }

        // ⚠ Department টেবিলের নাম মিলিয়ে নিন
        private void LoadDepartments()
        {
            BindDropDown(ddlDepartment,
                "SELECT DepartmentId, DepartmentName FROM dbo.Department ORDER BY DepartmentName",
                "DepartmentName", "DepartmentId", "--Select Department--");
        }

        private void LoadStores(int? branchId)
        {
            if (branchId == null)
            {
                ddlReceivingStore.Items.Clear();
                ddlReceivingStore.Items.Add(new ListItem("--Select Receiving Store--", ""));
                return;
            }

            // শুধু Active Store
            BindDropDown(ddlReceivingStore,
                @"SELECT StoreId, StoreName
                  FROM dbo.CrateStore
                  WHERE BranchId = @BranchId AND [Status] = 'Active'
                  ORDER BY StoreName",
                "StoreName", "StoreId", "--Select Receiving Store--",
                new SqlParameter("@BranchId", branchId.Value));
        }

        private void LoadStatuses()
        {
            BindDropDown(ddlRequisitionStatus,
                "SELECT StatusId, StatusName FROM dbo.RequisitionStatus ORDER BY StatusId",
                "StatusName", "StatusId", "--Select Req. Status--");
        }

        // ⚠ টেবিল/কলামের নাম আপনার আসল নাম দিয়ে মিলিয়ে নিন
        private void LoadRequisitionTypes()
        {
            BindDropDown(ddlRequisitionType,
                "SELECT RequisitionTypeId, RequisitionTypeName FROM dbo.RequisitionType ORDER BY RequisitionTypeName",
                "RequisitionTypeName", "RequisitionTypeId", "--Select Requisition Type--");
        }

        private void LoadCurrencies()
        {
            BindDropDown(ddlCurrency,
                @"SELECT CurrencyId, CurrencyCode + ' - ' + CurrencyName AS CurrencyText
                  FROM dbo.Currency
                  WHERE [Status] = 1
                  ORDER BY CurrencyCode",
                "CurrencyText", "CurrencyId", "--Select Currency--");
        }

        // Item এর Unit "data-unit" attribute এ থাকে, JavaScript সেটা Unit ফিল্ডে বসায়
        private void LoadItems()
        {
            ddlItemName.Items.Clear();
            ddlItemName.Items.Add(new ListItem("--Select Item--", ""));

            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT i.ItemId, i.ItemName, u.UnitName
                      FROM dbo.ItemName i
                           LEFT JOIN dbo.ItemUnit u ON u.UnitId = i.UnitId
                      ORDER BY i.ItemName", con))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        var li = new ListItem(dr["ItemName"].ToString(), dr["ItemId"].ToString());
                        li.Attributes["data-unit"] = dr["UnitName"].ToString();
                        ddlItemName.Items.Add(li);
                    }
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
        }

        // =============================================================
        //  Requisition No Auto Generate  =>  PR-202611-0001
        //  এটা শুধু স্ক্রিনে দেখানোর জন্য। আসল নম্বর Save এর সময়
        //  stored procedure এর ভেতরে transaction এ generate হয়।
        // =============================================================
        private string GenerateRequisitionNo()
        {
            string prefix = "PR-" + DateTime.Now.ToString("yyyyMM") + "-";
            int next = 1;

            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT ISNULL(MAX(CAST(RIGHT(RequisitionNo, 4) AS INT)), 0) + 1
                      FROM dbo.PurchaseRequisitionMaster
                      WHERE RequisitionNo LIKE @prefix + '%'", con))
                {
                    cmd.Parameters.AddWithValue("@prefix", prefix);
                    next = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (SqlException ex)
            {
                // 208 = টেবিল এখনও তৈরি হয়নি, তখন প্রথম নম্বর দেখাবে
                if (ex.Number != 208) ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }

            return prefix + next.ToString("D4");
        }

        // =============================================================
        //  Helpers
        // =============================================================
        private void BindDropDown(DropDownList ddl, string sql,
                                  string textField, string valueField, string placeholder,
                                  params SqlParameter[] parameters)
        {
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddRange(parameters);

                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);

                    ddl.DataSource = dt;
                    ddl.DataTextField = textField;
                    ddl.DataValueField = valueField;
                    ddl.DataBind();
                    cmd.Parameters.Clear();
                }
            }
            catch (Exception ex)
            {
                ddl.Items.Clear();
                ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }

            ddl.Items.Insert(0, new ListItem(placeholder, ""));
        }

        // "List" অথবা "Requisition" — পেজ লোড হওয়ার পর কোনটা দেখাবে
        private void SwitchPage(string page)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "switchPage",
                "sessionStorage.setItem('PI_Page','" + page + "');", true);
        }

        private void ShowAlert(string message)
        {
            string safe = (message ?? string.Empty)
                                 .Replace("\\", "\\\\")
                                 .Replace("'", "\\'")
                                 .Replace("\r", " ")
                                 .Replace("\n", " ");
            ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(),
                "alert('" + safe + "');", true);
        }

        // =============================================================
        //  Delete: শুধু Draft Requisition (sp_PurchaseRequisition_Delete যাচাই করে)
        // =============================================================
        private void DeleteRequisition(int reqId)
        {
            string msg;
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand("sp_PurchaseRequisition_Delete", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@RequisitionId", SqlDbType.Int).Value = reqId;
                    cmd.Parameters.Add("@UserId", SqlDbType.NVarChar, 50).Value = MyUserId;
                    cmd.Parameters.Add("@RoleId", SqlDbType.Int).Value = Session["RoleId"] == null ? 0 : Convert.ToInt32(Session["RoleId"]);
                    SqlParameter pc = cmd.Parameters.Add("@ResultCode", SqlDbType.Int); pc.Direction = ParameterDirection.Output;
                    SqlParameter pm = cmd.Parameters.Add("@ResultMessage", SqlDbType.NVarChar, 200); pm.Direction = ParameterDirection.Output;
                    cmd.ExecuteNonQuery();
                    msg = Convert.ToString(pm.Value);
                }
            }
            catch (Exception ex)
            {
                ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex));
                return;
            }

            LoadRequisitionList();
            ShowAlert(msg);
        }

        // =============================================================
        //  একই আইটেম অন্য ব্রাঞ্চ/বিভাগের খোলা Requisition-এ আছে কি না: শুধু সতর্কতা, আটকায় না।
        //  (sp_PRItem_OpenRequests না থাকলে/ত্রুটি হলে নিঃশব্দে বাদ যায়, যাতে পেজ কাজ করতে থাকে)
        // =============================================================
        private void WarnIfItemAlreadyRequested(int itemId)
        {
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand("sp_PRItem_OpenRequests", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@ItemId", SqlDbType.Int).Value = itemId;

                    int branchId;
                    cmd.Parameters.Add("@BranchId", SqlDbType.Int).Value =
                        int.TryParse(ddlBranch.SelectedValue, out branchId) ? (object)branchId : DBNull.Value;

                    int reqId;
                    cmd.Parameters.Add("@ExcludeRequisitionId", SqlDbType.Int).Value =
                        int.TryParse(hfRequisitionId.Value, out reqId) && reqId > 0 ? (object)reqId : DBNull.Value;

                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    if (dt.Rows.Count == 0) return;

                    DataRow r = dt.Rows[0];
                    int count = Convert.ToInt32(r["ReqCount"]);
                    if (count == 0) return;

                    string text = "Note: this item is already requested in " + count + " other open requisition(s)"
                        + " (same branch: " + Convert.ToInt32(r["SameBranchCount"])
                        + ", other branches: " + Convert.ToInt32(r["OtherBranchCount"])
                        + "), total open qty " + Convert.ToDecimal(r["TotalQty"]).ToString("N2")
                        + (Convert.ToString(r["BranchList"]).Length > 0 ? " - " + Convert.ToString(r["BranchList"]) : "")
                        + ". You can still add it. See the Requisition Demand page for details.";
                    ShowAlert(text);
                }
            }
            catch (Exception)
            {
                // সতর্কতা ঐচ্ছিক; ব্যর্থ হলে Requisition এন্ট্রি আটকাবে না
            }
        }
    }
}
