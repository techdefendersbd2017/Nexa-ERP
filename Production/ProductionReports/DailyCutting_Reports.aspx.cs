using Nexa_ERP.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;

namespace Nexa_ERP.Production.ProductionReports
{
    /// <summary>
    /// সরাসরি A4 ফরম্যাটের Cutting Report: Order Qty / Cutting Qty / Extra Cutting / Cutting Balance।
    ///
    /// * Order Qty  = PO এর Color অনুযায়ী POColorSize.Qty এর যোগফল (ফিল্টারের Buyer/Style/PO/Color অনুযায়ী)।
    /// * Cutting Qty = ওই PO/Color এর শেষ তারিখ (Till) পর্যন্ত সব Active Cutting Entry এর (Lay x Ratio যোগফল)।
    /// * Extra = Cutting - Order (ধনাত্মক হলে), Balance = Order - Cutting (ধনাত্মক হলে)।
    /// * যে PO তে নির্বাচিত তারিখের মধ্যে Cutting Entry আছে সেগুলো আসে; ফিল্টারে নির্দিষ্ট PO বাছলে সেটি
    ///   Cutting না থাকলেও আসে (শুধু Order Qty দেখাতে)।
    ///
    /// URL প্যারামিটার (ফিল্টার পেজ যেগুলো পাঠায়): from, till, floor, buyer, style, po, color, rn
    ///   debug=1 দিলে হলুদ ডায়াগনস্টিক বক্স দেখায়, print=1 দিলে খোলার সাথে প্রিন্ট।
    /// </summary>
    public partial class DailyCutting_Reports : System.Web.UI.Page
    {
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();

        // হেডারে যে কোম্পানির নাম ও ঠিকানা আসবে সেটি এখানে দিন
        private const string CompanyName = "Company Name";
        private const string CompanyAddress = "Address";

        private readonly StringBuilder diag = new StringBuilder();

        private class CutRow { public string Code; public string Color; public decimal Order; public decimal Cut; }
        private class Grp { public int PoId; public string Buyer; public string Style; public string Po; public List<CutRow> Rows = new List<CutRow>(); }

        // ================= Page Load =================
        protected void Page_Load(object sender, EventArgs e)
        {
            DateTime from = DateTime.Today, to = DateTime.Today;
            string title = "Daily Cutting Report";
            try
            {
                from = ParseDate(Request.QueryString["from"], DateTime.Today);
                to = ParseDate(Request.QueryString["till"] ?? Request.QueryString["to"], from);
                if (from > to) { DateTime t = from; from = to; to = t; }
                if (!string.IsNullOrWhiteSpace(Request.QueryString["rn"])) title = Request.QueryString["rn"];

                object floor = IdOrNull(Request.QueryString["floor"]);
                object buyer = IdOrNull(Request.QueryString["buyer"]);
                object style = IdOrNull(Request.QueryString["style"]);
                object po = IdOrNull(Request.QueryString["po"]);
                string colorFilter = (Request.QueryString["color"] ?? "").Trim();

                diag.Append("Filter: " + from.ToString("yyyy-MM-dd") + " to " + to.ToString("yyyy-MM-dd") +
                            " | floor=" + Show(floor) + " buyer=" + Show(buyer) + " style=" + Show(style) + " po=" + Show(po) +
                            " color=" + (colorFilter == "" ? "all" : Server.HtmlEncode(colorFilter)) + "<br/>");

                List<Grp> groups = LoadGroups(from, to, floor, buyer, style, po, colorFilter);

                string html = BuildA4(groups, from, to, title);
                if (groups.Count == 0 || Request.QueryString["debug"] == "1")
                    html += "<div class='diag'><b>DIAGNOSTIC</b><br/>" + diag.ToString() + "</div>";
                litA4.Text = html;

                if (Request.QueryString["print"] == "1")
                    litScript.Text = "<script>window.onload=function(){window.print();};</script>";
            }
            catch (Exception ex)
            {
                litA4.Text = "<div class='err'>Report load করা যায়নি: " + Server.HtmlEncode(ex.Message) + "</div>" +
                             "<div class='diag'>" + diag.ToString() + "</div>";
            }
        }

