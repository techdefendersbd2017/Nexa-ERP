using Nexa_ERP.Connection;
using Nexa_ERP.HRMPayroll.Common;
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
    public partial class SectionWise_Salary_Summary : System.Web.UI.Page
    {
        PayrollDB conn = new PayrollDB();
        static readonly CultureInfo CI = CultureInfo.InvariantCulture;
        static readonly string[] BnMonths = { "জানুয়ারি", "ফেব্রুয়ারি", "মার্চ", "এপ্রিল", "মে", "জুন", "জুলাই", "আগস্ট", "সেপ্টেম্বর", "অক্টোবর", "নভেম্বর", "ডিসেম্বর" };

        // রিপোর্টের একেকটি যোগফল কলাম
        class Col
        {
            public string Head;
            public Func<DataRow, decimal> Value;
            public bool IsTime;        // মিনিট -> ঘন্টা:মিনিট
            public bool IsDeduction;

            public Col(string head, Func<DataRow, decimal> value, bool isTime = false, bool isDeduction = false)
            {
                Head = head;
                Value = value;
                IsTime = isTime;
                IsDeduction = isDeduction;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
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
                DataTable dt = LoadData(rc, from);
                if (dt.Rows.Count == 0) Msg("এই মাসের কোনো বেতন তথ্য পাওয়া যায়নি।");
                else litReport.Text = Build(dt, from);
            }
            catch (Exception ex)
            {
                Msg("ডাটা লোড ব্যর্থ: " + ex.Message);
            }
        }

        // পে স্লিপের একই JOIN ও ফিল্টার, যাতে দুই রিপোর্টের হিসাব মিলে
        DataTable LoadData(long rc, DateTime from)
        {
            string sql = @"
SELECT s.Section_bangla_Name, s.Section_Name,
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

        List<Col> Columns()
        {
            bool compliance = (Request.QueryString["rn"] ?? "").IndexOf("compliance", StringComparison.OrdinalIgnoreCase) >= 0;
            string total = compliance ? "Complicance_Grand_total" : "Grand_total";
            string net = compliance ? "Compliance_Net_Payment" : "Net_Pay_Amount";

            return new List<Col>
            {
                new Col("কর্মী সংখ্যা", r => 1),
                new Col("মূল বেতন", r => D(r, "Basic_Salary")),
                new Col("বাড়ি ভাড়া", r => D(r, "House_Rant")),
                new Col("অন্যান্য", r => D(r, "Medical_Allowance") + D(r, "Convance_Allowance") + D(r, "Food_Allowance")),
                new Col("মোট বেতন", r => D(r, "New_Gross_Salary")),
                new Col("প্রদেয় বেতন", r => D(r, "Gross_Payable_Amount")),
                new Col("ওটি ঘন্টা", r => Math.Truncate(D(r, "Extra_OT_Hours")) * 60m + D(r, "Extra_OT_Min"), isTime: true),
                new Col("ওটি টাকা", r => D(r, "Extra_OT_Amount")),
                new Col("হাজিরা বোনাস", r => D(r, "Attendance_Bonus")),
                new Col("মোট টাকা", r => D(r, total)),
                new Col("অনুপস্থিত", r => D(r, "Absent_Deduction"), isDeduction: true),
                new Col("লাঞ্চ", r => D(r, "Lanch_Deduction"), isDeduction: true),
                new Col("অগ্রীম", r => D(r, "Salary_Advance_Deduction"), isDeduction: true),
                new Col("স্ট্যাম্প", r => D(r, "Stamp_Deduction"), isDeduction: true),
                new Col("ট্যাক্স", r => D(r, "Tax_Deduction"), isDeduction: true),
                new Col("নিট প্রদেয়", r => D(r, net)),
                new Col("ব্যাংক", r => IsBank(r) ? D(r, net) : 0m),
                new Col("ক্যাশ", r => IsBank(r) ? 0m : D(r, net))
            };
        }

        string Build(DataTable dt, DateTime from)
        {
            var cols = Columns();
            var all = dt.Rows.Cast<DataRow>().ToList();
            var first = all[0];
            var sections = all.GroupBy(r => S(r, "Section_Code"))
                              .OrderBy(g => SectionName(g.First()))
                              .ToList();

            var sb = new StringBuilder("<div class='sheet'><div class='hd'><div class='co'>");
            sb.Append(H(Pick(first, "Conmany_Bangla", "Company_Name"))).Append("</div><div class='ad'>")
              .Append(H(Pick(first, "Bangla_Address", "Address"))).Append("</div><div class='tt'>সেকশন ভিত্তিক বেতন সারসংক্ষেপ - ")
              .Append(BnMonths[from.Month - 1]).Append(' ').Append(Bn(from.Year.ToString())).Append("</div></div>");

            // হেডার: কর্তন কলামগুলো এক গ্রুপে
            sb.Append("<table><thead><tr><th rowspan='2'>ক্রমিক</th><th rowspan='2'>সেকশন</th>");
            bool groupAdded = false;
            foreach (var c in cols)
            {
                if (!c.IsDeduction) sb.Append("<th rowspan='2'>").Append(c.Head).Append("</th>");
                else if (!groupAdded)
                {
                    sb.Append("<th colspan='").Append(cols.Count(x => x.IsDeduction)).Append("'>কর্তন</th>");
                    groupAdded = true;
                }
            }
            sb.Append("</tr><tr>");
            foreach (var c in cols.Where(x => x.IsDeduction))
                sb.Append("<th>").Append(c.Head).Append("</th>");
            sb.Append("</tr></thead><tbody>");

            int sl = 0;
            foreach (var g in sections)
            {
                sb.Append("<tr><td class='sl'>").Append(Bn((++sl).ToString()))
                  .Append("</td><td class='nm'>").Append(H(SectionName(g.First()))).Append("</td>");
                Cells(sb, cols, g);
                sb.Append("</tr>");
            }

            // সর্বমোট (tfoot না দিয়ে tbody-তে, যাতে শুধু শেষ পৃষ্ঠায় আসে)
            sb.Append("<tr class='total'><td class='nm' colspan='2'>সর্বমোট</td>");
            Cells(sb, cols, all);
            sb.Append("</tr></tbody></table>");

            sb.Append("<div class='sg'><span>প্রস্তুতকারী</span><span>এইচ.আর</span><span>হিসাব বিভাগ</span><span>অনুমোদনকারী</span></div></div>");
            return sb.ToString();
        }

        static void Cells(StringBuilder sb, List<Col> cols, IEnumerable<DataRow> rows)
        {
            foreach (var c in cols)
            {
                decimal v = rows.Sum(c.Value);
                if (c.IsTime)
                {
                    long min = (long)Math.Round(v);
                    sb.Append("<td class='time'>").Append(Bn((min / 60) + ":" + (min % 60).ToString("00"))).Append("</td>");
                }
                else sb.Append("<td>").Append(Bn(v.ToString("#,##0.##", CI))).Append("</td>");
            }
        }

        static string SectionName(DataRow r)
        {
            return Pick(r, "Section_bangla_Name", "Section_Name");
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