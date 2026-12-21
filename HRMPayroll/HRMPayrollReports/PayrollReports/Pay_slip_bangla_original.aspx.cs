using Nexa_ERP.Connection;
using Nexa_ERP.HRMPayroll.Common;
using Nexa_ERP.HRMPayroll.HRMPayrollReports.HRReports;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;

namespace Nexa_ERP.HRMPayroll.HRMPayrollReports.PayrollReports
{
    // প্রতি পৃষ্ঠায় ৩ জন: বামে অফিস কপি, ডানে শ্রমিক কপি
    public partial class Pay_slip_bangla_original : System.Web.UI.Page
    {
        PayrollDB conn = new PayrollDB();
        DataTable data;            // Export এর জন্য
        DateTime reportMonth;
        static readonly CultureInfo CI = CultureInfo.InvariantCulture;
        static readonly string[] BnMonths = { "জানুয়ারি", "ফেব্রুয়ারি", "মার্চ", "এপ্রিল", "মে", "জুন", "জুলাই", "আগস্ট", "সেপ্টেম্বর", "অক্টোবর", "নভেম্বর", "ডিসেম্বর" };
        const int PerPage = 3;

        // Gender কলামের নাম আপনার টেবিলে ভিন্ন হলে এখানে বদলান
        const string GenderColumn = "e.Gender";

        bool compliance;

        protected void Page_Load(object sender, EventArgs e)
        {
            compliance = (Request.QueryString["rn"] ?? "").IndexOf("compliance", StringComparison.OrdinalIgnoreCase) >= 0;

            long rc;
            if (!long.TryParse(Request.QueryString["rc"], out rc))
            {
                Msg("রিপোর্ট ব্যাচ নম্বর (rc) পাওয়া যায়নি। Payroll_Reports পেজ থেকে রিপোর্ট খুলুন।");
                return;
            }

            DateTime from;
            if (!DateTime.TryParseExact(Request.QueryString["from"] ?? "", "yyyy-MM-dd", CI, DateTimeStyles.None, out from))
                from = DateTime.Today;

            try
            {
                DataTable dt;
                try { dt = LoadData(rc, from, GenderColumn); }
                catch (SqlException ex)
                {
                    if (ex.Number != 207) throw;          // 207 = Invalid column name
                    dt = LoadData(rc, from, "''");       // Gender ছাড়া
                }

                if (dt.Rows.Count == 0) Msg("এই মাসের কোনো বেতন তথ্য পাওয়া যায়নি।");
                else
                {
                    data = dt;
                    reportMonth = from;
                    litReport.Text = Build(dt, from);
                }
            }
            catch (Exception ex)
            {
                Msg("ডাটা লোড ব্যর্থ: " + ex.Message);
            }
        }

        DataTable LoadData(long rc, DateTime from, string gender)
        {
            string sql = @"
SELECT e.ID_no, e.Name, e.Bangla_name, e.Joining_Date, " + gender + @" AS Gender,
       g.Designation_Bangla, g.Desigation_name, g.Grade, s.Section_bangla_Name, s.Section_Name, d.Department_Name,
       c.Company_Name, c.Conmany_Bangla, c.Address, c.Bangla_Address, p.*
FROM Employee_information_new e
INNER JOIN Salary_Sheet_Information p ON e.ID_no = p.ID_no
INNER JOIN Seperation_Status st ON p.Employee_Status = st.Seperation_Code
INNER JOIN TB_Department d ON p.Dempartment_Code = d.Department_Code
INNER JOIN TB_Section s ON p.Section_Code = s.Section_Code
INNER JOIN TB_Line l ON p.Line_Code = l.Line_Code
INNER JOIN TB_Designation g ON p.Designation_Code = g.Designation_Code
INNER JOIN Employee_information_With_Code w ON e.ID_no = w.ID_no
INNER JOIN TB_Company c ON w.Company_Code = c.Company_Code
INNER JOIN z_Test_ID z ON e.ID_no = z.ID_No
INNER JOIN TB_Catagory ct ON p.Catagory_Code = ct.Catagory_Code
WHERE z.User_ID = @u AND z.From_Code = @rc
  AND TRY_CAST(p.Years AS int) = @y AND TRY_CAST(p.Months AS int) = @m";

            using (SqlConnection con = conn.openConnection())
            {
                if (con.State != ConnectionState.Open) con.Open();
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.CommandTimeout = 120;
                    cmd.Parameters.Add("@u", SqlDbType.BigInt).Value = HRFilters.UserCode;
                    cmd.Parameters.Add("@rc", SqlDbType.BigInt).Value = rc;
                    cmd.Parameters.Add("@y", SqlDbType.Int).Value = from.Year;
                    cmd.Parameters.Add("@m", SqlDbType.Int).Value = from.Month;
                    var dt = new DataTable();
                    using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
                    return dt;
                }
            }
        }

