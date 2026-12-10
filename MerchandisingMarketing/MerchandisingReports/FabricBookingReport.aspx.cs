using Nexa_ERP.Connection;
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

namespace Nexa_ERP.MasterConfiguration.BuyerManagement
{
    public partial class FabricBookingSheet : Nexa_ERP.Security.SecurePage
    {
        // ---- কোম্পানির তথ্য (দরকার হলে এখানে বদলান) ----
        const string CompanyName = "Pantex Dress Ltd.";
        const string CompanyAddr = "Plot #56, Hariharpara, Enayatnagar, BSCIC Area, Fatullah, Narayanganj-1420";
        const string LogoPath = "~/images/logo.png";

        SqlConnection con;
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();

        // ============================================================
        // PAGE LOAD
        // ============================================================
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            lblUser.Text = Session["UserName"] != null ? Convert.ToString(Session["UserName"]) : "User";
            LoadPODropdown();

            int qPo;
            if (int.TryParse(Request.QueryString["poid"], out qPo) && qPo > 0)
            {
                ListItem it = ddlPO.Items.FindByValue(qPo.ToString());
                if (it != null) { ddlPO.ClearSelection(); it.Selected = true; ddlBooked.SelectedValue = ""; }
            }
            if (ddlPO.SelectedValue != "0") ShowSheet();
        }

        protected void btnShow_Click(object sender, EventArgs e) { ShowSheet(); }

        // ============================================================
        // HELPERS
        // ============================================================
        private void ShowAlert(string msg)
        {
            string safe = (msg ?? "").Replace("'", "").Replace("\r", "").Replace("\n", " ");
            ScriptManager.RegisterStartupScript(this, GetType(), Guid.NewGuid().ToString("N"), "alert('" + safe + "');", true);
        }

        private void CloseConnection()
        {
            if (con != null && con.State == ConnectionState.Open) con.Close();
        }

        private DataTable Q(string sql, params SqlParameter[] ps)
        {
            DataTable dt = new DataTable();
            try
            {
                con = conn.openConnection();
                using (SqlCommand c = new SqlCommand(sql, con))
                {
                    if (ps != null) c.Parameters.AddRange(ps);
                    new SqlDataAdapter(c).Fill(dt);
                }
            }
            finally { CloseConnection(); }
            return dt;
        }

        private static string H(string s) { return HttpUtility.HtmlEncode(s ?? ""); }

        // প্রথম যে কলামটা আছে ও ফাঁকা নয়, তার মান দেয় (কলাম না থাকলে ফাঁকা)
        private static string G(DataRow r, params string[] names)
        {
            if (r == null) return "";
            foreach (string n in names)
                if (r.Table.Columns.Contains(n) && r[n] != DBNull.Value && r[n].ToString().Trim().Length > 0)
                    return r[n].ToString().Trim();
            return "";
        }

        private static DateTime? GD(DataRow r, params string[] names)
        {
            DateTime d;
            return DateTime.TryParse(G(r, names), out d) ? (DateTime?)d : null;
        }

        private static string D(DateTime? d) { return d.HasValue ? d.Value.ToString("d-MMM-yy", CultureInfo.InvariantCulture) : ""; }

        private static decimal N(DataRow r, params string[] names)
        {
            decimal v;
            return decimal.TryParse(G(r, names), out v) ? v : 0m;
        }

        private static string F2(decimal v) { return v.ToString("N2", CultureInfo.InvariantCulture); }

        private static bool IsTrue(string s)
        {
            return s == "1" || s.Equals("true", StringComparison.OrdinalIgnoreCase);
        }

        // সাইজ কলামের নাম (ফাঁকা হলে ALL SIZE)
        private static string SzOf(DataRow r)
        {
            string s = G(r, "SizeCode");
            return s == "" ? "ALL SIZE" : s;
        }

        private static string Num(decimal v) { return v.ToString("0.####", CultureInfo.InvariantCulture); }

        private static int SizeRank(string s)
        {
            string[] order = { "XXS", "XS", "S", "M", "L", "XL", "XXL", "2XL", "3XL", "XXXL", "4XL", "5XL" };
            int i = Array.IndexOf(order, (s ?? "").ToUpper());
            return i < 0 ? 100 : i;
        }

