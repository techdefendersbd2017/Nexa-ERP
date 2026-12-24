using Nexa_ERP.Connection;
using Nexa_ERP.HRMPayroll.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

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
}