        // স্লিপ ও Export দুটোতেই একই ক্রম: সেকশন, তারপর আইডি
        static List<DataRow> Sorted(DataTable dt)
        {
            return dt.Rows.Cast<DataRow>()
                .OrderBy(r => Pick(r, "Section_bangla_Name", "Section_Name"))
                .ThenBy(r => { long x; return long.TryParse(S(r, "ID_no"), out x) ? x : long.MaxValue; })
                .ToList();
        }

        // PDF এ শুধু ইংরেজি অক্ষর চলে, তাই Export এ ইংরেজি কলাম ব্যবহার করা হয়েছে
        protected void Export_Click(object sender, EventArgs e)
        {
            if (data == null) return;

            var rows = Sorted(data).Select((r, i) => new AelRow
            {
                Sl = (i + 1).ToString(CI),
                IdNo = S(r, "ID_no"),
                Name = S(r, "Name"),
                Designation = S(r, "Desigation_name"),
                JoinDate = r["Joining_Date"] is DateTime ? ((DateTime)r["Joining_Date"]).ToString("dd-MMM-yyyy", CI) : S(r, "Joining_Date"),
                Department = S(r, "Department_Name"),
                Section = S(r, "Section_Name"),
                Gross = D(r, "New_Gross_Salary").ToString("N0", CI),
                GrossRaw = D(r, "New_Gross_Salary").ToString("0", CI)
            }).ToList();

            string company = S(data.Rows[0], "Company_Name");
            string title = "Salary List - " + reportMonth.ToString("MMMM yyyy", CI);
            string file = "Salary_List_" + reportMonth.ToString("yyyy_MM", CI);

            switch (((System.Web.UI.WebControls.Button)sender).CommandArgument)
            {
                case "pdf": AelExport.DownloadPdf(rows, company, title, file + ".pdf"); break;
                case "doc": AelExport.DownloadWord(rows, company, title, file + ".doc"); break;
                default: AelExport.DownloadExcel(rows, company, title, file + ".xls"); break;
            }
        }

        string Build(DataTable dt, DateTime from)
        {
            var rows = Sorted(dt);

            string month = BnMonths[from.Month - 1] + "-" + Bn(from.Year.ToString());
            string payDate = "";
            DateTime pd;
            if (DateTime.TryParseExact(Request.QueryString["pdate"] ?? "", "yyyy-MM-dd", CI, DateTimeStyles.None, out pd))
                payDate = Bn(pd.ToString("dd/MM/yyyy", CI));

            int pages = (rows.Count + PerPage - 1) / PerPage;
            var sb = new StringBuilder();
            for (int p = 0; p < pages; p++)
            {
                string pn = "Page " + (p + 1) + " of " + pages;
                sb.Append("<div class='pg'><div class='top'><span>").Append(pn)
                  .Append("</span><span class='pd'>প্রদানের তারিখঃ ").Append(payDate)
                  .Append("</span><span>").Append(pn).Append("</span></div>");

                for (int i = p * PerPage; i < Math.Min((p + 1) * PerPage, rows.Count); i++)
                    sb.Append("<div class='row'><div class='half'>").Append(Slip(rows[i], i + 1, month, false))
                      .Append("</div><div class='half'>").Append(Slip(rows[i], i + 1, month, true))
                      .Append("</div></div>");

                sb.Append("</div>");
            }
            return sb.ToString();
        }

