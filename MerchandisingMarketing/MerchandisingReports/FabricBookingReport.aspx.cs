using Nexa_ERP.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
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

        // ---- সেটিং (ইউজার অনুযায়ী ডাটাবেসে সেভ হয়) ----
        // কলাম: Report_Column_Settings  (ReportKey = "FabricBookingSheet.<টেবিল>")
        // স্বাক্ষর: Report_Signature_Settings (ReportKey = "FabricBookingSheet")
        const string ReportKey = "FabricBookingSheet";
        const int MaxSigns = 10;
        const int MaxSignLen = 60;
        static readonly string[] TableKeys = { "breakdown", "fabric", "stripe", "stripeyarn", "fabsum" };

        SqlConnection con;
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();

        List<SigItem> signs;                       // এই ইউজারের স্বাক্ষর (সেভ করা বা ডিফল্ট)
        string tablesScript = "";                  // window.RPT_TABLES (শীট আঁকা হলে)
        Dictionary<string, List<ColSet>> colCache = new Dictionary<string, List<ColSet>>();

        // ডাটাবেসে জমা: k = কলামের key, v = দেখাবে কিনা (তালিকার ক্রমই কলামের ক্রম)
        public class ColSet { public string k { get; set; } public bool v { get; set; } }
        // স্বাক্ষর: t = লেখা, v = দেখাবে কিনা
        public class SigItem { public string t { get; set; } public bool v { get; set; } }

        // ---------- টেবিলের কলাম ও সারির মডেল ----------
        class TCol
        {
            public string Key, Label;
            public string Head = "";        // <th> এর ভেতরের HTML
            public string HeadRaw;          // তৈরি করা একাধিক <th> (যেমন সাইজ-wise হেডার)
            public string SubRaw;           // দ্বিতীয় হেডার সারির <th> গুলো (সাইজ নাম)
            public string ThCls = "", ThStyle = "", Cls = "";
            public int Span = 1;
            public bool Visible = true, Num, Raw, Left;
        }

        class TRow
        {
            public bool Sub;                // মোট / সাবটোটাল সারি
            public string Label = "";
            public Dictionary<string, string> V = new Dictionary<string, string>();   // key -> HTML
        }

        // ============================================================
        // PAGE LOAD
        // ============================================================
        protected void Page_Load(object sender, EventArgs e)
        {
            // সেটিং সেভ / রিসেটের অনুরোধ (JS থেকে POST) — শীট আঁকার আগেই শেষ
            string act = Request.QueryString["action"];
            if (act == "savecols") { SaveColumns(); return; }
            if (act == "savesign") { SaveSigns(); return; }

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

        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (signs == null) signs = LoadSigns() ?? DefaultSigns();
            litSettings.Text = SignsScript(signs) + tablesScript;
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

        // সেটিং টেবিলের জন্য আলাদা কানেকশন
        private SqlConnection OpenCon()
        {
            SqlConnection c = conn.openConnection();
            if (c.State != ConnectionState.Open) c.Open();
            return c;
        }

        private long UserCode
        {
            get
            {
                long u;
                if (Session["UserID"] != null && long.TryParse(Convert.ToString(Session["UserID"]), out u)) return u;
                return 1;
            }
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
        private static string F0(decimal v) { return v.ToString("N0", CultureInfo.InvariantCulture); }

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

                // স্বাক্ষর: সেভ করা থাকলে সেটি, নইলে ডিফল্ট
                signs = LoadSigns() ?? DefaultSigns();

                StringBuilder sb = new StringBuilder();
                AppendHeader(sb, h);
                decimal orderQty = AppendBreakdown(sb, h, cs, bk);
                AppendFabrics(sb, bk, stMap);
                AppendSign(sb, h);

                // Order Qty হেডারে বসানো (ডাটাবেসে না থাকলে breakdown এর মোট)
                litSheet.Text = sb.ToString().Replace("{{ORDERQTY}}", orderQty.ToString("N0", CultureInfo.InvariantCulture));
                tablesScript = TablesScript();
                pnlSheet.Visible = true;
            }
            catch (Exception ex)
            {
                CloseConnection();
                ShowAlert("Sheet error: " + ex.Message);
            }
        }

        // ============================================================
        // টেবিল ইঞ্জিন: কলাম সেটিং (দেখানো/লুকানো/ক্রম) প্রয়োগ করে HTML টেবিল বানায়
        // ============================================================
        string Table(string tkey, List<TCol> defs, List<TRow> rows, string attr)
        {
            var cols = Arrange(tkey, defs).Where(c => c.Visible).ToList();
            if (cols.Count == 0) return "";

            bool needSub = cols.Any(c => c.SubRaw != null);
            var sb = new StringBuilder("<table class='t'" + attr + ">");

            // হেডার
            sb.Append("<tr>");
            foreach (var c in cols)
            {
                string cls = c.ThCls != "" ? " class='" + c.ThCls + "'" : "";
                string st = c.ThStyle != "" ? " style='" + c.ThStyle + "'" : "";
                if (c.HeadRaw != null) sb.Append(c.HeadRaw);
                else if (c.SubRaw != null) sb.Append("<th colspan='" + c.Span + "'" + cls + st + ">" + c.Head + "</th>");
                else sb.Append("<th" + (needSub ? " rowspan='2'" : "") + cls + st + ">" + c.Head + "</th>");
            }
            sb.Append("</tr>");
            if (needSub)
            {
                sb.Append("<tr>");
                foreach (var c in cols) if (c.SubRaw != null) sb.Append(c.SubRaw);
                sb.Append("</tr>");
            }

            // মোট সারিতে লেবেল বসবে শুরুর অ-সংখ্যার কলামগুলো জুড়ে
            int lead = 0;
            while (lead < cols.Count && !cols[lead].Num) lead++;

            foreach (var r in rows)
            {
                sb.Append(r.Sub ? "<tr class='gt'>" : "<tr>");
                int k = 0;
                if (r.Sub && lead > 0)
                {
                    sb.Append("<td colspan='" + lead + "' class='num'>" + H(r.Label) + "</td>");
                    k = lead;
                }
                for (; k < cols.Count; k++)
                {
                    var c = cols[k];
                    string v; if (!r.V.TryGetValue(c.Key, out v)) v = "";

                    if (c.Raw)
                    {
                        sb.Append(v != "" ? v : string.Concat(Enumerable.Repeat("<td></td>", c.Span)));
                        continue;
                    }
                    if (r.Sub && lead == 0 && k == 0 && r.Label != "") v = "<b>" + H(r.Label) + "</b> " + v;

                    string cls = ((c.Num ? "num " : "") + c.Cls).Trim();
                    sb.Append("<td" + (cls != "" ? " class='" + cls + "'" : "") + (c.Left ? " style='text-align:left'" : "") + ">" + v + "</td>");
                }
                sb.Append("</tr>");
            }
            return sb.Append("</table>").ToString();
        }

        // ---------- কলামের তালিকা (ডিফল্ট ক্রম) ----------
        List<TCol> BreakdownCols(List<string> sizes)
        {
            var sh = new StringBuilder();
            foreach (string s in sizes) sh.Append("<th class='ob'>" + H(s) + "</th>");
            return new List<TCol>
            {
                new TCol { Key = "style", Label = "Style No", Head = "Style No", ThCls = "ob" },
                new TCol { Key = "po", Label = "Po No", Head = "Po No", ThCls = "ob" },
                new TCol { Key = "color", Label = "Main Color", Head = "Main Color", ThCls = "ob", ThStyle = "min-width:200px", Left = true },
                new TCol { Key = "ship", Label = "Ship Date", Head = "Ship Date", ThCls = "ob" },
                new TCol { Key = "sizes", Label = "সাইজ কলামগুলো (Size wise Qty)", HeadRaw = sh.ToString(), Span = Math.Max(1, sizes.Count), Num = true, Raw = true },
                new TCol { Key = "total", Label = "Total", Head = "Total", ThCls = "ob", Num = true }
            };
        }

        List<TCol> FabCols(List<string> sizes)
        {
            var sub = new StringBuilder();
            foreach (string s in sizes) sub.Append("<th>" + H(s) + "</th>");
            return new List<TCol>
            {
                new TCol { Key = "color", Label = "GMT Color", Head = "GMT Color" },
                new TCol { Key = "fabcolor", Label = "Fabric Color", Head = "Fabric Color" },
                new TCol { Key = "part", Label = "GMT Part", Head = "GMT Part" },
                new TCol { Key = "lab", Label = "Lab Ref.LD", Head = "Lab<br/>Ref.LD" },
                new TCol { Key = "gsm", Label = "GSM", Head = "GSM" },
                new TCol { Key = "dia", Label = "Finish Dia", Head = "Finish<br/>Dia", Cls = "fin" },
                new TCol { Key = "con", Label = "Fin. Con/Dz", Head = "Fin. Con<br/>/Dz", Cls = "fin" },
                new TCol { Key = "sizes", Label = "সাইজ কলামগুলো (Size wise Fabric Fin)", Head = "Size wise Fabric (Fin)", SubRaw = sub.ToString(), Span = Math.Max(1, sizes.Count), Num = true, Raw = true },
                new TCol { Key = "fin", Label = "Total Fabric Fin", Head = "Total<br/>Fabric Fin", Num = true },
                new TCol { Key = "grey", Label = "Total Yarn Grey", Head = "Total Yarn<br/>Grey", Num = true },
                new TCol { Key = "len", Label = "Total Finish Fabric (Length)", Head = "Total Finish<br/>Fabric(Length)", Num = true },
                new TCol { Key = "yarn", Label = "Yarn", Head = "Yarn" },
                new TCol { Key = "fabw", Label = "Fabric Wastage %", Head = "Fabric<br/>Wastage %" },
                new TCol { Key = "gmtw", Label = "GMT Wastage %", Head = "GMT<br/>Wastage %" },
                new TCol { Key = "sample", Label = "Sample Fabric Qty", Head = "Sample<br/>Fabric Qty" },
                new TCol { Key = "uom", Label = "UOM", Head = "UOM" }
            };
        }

        List<TCol> StripeCols(string unit)
        {
            return new List<TCol>
            {
                new TCol { Key = "sl", Label = "SL#", Head = "SL#" },
                new TCol { Key = "ycolor", Label = "Yarn Color", Head = "Yarn Color", Left = true },
                new TCol { Key = "ydesc", Label = "Yarn Count / Desc", Head = "Yarn Count / Desc", Left = true },
                new TCol { Key = "measure", Label = "Measurement", Head = "Measurement" + (unit != "" ? " (" + H(unit) + ")" : ""), Num = true },
                new TCol { Key = "pct", Label = "% Use", Head = "% Use", Num = true }
            };
        }

        List<TCol> StripeYarnCols()
        {
            return new List<TCol>
            {
                new TCol { Key = "sl", Label = "SL#", Head = "SL#" },
                new TCol { Key = "ycolor", Label = "Yarn Color", Head = "Yarn Color", Left = true },
                new TCol { Key = "ydesc", Label = "Yarn Desc", Head = "Yarn Desc", Left = true },
                new TCol { Key = "qty", Label = "Qty (KG)", Head = "Qty (KG)", Num = true }
            };
        }

        List<TCol> FabSumCols()
        {
            return new List<TCol>
            {
                new TCol { Key = "sl", Label = "SL#", Head = "SL#" },
                new TCol { Key = "color", Label = "GMT Color", Head = "GMT Color", Left = true },
                new TCol { Key = "fabric", Label = "Fabric Name", Head = "Fabric Name", Left = true },
                new TCol { Key = "fin", Label = "Total Fabric Fin", Head = "Total<br/>Fabric Fin", Num = true },
                new TCol { Key = "grey", Label = "Total Yarn Grey", Head = "Total Yarn<br/>Grey", Num = true },
                new TCol { Key = "len", Label = "Total Finish Fabric (Length)", Head = "Total Finish<br/>Fabric(Length)", Num = true }
            };
        }

        // ---------- সেভ করা কলাম সেটিং প্রয়োগ ----------
        List<ColSet> GetSaved(string tkey)
        {
            List<ColSet> r;
            if (colCache.TryGetValue(tkey, out r)) return r;

            r = null;
            try
            {
                using (SqlConnection c = OpenCon())
                using (var cmd = new SqlCommand(
                    "IF OBJECT_ID('dbo.Report_Column_Settings','U') IS NULL SELECT NULL " +
                    "ELSE SELECT ColumnsJson FROM dbo.Report_Column_Settings WHERE ReportKey=@r AND UserCode=@u", c))
                {
                    cmd.Parameters.Add("@r", SqlDbType.NVarChar, 100).Value = ReportKey + "." + tkey;
                    cmd.Parameters.Add("@u", SqlDbType.BigInt).Value = UserCode;
                    object o = cmd.ExecuteScalar();
                    if (o != null && o != DBNull.Value)
                        r = new JavaScriptSerializer().Deserialize<List<ColSet>>(Convert.ToString(o));
                }
            }
            catch { r = null; }

            colCache[tkey] = r;
            return r;
        }

        List<TCol> Arrange(string tkey, List<TCol> defs)
        {
            var saved = GetSaved(tkey);
            if (saved == null || saved.Count == 0) return defs;

            var res = new List<TCol>();
            foreach (var s in saved)
            {
                var c = defs.FirstOrDefault(x => x.Key == s.k);
                if (c != null && !res.Contains(c)) { c.Visible = s.v; res.Add(c); }
            }

            // পরে যোগ হওয়া নতুন কলাম (সেভ করা তালিকায় নেই) নিজের জায়গায় বসবে
            for (int i = 0; i < defs.Count; i++)
            {
                if (res.Contains(defs[i])) continue;
                int pos = 0;
                for (int j = i - 1; j >= 0; j--)
                {
                    int idx = res.IndexOf(defs[j]);
                    if (idx >= 0) { pos = idx + 1; break; }
                }
                defs[i].Visible = true;
                res.Insert(pos, defs[i]);
            }

            if (!res.Any(x => x.Visible)) foreach (var x in res) x.Visible = true;
            return res;
        }

        // "Columns" ডায়ালগের জন্য সব টেবিলের কলাম-তালিকা
        string TablesScript()
        {
            var one = new List<string> { "ALL" };
            var list = new List<object>
            {
                Info("breakdown", "Order Breakdown", BreakdownCols(one)),
                Info("fabric", "Fabric Booking Table", FabCols(one)),
                Info("stripe", "Stripe Pattern", StripeCols("")),
                Info("stripeyarn", "Yarn Required (Stripe, Yarn Dyed)", StripeYarnCols()),
                Info("fabsum", "Fabric wise Summary (Color wise)", FabSumCols())
            };
            string json = new JavaScriptSerializer().Serialize(list).Replace("</", "<\\/");
            return "<script>window.RPT_TABLES=" + json + ";</script>";
        }

        object Info(string key, string title, List<TCol> defs)
        {
            var all = Arrange(key, defs);
            return new { k = key, t = title, cols = all.Select(c => new { k = c.Key, t = c.Label, v = c.Visible }).ToList() };
        }

        // ---------- কলাম সেটিং সেভ / রিসেট ----------
        void SaveColumns()
        {
            var ser = new JavaScriptSerializer();
            bool ok = false;
            string msg = "";
            try
            {
                bool reset = Request.Form["reset"] == "1";
                using (SqlConnection c = OpenCon())
                {
                    EnsureColTable(c);

                    if (reset)
                    {
                        string t = Request.Form["t"] ?? "all";
                        using (var cmd = new SqlCommand(
                            t == "all"
                                ? "DELETE FROM dbo.Report_Column_Settings WHERE UserCode=@u AND ReportKey LIKE @p"
                                : "DELETE FROM dbo.Report_Column_Settings WHERE UserCode=@u AND ReportKey=@k", c))
                        {
                            cmd.Parameters.Add("@u", SqlDbType.BigInt).Value = UserCode;
                            if (t == "all") cmd.Parameters.Add("@p", SqlDbType.NVarChar, 100).Value = ReportKey + ".%";
                            else
                            {
                                if (!TableKeys.Contains(t)) throw new Exception("অজানা টেবিল।");
                                cmd.Parameters.Add("@k", SqlDbType.NVarChar, 100).Value = ReportKey + "." + t;
                            }
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        var all = ser.Deserialize<Dictionary<string, List<ColSet>>>(Request.Form["json"] ?? "{}");
                        if (all == null || all.Count == 0) throw new Exception("কোনো সেটিং পাওয়া যায়নি।");

                        foreach (var kv in all)
                        {
                            if (!TableKeys.Contains(kv.Key)) continue;
                            var list = kv.Value;
                            if (list == null || list.Count == 0 || !list.Any(x => x.v))
                                throw new Exception("প্রতিটি টেবিলে কমপক্ষে একটি কলাম দেখাতে হবে।");

                            string json = ser.Serialize(list.Select(x => new ColSet { k = x.k, v = x.v }).ToList());
                            using (var cmd = new SqlCommand(
                                "UPDATE dbo.Report_Column_Settings SET ColumnsJson=@j, UpdatedAt=GETDATE() WHERE ReportKey=@r AND UserCode=@u; " +
                                "IF @@ROWCOUNT=0 INSERT INTO dbo.Report_Column_Settings (ReportKey, UserCode, ColumnsJson) VALUES (@r, @u, @j);", c))
                            {
                                cmd.Parameters.Add("@r", SqlDbType.NVarChar, 100).Value = ReportKey + "." + kv.Key;
                                cmd.Parameters.Add("@u", SqlDbType.BigInt).Value = UserCode;
                                cmd.Parameters.Add("@j", SqlDbType.NVarChar, -1).Value = json;
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
                ok = true;
            }
            catch (Exception ex) { msg = ex.Message; }

            Response.Clear();
            Response.ContentType = "application/json";
            Response.Write(ser.Serialize(new { ok = ok, msg = msg }));
            Response.End();
        }

        static void EnsureColTable(SqlConnection c)
        {
            using (var cmd = new SqlCommand(
                "IF OBJECT_ID('dbo.Report_Column_Settings','U') IS NULL " +
                "CREATE TABLE dbo.Report_Column_Settings (" +
                " ID int IDENTITY(1,1) PRIMARY KEY," +
                " ReportKey nvarchar(100) NOT NULL," +
                " UserCode bigint NOT NULL," +
                " ColumnsJson nvarchar(max) NOT NULL," +
                " UpdatedAt datetime NOT NULL DEFAULT GETDATE()," +
                " CONSTRAINT UQ_Report_Column_Settings UNIQUE (ReportKey, UserCode))", c))
            {
                cmd.ExecuteNonQuery();
            }
        }

        // ============================================================
        // স্বাক্ষর (ফুটার) সেটিং
        // ============================================================
        static List<SigItem> DefaultSigns()
        {
            return new List<SigItem>
            {
                new SigItem { t = "Prepared By", v = true },
                new SigItem { t = "Approved By", v = true },
                new SigItem { t = "Team Leader", v = true },
                new SigItem { t = "Planning", v = true },
                new SigItem { t = "Authorised", v = true }
            };
        }

        // সেভ না থাকলে বা সমস্যা হলে null (= ডিফল্ট); "[]" সেভ থাকলে ফাঁকা তালিকা (সব মুছে দেওয়া)
        List<SigItem> LoadSigns()
        {
            try
            {
                using (SqlConnection c = OpenCon())
                using (var cmd = new SqlCommand(
                    "IF OBJECT_ID('dbo.Report_Signature_Settings','U') IS NULL SELECT NULL " +
                    "ELSE SELECT SignJson FROM dbo.Report_Signature_Settings WHERE ReportKey=@r AND UserCode=@u", c))
                {
                    cmd.Parameters.Add("@r", SqlDbType.NVarChar, 100).Value = ReportKey;
                    cmd.Parameters.Add("@u", SqlDbType.BigInt).Value = UserCode;
                    object o = cmd.ExecuteScalar();
                    if (o == null || o == DBNull.Value) return null;
                    return new JavaScriptSerializer().Deserialize<List<SigItem>>(Convert.ToString(o));
                }
            }
            catch { return null; }
        }

        string SignsScript(List<SigItem> list)
        {
            string json = new JavaScriptSerializer().Serialize(list.Select(s => new { t = s.t, v = s.v }).ToList());
            json = json.Replace("</", "<\\/");
            return "<script>window.RPT_SIGNS=" + json + ";</script>";
        }

        void SaveSigns()
        {
            var ser = new JavaScriptSerializer();
            bool ok = false;
            string msg = "";
            try
            {
                bool reset = Request.Form["reset"] == "1";
                string json = Request.Form["json"] ?? "";

                using (SqlConnection c = OpenCon())
                {
                    using (var cmd = new SqlCommand(
                        "IF OBJECT_ID('dbo.Report_Signature_Settings','U') IS NULL " +
                        "CREATE TABLE dbo.Report_Signature_Settings (" +
                        " ID int IDENTITY(1,1) PRIMARY KEY," +
                        " ReportKey nvarchar(100) NOT NULL," +
                        " UserCode bigint NOT NULL," +
                        " SignJson nvarchar(max) NOT NULL," +
                        " UpdatedAt datetime NOT NULL DEFAULT GETDATE()," +
                        " CONSTRAINT UQ_Report_Signature_Settings UNIQUE (ReportKey, UserCode))", c))
                    { cmd.ExecuteNonQuery(); }

                    if (reset)
                    {
                        using (var cmd = new SqlCommand("DELETE FROM dbo.Report_Signature_Settings WHERE ReportKey=@r AND UserCode=@u", c))
                        {
                            cmd.Parameters.Add("@r", SqlDbType.NVarChar, 100).Value = ReportKey;
                            cmd.Parameters.Add("@u", SqlDbType.BigInt).Value = UserCode;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        var list = ser.Deserialize<List<SigItem>>(json) ?? new List<SigItem>();
                        var clean = list
                            .Where(x => x != null && !string.IsNullOrWhiteSpace(x.t))
                            .Select(x => new SigItem
                            {
                                t = x.t.Trim().Length > MaxSignLen ? x.t.Trim().Substring(0, MaxSignLen) : x.t.Trim(),
                                v = x.v
                            })
                            .Take(MaxSigns)
                            .ToList();

                        using (var cmd = new SqlCommand(
                            "UPDATE dbo.Report_Signature_Settings SET SignJson=@j, UpdatedAt=GETDATE() WHERE ReportKey=@r AND UserCode=@u; " +
                            "IF @@ROWCOUNT=0 INSERT INTO dbo.Report_Signature_Settings (ReportKey, UserCode, SignJson) VALUES (@r, @u, @j);", c))
                        {
                            cmd.Parameters.Add("@r", SqlDbType.NVarChar, 100).Value = ReportKey;
                            cmd.Parameters.Add("@u", SqlDbType.BigInt).Value = UserCode;
                            cmd.Parameters.Add("@j", SqlDbType.NVarChar, -1).Value = ser.Serialize(clean);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                ok = true;
            }
            catch (Exception ex) { msg = ex.Message; }

            Response.Clear();
            Response.ContentType = "application/json";
            Response.Write(ser.Serialize(new { ok = ok, msg = msg }));
            Response.End();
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

            var rows = new List<TRow>();
            Dictionary<string, decimal> colTot = new Dictionary<string, decimal>();
            decimal grand = 0m;
            foreach (string c in colors)
            {
                string sd; if (!ship.TryGetValue(c, out sd)) sd = hdrShip;
                var tr = new TRow();
                tr.V["style"] = H(styleNo);
                tr.V["po"] = H(poNo);
                tr.V["color"] = H(c);
                tr.V["ship"] = H(sd);

                decimal rowTot = 0m;
                var cells = new StringBuilder();
                foreach (string s in sizes)
                {
                    decimal q; data[c].TryGetValue(s, out q);
                    rowTot += q;
                    decimal ct; colTot.TryGetValue(s, out ct); colTot[s] = ct + q;
                    cells.Append("<td class='num'>" + F0(q) + "</td>");
                }
                grand += rowTot;
                tr.V["sizes"] = cells.ToString();
                tr.V["total"] = "<b>" + F0(rowTot) + "</b>";
                rows.Add(tr);
            }

            var gt = new TRow { Sub = true, Label = "Grand Total" };
            var gcells = new StringBuilder();
            foreach (string s in sizes)
            {
                decimal q; colTot.TryGetValue(s, out q);
                gcells.Append("<td class='num'>" + F0(q) + "</td>");
            }
            gt.V["sizes"] = gcells.ToString();
            gt.V["total"] = F0(grand);
            rows.Add(gt);

            sb.Append("<div class='sec-title'>Order Breakdown</div>");
            sb.Append(Table("breakdown", BreakdownCols(sizes), rows, ""));

            // PO তে TotalQty / OrderQty কলাম থাকলে সেটাই ব্যবহার
            decimal poQty = N(h, "OrderQty", "TotalQty", "POQty");
            return poQty > 0 ? poQty : grand;
        }

        // ---------------- FABRIC BOOKING + YARN ----------------
        // * Finish Dia ও Fin. Con/Dz প্রতি লাইনে (Color + Part + Dia + Cons) — একাধিক Dia থাকলে আলাদা লাইনে
        // * Stripe ফেব্রিক হলে Stripe Pattern (মাপ + একক + %) ও Yarn Required
        // * শেষে ফেব্রিকের নাম অনুযায়ী Fabric wise Summary
        // * প্রতিটি টেবিলের কলাম দেখানো/লুকানো/ক্রম সেটিং অনুযায়ী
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
            Dictionary<string, decimal[]> fabSum = new Dictionary<string, decimal[]>();
            List<string> fabSumOrder = new List<string>();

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

                var tRows = new List<TRow>();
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
                    if (!fabSum.ContainsKey(sumKey)) { fabSum[sumKey] = new decimal[3]; fabSumOrder.Add(sumKey); }
                    fabSum[sumKey][0] += fin;
                    fabSum[sumKey][1] += grey;
                    fabSum[sumKey][2] += len;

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
                    decimal kd = N(r1, "KgPerDzn");

                    var tr = new TRow();
                    tr.V["color"] = H(G(r1, "ColorCode"));
                    tr.V["fabcolor"] = H(G(r1, "FabricColor", "ColorCode"));
                    tr.V["part"] = H(part);
                    tr.V["lab"] = H(G(r1, "LabRef", "LabRefLD"));
                    tr.V["gsm"] = H(G(r1, "GSM"));
                    tr.V["dia"] = H(G(r1, "FinishDia", "Dia"));
                    tr.V["con"] = kd == 0m ? "" : kd.ToString("0.###", CultureInfo.InvariantCulture);
                    tr.V["sizes"] = cells.ToString();
                    tr.V["fin"] = F2(fin);
                    tr.V["grey"] = F2(grey);
                    tr.V["len"] = F2(len);
                    tr.V["yarn"] = isStripe ? "Stripe" : H(yLabel);
                    tr.V["fabw"] = fabW == 0 ? "" : fabW.ToString("0.##", CultureInfo.InvariantCulture);
                    tr.V["gmtw"] = gmtW == 0 ? "" : gmtW.ToString("0.##", CultureInfo.InvariantCulture);
                    tr.V["sample"] = F2(sample);
                    tr.V["uom"] = H(uom.ToUpper());
                    tRows.Add(tr);
                }

                var gt = new TRow { Sub = true, Label = "Grand Total" };
                var gcells = new StringBuilder();
                foreach (string s in sizes) { decimal st; sizeTot.TryGetValue(s, out st); gcells.Append("<td class='num'>" + F2(st) + "</td>"); }
                gt.V["sizes"] = gcells.ToString();
                gt.V["fin"] = F2(tFin);
                gt.V["grey"] = F2(tGrey);
                gt.V["len"] = F2(tLen);
                gt.V["sample"] = F2(tSample);
                tRows.Add(gt);

                sb.Append(Table("fabric", FabCols(sizes), tRows, " style='width:100%'"));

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

                    var sRows = new List<TRow>();
                    int si = 0;
                    foreach (StripeItem it in items)
                    {
                        si++;
                        decimal pc = sTot > 0m ? it.Measure * 100m / sTot : 0m;
                        var tr = new TRow();
                        tr.V["sl"] = si.ToString();
                        tr.V["ycolor"] = H(it.YarnColor);
                        tr.V["ydesc"] = H(it.YarnDesc);
                        tr.V["measure"] = Num(it.Measure);
                        tr.V["pct"] = pc.ToString("0.0", CultureInfo.InvariantCulture) + "%";
                        sRows.Add(tr);
                    }
                    var st = new TRow { Sub = true, Label = "Total" };
                    st.V["measure"] = Num(sTot) + (unit != "" ? " " + H(unit) : "");
                    st.V["pct"] = "100%";
                    sRows.Add(st);

                    sb.Append("<div class='fab-line'><b>Stripe Pattern</b> (1 repeat) &nbsp; GMT Color: " + H(colorsUsing) + "</div>");
                    sb.Append(Table("stripe", StripeCols(unit), sRows, " style='min-width:520px'"));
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
                var yRows = new List<TRow>();
                int k = 0; decimal t = 0m;
                foreach (string yk in stripeYarnOrder.OrderBy(x => x.Split('\t')[0]))
                {
                    k++;
                    string[] p = yk.Split('\t');
                    decimal kg = stripeYarn[yk]; t += kg;
                    var tr = new TRow();
                    tr.V["sl"] = k.ToString();
                    tr.V["ycolor"] = H(p[0]);
                    tr.V["ydesc"] = H(p.Length > 1 ? p[1] : "");
                    tr.V["qty"] = F2(kg);
                    yRows.Add(tr);
                }
                var yt = new TRow { Sub = true, Label = "Total" };
                yt.V["qty"] = F2(t);
                yRows.Add(yt);

                sb.Append("<div class='sec-title' style='margin-top:12px'>Yarn Required (Stripe, Yarn Dyed)</div>");
                sb.Append(Table("stripeyarn", StripeYarnCols(), yRows, " style='min-width:480px'"));
            }

            // Fabric wise Summary — কোন GMT Color এ কোন ফেব্রিক কতটুকু লাগছে
            if (fabSumOrder.Count > 0)
            {
                var sRows = new List<TRow>();
                int sl = 0;
                decimal gFin = 0m, gGrey = 0m, gLen = 0m;
                foreach (var cg in fabSumOrder.GroupBy(x => x.Split('\t')[0]))
                {
                    decimal cFin = 0m, cGrey = 0m, cLen = 0m;
                    foreach (string key in cg)
                    {
                        string[] p = key.Split('\t');
                        decimal[] v = fabSum[key];
                        sl++;
                        cFin += v[0]; cGrey += v[1]; cLen += v[2];
                        var tr = new TRow();
                        tr.V["sl"] = sl.ToString();
                        tr.V["color"] = H(p[0]);
                        tr.V["fabric"] = H(p.Length > 1 ? p[1] : "");
                        tr.V["fin"] = F2(v[0]);
                        tr.V["grey"] = F2(v[1]);
                        tr.V["len"] = F2(v[2]);
                        sRows.Add(tr);
                    }
                    gFin += cFin; gGrey += cGrey; gLen += cLen;
                    var ct = new TRow { Sub = true, Label = cg.Key + " Total" };
                    ct.V["fin"] = F2(cFin); ct.V["grey"] = F2(cGrey); ct.V["len"] = F2(cLen);
                    sRows.Add(ct);
                }
                var gt = new TRow { Sub = true, Label = "Grand Total" };
                gt.V["fin"] = F2(gFin); gt.V["grey"] = F2(gGrey); gt.V["len"] = F2(gLen);
                sRows.Add(gt);

                sb.Append("<div class='sec-title' style='margin-top:14px'>Fabric wise Summary (Color wise)</div>");
                sb.Append(Table("fabsum", FabSumCols(), sRows, " style='min-width:760px'"));
            }

            sb.Append("<div class='fab-line'><b>Special Treatment:</b></div>");
        }

        // ---------------- SIGNATURE (ইউজারের সেট করা, যত খুশি) ----------------
        private void AppendSign(StringBuilder sb, DataRow h)
        {
            string merchant = G(h, "DealingMerchant", "MerchantName");
            sb.Append("<div style='margin-top:30px;margin-left:50px'>" + H(merchant) + "</div>");

            var vis = (signs ?? DefaultSigns()).Where(s => s.v && !string.IsNullOrWhiteSpace(s.t)).ToList();
            if (vis.Count == 0) return;

            sb.Append("<div class='sign' style='margin-top:20px'>");
            foreach (var s in vis) sb.Append("<div>" + H(s.t) + "</div>");
            sb.Append("</div>");
        }
    }
}
