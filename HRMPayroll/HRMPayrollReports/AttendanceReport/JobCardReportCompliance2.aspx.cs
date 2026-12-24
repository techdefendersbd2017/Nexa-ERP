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
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.HRMPayroll.HRMPayrollReports.AttendanceReport
{
    public partial class JobCardReportCompliance2 : System.Web.UI.Page
    {
        PayrollDB conn = new PayrollDB();

        const string DateFormat = "dd-MM-yyyy";

        const string Sql =
            "SELECT e.ID_no, e.Name, e.Joining_Date, c.Company_Name, c.Address, e.Branch_Name, " +
            "       a.Work_date, a.in_time, a.out_time, a.att_status, a.org_in_time, a.org_out_time, " +
            "       a.Late_min, a.Early_min, a.Remarks, a.Holiday, a.OT_Hours, a.OT_Minits, " +
            "       sh.Shift_Name AS Shift, d.Department_Name AS Department, s.Section_Name AS Section, " +
            "       l.Line_Name AS Line, g.Desigation_name AS Designation, cat.Catagory_Name AS catagory, " +
            "       ec.Section_Code, e.Report_Type, a.General_OT, a.General_Min, " +
            "       sh.In_Time AS Shift_In, sh.Out_Time AS Shift_Out, a.Punch_Status, e.Resign_Status, " +
            "       a.Out_Time2, a.OT_Hour_10PM " +
            "FROM dbo.TB_Company c " +
            "INNER JOIN dbo.Employee_information_new e ON c.Company_Name = e.Company_Name " +
            "INNER JOIN dbo.emp_Attendance_Compliance a ON e.Emp_no = a.EMP_NO " +
            "INNER JOIN dbo.TB_Shift sh ON a.Shift_Code = sh.Shift_Code " +
            "INNER JOIN dbo.Employee_information_With_Code ec ON e.ID_no = ec.ID_no AND c.Company_Code = ec.Company_Code " +
            "INNER JOIN dbo.TB_Department d ON ec.Department_Code = d.Department_Code " +
            "INNER JOIN dbo.TB_Section s ON ec.Section_Code = s.Section_Code " +
            "INNER JOIN dbo.TB_Line l ON ec.Line_Code = l.Line_Code " +
            "INNER JOIN dbo.TB_Designation g ON ec.Designation_Code = g.Designation_Code " +
            "INNER JOIN dbo.TB_Catagory cat ON ec.Catagory_Code = cat.Catagory_Code " +
            "INNER JOIN dbo.z_Test_ID z ON e.ID_no = z.ID_No " +
            "WHERE z.User_ID = @u AND z.From_Code = @rc " +
            "  AND a.Work_date >= @from AND a.Work_date < DATEADD(day, 1, @till) " +
            "ORDER BY e.ID_no, a.Work_date";

        protected void Page_Load(object sender, EventArgs e)
        {
            long rc;
            if (!long.TryParse(Request.QueryString["rc"], out rc))
            {
                litReport.Text = "<div class=\"msg\">রিপোর্ট ব্যাচ (rc) পাওয়া যায়নি। Attendance Reports পেজ থেকে Report View চাপুন।</div>";
                return;
            }

            long userCode = HRFilters.UserCode;
            if (userCode == 0)
            {
                litReport.Text = "<div class=\"msg\">User_Code পাওয়া যায়নি (Session)। Login করে আবার চেষ্টা করুন।</div>";
                return;
            }

            DateTime from = ParseDate(Request.QueryString["from"]);
            DateTime till = ParseDate(Request.QueryString["till"]);
            if (till < from) { DateTime t = from; from = till; till = t; }

            DataTable dt;
            try { dt = Load(userCode, rc, from, till); }
            catch (Exception ex)
            {
                litReport.Text = "<div class=\"msg\">Error: " + Enc(Nexa_ERP.Security.ErrorHelper.Safe(ex)) + "</div>";
                return;
            }

            if (dt.Rows.Count == 0)
            {
                litReport.Text = "<div class=\"msg\">নির্বাচিত কর্মচারী ও তারিখের জন্য কোনো তথ্য পাওয়া যায়নি।</div>";
                litCount.Text = "0";
                return;
            }

            var sb = new StringBuilder();
            int emp = 0;
            foreach (var g in dt.AsEnumerable().GroupBy(r => Pick(r, "ID_no")))
            {
                RenderEmployee(sb, g.ToList());
                emp++;
            }

            litReport.Text = sb.ToString();
            litCount.Text = emp + " employee(s)";
        }

        DataTable Load(long user, long rc, DateTime from, DateTime till)
        {
            var dt = new DataTable();
            using (SqlConnection con = conn.openConnection())
            {
                if (con.State != ConnectionState.Open) con.Open();
                using (var cmd = new SqlCommand(Sql, con))
                {
                    cmd.CommandTimeout = 120;
                    cmd.Parameters.Add("@u", SqlDbType.BigInt).Value = user;
                    cmd.Parameters.Add("@rc", SqlDbType.BigInt).Value = rc;
                    cmd.Parameters.Add("@from", SqlDbType.DateTime).Value = from;
                    cmd.Parameters.Add("@till", SqlDbType.DateTime).Value = till;
                    using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
                }
            }
            return dt;
        }

        // ================= একজন কর্মীর পাতা =================
        static void RenderEmployee(StringBuilder sb, List<DataRow> rows)
        {
            DataRow f = rows[0];

            sb.Append("<section class=\"page\">");
            sb.Append("<div class=\"co\">" + Enc(Pick(f, "Company_Name")) + "</div>");
            sb.Append("<div class=\"ttl\">Employee Job Card</div>");

            DateTime jd;
            string join = "";
            if (f["Joining_Date"] is DateTime)
                join = ((DateTime)f["Joining_Date"]).ToString(DateFormat, CultureInfo.InvariantCulture);
            else if (DateTime.TryParse(Pick(f, "Joining_Date"), CultureInfo.InvariantCulture, DateTimeStyles.None, out jd))
                join = jd.ToString(DateFormat, CultureInfo.InvariantCulture);

            string shiftTime = ShiftTm(f["Shift_In"]) + " To " + ShiftTm(f["Shift_Out"]);

            sb.Append("<table class=\"info\">");
            sb.Append(Info("Employee ID", Pick(f, "ID_no"), "Department", Pick(f, "Department")));
            sb.Append(Info("Employee Name", Pick(f, "Name"), "Section", Pick(f, "Section")));
            sb.Append(Info("Designation", Pick(f, "Designation"), "Line", Pick(f, "Line")));
            sb.Append(Info("Joining Date", join, "Shift IN &amp; Out Time", shiftTime));
            sb.Append("</table>");

            sb.Append("<table class=\"rp\"><thead><tr><th>Work Date</th><th>Day</th><th>Working Shift</th><th>In Time</th>" +
                      "<th>Out Time</th><th>Late</th><th>OT</th><th>Status</th></tr></thead><tbody>");

            int present = 0, late = 0, absent = 0, wo = 0, gh = 0, fh = 0, cl = 0, sl = 0, ml = 0, el = 0, sp = 0, lwp = 0;
            int otTotalMin = 0;
            int earlyTotalMin = 0;

            foreach (DataRow r in rows)
            {
                DateTime wd = Convert.ToDateTime(r["Work_date"]);
                string st = Pick(r, "att_status");
                string holiday = Pick(r, "Holiday");
                bool isHol = holiday.Length > 0 && !new[] { "0", "No", "N/A", "--" }.Contains(holiday, StringComparer.OrdinalIgnoreCase);

                // General_OT (ঘণ্টা) + General_Min (মিনিট) => মোট মিনিট
                int otMin = (int)Math.Truncate(Dec(r["General_OT"])) * 60 + (int)Math.Truncate(Dec(r["General_Min"]));
                otTotalMin += otMin;

                // Early_min (মিনিট) যোগ হচ্ছে, NULL বা ঋণাত্মক হলে 0
                earlyTotalMin += Math.Max(0, (int)Math.Truncate(Dec(r["Early_min"])));

                string cls = "";
                switch (st.ToUpperInvariant())
                {
                    case "PRESENT": present++; cls = "pre"; break;
                    case "LATE": late++; cls = "late"; break;
                    case "ABSENT": absent++; cls = "abs"; break;
                    case "WO": wo++; cls = "wo"; break;
                    case "GH": gh++; cls = "wo"; break;
                    case "FH": fh++; cls = "wo"; break;
                    case "CL": cl++; break;
                    case "SL": sl++; break;
                    case "ML": ml++; break;
                    case "EL": el++; break;
                    case "SPL": sp++; break;
                    case "LWP": lwp++; break;
                    default: if (isHol) { gh++; cls = "wo"; } break;
                }

                string lateText = r["Late_min"] == DBNull.Value ? "" : Dec(r["Late_min"]).ToString("0", CultureInfo.InvariantCulture);

                sb.Append("<tr class=\"" + cls + "\">");
                sb.Append(Cell(wd.ToString(DateFormat, CultureInfo.InvariantCulture)));
                sb.Append(Cell(wd.ToString("ddd", CultureInfo.InvariantCulture)));
                sb.Append(Cell(Pick(r, "Shift")));
                sb.Append(Cell(Tm(r["in_time"])));
                sb.Append(Cell(Tm(r["out_time"])));
                sb.Append(Cell(lateText));
                sb.Append(Cell(HourMin(otMin)));
                sb.Append("<td class=\"c st\">" + Enc(st) + "</td>");
                sb.Append("</tr>");
            }
            sb.Append("</tbody></table>");

            sb.Append("<table class=\"sm\">");
            sb.Append("<tr>" + Sum("Total Days", rows.Count) + Sum("Present Days", present) + Sum("Late Days", late) + Sum("Absent Days", absent) + Sum("OT Hour", HourMin(otTotalMin)) + "</tr>");
            sb.Append("<tr>" + Sum("Weekend", wo) + Sum("General Holiday", gh) + Sum("Festival Holiday", fh) + Sum("Casual Leave", cl) + Sum("Sick Leave", sl) + "</tr>");
            sb.Append("<tr>" + Sum("Maternity Leave", ml) + Sum("Earn Leave", el) + Sum("Special Leave", sp) + Sum("Leave Without Pay", lwp) + Sum("Early Out Time", HourMin(earlyTotalMin)) + "</tr>");
            sb.Append("</table>");

            sb.Append("</section>");
        }

        static string Info(string l1, string v1, string l2, string v2)
        {
            return "<tr><td class=\"l\">" + l1 + "</td><td class=\"s\">:</td><td>" + Enc(v1) + "</td>" +
                   "<td class=\"l2\">" + l2 + "</td><td class=\"s\">:</td><td>" + Enc(v2) + "</td></tr>";
        }

        static string Cell(string value)
        {
            return "<td class=\"c\">" + Enc(value) + "</td>";
        }

        static string Sum(string label, object value)
        {
            return "<td class=\"l\">" + label + "</td><td class=\"s\">:</td><td class=\"v\">" + value + "</td>";
        }

        // ================= সাহায্যকারী =================

        // মোট মিনিট => ঘণ্টা.মিনিট (যেমন 179 => 2.59)
        static string HourMin(int totalMin)
        {
            return (totalMin / 60) + "." + (totalMin % 60).ToString("00");
        }

        static DateTime ParseDate(string s)
        {
            DateTime d;
            if (!string.IsNullOrWhiteSpace(s) &&
                (DateTime.TryParseExact(s.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d) ||
                 DateTime.TryParse(s.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out d)))
                return d.Date;
            return DateTime.Today;
        }

        static string Tm(object o)
        {
            if (o == null || o == DBNull.Value) return "";
            DateTime d;
            if (o is TimeSpan) d = DateTime.Today.Add((TimeSpan)o);
            else if (o is DateTime) d = (DateTime)o;
            else
            {
                string s = Convert.ToString(o).Trim();
                if (s.Length == 0) return "";
                if (!DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out d)) return s;
            }
            if (d.TimeOfDay == TimeSpan.Zero && d.Year <= 1900) return "";
            return d.ToString("hh:mmtt", CultureInfo.InvariantCulture);
        }

        // 08:00AM => 08AM
        static string ShiftTm(object o)
        {
            return Tm(o).Replace(":00", "");
        }

        static decimal Dec(object o)
        {
            if (o == null || o == DBNull.Value) return 0;
            decimal v;
            return decimal.TryParse(Convert.ToString(o), NumberStyles.Any, CultureInfo.InvariantCulture, out v) ? v : 0;
        }

        static string Pick(DataRow r, string col)
        {
            if (!r.Table.Columns.Contains(col) || r[col] == DBNull.Value) return "";
            return Convert.ToString(r[col]).Trim();
        }

        static string Enc(string s)
        {
            return HttpUtility.HtmlEncode(s ?? "");
        }
    }
}
