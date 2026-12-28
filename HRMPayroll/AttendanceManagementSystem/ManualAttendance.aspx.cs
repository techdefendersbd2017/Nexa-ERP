using Nexa_ERP.Connection;
using Nexa_ERP.HRMPayroll.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.HRMPayroll.AttendanceManagementSystem
{
    public partial class ManualAttendance : System.Web.UI.Page
    {
        PayrollDB conn = new PayrollDB();
        HRFilters filters;
        const int Chunk = 1000;   // SQL Server এর 2100 parameter limit এড়াতে

        // ================= Page Load =================
        protected void Page_Load(object sender, EventArgs e)
        {
            // Attendance Process পেজের মতোই ListBox (multi-select) attach করা হয়েছে
            filters = new HRFilters()
                .Attach(HRFilters.Category, lbCategory)
                .Attach(HRFilters.Dept, lbDept)
                .Attach(HRFilters.Section, lbSection)
                .Attach(HRFilters.SubSec, lbSubSec)
                .Attach(HRFilters.Desig, lbDesig);

            filters.LoadLookups();   // প্রতি রিকোয়েস্টে লাগে (Designation/Dept নাম বের করতে)

            if (!IsPostBack)
            {
                string today = DateTime.Today.ToString("yyyy-MM-dd");
                txtFromDate.Text = today;
                txtToDate.Text = today;

                filters.FillControls();   // ListBox এ "All" যোগ করার দরকার নেই: কিছু সিলেক্ট না করলেই সব
                LoadStatus();
                LoadAttTypes();
            }
        }

        // Attendance Process পেজের মতো: Active, All + Seperation_Status
        void LoadStatus()
        {
            ddStatus.Items.Clear();
            ddStatus.Items.Add(new ListItem("Active", "1"));
            ddStatus.Items.Add(new ListItem("All", "7"));

            try
            {
                using (SqlConnection con = conn.openConnection())
                {
                    if (con.State != ConnectionState.Open) con.Open();
                    using (var cmd = new SqlCommand(
                        "SELECT Seperation_Code, Seperation_Name FROM Seperation_Status ORDER BY Seperation_Code", con))
                    {
                        var dt = new DataTable();
                        using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
                        foreach (DataRow r in dt.Rows)
                        {
                            string name = Convert.ToString(r["Seperation_Name"]);
                            if (string.IsNullOrWhiteSpace(name)) continue;
                            name = name.Trim();
                            if (name.Equals("Active", StringComparison.OrdinalIgnoreCase) ||
                                name.Equals("All", StringComparison.OrdinalIgnoreCase)) continue;
                            ddStatus.Items.Add(new ListItem(name, Convert.ToString(r["Seperation_Code"])));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("status: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
        }

        // Att_status_Type টেবিল থেকে Attendance Type (Desktop: dataGridView7)
        // Text = att_status নাম, Value = Att_Status_Code (Desktop এর মতো 7/8/9 = Single Punch চেনার জন্য)
        void LoadAttTypes()
        {
            try
            {
                using (SqlConnection con = conn.openConnection())
                {
                    if (con.State != ConnectionState.Open) con.Open();
                    using (var da = new SqlDataAdapter(
                        "SELECT Att_Status_Code, att_status FROM Att_status_Type ORDER BY Att_Status_Code", con))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        lbAttType.Items.Clear();
                        foreach (DataRow r in dt.Rows)
                        {
                            string n = Convert.ToString(r["att_status"]).Trim();
                            if (n.Length == 0 || n.Equals("All", StringComparison.OrdinalIgnoreCase)) continue;
                            lbAttType.Items.Add(new ListItem(n, Convert.ToString(r["Att_Status_Code"]).Trim()));
                        }
                    }
                }
            }
            catch { /* ব্যর্থ হলে aspx এর static item গুলোই থাকবে */ }
        }

        // ================= Show =================
        protected void btnShow_Click(object sender, EventArgs e)
        {
            hfMode.Value = "";
            LoadGrid();
        }

        // org = true হলে Original (btnOrg) কোয়ারি চলবে
        void LoadGrid(bool org = false)
        {
            try
            {
                DateTime from, till;
                if (!TryGetDates(out from, out till)) return;

                string[] ids = HRFilters.ParseIds(txtEmpIds.Text);
                if (ids.Length > HRFilters.MaxIds) { ShowError("Too many IDs (max " + HRFilters.MaxIds + ")."); return; }

                BindRows(GetAttendance(from, till, ids, org));
            }
            catch (Exception ex)
            {
                ShowError(Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
        }

        // Save/Delete এর পর আগের লিস্টই (Show / In Missing / Out Missing) রিফ্রেশ হবে
        void Reload()
        {
            if (hfMode.Value == "in") LoadMissing("inp");
            else if (hfMode.Value == "out") LoadMissing("outp");
            else LoadGrid();
        }

        // Multi Date টিক না থাকলে শুধু From Date
        bool TryGetDates(out DateTime from, out DateTime till)
        {
            till = DateTime.MinValue;
            if (!DateTime.TryParse(txtFromDate.Text, CultureInfo.InvariantCulture, DateTimeStyles.None, out from))
            {
                ShowError("From Date সঠিক নয়।");
                return false;
            }
            if (chkMultiDate.Checked)
            {
                if (!DateTime.TryParse(txtToDate.Text, CultureInfo.InvariantCulture, DateTimeStyles.None, out till))
                {
                    ShowError("To Date সঠিক নয়।");
                    return false;
                }
                if (till < from) { ShowError("To Date, From Date এর আগে হতে পারে না।"); return false; }
            }
            else till = from;

            from = from.Date; till = till.Date;
            return true;
        }

        // Category/Dept/Section/SubSec/Desig এর multi-select ফিল্টার HRFilters নিজেই প্রয়োগ করে
        List<long> GetEmpIds(SqlConnection con, string[] ids)
        {
            string status = ddStatus.SelectedItem != null ? ddStatus.SelectedItem.Text.Trim() : "";
            if (status == "") throw new Exception("একটি Status নির্বাচন করুন।");

            DataTable emp = filters.QueryEmployees(con, status, null, null, ids, null);
            if (filters.Errors.Count > 0)
                throw new Exception("Option load error: " + string.Join(" | ", filters.Errors));

            var empIds = new List<long>();
            foreach (DataRow r in emp.Rows)
            {
                long id;
                if (long.TryParse(Convert.ToString(r["ID_no"]), out id)) empIds.Add(id);
            }
            return empIds;
        }

        DataTable GetAttendance(DateTime from, DateTime till, string[] ids, bool org = false)
        {
            var result = new DataTable();
            using (SqlConnection con = conn.openConnection())
            {
                if (con.State != ConnectionState.Open) con.Open();

                List<long> empIds = GetEmpIds(con, ids);
                if (empIds.Count == 0) return result;

                // Attendance Type: কিছু সিলেক্ট না করলে সব
                // Desktop এর মতো Code 7 = All Single Punch, 8 = In Single Punch, 9 = Out Single Punch
                var types = new List<string>();     // সাধারণ att_status নাম
                var punchCodes = new List<int>();   // 7 / 8 / 9
                foreach (ListItem li in lbAttType.Items)
                {
                    if (!li.Selected) continue;
                    int code;
                    if (int.TryParse(li.Value, out code) && (code == 7 || code == 8 || code == 9)) punchCodes.Add(code);
                    else types.Add(li.Text);
                }

                bool single = punchCodes.Count > 0;
                string punchFilter = "";
                if (single)
                {
                    if (punchCodes.Contains(7) || (punchCodes.Contains(8) && punchCodes.Contains(9)))
                        punchFilter = " AND Att_Type_Code IN (8,9)";
                    else if (punchCodes.Contains(8))
                        punchFilter = " AND Att_Type_Code = 8";
                    else
                        punchFilter = " AND Att_Type_Code = 9";
                }

                // Single Punch এ Desktop পুরনো View_Manual_Attendance ব্যবহার করে
                string viewName = single ? "View_Manual_Attendance" : "View_Manual_Attendance_New";

                // Show বাটন, btnOrg ও Single Punch এর SELECT কলাম আলাদা
                string selectCols;
                if (org)
                {
                    selectCols = @"ID_No, Name, Designation, Work_date, 
                        CAST(org_in_time AS time) AS org_in_time, 
                        CAST(org_out_time AS time) AS out_time, 
                        Late_min, 
                        CAST(ISNULL(OT_Hours, 0) AS VARCHAR) + ':' + CAST(ISNULL(OT_Minits, 0) AS VARCHAR) AS OT_Hours, 
                        att_status";
                }
                else if (single)
                {
                    selectCols = @"ID_No, Name, Designation, Work_date, 
                        CAST(in_time AS time) AS in_time, CAST(out_time AS time) AS out_time, 
                        Late_min, 
                        CAST(ISNULL(OT_Hours, 0) AS VARCHAR) + ':' + CAST(ISNULL(OT_Minits, 0) AS VARCHAR) AS OT_Hours, 
                        att_status";
                }
                else
                {
                    selectCols = @"ID_No, Name, Designation, Work_date, 
                        CAST(in_time AS time) AS in_time, CAST(out_time AS time) AS out_time, 
                        Late_min, CAST(ISNULL(General_OT, 0) AS VARCHAR) + ':' + CAST(ISNULL(General_Min, 0) AS VARCHAR) + '' AS OT_Hours, att_status";
                }

                for (int i = 0; i < empIds.Count; i += Chunk)
                {
                    var part = empIds.Skip(i).Take(Chunk).ToList();
                    using (var cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandTimeout = 120;

                        var ps = new List<string>();
                        for (int k = 0; k < part.Count; k++)
                        {
                            string p = "@i" + k;
                            ps.Add(p);
                            cmd.Parameters.Add(p, SqlDbType.BigInt).Value = part[k];
                        }
                        cmd.Parameters.Add("@f", SqlDbType.DateTime).Value = from;
                        cmd.Parameters.Add("@t", SqlDbType.DateTime).Value = till.AddDays(1);

                        string sql = "SELECT " + selectCols +
                            " FROM " + viewName +
                            " WHERE Work_date >= @f AND Work_date < @t AND ID_No IN (" + string.Join(",", ps) + ")" +
                            punchFilter;

                        cmd.CommandText = sql;

                        using (var da = new SqlDataAdapter(cmd)) da.Fill(result);
                    }
                }

                // একই ID + একই তারিখে একটি মাত্র রো রাখা
                DataTable unique = RemoveDuplicates(result, org ? "org_in_time" : "in_time", "out_time");

                // Attendance Type ফিল্টার ডুপ্লিকেট বাদ দেওয়ার পরে (নইলে Present দিনের বাড়তি Absent রো চলে আসত)
                if (!single && types.Count > 0)
                {
                    var wanted = new HashSet<string>(types.Select(x => x.Trim()), StringComparer.OrdinalIgnoreCase);
                    for (int i = unique.Rows.Count - 1; i >= 0; i--)
                        if (!wanted.Contains(Convert.ToString(unique.Rows[i]["att_status"]).Trim()))
                            unique.Rows.RemoveAt(i);
                }

                if (unique.Rows.Count > 0)
                    unique.DefaultView.Sort = "Work_date ASC, ID_No ASC";
                return unique.DefaultView.ToTable();
            }
        }

        // ================= Duplicate Remove =================
        // View থেকে একই ID + তারিখে একাধিক রো এলে একটি রাখা হয়:
        // ১) যে রো তে In/Out পাঞ্চ বেশি  ২) যেটি Absent নয়  ৩) যার In Time আগে
        // বাছাই করা রো তে In বা Out ফাঁকা থাকলে অন্য রো থেকে পূরণ হয়
        static DataTable RemoveDuplicates(DataTable dt, string inCol, string outCol)
        {
            DataTable clean = dt.Clone();
            if (dt.Rows.Count == 0) return clean;

            var groups = dt.Rows.Cast<DataRow>()
                .GroupBy(r => Convert.ToString(r["ID_No"]) + "|" +
                              Convert.ToDateTime(r["Work_date"]).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

            foreach (var g in groups)
            {
                List<DataRow> list = g
                    .OrderByDescending(r => (r[inCol] != DBNull.Value ? 1 : 0) + (r[outCol] != DBNull.Value ? 1 : 0))
                    .ThenBy(r => Convert.ToString(r["att_status"]).Trim().Equals("Absent", StringComparison.OrdinalIgnoreCase) ? 1 : 0)
                    .ThenBy(r => r[inCol] != DBNull.Value ? Convert.ToString(r[inCol]) : "~")
                    .ToList();

                clean.ImportRow(list[0]);
                DataRow best = clean.Rows[clean.Rows.Count - 1];

                foreach (string col in new[] { inCol, outCol })
                {
                    if (best[col] != DBNull.Value) continue;
                    DataRow other = list.FirstOrDefault(r => r[col] != DBNull.Value);
                    if (other != null) best[col] = other[col];
                }
            }
            return clean;
        }

        // ================= In Missing / Out Missing (Desktop: button6 / button7) =================
        protected void btnMissIn_Click(object sender, EventArgs e)
        {
            hfMode.Value = "in";
            LoadMissing("inp");
        }

        protected void btnMissOut_Click(object sender, EventArgs e)
        {
            hfMode.Value = "out";
            LoadMissing("outp");
        }

        // col = "inp" (In পাঞ্চ নেই) অথবা "outp" (Out পাঞ্চ নেই) — শুধু এই দুই ভ্যালুই আসে
        void LoadMissing(string col)
        {
            try
            {
                if (col != "inp" && col != "outp") return;

                DateTime from, till;
                if (!TryGetDates(out from, out till)) return;

                string[] ids = HRFilters.ParseIds(txtEmpIds.Text);
                if (ids.Length > HRFilters.MaxIds) { ShowError("Too many IDs (max " + HRFilters.MaxIds + ")."); return; }

                BindMissingRows(GetMissing(col, from, till, ids), col == "inp" ? "No In" : "No Out");
            }
            catch (Exception ex)
            {
                ShowError(Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
        }

        DataTable GetMissing(string col, DateTime from, DateTime till, string[] ids)
        {
            var result = new DataTable();
            using (SqlConnection con = conn.openConnection())
            {
                if (con.State != ConnectionState.Open) con.Open();

                List<long> empIds = GetEmpIds(con, ids);
                if (empIds.Count == 0) return result;

                for (int i = 0; i < empIds.Count; i += Chunk)
                {
                    var part = empIds.Skip(i).Take(Chunk).ToList();
                    using (var cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.CommandTimeout = 120;

                        var ps = new List<string>();
                        for (int k = 0; k < part.Count; k++)
                        {
                            string p = "@i" + k;
                            ps.Add(p);
                            cmd.Parameters.Add(p, SqlDbType.BigInt).Value = part[k];
                        }
                        cmd.Parameters.Add("@f", SqlDbType.DateTime).Value = from;
                        cmd.Parameters.Add("@t", SqlDbType.DateTime).Value = till.AddDays(1);

                        // সব রো আনা হচ্ছে; পাঞ্চ ফাঁকা কি না তা ডুপ্লিকেট বাদ দেওয়ার পরে দেখা হবে
                        cmd.CommandText =
                            "SELECT ID_No, Name, Designation, Work_date, " +
                            " CAST(in_time AS time) AS in_time, CAST(out_time AS time) AS out_time, att_status" +
                            " FROM View_Manual_Attendance_New " +
                            " WHERE Work_date >= @f AND Work_date < @t AND ID_No IN (" + string.Join(",", ps) + ")";

                        using (var da = new SqlDataAdapter(cmd)) da.Fill(result);
                    }
                }

                DataTable unique = RemoveDuplicates(result, "in_time", "out_time");

                // inp -> in_time ফাঁকা (In পাঞ্চ নেই), outp -> out_time ফাঁকা (Out পাঞ্চ নেই)
                string timeCol = col == "inp" ? "in_time" : "out_time";
                for (int i = unique.Rows.Count - 1; i >= 0; i--)
                    if (unique.Rows[i][timeCol] != DBNull.Value) unique.Rows.RemoveAt(i);

                if (unique.Rows.Count > 0)
                    unique.DefaultView.Sort = "Work_date ASC, ID_No ASC";
                return unique.DefaultView.ToTable();
            }
        }

        // ================= Grid Render =================
        void ShowError(string msg)
        {
            litGridRows.Text = "<tr><td colspan='10' class='text-center py-8 text-rose-600 text-xs'>" +
                               Server.HtmlEncode(msg) + "</td></tr>";
        }

        static string FmtTime(object o)
        {
            if (o == null || o == DBNull.Value) return "";
            if (o is TimeSpan)
                return DateTime.Today.Add((TimeSpan)o).ToString("hh:mm tt", CultureInfo.InvariantCulture);
            DateTime d;
            return DateTime.TryParse(Convert.ToString(o), out d)
                ? d.ToString("hh:mm tt", CultureInfo.InvariantCulture) : Convert.ToString(o);
        }

        static string Badge(string status)
        {
            string s = (status ?? "").Trim().ToLowerInvariant();
            string cls = "bg-slate-100 text-slate-600";
            if (s == "present") cls = "bg-emerald-100 text-emerald-700";
            else if (s == "absent") cls = "bg-rose-100 text-rose-700";
            else if (s == "late") cls = "bg-amber-100 text-amber-700";
            return "<span class='px-2 py-0.5 rounded-full text-[10px] font-semibold " + cls + "'>" +
                   System.Web.HttpUtility.HtmlEncode(status) + "</span>";
        }

        void BindRows(DataTable dt)
        {
            // Show ও Org কোয়ারির কলামের নাম আলাদা, তাই কলাম আছে কি না দেখে নেওয়া হচ্ছে
            bool hasOrgIn = dt.Columns.Contains("org_in_time");
            bool hasOrgOt = dt.Columns.Contains("OT_Hours");

            var sb = new StringBuilder();
            foreach (DataRow r in dt.Rows)
            {
                string id = Convert.ToString(r["ID_No"]);
                DateTime wd = Convert.ToDateTime(r["Work_date"]);
                // key = ID|yyyy-MM-dd  (Save/Delete এ Request.Form থেকে পড়া হবে)
                string key = Server.HtmlEncode(id + "|" + wd.ToString("yyyy-MM-dd"));

                string ot = hasOrgOt ? Convert.ToString(r["OT_Hours"]) : Convert.ToString(r["General_OT"]);

                sb.Append("<tr>");
                sb.Append("<td class='text-center'><input type='checkbox' name='rowChk' checked class='row-checkbox rounded w-4 h-4 cursor-pointer' value='" + key + "' /></td>");
                sb.Append("<td class='font-medium text-slate-700'>" + Server.HtmlEncode(id) + "</td>");
                sb.Append("<td>" + Server.HtmlEncode(Convert.ToString(r["Name"])) + "</td>");
                sb.Append("<td>" + Server.HtmlEncode(Convert.ToString(r["Designation"])) + "</td>");
                sb.Append("<td>" + wd.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) + "</td>");
                sb.Append("<td>" + FmtTime(hasOrgIn ? r["org_in_time"] : r["in_time"]) + "</td>");
                sb.Append("<td>" + FmtTime(r["out_time"]) + "</td>");
                sb.Append("<td>" + Badge(Convert.ToString(r["att_status"])) + "</td>");
                sb.Append("<td>" + Server.HtmlEncode(Convert.ToString(r["Late_min"])) + "</td>");
                sb.Append("<td>" + Server.HtmlEncode(ot) + "</td>");
                sb.Append("</tr>");
            }
            if (dt.Rows.Count == 0)
                sb.Append("<tr><td colspan='10' class='text-center py-8 text-slate-400 text-xs'>No matching records found for the selected criteria.</td></tr>");
            litGridRows.Text = sb.ToString();
        }

        // In Missing / Out Missing লিস্ট: Desktop এর মতো টিক ছাড়া (ইউজার নিজে বা All বাটনে সিলেক্ট করবে)
        void BindMissingRows(DataTable dt, string tag)
        {
            var sb = new StringBuilder();
            foreach (DataRow r in dt.Rows)
            {
                string id = Convert.ToString(r["ID_No"]);
                DateTime wd = Convert.ToDateTime(r["Work_date"]);
                string key = Server.HtmlEncode(id + "|" + wd.ToString("yyyy-MM-dd"));

                sb.Append("<tr>");
                sb.Append("<td class='text-center'><input type='checkbox' name='rowChk' class='row-checkbox rounded w-4 h-4 cursor-pointer' value='" + key + "' /></td>");
                sb.Append("<td class='font-medium text-slate-700'>" + Server.HtmlEncode(id) + "</td>");
                sb.Append("<td>" + Server.HtmlEncode(Convert.ToString(r["Name"])) + "</td>");
                sb.Append("<td>" + Server.HtmlEncode(Convert.ToString(r["Designation"])) + "</td>");
                sb.Append("<td>" + wd.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) + "</td>");
                sb.Append("<td></td>");
                sb.Append("<td></td>");
                sb.Append("<td>" + Badge(tag) + "</td>");
                sb.Append("<td></td>");
                sb.Append("<td></td>");
                sb.Append("</tr>");
            }
            if (dt.Rows.Count == 0)
                sb.Append("<tr><td colspan='10' class='text-center py-8 text-slate-400 text-xs'>No matching records found for the selected criteria.</td></tr>");
            litGridRows.Text = sb.ToString();
        }

        // ================= Save / Delete =================
        protected void btnSave_Click(object sender, EventArgs e) { Execute(false); }
        protected void btnDelete_Click(object sender, EventArgs e) { Execute(true); }

        // ================= Alt+O / Alt+S দিয়ে দেখানো লুকানো বাটন =================
        // Original punch (org) কোয়ারি অনুযায়ী ডাটা দেখায়; ফিল্টার Show বাটনের মতোই
        protected void btnOrg_Click(object sender, EventArgs e)
        {
            hfMode.Value = "";
            LoadGrid(true);
        }

        void Execute(bool isDelete)
        {
            try
            {
                string[] keys = Request.Form.GetValues("rowChk");
                if (keys == null || keys.Length == 0) { Alert("কমপক্ষে একটি রো সিলেক্ট করুন।"); Reload(); return; }

                // Delete এ In/Out/Time/Full Night কিছুই লাগে না: In ও Out দুটোই Delete হয়
                bool useIn = isDelete || chkIn.Checked;
                bool useOut = isDelete || chkOut.Checked;
                bool fullNight = !isDelete && chkFullNight.Checked;

                if (!useIn && !useOut) { Alert("In অথবা Out টিক দিন।"); Reload(); return; }

                TimeSpan tIn = TimeSpan.Zero, tOut = TimeSpan.Zero;
                if (!isDelete && useIn && !TimeSpan.TryParse(txtInTime.Text, CultureInfo.InvariantCulture, out tIn))
                { Alert("In Time সঠিক নয়।"); Reload(); return; }
                if (!isDelete && useOut && !TimeSpan.TryParse(txtOutTime.Text, CultureInfo.InvariantCulture, out tOut))
                { Alert("Out Time সঠিক নয়।"); Reload(); return; }

                long userId = HRFilters.UserCode;
                if (userId == 0) { Alert("Session শেষ হয়ে গেছে, আবার Login করুন।"); return; }

                // Key পার্স
                var rows = new List<KeyValuePair<long, DateTime>>();
                foreach (string k in keys)
                {
                    string[] p = k.Split('|');
                    long id; DateTime d;
                    if (p.Length == 2 && long.TryParse(p[0], out id) &&
                        DateTime.TryParseExact(p[1], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
                        rows.Add(new KeyValuePair<long, DateTime>(id, d));
                }
                if (rows.Count == 0) { Alert("সিলেক্ট করা রো পড়া যায়নি।"); Reload(); return; }

                // Punch_Time হিসেবে 1900-01-01 + সময় (Desktop এর "hh:mm tt" স্ট্রিং কনভার্সনের সমতুল্য)
                DateTime baseDate = new DateTime(1900, 1, 1);
                DateTime punchIn = baseDate.Add(tIn);
                DateTime punchOut = baseDate.Add(tOut);

                int ok = 0;
                int pending = 0;   // Approval এর অপেক্ষায় থাকা Delete request
                var fails = new List<string>();

                using (SqlConnection con = conn.openConnection())
                {
                    if (con.State != ConnectionState.Open) con.Open();

                    // ---- Lock check: সিলেক্ট করা সব মাসের জন্য ----
                    foreach (var ym in rows.Select(r => new DateTime(r.Value.Year, r.Value.Month, 1)).Distinct())
                    {
                        if (IsLocked(con, ym))
                        {
                            Alert("This Month Lock: " + ym.ToString("MMM-yyyy", CultureInfo.InvariantCulture));
                            Reload();
                            return;
                        }
                    }

                    string proc = isDelete ? "Pro_Manual_attendance_Delete" : "Pro_Manual_attendance_New";
                    foreach (var r in rows)
                    {
                        try
                        {
                            using (var cmd = new SqlCommand(proc, con))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.CommandTimeout = 120;
                                cmd.Parameters.Add("@ID_No", SqlDbType.BigInt).Value = r.Key;
                                cmd.Parameters.Add("@From_Date", SqlDbType.DateTime).Value = r.Value;
                                cmd.Parameters.Add("@Punch_Time", SqlDbType.DateTime).Value = punchIn;
                                cmd.Parameters.Add("@Punch_Time2", SqlDbType.DateTime).Value = punchOut;
                                cmd.Parameters.Add("@in", SqlDbType.Bit).Value = useIn;
                                cmd.Parameters.Add("@out", SqlDbType.Bit).Value = useOut;
                                cmd.Parameters.Add("@full_night", SqlDbType.Bit).Value = fullNight;
                                cmd.Parameters.Add("@user_ID", SqlDbType.BigInt).Value = userId;
                                cmd.ExecuteNonQuery();
                                ok++;   // exception না হলেই সফল (proc এ NOCOUNT থাকলে return value -1 আসে)
                            }
                            if (isDelete)
                            {
                                using (var count = new SqlCommand(
                                    "SELECT COUNT(*) FROM Manual_Attendance_Data_Delete_History " +
                                    "WHERE ID_No = @id AND Work_Date = @d AND Operation_Status = 0", con))
                                {
                                    count.Parameters.Add("@id", SqlDbType.BigInt).Value = r.Key;
                                    count.Parameters.Add("@d", SqlDbType.DateTime).Value = r.Value;
                                    pending += Convert.ToInt32(count.ExecuteScalar());
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            fails.Add(r.Key + " (" + r.Value.ToString("dd-MMM") + "): " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
                        }
                    }
                }

                string what = isDelete ? "Delete" : "Save";
                string msg = what + " সফল: " + ok + " টি রো";
                if (isDelete)
                    msg = pending > 0
                        ? "Delete request জমা আছে: " + pending + " টি।\nAttendance Delete Approval পেজে Confirm করলে ডাটা ডিলেট হবে।"
                        : "Approval এর অপেক্ষায় কোনো request নেই। আগে Confirm করা হয়ে থাকলে Approval পেজে Approved লিস্ট দেখুন।";
                if (fails.Count > 0)
                    msg += "\nব্যর্থ: " + fails.Count + " টি\n" + string.Join("\n", fails.Take(5));
                Alert(msg);

                Reload();   // ফিল্টার ViewState এ আছে, তাই একই ডাটা রিফ্রেশ হবে
            }
            catch (Exception ex)
            {
                Alert(Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
        }

        static bool IsLocked(SqlConnection con, DateTime monthStart)
        {
            using (var cmd = new SqlCommand(
                "SELECT * FROM Lock_Months WHERE DATEPART(MONTH,Lock_Month)=@m AND DATEPART(YEAR,Lock_Month)=@y", con))
            {
                cmd.Parameters.Add("@m", SqlDbType.Int).Value = monthStart.Month;
                cmd.Parameters.Add("@y", SqlDbType.Int).Value = monthStart.Year;
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        if (Convert.ToString(r[5]) == "Lock") return true;   // Desktop এর মতোই কলাম index 5
                }
            }
            return false;
        }

        void Alert(string msg)
        {
            string js = "alert(" + new JavaScriptSerializer().Serialize(msg) + ");";
            ClientScript.RegisterStartupScript(GetType(), "msg", js, true);
        }
    }
}