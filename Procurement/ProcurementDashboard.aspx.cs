using Nexa_ERP.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.Procurement
{
    /// <summary>
    /// Procurement মডিউলের ড্যাশবোর্ড (HRM &amp; Payroll ড্যাশবোর্ডের মতো)।
    /// ডাটা আসে NexaDBs থেকে: PurchaseRequisitionMaster, PurchaseConsolidation, vw_PoSummary,
    /// vw_PR_PoWorklist, GoodsReceiveMaster/Details, Supplier।
    /// প্রতিটি অংশ আলাদা try/catch-এ — কোনো কোয়েরি ভাঙলে বাকি ড্যাশবোর্ড ঠিকই দেখাবে, উপরে warning আসবে।
    /// </summary>
    public partial class ProcurementDashboard : System.Web.UI.Page
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        // ---- aspx এর <script> এ বসানো JSON (HRM ড্যাশবোর্ডের AttLabels/AttData এর মতো) ----
        public string MonLabels = "[]";
        public string ActReqData = "[]";
        public string ActPoData = "[]";
        public string ActGrnData = "[]";
        public string PoValData = "[]";

        public string ReqStLabels = "[]";
        public string ReqStData = "[]";
        public string ReqStColors = "[]";

        public string PoStLabels = "[]";
        public string PoStData = "[]";
        public string PoStColors = "[]";

        public string SupLabels = "[]";
        public string SupData = "[]";

        // ---- বর্তমান ফিল্টারের তারিখ ----
        private DateTime _from;
        private DateTime _to;
        private DateTime _m0;   // ৬ মাসের ট্রেন্ডের শুরু (৫ মাস আগের ১ তারিখ)

        private readonly List<string> _warn = new List<string>();
        private readonly JavaScriptSerializer _js = new JavaScriptSerializer();

        // =============================================================
        //  Page Load
        // =============================================================
        protected void Page_Load(object sender, EventArgs e)
        {
            // লগইন ছাড়া সরাসরি URL এ ঢুকলে লগইনে পাঠানো (Deahboard.aspx এর মতোই)
            if (Session["User_ID"] == null && Session["UserId"] == null)
            {
                Response.Redirect("~/Default.aspx");
                return;
            }

            LoadAll();
        }

        // Refresh বাটন: পোস্টব্যাক হলেই Page_Load এ ডাটা নতুন করে লোড হয়, তাই এখানে আলাদা কাজ নেই
        protected void btnRefresh_Click(object sender, EventArgs e) { }

        private void LoadAll()
        {
            DateTime today = DateTime.Today;
            string periodText;
            switch (ddlPeriod.SelectedValue)
            {
                case "30": _from = today.AddDays(-29); periodText = "Last 30 Days"; break;
                case "90": _from = today.AddDays(-89); periodText = "Last 3 Months"; break;
                case "Y": _from = new DateTime(today.Year, 1, 1); periodText = "This Year"; break;
                case "A": _from = new DateTime(2000, 1, 1); periodText = "All Time"; break;
                default: _from = new DateTime(today.Year, today.Month, 1); periodText = "This Month"; break;
            }
            _to = today;
            _m0 = new DateTime(today.Year, today.Month, 1).AddMonths(-5);

            lblToday.Text = today.ToString("dd MMM yyyy", Inv);
            lblPeriod.Text = periodText;
            lblUpdated.Text = DateTime.Now.ToString("hh:mm tt", Inv);

            Safe("Requisition KPI", LoadRequisitionKpi);
            Safe("Purchase Order KPI", LoadPoKpi);
            Safe("Goods Receive KPI", LoadGrnKpi);
            Safe("Supplier KPI", LoadSupplierKpi);
            Safe("Requisition Status chart", LoadReqStatusChart);
            Safe("PO Status chart", LoadPoStatusChart);
            Safe("Monthly trend", LoadMonthlyTrend);
            Safe("Top Suppliers", LoadTopSuppliers);
            Safe("Recent PO list", LoadRecentPo);
            Safe("Awaiting PO list", LoadAwaitPo);
            Safe("Pending Approval list", LoadPending);
            Safe("Overdue list", LoadOverdue);

            if (_warn.Count > 0)
            {
                pnlWarn.Visible = true;
                litWarn.Text = "<b>Some data could not be loaded:</b><br/>" +
                               Server.HtmlEncode(string.Join(" | ", _warn.ToArray()));
            }
        }

        // =============================================================
        //  KPI
        // =============================================================
        private void LoadRequisitionKpi()
        {
            DataRow r = Query(@"
                SELECT
                  (SELECT COUNT(*) FROM dbo.PurchaseRequisitionMaster
                    WHERE RequisitionDate BETWEEN @From AND @To)                         AS Total,
                  (SELECT COUNT(*) FROM dbo.PurchaseRequisitionMaster WHERE StatusId = 2) AS Pending,
                  (SELECT COUNT(*) FROM dbo.vw_PR_PoWorklist WHERE PoStatusText <> 'Completed') AS AwaitPo,
                  (SELECT COUNT(*) FROM dbo.PurchaseConsolidation WHERE StatusId IN (1, 2))    AS GroupOpen").Rows[0];

            lblReqTotal.Text = Num(r["Total"]);
            lblPending.Text = Num(r["Pending"]);
            lblAwaitPo.Text = Num(r["AwaitPo"]);
            lblGroupOpen.Text = Num(r["GroupOpen"]);
        }

        private void LoadPoKpi()
        {
            // StatusId = 1 → Active, 2 → Cancelled (vw_PoSummary এর PoStatusText: Pending/Partial/Completed/Cancelled)
            DataRow r = Query(@"
                SELECT
                  ISNULL(SUM(CASE WHEN StatusId = 1 AND PoDate BETWEEN @From AND @To THEN 1 ELSE 0 END), 0) AS PoCount,
                  ISNULL(SUM(CASE WHEN StatusId = 1 AND PoDate BETWEEN @From AND @To THEN PoAmount * ConvRate ELSE 0 END), 0) AS PoValue,
                  ISNULL(SUM(CASE WHEN StatusId = 1 AND PoStatusText IN ('Pending','Partial') THEN 1 ELSE 0 END), 0) AS PoOpen,
                  ISNULL(SUM(CASE WHEN StatusId = 1 AND PoStatusText IN ('Pending','Partial') THEN PoAmount * ConvRate ELSE 0 END), 0) AS PoOpenValue,
                  ISNULL(SUM(CASE WHEN StatusId = 1 AND PoStatusText IN ('Pending','Partial')
                                   AND DeliveryDate < CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END), 0) AS PoOverdue
                FROM dbo.vw_PoSummary").Rows[0];

            lblPoCount.Text = Num(r["PoCount"]);
            lblPoValue.Text = Money(r["PoValue"]);
            lblPoOpen.Text = Num(r["PoOpen"]);
            lblPoOpenValue.Text = Money(r["PoOpenValue"]);
            lblOverdue.Text = Num(r["PoOverdue"]);
        }

        private void LoadGrnKpi()
        {
            // Rate = Base Currency Rate (sp_GoodsReceive_Save তে PO Rate * ConvRate রাখা হয়)
            DataRow r = Query(@"
                SELECT COUNT(DISTINCT m.ReceiveId)                          AS GrnCount,
                       ISNULL(SUM(d.ReceiveQty * ISNULL(d.Rate, 0)), 0)     AS GrnValue
                FROM   dbo.GoodsReceiveMaster m
                       LEFT JOIN dbo.GoodsReceiveDetails d ON d.ReceiveId = m.ReceiveId
                WHERE  m.StatusId = 1 AND m.ReceiveDate BETWEEN @From AND @To").Rows[0];

            lblGrnCount.Text = Num(r["GrnCount"]);
            lblGrnValue.Text = Money(r["GrnValue"]);
        }

        private void LoadSupplierKpi()
        {
            DataRow r = Query(@"
                SELECT COUNT(*) AS Active,
                       ISNULL(SUM(CASE WHEN CAST(CreatedDate AS DATE) BETWEEN @From AND @To THEN 1 ELSE 0 END), 0) AS NewSup
                FROM   dbo.Supplier WHERE IsActive = 1").Rows[0];

            lblSupplier.Text = Num(r["Active"]);
            lblSupplierNew.Text = Num(r["NewSup"]);
        }

        // =============================================================
        //  Charts
        // =============================================================
        private void LoadReqStatusChart()
        {
            DataTable dt = Query(@"
                SELECT s.StatusId, s.StatusName, COUNT(m.RequisitionId) AS Cnt
                FROM   dbo.RequisitionStatus s
                       LEFT JOIN dbo.PurchaseRequisitionMaster m
                              ON m.StatusId = s.StatusId AND m.RequisitionDate BETWEEN @From AND @To
                GROUP BY s.StatusId, s.StatusName
                ORDER BY s.StatusId");

            var labels = new List<string>(); var data = new List<int>(); var colors = new List<string>();
            string[] fallback = { "#94a3b8", "#f59e0b", "#22c55e", "#ef4444", "#6366f1", "#14b8a6" };
            int i = 0;
            foreach (DataRow r in dt.Rows)
            {
                string name = Convert.ToString(r["StatusName"]);
                labels.Add(name);
                data.Add(Convert.ToInt32(r["Cnt"]));
                colors.Add(StatusColor(name, fallback[i % fallback.Length]));
                i++;
            }
            ReqStLabels = _js.Serialize(labels);
            ReqStData = _js.Serialize(data);
            ReqStColors = _js.Serialize(colors);
        }

        private void LoadPoStatusChart()
        {
            DataTable dt = Query(@"
                SELECT PoStatusText, COUNT(*) AS Cnt
                FROM   dbo.vw_PoSummary
                WHERE  PoDate BETWEEN @From AND @To
                GROUP BY PoStatusText");

            // সবসময় এই ক্রমে দেখাবে
            string[] order = { "Pending", "Partial", "Completed", "Cancelled" };
            string[] colorOf = { "#f59e0b", "#3b82f6", "#22c55e", "#ef4444" };
            var labels = new List<string>(); var data = new List<int>(); var colors = new List<string>();
            for (int i = 0; i < order.Length; i++)
            {
                int c = 0;
                foreach (DataRow r in dt.Rows)
                    if (string.Equals(Convert.ToString(r["PoStatusText"]), order[i], StringComparison.OrdinalIgnoreCase))
                        c = Convert.ToInt32(r["Cnt"]);
                labels.Add(order[i]); data.Add(c); colors.Add(colorOf[i]);
            }
            PoStLabels = _js.Serialize(labels);
            PoStData = _js.Serialize(data);
            PoStColors = _js.Serialize(colors);
        }

        private void LoadMonthlyTrend()
        {
            var labels = new List<string>(); var keys = new List<int>();
            for (int i = 0; i < 6; i++)
            {
                DateTime m = _m0.AddMonths(i);
                labels.Add(m.ToString("MMM yy", Inv));
                keys.Add(m.Year * 100 + m.Month);
            }

            var req = new Dictionary<int, int>();
            var po = new Dictionary<int, int>();
            var poVal = new Dictionary<int, double>();
            var grn = new Dictionary<int, int>();

            foreach (DataRow r in Query(@"
                SELECT YEAR(RequisitionDate) AS Y, MONTH(RequisitionDate) AS M, COUNT(*) AS C
                FROM   dbo.PurchaseRequisitionMaster WHERE RequisitionDate >= @M0
                GROUP BY YEAR(RequisitionDate), MONTH(RequisitionDate)").Rows)
                req[Convert.ToInt32(r["Y"]) * 100 + Convert.ToInt32(r["M"])] = Convert.ToInt32(r["C"]);

            foreach (DataRow r in Query(@"
                SELECT YEAR(PoDate) AS Y, MONTH(PoDate) AS M, COUNT(*) AS C, ISNULL(SUM(PoAmount * ConvRate), 0) AS V
                FROM   dbo.vw_PoSummary WHERE StatusId = 1 AND PoDate >= @M0
                GROUP BY YEAR(PoDate), MONTH(PoDate)").Rows)
            {
                int k = Convert.ToInt32(r["Y"]) * 100 + Convert.ToInt32(r["M"]);
                po[k] = Convert.ToInt32(r["C"]);
                poVal[k] = Math.Round(Convert.ToDouble(r["V"]), 2);
            }

            foreach (DataRow r in Query(@"
                SELECT YEAR(ReceiveDate) AS Y, MONTH(ReceiveDate) AS M, COUNT(*) AS C
                FROM   dbo.GoodsReceiveMaster WHERE StatusId = 1 AND ReceiveDate >= @M0
                GROUP BY YEAR(ReceiveDate), MONTH(ReceiveDate)").Rows)
                grn[Convert.ToInt32(r["Y"]) * 100 + Convert.ToInt32(r["M"])] = Convert.ToInt32(r["C"]);

            var a = new List<int>(); var b = new List<int>(); var c2 = new List<int>(); var v = new List<double>();
            foreach (int k in keys)
            {
                int x; double d;
                a.Add(req.TryGetValue(k, out x) ? x : 0);
                b.Add(po.TryGetValue(k, out x) ? x : 0);
                c2.Add(grn.TryGetValue(k, out x) ? x : 0);
                v.Add(poVal.TryGetValue(k, out d) ? d : 0);
            }

            MonLabels = _js.Serialize(labels);
            ActReqData = _js.Serialize(a);
            ActPoData = _js.Serialize(b);
            ActGrnData = _js.Serialize(c2);
            PoValData = _js.Serialize(v);
        }

        private void LoadTopSuppliers()
        {
            DataTable dt = Query(@"
                SELECT TOP 5 ISNULL(SupplierName, 'Unknown') AS Nm,
                       SUM(PoAmount * ConvRate)              AS Val
                FROM   dbo.vw_PoSummary
                WHERE  StatusId = 1 AND PoDate BETWEEN @From AND @To
                GROUP BY SupplierName
                ORDER BY SUM(PoAmount * ConvRate) DESC");

            var labels = new List<string>(); var data = new List<double>();
            foreach (DataRow r in dt.Rows)
            {
                labels.Add(Convert.ToString(r["Nm"]));
                data.Add(Math.Round(Convert.ToDouble(r["Val"]), 2));
            }
            SupLabels = _js.Serialize(labels);
            SupData = _js.Serialize(data);
        }

        // =============================================================
        //  Lists
        // =============================================================
        private void LoadRecentPo()
        {
            BindList(rptRecentPo, pnlRecentPoEmpty, Query(@"
                SELECT TOP 8 PoId, PoNo, PoDate, DeliveryDate, SupplierName, CurrencyName, PoAmount, PoStatusText,
                       CAST(CASE WHEN StatusId = 2 OR PoQty <= 0 THEN 0
                                 WHEN ReceivedQty >= PoQty THEN 100
                                 ELSE ReceivedQty * 100.0 / PoQty END AS INT) AS RcvPct
                FROM   dbo.vw_PoSummary
                ORDER BY PoDate DESC, PoId DESC"));
        }

        private void LoadAwaitPo()
        {
            // যে Requisition সবচেয়ে বেশি দিন ধরে PO-এর অপেক্ষায় — সেটি আগে
            BindList(rptAwaitPo, pnlAwaitPoEmpty, Query(@"
                SELECT TOP 8 RequisitionNo, BranchName, DepartmentName, PriorityType, TotalItems, EstAmount,
                       DATEDIFF(DAY, ISNULL(ApprovedDate, RequisitionDate), GETDATE()) AS WaitDays
                FROM   dbo.vw_PR_PoWorklist
                WHERE  PoStatusText <> 'Completed'
                ORDER BY ISNULL(ApprovedDate, RequisitionDate) ASC, RequisitionId ASC"));
        }

        private void LoadPending()
        {
            BindList(rptPending, pnlPendingEmpty, Query(@"
                SELECT TOP 8 m.RequisitionNo, m.RequisitionDate, b.BranchName, m.RequisitionBy, m.PriorityType,
                       ISNULL(m.CurrentLevel, 1) AS CurrentLevel,
                       DATEDIFF(DAY, m.RequisitionDate, GETDATE()) AS AgeDays
                FROM   dbo.PurchaseRequisitionMaster m
                       LEFT JOIN dbo.BranchInformation b ON b.BranchID = m.BranchId
                WHERE  m.StatusId = 2
                ORDER BY m.RequisitionDate ASC, m.RequisitionId ASC"));
        }

        private void LoadOverdue()
        {
            BindList(rptOverdue, pnlOverdueEmpty, Query(@"
                SELECT TOP 8 PoNo, SupplierName, DeliveryDate, PoStatusText,
                       DATEDIFF(DAY, DeliveryDate, CAST(GETDATE() AS DATE)) AS LateDays,
                       CAST(CASE WHEN PoQty <= 0 THEN 0
                                 WHEN ReceivedQty >= PoQty THEN 100
                                 ELSE ReceivedQty * 100.0 / PoQty END AS INT) AS RcvPct
                FROM   dbo.vw_PoSummary
                WHERE  StatusId = 1 AND PoStatusText IN ('Pending','Partial')
                  AND  DeliveryDate < CAST(GETDATE() AS DATE)
                ORDER BY DeliveryDate ASC"));
        }

        // =============================================================
        //  Helpers
        // =============================================================
        private static SqlConnection OpenDb()
        {
            // প্রতিবার নতুন object (Procurement এর অন্য পেজগুলোর মতোই)
            return new DatabaseConnectionMerchandising().openConnection();
        }

        /// <summary>SQL চালিয়ে DataTable ফেরত দেয়। @From, @To, @M0 সবসময় পাঠানো হয় (ব্যবহার না হলেও সমস্যা নেই)।</summary>
        private DataTable Query(string sql)
        {
            var dt = new DataTable();
            using (SqlConnection con = OpenDb())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.CommandTimeout = 30;
                cmd.Parameters.Add("@From", SqlDbType.Date).Value = _from.Date;
                cmd.Parameters.Add("@To", SqlDbType.Date).Value = _to.Date;
                cmd.Parameters.Add("@M0", SqlDbType.Date).Value = _m0.Date;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
            }
            return dt;
        }

        private void Safe(string name, Action action)
        {
            try { action(); }
            catch (Exception ex) { _warn.Add(name + ": " + Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
        }

        private static void BindList(Repeater rpt, Panel emptyPanel, DataTable dt)
        {
            bool has = dt != null && dt.Rows.Count > 0;
            rpt.Visible = has;
            emptyPanel.Visible = !has;
            if (has)
            {
                rpt.DataSource = dt;
                rpt.DataBind();
            }
        }

        private static string Num(object v)
        {
            if (v == null || v == DBNull.Value) return "0";
            return Convert.ToInt64(v).ToString("#,##0", Inv);
        }

        // বাংলাদেশি ধরনে সংক্ষেপ: 1.25 Lac / 3.4 Cr
        protected static string Money(object v)
        {
            if (v == null || v == DBNull.Value) return "0";
            decimal d;
            try { d = Convert.ToDecimal(v); } catch { return "0"; }
            decimal a = Math.Abs(d);
            if (a >= 10000000m) return (d / 10000000m).ToString("0.##", Inv) + " Cr";
            if (a >= 100000m) return (d / 100000m).ToString("0.##", Inv) + " Lac";
            return d.ToString("#,##0.##", Inv);
        }

        protected static string Dt(object v)
        {
            if (v == null || v == DBNull.Value) return "-";
            return Convert.ToDateTime(v).ToString("dd MMM yy", Inv);
        }

        protected static string PoBadge(object status)
        {
            switch ((Convert.ToString(status) ?? "").ToLowerInvariant())
            {
                case "completed": return "bg-green-100 text-green-700";
                case "partial": return "bg-blue-100 text-blue-700";
                case "pending": return "bg-amber-100 text-amber-700";
                case "cancelled": return "bg-red-100 text-red-700";
                default: return "bg-slate-100 text-slate-600";
            }
        }

        protected static string PriBadge(object priority)
        {
            string p = (Convert.ToString(priority) ?? "").ToLowerInvariant();
            if (p.Contains("urgent") || p.Contains("high") || p.Contains("emergency")) return "bg-red-100 text-red-700";
            if (p.Contains("medium") || p.Contains("normal")) return "bg-blue-100 text-blue-700";
            return "bg-slate-100 text-slate-600";
        }

        private static string StatusColor(string name, string fallback)
        {
            string n = (name ?? "").ToLowerInvariant();
            if (n.Contains("draft")) return "#94a3b8";
            if (n.Contains("submit") || n.Contains("pending")) return "#f59e0b";
            if (n.Contains("approv")) return "#22c55e";
            if (n.Contains("reject") || n.Contains("cancel")) return "#ef4444";
            return fallback;
        }
    }
}
