using Nexa_ERP.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace Nexa_ERP.Production.Cutting
{
    public partial class SizeGradingOrPOtoPOTransfer : System.Web.UI.Page
    {
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();
        static readonly CultureInfo INV = CultureInfo.InvariantCulture;

        #region ViewState models

        [Serializable]
        public class RollInfo
        {
            public string RollNo { get; set; }
            public string Lot { get; set; }
            public string ColorCode { get; set; }
            public string ColorName { get; set; }
            public string Shade { get; set; }
            public int Lay { get; set; }
        }

        [Serializable]
        public class SizeInfo
        {
            public string Code { get; set; }
            public int Ratio { get; set; }
        }

        [Serializable]
        public class TLine
        {
            public int SlNo { get; set; }
            public string PoNo { get; set; }
            public string StyleNo { get; set; }
            public string BuyerName { get; set; }
            public string Delivery { get; set; }          // yyyy-MM-dd
            public string RollNo { get; set; }
            public string Lot { get; set; }
            public string Shade { get; set; }
            public string ColorCode { get; set; }
            public string ColorName { get; set; }
            public string FromSize { get; set; }
            public int FromPoQty { get; set; }
            public int Balance { get; set; }
            public int Qty { get; set; }
            public string ToColorCode { get; set; }
            public string ToColorName { get; set; }
            public string ToSize { get; set; }
            public int ToPoQty { get; set; }
            public string DeliveryText
            {
                get
                {
                    DateTime d;
                    return DateTime.TryParse(Delivery, INV, DateTimeStyles.None, out d) ? d.ToString("dd-MMM-yyyy", INV) : "";
                }
            }
        }

        private List<RollInfo> EntryRolls
        {
            get { var l = ViewState["EntryRolls"] as List<RollInfo>; if (l == null) { l = new List<RollInfo>(); ViewState["EntryRolls"] = l; } return l; }
            set { ViewState["EntryRolls"] = value; }
        }
        private List<SizeInfo> EntrySizes
        {
            get { var l = ViewState["EntrySizes"] as List<SizeInfo>; if (l == null) { l = new List<SizeInfo>(); ViewState["EntrySizes"] = l; } return l; }
            set { ViewState["EntrySizes"] = value; }
        }
        private List<TLine> Lines
        {
            get { var l = ViewState["Lines"] as List<TLine>; if (l == null) { l = new List<TLine>(); ViewState["Lines"] = l; } return l; }
            set { ViewState["Lines"] = value; }
        }
        private Dictionary<string, int> PoSizeQty
        {
            get { var d = ViewState["PoSizeQty"] as Dictionary<string, int>; if (d == null) { d = new Dictionary<string, int>(); ViewState["PoSizeQty"] = d; } return d; }
            set { ViewState["PoSizeQty"] = value; }
        }
        /// <summary>Roll+Size অনুযায়ী Balance Cut Qty (এই Transfer বাদে)</summary>
        private Dictionary<string, int> BaseBal
        {
            get { var d = ViewState["BaseBal"] as Dictionary<string, int>; if (d == null) { d = new Dictionary<string, int>(); ViewState["BaseBal"] = d; } return d; }
            set { ViewState["BaseBal"] = value; }
        }

        #endregion

        #region Page load / reset

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            hfUserId.Value = Session["UserId"] != null ? Session["UserId"].ToString() : "0";
            LoadFloors();
            LoadLines();
            LoadSearchBuyers();
            ResetForm();
            LoadSaved();
        }

        private void ResetForm()
        {
            hfTransferId.Value = "0"; hfEntryId.Value = "0"; hfPoId.Value = "0";
            lblMode.Text = "New Transfer";
            EntryRolls = new List<RollInfo>(); EntrySizes = new List<SizeInfo>(); Lines = new List<TLine>();
            PoSizeQty = new Dictionary<string, int>(); BaseBal = new Dictionary<string, int>();

            ddlBuyer.Enabled = ddlStyle.Enabled = ddlEntry.Enabled = true;
            LoadBuyers();
            ddlStyle.Items.Clear(); ddlStyle.Items.Add(new ListItem("-- Select Style --", ""));
            ddlEntry.Items.Clear(); ddlEntry.Items.Add(new ListItem("-- Select Cutting No --", ""));
            ClearEntryInfo();

            txtTransferDate.Text = DateTime.Now.ToString("yyyy-MM-dd", INV);
            txtProdMonth.Text = DateTime.Now.ToString("yyyy-MM", INV);
            txtDeliveryDate.Text = "";
            txtSection.Text = "Cutting";
            chkIsActive.Checked = true;
            try
            {
                DataTable nt = Proc("dbo.Cutting_SP_SizeTransfer_NextNo").Tables[0];
                txtTransferNo.Text = Convert.ToString(nt.Rows[0]["NextNo"]);
            }
            catch { txtTransferNo.Text = ""; }
            Rebind();
        }

        private void ClearEntryInfo()
        {
            hfEntryId.Value = "0"; hfPoId.Value = "0";
            txtToBuyer.Text = txtToStyle.Text = txtToPo.Text = txtCuttingNo.Text = "";
            EntryRolls = new List<RollInfo>(); EntrySizes = new List<SizeInfo>(); Lines = new List<TLine>();
            PoSizeQty = new Dictionary<string, int>(); BaseBal = new Dictionary<string, int>();
            ddlRoll.Items.Clear(); ddlRoll.Items.Add(new ListItem("-- Select Roll --", ""));
            ddlFromSize.Items.Clear(); ddlFromSize.Items.Add(new ListItem("-- Select Size --", ""));
            ddlToSize.Items.Clear(); ddlToSize.Items.Add(new ListItem("-- Select Size --", ""));
            txtBalance.Text = ""; txtTransferQty.Text = "";
        }

        #endregion

        #region Data helpers

        private static SqlParameter P(string name, object value) { return new SqlParameter(name, value ?? DBNull.Value); }

        private DataSet Proc(string name, params SqlParameter[] ps)
        {
            SqlConnection con = conn.openConnection();
            try
            {
                using (SqlCommand cmd = new SqlCommand(name, con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    if (ps != null) cmd.Parameters.AddRange(ps);
                    DataSet ds = new DataSet();
                    new SqlDataAdapter(cmd).Fill(ds);
                    return ds;
                }
            }
            finally { if (con.State != ConnectionState.Closed) con.Close(); }
        }

        private DataTable Query(string sql, params SqlParameter[] ps)
        {
            SqlConnection con = conn.openConnection();
            try
            {
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    if (ps != null && ps.Length > 0) cmd.Parameters.AddRange(ps);
                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    return dt;
                }
            }
            finally { if (con.State != ConnectionState.Closed) con.Close(); }
        }

        private static void Fill(DropDownList ddl, DataTable dt, string text, string value, string placeholder)
        {
            ddl.DataSource = dt; ddl.DataTextField = text; ddl.DataValueField = value; ddl.DataBind();
            ddl.Items.Insert(0, new ListItem(placeholder, ""));
        }
        /// <summary>তালিকায় না থাকলেও (যেমন পুরনো Entry) আইটেম যোগ করে সিলেক্ট করে।</summary>
        private static void EnsureSelect(DropDownList ddl, string value, string fallbackText)
        {
            ListItem li = ddl.Items.FindByValue(value);
            if (li == null) { li = new ListItem(fallbackText, value); ddl.Items.Add(li); }
            ddl.ClearSelection();
            li.Selected = true;
        }
        private static void SafeSelect(DropDownList ddl, string value)
        {
            ListItem li = ddl.Items.FindByValue(value);
            ddl.ClearSelection();
            if (li != null) li.Selected = true;
        }
        private static int Int(string s) { int v; return int.TryParse((s ?? "").Trim(), NumberStyles.Integer, INV, out v) ? v : 0; }
        private static object IdOrNull(string s) { int v; return int.TryParse(s, out v) && v > 0 ? (object)v : null; }
        private static object TextOrNull(string s) { return string.IsNullOrWhiteSpace(s) ? null : s.Trim(); }
        private int UserId { get { return Int(hfUserId.Value); } }

        private static string K(string roll, string lot, string color, string size)
        {
            return string.Concat((roll ?? "").Trim(), "|", (lot ?? "").Trim(), "|", (color ?? "").Trim(), "|", (size ?? "").Trim()).ToUpperInvariant();
        }

        // UpdatePanel এর ভেতরে alert দেখাতে ScriptManager ব্যবহার করতে হয়
        private void RunScript(string script)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), script, true);
        }
        private void ShowMessage(string message)
        {
            string safe = (message ?? string.Empty).Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ");
            RunScript("alert('" + safe + "');");
        }

        #endregion

        #region Dropdowns (Floor / Line / Buyer / Style / Cutting No)

        private void LoadFloors()
        {
            DataTable dt = Query("SELECT FloorId, FloorName FROM dbo.Floor ORDER BY FloorName");
            Fill(ddlFloor, dt, "FloorName", "FloorId", "-- Select --");
        }
        private void LoadLines()
        {
            DataTable dt = Query("SELECT CuttingTableId, Name FROM dbo.CuttingTable WHERE IsActive = 1 AND (@F IS NULL OR FloorId = @F) ORDER BY Name",
                                 P("@F", IdOrNull(ddlFloor.SelectedValue)));
            Fill(ddlLine, dt, "Name", "CuttingTableId", "-- Select Line --");
        }
        private void LoadBuyers()
        {
            DataTable dt = Query("SELECT BuyerID, BuyerName FROM dbo.Buyer WHERE IsActive = 1 ORDER BY BuyerName");
            Fill(ddlBuyer, dt, "BuyerName", "BuyerID", "-- Select Buyer --");
        }
        private void LoadSearchBuyers()
        {
            DataTable dt = Query("SELECT BuyerID, BuyerName FROM dbo.Buyer WHERE IsActive = 1 ORDER BY BuyerName");
            Fill(ddlSBuyer, dt, "BuyerName", "BuyerID", "-- All --");
        }
        private void LoadStyles(object buyerId)
        {
            DataTable dt = Proc("dbo.Cutting_SP_Entry_GetTargetedPO", P("@BuyerId", buyerId), P("@StyleId", null)).Tables[0];
            Fill(ddlStyle, dt.DefaultView.ToTable(true, "StyleID", "StyleNo"), "StyleNo", "StyleID", "-- Select Style --");
        }
        /// <summary>এই Buyer/Style এর Save করা Cutting Entry গুলো (Cutting Number)</summary>
        private void LoadEntries(object buyerId, object styleId)
        {
            ddlEntry.Items.Clear();
            ddlEntry.Items.Add(new ListItem("-- Select Cutting No --", ""));
            DataTable dt = Proc("dbo.Cutting_SP_Entry_List",
                P("@DateFrom", null), P("@DateTo", null), P("@BuyerId", buyerId), P("@StyleId", styleId),
                P("@POID", null), P("@FloorId", null)).Tables[0];
            foreach (DataRow r in dt.Rows)
                ddlEntry.Items.Add(new ListItem(Convert.ToString(r["CuttingNo"]) + " (" + Convert.ToString(r["PONo"]) + ")", Convert.ToString(r["EntryId"])));
        }

        protected void ddlFloor_SelectedIndexChanged(object sender, EventArgs e) { LoadLines(); }

        protected void ddlBuyer_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                LoadStyles(IdOrNull(ddlBuyer.SelectedValue));
                ddlEntry.Items.Clear(); ddlEntry.Items.Add(new ListItem("-- Select Cutting No --", ""));
                ClearEntryInfo(); Rebind();
            }
            catch (Exception ex) { ShowMessage("Error: " + ex.Message); }
        }

        protected void ddlStyle_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                LoadEntries(IdOrNull(ddlBuyer.SelectedValue), IdOrNull(ddlStyle.SelectedValue));
                ClearEntryInfo(); Rebind();
            }
            catch (Exception ex) { ShowMessage("Error: " + ex.Message); }
        }

        protected void ddlEntry_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int id = Int(ddlEntry.SelectedValue);
                ClearEntryInfo();
                if (id > 0) LoadEntryData(id, 0);
                Rebind();
            }
            catch (Exception ex) { ShowMessage("Error: " + ex.Message); }
        }

        #endregion

        #region Entry data / balance

        /// <summary>Cutting Entry এর Roll, Size Ratio, PO Order Qty আনে এবং Roll+Size অনুযায়ী Balance বের করে।</summary>
        private bool LoadEntryData(int entryId, int excludeTransferId)
        {
            DataSet ds = Proc("dbo.Cutting_SP_Entry_Get", P("@EntryId", entryId));
            if (ds.Tables[0].Rows.Count == 0) { ShowMessage("Cutting Entry পাওয়া যায়নি।"); return false; }
            DataRow m = ds.Tables[0].Rows[0];
            int poId = Convert.ToInt32(m["POID"]);

            hfEntryId.Value = entryId.ToString();
            hfPoId.Value = poId.ToString();
            txtCuttingNo.Text = Convert.ToInt32(m["CuttingNo"]).ToString("00");
            txtToPo.Text = Convert.ToString(m["PONo"]);
            txtToBuyer.Text = ddlBuyer.SelectedItem != null ? ddlBuyer.SelectedItem.Text : "";
            txtToStyle.Text = ddlStyle.SelectedItem != null ? ddlStyle.SelectedItem.Text : "";

            EntryRolls = ds.Tables[1].Rows.Cast<DataRow>().Select(r => new RollInfo
            {
                RollNo = Convert.ToString(r["RollNo"]),
                Lot = Convert.ToString(r["LotNo"]),
                ColorCode = Convert.ToString(r["ColorCode"]),
                ColorName = Convert.ToString(r["ColorName"]),
                Shade = Convert.ToString(r["Shade"]),
                Lay = Convert.ToInt32(r["LayQty"])
            }).ToList();
            EntrySizes = ds.Tables[2].Rows.Cast<DataRow>().Select(r => new SizeInfo
            {
                Code = Convert.ToString(r["SizeCode"]),
                Ratio = Convert.ToInt32(r["Ratio"])
            }).ToList();

            // PO র Size অনুযায়ী Order Qty + Delivery
            DataSet ps = Proc("dbo.Cutting_SP_Entry_PoSummary", P("@POID", poId), P("@ExcludeEntryId", 0));
            var poSize = new Dictionary<string, int>();
            foreach (DataRow r in ps.Tables[2].Rows) poSize[Convert.ToString(r["SizeCode"])] = Convert.ToInt32(r["OrderQty"]);
            PoSizeQty = poSize;
            if (ps.Tables[0].Rows.Count > 0 && ps.Tables[0].Rows[0]["DeliveryDate"] != DBNull.Value && string.IsNullOrEmpty(txtDeliveryDate.Text))
                txtDeliveryDate.Text = Convert.ToDateTime(ps.Tables[0].Rows[0]["DeliveryDate"]).ToString("yyyy-MM-dd", INV);

            ddlToSize.Items.Clear(); ddlToSize.Items.Add(new ListItem("-- Select Size --", ""));
            foreach (var kv in poSize) ddlToSize.Items.Add(new ListItem(kv.Key, kv.Key));

            ddlRoll.Items.Clear(); ddlRoll.Items.Add(new ListItem("-- Select Roll --", ""));
            for (int i = 0; i < EntryRolls.Count; i++)
            {
                var r = EntryRolls[i];
                ddlRoll.Items.Add(new ListItem("Roll " + r.RollNo + " | Lot " + r.Lot + " | " + r.ColorName, i.ToString()));
            }

            BaseBal = BuildBase(entryId, excludeTransferId);
            FillFromSizes();
            return true;
        }

        /// <summary>Balance = Lay × Ratio + (আসা) − (যাওয়া)। DB থেকে সবসময় সর্বশেষ Transfer ধরা হয়।</summary>
        private Dictionary<string, int> BuildBase(int entryId, int excludeTransferId)
        {
            var b = new Dictionary<string, int>();
            foreach (var r in EntryRolls)
                foreach (var s in EntrySizes)
                    b[K(r.RollNo, r.Lot, r.ColorCode, s.Code)] = r.Lay * s.Ratio;

            DataTable adj = Proc("dbo.Cutting_SP_SizeTransfer_Adjust", P("@EntryId", entryId), P("@ExcludeTransferId", excludeTransferId)).Tables[0];
            foreach (DataRow a in adj.Rows)
            {
                string k = K(Convert.ToString(a["RollNo"]), Convert.ToString(a["LotNo"]), Convert.ToString(a["ColorCode"]), Convert.ToString(a["SizeCode"]));
                int cur; b.TryGetValue(k, out cur);
                b[k] = cur + Convert.ToInt32(a["NetQty"]);
            }
            return b;
        }

        /// <summary>Grid তে ইতিমধ্যে যোগ করা Qty বাদ দিয়ে এখনও কত Transfer করা যায়।</summary>
        private int Avail(RollInfo r, string size)
        {
            string k = K(r.RollNo, r.Lot, r.ColorCode, size);
            int b; BaseBal.TryGetValue(k, out b);
            int used = Lines.Where(l => K(l.RollNo, l.Lot, l.ColorCode, l.FromSize) == k).Sum(l => l.Qty);
            return b - used;
        }

        private RollInfo SelectedRoll()
        {
            int ri;
            if (!int.TryParse(ddlRoll.SelectedValue, out ri) || ri < 0 || ri >= EntryRolls.Count) return null;
            return EntryRolls[ri];
        }

        private void FillFromSizes()
        {
            string keep = ddlFromSize.SelectedValue;
            ddlFromSize.Items.Clear(); ddlFromSize.Items.Add(new ListItem("-- Select Size --", ""));
            RollInfo r = SelectedRoll();
            if (r != null)
            {
                var codes = EntrySizes.Select(s => s.Code).Union(PoSizeQty.Keys).Distinct();
                foreach (string c in codes)
                {
                    int a = Avail(r, c);
                    if (a > 0) ddlFromSize.Items.Add(new ListItem(c + " (" + a + ")", c));
                }
                SafeSelect(ddlFromSize, keep);
            }
            ShowBalance();
        }

        private void ShowBalance()
        {
            RollInfo r = SelectedRoll();
            txtBalance.Text = (r != null && !string.IsNullOrEmpty(ddlFromSize.SelectedValue)) ? Avail(r, ddlFromSize.SelectedValue).ToString() : "";
        }

        protected void ddlRoll_SelectedIndexChanged(object sender, EventArgs e) { SyncGrid(); FillFromSizes(); }
        protected void ddlFromSize_SelectedIndexChanged(object sender, EventArgs e) { SyncGrid(); ShowBalance(); }

        #endregion

        #region Grid

        private void SyncGrid()
        {
            var lines = Lines;
            foreach (GridViewRow gr in gvLines.Rows)
            {
                TextBox t = gr.FindControl("txtQty") as TextBox;
                if (t != null && gr.RowIndex < lines.Count) lines[gr.RowIndex].Qty = Math.Max(0, Int(t.Text));
            }
        }

        private void Rebind()
        {
            for (int i = 0; i < Lines.Count; i++)
            {
                Lines[i].SlNo = i + 1;
                int b; BaseBal.TryGetValue(K(Lines[i].RollNo, Lines[i].Lot, Lines[i].ColorCode, Lines[i].FromSize), out b);
                Lines[i].Balance = b;
            }
            lblTotal.Text = Lines.Sum(l => l.Qty).ToString();
            gvLines.DataSource = Lines; gvLines.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                SyncGrid();
                if (Int(hfEntryId.Value) <= 0) { ShowMessage("আগে Buyer → Style → Cutting Number সিলেক্ট করুন।"); return; }
                RollInfo r = SelectedRoll();
                if (r == null) { ShowMessage("Roll সিলেক্ট করুন।"); return; }
                string fs = ddlFromSize.SelectedValue, ts = ddlToSize.SelectedValue;
                if (string.IsNullOrEmpty(fs)) { ShowMessage("From Size সিলেক্ট করুন।"); return; }
                if (string.IsNullOrEmpty(ts)) { ShowMessage("To Size সিলেক্ট করুন।"); return; }
                if (string.Equals(fs, ts, StringComparison.OrdinalIgnoreCase)) { ShowMessage("From ও To Size একই হতে পারবে না।"); return; }
                int qty = Int(txtTransferQty.Text);
                if (qty <= 0) { ShowMessage("Transfer Qty দিন।"); return; }
                int avail = Avail(r, fs);
                if (qty > avail) { ShowMessage("Transfer Qty (" + qty + ") Balance Cut Qty (" + avail + ") এর বেশি হতে পারবে না।"); return; }

                int fq, tq; PoSizeQty.TryGetValue(fs, out fq); PoSizeQty.TryGetValue(ts, out tq);
                Lines.Add(new TLine
                {
                    PoNo = txtToPo.Text,
                    StyleNo = txtToStyle.Text,
                    BuyerName = txtToBuyer.Text,
                    Delivery = txtDeliveryDate.Text,
                    RollNo = r.RollNo,
                    Lot = r.Lot,
                    Shade = r.Shade,
                    ColorCode = r.ColorCode,
                    ColorName = r.ColorName,
                    FromSize = fs,
                    FromPoQty = fq,
                    Qty = qty,
                    ToColorCode = r.ColorCode,
                    ToColorName = r.ColorName,
                    ToSize = ts,
                    ToPoQty = tq
                });
                txtTransferQty.Text = "";
                FillFromSizes();
                Rebind();
            }
            catch (Exception ex) { ShowMessage("Error: " + ex.Message); }
        }

        protected void gvLines_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DelRow") return;
            SyncGrid();
            int i = Int(Convert.ToString(e.CommandArgument));
            if (i >= 0 && i < Lines.Count) Lines.RemoveAt(i);
            FillFromSizes();
            Rebind();
        }

        #endregion

        #region Save / Load / Delete / Clear

        private static string ProdMonthText(string ym)
        {
            DateTime d;
            return DateTime.TryParseExact(ym ?? "", "yyyy-MM", INV, DateTimeStyles.None, out d) ? d.ToString("MMM-yy", INV) : "";
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                SyncGrid();
                int tid = Int(hfTransferId.Value), entry = Int(hfEntryId.Value), po = Int(hfPoId.Value);
                int buyer = Int(ddlBuyer.SelectedValue), style = Int(ddlStyle.SelectedValue);
                if (Int(ddlFloor.SelectedValue) <= 0) { ShowMessage("Cutting Floor সিলেক্ট করুন।"); return; }
                if (Int(ddlLine.SelectedValue) <= 0) { ShowMessage("Line সিলেক্ট করুন।"); return; }
                if (entry <= 0 || po <= 0 || buyer <= 0 || style <= 0) { ShowMessage("Buyer, Style ও Cutting Number সিলেক্ট করুন।"); return; }
                if (Lines.Count == 0) { ShowMessage("কমপক্ষে একটি সারি যুক্ত করুন।"); return; }
                DateTime td;
                if (!DateTime.TryParse(txtTransferDate.Text, INV, DateTimeStyles.None, out td)) { ShowMessage("Date সঠিক নয়।"); return; }

                // সার্ভারে আবার Balance যাচাই (অন্য কেউ ইতিমধ্যে Transfer করে ফেললে ধরা পড়বে)
                var fresh = BuildBase(entry, tid);
                BaseBal = fresh;
                foreach (var l in Lines)
                {
                    if (l.Qty <= 0) { ShowMessage("SL " + l.SlNo + ": Transfer Qty ০ এর বেশি দিন।"); return; }
                    if (string.Equals(l.FromSize, l.ToSize, StringComparison.OrdinalIgnoreCase)) { ShowMessage("SL " + l.SlNo + ": From ও To Size একই।"); return; }
                    if (!PoSizeQty.ContainsKey(l.ToSize)) { ShowMessage("SL " + l.SlNo + ": To Size এই PO তে নেই।"); return; }
                }
                foreach (var g in Lines.GroupBy(l => K(l.RollNo, l.Lot, l.ColorCode, l.FromSize)))
                {
                    int b; fresh.TryGetValue(g.Key, out b);
                    int tot = g.Sum(l => l.Qty);
                    if (tot > b)
                    {
                        var f = g.First();
                        ShowMessage("Roll " + f.RollNo + " / Size " + f.FromSize + ": মোট Transfer (" + tot + ") Balance (" + b + ") এর বেশি।");
                        return;
                    }
                }

                var dx = new XElement("rows", Lines.Select((l, i) =>
                {
                    int b; fresh.TryGetValue(K(l.RollNo, l.Lot, l.ColorCode, l.FromSize), out b);
                    return new XElement("r",
                        new XAttribute("sl", i + 1), new XAttribute("roll", l.RollNo ?? ""), new XAttribute("lot", l.Lot ?? ""),
                        new XAttribute("shade", l.Shade ?? ""), new XAttribute("color", l.ColorCode ?? ""), new XAttribute("cname", l.ColorName ?? ""),
                        new XAttribute("fsize", l.FromSize ?? ""), new XAttribute("fqty", l.FromPoQty), new XAttribute("bal", b),
                        new XAttribute("qty", l.Qty),
                        new XAttribute("tcolor", l.ToColorCode ?? ""), new XAttribute("tcname", l.ToColorName ?? ""),
                        new XAttribute("tsize", l.ToSize ?? ""), new XAttribute("tqty", l.ToPoQty));
                }));

                DateTime dd;
                object delivery = DateTime.TryParse(txtDeliveryDate.Text, INV, DateTimeStyles.None, out dd) ? (object)dd.Date : null;

                var pNewId = new SqlParameter("@NewTransferId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                var pNewNo = new SqlParameter("@NewTransferNo", SqlDbType.NVarChar, 30) { Direction = ParameterDirection.Output };
                var pMsg = new SqlParameter("@ResultMessage", SqlDbType.NVarChar, 300) { Direction = ParameterDirection.Output };

                SqlConnection con = conn.openConnection();
                try
                {
                    using (SqlCommand cmd = new SqlCommand("dbo.Cutting_SP_SizeTransfer_Save", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddRange(new[] {
                            P("@TransferId", tid), P("@TransferDate", td), P("@Section", txtSection.Text),
                            P("@FloorId", Int(ddlFloor.SelectedValue)), P("@CuttingTableId", Int(ddlLine.SelectedValue)),
                            P("@EntryId", entry), P("@CuttingNo", Int(txtCuttingNo.Text)),
                            P("@BuyerId", buyer), P("@BuyerName", txtToBuyer.Text),
                            P("@StyleId", style), P("@StyleNo", txtToStyle.Text),
                            P("@POID", po), P("@PONo", txtToPo.Text),
                            P("@DeliveryDate", delivery), P("@ProductionMonth", ProdMonthText(txtProdMonth.Text)),
                            P("@IsActive", chkIsActive.Checked), P("@UserId", UserId)
                        });
                        cmd.Parameters.Add(new SqlParameter("@DetailsXml", SqlDbType.Xml) { Value = dx.ToString() });
                        cmd.Parameters.Add(pNewId); cmd.Parameters.Add(pNewNo); cmd.Parameters.Add(pMsg);
                        cmd.ExecuteNonQuery();
                    }
                }
                finally { if (con.State != ConnectionState.Closed) con.Close(); }

                string msg = Convert.ToString(pMsg.Value);
                if (msg != "OK") { ShowMessage(msg); return; }

                int newId = Convert.ToInt32(pNewId.Value);
                hfTransferId.Value = newId.ToString();
                txtTransferNo.Text = Convert.ToString(pNewNo.Value);
                lblMode.Text = "Editing " + txtTransferNo.Text;
                ddlBuyer.Enabled = ddlStyle.Enabled = ddlEntry.Enabled = false;
                BaseBal = BuildBase(entry, newId);
                FillFromSizes(); Rebind();
                LoadSaved();
                ShowMessage("Saved. Transfer No: " + txtTransferNo.Text);
            }
            catch (Exception ex) { ShowMessage("Save করা যায়নি: " + ex.Message); }
        }

        protected void gvSaved_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "EditTransfer") return;
            try { LoadTransfer(Int(Convert.ToString(e.CommandArgument))); }
            catch (Exception ex) { ShowMessage("Transfer লোড করা যায়নি: " + ex.Message); }
        }

        private void LoadTransfer(int id)
        {
            DataSet ds = Proc("dbo.Cutting_SP_SizeTransfer_Get", P("@TransferId", id));
            if (ds.Tables[0].Rows.Count == 0) { ShowMessage("Transfer পাওয়া যায়নি।"); return; }
            DataRow h = ds.Tables[0].Rows[0];

            hfTransferId.Value = id.ToString();
            txtTransferNo.Text = Convert.ToString(h["TransferNo"]);
            txtTransferDate.Text = Convert.ToDateTime(h["TransferDate"]).ToString("yyyy-MM-dd", INV);
            txtSection.Text = Convert.ToString(h["Section"]);
            chkIsActive.Checked = Convert.ToBoolean(h["IsActive"]);

            SafeSelect(ddlFloor, Convert.ToString(h["FloorId"]));
            LoadLines(); SafeSelect(ddlLine, Convert.ToString(h["CuttingTableId"]));

            LoadBuyers(); EnsureSelect(ddlBuyer, Convert.ToString(h["BuyerId"]), Convert.ToString(h["BuyerName"]));
            LoadStyles(h["BuyerId"]); EnsureSelect(ddlStyle, Convert.ToString(h["StyleId"]), Convert.ToString(h["StyleNo"]));
            LoadEntries(h["BuyerId"], h["StyleId"]);
            EnsureSelect(ddlEntry, Convert.ToString(h["EntryId"]), Convert.ToString(h["CuttingNo"]) + " (" + Convert.ToString(h["PONo"]) + ")");
            ddlBuyer.Enabled = ddlStyle.Enabled = ddlEntry.Enabled = false;   // Same PO, তাই Source বদলানো যাবে না

            ClearEntryInfo();
            if (!LoadEntryData(Convert.ToInt32(h["EntryId"]), id)) return;

            txtDeliveryDate.Text = h["DeliveryDate"] == DBNull.Value ? "" : Convert.ToDateTime(h["DeliveryDate"]).ToString("yyyy-MM-dd", INV);
            DateTime pm;
            txtProdMonth.Text = DateTime.TryParseExact(Convert.ToString(h["ProductionMonth"]), "MMM-yy", INV, DateTimeStyles.None, out pm) ? pm.ToString("yyyy-MM", INV) : "";

            string poNo = Convert.ToString(h["PONo"]), styleNo = Convert.ToString(h["StyleNo"]), buyerName = Convert.ToString(h["BuyerName"]);
            string del = txtDeliveryDate.Text;
            Lines = ds.Tables[1].Rows.Cast<DataRow>().Select(r => new TLine
            {
                PoNo = poNo,
                StyleNo = styleNo,
                BuyerName = buyerName,
                Delivery = del,
                RollNo = Convert.ToString(r["RollNo"]),
                Lot = Convert.ToString(r["LotNo"]),
                Shade = Convert.ToString(r["Shade"]),
                ColorCode = Convert.ToString(r["ColorCode"]),
                ColorName = Convert.ToString(r["ColorName"]),
                FromSize = Convert.ToString(r["FromSize"]),
                FromPoQty = Convert.ToInt32(r["FromPoQty"]),
                Qty = Convert.ToInt32(r["TransferQty"]),
                ToColorCode = Convert.ToString(r["ToColorCode"]),
                ToColorName = Convert.ToString(r["ToColorName"]),
                ToSize = Convert.ToString(r["ToSize"]),
                ToPoQty = Convert.ToInt32(r["ToPoQty"])
            }).ToList();

            lblMode.Text = "Editing " + txtTransferNo.Text;
            gvLines.DataSource = null; gvLines.DataBind();   // পুরনো TextBox মান SyncGrid এ যেন না আসে
            FillFromSizes();
            Rebind();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            int id = Int(hfTransferId.Value);
            if (id <= 0) { ShowMessage("মুছতে আগে তালিকা থেকে একটি Transfer Select করুন।"); return; }
            try
            {
                Proc("dbo.Cutting_SP_SizeTransfer_Delete", P("@TransferId", id), P("@UserId", UserId));
                ResetForm(); LoadSaved();
                ShowMessage("Transfer মুছে ফেলা হয়েছে।");
            }
            catch (Exception ex) { ShowMessage("Delete করা যায়নি: " + ex.Message); }
        }

        protected void btnClear_Click(object sender, EventArgs e) { ResetForm(); }

        #endregion

        #region Search list

        private void LoadSaved()
        {
            DateTime f, t;
            DataTable dt = Proc("dbo.Cutting_SP_SizeTransfer_List",
                P("@DateFrom", DateTime.TryParse(txtFromDate.Text, INV, DateTimeStyles.None, out f) ? (object)f : null),
                P("@DateTo", DateTime.TryParse(txtToDate.Text, INV, DateTimeStyles.None, out t) ? (object)t : null),
                P("@BuyerId", IdOrNull(ddlSBuyer.SelectedValue)),
                P("@TransferNo", TextOrNull(txtSTransfer.Text)),
                P("@PONo", TextOrNull(txtSPo.Text)),
                P("@StyleNo", TextOrNull(txtSStyle.Text))).Tables[0];
            gvSaved.DataSource = dt; gvSaved.DataBind();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try { LoadSaved(); } catch (Exception ex) { ShowMessage("Search ব্যর্থ: " + ex.Message); }
        }

        #endregion

        #region Print (Bundle Chart / Card)

        protected void btnBundleChart_Click(object sender, EventArgs e) { OpenPrint("chart"); }
        protected void btnBundleCard_Click(object sender, EventArgs e) { OpenPrint("card"); }

        private void OpenPrint(string type)
        {
            int tid = Int(hfTransferId.Value), entry = Int(hfEntryId.Value);
            if (tid <= 0 || entry <= 0) { ShowMessage("রিপোর্টের আগে Transfer Save করুন (বা তালিকা থেকে Select করুন)।"); return; }
            string url = "CuttingBundlePrint.aspx?id=" + entry + "&type=" + type + "&transferId=" + tid;
            RunScript("window.open('" + url.Replace("'", "\\'") + "','_blank');");
        }

        #endregion
    }
}