        string Slip(DataRow r, int sl, string month, bool worker)
        {
            var w = new StringBuilder();      // colgroup
            var h1 = new StringBuilder();     // হেডার সারি ১
            var h2 = new StringBuilder();     // হেডার সারি ২ (ছুটি, কর্তন)
            var b = new StringBuilder();      // ডাটা সারি

            Action<double> col = x => w.Append("<col style='width:").Append(x.ToString(CI)).Append("%'/>");
            Action<double, string, string> V = (x, head, val) =>
            {
                col(x);
                h1.Append("<th rowspan='2'><span class='v'>").Append(head).Append("</span></th>");
                b.Append("<td><span class='v'>").Append(H(val)).Append("</span></td>");
            };
            Action<double, string, string> G = (x, head, val) =>
            {
                col(x);
                h2.Append("<th><span class='v'>").Append(head).Append("</span></th>");
                b.Append("<td><span class='v'>").Append(H(val)).Append("</span></td>");
            };

            V(4, "ক্রমিক নংঃ", Bn(sl.ToString()));
            col(8.5);
            h1.Append("<th rowspan='2'>নাম</th>");
            b.Append("<td class='nm'>").Append(H(Pick(r, "Bangla_name", "Name"))).Append("</td>");
            V(3, "কার্ড নংঃ", Bn(S(r, "ID_no")));
            V(2.8, "লিঙ্গ", Gender(S(r, "Gender")));
            V(2.8, "যোগদানের তারিখ", Bn(Dt(r, "Joining_Date")));
            V(2.4, "গ্রেড", Bn(S(r, "Grade")));
            V(5, "পদবী", Pick(r, "Designation_Bangla", "Desigation_name"));

            col(6.5);
            h1.Append("<th rowspan='2' class='stk'><div>বিস্তারিত</div><div>মূলবেতন</div><div>বাড়িভাড়া</div><div>অন্যান্য</div></th>");
            Stack(b, N(D(r, "Basic_Salary")), N(D(r, "House_Rant")),
                  N(D(r, "Medical_Allowance") + D(r, "Convance_Allowance") + D(r, "Food_Allowance")));

            V(2.6, "পূর্বের মোট বেতন", N(D(r, "Old_Gross_Salary")));
            V(2.6, "মোট মজুরী বৃদ্ধি", N(D(r, "Increment_Amount")));
            V(2.6, "বর্তমান মোট বেতন", N(D(r, "New_Gross_Salary")));

            h1.Append("<th colspan='8'>ছুটি</th>");
            G(2.3, "উৎসব ছুটি", N(D(r, "Festival_Holiday")));
            G(2.3, "নৈমিত্তিক", N(D(r, "Casual_Leave")));
            G(2.3, "অসুস্থতা", N(D(r, "Medival_Leave")));
            G(2.3, "ক্ষতিপূরণ মূলক", N(D(r, "Compansation_Leave")));
            G(2.3, "বিশেষ/ সাধারণ", N(D(r, "Special_Leave") + D(r, "General_Others_Leave")));
            G(2.3, "অর্জিত", N(D(r, "Earn_Leave")));
            G(2.3, "মাতৃত্ব", N(D(r, "Meternaty_Leave")));
            G(2.3, "সাপ্তাহিক", N(D(r, "Weekend_Leave")));

            V(2.4, "উপস্থিত", N(D(r, "Present_Days")));
            V(2.4, "বিলম্ব", N(D(r, "Late_Days")));
            V(2.4, "অনুপস্থিত", N(D(r, "Absent_Days")));
            V(2.4, "মোট দিন", N(D(r, "Total_Days")));
            V(2.8, "প্রদেয় টাকা", N(D(r, "Gross_Payable_Amount")));

            col(6.5);
            h1.Append("<th rowspan='2' class='stk'><div>ওভারটাইম</div><div>প্রতি ঘন্টা</div><div>মোট ঘন্টা</div><div>মোট টাকা</div></th>");
            long min = (long)Math.Round(Math.Truncate(D(r, "Extra_OT_Hours")) * 60m + D(r, "Extra_OT_Min"));
            Stack(b, Bn(D(r, "OT_Rate").ToString("0.00", CI)), Bn((min / 60) + ":" + (min % 60)), N(D(r, "Extra_OT_Amount")));

            V(2.6, "হাজিরা বোনাস", N(D(r, "Attendance_Bonus")));
            V(2.8, "মোট টাকা", N(D(r, compliance ? "Complicance_Grand_total" : "Grand_total")));

            h1.Append("<th colspan='").Append(worker ? 3 : 4).Append("'>কর্তন</th>");
            G(2.4, "অনুপস্থিত", N(D(r, "Absent_Deduction")));
            G(2.4, "লাঞ্চ", N(D(r, "Lanch_Deduction")));
            G(2.4, "অগ্রীম", N(D(r, "Salary_Advance_Deduction")));
            // PDF অনুযায়ী: অফিস কপিতে স্ট্যাম্প (কর্তনের ভেতরে), শ্রমিক কপিতে ট্যাক্স
            if (worker) V(2.4, "ট্যাক্স", N(D(r, "Tax_Deduction")));
            else G(2.4, "স্ট্যাম্প", N(D(r, "Stamp_Deduction")));

            decimal net = D(r, compliance ? "Compliance_Net_Payment" : "Net_Pay_Amount");
            V(3.6, "মোট প্রদেয় টাকা", Bn(net.ToString("N0", CI)));

            var s = new StringBuilder("<div class='slip'><div class='hd'><div><div class='co'>");
            s.Append(H(Pick(r, "Conmany_Bangla", "Company_Name"))).Append("</div><div class='ad'>")
             .Append(H(Pick(r, "Bangla_Address", "Address"))).Append("</div></div><div class='pay'>")
             .Append(IsBank(r) ? "ব্যাংক প্রদেয়" : "ক্যাশ প্রদেয়").Append("</div><div class='tt'>পে স্লিপ- ").Append(month)
             .Append("<div class='sec'>সেকশনঃ ").Append(H(Pick(r, "Section_bangla_Name", "Section_Name"))).Append("</div></div></div>");
            s.Append("<table><colgroup>").Append(w).Append("</colgroup><thead><tr>").Append(h1).Append("</tr><tr>").Append(h2)
             .Append("</tr></thead><tbody><tr>").Append(b).Append("</tr></tbody></table>");
            s.Append("<div class='sg'><span class='l'>কর্তৃপক্ষের স্বাক্ষর</span><span>")
             .Append(worker ? "শ্রমিক কপি" : "অফিস কপি").Append("</span><span class='l'>গ্রহীতার স্বাক্ষর</span></div></div>");
            return s.ToString();
        }