        // ============================================================
        // PO DROPDOWN
        // ============================================================
        private void LoadPODropdown()
        {
            try
            {
                DataTable dt = Q(@"SELECT p.POID, p.PONo FROM dbo.POHeader p
                                   WHERE ISNULL(p.IsActive,1)=1
                                     AND EXISTS (SELECT 1 FROM dbo.POFabricBooking f WHERE f.POID=p.POID)
                                   ORDER BY p.POID DESC");
                ddlPO.DataSource = dt;
                ddlPO.DataTextField = "PONo";
                ddlPO.DataValueField = "POID";
                ddlPO.DataBind();
                ddlPO.Items.Insert(0, new ListItem("-- Select PO --", "0"));
            }
            catch (Exception ex) { ShowAlert("PO list error: " + ex.Message); }
        }

        // ============================================================
        // BUILD SHEET
        // ============================================================
        private void ShowSheet()
        {
            int poId;
            if (!int.TryParse(ddlPO.SelectedValue, out poId) || poId <= 0)
            {
                pnlSheet.Visible = false;
                ShowAlert("Please select a PO.");
                return;
            }

            try
            {
                DataTable hdr = Q(@"SELECT p.*, b.BuyerName, s.StyleNo AS S_StyleNo
                                    FROM dbo.POHeader p
                                    LEFT JOIN dbo.StyleMaster s ON s.StyleID = p.StyleID
                                    LEFT JOIN dbo.Buyer b       ON b.BuyerID = s.BuyerID
                                    WHERE p.POID=@id", new SqlParameter("@id", poId));
                if (hdr.Rows.Count == 0) { pnlSheet.Visible = false; ShowAlert("PO not found."); return; }
                DataRow h = hdr.Rows[0];

                string sql = "SELECT f.* FROM dbo.POFabricBooking f WHERE f.POID=@id";
                if (ddlBooked.SelectedValue == "1") sql += " AND f.IsBooked=1";
                sql += " ORDER BY f.FabricCode, f.ColorCode, f.PartName, f.SizeCode";
                DataTable bk = Q(sql, new SqlParameter("@id", poId));

                // কালার x সাইজ কোয়ান্টিটি (টেবিল না থাকলে বুকিং লাইন থেকে হিসাব)
                DataTable cs = null;
                try { cs = Q("SELECT * FROM dbo.POColorSize WHERE POID=@id", new SqlParameter("@id", poId)); }
                catch { cs = null; }

                // Stripe প্যাটার্ন (key -> "রঙ|সুতা|মাপ|একক~...") — টেবিল না থাকলে ফাঁকা
                Dictionary<string, string> stMap = new Dictionary<string, string>();
                try
                {
                    DataTable stDt = Q("SELECT * FROM dbo.POFabricStripe WHERE POID=@id", new SqlParameter("@id", poId));
                    stMap = StripeHelper.LoadPatterns(stDt);
                }
                catch { stMap = new Dictionary<string, string>(); }

                StringBuilder sb = new StringBuilder();
                AppendHeader(sb, h);
                decimal orderQty = AppendBreakdown(sb, h, cs, bk);
                AppendFabrics(sb, bk, stMap);
                AppendSign(sb, h);

                // Order Qty হেডারে বসানো (ডাটাবেসে না থাকলে breakdown এর মোট)
                litSheet.Text = sb.ToString().Replace("{{ORDERQTY}}", orderQty.ToString("N0", CultureInfo.InvariantCulture));
                pnlSheet.Visible = true;
            }
            catch (Exception ex)
            {
                CloseConnection();
                ShowAlert("Sheet error: " + ex.Message);
            }
        }

        // ---------------- HEADER ----------------
        private void AppendHeader(StringBuilder sb, DataRow h)
        {
            DateTime? rcv = GD(h, "PORcvDate", "PORecvDate", "POReceiveDate", "PODate");
            DateTime? ship = GD(h, "ShipmentDate", "ShipDate", "DeliveryDate");
            string lead = G(h, "LeadTime");
            if (lead == "" && rcv.HasValue && ship.HasValue) lead = ((int)(ship.Value - rcv.Value).TotalDays) + " Days";

            string styleNo = G(h, "S_StyleNo", "StyleNo");
            string img = G(h, "StyleImage", "ImagePath", "Image");

            sb.Append("<div class='co'><div class='name'>" + H(CompanyName) + "</div>");
            sb.Append("<div class='addr'>" + H(CompanyAddr) + "</div>");
            sb.Append("<div class='title'>FABRICS BOOKING SHEET</div></div>");

            sb.Append("<div class='hdr'>");

            // logo + বাম কলাম
            sb.Append("<div class='logo'><img src='" + ResolveUrl(LogoPath) + "' onerror=\"this.style.display='none'\" /></div>");

            sb.Append("<table>");
            Row(sb, "Job No.", G(h, "JobNo"));
            Row(sb, "Buyer Name", G(h, "BuyerName"));
            Row(sb, "Article / PO", G(h, "PONo"));
            Row(sb, "Style", styleNo);
            Row(sb, "Season", G(h, "Season"));
            Row(sb, "Order Qty", "{{ORDERQTY}} (PCS)");
            sb.Append("</table>");

            sb.Append("<table>");
            Row(sb, "Buyer Brand", G(h, "BuyerBrand", "Brand"));
            Row(sb, "Po Rcv Date", D(rcv));
            Row(sb, "B.Release Date", D(GD(h, "BReleaseDate", "ReleaseDate", "BookingReleaseDate")));
            Row(sb, "Fabric Source", G(h, "FabricSource"));
            Row(sb, "Embellishment", G(h, "Embellishment"));
            sb.Append("</table>");

            sb.Append("<table>");
            Row(sb, "Shipment Date", D(ship));
            Row(sb, "Ship Mode", G(h, "ShipMode"));
            Row(sb, "Lead Time", lead);
            Row(sb, "Item Type", G(h, "ItemType"));
            Row(sb, "Dealing Merchant", G(h, "DealingMerchant", "MerchantName"));
            Row(sb, "Update Date", D(GD(h, "UpdateDate", "UpdatedOn", "ModifiedDate")));
            sb.Append("</table>");

            sb.Append("<div class='img'>");
            if (img != "") sb.Append("<img src='" + ResolveUrl(img.StartsWith("~") ? img : "~/" + img.TrimStart('/')) + "' onerror=\"this.style.display='none'\" />");
            sb.Append("</div>");

            sb.Append("</div>");
        }

        private static void Row(StringBuilder sb, string label, string val)
        {
            sb.Append("<tr><td class='l'>" + H(label) + "</td><td>: " + H(val) + "</td></tr>");
        }

        // ---------------- ORDER BREAKDOWN ----------------
        // রিটার্ন: মোট Order Qty
        private decimal AppendBreakdown(StringBuilder sb, DataRow h, DataTable cs, DataTable bk)
        {
            string poNo = G(h, "PONo");
            string styleNo = G(h, "S_StyleNo", "StyleNo");

            List<string> sizes = new List<string>();
            // color -> (size -> qty), color -> shipDate
            Dictionary<string, Dictionary<string, decimal>> data = new Dictionary<string, Dictionary<string, decimal>>();
            Dictionary<string, string> ship = new Dictionary<string, string>();
            List<string> colors = new List<string>();

            bool useCs = cs != null && cs.Rows.Count > 0 && cs.Columns.Contains("ColorCode") && cs.Columns.Contains("SizeCode");
            if (useCs)
            {
                foreach (DataRow r in cs.Rows)
                {
                    string c = G(r, "ColorCode"), s = G(r, "SizeCode");
                    if (!data.ContainsKey(c)) { data[c] = new Dictionary<string, decimal>(); colors.Add(c); }
                    if (!sizes.Contains(s)) sizes.Add(s);
                    decimal q = N(r, "Qty", "OrderQty");
                    decimal old; data[c].TryGetValue(s, out old); data[c][s] = old + q;
                    string sd = D(GD(r, "ShipDate", "ShipmentDate"));
                    if (sd != "" && !ship.ContainsKey(c)) ship[c] = sd;
                }
                sizes = sizes.OrderBy(x => SizeRank(x)).ThenBy(x => x).ToList();
            }
            else
            {
                // fallback: বুকিং লাইন থেকে কালার-wise Qty (একই কালারের Part এর সর্বোচ্চ Qty)
                sizes.Add("ALL");
                foreach (var g in bk.AsEnumerable().GroupBy(r => G(r, "ColorCode")))
                {
                    colors.Add(g.Key);
                    data[g.Key] = new Dictionary<string, decimal>();
                    data[g.Key]["ALL"] = g.Max(r => N(r, "Qty"));
                }
            }

            string hdrShip = D(GD(h, "ShipmentDate", "ShipDate", "DeliveryDate"));

            sb.Append("<div class='sec-title'>Order Breakdown</div>");
            sb.Append("<table class='t'><tr><th class='ob'>Style No</th><th class='ob'>Po No</th><th class='ob' style='min-width:200px'>Main Color</th><th class='ob'>Ship Date</th>");
            foreach (string s in sizes) sb.Append("<th class='ob'>" + H(s) + "</th>");
            sb.Append("<th class='ob'>Total</th></tr>");

            Dictionary<string, decimal> colTot = new Dictionary<string, decimal>();
            decimal grand = 0m;
            foreach (string c in colors)
            {
                string sd; if (!ship.TryGetValue(c, out sd)) sd = hdrShip;
                sb.Append("<tr><td>" + H(styleNo) + "</td><td>" + H(poNo) + "</td><td style='text-align:left'>" + H(c) + "</td><td>" + H(sd) + "</td>");
                decimal rowTot = 0m;
                foreach (string s in sizes)
                {
                    decimal q; data[c].TryGetValue(s, out q);
                    rowTot += q;
                    decimal ct; colTot.TryGetValue(s, out ct); colTot[s] = ct + q;
                    sb.Append("<td class='num'>" + q.ToString("N0", CultureInfo.InvariantCulture) + "</td>");
                }
                grand += rowTot;
                sb.Append("<td class='num'><b>" + rowTot.ToString("N0", CultureInfo.InvariantCulture) + "</b></td></tr>");
            }
            sb.Append("<tr class='gt'><td colspan='4' class='num'>Grand Total</td>");
            foreach (string s in sizes)
            {
                decimal q; colTot.TryGetValue(s, out q);
                sb.Append("<td class='num'>" + q.ToString("N0", CultureInfo.InvariantCulture) + "</td>");
            }
            sb.Append("<td class='num'>" + grand.ToString("N0", CultureInfo.InvariantCulture) + "</td></tr></table>");

            // PO তে TotalQty / OrderQty কলাম থাকলে সেটাই ব্যবহার
            decimal poQty = N(h, "OrderQty", "TotalQty", "POQty");
            return poQty > 0 ? poQty : grand;
        }

        // ---------------- FABRIC BOOKING + YARN ----------------
        // প্রতিটি ফেব্রিকের টেবিলে:
        //   * Finish Dia ও Fin. Con/Dz এখন প্রতি লাইনে (Color + Part + Dia + Cons) আলাদা — একাধিক Dia থাকলে আলাদা লাইনে আসে
        //   * সাইজ কলামে ঐ লাইনের সাইজ-wise Kg
        //   * Stripe ফেব্রিক হলে টেবিলের নিচে Stripe Pattern (মাপ + একক + %) এবং শেষে Yarn Required (রঙ-ভিত্তিক)
        private void AppendFabrics(StringBuilder sb, DataTable bk, Dictionary<string, string> stMap)
        {
            // yarn description -> label (A, B, C ...)  [Yarn Desc কলাম থাকলে]
            Dictionary<string, string> yarnLabel = new Dictionary<string, string>();
            Dictionary<string, decimal> yarnQty = new Dictionary<string, decimal>();
            List<string> yarnOrder = new List<string>();

            // Stripe Yarn Required: "রঙ\tসুতা" -> Kg
            Dictionary<string, decimal> stripeYarn = new Dictionary<string, decimal>();
            List<string> stripeYarnOrder = new List<string>();

            // Fabric Summary: "GMT Color\tFabric Name" -> [Fin, Grey, Length]
            Dictionary<string, decimal[]> stripeSum = new Dictionary<string, decimal[]>();
            List<string> stripeSumOrder = new List<string>();

            var fabGroups = bk.AsEnumerable()
                .GroupBy(r => G(r, "FabricCode") + "|" + G(r, "FabricName") + "|" + G(r, "GSM") + "|" + G(r, "FabricForm"));

            int n = 0;
            foreach (var fg in fabGroups)
            {
                n++;
                DataRow first = fg.First();
                string yarnDesc = G(first, "YarnDesc", "YarnDescription", "YarnCount", "Yarn");
                if (yarnDesc.Equals("Yes", StringComparison.OrdinalIgnoreCase) || yarnDesc.Equals("No", StringComparison.OrdinalIgnoreCase)) yarnDesc = "";
                string yLabel = "";
                if (yarnDesc != "")
                {
                    if (!yarnLabel.TryGetValue(yarnDesc, out yLabel))
                    {
                        yLabel = ((char)('A' + yarnLabel.Count)).ToString();
                        yarnLabel[yarnDesc] = yLabel; yarnOrder.Add(yarnDesc); yarnQty[yarnDesc] = 0m;
                    }
                }

                bool fabHasStripe = fg.Any(r => IsTrue(G(r, "IsStripe")) && G(r, "StripeKey") != "");

                sb.Append("<div class='fab-line'>(" + n + ") Fabric: " + H(G(first, "FabricName")) +
                          " &nbsp;&nbsp; Fabric Form: " + H(G(first, "FabricForm").ToUpper()));
                if (yarnDesc != "") sb.Append(" &nbsp;&nbsp; <b>Yarn:</b>(" + yLabel + ") " + H(yarnDesc));
                if (fabHasStripe) sb.Append(" &nbsp;&nbsp; <b>Yarn Dyed: Stripe</b>");
                sb.Append("</div>");

                // এই ফেব্রিকের সাইজ কলাম
                List<string> sizes = fg.Select(r => SzOf(r)).Distinct()
                                       .OrderBy(s => SizeRank(s)).ThenBy(s => s).ToList();
                if (sizes.Count == 0) sizes.Add("ALL SIZE");

                const int fixedCols = 7;   // Color, Fabric Color, Part, Lab, GSM, Dia, Con

                sb.Append("<table class='t' style='width:100%'>");
                sb.Append("<tr><th rowspan='2'>GMT Color</th><th rowspan='2'>Fabric Color</th><th rowspan='2'>GMT Part</th><th rowspan='2'>Lab<br/>Ref.LD</th><th rowspan='2'>GSM</th>");
                sb.Append("<th rowspan='2'>Finish<br/>Dia</th><th rowspan='2'>Fin. Con<br/>/Dz</th>");
                sb.Append("<th colspan='" + sizes.Count + "'>Size wise Fabric (Fin)</th>");
                sb.Append("<th rowspan='2'>Total<br/>Fabric Fin</th><th rowspan='2'>Total Yarn<br/>Grey</th><th rowspan='2'>Total Finish<br/>Fabric(Length)</th><th rowspan='2'>Yarn</th>");
                sb.Append("<th rowspan='2'>Fabric<br/>Wastage %</th><th rowspan='2'>GMT<br/>Wastage %</th><th rowspan='2'>Sample<br/>Fabric Qty</th><th rowspan='2'>UOM</th></tr>");
                sb.Append("<tr>");
                foreach (string s in sizes) sb.Append("<th>" + H(s) + "</th>");
                sb.Append("</tr>");

                decimal tFin = 0m, tGrey = 0m, tLen = 0m, tSample = 0m;
                Dictionary<string, decimal> sizeTot = new Dictionary<string, decimal>();

                // এক লাইন = Color + Part + Part Size + Dia + Cons + Lab + Loss% + Extra% + Stripe
                var lineGroups = fg.GroupBy(r =>
                    G(r, "ColorCode") + "|" + G(r, "PartName") + "|" + G(r, "PartSize") + "|" +
                    G(r, "FinishDia", "Dia") + "|" + Num(N(r, "KgPerDzn")) + "|" + G(r, "LabRef", "LabRefLD") + "|" +
                    Num(N(r, "LossPct", "FabricWastagePct")) + "|" + Num(N(r, "ExtraCutPct", "GmtLossPct", "GmtWastagePct", "GMTWastage")) + "|" +
                    G(r, "StripeKey"));

                foreach (var rg in lineGroups)
                {
                    DataRow r1 = rg.First();
                    decimal fin = 0m;
                    StringBuilder cells = new StringBuilder();
                    foreach (string s in sizes)
                    {
                        decimal kg = rg.Where(r => SzOf(r) == s).Sum(r => N(r, "TotalKg"));
                        fin += kg;
                        decimal st; sizeTot.TryGetValue(s, out st); sizeTot[s] = st + kg;
                        cells.Append("<td class='num'>" + (kg == 0m ? "" : F2(kg)) + "</td>");
                    }
                    decimal len = rg.Sum(r => N(r, "TotalYd"));

                    // Fabric Wastage % = Process Loss %, GMT Wastage % = Extra Cutting %
                    decimal fabW = N(r1, "LossPct", "FabricWastagePct");
                    decimal gmtW = N(r1, "ExtraCutPct", "GmtLossPct", "GmtWastagePct", "GMTWastage");

                    // Grey = Fin / (1 - wastage%)
                    decimal grey = rg.Sum(r =>
                    {
                        decimal w = N(r, "LossPct", "FabricWastagePct");
                        decimal kg = N(r, "TotalKg");
                        return (w > 0m && w < 100m) ? kg / (1m - w / 100m) : kg;
                    });

                    decimal sample = N(r1, "SampleQty", "SampleFabricQty");
                    string uom = G(r1, "UOM", "Uom"); if (uom == "") uom = "KG";

                    tFin += fin; tGrey += grey; tLen += len; tSample += sample;
                    if (yarnDesc != "") yarnQty[yarnDesc] += grey;

                    // কালার + ফেব্রিকের নাম অনুযায়ী Fin / Grey / Length
                    string fabLabel = G(r1, "FabricName", "FabricCode");
                    string sumKey = G(r1, "ColorCode") + "\t" + fabLabel;
                    if (!stripeSum.ContainsKey(sumKey)) { stripeSum[sumKey] = new decimal[3]; stripeSumOrder.Add(sumKey); }
                    stripeSum[sumKey][0] += fin;
                    stripeSum[sumKey][1] += grey;
                    stripeSum[sumKey][2] += len;

                    // Stripe হলে Grey কেজি রঙ অনুযায়ী ভাগ (মোট মাপ = ১০০%)
                    string sk = G(r1, "StripeKey");
                    bool isStripe = IsTrue(G(r1, "IsStripe")) && sk != "";
                    if (isStripe && stMap.ContainsKey(sk))
                    {
                        List<StripeItem> items = StripeHelper.Parse(stMap[sk]);
                        decimal sTot = items.Sum(i => i.Measure);
                        if (sTot > 0m)
                            foreach (StripeItem it in items)
                            {
                                string yk = it.YarnColor + "\t" + it.YarnDesc;
                                if (!stripeYarn.ContainsKey(yk)) { stripeYarn[yk] = 0m; stripeYarnOrder.Add(yk); }
                                stripeYarn[yk] += grey * it.Measure / sTot;
                            }
                    }

                    string part = G(r1, "PartName");
                    string partSize = G(r1, "PartSize");
                    if (partSize != "") part += " (" + partSize + ")";

                    sb.Append("<tr><td>" + H(G(r1, "ColorCode")) + "</td><td>" + H(G(r1, "FabricColor", "ColorCode")) + "</td><td>" + H(part) + "</td>");
                    sb.Append("<td>" + H(G(r1, "LabRef", "LabRefLD")) + "</td><td>" + H(G(r1, "GSM")) + "</td>");
                    sb.Append("<td class='fin'>" + H(G(r1, "FinishDia", "Dia")) + "</td>");
                    decimal kd = N(r1, "KgPerDzn");
                    sb.Append("<td class='fin'>" + (kd == 0m ? "" : kd.ToString("0.###", CultureInfo.InvariantCulture)) + "</td>");
                    sb.Append(cells.ToString());
                    sb.Append("<td class='num'>" + F2(fin) + "</td><td class='num'>" + F2(grey) + "</td><td class='num'>" + F2(len) + "</td>");
                    sb.Append("<td>" + (isStripe ? "Stripe" : yLabel) + "</td><td>" + (fabW == 0 ? "" : fabW.ToString("0.##", CultureInfo.InvariantCulture)) + "</td>");
                    sb.Append("<td>" + (gmtW == 0 ? "" : gmtW.ToString("0.##", CultureInfo.InvariantCulture)) + "</td>");
                    sb.Append("<td>" + F2(sample) + "</td><td>" + H(uom.ToUpper()) + "</td></tr>");
                }

                sb.Append("<tr class='gt'><td colspan='" + fixedCols + "' class='num'>Grand Total</td>");
                foreach (string s in sizes) { decimal st; sizeTot.TryGetValue(s, out st); sb.Append("<td class='num'>" + F2(st) + "</td>"); }
                sb.Append("<td class='num'>" + F2(tFin) + "</td><td class='num'>" + F2(tGrey) + "</td><td class='num'>" + F2(tLen) + "</td>");
                sb.Append("<td></td><td></td><td></td><td>" + F2(tSample) + "</td><td></td></tr></table>");

                // ---- Stripe Pattern (এই ফেব্রিকের প্রতিটি স্ট্রাইপ ডিজাইন) ----
                foreach (var sg in fg.Where(r => IsTrue(G(r, "IsStripe")) && G(r, "StripeKey") != "").GroupBy(r => G(r, "StripeKey")))
                {
                    string pat;
                    if (!stMap.TryGetValue(sg.Key, out pat)) continue;
                    List<StripeItem> items = StripeHelper.Parse(pat);
                    if (items.Count == 0) continue;

                    decimal sTot = items.Sum(i => i.Measure);
                    string unit = items[0].Unit;
                    string colorsUsing = string.Join(", ", sg.Select(r => G(r, "ColorCode")).Distinct());

                    sb.Append("<div class='fab-line'><b>Stripe Pattern</b> (1 repeat) &nbsp; GMT Color: " + H(colorsUsing) + "</div>");
                    sb.Append("<table class='t' style='min-width:520px'>");
                    sb.Append("<tr><th>SL#</th><th>Yarn Color</th><th>Yarn Count / Desc</th><th>Measurement" + (unit != "" ? " (" + H(unit) + ")" : "") + "</th><th>% Use</th></tr>");
                    int si = 0;
                    foreach (StripeItem it in items)
                    {
                        si++;
                        decimal pc = sTot > 0m ? it.Measure * 100m / sTot : 0m;
                        sb.Append("<tr><td>" + si + "</td><td style='text-align:left'>" + H(it.YarnColor) + "</td><td style='text-align:left'>" + H(it.YarnDesc) +
                                  "</td><td class='num'>" + Num(it.Measure) + "</td><td class='num'>" + pc.ToString("0.0", CultureInfo.InvariantCulture) + "%</td></tr>");
                    }
                    sb.Append("<tr class='gt'><td colspan='3' class='num'>Total</td><td class='num'>" + Num(sTot) + (unit != "" ? " " + H(unit) : "") + "</td><td class='num'>100%</td></tr></table>");
                }
            }

            if (bk.Rows.Count == 0)
                sb.Append("<div class='fab-line'><i>No fabric booking found for this PO.</i></div>");

            // Yarn Required Summary (Yarn Desc কলাম থাকলে)
            if (yarnOrder.Count > 0)
            {
                sb.Append("<table class='t' style='margin-top:12px;min-width:480px'>");
                sb.Append("<tr><th colspan='5'>Yarn Required Summary</th></tr>");
                sb.Append("<tr><th>SL#</th><th>Yarn Description</th><th>Color</th><th>Qty (KG)</th><th>Total Qty (KG)</th></tr>");
                int i = 0; decimal tot = 0m;
                foreach (string y in yarnOrder)
                {
                    i++; tot += yarnQty[y];
                    sb.Append("<tr><td>" + i + "</td><td>" + H(y) + "</td><td></td><td class='num'>" + F2(yarnQty[y]) + "</td><td class='num'><b>" + F2(yarnQty[y]) + "</b></td></tr>");
                }
                sb.Append("<tr><td colspan='3'><b>Total</b></td><td class='num'><b>" + F2(tot) + "</b></td><td class='num'><b>" + F2(tot) + "</b></td></tr></table>");
            }

            // Yarn Required (Stripe, Yarn Dyed) — Total Yarn Grey কে স্ট্রাইপের % অনুযায়ী রঙ-ভিত্তিক ভাগ
            if (stripeYarnOrder.Count > 0)
            {
                sb.Append("<table class='t' style='margin-top:12px;min-width:480px'>");
                sb.Append("<tr><th colspan='4'>Yarn Required (Stripe, Yarn Dyed)</th></tr>");
                sb.Append("<tr><th>SL#</th><th>Yarn Color</th><th>Yarn Desc</th><th>Qty (KG)</th></tr>");
                int k = 0; decimal t = 0m;
                foreach (string yk in stripeYarnOrder.OrderBy(x => x.Split('\t')[0]))
                {
                    k++;
                    string[] p = yk.Split('\t');
                    decimal kg = stripeYarn[yk]; t += kg;
                    sb.Append("<tr><td>" + k + "</td><td style='text-align:left'>" + H(p[0]) + "</td><td style='text-align:left'>" + H(p.Length > 1 ? p[1] : "") +
                              "</td><td class='num'>" + F2(kg) + "</td></tr>");
                }
                sb.Append("<tr class='gt'><td colspan='3' class='num'>Total</td><td class='num'>" + F2(t) + "</td></tr></table>");
            }

            // Stripe Summary — কোন GMT Color এর কোন Stripe এ কতটুকু ফেব্রিক লাগছে
            if (stripeSumOrder.Count > 0)
            {
                sb.Append("<div class='sec-title' style='margin-top:14px'>Fabric wise Summary (Color wise)</div>");
                sb.Append("<table class='t' style='min-width:760px'>");
                sb.Append("<tr><th>SL#</th><th>GMT Color</th><th>Fabric Name</th>" +
                          "<th>Total<br/>Fabric Fin</th><th>Total Yarn<br/>Grey</th><th>Total Finish<br/>Fabric(Length)</th></tr>");

                int sl = 0;
                decimal gFin = 0m, gGrey = 0m, gLen = 0m;
                foreach (var cg in stripeSumOrder.GroupBy(x => x.Split('\t')[0]))
                {
                    decimal cFin = 0m, cGrey = 0m, cLen = 0m;
                    foreach (string key in cg)
                    {
                        string[] p = key.Split('\t');
                        decimal[] v = stripeSum[key];
                        sl++;
                        cFin += v[0]; cGrey += v[1]; cLen += v[2];
                        sb.Append("<tr><td>" + sl + "</td><td style='text-align:left'>" + H(p[0]) + "</td><td style='text-align:left'>" + H(p.Length > 1 ? p[1] : "") +
                                  "</td><td class='num'>" + F2(v[0]) + "</td><td class='num'>" + F2(v[1]) + "</td><td class='num'>" + F2(v[2]) + "</td></tr>");
                    }
                    gFin += cFin; gGrey += cGrey; gLen += cLen;
                    sb.Append("<tr class='gt'><td colspan='3' class='num'>" + H(cg.Key) + " Total</td><td class='num'>" +
                              F2(cFin) + "</td><td class='num'>" + F2(cGrey) + "</td><td class='num'>" + F2(cLen) + "</td></tr>");
                }
                sb.Append("<tr class='gt'><td colspan='3' class='num'>Grand Total</td><td class='num'>" + F2(gFin) + "</td><td class='num'>" +
                          F2(gGrey) + "</td><td class='num'>" + F2(gLen) + "</td></tr></table>");
            }

            sb.Append("<div class='fab-line'><b>Special Treatment:</b></div>");
        }

        // ---------------- SIGNATURE ----------------
        private void AppendSign(StringBuilder sb, DataRow h)
        {
            string merchant = G(h, "DealingMerchant", "MerchantName");
            sb.Append("<div style='margin-top:30px;margin-left:50px'>" + H(merchant) + "</div>");
            sb.Append("<div class='sign' style='margin-top:20px'>");
            foreach (string s in new[] { "Prepared By", "Approved By", "Team Leader", "Planning", "Authorised" })
                sb.Append("<div>" + s + "</div>");
            sb.Append("</div>");
        }
    }
}
