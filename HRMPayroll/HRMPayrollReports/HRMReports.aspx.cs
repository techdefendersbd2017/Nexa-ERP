using Nexa_ERP.Connection;
using Nexa_ERP.HRMPayroll.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

namespace Nexa_ERP.HRMPayroll.HRMPayrollReports
{
    public partial class HRMReports : Nexa_ERP.Security.SecurePage
    {
        // কর্মচারীর ডেটা (Tech_Pay)
        PayrollDB conn = new PayrollDB();
        // রিপোর্ট কনফিগারেশন: Report_Information, Report_Design (NexaMaster)
        Database_Connection masterConn = new Database_Connection();

        // পাবলিক ফিল্টার ক্লাস
        HRFilters filters;

        const int MaxIds = HRFilters.MaxIds;

        // Report_Information টেবিলের Form_ID (এই ফর্মের অধীনে রিপোর্ট entry করা হয়)
        const string ReportForm_ID = "192";

        readonly List<string> loadErrors = new List<string>();

        // সমস্যা মিটে গেলে false করে দিন
        const bool ShowDebug = true;
        readonly List<string> debug = new List<string>();

        // একই request এ বারবার DB তে না গিয়ে লিংকের তালিকা একবারই লোড
        Dictionary<string, string> reportLinks;

        // ---------- মডেল ----------
        public class Emp
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public string Designation { get; set; }
            public string Department { get; set; }
            public string Branch { get; set; }
            public string Status { get; set; }
        }

        // TODO: আপনার Login/Session এর key অনুযায়ী বদলান
        long UserCode { get { return HRFilters.UserCode; } }
        long FromCode { get { return HRFilters.SessionLong("From_Code", "FromCode"); } }

        // ---------- Report View পারমিশন (Role_Report_Permission) ----------
        // Role Wise Form Permission পেজের "Report" গ্রিডে যে রিপোর্টে View টিক দেওয়া, শুধু সেগুলোই এই Role দেখতে/খুলতে পারবে।
        int RoleId
        {
            get
            {
                int r;
                return Session["RoleId"] != null && int.TryParse(Session["RoleId"].ToString(), out r) ? r : 0;
            }
        }

        List<string> AllErrors()
        {
            return loadErrors.Concat(filters.Errors).ToList();
        }

        // ================= Page Load =================
        protected void Page_Load(object sender, EventArgs e)
        {
            // ফিল্টার ক্লাস তৈরি: এই পেজে যেসব ফিল্টার আছে সেগুলো Attach করুন
            filters = new HRFilters()
                .Attach(HRFilters.Branch, ddBranch)
                .Attach(HRFilters.Category, ddCategory)
                .Attach(HRFilters.Dept, ddDept)
                .Attach(HRFilters.Section, ddSection)
                .Attach(HRFilters.SubSec, ddSubSec)
                .Attach(HRFilters.Desig, ddDesig)
                .Attach(HRFilters.Level, ddLevel)
                .Attach(HRFilters.Floor, ddFloor);
            filters.EmptyMeansAll = false;   // কিছু না বাছলে কিছুই insert হবে না

            filters.LoadLookups();           // কোড খোঁজার জন্য প্রতিটি request এ লাগে

            // পোস্টব্যাকের পর আগের টিক ফিরিয়ে আনা
            if (IsPostBack && !string.IsNullOrEmpty(SelectedIdsRaw()))
            {
                string arr = new JavaScriptSerializer().Serialize(SelectedIdsRaw().Split(','));
                ClientScript.RegisterStartupScript(GetType(), "retick",
                    "document.addEventListener('DOMContentLoaded',function(){var ids=" + arr +
                    ";document.querySelectorAll('.row-checkbox').forEach(function(c){" +
                    "if(ids.indexOf(c.getAttribute('data-id'))>=0)c.checked=true;});});", true);
            }

            if (!IsPostBack)
            {
                FillDropDowns();
                ResetDefaults();
                ClearGrid();
            }

            if (IsPostBack && AllErrors().Count > 0)
                Toast("Option load error: " + string.Join(" | ", AllErrors()));
        }