        // ================= ডাটা লোড =================
        private List<Grp> LoadGroups(DateTime from, DateTime to, object floor, object buyer, object style, object po, string colorFilter)
        {
            var groups = new List<Grp>();

            // ১) কোন কোন PO আসবে (Buyer / Style / PO / Floor ফিল্টারসহ)
            DataTable poT = Query(
                "SELECT p.POID, p.PONo, s.StyleNo, b.BuyerName " +
                "FROM dbo.POHeader p " +
                "JOIN dbo.StyleMaster s ON s.StyleID = p.StyleID " +
                "JOIN dbo.Buyer b ON b.BuyerID = s.BuyerID " +
                "WHERE p.IsActive = 1 " +
                "  AND (@B IS NULL OR b.BuyerID = @B) " +
                "  AND (@S IS NULL OR s.StyleID = @S) " +
                "  AND (@P IS NULL OR p.POID = @P) " +
                "  AND (@P IS NOT NULL OR EXISTS (SELECT 1 FROM dbo.Cutting_EntryMaster m " +
                "         WHERE m.POID = p.POID AND m.IsActive = 1 " +
                "           AND CAST(m.CuttingDate AS DATE) BETWEEN @From AND @To " +
                "           AND (@F IS NULL OR m.FloorId = @F))) " +
                "ORDER BY b.BuyerName, s.StyleNo, p.PONo",
                PI("@B", buyer), PI("@S", style), PI("@P", po), PI("@F", floor), PD("@From", from), PD("@To", to));
            diag.Append("PO পাওয়া গেছে: <b>" + poT.Rows.Count + "</b><br/>");

            if (poT.Rows.Count == 0)
            {
                DataTable cnt = Query(
                    "SELECT (SELECT COUNT(*) FROM dbo.Cutting_EntryMaster WHERE IsActive = 1) AS AllEntries, " +
                    "       (SELECT COUNT(*) FROM dbo.Cutting_EntryMaster WHERE IsActive = 1 AND CAST(CuttingDate AS DATE) BETWEEN @From AND @To) AS InRange",
                    PD("@From", from), PD("@To", to));
                diag.Append("Active Cutting Entry মোট: " + cnt.Rows[0]["AllEntries"] + " | নির্বাচিত তারিখে (অন্য ফিল্টার ছাড়া): " + cnt.Rows[0]["InRange"] +
                            "<br/>ইঙ্গিত: তারিখের মধ্যে Cutting Entry না থাকলে PO আসবে না। তারিখ বাড়িয়ে দেখুন, অথবা ফিল্টারে নির্দিষ্ট PO বাছুন।<br/>");
                return groups;
            }

            var byId = new Dictionary<int, Grp>();
            var ids = new List<string>();
            foreach (DataRow r in poT.Rows)
            {
                int pid = Convert.ToInt32(r["POID"]);
                if (byId.ContainsKey(pid)) continue;
                var g = new Grp { PoId = pid, Buyer = Get(r, "BuyerName"), Style = Get(r, "StyleNo"), Po = Get(r, "PONo") };
                byId[pid] = g; groups.Add(g); ids.Add(pid.ToString(CultureInfo.InvariantCulture));
            }
            string inList = string.Join(",", ids.ToArray());   // শুধু ডাটাবেসের সংখ্যা, নিরাপদ

            // ২) Order Qty: PO এর Color অনুযায়ী
            DataTable ordT = Query(
                "SELECT pcs.POID, pcs.ColorCode, ISNULL(cm.ColorName, pcs.ColorCode) AS ColorName, SUM(pcs.Qty) AS OrderQty " +
                "FROM dbo.POColorSize pcs " +
                "LEFT JOIN (SELECT ColorCode, MAX(ColorName) AS ColorName FROM dbo.ColorMaster GROUP BY ColorCode) cm ON cm.ColorCode = pcs.ColorCode " +
                "WHERE pcs.POID IN (" + inList + ") " +
                "GROUP BY pcs.POID, pcs.ColorCode, ISNULL(cm.ColorName, pcs.ColorCode) " +
                "ORDER BY ISNULL(cm.ColorName, pcs.ColorCode)");
            diag.Append("Order Qty (Color) সারি: <b>" + ordT.Rows.Count + "</b><br/>");
            foreach (DataRow r in ordT.Rows)
            {
                Grp g; if (!byId.TryGetValue(Convert.ToInt32(r["POID"]), out g)) continue;
                string code = Get(r, "ColorCode"), name = Get(r, "ColorName");
                if (!ColorPass(colorFilter, code, name)) continue;
                g.Rows.Add(new CutRow { Code = code, Color = name, Order = Dec(r["OrderQty"]), Cut = 0 });
            }

            // ৩) Cutting Qty: শেষ তারিখ পর্যন্ত সব Active Entry (Lay x Ratio)
            DataTable cutT = Query(
                "SELECT m.POID, ISNULL(NULLIF(r.ColorCode,''), r.ColorName) AS ColorKey, MAX(r.ColorName) AS ColorName, " +
                "       SUM(r.LayQty * x.RatioSum) AS CutQty " +
                "FROM dbo.Cutting_EntryMaster m " +
                "JOIN dbo.Cutting_EntryRoll r ON r.EntryId = m.EntryId " +
                "CROSS APPLY (SELECT ISNULL(SUM(s.Ratio),0) AS RatioSum FROM dbo.Cutting_EntrySize s WHERE s.EntryId = m.EntryId) x " +
                "WHERE m.IsActive = 1 AND m.POID IN (" + inList + ") AND CAST(m.CuttingDate AS DATE) <= @To " +
                "GROUP BY m.POID, ISNULL(NULLIF(r.ColorCode,''), r.ColorName)",
                PD("@To", to));
            diag.Append("Cutting Qty (Color) সারি: <b>" + cutT.Rows.Count + "</b><br/>");
            foreach (DataRow r in cutT.Rows)
            {
                Grp g; if (!byId.TryGetValue(Convert.ToInt32(r["POID"]), out g)) continue;
                string key = Get(r, "ColorKey"), name = Get(r, "ColorName");
                decimal qty = Dec(r["CutQty"]);
                CutRow row = g.Rows.Find(x => string.Equals(x.Code, key, StringComparison.OrdinalIgnoreCase) ||
                                              string.Equals(x.Color, key, StringComparison.OrdinalIgnoreCase) ||
                                              (name != "" && string.Equals(x.Color, name, StringComparison.OrdinalIgnoreCase)));
                if (row != null) row.Cut += qty;
                else if (ColorPass(colorFilter, key, name))
                    g.Rows.Add(new CutRow { Code = key, Color = name != "" ? name : key, Order = 0, Cut = qty });   // PO তে নেই কিন্তু কাটা হয়েছে
            }

            groups.RemoveAll(g => g.Rows.Count == 0);
            diag.Append("রিপোর্টে PO গ্রুপ: <b>" + groups.Count + "</b><br/>");
            return groups;
        }

