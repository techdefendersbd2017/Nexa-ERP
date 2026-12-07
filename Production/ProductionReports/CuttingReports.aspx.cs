using Nexa_ERP.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.Production.Cutting.Reports
{
    /// <summary>
    /// Production > Cutting > Reports (ফিল্টার পেজ)
    ///
    /// * Report এর নাম আসে ডাটাবেসের Report_Information টেবিল থেকে (ReportsEntry পেজে যা এন্ট্রি দেন)।
    /// * "View report" চাপলে ওই Report এর Default Design URL (Report_Design / vw_Report_DefaultDesign)
    ///   নতুন ট্যাবে খোলে, সঙ্গে ফিল্টারগুলো Query String এ যায়।
    ///   তাই প্রতিটি রিপোর্ট আলাদা পেজ হিসেবে চলে।
    /// * Buyer -> Style -> PO -> Color ড্রপডাউন একটার উপর আরেকটা নির্ভরশীল।
    ///
    /// কোন Form এর রিপোর্ট দেখাবে:
    ///   Form_Name এ "Cutting" ও "Report" দুটোই আছে এমন প্রথম Form ধরা হয় (যেমন "Cutting Reports")।
    ///   অন্য নাম দিলে লিংকে Form_ID দিন: CuttingReports.aspx?form=123
    /// </summary>
    public partial class CuttingReports : System.Web.UI.Page
    {
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();   // Buyer / Style / PO / Floor (NexaDBs)
        Database_Connection master = new Database_Connection();                          // Report / Design (NexaMaster)
        static readonly CultureInfo INV = CultureInfo.InvariantCulture;

        // ================= Page Load =================
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            LoadReportTypes();
            LoadBranches();
            LoadBuyers();
            LoadFloors();
            ResetDefaults();
        }

        // ================= Report নাম: ডাটাবেস থেকে =================
        long ReportFormId()
        {
            long id;
            string cfg = Request.QueryString["form"];   // ঐচ্ছিক: CuttingReports.aspx?form=123
            if (long.TryParse(cfg, out id) && id > 0) return id;

            object o = ScalarMaster(
                "SELECT TOP 1 Form_ID FROM Form_Information WHERE Form_Name LIKE '%Cutting%' AND Form_Name LIKE '%Report%' ORDER BY Form_ID");
            return o == null || o == DBNull.Value ? 0 : Convert.ToInt64(o);
        }

        void LoadReportTypes()
        {
            ddRType.Items.Clear();
            ddRType.Items.Add(new ListItem("-- Select report --", ""));
            try
            {
                long formId = ReportFormId();
                if (formId == 0)
                {
                    Toast("Cutting Report এর Form পাওয়া যায়নি। FormEntry তে 'Cutting Reports' নামে Form খুলুন, অথবা লিংকে ?form=ফর্ম_আইডি দিন।");
                    return;
                }
                // শুধু সেই Report যার একটি Active Default Design আছে (Report_Design.Is_Default = 1)।
                // একটি Report এর অনেক Design থাকতে পারে, কিন্তু যেটি Default সেটাই View হবে।
                DataTable dt = QueryMaster(
                    "SELECT r.Report_ID, r.Report_Name " +
                    "FROM Report_Information r " +
                    "WHERE r.Form_ID=@F AND r.is_active=1 " +
                    "AND EXISTS (SELECT 1 FROM vw_Report_DefaultDesign v WHERE v.Report_ID = r.Report_ID) " +
                    "ORDER BY r.SortingNo, r.Report_Name",
                    new SqlParameter("@F", formId));
                foreach (DataRow r in dt.Rows)
                    ddRType.Items.Add(new ListItem(Convert.ToString(r["Report_Name"]).Trim(), Convert.ToString(r["Report_ID"])));
                if (dt.Rows.Count == 0)
                    Toast("এই Form এ Default Design সহ কোনো Report নেই। ReportsEntry পেজে Report এর Design যোগ করে Default করুন।");
            }
            catch (Exception ex) { Toast("Report list load failed: " + ex.Message); }
        }

        void LoadBranches()
        {
            ddBranch.Items.Clear();
            try
            {
                // conn (DatabaseConnectionMerchandising) থেকে Branch
                DataTable dt = Query("SELECT BranchID, BranchName FROM dbo.BranchInformation ORDER BY BranchID");
                foreach (DataRow r in dt.Rows)
                    ddBranch.Items.Add(new ListItem(Convert.ToString(r["BranchName"]), Convert.ToString(r["BranchID"])));
            }
            catch (Exception ex) { Toast("Branch list load failed: " + ex.Message); }
        }

        void LoadBuyers()
        {
            ddBuyer.Items.Clear();
            ddBuyer.Items.Add(new ListItem("-- All buyers --", ""));
            try
            {
                DataTable dt = Query("SELECT BuyerID, BuyerName FROM dbo.Buyer WHERE IsActive = 1 ORDER BY BuyerName");
                foreach (DataRow r in dt.Rows)
                    ddBuyer.Items.Add(new ListItem(Convert.ToString(r["BuyerName"]), Convert.ToString(r["BuyerID"])));
            }
            catch (Exception ex) { Toast("Buyer list load failed: " + ex.Message); }
        }

        void LoadFloors()
        {
            ddFloor.Items.Clear();
            ddFloor.Items.Add(new ListItem("-- All floors --", ""));
            try
            {
                DataTable dt = Query("SELECT FloorId, FloorName FROM dbo.Floor ORDER BY FloorName");
                foreach (DataRow r in dt.Rows)
                    ddFloor.Items.Add(new ListItem(Convert.ToString(r["FloorName"]), Convert.ToString(r["FloorId"])));
            }
            catch (Exception ex) { Toast("Floor list load failed: " + ex.Message); }
        }

        void ResetDefaults()
        {
            if (ddRType.Items.Count > 0) ddRType.SelectedIndex = 0;
            if (ddBranch.Items.Count > 0) ddBranch.SelectedIndex = 0;
            if (ddBuyer.Items.Count > 0) ddBuyer.SelectedIndex = 0;
            if (ddFloor.Items.Count > 0) ddFloor.SelectedIndex = 0;
            LoadStyles();   // Buyer না ধরলে সব Style
            LoadPos();      // Style/Buyer না ধরলে সব PO
            LoadColors();   // PO না ধরলে ফাঁকা

            // ডিফল্ট: চলতি মাসের ১ তারিখ থেকে আজ পর্যন্ত
            DateTime today = DateTime.Today;
            txtFromDate.Text = new DateTime(today.Year, today.Month, 1).ToString("yyyy-MM-dd", INV);
            txtTillDate.Text = today.ToString("yyyy-MM-dd", INV);
        }

        // ================= Dependent ড্রপডাউন: Buyer -> Style -> PO -> Color =================
        // Buyer না ধরলে সব Style; Buyer ধরলে শুধু ওই Buyer এর Style।
        // PO আসে Style থেকে (Style না ধরলে Buyer থেকে, Buyer ও না ধরলে সব PO)।
        // Color সবসময় PO এর উপর নির্ভর করে: PO না ধরলে Color ফাঁকা ও বন্ধ থাকে।
        static void Reset(DropDownList dd, string firstText)
        {
            dd.Items.Clear();
            dd.Items.Add(new ListItem(firstText, ""));
        }

        void LoadStyles()
        {
            Reset(ddStyle, "-- All styles --");
            try
            {
                DataTable dt = Proc("dbo.Cutting_SP_Entry_GetTargetedPO",
                    new SqlParameter("@BuyerId", IdOrNull(ddBuyer.SelectedValue)),
                    new SqlParameter("@StyleId", DBNull.Value));
                foreach (DataRow r in dt.DefaultView.ToTable(true, "StyleID", "StyleNo").Rows)
                    ddStyle.Items.Add(new ListItem(Convert.ToString(r["StyleNo"]), Convert.ToString(r["StyleID"])));
            }
            catch (Exception ex) { Toast("Style list load failed: " + ex.Message); }
        }

        void LoadPos()
        {
            Reset(ddPo, "-- All POs --");
            try
            {
                object style = IdOrNull(ddStyle.SelectedValue);
                // Style ধরা থাকলে Style দিয়ে; না থাকলে Buyer দিয়ে (Buyer ও না থাকলে সব PO)
                DataTable dt = Proc("dbo.Cutting_SP_Entry_GetTargetedPO",
                    new SqlParameter("@BuyerId", style == DBNull.Value ? IdOrNull(ddBuyer.SelectedValue) : DBNull.Value),
                    new SqlParameter("@StyleId", style));
                foreach (DataRow r in dt.DefaultView.ToTable(true, "POID", "PONo").Rows)
                    ddPo.Items.Add(new ListItem(Convert.ToString(r["PONo"]), Convert.ToString(r["POID"])));
            }
            catch (Exception ex) { Toast("PO list load failed: " + ex.Message); }
        }

        void LoadColors()
        {
            Reset(ddColor, "-- Select PO first --");
            ddColor.Enabled = false;
            int po;
            if (!int.TryParse(ddPo.SelectedValue, out po) || po <= 0) return;
            try
            {
                SqlConnection con = conn.openConnection();
                DataSet ds = new DataSet();
                try
                {
                    using (var cmd = new SqlCommand("dbo.Cutting_SP_Entry_PoSummary", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@POID", po);
                        cmd.Parameters.AddWithValue("@ExcludeEntryId", 0);
                        new SqlDataAdapter(cmd).Fill(ds);
                    }
                }
                finally { if (con.State != ConnectionState.Closed) con.Close(); }

                Reset(ddColor, "-- All colors --");
                if (ds.Tables.Count > 1)
                    foreach (DataRow r in ds.Tables[1].Rows)
                        ddColor.Items.Add(new ListItem(Convert.ToString(r["ColorName"]), Convert.ToString(r["ColorName"])));
                ddColor.Enabled = true;
            }
            catch (Exception ex) { Toast("Color list load failed: " + ex.Message); }
        }

        protected void ddBuyer_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadStyles();
            LoadPos();
            LoadColors();
        }

        protected void ddStyle_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPos();
            LoadColors();
        }

        protected void ddPo_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadColors();
        }

        // ================= বাটন =================
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ResetDefaults();
            Toast("Filters cleared.");
        }

        // View report: নির্বাচিত Report এর Design URL এ ফিল্টারসহ পাঠানো (নতুন ট্যাবে, JS target=_blank দিয়েছে)
        protected void btnShow_Click(object sender, EventArgs e)
        {
            long reportId;
            if (!long.TryParse(ddRType.SelectedValue, out reportId) || reportId <= 0)
            {
                Toast("আগে একটি Report বাছুন।");
                return;
            }

            DateTime from, till;
            bool hasFrom = DateTime.TryParse(txtFromDate.Text, INV, DateTimeStyles.None, out from);
            bool hasTill = DateTime.TryParse(txtTillDate.Text, INV, DateTimeStyles.None, out till);
            if (hasFrom && hasTill && from > till)
            {
                Toast("From date অবশ্যই Till date এর আগে বা সমান হতে হবে।");
                return;
            }

            string url;
            try { url = DesignUrl(reportId); }
            catch (Exception ex) { Toast("Report URL load failed: " + ex.Message); return; }

            if (string.IsNullOrWhiteSpace(url))
            {
                Toast("এই Report এর Default Design পাওয়া যায়নি। ReportsEntry পেজে Design যোগ করে Default করুন।");
                return;
            }
            // শুধু নিজের সাইটের পেজ খোলা যাবে (অন্য সাইটে পাঠানো বন্ধ)
            url = url.Trim();
            if (url.Contains("://") || url.StartsWith("//") || url.StartsWith("\\"))
            {
                Toast("Design URL অবশ্যই এই সাইটের ভেতরের পেজ হতে হবে (যেমন ~/Production/Cutting/Reports/CuttingReportView.aspx?type=daily)।");
                return;
            }

            var q = new StringBuilder();
            Add(q, "rid", reportId.ToString(INV));
            Add(q, "rn", ddRType.SelectedItem.Text);
            Add(q, "branch", ddBranch.SelectedValue);
            if (hasFrom) Add(q, "from", from.ToString("yyyy-MM-dd", INV));
            if (hasTill) Add(q, "till", till.ToString("yyyy-MM-dd", INV));
            Add(q, "buyer", ddBuyer.SelectedValue); Add(q, "bn", ddBuyer.SelectedIndex > 0 ? ddBuyer.SelectedItem.Text : "");
            Add(q, "style", ddStyle.SelectedValue); Add(q, "sn", ddStyle.SelectedIndex > 0 ? ddStyle.SelectedItem.Text : "");
            Add(q, "po", ddPo.SelectedValue); Add(q, "pn", ddPo.SelectedIndex > 0 ? ddPo.SelectedItem.Text : "");
            Add(q, "color", ddColor.SelectedIndex > 0 ? ddColor.SelectedValue : "");
            Add(q, "floor", ddFloor.SelectedValue); Add(q, "fn", ddFloor.SelectedIndex > 0 ? ddFloor.SelectedItem.Text : "");

            string target = ResolveClientUrl(url);
            string sep = target.Contains("?") ? ((target.EndsWith("?") || target.EndsWith("&")) ? "" : "&") : "?";
            Response.Redirect(target + sep + q.ToString().TrimStart('&'), false);
            Context.ApplicationInstance.CompleteRequest();
        }

        static void Add(StringBuilder q, string key, string value)
        {
            if (string.IsNullOrEmpty(value)) return;
            q.Append('&').Append(key).Append('=').Append(Uri.EscapeDataString(value));
        }

        // Report এর Default Design URL (ReportsEntry এ যেটা Default করা)
        string DesignUrl(long reportId)
        {
            object o = ScalarMaster("SELECT Design_Url FROM vw_Report_DefaultDesign WHERE Report_ID=@R", new SqlParameter("@R", reportId));
            return o == null || o == DBNull.Value ? null : Convert.ToString(o);
        }

        // ================= ডেটা সাহায্যকারী =================
        static object IdOrNull(string v)
        {
            int id;
            return int.TryParse(v, out id) && id > 0 ? (object)id : DBNull.Value;
        }

        DataTable Query(string sql, params SqlParameter[] ps)
        {
            SqlConnection con = conn.openConnection();
            try
            {
                var dt = new DataTable();
                using (var cmd = new SqlCommand(sql, con))
                {
                    if (ps != null && ps.Length > 0) cmd.Parameters.AddRange(ps);
                    using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
                }
                return dt;
            }
            finally { if (con.State != ConnectionState.Closed) con.Close(); }
        }

        DataTable QueryMaster(string sql, params SqlParameter[] ps)
        {
            using (SqlConnection con = master.openConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                if (ps != null && ps.Length > 0) cmd.Parameters.AddRange(ps);
                var dt = new DataTable();
                using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
                return dt;
            }
        }

        object ScalarMaster(string sql, params SqlParameter[] ps)
        {
            using (SqlConnection con = master.openConnection())
            using (var cmd = new SqlCommand(sql, con))
            {
                if (ps != null && ps.Length > 0) cmd.Parameters.AddRange(ps);
                return cmd.ExecuteScalar();
            }
        }

        DataTable Proc(string name, params SqlParameter[] ps)
        {
            SqlConnection con = conn.openConnection();
            try
            {
                var ds = new DataSet();
                using (var cmd = new SqlCommand(name, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 120;
                    cmd.Parameters.AddRange(ps);
                    using (var da = new SqlDataAdapter(cmd)) da.Fill(ds);
                }
                return ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable();
            }
            finally { if (con.State != ConnectionState.Closed) con.Close(); }
        }

        void Toast(string msg)
        {
            string js = "document.addEventListener('DOMContentLoaded',function(){showNotification(" +
                        new JavaScriptSerializer().Serialize(msg) + ");});";
            ClientScript.RegisterStartupScript(GetType(), "toast" + Guid.NewGuid().ToString("N"), js, true);
        }
    }
}
