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
    public partial class ProductionPlanning : System.Web.UI.Page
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
                using (var da = new SqlDataAdapter(cmd))
                {
                    var ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
            }
        }

        private static List<Dictionary<string, object>> Rows(DataTable dt)
        {
            var list = new List<Dictionary<string, object>>();
            foreach (DataRow r in dt.Rows)
            {
                var d = new Dictionary<string, object>();
                foreach (DataColumn c in dt.Columns)
                    d[c.ColumnName] = r[c] == DBNull.Value ? null : r[c];
                list.Add(d);
            }
            return list;
        }

        private static Dictionary<string, object> FirstRow(DataTable dt)
        {
            var rows = Rows(dt);
            return rows.Count > 0 ? rows[0] : null;
        }

        private static DateTime ParseDate(string s, string name)
        {
            DateTime d;
            if (!DateTime.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
                throw new Exception(name + " is not a valid date.");
            return d;
        }

        // ---------------- DTO ----------------
        public class ProcessDto
        {
            public string Name { get; set; }
            public string Machine { get; set; }
            public string Capacity { get; set; }
            public int Qty { get; set; }
        }

        // ফর্মে কোনো দিনের Hour / OP / HP হাতে বদলালে (শুধু ঐ Plan এর জন্য)
        public class DayDto
        {
            public string Date { get; set; }
            public decimal Hour { get; set; }
            public int OP { get; set; }
            public int HP { get; set; }
            public bool Manual { get; set; }
        }

        public class PlanDto
        {
            public int PlanId { get; set; }
            public int PoId { get; set; }
            public string PlanDate { get; set; }
            public int LineId { get; set; }
            public string Priority { get; set; }
            public int PlannedQty { get; set; }
            public string StartDate { get; set; }
            public decimal SMV { get; set; }
            public int OP { get; set; }
            public int HP { get; set; }
            public decimal StartEff { get; set; }
            public decimal EffStep { get; set; }
            public decimal TargetEff { get; set; }
            public decimal MatRequired { get; set; }
            public decimal MatAvailable { get; set; }
            public string MatStatus { get; set; }
            public string Remarks { get; set; }
            public List<ProcessDto> Processes { get; set; }
            public List<DayDto> Days { get; set; }
        }

        private static string DayXml(List<DayDto> days)
        {
            var xml = new XElement("rows");
            if (days != null)
                foreach (var d in days)
                {
                    if (!d.Manual) continue;
                    xml.Add(new XElement("r",
                        new XAttribute("d", d.Date),
                        new XAttribute("h", d.Hour.ToString(CultureInfo.InvariantCulture)),
                        new XAttribute("o", d.OP),
                        new XAttribute("p", d.HP)));
                }
            return xml.ToString();
        }

        // ---------------- WEB METHODS ----------------
        [WebMethod(EnableSession = true)]
        public static object GetLookups()
        {
            DataSet ds = Run("dbo.sp_ProdPlan_Lookups");
            return new { buyers = Rows(ds.Tables[0]), floors = Rows(ds.Tables[1]), lines = Rows(ds.Tables[2]) };
        }

        [WebMethod(EnableSession = true)]
        public static object GetOrders()
        {
            return Rows(Run("dbo.sp_ProdPlan_OrderList").Tables[0]);
        }

        [WebMethod(EnableSession = true)]
        public static object GetOrder(int poId)
        {
            DataSet ds = Run("dbo.sp_ProdPlan_GetOrder", new SqlParameter("@PoId", poId));
            return new { order = FirstRow(ds.Tables[0]), plans = Rows(ds.Tables[1]) };
        }

        [WebMethod(EnableSession = true)]
        public static object GetPlan(int planId)
        {
            DataSet ds = Run("dbo.sp_ProdPlan_Get", new SqlParameter("@PlanId", planId));
            return new { plan = FirstRow(ds.Tables[0]), processes = Rows(ds.Tables[1]), days = Rows(ds.Tables[2]) };
        }

        // সেভের আগে দিন-ভিত্তিক হিসাব দেখা (Learning Curve + Calendar)
        [WebMethod(EnableSession = true)]
        public static object PreviewDays(int lineId, string startDate, int qty, decimal smv, int op, int hp,
                                         decimal startEff, decimal effStep, decimal targetEff, List<DayDto> days)
        {
            var ps = new List<SqlParameter>
            {
                new SqlParameter("@LineId", lineId),
                new SqlParameter("@StartDate", ParseDate(startDate, "Start Date")),
                new SqlParameter("@Qty", qty),
                new SqlParameter("@SMV", smv),
                new SqlParameter("@OP", op),
                new SqlParameter("@HP", hp),
                new SqlParameter("@StartEff", startEff),
                new SqlParameter("@EffStep", effStep),
                new SqlParameter("@TargetEff", targetEff),
                new SqlParameter("@DayXml", SqlDbType.Xml) { Value = DayXml(days) }
            };
            return Rows(Run("dbo.sp_ProdPlan_Preview", ps.ToArray()).Tables[0]);
        }

        [WebMethod(EnableSession = true)]
        public static object GetGantt(string fromDate, string toDate, int buyerId, int floorId)
        {
            DataSet ds = Run("dbo.sp_ProdPlan_Gantt",
                new SqlParameter("@FromDate", ParseDate(fromDate, "From Date")),
                new SqlParameter("@ToDate", ParseDate(toDate, "To Date")),
                new SqlParameter("@BuyerId", buyerId),
                new SqlParameter("@FloorId", floorId));
            return new { lines = Rows(ds.Tables[0]), plans = Rows(ds.Tables[1]) };
        }

        // shift : null = প্রথমবার (ওভারল্যাপ হলে code=3 ফেরত আসবে), true = পরের Plan পিছিয়ে দিয়ে সেভ
        [WebMethod(EnableSession = true)]
        public static object SavePlan(PlanDto dto, bool? shift)
        {
            if (dto == null) throw new Exception("Invalid data.");

            var xml = new XElement("rows");
            if (dto.Processes != null)
                foreach (var p in dto.Processes)
                    xml.Add(new XElement("r",
                        new XAttribute("n", p.Name ?? ""), new XAttribute("m", p.Machine ?? ""),
                        new XAttribute("c", p.Capacity ?? ""), new XAttribute("q", p.Qty)));

            using (var con = GetConnection())
            using (var cmd = new SqlCommand("dbo.sp_ProdPlan_Save", con) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@PlanId", dto.PlanId);
                cmd.Parameters.AddWithValue("@PoId", dto.PoId);
                cmd.Parameters.AddWithValue("@PlanDate", ParseDate(dto.PlanDate, "Plan Date"));
                cmd.Parameters.AddWithValue("@LineId", dto.LineId);
                cmd.Parameters.AddWithValue("@Priority", dto.Priority ?? "normal");
                cmd.Parameters.AddWithValue("@PlannedQty", dto.PlannedQty);
                cmd.Parameters.AddWithValue("@StartDate", ParseDate(dto.StartDate, "Start Date"));
                cmd.Parameters.AddWithValue("@SMV", dto.SMV);
                cmd.Parameters.AddWithValue("@OP", dto.OP);
                cmd.Parameters.AddWithValue("@HP", dto.HP);
                cmd.Parameters.AddWithValue("@StartEff", dto.StartEff);
                cmd.Parameters.AddWithValue("@EffStep", dto.EffStep);
                cmd.Parameters.AddWithValue("@TargetEff", dto.TargetEff);
                cmd.Parameters.AddWithValue("@MatRequired", dto.MatRequired);
                cmd.Parameters.AddWithValue("@MatAvailable", dto.MatAvailable);
                cmd.Parameters.AddWithValue("@MatStatus", (object)dto.MatStatus ?? "Pending");
                cmd.Parameters.AddWithValue("@Remarks", (object)dto.Remarks ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UserId", CurrentUserId());
                cmd.Parameters.Add(new SqlParameter("@ProcessXml", SqlDbType.Xml) { Value = xml.ToString() });
                cmd.Parameters.Add(new SqlParameter("@DayXml", SqlDbType.Xml) { Value = DayXml(dto.Days) });
                cmd.Parameters.Add(new SqlParameter("@Shift", SqlDbType.Bit) { Value = shift.HasValue ? (object)shift.Value : DBNull.Value });

                var code = new SqlParameter("@ResultCode", SqlDbType.Int) { Direction = ParameterDirection.Output };
                var msg = new SqlParameter("@ResultMessage", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output };
                var newId = new SqlParameter("@NewPlanId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(code); cmd.Parameters.Add(msg); cmd.Parameters.Add(newId);

                if (con.State != ConnectionState.Open) con.Open();
                cmd.ExecuteNonQuery();

                return new
                {
                    code = Convert.ToInt32(code.Value),
                    message = Convert.ToString(msg.Value),
                    planId = newId.Value == DBNull.Value ? 0 : Convert.ToInt32(newId.Value)
                };
            }
        }

        [WebMethod(EnableSession = true)]
        public static object ChangeStatus(int planId, string action)
        {
            int newStatus;
            switch ((action ?? "").ToLowerInvariant())
            {
                case "submit": newStatus = 2; break;
                case "approve": newStatus = 3; break;
                case "create": newStatus = 4; break;
                case "cancel": newStatus = 5; break;
                default: throw new Exception("Unknown action.");
            }

            using (var con = GetConnection())
            using (var cmd = new SqlCommand("dbo.sp_ProdPlan_SetStatus", con) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@PlanId", planId);
                cmd.Parameters.AddWithValue("@NewStatus", (byte)newStatus);
                cmd.Parameters.AddWithValue("@UserId", CurrentUserId());
                var code = new SqlParameter("@ResultCode", SqlDbType.Int) { Direction = ParameterDirection.Output };
                var msg = new SqlParameter("@ResultMessage", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(code); cmd.Parameters.Add(msg);
                if (con.State != ConnectionState.Open) con.Open();
                cmd.ExecuteNonQuery();
                return new { code = Convert.ToInt32(code.Value), message = Convert.ToString(msg.Value) };
            }
        }

        [WebMethod(EnableSession = true)]
        public static object CancelOrderPlans(int poId)
        {
            using (var con = GetConnection())
            using (var cmd = new SqlCommand("dbo.sp_ProdPlan_CancelByPo", con) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddWithValue("@PoId", poId);
                cmd.Parameters.AddWithValue("@UserId", CurrentUserId());
                var code = new SqlParameter("@ResultCode", SqlDbType.Int) { Direction = ParameterDirection.Output };
                var msg = new SqlParameter("@ResultMessage", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(code); cmd.Parameters.Add(msg);
                if (con.State != ConnectionState.Open) con.Open();
                cmd.ExecuteNonQuery();
                return new { code = Convert.ToInt32(code.Value), message = Convert.ToString(msg.Value) };
            }
        }
    }
}
