using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Web.Services;
using System.Xml.Linq;
using Nexa_ERP.Connection;

namespace Nexa_ERP.Planning
{
    public partial class ProductionCalendar : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { }

        private static SqlConnection GetConnection()
        {
            return new DatabaseConnectionMerchandising().openConnection();
        }

        private static int CurrentUserId()
        {
            var s = HttpContext.Current.Session;
            int id;
            if (s != null && s["UserId"] != null && int.TryParse(s["UserId"].ToString(), out id)) return id;
            return 0;
        }

        private static DataSet Run(string sp, params SqlParameter[] ps)
        {
            using (var con = GetConnection())
            using (var cmd = new SqlCommand(sp, con) { CommandType = CommandType.StoredProcedure })
            {
                if (ps != null && ps.Length > 0) cmd.Parameters.AddRange(ps);
                using (var da = new SqlDataAdapter(cmd)) { var ds = new DataSet(); da.Fill(ds); return ds; }
            }
        }

        private static List<Dictionary<string, object>> Rows(DataTable dt)
        {
            var list = new List<Dictionary<string, object>>();
            foreach (DataRow r in dt.Rows)
            {
                var d = new Dictionary<string, object>();
                foreach (DataColumn c in dt.Columns) d[c.ColumnName] = r[c] == DBNull.Value ? null : r[c];
                list.Add(d);
            }
            return list;
        }

        private static DateTime ParseDate(string s, string name)
        {
            DateTime d;
            if (!DateTime.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
                throw new Exception(name + " is not a valid date.");
            return d;
        }

        public class CalDto
        {
            public string CalDate { get; set; }
            public bool IsHoliday { get; set; }
            public string HolidayType { get; set; }
            public string Remarks { get; set; }
            public decimal WorkHour { get; set; }
        }

        [WebMethod(EnableSession = true)]
        public static object GetLines()
        {
            return Rows(Run("dbo.sp_ProdPlan_Lookups").Tables[2]);
        }

        [WebMethod(EnableSession = true)]
        public static object GetYear(int year, bool generate, decimal hour, int weekOff)
        {
            if (generate)
                Run("dbo.sp_ProdCalendar_Generate", new SqlParameter("@Year", year),
                    new SqlParameter("@WorkHour", hour), new SqlParameter("@WeekOff", weekOff));
            return Rows(Run("dbo.sp_ProdCalendar_Get", new SqlParameter("@Year", year)).Tables[0]);
        }

        [WebMethod(EnableSession = true)]
        public static object SaveYear(List<CalDto> days)
        {
            if (days == null || days.Count == 0) throw new Exception("No data.");
            var xml = new XElement("rows");
            foreach (var d in days)
                xml.Add(new XElement("r",
                    new XAttribute("d", d.CalDate),
                    new XAttribute("hol", d.IsHoliday ? 1 : 0),
                    new XAttribute("t", d.HolidayType ?? ""),
                    new XAttribute("rem", d.Remarks ?? ""),
                    new XAttribute("h", (d.IsHoliday ? 0 : d.WorkHour).ToString(CultureInfo.InvariantCulture))));

            Run("dbo.sp_ProdCalendar_Save",
                new SqlParameter("@Xml", SqlDbType.Xml) { Value = xml.ToString() },
                new SqlParameter("@UserId", CurrentUserId()));
            return "Calendar saved.";
        }

        [WebMethod(EnableSession = true)]
        public static object ApplyLine(int lineId, string from, string to, decimal? hour, int op, int hp, bool setDefault)
        {
            if (lineId <= 0) throw new Exception("Select a line.");
            DataSet ds = Run("dbo.sp_ProdCalendarLine_Apply",
                new SqlParameter("@LineId", lineId),
                new SqlParameter("@From", ParseDate(from, "From")),
                new SqlParameter("@To", ParseDate(to, "To")),
                new SqlParameter("@WorkHour", hour.HasValue ? (object)hour.Value : DBNull.Value),
                new SqlParameter("@OP", op), new SqlParameter("@HP", hp),
                new SqlParameter("@SetDefault", setDefault));
            return "Applied. " + Convert.ToString(ds.Tables[0].Rows[0][0]) + " row(s) updated.";
        }
    }
}