        static void Stack(StringBuilder b, params string[] v)
        {
            b.Append("<td class='stk'>");
            foreach (var x in v) b.Append("<div>").Append(x).Append("</div>");
            b.Append("</td>");
        }

        static string Gender(string g)
        {
            switch (g.ToLowerInvariant())
            {
                case "male": case "m": return "পুরুষ";
                case "female": case "f": return "মহিলা";
                default: return g;
            }
        }

        static bool IsBank(DataRow r)
        {
            string h = S(r, "Bank_Holder").ToLowerInvariant();
            if (h.Length == 0) return S(r, "Bank_Account_Number").Length > 0;
            return h == "1" || h == "true" || h == "yes" || h == "y" || h == "bank" || h == "হ্যাঁ";
        }

        static string S(DataRow r, string c)
        {
            return r[c] == DBNull.Value ? "" : Convert.ToString(r[c], CI).Trim();
        }

        static string Pick(DataRow r, string a, string b)
        {
            string v = S(r, a);
            return v.Length > 0 ? v : S(r, b);
        }

        static decimal D(DataRow r, string c)
        {
            decimal v;
            return decimal.TryParse(S(r, c), NumberStyles.Any, CI, out v) ? v : 0m;
        }

        static string Dt(DataRow r, string c)
        {
            return r[c] is DateTime ? ((DateTime)r[c]).ToString("dd-MM-yy", CI) : S(r, c);
        }

        static string N(decimal v) { return Bn(v.ToString("0.##", CI)); }
        static string H(string s) { return HttpUtility.HtmlEncode(s ?? ""); }

        static string Bn(string s)
        {
            return new string(s.Select(ch => ch >= '0' && ch <= '9' ? (char)('০' + (ch - '0')) : ch).ToArray());
        }

        void Msg(string text)
        {
            litReport.Text = "<div class='msg'>" + H(text) + "</div>";
        }
    }
}
