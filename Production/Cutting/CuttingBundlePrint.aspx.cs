using Nexa_ERP.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;

namespace Nexa_ERP.Production.Cutting
{
    /// <summary>
    /// Bundle Chart Report (A4 landscape) ও Bundle Card/Sticker (A4 portrait) - HTML/Print view
    /// URL: CuttingBundlePrint.aspx?id=12&type=chart
    ///      CuttingBundlePrint.aspx?id=12&type=card&parts=BACK%2BFRONT,PIPING&sfx=(a)&code=PDL&slot=5&per=15
    /// </summary>
    public partial class CuttingBundlePrint : System.Web.UI.Page
    {
        private static readonly string[] MON = { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();

        #region Bundle engine (Chart ও Card দুটোই এই একই ইঞ্জিন থেকে আসে)

        public class RollInfo
        {
            public int SlNo; public string Color, Lot, RollNo, Shade, Po; public int Lay;
        }
        public class SizeInfo { public string Name; public int Ratio; }
        public class Bundle
        {
            public string Size; public int Ratio, RollIdx, GridSL, Plies, Qty, From, To, BNo; public RollInfo Roll;
            public string Range { get { return From + "-" + To + "(" + Ratio + ")"; } }
        }

        /// <summary>
        /// Roll গুলো উল্টো ক্রমে বসে (Grid এর শেষ রো = প্রথম Layer), যেমন মূল রিপোর্টে।
        /// প্রতি Size এর জন্য প্রতি Roll এর Lay কে (BundleQty / ratio) প্লাই-এর খণ্ডে ভাগ করে Bundle তৈরি হয়।
        /// </summary>
        public static List<Bundle> BuildBundles(List<RollInfo> rolls, List<SizeInfo> sizes, int bundleQty, int bns, out List<RollInfo> order)
        {
            order = new List<RollInfo>(rolls);
            order.Reverse();
            int bq = Math.Max(1, bundleQty);
            int bno = bns < 1 ? 1 : bns;
            var list = new List<Bundle>();
            foreach (var s in sizes)
            {
                if (s.Ratio <= 0) continue;
                int cum = 0;
                int chunk = Math.Max(1, bq / s.Ratio);
                for (int ri = 0; ri < order.Count; ri++)
                {
                    int left = order[ri].Lay;
                    while (left > 0)
                    {
                        int p = Math.Min(chunk, left);
                        list.Add(new Bundle
                        {
                            Size = s.Name,
                            Ratio = s.Ratio,
                            RollIdx = ri,
                            Roll = order[ri],
                            GridSL = rolls.IndexOf(order[ri]) + 1,
                            Plies = p,
                            Qty = p * s.Ratio,
                            From = cum * s.Ratio + 1,
                            To = (cum + p) * s.Ratio,
                            BNo = bno++
                        });
                        cum += p; left -= p;
                    }
                }
            }
            return list;
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                int id;
                if (!int.TryParse(Request.QueryString["id"], out id) || id <= 0) { Err("Entry ID পাওয়া যায়নি।"); return; }
                string type = (Request.QueryString["type"] ?? "chart").ToLowerInvariant();

                DataSet ds = new DataSet();
                SqlConnection con = conn.openConnection();
                try
                {
                    using (SqlCommand cmd = new SqlCommand("dbo.Cutting_SP_Entry_Get", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@EntryId", id);
                        new SqlDataAdapter(cmd).Fill(ds);
                    }
                }
                finally { if (con.State != ConnectionState.Closed) con.Close(); }

                if (ds.Tables.Count < 3 || ds.Tables[0].Rows.Count == 0) { Err("Entry পাওয়া যায়নি বা মুছে ফেলা হয়েছে।"); return; }
                DataRow m = ds.Tables[0].Rows[0];

                // ---- Rolls (Grid ক্রমে) ও Sizes
                string po = Convert.ToString(m["PONo"]);
                var rolls = ds.Tables[1].Rows.Cast<DataRow>().OrderBy(r => Convert.ToInt32(r["SlNo"]))
                    .Select(r => new RollInfo
                    {
                        SlNo = Convert.ToInt32(r["SlNo"]),
                        Color = Convert.ToString(r["ColorName"]) + "",
                        Lot = Convert.ToString(r["LotNo"]),
                        RollNo = Convert.ToString(r["RollNo"]),
                        Shade = Convert.ToString(r["Shade"]),
                        Lay = Convert.ToInt32(r["LayQty"]),
                        Po = po
                    }).ToList();
                var sizes = ds.Tables[2].Rows.Cast<DataRow>().OrderBy(r => Convert.ToInt32(r["SortNo"]))
                    .Select(r => new SizeInfo { Name = Convert.ToString(r["SizeCode"]), Ratio = Convert.ToInt32(r["Ratio"]) }).ToList();

                List<RollInfo> order;
                var bundles = BuildBundles(rolls, sizes, Convert.ToInt32(m["BundleQty"]), Convert.ToInt32(m["BNS"]), out order);

                string company = Request.QueryString["co"];
                if (string.IsNullOrWhiteSpace(company)) company = LoadCompany();
                string sfx = Request.QueryString["sfx"] ?? "(a)";

                if (type == "card")
                {
                    litPageStyle.Text = "<style>@page{size:A4 portrait;margin:0}</style>";
                    litHtml.Text = RenderCards(m, bundles, company, sfx);
                    litTitle.Text = "Bundle Card (Sticker) - Cutting No " + m["CuttingNo"];
                }
                else
                {
                    litPageStyle.Text = "<style>@page{size:A4 landscape;margin:0}</style>";
                    litHtml.Text = RenderChart(m, rolls, order, sizes, bundles, company, sfx);
                    litTitle.Text = "Bundle Chart Report - Cutting No " + m["CuttingNo"];
                }
            }
            catch (Exception ex) { Err("Error: " + ex.Message); }
        }

        private string LoadCompany()
        {
            try
            {
                SqlConnection con = conn.openConnection();
                try
                {
                    using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 BranchName FROM dbo.BranchInformation ORDER BY BranchID", con))
                    {
                        object o = cmd.ExecuteScalar();
                        return o == null ? "" : Convert.ToString(o);
                    }
                }
                finally { if (con.State != ConnectionState.Closed) con.Close(); }
            }
            catch { return ""; }
        }

        private void Err(string msg) { litHtml.Text = "<div class='err'>" + H(msg) + "</div>"; }
        private static string H(object s) { return HttpUtility.HtmlEncode(Convert.ToString(s) ?? ""); }
        private static string F2(double n) { return Math.Round(n, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.InvariantCulture); }
        private static string FmtDate(object d)
        {
            if (d == null || d == DBNull.Value) return "";
            DateTime x = Convert.ToDateTime(d);
            return x.Day.ToString("00") + "-" + MON[x.Month - 1] + "-" + x.Year;
        }

        // ---------------- Bundle Chart Report ----------------
        private string RenderChart(DataRow m, List<RollInfo> rolls, List<RollInfo> order, List<SizeInfo> sizes,
                                   List<Bundle> bundles, string company, string sfx)
        {
            var act = sizes.Where(s => s.Ratio > 0).ToList();
            int totalLay = rolls.Sum(r => r.Lay);
            int totalRatio = act.Sum(s => s.Ratio);
            int cutQty = totalLay * totalRatio;
            double len = Convert.ToDouble(m["MarkerLength"]);
            double mYd = Convert.ToString(m["MarkerLenUnit"]) == "CM" ? len / 91.44 : len / 36.0;
            double alwL = Convert.ToDouble(m["AllowLength"]);
            double alwYd = Convert.ToString(m["MarkerLenUnit"]) == "CM" ? alwL / 91.44 : alwL / 36.0;
            double fabric = totalLay * (mYd + alwYd);
            double consPcs = cutQty > 0 ? fabric / cutQty : 0;
            double consDz = consPcs * 12;

            var sb = new StringBuilder();
            sb.Append("<div class='sheet chart'>");
            sb.Append("<div class='co'><b>" + H(company) + "</b></div><div class='ttl'>Bundle Chart Report</div>");
            sb.Append("<div class='info'>");
            sb.Append("<span>Buyer : " + H(m["BuyerName"]) + "</span><span>Cutting Qty : " + cutQty + " Pcs</span>");
            sb.Append("<span>Cutting Line : " + H(m["LineName"]) + "</span><span>Cons./Dzs. : " + F2(consDz) + " Yard</span>");
            sb.Append("<span>Style No : " + H(m["StyleNo"]) + "</span><span>Cutting No : " + Convert.ToInt32(m["CuttingNo"]).ToString("00") + "</span>");
            sb.Append("<span>Cons./Pcs. : " + consPcs.ToString("0.00", CultureInfo.InvariantCulture) + " Pcs</span><span>Fabrics Use : " + F2(fabric) + " Yard</span>");
            sb.Append("<span>Style Description : " + H(m["StyleDescription"]) + "</span><span>Total Lay : " + totalLay + "</span>");
            sb.Append("<span>Total Ratio : " + totalRatio + "</span><span>Cutting Date : " + FmtDate(m["CuttingDate"]) + "</span>");
            sb.Append("</div>");

            sb.Append("<table><thead><tr><th>SL#</th><th>Roll</th><th>PO</th><th>Color</th><th>Qty</th><th>Shade</th><th>Lot No.</th>");
            foreach (var s in act) sb.Append("<th>" + H(s.Name) + H(sfx) + "</th>");
            sb.Append("</tr></thead><tbody>");
            for (int ri = 0; ri < order.Count; ri++)
            {
                var o = order[ri];
                sb.Append("<tr><td>" + (ri + 1) + "</td><td>" + H(o.RollNo) + "</td><td>" + H(o.Po) + "</td><td>" + H(o.Color) + "</td><td>" + F2(o.Lay) +
                          "</td><td>" + H(o.Shade) + "</td><td>" + H(o.Lot) + "</td>");
                foreach (var s in act)
                {
                    var cells = bundles.Where(b => b.RollIdx == ri && b.Size == s.Name).Select(b => b.Range + " || B-" + b.BNo);
                    sb.Append("<td class='cell'>" + string.Join("<br>", cells.ToArray()) + "</td>");
                }
                sb.Append("</tr>");
            }
            sb.Append("</tbody></table>");
            sb.Append("<div class='sign'><span>Cutting Incharge</span><span>Department of IE</span><span>AGM Cutting</span></div>");
            DateTime now = DateTime.Now;
            string pd = now.Day + "-" + MON[now.Month - 1] + "-" + now.ToString("yy") + " " + now.ToString("h:mmtt", CultureInfo.InvariantCulture);
            sb.Append("<div class='foot'><span>Page 1 of 1</span><span>Powered By: ERP Department. Print Date: " + pd + "</span></div>");
            sb.Append("</div>");
            return sb.ToString();
        }

        // ---------------- Bundle Card (Sticker) ----------------
        private string RenderCards(DataRow m, List<Bundle> bundles, string company, string sfx)
        {
            string partsQ = Request.QueryString["parts"];
            List<string> parts = string.IsNullOrWhiteSpace(partsQ)
                ? new List<string> { "BACK+FRONT" }
                : partsQ.Split(',').Select(p => p.Trim()).Where(p => p.Length > 0).ToList();

            string code = Request.QueryString["code"];
            if (string.IsNullOrWhiteSpace(code)) code = Initials(company);
            int slot, per;
            if (!int.TryParse(Request.QueryString["slot"], out slot)) slot = 5;
            if (!int.TryParse(Request.QueryString["per"], out per)) per = 15;
            slot = Math.Max(0, slot); per = Math.Max(1, per);

            int sns = Convert.ToInt32(m["SNS"]); if (sns < 1) sns = 1;
            string cutNo = Convert.ToInt32(m["CuttingNo"]).ToString("00");
            int N = bundles.Count;
            var sb = new StringBuilder();

            for (int pi = 0; pi < parts.Count; pi++)
            {
                // Page-wise slot : পেজ k এ থাকে bundle k, k+slot, k+2*slot ...
                var pages = new List<List<int>>();
                if (slot > 1)
                {
                    for (int k = 0; k < slot; k++)
                    {
                        var pg = new List<int>();
                        for (int i = k; i < N; i += slot) pg.Add(i);
                        for (int a = 0; a < pg.Count; a += per) pages.Add(pg.Skip(a).Take(per).ToList());
                    }
                }
                else
                {
                    var all = Enumerable.Range(0, N).ToList();
                    for (int a = 0; a < all.Count; a += per) pages.Add(all.Skip(a).Take(per).ToList());
                }

                foreach (var pg in pages)
                {
                    sb.Append("<div class='sheet cards'>");
                    foreach (int i in pg)
                    {
                        var b = bundles[i]; var r = b.Roll;
                        sb.Append("<div class='card'>");
                        sb.Append("<div><span class='k'>Buyer</span>" + H(m["BuyerName"]) + "</div>");
                        sb.Append("<div><span class='k'>Style No</span>" + H(m["StyleNo"]) + "</div>");
                        sb.Append("<div><span class='k'>PO No</span>" + H(r.Po) + "</div>");
                        sb.Append("<div><span class='k'>Colour</span>" + H(r.Color) + " &nbsp; C.No:" + cutNo + "</div>");
                        sb.Append("<div><span class='k'>Size</span><span class='big'>" + H(b.Size) + H(sfx) + "</span></div>");
                        sb.Append("<div><span class='k'>Parts Name</span>" + H(parts[pi]) + "</div>");
                        sb.Append("<div><span class='k'>Bundle No</span>" + b.Range + "</div>");
                        sb.Append("<div><span class='k'>B.Serial No</span><b>" + (sns + pi * N + i) + "</b></div>");
                        sb.Append("<div><span class='k'>B. Quantity</span><b>" + b.Qty + "</b></div>");
                        sb.Append("<div><span class='k'>Shade</span>" + H(r.Shade) + "</div>");
                        sb.Append("<div><span class='k'>Lot/Batch</span>" + H(r.Lot) + " &nbsp; " + H(m["LineName"]) + "</div>");
                        sb.Append("<span class='rl'>" + b.GridSL + "(" + H(r.RollNo) + ")</span>");
                        sb.Append("<span class='bn'>[B-" + b.BNo + "] " + H(code) + "</span>");
                        sb.Append("</div>");
                    }
                    sb.Append("</div>");
                }
            }
            return sb.ToString();
        }

        private static string Initials(string company)
        {
            if (string.IsNullOrWhiteSpace(company)) return "";
            var sb = new StringBuilder();
            foreach (var w in company.Split(new[] { ' ', '.' }, StringSplitOptions.RemoveEmptyEntries))
                if (char.IsLetter(w[0])) sb.Append(char.ToUpperInvariant(w[0]));
            return sb.ToString();
        }
    }
}
