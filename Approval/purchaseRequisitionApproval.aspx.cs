using Nexa_ERP.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.Procurement
{
    public partial class purchaseRequisitionApproval : System.Web.UI.Page
    {
        SqlConnection con;
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();

        private const int DraftStatusId = 1;
        private const int SubmittedStatusId = 2;
        private const int ApprovedStatusId = 3;
        private const int RejectedStatusId = 4;

        // Session["RoleId"] না থাকলে User টেবিল থেকে Role আনার কোয়েরি (ঐচ্ছিক)।
        // উদাহরণ:  "SELECT RoleId FROM dbo.UserInformation WHERE UserId = @U"
        // খালি রাখলে শুধু Session["RoleId"] ব্যবহার হবে।
        private const string UserRoleLookupSql = "";

        private const string BtnBase = "flex items-center gap-1.5 rounded text-white px-4 py-1.5 shadow-sm transition duration-200 ease-in-out font-medium text-sm no-underline justify-center ";

        // ⚠ Role/User সবসময় Session থেকে — hidden field ব্রাউজারে বদলানো যায়,
        //   তাই Approve/Reject এর অনুমতি তার ওপর নির্ভর করতে পারে না।
        private int MyRoleId
        {
            get
            {
                int r;
                return (Session["RoleId"] != null && int.TryParse(Session["RoleId"].ToString(), out r)) ? r : 0;
            }
        }

        // শুধু এখন যার পালা (Authorized Person) সে-ই Req. Qty বদলাতে পারবে
        protected bool CanEditQty
        {
            get { return ViewState["CanEditQty"] != null && (bool)ViewState["CanEditQty"]; }
            set { ViewState["CanEditQty"] = value; }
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
            if (IsPostBack) return;

            // Login এর সময় Session["UserId"] ও Session["RoleId"] রাখতে হবে
            if (Session["UserId"] != null) hfUserId.Value = Session["UserId"].ToString();
            if (Session["RoleId"] != null) hfRoleId.Value = Session["RoleId"].ToString();

            // Session এ RoleId না থাকলে (এবং কোয়েরি দেওয়া থাকলে) ডাটাবেস থেকে আনা
            if (MyRoleId == 0 && UserRoleLookupSql.Length > 0 && !string.IsNullOrEmpty(MyUserId))
            {
                int looked = LookupRoleId(MyUserId);
                if (looked > 0) { Session["RoleId"] = looked.ToString(); hfRoleId.Value = looked.ToString(); }
            }

            ShowWhoAmI();

            BindDropDown(ddlSearchBranch,
                "SELECT BranchID, BranchName FROM dbo.BranchInformation ORDER BY BranchName",
                "BranchName", "BranchID", "--Select Branch--");

            // ⚠ Department টেবিলের নাম মিলিয়ে নিন
            BindDropDown(ddlSearchDepartment,
                "SELECT DepartmentId, DepartmentName FROM dbo.Department ORDER BY DepartmentName",
                "DepartmentName", "DepartmentId", "--Select Department--");

            BindDropDown(ddlRequisitionStatus,
                "SELECT StatusId, StatusName FROM dbo.RequisitionStatus ORDER BY StatusId",
                "StatusName", "StatusId", "--All Status--");

            LoadRequisitionList();
        }

        // =============================================================
        //  Badge / Text helpers (aspx থেকে ডাকা হয়)
        // =============================================================
        protected string GetBadgeClass(object statusId)
        {
            switch (Convert.ToInt32(statusId))
            {
                case DraftStatusId: return "bg-gray-200 text-gray-700";
                case SubmittedStatusId: return "bg-amber-100 text-amber-700";
                case ApprovedStatusId: return "bg-green-100 text-green-700";
                case RejectedStatusId: return "bg-red-100 text-red-700";
                default: return "bg-gray-100 text-gray-600";
            }
        }

        protected string GetPendingText(object statusId, object level, object role)
        {
            if (Convert.ToInt32(statusId) != SubmittedStatusId || level == null || level == DBNull.Value)
                return "—";
            return "Level " + level + " – " + role;
        }

        protected string GetApprovalText(object s)
        {
            switch (Convert.ToInt32(s))
            {
                case 1: return "Approved";
                case 2: return "Rejected";
                default: return "Pending";
            }
        }

        protected string GetApprovalBadge(object s)
        {
            switch (Convert.ToInt32(s))
            {
                case 1: return "bg-green-100 text-green-700";
                case 2: return "bg-red-100 text-red-700";
                default: return "bg-amber-100 text-amber-700";
            }
        }

        // =============================================================
        //  List
        // =============================================================
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadRequisitionList();
        }

        private void LoadRequisitionList()
        {
            int branchId, deptId, statusId;
            DateTime fromDate, toDate;

            int? pBranch = int.TryParse(ddlSearchBranch.SelectedValue, out branchId) ? (int?)branchId : null;
            int? pDept = int.TryParse(ddlSearchDepartment.SelectedValue, out deptId) ? (int?)deptId : null;
            int? pStatus = int.TryParse(ddlRequisitionStatus.SelectedValue, out statusId) ? (int?)statusId : null;
            DateTime? pFrom = DateTime.TryParse(txtFromDate.Text, CultureInfo.InvariantCulture, DateTimeStyles.None, out fromDate)
                                ? (DateTime?)fromDate : null;
            DateTime? pTo = DateTime.TryParse(txtToDate.Text, CultureInfo.InvariantCulture, DateTimeStyles.None, out toDate)
                                ? (DateTime?)toDate : null;

            const string sql = @"
                SELECT  m.RequisitionId, m.RequisitionNo, m.RequisitionDate,
                        b.BranchName, dp.DepartmentName, t.RequisitionTypeName,
                        m.PriorityType, m.RequisitionBy, st.StatusName, m.StatusId,
                        (SELECT COUNT(*) FROM dbo.PurchaseRequisitionDetails d
                          WHERE d.RequisitionId = m.RequisitionId) AS TotalItems,
                        CASE WHEN m.StatusId = @Submitted AND @RoleId > 0 AND cur.RoleId = @RoleId
                             THEN 1 ELSE 0 END AS IsMyTurn,
                        cur.LevelNo  AS PendingLevel,
                        cur.RoleName AS PendingRole,
                        (SELECT COUNT(*) FROM dbo.PurchaseRequisitionApproval a
                          WHERE a.RequisitionId = m.RequisitionId AND a.ApprovalStatus = 1) AS ApprovedLevels,
                        (SELECT COUNT(*) FROM dbo.PurchaseRequisitionApproval a
                          WHERE a.RequisitionId = m.RequisitionId) AS TotalLevels
                FROM    dbo.PurchaseRequisitionMaster m
                        LEFT JOIN dbo.BranchInformation b  ON b.BranchID = m.BranchId
                        LEFT JOIN dbo.Department        dp ON dp.DepartmentId = m.DepartmentId
                        LEFT JOIN dbo.RequisitionType   t  ON t.RequisitionTypeId = m.RequisitionTypeId
                        LEFT JOIN dbo.RequisitionStatus st ON st.StatusId = m.StatusId
                        OUTER APPLY (SELECT a.LevelNo, a.RoleId, r.role_name AS RoleName
                                     FROM   dbo.PurchaseRequisitionApproval a
                                            LEFT JOIN dbo.View_Role r ON r.role_id = a.RoleId
                                     WHERE  a.RequisitionId = m.RequisitionId
                                       AND  a.LevelNo = m.CurrentLevel
                                       AND  a.ApprovalStatus = 0) cur
                WHERE   m.StatusId <> @Draft
                  AND   (@View = 'all' OR (m.StatusId = @Submitted AND cur.RoleId = @RoleId))
                  AND   (@BranchId IS NULL OR m.BranchId = @BranchId)
                  AND   (@DeptId   IS NULL OR m.DepartmentId = @DeptId)
                  AND   (@StatusId IS NULL OR m.StatusId = @StatusId)
                  AND   (@ReqNo = '' OR m.RequisitionNo LIKE '%' + @ReqNo + '%')
                  AND   (@FromDate IS NULL OR m.RequisitionDate >= @FromDate)
                  AND   (@ToDate   IS NULL OR m.RequisitionDate <= @ToDate)
                ORDER BY m.RequisitionId DESC";

            try
            {
                con = conn.openConnection();

                // Submitted অথচ Approval Chain নেই (যেমন আগের Requisition) তাদের chain তৈরি
                try
                {
                    using (SqlCommand init = new SqlCommand("dbo.sp_PRApproval_Init", con))
                    {
                        init.CommandType = CommandType.StoredProcedure;
                        init.ExecuteNonQuery();
                    }
                }
                catch (SqlException ex)
                {
                    // Init ব্যর্থ হলেও লিস্ট দেখাবে; শুধু সতর্কবার্তা দিবে
                    if (ex.Number != 2812 && ex.Number != 208)
                        ShowAlert("Approval chain initialisation failed: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
                }

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@Draft", SqlDbType.Int).Value = DraftStatusId;
                    cmd.Parameters.Add("@Submitted", SqlDbType.Int).Value = SubmittedStatusId;
                    cmd.Parameters.Add("@View", SqlDbType.VarChar, 10).Value = ddlView.SelectedValue;
                    cmd.Parameters.Add("@RoleId", SqlDbType.Int).Value = MyRoleId;
                    cmd.Parameters.Add("@BranchId", SqlDbType.Int).Value = (object)pBranch ?? DBNull.Value;
                    cmd.Parameters.Add("@DeptId", SqlDbType.Int).Value = (object)pDept ?? DBNull.Value;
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
            catch (SqlException ex) { if (ex.Number != 208) ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }
        }

        protected void ListView1_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            if (e.CommandName != "ViewReq") return;
            LoadDetail(Convert.ToInt32(e.CommandArgument));
        }

        // =============================================================
        //  Detail
        // =============================================================
        private void LoadDetail(int reqId)
        {
            DataTable master = new DataTable();
            DataTable items = new DataTable();
            DataTable chain = new DataTable();

            try
            {
                con = conn.openConnection();

                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT m.RequisitionNo, m.RequisitionDate, m.PurchaseType, m.PriorityType,
                             m.RequisitionBy, m.Remarks, m.StatusId, m.CurrentLevel,
                             b.BranchName, dp.DepartmentName, t.RequisitionTypeName, s.StoreName, st.StatusName,
                             m.ApprovedBy, m.ApprovedDate, m.ApprovalRemarks
                      FROM   dbo.PurchaseRequisitionMaster m
                             LEFT JOIN dbo.BranchInformation b  ON b.BranchID = m.BranchId
                             LEFT JOIN dbo.Department        dp ON dp.DepartmentId = m.DepartmentId
                             LEFT JOIN dbo.RequisitionType   t  ON t.RequisitionTypeId = m.RequisitionTypeId
                             LEFT JOIN dbo.CrateStore        s  ON s.StoreId = m.ReceivingStoreId
                             LEFT JOIN dbo.RequisitionStatus st ON st.StatusId = m.StatusId
                      WHERE  m.RequisitionId = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = reqId;
                    new SqlDataAdapter(cmd).Fill(master);
                }

                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT d.ItemId, i.ItemName, d.ReqQty, ISNULL(d.ApprovedQty, d.ReqQty) AS ApprQty, d.StockQty, u.UnitName, d.Rate,
                             (ISNULL(d.ReqQty,0) * ISNULL(d.Rate,0)) AS Amount,
                             c.CurrencyCode + ' - ' + c.CurrencyName AS CurrencyText,
                             d.Origin, d.ItemSpecification, d.Remarks
                      FROM   dbo.PurchaseRequisitionDetails d
                             INNER JOIN dbo.ItemName i ON i.ItemId = d.ItemId
                             LEFT JOIN  dbo.ItemUnit u ON u.UnitId = i.UnitId
                             LEFT JOIN  dbo.Currency c ON c.CurrencyId = d.CurrencyId
                      WHERE  d.RequisitionId = @Id
                      ORDER BY d.ItemId", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = reqId;
                    new SqlDataAdapter(cmd).Fill(items);
                }

                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT a.LevelNo, a.RoleId, r.role_name AS RoleName, a.ApprovalStatus, a.ActionBy, a.ActionDate, a.Remarks
                      FROM   dbo.PurchaseRequisitionApproval a
                             LEFT JOIN dbo.View_Role r ON r.role_id = a.RoleId
                      WHERE  a.RequisitionId = @Id
                      ORDER BY a.LevelNo", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = reqId;
                    new SqlDataAdapter(cmd).Fill(chain);
                }
            }
            catch (Exception ex)
            {
                CloseConnection();
                ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex));
                return;
            }
            finally { CloseConnection(); }

            if (master.Rows.Count == 0)
            {
                ShowAlert("Requisition not found.");
                LoadRequisitionList();
                return;
            }

            DataRow m = master.Rows[0];
            int statusId = Convert.ToInt32(m["StatusId"]);
            int currentLevel = m["CurrentLevel"] == DBNull.Value ? 0 : Convert.ToInt32(m["CurrentLevel"]);

            lblReqNo.Text = m["RequisitionNo"].ToString();
            lblReqDate.Text = Convert.ToDateTime(m["RequisitionDate"]).ToString("dd-MMM-yyyy");
            lblStatus.Text = m["StatusName"].ToString();
            lblBranch.Text = m["BranchName"].ToString();
            lblDepartment.Text = m["DepartmentName"].ToString();
            lblReqType.Text = m["RequisitionTypeName"].ToString();
            lblStore.Text = m["StoreName"].ToString();
            lblPurchaseType.Text = m["PurchaseType"].ToString();
            lblPriority.Text = m["PriorityType"].ToString();
            lblReqBy.Text = m["RequisitionBy"].ToString();
            lblMasterRemarks.Text = m["Remarks"].ToString();

            // ---- এখন কার পালা? ----
            bool myTurn = false;
            string waitingFor = null;

            if (statusId == SubmittedStatusId)
            {
                foreach (DataRow r in chain.Rows)
                {
                    if (Convert.ToInt32(r["ApprovalStatus"]) == 0 && Convert.ToInt32(r["LevelNo"]) == currentLevel)
                    {
                        waitingFor = "Level " + r["LevelNo"] + " – " + r["RoleName"];
                        myTurn = Convert.ToInt32(r["RoleId"]) == MyRoleId;
                        break;
                    }
                }
            }

            CanEditQty = myTurn;   // ListView2 bind এর আগে ঠিক করা

            ListView2.DataSource = items;
            ListView2.DataBind();
            ListView3.DataSource = chain;
            ListView3.DataBind();

            hfRequisitionId.Value = reqId.ToString();
            lblFormTitle.Text = "Requisition Approval (" + lblReqNo.Text + ")";
            txtApprovalRemarks.Text = string.Empty;

            // Submitted হলে বাটন সবসময় দেখাবে; আপনার পালা না হলে নিষ্ক্রিয় (ধূসর) থাকবে
            bool submitted = statusId == SubmittedStatusId;
            pnlActions.Visible = submitted;
            pnlRemarks.Visible = submitted;
            txtApprovalRemarks.Enabled = myTurn;

            btnApprove.Enabled = myTurn;
            btnReject.Enabled = myTurn;
            btnApprove.CssClass = BtnBase + (myTurn ? "bg-[#16A34A] hover:bg-[#15803D] cursor-pointer" : "bg-[#16A34A] opacity-40 cursor-not-allowed");
            btnReject.CssClass = BtnBase + (myTurn ? "bg-[#DC2626] hover:bg-[#B91C1C] cursor-pointer" : "bg-[#DC2626] opacity-40 cursor-not-allowed");

            pnlDecision.Visible = true;
            const string boxBase = "mb-2 rounded border px-3 py-2 text-sm ";

            if (submitted)
            {
                if (chain.Rows.Count == 0)
                {
                    lblDecision.Text = "No approval layer is configured for this requisition's department. Please configure it from Approval Layer Setup.";
                    pnlDecision.CssClass = boxBase + "bg-red-50 border-red-300 text-red-800";
                }
                else if (MyRoleId == 0)
                {
                    lblDecision.Text = "Your Role could not be determined (Session[\"RoleId\"] is empty), so you cannot approve. Please log in again or contact the administrator.";
                    pnlDecision.CssClass = boxBase + "bg-red-50 border-red-300 text-red-800";
                }
                else if (myTurn)
                {
                    lblDecision.Text = "Your approval is required (" + waitingFor + "). You may set the Approved Qty above (Req. Qty stays unchanged; saved when you press Approve). Use the Approve or Reject button below.";
                    pnlDecision.CssClass = boxBase + "bg-green-50 border-green-300 text-green-800";
                }
                else
                {
                    lblDecision.Text = "Waiting for " + (waitingFor ?? "approval") + ". You cannot act on this requisition now (approve / reject buttons are disabled).";
                    pnlDecision.CssClass = boxBase + "bg-amber-50 border-amber-300 text-amber-800";
                }
            }
            else if (statusId == ApprovedStatusId || statusId == RejectedStatusId)
            {
                string by = m["ApprovedBy"] == DBNull.Value ? "" : m["ApprovedBy"].ToString();
                string on = m["ApprovedDate"] == DBNull.Value ? "" : Convert.ToDateTime(m["ApprovedDate"]).ToString("dd-MMM-yyyy hh:mm tt");
                lblDecision.Text = (statusId == ApprovedStatusId ? "Fully approved" : "Rejected")
                                   + (by != "" ? " by " + by : "") + (on != "" ? " on " + on : "") + ".";
                pnlDecision.CssClass = boxBase + (statusId == ApprovedStatusId
                                        ? "bg-green-50 border-green-300 text-green-800"
                                        : "bg-red-50 border-red-300 text-red-800");
            }
            else
            {
                lblDecision.Text = "This requisition is still in Draft.";
                pnlDecision.CssClass = boxBase + "bg-gray-50 border-gray-300 text-gray-700";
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
        //  Approve / Reject  (Level অনুযায়ী, stored procedure এ)
        // =============================================================
        protected void btnApprove_Click(object sender, EventArgs e)
        {
            Decide(1);
        }

        protected void btnReject_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtApprovalRemarks.Text))
            {
                ShowAlert("Please write the reason in Approval Remarks to reject.");
                return;
            }
            Decide(2);
        }

        private void Decide(int action)
        {
            int reqId;
            if (!int.TryParse(hfRequisitionId.Value, out reqId))
            {
                ShowAlert("No requisition selected.");
                return;
            }

            int code = -1;
            string message = "";
            string remarks = txtApprovalRemarks.Text.Trim();
            var undo = new List<KeyValuePair<int, decimal?>>();   // Approve ব্যর্থ হলে আগের Qty ফেরানোর জন্য

            if (action == 1)
            {
                // সার্ভারেও যাচাই: এখন সত্যিই কি আপনার পালা?
                if (!IsMyTurnNow(reqId))
                {
                    ShowAlert("It is not your turn to approve this requisition.");
                    LoadDetail(reqId);
                    return;
                }

                string summary;
                string qtyError = ApplyQtyChanges(reqId, undo, out summary);
                if (qtyError != null) { ShowAlert(qtyError); return; }

                if (summary.Length > 0)
                {
                    remarks = (remarks.Length > 0 ? remarks + " " : "") + "[Approved Qty changed: " + summary + "]";
                    if (remarks.Length > 500) remarks = remarks.Substring(0, 500);
                }
            }

            bool failed = false;
            string failMessage = "";

            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("dbo.sp_PRApproval_Action", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@RequisitionId", SqlDbType.Int).Value = reqId;
                    cmd.Parameters.Add("@UserId", SqlDbType.NVarChar, 50).Value = MyUserId;
                    cmd.Parameters.Add("@RoleId", SqlDbType.Int).Value = MyRoleId;
                    cmd.Parameters.Add("@Action", SqlDbType.Int).Value = action;
                    cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, 500).Value = remarks;

                    var pCode = new SqlParameter("@ResultCode", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    var pMsg = new SqlParameter("@ResultMessage", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(pCode);
                    cmd.Parameters.Add(pMsg);

                    cmd.ExecuteNonQuery();

                    code = Convert.ToInt32(pCode.Value);
                    message = Convert.ToString(pMsg.Value);
                }
            }
            catch (Exception ex) { failed = true; failMessage = Nexa_ERP.Security.ErrorHelper.Safe(ex); }
            finally { CloseConnection(); }

            if (failed)
            {
                RestoreQty(reqId, undo);
                ShowAlert(failMessage);
                return;
            }

            if (code != 0)
            {
                RestoreQty(reqId, undo);
                ShowAlert(message);
                LoadDetail(reqId);     // সর্বশেষ অবস্থা আবার দেখাবে
                return;
            }

            hfRequisitionId.Value = string.Empty;
            pnlDetail.Visible = false;
            pnlList.Visible = true;
            LoadRequisitionList();

            ShowAlert(message);
        }

        // =============================================================
        //  Req. Qty পরিবর্তন (শুধু Authorized Person, Approve এর সময়)
        // =============================================================

        // এই মুহূর্তে Submitted, বর্তমান Level Pending এবং সেই Level এর Role = আমার Role কিনা
        private bool IsMyTurnNow(int reqId)
        {
            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT COUNT(*)
                      FROM   dbo.PurchaseRequisitionMaster m
                             INNER JOIN dbo.PurchaseRequisitionApproval a
                                     ON a.RequisitionId = m.RequisitionId
                                    AND a.LevelNo = m.CurrentLevel
                                    AND a.ApprovalStatus = 0
                      WHERE  m.RequisitionId = @Id AND m.StatusId = @Submitted AND a.RoleId = @R", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = reqId;
                    cmd.Parameters.Add("@Submitted", SqlDbType.Int).Value = SubmittedStatusId;
                    cmd.Parameters.Add("@R", SqlDbType.Int).Value = MyRoleId;
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); return false; }
            finally { CloseConnection(); }
        }

        // গ্রিডের Approved Qty পড়ে যাচাই করে, বদলানো সারির ApprovedQty আপডেট করে।
        // Req. Qty (ReqQty) কখনো বদলায় না। ভুল হলে মেসেজ ফেরত দেয় (null = ঠিক আছে)।
        // undo তে আগের ApprovedQty (null হতে পারে) জমা থাকে।
        private string ApplyQtyChanges(int reqId, List<KeyValuePair<int, decimal?>> undo, out string summary)
        {
            summary = "";
            var newQty = new Dictionary<int, decimal>();

            foreach (ListViewDataItem it in ListView2.Items)
            {
                TextBox t = it.FindControl("txtApprQty") as TextBox;
                HiddenField h = it.FindControl("hfItemId") as HiddenField;
                if (t == null || h == null || !t.Visible) continue;

                int itemId; decimal q;
                if (!int.TryParse(h.Value, out itemId)) continue;
                if (!decimal.TryParse(t.Text.Trim(), out q) || q <= 0)
                    return "Approved Qty must be a number greater than 0.";

                newQty[itemId] = q;
            }

            if (newQty.Count == 0) return null;

            try
            {
                con = conn.openConnection();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    DataTable cur = new DataTable();
                    using (SqlCommand cmd = new SqlCommand(
                        @"SELECT d.ItemId, i.ItemName, d.ReqQty, d.ApprovedQty
                          FROM   dbo.PurchaseRequisitionDetails d
                                 INNER JOIN dbo.ItemName i ON i.ItemId = d.ItemId
                          WHERE  d.RequisitionId = @Id", con, tx))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = reqId;
                        new SqlDataAdapter(cmd).Fill(cur);
                    }

                    foreach (DataRow r in cur.Rows)
                    {
                        int itemId = Convert.ToInt32(r["ItemId"]);
                        decimal reqQ = r["ReqQty"] == DBNull.Value ? 0m : Convert.ToDecimal(r["ReqQty"]);
                        decimal? oldAppr = r["ApprovedQty"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(r["ApprovedQty"]);
                        decimal oldEffective = oldAppr ?? reqQ;

                        decimal q;
                        if (!newQty.TryGetValue(itemId, out q) || q == oldEffective) continue;

                        using (SqlCommand up = new SqlCommand(
                            "UPDATE dbo.PurchaseRequisitionDetails SET ApprovedQty = @Q WHERE RequisitionId = @Id AND ItemId = @Item", con, tx))
                        {
                            up.Parameters.Add("@Q", SqlDbType.Decimal).Value = q;
                            up.Parameters.Add("@Id", SqlDbType.Int).Value = reqId;
                            up.Parameters.Add("@Item", SqlDbType.Int).Value = itemId;
                            up.ExecuteNonQuery();
                        }

                        undo.Add(new KeyValuePair<int, decimal?>(itemId, oldAppr));
                        summary += (summary.Length > 0 ? "; " : "") + r["ItemName"] + " (Req " + reqQ.ToString("0.####") + ") "
                                   + oldEffective.ToString("0.####") + "→" + q.ToString("0.####");
                    }

                    tx.Commit();
                }
            }
            catch (Exception ex) { undo.Clear(); summary = ""; return Nexa_ERP.Security.ErrorHelper.Safe(ex); }
            finally { CloseConnection(); }

            return null;
        }

        // Approve ব্যর্থ হলে ApprovedQty আগের মানে ফেরানো
        private void RestoreQty(int reqId, List<KeyValuePair<int, decimal?>> undo)
        {
            if (undo == null || undo.Count == 0) return;
            try
            {
                con = conn.openConnection();
                foreach (var kv in undo)
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE dbo.PurchaseRequisitionDetails SET ApprovedQty = @Q WHERE RequisitionId = @Id AND ItemId = @Item", con))
                    {
                        cmd.Parameters.Add("@Q", SqlDbType.Decimal).Value = (object)kv.Value ?? DBNull.Value;
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = reqId;
                        cmd.Parameters.Add("@Item", SqlDbType.Int).Value = kv.Key;
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) { ShowAlert("Could not restore the previous quantity: " + Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }
        }

        // =============================================================
        //  Helpers
        // =============================================================
        private int LookupRoleId(string userId)
        {
            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand(UserRoleLookupSql, con))
                {
                    cmd.Parameters.Add("@U", SqlDbType.NVarChar, 50).Value = userId;
                    object o = cmd.ExecuteScalar();
                    int r;
                    return (o != null && o != DBNull.Value && int.TryParse(o.ToString(), out r)) ? r : 0;
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); return 0; }
            finally { CloseConnection(); }
        }

        // উপরের বারে "কে লগইন করেছে, কোন Role" দেখায়; Role না পেলে লাল সতর্কতা
        private void ShowWhoAmI()
        {
            string user = string.IsNullOrEmpty(hfUserId.Value) ? "(unknown user)" : hfUserId.Value;

            if (MyRoleId == 0)
            {
                lblWho.Text = "User: " + user + " — Role not found. Session[\"RoleId\"] is empty, so you will not see any requisition waiting for your approval.";
                pnlWho.CssClass = "flex items-center gap-2 rounded border px-3 py-2 text-sm bg-red-50 border-red-300 text-red-800";
                return;
            }

            string roleName = "";
            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand("SELECT role_name FROM dbo.View_Role WHERE role_id = @R", con))
                {
                    cmd.Parameters.Add("@R", SqlDbType.Int).Value = MyRoleId;
                    object o = cmd.ExecuteScalar();
                    if (o != null && o != DBNull.Value) roleName = o.ToString();
                }
            }
            catch (SqlException) { /* View_Role না থাকলে শুধু Id দেখাবে */ }
            finally { CloseConnection(); }

            lblWho.Text = "User: " + user + " | Role: " + (roleName != "" ? roleName : "Id " + MyRoleId);
        }

        private void BindDropDown(DropDownList ddl, string sql,
                                  string textField, string valueField, string placeholder)
        {
            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    ddl.DataSource = dt;
                    ddl.DataTextField = textField;
                    ddl.DataValueField = valueField;
                    ddl.DataBind();
                }
            }
            catch (Exception ex) { ddl.Items.Clear(); ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }

            ddl.Items.Insert(0, new ListItem(placeholder, ""));
        }

        private void CloseConnection()
        {
            if (con != null && con.State == ConnectionState.Open) con.Close();
        }

        private void ShowAlert(string message)
        {
            string safe = (message ?? string.Empty)
                                 .Replace("\\", "\\\\").Replace("'", "\\'")
                                 .Replace("\r", " ").Replace("\n", " ");
            ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(),
                "alert('" + safe + "');", true);
        }
    }
}
