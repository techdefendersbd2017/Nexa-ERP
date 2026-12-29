using Nexa_ERP.Connection;
using Nexa_ERP.HRMPayroll.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Nexa_ERP.HRMPayroll
{
    public partial class HRMDashboard : System.Web.UI.Page
    {
        PayrollDB conn = new PayrollDB();

        const string AttendancePage = "~/HRMPayroll/HRMPayrollReports/AttendanceReport/AttendanceReportView.aspx";
        const string EmployeeListPage = "~/HRMPayroll/HRMPayrollReports/HRReports/ActiveEmployeeListReport.aspx";
        const string IncrementPage = "~/HRMPayroll/HRMPayrollReports/HRReports/ActiveEmployeeListLastIncrement.aspx";

        // @Today = নির্বাচিত তারিখ, @MonthStart / @MonthEnd = ঐ মাসের সীমা
        const string ActiveOnDate =
            "(Joining_Date IS NULL OR Joining_Date < DATEADD(day,1,@Today)) " +
            "AND (Resign_Status = 'Active' OR Resign_Date >= DATEADD(day,1,@Today))";
        const string SqlTotalEmployee = "SELECT COUNT(*) FROM Employee_information_new WHERE " + ActiveOnDate;

        const string NotHoliday =
            "ISNULL(LTRIM(RTRIM(CAST(a.Holiday AS nvarchar(50)))),'') IN ('','0','No','N/A','--')";
        const string SqlPresent =
            "SELECT COUNT(DISTINCT a.EMP_NO) FROM emp_Attendance a " +
            "WHERE CAST(a.Work_date AS date) = @Today AND a.att_status = 'Present' AND " + NotHoliday;
        const string SqlLate = SqlPresent + " AND ISNULL(TRY_CAST(a.Late_min AS decimal(18,2)), 0) > 0";
        const string SqlAbsent =
            "SELECT COUNT(DISTINCT a.EMP_NO) FROM emp_Attendance a " +
            "WHERE CAST(a.Work_date AS date) = @Today AND a.att_status = 'Absent' AND " + NotHoliday;
        const string SqlHoliday =
            // আগে: "SELECT COUNT(DISTINCT ID_no) FROM emp_Attendance " +
            "SELECT COUNT(DISTINCT EMP_NO) FROM emp_Attendance " +
            "WHERE CAST(Work_date AS date) = @Today AND att_status IN ('WO','FH','GH')";
        const string SqlLeave =
            // আগে: "SELECT COUNT(DISTINCT ID_no) FROM emp_Attendance " +
            "SELECT COUNT(DISTINCT EMP_NO) FROM emp_Attendance " +
            "WHERE CAST(Work_date AS date) = @Today AND att_status IN ('CL','SL','EL')";
        const string SqlIncrement =
            "SELECT COUNT(DISTINCT ID_No) FROM View_Increment_History WHERE Status_Name = 'Confirm' " +
            "AND Efective_Date >= @MonthStart AND Efective_Date < @MonthEnd";
        const string SqlNewJoin =
            "SELECT COUNT(*) FROM Employee_information_new " +
            "WHERE Joining_Date >= @MonthStart AND Joining_Date < @MonthEnd";
        const string SqlResign =
            "SELECT COUNT(*) FROM Employee_information_new WHERE Resign_Status = 'Resign' " +
            "AND Resign_Date >= @MonthStart AND Resign_Date < @MonthEnd";
        const string SqlLefty =
            "SELECT COUNT(*) FROM Employee_information_new WHERE Resign_Status = 'Left' " +
            "AND Resign_Date >= @MonthStart AND Resign_Date < @MonthEnd";

        const string SqlAtt7 =
            // আগে: "SELECT CAST(Work_date AS date) AS d, att_status, COUNT(DISTINCT ID_no) AS c FROM emp_Attendance " +
            "SELECT CAST(Work_date AS date) AS d, att_status, COUNT(DISTINCT EMP_NO) AS c FROM emp_Attendance " +
            "WHERE Work_date >= @From AND Work_date < @To AND att_status IN ('Present','Late','Absent') " +
            "GROUP BY CAST(Work_date AS date), att_status";
        const string SqlJoin6 =
            "SELECT YEAR(Joining_Date), MONTH(Joining_Date), COUNT(*) FROM Employee_information_new " +
            "WHERE Joining_Date >= @From AND Joining_Date < @To " +
            "GROUP BY YEAR(Joining_Date), MONTH(Joining_Date)";
        const string SqlResign6 =
            "SELECT YEAR(Resign_Date), MONTH(Resign_Date), COUNT(*) FROM Employee_information_new " +
            "WHERE Resign_Status = 'Resign' AND Resign_Date >= @From AND Resign_Date < @To " +
            "GROUP BY YEAR(Resign_Date), MONTH(Resign_Date)";
        const string SqlLefty6 =
            "SELECT YEAR(Resign_Date), MONTH(Resign_Date), COUNT(*) FROM Employee_information_new " +
            "WHERE Resign_Status = 'Left' AND Resign_Date >= @From AND Resign_Date < @To " +
            "GROUP BY YEAR(Resign_Date), MONTH(Resign_Date)";

        public string AttLabels = "[]";
        public string AttData = "[]";
        public string AttLateData = "[]";
        public string AttAbsentData = "[]";
        public string MonLabels = "[]";
        public string JoinData = "[]";
        public string ResignData = "[]";
        public string LeftyData = "[]";

        readonly StringBuilder errors = new StringBuilder();

        // ---------- তারিখ ----------
        static bool TryDate(string s, out DateTime d)
        {
            return DateTime.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d)
                   && d.Year >= 1900 && d.Year <= 9000;
        }

        static string Iso(DateTime d)
        {
            return d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        DateTime SelectedDate
        {
            get { DateTime d; return TryDate(txtDate.Text, out d) ? d : DateTime.Today; }
        }

        public string DateKey { get { return Iso(SelectedDate); } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            DateTime d;
            if (!TryDate(Request.QueryString["date"], out d)) d = DateTime.Today;
            txtDate.Text = Iso(d);

            CardReport card;
            if (Cards.TryGetValue(Request.QueryString["open"] ?? "", out card) && OpenReport(card))
                return;

            LoadDashboard();
        }

        protected void txtDate_TextChanged(object sender, EventArgs e)
        {
            txtDate.Text = DateKey;
            LoadDashboard();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            txtDate.Text = Iso(DateTime.Today);
            LoadDashboard();
        }

        // ---------- কার্ড -> রিপোর্ট ----------
        class CardReport
        {
            public int Rc;
            public string Ids;
            public string Url;
        }

        const string AttIds =
            "SELECT e.ID_no FROM dbo.emp_Attendance a " +
            "INNER JOIN dbo.Employee_information_new e ON a.EMP_NO = e.Emp_no " +
            "WHERE CAST(a.Work_date AS date) = @Today";
        const string EmpIds = "SELECT ID_no FROM dbo.Employee_information_new WHERE ";

        static readonly Dictionary<string, CardReport> Cards = new Dictionary<string, CardReport>(StringComparer.OrdinalIgnoreCase)
        {
            { "Present",   new CardReport { Rc = 900001, Ids = AttIds, Url = AttendancePage + "?report=Present" } },
            { "Late",      new CardReport { Rc = 900002, Ids = AttIds, Url = AttendancePage + "?report=Late" } },
            { "Absent",    new CardReport { Rc = 900003, Ids = AttIds, Url = AttendancePage + "?report=Absent" } },
            { "Holiday",   new CardReport { Rc = 900004, Ids = AttIds + " AND a.att_status IN ('WO','FH','GH')", Url = AttendancePage + "?report=AllStatus" } },
            { "Leave",     new CardReport { Rc = 900005, Ids = AttIds + " AND a.att_status IN ('CL','SL','EL')", Url = AttendancePage + "?report=AllStatus" } },
            { "TotalEmp",  new CardReport { Rc = 900006, Ids = EmpIds + ActiveOnDate, Url = EmployeeListPage + "?rpt=active" } },
            { "NewJoin",   new CardReport { Rc = 900007, Ids = EmpIds + "Joining_Date >= @MonthStart AND Joining_Date < @MonthEnd", Url = EmployeeListPage + "?rpt=newjoin" } },
            { "Resign",    new CardReport { Rc = 900008, Ids = EmpIds + "Resign_Status = 'Resign' AND Resign_Date >= @MonthStart AND Resign_Date < @MonthEnd", Url = EmployeeListPage + "?rpt=separation" } },
            { "Lefty",     new CardReport { Rc = 900009, Ids = EmpIds + "Resign_Status = 'Left' AND Resign_Date >= @MonthStart AND Resign_Date < @MonthEnd", Url = EmployeeListPage + "?rpt=separation" } },
            { "Increment", new CardReport { Rc = 900010, Ids = "SELECT ID_No AS ID_no FROM dbo.View_Increment_History WHERE Status_Name = 'Confirm' AND Efective_Date >= @MonthStart AND Efective_Date < @MonthEnd", Url = IncrementPage + "?type=increment" } }
        };

        static void AddDates(SqlCommand cmd, DateTime date)
        {
            DateTime monthStart = new DateTime(date.Year, date.Month, 1);
            cmd.Parameters.Add("@Today", SqlDbType.Date).Value = date;
            cmd.Parameters.Add("@MonthStart", SqlDbType.Date).Value = monthStart;
            cmd.Parameters.Add("@MonthEnd", SqlDbType.Date).Value = monthStart.AddMonths(1);
        }

        bool OpenReport(CardReport card)
        {
            long user = HRFilters.UserCode;
            if (user == 0)
            {
                errors.Append("• Report: User_Code পাওয়া যায়নি, আবার Login করুন।<br/>");
                return false;
            }

            DateTime date = SelectedDate;
            string sql =
                "SET XACT_ABORT ON; BEGIN TRAN; " +
                "DELETE FROM dbo.z_Test_ID WHERE User_ID = @u AND From_Code = @rc; " +
                "INSERT INTO dbo.z_Test_ID (ID_No, User_ID, From_Code) " +
                "SELECT DISTINCT x.ID_no, @u, @rc FROM (" + card.Ids + ") AS x; " +
                "COMMIT;";

            try
            {
                using (SqlConnection con = conn.openConnection())
                {
                    if (con.State != ConnectionState.Open) con.Open();
                    using (var cmd = new SqlCommand(sql, con))
                    {
                        cmd.CommandTimeout = 60;
                        cmd.Parameters.Add("@u", SqlDbType.BigInt).Value = user;
                        cmd.Parameters.Add("@rc", SqlDbType.BigInt).Value = card.Rc;
                        AddDates(cmd, date);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                errors.Append("• Report: ").Append(Server.HtmlEncode(Nexa_ERP.Security.ErrorHelper.Safe(ex))).Append("<br/>");
                return false;
            }

            DateTime monthStart = new DateTime(date.Year, date.Month, 1);
            Response.Redirect(card.Url + "&rc=" + card.Rc +
                              "&from=" + Iso(date) + "&till=" + Iso(date) +
                              "&jf=" + Iso(monthStart) +
                              "&jt=" + Iso(monthStart.AddMonths(1).AddDays(-1)));
            return true;
        }

        // ---------- ড্যাশবোর্ড ----------
        void LoadDashboard()
        {
            DateTime date = SelectedDate;
            lblToday.Text = date.ToString("dd MMM yyyy");
            lblMonth.Text = date.ToString("MMMM yyyy");

            try
            {
                using (SqlConnection con = conn.openConnection())
                {
                    if (con.State != ConnectionState.Open) con.Open();

                    lblTotalEmp.Text = Count(con, "Total Employee", SqlTotalEmployee, date);
                    lblPresent.Text = Count(con, "Total Present", SqlPresent, date);
                    lblLate.Text = Count(con, "Total Late", SqlLate, date);
                    lblAbsent.Text = Count(con, "Total Absent", SqlAbsent, date);
                    lblHoliday.Text = Count(con, "Total Holiday", SqlHoliday, date);
                    lblIncrement.Text = Count(con, "Increment", SqlIncrement, date);
                    lblLeave.Text = Count(con, "Total Leave", SqlLeave, date);
                    lblNewJoin.Text = Count(con, "New Join", SqlNewJoin, date);
                    lblResign.Text = Count(con, "Total Resign", SqlResign, date);
                    lblLefty.Text = Count(con, "Total Lefty", SqlLefty, date);

                    LoadCharts(con, date);
                }
            }
            catch (Exception ex)
            {
                errors.Append("• Connection: ").Append(Server.HtmlEncode(Nexa_ERP.Security.ErrorHelper.Safe(ex))).Append("<br/>");
            }

            if (errors.Length > 0)
            {
                pnlWarn.Visible = true;
                litWarn.Text = "<b>কিছু SQL চলেনি (Table/Column নাম ঠিক করুন):</b><br/>" + errors;
            }
        }

        string Count(SqlConnection con, string title, string sql, DateTime date)
        {
            try
            {
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.CommandTimeout = 60;
                    AddDates(cmd, date);
                    object r = cmd.ExecuteScalar();
                    return (r == null || r == DBNull.Value) ? "0" : Convert.ToInt32(r).ToString("N0");
                }
            }
            catch (Exception ex)
            {
                errors.Append("• ").Append(title).Append(": ").Append(Server.HtmlEncode(Nexa_ERP.Security.ErrorHelper.Safe(ex))).Append(Detail(con, ex)).Append("<br/>");
                return "0";
            }
        }

        // নতুন: কোন ডাটাবেস, কোন table/column পাওয়া যাচ্ছে না তা দেখায়
        string Detail(SqlConnection con, Exception ex)
        {
            string text = " [DB: " + con.Database + "]";
            var sql = ex as SqlException;
            // 207 = Invalid column name, 208 = Invalid object name
            if (sql != null && (sql.Number == 207 || sql.Number == 208))
                text += " " + sql.Message;
            return Server.HtmlEncode(text);
        }

        // ---------- চার্ট (নির্বাচিত তারিখ পর্যন্ত) ----------
        void LoadCharts(SqlConnection con, DateTime date)
        {
            var ci = CultureInfo.InvariantCulture;
            DateTime attFrom = date.AddDays(-6);
            var attMap = new Dictionary<string, int>();
            try
            {
                using (var cmd = new SqlCommand(SqlAtt7, con))
                {
                    cmd.CommandTimeout = 60;
                    cmd.Parameters.Add("@From", SqlDbType.Date).Value = attFrom;
                    cmd.Parameters.Add("@To", SqlDbType.Date).Value = date.AddDays(1);
                    using (var rd = cmd.ExecuteReader())
                        while (rd.Read())
                            attMap[Convert.ToDateTime(rd[0]).ToString("yyyyMMdd") + "|" + Convert.ToString(rd[1]).Trim().ToLowerInvariant()] = Convert.ToInt32(rd[2]);
                }
            }
            catch (Exception ex)
            {
                errors.Append("• Attendance 7 Days: ").Append(Server.HtmlEncode(Nexa_ERP.Security.ErrorHelper.Safe(ex))).Append(Detail(con, ex)).Append("<br/>");
            }

            var days = Enumerable.Range(0, 7).Select(i => attFrom.AddDays(i)).ToList();
            Func<string, List<int>> series = status => days.Select(d =>
            {
                int v;
                return attMap.TryGetValue(d.ToString("yyyyMMdd") + "|" + status, out v) ? v : 0;
            }).ToList();

            AttLabels = ToJson(days.Select(d => d.ToString("dd MMM", ci)));
            AttData = ToJson(series("present"));
            AttLateData = ToJson(series("late"));
            AttAbsentData = ToJson(series("absent"));

            DateTime monthStart = new DateTime(date.Year, date.Month, 1);
            DateTime monFrom = monthStart.AddMonths(-5);
            DateTime monTo = monthStart.AddMonths(1);
            MonLabels = ToJson(Enumerable.Range(0, 6).Select(i => monFrom.AddMonths(i).ToString("MMM yy", ci)));

            JoinData = ToJson(MonthlySeries(con, "Join 6 Months", SqlJoin6, monFrom, monTo));
            ResignData = ToJson(MonthlySeries(con, "Resign 6 Months", SqlResign6, monFrom, monTo));
            LeftyData = ToJson(MonthlySeries(con, "Lefty 6 Months", SqlLefty6, monFrom, monTo));
        }

        List<int> MonthlySeries(SqlConnection con, string title, string sql, DateTime from, DateTime to)
        {
            var map = new Dictionary<int, int>();
            try
            {
                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.CommandTimeout = 60;
                    cmd.Parameters.Add("@From", SqlDbType.Date).Value = from;
                    cmd.Parameters.Add("@To", SqlDbType.Date).Value = to;
                    using (var rd = cmd.ExecuteReader())
                        while (rd.Read())
                            map[Convert.ToInt32(rd[0]) * 100 + Convert.ToInt32(rd[1])] = Convert.ToInt32(rd[2]);
                }
            }
            catch (Exception ex)
            {
                errors.Append("• ").Append(title).Append(": ").Append(Server.HtmlEncode(Nexa_ERP.Security.ErrorHelper.Safe(ex))).Append("<br/>");
            }

            var result = new List<int>();
            for (int i = 0; i < 6; i++)
            {
                DateTime m = from.AddMonths(i);
                int v;
                result.Add(map.TryGetValue(m.Year * 100 + m.Month, out v) ? v : 0);
            }
            return result;
        }

        static string ToJson(IEnumerable<int> list)
        {
            return "[" + string.Join(",", list.Select(x => x.ToString(CultureInfo.InvariantCulture))) + "]";
        }

        static string ToJson(IEnumerable<string> list)
        {
            return "[" + string.Join(",", list.Select(x => "\"" + x.Replace("\"", "") + "\"")) + "]";
        }
    }
}