        private static bool ColorPass(string filter, string code, string name)
        {
            if (string.IsNullOrEmpty(filter)) return true;
            return string.Equals(filter, code, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(filter, name, StringComparison.OrdinalIgnoreCase);
        }

        // ================= A4 HTML =================
        private string BuildA4(List<Grp> groups, DateTime from, DateTime to, string title)
        {
            var sb = new StringBuilder();
            sb.Append("<div class='co'>" + Server.HtmlEncode(CompanyName) + "</div>");
            sb.Append("<div class='addr'>" + Server.HtmlEncode(CompanyAddress) + "</div>");
            sb.Append("<div class='ttl'><b>" + Server.HtmlEncode(title) + "</b> &nbsp;|&nbsp; " +
                      (from == to ? from.ToString("dd-MMM-yyyy") : from.ToString("dd-MMM-yyyy") + " to " + to.ToString("dd-MMM-yyyy")) + "</div>");

            sb.Append("<table class='a4tbl'><thead><tr>" +
                      "<th style='width:9%'>SL no</th><th style='width:17%'>Color</th><th style='width:13%'>Order Qty</th>" +
                      "<th style='width:13%'>Cutting Qty</th><th style='width:13%'>Extra Cutting</th>" +
                      "<th style='width:13%'>Cutting Balance</th><th>Remarks</th></tr></thead><tbody>");

            if (groups.Count == 0)
                sb.Append("<tr><td colspan='7' class='c'>No data found.</td></tr>");

            int sl = 0;
            decimal tOrder = 0, tCut = 0, tExtra = 0, tBal = 0;
            foreach (Grp g in groups)
            {
                sb.Append("<tr class='grp'><td colspan='7'>Buyer: " + Server.HtmlEncode(g.Buyer) + " , Style: " +
                          Server.HtmlEncode(g.Style) + " PO: " + Server.HtmlEncode(g.Po) + "</td></tr>");
                foreach (CutRow cr in g.Rows)
                {
                    sl++;
                    decimal extra = Math.Max(0, cr.Cut - cr.Order);
                    decimal bal = Math.Max(0, cr.Order - cr.Cut);
                    tOrder += cr.Order; tCut += cr.Cut; tExtra += extra; tBal += bal;
                    sb.Append("<tr><td class='c'>" + sl + "</td><td>" + Server.HtmlEncode(cr.Color) + "</td>" +
                              "<td class='n'>" + cr.Order.ToString("N0") + "</td>" +
                              "<td class='n'>" + cr.Cut.ToString("N0") + "</td>" +
                              "<td class='n'>" + extra.ToString("N0") + "</td>" +
                              "<td class='n'>" + bal.ToString("N0") + "</td><td>&nbsp;</td></tr>");
                }
            }

            if (sl > 0)
            {
                sb.Append("<tr class='gt'><td colspan='2' class='c'>Total</td>" +
                          "<td class='n'>" + tOrder.ToString("N0") + "</td><td class='n'>" + tCut.ToString("N0") + "</td>" +
                          "<td class='n'>" + tExtra.ToString("N0") + "</td><td class='n'>" + tBal.ToString("N0") + "</td><td>&nbsp;</td></tr>");
            }
            sb.Append("</tbody></table>");
            return sb.ToString();
        }

        // ================= সাহায্যকারী =================
        private DataTable Query(string sql, params SqlParameter[] ps)
        {
            SqlConnection con = conn.openConnection();
            try
            {
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.CommandTimeout = 120;
                    if (ps != null && ps.Length > 0) cmd.Parameters.AddRange(ps);
                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    return dt;
                }
            }
            finally { if (con.State != ConnectionState.Closed) con.Close(); }
        }

        private static SqlParameter PI(string name, object value)
        {
            return new SqlParameter(name, SqlDbType.Int) { Value = value ?? DBNull.Value };
        }

        private static SqlParameter PD(string name, DateTime value)
        {
            return new SqlParameter(name, SqlDbType.Date) { Value = value.Date };
        }

        private static string Show(object o) { return o == null || o == DBNull.Value ? "all" : Convert.ToString(o); }

        private static string Get(DataRow r, string name)
        {
            return r.Table.Columns.Contains(name) && r[name] != DBNull.Value ? Convert.ToString(r[name]).Trim() : "";
        }

        private static decimal Dec(object o)
        {
            return (o == null || o == DBNull.Value) ? 0 : Convert.ToDecimal(o);
        }

        private static DateTime ParseDate(string s, DateTime fallback)
        {
            DateTime d;
            return DateTime.TryParseExact(s ?? "", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d) ? d : fallback;
        }

        private static object IdOrNull(string s)
        {
            int v;
            return int.TryParse(s, out v) && v > 0 ? (object)v : DBNull.Value;
        }
    }
}