        void FillDropDowns()
        {
            filters.FillControls();   // Branch, Category, Dept ... সব ভরে দেয়

            FillStatic(ddBlood, "-- All --", "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-");
            FillStatic(ddReligion, "-- All --", "Islam", "Hinduism", "Buddhism", "Christianity", "Others");
            // TODO: comboBox_Resign_Status এর আইটেমের সঙ্গে হুবহু মিলিয়ে নিন (প্রথমটি ডিফল্ট)
            FillStatic(ddStatus, null, "Active", "New", "Seperation", "All", "Resign", "Left");

            LoadReportTypes();

            if (ddRType.Items.Count == 1 && AllErrors().Count == 0)
                Toast("No report permission is assigned to your role. Please contact the administrator.");

            if (AllErrors().Count > 0)
                Toast("Option load error: " + string.Join(" | ", AllErrors()));
        }

        // Text = Report_Name, Value = Report_ID
        void LoadReportTypes()
        {
            ddRType.Items.Clear();
            ddRType.Items.Add(new ListItem("-- Select Report --", ""));
            try
            {
                using (SqlConnection con = masterConn.openConnection())
                using (var cmd = new SqlCommand(
                    "SELECT r.Report_ID, r.Report_Name FROM Report_Information r " +
                    "INNER JOIN dbo.fn_EffectiveReportPermission(@User_ID,@Branch_ID) rp ON rp.Report_ID=r.Report_ID " +
                    "WHERE r.Form_ID=@Form_ID AND r.is_active=1 ORDER BY r.SortingNo, r.Report_Name", con))
                {
                    cmd.Parameters.Add("@Form_ID", SqlDbType.VarChar, 50).Value = ReportForm_ID;
                    cmd.Parameters.Add("@User_ID", SqlDbType.Int).Value = Nexa_ERP.Security.AccessControl.UserId;
                    cmd.Parameters.Add("@Branch_ID", SqlDbType.Int).Value = Nexa_ERP.Security.BranchContext.VerifiedBranchId();

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            ddRType.Items.Add(new ListItem(
                                Convert.ToString(r["Report_Name"]).Trim(),
                                Convert.ToString(r["Report_ID"])));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                loadErrors.Add("reportType: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
        }

        // ===== Report_ID -> ডিফল্ট ডিজাইনের Design_Url =====
        // লিংক "~/" দিয়ে শুরু করা ভালো, যেমন: ~/HRMPayroll/HRMPayrollReports/HRReports/ActiveEmployeeListReport.aspx
        Dictionary<string, string> ReportLinks()
        {
            if (reportLinks != null) return reportLinks;

            reportLinks = new Dictionary<string, string>();
            try
            {
                using (SqlConnection con = masterConn.openConnection())
                using (var cmd = new SqlCommand(
                    "SELECT r.Report_ID, d.Design_Url FROM Report_Information r " +
                    "INNER JOIN Report_Design d ON d.Report_ID=r.Report_ID AND d.Is_Default=1 AND d.is_active=1 " +
                    "INNER JOIN dbo.fn_EffectiveReportPermission(@User_ID,@Branch_ID) rp ON rp.Report_ID=r.Report_ID " +
                    "WHERE r.Form_ID=@Form_ID AND r.is_active=1", con))
                {
                    cmd.Parameters.Add("@Form_ID", SqlDbType.VarChar, 50).Value = ReportForm_ID;
                    cmd.Parameters.Add("@User_ID", SqlDbType.Int).Value = Nexa_ERP.Security.AccessControl.UserId;
                    cmd.Parameters.Add("@Branch_ID", SqlDbType.Int).Value = Nexa_ERP.Security.BranchContext.VerifiedBranchId();

                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            string link = Convert.ToString(r["Design_Url"]).Trim();
                            if (link.Length > 0)
                                reportLinks[Convert.ToString(r["Report_ID"])] = link;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Toast("Report link load error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
            return reportLinks;
        }

        // নির্বাচিত Report এর নাম
        string RTypeText()
        {
            return string.IsNullOrEmpty(ddRType.SelectedValue) ? "" : ddRType.SelectedItem.Text.Trim();
        }

        static void FillStatic(DropDownList dd, string blank, params string[] items)
        {
            dd.Items.Clear();
            if (blank != null) dd.Items.Add(new ListItem(blank, ""));
            foreach (string s in items) dd.Items.Add(new ListItem(s, s));
        }

        // ================= বাটন ইভেন্ট =================
        protected void btnShow_Click(object sender, EventArgs e)
        {
            ShowData();
        }

        // কোন কোন রিপোর্টের ডিফল্ট ডিজাইন আছে তার তালিকা JS এ পাঠানো হয়
        protected void Page_PreRender(object sender, EventArgs e)
        {
            var map = ReportLinks().Keys.ToDictionary(k => k, k => true);

            ClientScript.RegisterStartupScript(GetType(), "rpts",
                "window.RESOLVED_REPORTS=" + new JavaScriptSerializer().Serialize(map) + ";", true);
        }

        protected void btnReport_Click(object sender, EventArgs e)
        {
            // Export To Excel: ডিজাইন ছাড়া সরাসরি ফাইল (নিচের Export To Excel অংশ)
            if (IsExcelReport()) { ExportExcel(); return; }

            string link;
            long reportId;
            if (string.IsNullOrEmpty(ddRType.SelectedValue))
                Toast("একটি রিপোর্ট নির্বাচন করুন।");
            else if (!long.TryParse(ddRType.SelectedValue, out reportId)
                     || !Nexa_ERP.Security.ReportPermissionHelper.CanViewReport(RoleId, reportId))
                Toast("You do not have permission to view this report.");
            else if (ReportLinks().TryGetValue(ddRType.SelectedValue, out link))
                OpenReport(link);
            else
                Toast("এই রিপোর্টের কোনো সক্রিয় ডিফল্ট ডিজাইন নেই।");
        }

        // টিক দেওয়া ID গুলো: প্রথমে চেকবক্সের name="selId", না পেলে hfSelIds
        string SelectedIdsRaw()
        {
            string[] fromForm = Request.Form.GetValues("selId");
            if (fromForm != null && fromForm.Length > 0)
                return string.Join(",", fromForm);
            return hfSelIds.Value ?? "";
        }

        static long[] ToLongIds(IEnumerable<string> values)
        {
            return values
                .Select(s => { long x; return long.TryParse(s, out x) ? x : 0; })
                .Where(x => x != 0).Distinct().ToArray();
        }

        // নির্বাচিত ID z_Test_ID তে সেভ করে রিপোর্ট পেজে পাঠানো
        // (ফর্ম আগেই JS দিয়ে নতুন ট্যাবে সাবমিট হয়েছে, তাই Redirect নতুন ট্যাবেই রিপোর্ট খোলে)
        void OpenReport(string page)
        {
            // প্রতিবার Report View এর জন্য নতুন "ব্যাচ নম্বর"
            int token = 1000000000 + (int)(DateTime.Now - new DateTime(2020, 1, 1)).TotalSeconds;

            if (UserCode == 0)
            {
                Toast("User_Code পাওয়া যায়নি (Session)। Login করে আবার চেষ্টা করুন।");
                return;
            }

            long[] ids = ToLongIds(HRFilters.ParseIds(SelectedIdsRaw()));

            // তালিকা এখনো লোড করা হয়নি: ফিল্টার অনুযায়ী সব কর্মচারী নেওয়া হবে
            if (ids.Length == 0 && rptEmployees.Items.Count == 0)
            {
                string status;
                DataTable data = FetchData(out status);
                if (data == null) return;   // কারণ আগেই Toast এ দেখানো হয়েছে
                ids = ToLongIds(data.Rows.Cast<DataRow>().Select(r => Col(r, "", "ID_no", "Id", "Emp_ID")));
            }

            if (ids.Length == 0)
            {
                Toast("কোনো কর্মচারী পাওয়া যায়নি বা নির্বাচন করা হয়নি।");
                return;
            }

            if (ids.Length > MaxIds)
            {
                Toast("Too many IDs (max " + MaxIds + ").");
                return;
            }

            try
            {
                using (SqlConnection con = conn.openConnection())
                {
                    if (con.State != ConnectionState.Open) con.Open();

                    // এই ব্যাচ নম্বরের আগের রো এবং ১ দিনের পুরোনো ব্যাচগুলো পরিষ্কার
                    using (var del = new SqlCommand(
                        "DELETE FROM dbo.z_Test_ID WHERE User_ID=@u AND (From_Code=@t OR (From_Code>=1000000000 AND From_Code<@old))", con))
                    {
                        del.Parameters.Add("@u", SqlDbType.BigInt).Value = UserCode;
                        del.Parameters.Add("@t", SqlDbType.BigInt).Value = token;
                        del.Parameters.Add("@old", SqlDbType.BigInt).Value = token - 86400;
                        del.ExecuteNonQuery();
                    }

                    // NOTE: প্রসিডিওরের আসল প্যারামিটারের নাম (@Form_Code নাকি @From_Code) মিলিয়ে নিন
                    foreach (long id in ids)
                        HRDb.ExecProc(con, "Pro_z_Test_ID_New",
                            HRDb.P("@ID_No", id), HRDb.P("@User_ID", UserCode), HRDb.P("@Form_Code", token));
                }
            }
            catch (Exception ex)
            {
                Toast("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
                return;
            }

            string url = ResolveClientUrl(page);

            // লিংকে আগে থেকে rc / jf / jt থাকলে মুছে ফেলা
            url = System.Text.RegularExpressions.Regex.Replace(url, @"([?&])(rc|jf|jt)=[^&]*&?", "$1");
            url = url.TrimEnd('?', '&');

            string sep = url.Contains("?") ? "&" : "?";
            url = url + sep + "rc=" + token;

            // From/Till Date দেওয়া থাকলে রিপোর্টে যাবে
            DateTime d1, d2;
            if (DateTime.TryParse(txtFromDate.Text, out d1))
                url += "&jf=" + d1.ToString("yyyy-MM-dd");
            if (DateTime.TryParse(txtTillDate.Text, out d2))
                url += "&jt=" + d2.ToString("yyyy-MM-dd");

            Response.Redirect(url, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ResetDefaults();
            ClearGrid();
            Toast("All filters cleared.");
        }

        // ================= Show এর মূল লজিক =================
        void ShowData()
        {
            string status;
            DataTable dt = FetchData(out status);
            if (dt != null) BindTable(dt, status);
        }

        // ফিল্টার অনুযায়ী কর্মচারী আনা; সমস্যা হলে null
        DataTable FetchData(out string status)
        {
            DataTable dt;
            status = string.IsNullOrEmpty(ddStatus.SelectedValue) ? "Active" : ddStatus.SelectedValue;

            try
            {
                string[] ids = HRFilters.ParseIds(txtMultiId.Text);

                if (ids.Length > MaxIds)
                {
                    Toast("Too many IDs (max " + MaxIds + ").");
                    return null;
                }

                using (SqlConnection con = conn.openConnection())
                {
                    if (con.State != ConnectionState.Open) con.Open();

                    if (ids.Length > 0)
                    {
                        dt = QueryByIds(con, ids, status);
                    }
                    else
                    {
                        if (UserCode == 0)
                        {
                            Toast("User_Code পাওয়া যায়নি (Session)। Login করে আবার চেষ্টা করুন।");
                            return null;
                        }

                        // ফিল্টার ক্লাস দিয়ে সব নির্বাচন সেভ
                        debug.AddRange(filters.SaveSelections(con, UserCode, FromCode));

                        dt = RunStatusProc(con, status);
                        debug.Add("user=" + UserCode + ", fromCode=" + FromCode + ", status=" + status + ", rows=" + dt.Rows.Count);
                    }
                }
            }
            catch (Exception ex)
            {
                Toast("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
                return null;
            }

            if (ShowDebug && debug.Count > 0)
                Toast("Debug → " + string.Join(", ", debug));

            return dt;
        }

        DataTable QueryByIds(SqlConnection con, string[] ids, string status)
        {
            bool numeric = ids.All(s => { long x; return long.TryParse(s, out x); });

            using (var cmd = new SqlCommand())
            {
                cmd.Connection = con;
                var names = new List<string>();
                for (int i = 0; i < ids.Length; i++)
                {
                    string p = "@id" + i;
                    names.Add(p);
                    if (numeric) cmd.Parameters.Add(p, SqlDbType.BigInt).Value = long.Parse(ids[i]);
                    else cmd.Parameters.Add(p, SqlDbType.NVarChar, 50).Value = ids[i];
                }

                string sql = "SELECT ID_no, Name, Designation, Resign_Status FROM View_Emp WHERE ID_no IN (" + string.Join(",", names) + ")";
                if (status != "All")
                {
                    sql += " AND Resign_Status = @st";
                    cmd.Parameters.Add("@st", SqlDbType.NVarChar, 50).Value = status;
                }
                cmd.CommandText = sql;

                var dt = new DataTable();
                using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
                return dt;
            }
        }

        DataTable RunStatusProc(SqlConnection con, string status)
        {
            string proc;
            switch (status)
            {
                case "Active": proc = "Pro_Employee_View_N"; break;
                case "New": proc = "Pro_Employee_View_N_New"; break;
                case "Seperation": proc = "Pro_Employee_View_N_Seperation"; break;
                case "All": proc = "Pro_Employee_View_N_All"; break;
                default: proc = "Pro_Employee_View_N_Resign_Lefty_Others"; break;
            }

            string from = string.IsNullOrWhiteSpace(txtFromDate.Text) ? "1900-01-01" : txtFromDate.Text.Trim();
            string till = string.IsNullOrWhiteSpace(txtTillDate.Text) ? DateTime.Today.ToString("yyyy-MM-dd") : txtTillDate.Text.Trim();

            using (var cmd = new SqlCommand(proc, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 120;
                cmd.Parameters.AddWithValue("@Employee_Status", status);
                cmd.Parameters.AddWithValue("@from_Date", from);
                cmd.Parameters.AddWithValue("@till_Date", till);
                cmd.Parameters.AddWithValue("@User_Code", UserCode.ToString());
                cmd.Parameters.AddWithValue("@From_Code", FromCode.ToString());

                var dt = new DataTable();
                using (var rd = cmd.ExecuteReader()) dt.Load(rd);
                return dt;
            }
        }

        // ================= ফলাফল দেখানো =================
        void BindTable(DataTable dt, string status)
        {
            var list = new List<Emp>();
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new Emp
                {
                    Id = Col(r, "", "ID_no", "Id", "Emp_ID"),
                    Name = Col(r, "", "Name", "Emp_Name"),
                    Designation = Col(r, "", "Designation", "Desigation_name"),
                    Department = Col(r, "", "Department", "Department_Name"),
                    Branch = Col(r, "", "Branch", "Branch_Name"),
                    Status = Col(r, status, "Resign_Status", "Status", "Employee_Status")
                });
            }

            rptEmployees.DataSource = list;
            rptEmployees.DataBind();
            trEmpty.Visible = list.Count == 0;

            lblReportTitle.Text = string.IsNullOrEmpty(RTypeText()) ? "Active Employee List" : RTypeText();
            lblCount.Text = list.Count + " Records";
            litPaging.Text = list.Count == 0
                ? "Showing 0 entries"
                : "Showing <span class=\"font-medium text-slate-700\">1</span> to <span class=\"font-medium text-slate-700\">" + list.Count +
                  "</span> of <span class=\"font-medium text-slate-700\">" + list.Count + "</span> entries";

            if (list.Count > 0)
            {
                ClientScript.RegisterStartupScript(GetType(), "chkall",
                    "document.addEventListener('DOMContentLoaded',function(){document.querySelectorAll('.row-checkbox,#selectAllRows').forEach(function(c){c.checked=true;});});", true);
            }
        }

        static string Col(DataRow r, string fallback, params string[] names)
        {
            foreach (string n in names)
            {
                if (r.Table.Columns.Contains(n) && r[n] != DBNull.Value)
                    return Convert.ToString(r[n]);
            }
            return fallback;
        }

        // ================= Export To Excel =================
        const string ExcelReportName = "Export To Excel";

        protected void btnExcel_Click(object sender, EventArgs e)
        {
            ExportExcel();
        }

        bool IsExcelReport()
        {
            return string.Equals(RTypeText(), ExcelReportName, StringComparison.OrdinalIgnoreCase);
        }

        // Role-এ "Export To Excel" রিপোর্টের View পারমিশন আছে কিনা
        bool CanExportExcel()
        {
            ListItem item = ddRType.Items.Cast<ListItem>().FirstOrDefault(
                i => string.Equals(i.Text.Trim(), ExcelReportName, StringComparison.OrdinalIgnoreCase));
            long reportId;
            return item != null && long.TryParse(item.Value, out reportId)
                   && Nexa_ERP.Security.ReportPermissionHelper.CanViewReport(RoleId, reportId);
        }

        void ExportExcel()
        {
            if (!CanExportExcel())
            {
                Toast("You do not have permission to export to Excel.");
                return;
            }

            long[] ticked = ToLongIds(HRFilters.ParseIds(SelectedIdsRaw()));
            if (rptEmployees.Items.Count > 0 && ticked.Length == 0)
            {
                Toast("কমপক্ষে একজন কর্মচারী নির্বাচন করুন।");
                return;
            }

            DataTable dt = FetchExcelData();
            if (dt == null) return;

            if (ticked.Length > 0) dt = KeepTicked(dt, ticked);

            if (dt.Rows.Count == 0)
            {
                Toast("Export করার মতো কোনো ডেটা পাওয়া যায়নি।");
                return;
            }

            byte[] file;
            try
            {
                file = SimpleXlsx.Create(dt);
            }
            catch (Exception ex)
            {
                Toast("Excel error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
                return;
            }

            Response.Clear();
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            Response.AddHeader("Content-Disposition",
                "attachment; filename=Employee_List_" + DateTime.Now.ToString("yyyyMMdd_HHmm", CultureInfo.InvariantCulture) + ".xlsx");
            Response.BinaryWrite(file);
            Response.Flush();
            Response.SuppressContent = true;
            Context.ApplicationInstance.CompleteRequest();
        }

        // ডেস্কটপের button4_Click_1 এর লজিক
        DataTable FetchExcelData()
        {
            string status = string.IsNullOrEmpty(ddStatus.SelectedValue) ? "Active" : ddStatus.SelectedValue;

            try
            {
                string[] ids = HRFilters.ParseIds(txtMultiId.Text);
                if (ids.Length > MaxIds)
                {
                    Toast("Too many IDs (max " + MaxIds + ").");
                    return null;
                }

                using (SqlConnection con = conn.openConnection())
                {
                    if (con.State != ConnectionState.Open) con.Open();

                    // Multi ID দিলে ডেস্কটপের মতো শুধু ID, Name, Designation
                    if (ids.Length > 0)
                    {
                        DataTable byId = QueryByIds(con, ids, status);
                        byId.Columns.Remove("Resign_Status");
                        return byId;
                    }

                    if (UserCode == 0)
                    {
                        Toast("User_Code পাওয়া যায়নি (Session)। Login করে আবার চেষ্টা করুন।");
                        return null;
                    }

                    filters.SaveSelections(con, UserCode, FromCode);

                    string from = string.IsNullOrWhiteSpace(txtFromDate.Text) ? "1900-01-01" : txtFromDate.Text.Trim();
                    string till = string.IsNullOrWhiteSpace(txtTillDate.Text) ? DateTime.Today.ToString("yyyy-MM-dd") : txtTillDate.Text.Trim();

                    using (var cmd = new SqlCommand("Pro_Employee_Execl", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 180;
                        cmd.Parameters.AddWithValue("@Employee_Status", status);
                        cmd.Parameters.AddWithValue("@from_Date", from);
                        cmd.Parameters.AddWithValue("@till_Date", till);
                        cmd.Parameters.AddWithValue("@User_Code", UserCode.ToString());
                        cmd.Parameters.AddWithValue("@From_Code", FromCode.ToString());

                        var dt = new DataTable();
                        using (var rd = cmd.ExecuteReader()) dt.Load(rd);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                Toast("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
                return null;
            }
        }

        // গ্রিডে টিক দেওয়া কর্মচারীদের রাখা
        static DataTable KeepTicked(DataTable dt, long[] ticked)
        {
            string idColumn = new[] { "ID_no", "ID No", "Emp_ID", "ID" }
                .FirstOrDefault(n => dt.Columns.Contains(n));
            if (idColumn == null) return dt;   // ID কলাম না পেলে সব (ডেস্কটপের মতো)

            var set = new HashSet<long>(ticked);
            DataTable result = dt.Clone();
            foreach (DataRow row in dt.Rows)
            {
                long id;
                if (long.TryParse(Convert.ToString(row[idColumn]), out id) && set.Contains(id))
                    result.ImportRow(row);
            }
            return result;
        }

        // ================= সাহায্যকারী =================
        void ResetDefaults()
        {
            // মাল্টিপল সিলেক্ট ফিল্টার: সব সিলেকশন মোছা
            filters.ClearSelections();

            // সাধারণ ড্রপডাউন: প্রথম আইটেমে ফেরা
            foreach (var d in new[] { ddBlood, ddReligion, ddStatus, ddRType })
                if (d.Items.Count > 0) d.SelectedIndex = 0;

            hfSelIds.Value = "";
            txtFromDate.Text = txtTillDate.Text = txtMultiId.Text = "";
        }

        void ClearGrid()
        {
            rptEmployees.DataSource = null;
            rptEmployees.DataBind();
            trEmpty.Visible = false;

            lblReportTitle.Text = string.IsNullOrEmpty(RTypeText()) ? "Active Employee List" : RTypeText();
            lblCount.Text = "0 Records";
            litPaging.Text = "Showing 0 entries";
        }

        void Toast(string msg)
        {
            string js = "document.addEventListener('DOMContentLoaded',function(){showNotification(" +
                        new JavaScriptSerializer().Serialize(msg) + ");});";
            ClientScript.RegisterStartupScript(GetType(), "toast" + Guid.NewGuid().ToString("N"), js, true);
        }
    }

    // ছোট xlsx writer (Office / NuGet ছাড়া)
    static class SimpleXlsx
    {
        const string Head = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>";
        const string Main = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        const string Rel = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        const string PkgRel = "http://schemas.openxmlformats.org/package/2006/relationships";
        const string CType = "application/vnd.openxmlformats-officedocument.spreadsheetml.";

        public static byte[] Create(DataTable dt)
        {
            using (var ms = new MemoryStream())
            {
                using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
                {
                    Add(zip, "[Content_Types].xml",
                        "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">" +
                        "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
                        "<Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
                        "<Override PartName=\"/xl/workbook.xml\" ContentType=\"" + CType + "sheet.main+xml\"/>" +
                        "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"" + CType + "worksheet+xml\"/>" +
                        "<Override PartName=\"/xl/styles.xml\" ContentType=\"" + CType + "styles+xml\"/></Types>");

                    Add(zip, "_rels/.rels",
                        "<Relationships xmlns=\"" + PkgRel + "\"><Relationship Id=\"rId1\" Type=\"" + Rel +
                        "/officeDocument\" Target=\"xl/workbook.xml\"/></Relationships>");

                    Add(zip, "xl/workbook.xml",
                        "<workbook xmlns=\"" + Main + "\" xmlns:r=\"" + Rel + "\"><sheets>" +
                        "<sheet name=\"Sheet1\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>");

                    Add(zip, "xl/_rels/workbook.xml.rels",
                        "<Relationships xmlns=\"" + PkgRel + "\">" +
                        "<Relationship Id=\"rId1\" Type=\"" + Rel + "/worksheet\" Target=\"worksheets/sheet1.xml\"/>" +
                        "<Relationship Id=\"rId2\" Type=\"" + Rel + "/styles\" Target=\"styles.xml\"/></Relationships>");

                    // style 1 = header (bold, gray), style 2 = date
                    Add(zip, "xl/styles.xml",
                        "<styleSheet xmlns=\"" + Main + "\">" +
                        "<fonts count=\"2\"><font><sz val=\"11\"/><name val=\"Calibri\"/></font><font><b/><sz val=\"11\"/><name val=\"Calibri\"/></font></fonts>" +
                        "<fills count=\"3\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill>" +
                        "<fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFD3D3D3\"/></patternFill></fill></fills>" +
                        "<borders count=\"1\"><border/></borders>" +
                        "<cellStyleXfs count=\"1\"><xf/></cellStyleXfs>" +
                        "<cellXfs count=\"3\"><xf xfId=\"0\"/>" +
                        "<xf xfId=\"0\" fontId=\"1\" fillId=\"2\" applyFont=\"1\" applyFill=\"1\"/>" +
                        "<xf xfId=\"0\" numFmtId=\"15\" applyNumberFormat=\"1\"/></cellXfs></styleSheet>");

                    AddSheet(zip, dt);
                }
                return ms.ToArray();
            }
        }

        static void AddSheet(ZipArchive zip, DataTable dt)
        {
            using (var w = new StreamWriter(zip.CreateEntry("xl/worksheets/sheet1.xml").Open(), new UTF8Encoding(false)))
            {
                w.Write(Head + "<worksheet xmlns=\"" + Main + "\">" +
                        "<sheetViews><sheetView workbookViewId=\"0\"><pane ySplit=\"1\" topLeftCell=\"A2\" activePane=\"bottomLeft\" state=\"frozen\"/></sheetView></sheetViews>" +
                        "<cols><col min=\"1\" max=\"" + dt.Columns.Count + "\" width=\"20\" customWidth=\"1\"/></cols><sheetData><row>");

                foreach (DataColumn c in dt.Columns) w.Write(Text(c.ColumnName, 1));
                w.Write("</row>");

                foreach (DataRow row in dt.Rows)
                {
                    w.Write("<row>");
                    foreach (DataColumn c in dt.Columns) w.Write(Cell(row[c]));
                    w.Write("</row>");
                }
                w.Write("</sheetData></worksheet>");
            }
        }

        static string Cell(object v)
        {
            if (v == DBNull.Value || v is byte[]) return "<c/>";

            if (v is DateTime)
            {
                var d = (DateTime)v;
                if (d.Year > 1900)
                    return "<c s=\"2\"><v>" + d.ToOADate().ToString(CultureInfo.InvariantCulture) + "</v></c>";
                return Text(d.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture), 0);
            }

            if (v is byte || v is short || v is int || v is long || v is decimal || v is double || v is float)
            {
                // ১৫ ডিজিটের বেশি হলে Excel সংখ্যা বদলে ফেলে, তাই টেক্সট
                if (Math.Abs(Convert.ToDouble(v)) < 1e15)
                    return "<c><v>" + Convert.ToString(v, CultureInfo.InvariantCulture) + "</v></c>";
            }

            return Text(Convert.ToString(v), 0);
        }

        // inline string: শুরুর 0 থাকে, বাংলা ঠিক থাকে, formula হিসেবে চলে না
        static string Text(string s, int style)
        {
            var clean = new string(s.Where(ch => XmlConvert.IsXmlChar(ch) || char.IsSurrogate(ch)).ToArray());
            return "<c t=\"inlineStr\" s=\"" + style + "\"><is><t xml:space=\"preserve\">" +
                   SecurityElement.Escape(clean) + "</t></is></c>";
        }

        static void Add(ZipArchive zip, string name, string xml)
        {
            using (var w = new StreamWriter(zip.CreateEntry(name).Open(), new UTF8Encoding(false)))
                w.Write(Head + xml);
        }
    }
}
