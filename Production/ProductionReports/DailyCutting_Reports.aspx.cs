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
    /// সরাসরি A4 ফরম্যাটের Cutting Report (Order Qty / Cutting Qty / Extra / Balance)।
    ///
    /// ডাটার উৎস (ক্রমানুযায়ী):
    ///   ১) Cutting Entry থেকে (Cutting_SP_Entry_List / Entry_Get / Entry_PoSummary), এই পেজগুলোই
    ///      SizeGradingOrPOtoPOTransfer পেজে চলছে, তাই এগুলো নিশ্চিতভাবে আছে।
    ///      Cutting Qty = ওই PO র শেষ তারিখ পর্যন্ত সব Entry এর (Lay x Ratio) যোগফল।
    ///   ২) ১ নম্বরে কিছু না পেলে Cutting_SP_DailyCuttingReport এর Target অংশ।
    ///
    /// URL প্যারামিটার (সব ঐচ্ছিক; ফিল্টার পেজ থেকে যেগুলো আসে):
    ///   from, till (বা to), floor, buyer, style, po (ID), sn, pn, bn (নাম), rn (রিপোর্টের নাম),
    ///   debug=1 (সবসময় ডাটা-ডায়াগনস্টিক দেখাবে), print=1 (খোলার সাথে প্রিন্ট)
    /// ডাটা না পেলে পেজের নিচে হলুদ বক্সে কারণ দেখায় (প্রিন্টে আসে না)।
    /// </summary>
    public partial class DailyCutting_Reports : System.Web.UI.Page
    {
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();

        // হেডারে যে কোম্পানির নাম ও ঠিকানা আসবে সেটি এখানে দিন
        private const string CompanyName = "Company Name";
        private const string CompanyAddress = "Address";

        private readonly StringBuilder diag = new StringBuilder();
        private readonly Dictionary<int, EntryData> entryCache = new Dictionary<int, EntryData>();

        private class CutRow { public string Color; public decimal Order; public decimal Cut; }
        private class Grp { public string Buyer; public string Style; public string Po; public List<CutRow> Rows = new List<CutRow>(); }
        private class EntryData
        {
            public int PoId; public string PoNo;
            public Dictionary<string, decimal> Cut = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
        }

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

                diag.Append("Filter: " + from.ToString("yyyy-MM-dd") + " to " + to.ToString("yyyy-MM-dd") +
                            " | floor=" + Show(floor) + " buyer=" + Show(buyer) + " style=" + Show(style) + " po=" + Show(po) + "<br/>");

                List<Grp> groups = FromEntries(from, to, floor, buyer, style, po);
                diag.Append("Entry-based groups: " + groups.Count + "<br/>");

                if (groups.Count == 0)
                {
                    groups = FromTarget(from, to, floor, buyer);
                    diag.Append("Target-based groups: " + groups.Count + "<br/>");
                }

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

        // ================= উৎস ১: Cutting Entry =================
        private List<Grp> FromEntries(DateTime from, DateTime to, object floor, object buyer, object style, object po)
        {
            var result = new List<Grp>();
            try
            {
                DataSet ds = Proc("dbo.Cutting_SP_Entry_List",
                    P("@DateFrom", from), P("@DateTo", to), P("@BuyerId", buyer), P("@StyleId", style),
                    P("@POID", po), P("@FloorId", floor));
                DataTable lt = ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable();
                Diag("Cutting_SP_Entry_List", lt);

                var poOrder = new List<int>();
                var meta = new Dictionary<int, string[]>();   // poId -> {buyer, style, poNo}
                foreach (DataRow r in lt.Rows)
                {
                    int eid;
                    if (!int.TryParse(Get(r, "EntryId"), out eid)) continue;
                    EntryData ed = GetEntry(eid);
                    if (ed.PoId <= 0 || meta.ContainsKey(ed.PoId)) continue;
                    poOrder.Add(ed.PoId);
                    meta[ed.PoId] = new[]
                    {
                        FirstNonEmpty(Get(r, "BuyerName", "Buyer"), Request.QueryString["bn"], "-"),
                        FirstNonEmpty(Get(r, "StyleNo", "Style"), Request.QueryString["sn"], "-"),
                        FirstNonEmpty(ed.PoNo, Get(r, "PONo"), "-")
                    };
                }

                bool firstPo = true;
                foreach (int poId in poOrder)
                {
                    // Cutting Qty: এই PO র শেষ তারিখ পর্যন্ত সব Entry
                    var cut = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
                    DataSet all = Proc("dbo.Cutting_SP_Entry_List",
                        P("@DateFrom", null), P("@DateTo", to), P("@BuyerId", null), P("@StyleId", null),
                        P("@POID", poId), P("@FloorId", null));
                    if (all.Tables.Count > 0)
                        foreach (DataRow r in all.Tables[0].Rows)
                        {
                            int eid;
                            if (!int.TryParse(Get(r, "EntryId"), out eid)) continue;
                            foreach (KeyValuePair<string, decimal> kv in GetEntry(eid).Cut)
                            {
                                decimal cur; cut.TryGetValue(kv.Key, out cur);
                                cut[kv.Key] = cur + kv.Value;
                            }
                        }

                    // Order Qty: PO এর Color অনুযায়ী
                    var grp = new Grp { Buyer = meta[poId][0], Style = meta[poId][1], Po = meta[poId][2] };
                    DataSet ps = Proc("dbo.Cutting_SP_Entry_PoSummary", P("@POID", poId), P("@ExcludeEntryId", 0));
                    if (firstPo)
                    {
                        for (int i = 0; i < ps.Tables.Count; i++) Diag("Cutting_SP_Entry_PoSummary.Table[" + i + "]", ps.Tables[i]);
                        firstPo = false;
                    }
                    if (ps.Tables.Count > 1)
                    {
                        string oc = FindOrderCol(ps.Tables[1]);
                        foreach (DataRow r in ps.Tables[1].Rows)
                        {
                            string color = Get(r, "ColorName", "ColorCode");
                            decimal c; cut.TryGetValue(color, out c);
                            cut.Remove(color);
                            grp.Rows.Add(new CutRow { Color = color, Order = oc == null ? 0 : Dec(r[oc]), Cut = c });
                        }
                    }
                    foreach (KeyValuePair<string, decimal> kv in cut)   // PO তে নেই কিন্তু কাটা হয়েছে
                        grp.Rows.Add(new CutRow { Color = kv.Key, Order = 0, Cut = kv.Value });

                    if (grp.Rows.Count > 0) result.Add(grp);
                }
            }
            catch (Exception ex) { diag.Append("<span style='color:#cf222e'>Entry-based error: " + Server.HtmlEncode(ex.Message) + "</span><br/>"); }
            return result;
        }

        private EntryData GetEntry(int entryId)
        {
            EntryData e;
            if (entryCache.TryGetValue(entryId, out e)) return e;
            e = new EntryData();
            DataSet ds = Proc("dbo.Cutting_SP_Entry_Get", P("@EntryId", entryId));
            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow m = ds.Tables[0].Rows[0];
                int pid; int.TryParse(Get(m, "POID"), out pid);
                e.PoId = pid; e.PoNo = Get(m, "PONo");
            }
            decimal ratio = 0;
            if (ds.Tables.Count > 2)
                foreach (DataRow s in ds.Tables[2].Rows) ratio += Dec(s["Ratio"]);
            if (ds.Tables.Count > 1)
                foreach (DataRow r in ds.Tables[1].Rows)
                {
                    string color = Get(r, "ColorName", "ColorCode");
                    decimal cur; e.Cut.TryGetValue(color, out cur);
                    e.Cut[color] = cur + Dec(r["LayQty"]) * ratio;
                }
            entryCache[entryId] = e;
            return e;
        }

        private static string FindOrderCol(DataTable t)
        {
            foreach (string n in new[] { "OrderQty", "Order_Qty", "POQty", "PoQty", "TotalQty", "Qty", "Quantity" })
                if (t.Columns.Contains(n)) return n;
            foreach (DataColumn c in t.Columns)
            {
                bool numeric = c.DataType == typeof(int) || c.DataType == typeof(long) || c.DataType == typeof(decimal) ||
                               c.DataType == typeof(double) || c.DataType == typeof(float) || c.DataType == typeof(short);
                if (numeric && !c.ColumnName.EndsWith("id", StringComparison.OrdinalIgnoreCase)) return c.ColumnName;
            }
            return null;
        }

        // ================= উৎস ২: Daily Cutting Report SP এর Target অংশ =================
        private List<Grp> FromTarget(DateTime from, DateTime to, object floor, object buyer)
        {
            var result = new List<Grp>();
            try
            {
                DataSet ds = Proc("dbo.Cutting_SP_DailyCuttingReport",
                    P("@FromDate", from), P("@ToDate", to), P("@FloorId", floor),
                    P("@CuttingTableId", IdOrNull(Request.QueryString["table"])), P("@BuyerId", buyer));
                for (int i = 0; i < ds.Tables.Count; i++) Diag("Cutting_SP_DailyCuttingReport.Table[" + i + "]", ds.Tables[i]);
                if (ds.Tables.Count < 2) return result;

                string sn = (Request.QueryString["sn"] ?? "").Trim(), pn = (Request.QueryString["pn"] ?? "").Trim();
                var index = new Dictionary<string, Grp>();
                foreach (DataRow r in ds.Tables[1].Rows)
                {
                    string buyerN = Get(r, "BuyerName"), styleN = Get(r, "StyleNo"), poN = Get(r, "PONo");
                    if (sn != "" && !string.Equals(styleN, sn, StringComparison.OrdinalIgnoreCase)) continue;
                    if (pn != "" && !string.Equals(poN, pn, StringComparison.OrdinalIgnoreCase)) continue;
                    string key = buyerN + "|" + styleN + "|" + poN;
                    Grp g;
                    if (!index.TryGetValue(key, out g))
                    {
                        g = new Grp { Buyer = buyerN, Style = styleN, Po = poN };
                        index[key] = g; result.Add(g);
                    }
                    string color = Get(r, "ColorCode", "ColorName");
                    decimal o = r.Table.Columns.Contains("OrderQty") ? Dec(r["OrderQty"]) : 0;
                    decimal c = r.Table.Columns.Contains("PrevCutQty") ? Dec(r["PrevCutQty"]) : 0;
                    CutRow cr = g.Rows.Find(x => x.Color == color);
                    if (cr == null) g.Rows.Add(new CutRow { Color = color, Order = o, Cut = c });
                    else { cr.Order = Math.Max(cr.Order, o); cr.Cut = Math.Max(cr.Cut, c); }
                }
            }
            catch (Exception ex) { diag.Append("<span style='color:#cf222e'>Target-based error: " + Server.HtmlEncode(ex.Message) + "</span><br/>"); }
            return result;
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
        private static SqlParameter P(string name, object value) { return new SqlParameter(name, value ?? DBNull.Value); }

        private DataSet Proc(string name, params SqlParameter[] ps)
        {
            SqlConnection con = conn.openConnection();
            try
            {
                using (SqlCommand cmd = new SqlCommand(name, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 120;
                    if (ps != null) cmd.Parameters.AddRange(ps);
                    DataSet ds = new DataSet();
                    new SqlDataAdapter(cmd).Fill(ds);
                    return ds;
                }
            }
            finally { if (con.State != ConnectionState.Closed) con.Close(); }
        }

        private void Diag(string name, DataTable t)
        {
            var cols = new List<string>();
            foreach (DataColumn c in t.Columns) cols.Add(c.ColumnName);
            diag.Append(Server.HtmlEncode(name) + ": rows = <b>" + t.Rows.Count + "</b> | columns: " +
                        Server.HtmlEncode(string.Join(", ", cols.ToArray())) + "<br/>");
        }

        private static string Show(object o) { return o == null || o == DBNull.Value ? "all" : Convert.ToString(o); }

        private static string Get(DataRow r, params string[] names)
        {
            foreach (string n in names)
                if (r.Table.Columns.Contains(n) && r[n] != DBNull.Value) return Convert.ToString(r[n]).Trim();
            return "";
        }

        private static string FirstNonEmpty(params string[] vals)
        {
            foreach (string v in vals) if (!string.IsNullOrWhiteSpace(v)) return v.Trim();
            return "";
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