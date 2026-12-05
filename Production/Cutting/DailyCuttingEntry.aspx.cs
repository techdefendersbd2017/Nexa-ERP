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
using System.Xml.Linq;

namespace Nexa_ERP.Production.Cutting
{
    public partial class DailyCuttingEntry : System.Web.UI.Page
    {
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();
        static readonly CultureInfo INV = CultureInfo.InvariantCulture;

        #region ViewState models

        [Serializable]
        public class RollRow
        {
            public int SlNo { get; set; }
            public string PoNo { get; set; }
            public string ColorCode { get; set; }
            public string ColorName { get; set; }
            public string Lot { get; set; }
            public string RollNo { get; set; }
            public string Shade { get; set; }
            public int Lay { get; set; }
            public decimal GSM { get; set; }
            public decimal Length { get; set; }
            public string Uom { get; set; }
            public decimal Weight { get; set; }
            public decimal ActualBal { get; set; }
            public string Shrink { get; set; }
            public string Delivery { get; set; }      // yyyy-MM-dd
            public string OrderPlace { get; set; }
            // calculated
            public decimal Util { get; set; }
            public decimal ThBal { get; set; }
            public decimal Waste { get; set; }
            public string DeliveryText
            {
                get
                {
                    DateTime d;
                    return DateTime.TryParse(Delivery, INV, DateTimeStyles.None, out d) ? d.ToString("dd-MMM-yyyy", INV) : "";
                }
            }
        }

        [Serializable]
        public class SizeRow
        {
            public string Name { get; set; }
            public int OrderQty { get; set; }
            public int Ratio { get; set; }
            public int MaxRatio { get; set; }
        }

        private List<RollRow> Rolls
        {
            get { var l = ViewState["Rolls"] as List<RollRow>; if (l == null) { l = new List<RollRow>(); ViewState["Rolls"] = l; } return l; }
            set { ViewState["Rolls"] = value; }
        }
        private List<SizeRow> Sizes
        {
            get { var l = ViewState["Sizes"] as List<SizeRow>; if (l == null) { l = new List<SizeRow>(); ViewState["Sizes"] = l; } return l; }
            set { ViewState["Sizes"] = value; }
        }
        private int VsOrderQty { get { return ViewState["OrderQty"] == null ? 0 : (int)ViewState["OrderQty"]; } set { ViewState["OrderQty"] = value; } }
        private int VsPrevCut { get { return ViewState["PrevCut"] == null ? 0 : (int)ViewState["PrevCut"]; } set { ViewState["PrevCut"] = value; } }
        private Dictionary<string, int> PoSizeQty
        {
            get { var d = ViewState["PoSizeQty"] as Dictionary<string, int>; if (d == null) { d = new Dictionary<string, int>(); ViewState["PoSizeQty"] = d; } return d; }
            set { ViewState["PoSizeQty"] = value; }
        }

        #endregion

        #region Page load / init

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            hfUserId.Value = Session["UserId"] != null ? Session["UserId"].ToString() : "0";
            InitStaticLists();
            LoadFloors();
            LoadLines();
            LoadBuyers();
            LoadSearchBuyers();
            ResetForm();
            LoadSaved();
        }

        private void InitStaticLists()
        {
            ddlMarkerLenUnit.Items.Clear(); ddlMarkerWidUnit.Items.Clear();
            foreach (var u in new[] { "Inch", "CM" }) { ddlMarkerLenUnit.Items.Add(u); ddlMarkerWidUnit.Items.Add(u); }
            ddlType.Items.Clear(); ddlType.Items.Add("Bulk Cutting"); ddlType.Items.Add("Sample");
            ddlShrink.Items.Clear(); foreach (var s in new[] { "3-6%", "1-3%", "0-3%" }) ddlShrink.Items.Add(s);
            ddlLenUom.Items.Clear(); ddlLenUom.Items.Add("Yard"); ddlLenUom.Items.Add("Meter");
            ddlShade.Items.Clear(); foreach (var s in new[] { "A", "B", "C", "D" }) ddlShade.Items.Add(s);
        }

        private void ResetForm()
        {
            hfEntryId.Value = "0";
            lblMode.Text = "New Entry";
            Rolls = new List<RollRow>();
            Sizes = new List<SizeRow>();
            VsOrderQty = 0; VsPrevCut = 0; PoSizeQty = new Dictionary<string, int>();

            ddlBuyer.Enabled = ddlStyle.Enabled = ddlPO.Enabled = true;
            LoadBuyers();
            ddlStyle.Items.Clear(); ddlStyle.Items.Add(new ListItem("-- Select Style --", ""));
            ddlPO.Items.Clear(); ddlPO.Items.Add(new ListItem("-- Select PO --", ""));
            ddlColor.Items.Clear(); ddlColor.Items.Add(new ListItem("-- Select Color --", ""));

            txtCuttingNo.Text = ""; txtStyleDesc.Text = ""; txtPoNo.Text = "";
            txtOrderQty.Text = txtPrevCut.Text = txtCutBalance.Text = "";
            txtMarkerLength.Text = ""; txtMarkerWidth.Text = ""; txtAllowLength.Text = "2"; txtAllowWidth.Text = "2";
            txtBundleQty.Text = "40"; txtMinBundleQty.Text = "1"; txtBNS.Text = "1"; txtSNS.Text = "1";
            txtCuttingDate.Text = DateTime.Now.ToString("yyyy-MM-dd", INV);
            txtCuttingTime.Text = DateTime.Now.ToString("HH:mm", INV);
            txtEmployeeId.Text = ""; txtRemarks.Text = ""; chkIsTube.Checked = false; chkContractCutting.Checked = true;
            txtLot.Text = txtRollNo.Text = txtGSM.Text = txtLength.Text = txtWeight.Text = txtLayQty.Text = txtDelivery.Text = "";
            txtOrderPlace.Text = DateTime.Now.ToString("MMM-yyyy", INV);
            txtParts.Text = ""; txtSizeSuffix.Text = "(a)"; txtSlot.Text = "5"; txtPerPage.Text = "15";
            if (string.IsNullOrWhiteSpace(txtCompany.Text)) txtCompany.Text = LoadCompany();
            txtShortCode.Text = Initials(txtCompany.Text);
            lblWarn.Text = "";
            Recalc(false);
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
        private static void SafeSelect(DropDownList ddl, string value)
        {
            ListItem li = ddl.Items.FindByValue(value);
            ddl.ClearSelection();
            if (li != null) li.Selected = true;
        }
        private static decimal Dec(string s) { decimal v; return decimal.TryParse((s ?? "").Trim(), NumberStyles.Any, INV, out v) ? v : 0m; }
        private static int Int(string s) { int v; return int.TryParse((s ?? "").Trim(), NumberStyles.Integer, INV, out v) ? v : 0; }
        private static object IdOrNull(string s) { int v; return int.TryParse(s, out v) && v > 0 ? (object)v : null; }
        private int UserId { get { return Int(hfUserId.Value); } }

        private string LoadCompany()
        {
            try
            {
                DataTable dt = Query("SELECT TOP 1 BranchName FROM dbo.BranchInformation ORDER BY BranchID");
                return dt.Rows.Count > 0 ? Convert.ToString(dt.Rows[0][0]) : "";
            }
            catch { return ""; }
        }
        private static string Initials(string company)
        {
            if (string.IsNullOrWhiteSpace(company)) return "";
            var sb = new StringBuilder();
            foreach (var w in company.Split(new[] { ' ', '.' }, StringSplitOptions.RemoveEmptyEntries))
                if (char.IsLetter(w[0])) sb.Append(char.ToUpperInvariant(w[0]));
            return sb.ToString();
        }

        private void ShowMessage(string message)
        {
            string safe = (message ?? string.Empty).Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ");
            ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), "alert('" + safe + "');", true);
        }

        #endregion

        #region Cascading dropdowns (শুধু Target আছে এমন Buyer/Style/PO)

        private void LoadFloors()
        {
            DataTable dt = Query("SELECT FloorId, FloorName FROM dbo.Floor ORDER BY FloorName");
            Fill(ddlFloor, dt, "FloorName", "FloorId", "-- Select --");
            Fill(ddlSFloor, dt, "FloorName", "FloorId", "-- All --");
        }
        private void LoadLines()
        {
            DataTable dt = Query("SELECT CuttingTableId, Name FROM dbo.CuttingTable WHERE IsActive = 1 AND (@F IS NULL OR FloorId = @F) ORDER BY Name",
                                 P("@F", IdOrNull(ddlFloor.SelectedValue)));
            Fill(ddlLine, dt, "Name", "CuttingTableId", "-- Select Line --");
        }
        private void LoadBuyers()
        {
            try
            {
                DataTable dt = Proc("dbo.Cutting_SP_Entry_GetTargetedPO", P("@BuyerId", null), P("@StyleId", null)).Tables[0];
                Fill(ddlBuyer, dt.DefaultView.ToTable(true, "BuyerID", "BuyerName"), "BuyerName", "BuyerID", "-- Select Buyer --");
            }
            catch (Exception ex) { ShowMessage("Buyer লোড করা যায়নি: " + ex.Message); }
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
        private void LoadPOs(object styleId)
        {
            DataTable dt = Proc("dbo.Cutting_SP_Entry_GetTargetedPO", P("@BuyerId", null), P("@StyleId", styleId)).Tables[0];
            Fill(ddlPO, dt.DefaultView.ToTable(true, "POID", "PONo"), "PONo", "POID", "-- Select PO --");
        }

        protected void ddlFloor_SelectedIndexChanged(object sender, EventArgs e) { LoadLines(); }

        protected void ddlBuyer_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                LoadStyles(IdOrNull(ddlBuyer.SelectedValue));
                ddlPO.Items.Clear(); ddlPO.Items.Add(new ListItem("-- Select PO --", ""));
                ClearPoInfo();
            }
            catch (Exception ex) { ShowMessage("Error: " + ex.Message); }
        }

        protected void ddlStyle_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                object sid = IdOrNull(ddlStyle.SelectedValue);
                LoadPOs(sid);
                ClearPoInfo();
                if (sid != null)
                {
                    DataTable dt = Proc("dbo.Cutting_SP_Entry_GetTargetedPO", P("@BuyerId", null), P("@StyleId", sid)).Tables[0];
                    txtStyleDesc.Text = dt.Rows.Count > 0 ? Convert.ToString(dt.Rows[0]["StyleDescription"]) : "";
                }
            }
            catch (Exception ex) { ShowMessage("Error: " + ex.Message); }
        }

        protected void ddlPO_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                SyncGrids();
                int po = Int(ddlPO.SelectedValue);
                if (po <= 0) { ClearPoInfo(); return; }
                // PO বদলালে আগের Roll/Size বাদ
                Rolls = new List<RollRow>(); Sizes = new List<SizeRow>();
                LoadPoInfo(po, 0, true);
                Recalc(false);
            }
            catch (Exception ex) { ShowMessage("Error: " + ex.Message); }
        }

        private void ClearPoInfo()
        {
            txtPoNo.Text = txtOrderQty.Text = txtPrevCut.Text = txtCutBalance.Text = txtCuttingNo.Text = "";
            VsOrderQty = 0; VsPrevCut = 0; PoSizeQty = new Dictionary<string, int>();
            Rolls = new List<RollRow>(); Sizes = new List<SizeRow>();
            ddlColor.Items.Clear(); ddlColor.Items.Add(new ListItem("-- Select Color --", ""));
            Recalc(false);
        }

        /// <summary>PO র Order Qty, আগের Cut Qty, Cut Balance, Color, Size, Parts, GSM লোড।</summary>
        private void LoadPoInfo(int poId, int excludeEntryId, bool seedSizes)
        {
            DataSet ds = Proc("dbo.Cutting_SP_Entry_PoSummary", P("@POID", poId), P("@ExcludeEntryId", excludeEntryId));
            DataRow h = ds.Tables[0].Rows.Count > 0 ? ds.Tables[0].Rows[0] : null;
            if (h == null) { ShowMessage("PO পাওয়া যায়নি।"); return; }
            if (Convert.ToInt32(h["HasTarget"]) == 0)
            {
                ShowMessage("এই PO/Style এর কোনো Daily Cutting Target নেই। আগে Target সেট করুন।");
                ddlPO.ClearSelection(); return;
            }
            txtPoNo.Text = Convert.ToString(h["PONo"]);
            VsOrderQty = Convert.ToInt32(h["OrderQty"]);
            VsPrevCut = Convert.ToInt32(h["PrevCutQty"]);
            txtOrderQty.Text = VsOrderQty.ToString(); txtPrevCut.Text = VsPrevCut.ToString();
            txtCutBalance.Text = (VsOrderQty - VsPrevCut).ToString();
            if (h["DeliveryDate"] != DBNull.Value && string.IsNullOrEmpty(txtDelivery.Text))
                txtDelivery.Text = Convert.ToDateTime(h["DeliveryDate"]).ToString("yyyy-MM-dd", INV);

            // Colors
            ddlColor.Items.Clear(); ddlColor.Items.Add(new ListItem("-- Select Color --", ""));
            foreach (DataRow r in ds.Tables[1].Rows) ddlColor.Items.Add(new ListItem(Convert.ToString(r["ColorName"]), Convert.ToString(r["ColorCode"])));
            if (ddlColor.Items.Count == 2) ddlColor.SelectedIndex = 1;

            // Sizes (Ratio হাতে দিতে হবে, তাই ০ দিয়ে শুরু)
            var poSize = new Dictionary<string, int>();
            var seeded = new List<SizeRow>();
            foreach (DataRow r in ds.Tables[2].Rows)
            {
                string code = Convert.ToString(r["SizeCode"]);
                int q = Convert.ToInt32(r["OrderQty"]);
                poSize[code] = q;
                seeded.Add(new SizeRow { Name = code, OrderQty = q, Ratio = 0, MaxRatio = 0 });
            }
            PoSizeQty = poSize;
            if (seedSizes) Sizes = seeded;

            // Parts (Style Wise Bundle Parts Mapping থেকে)
            var parts = ds.Tables[3].Rows.Cast<DataRow>().Select(r => Convert.ToString(r["Name"])).ToList();
            txtParts.Text = parts.Count > 0 ? string.Join(",", parts.ToArray()) : "BACK+FRONT";

            // GSM (শুধু ফাঁকা থাকলে)
            if (ds.Tables.Count > 4 && ds.Tables[4].Rows.Count > 0 && string.IsNullOrWhiteSpace(txtGSM.Text))
                txtGSM.Text = Convert.ToString(ds.Tables[4].Rows[0]["GSM"]);

            // পরবর্তী Cutting No (শুধু নতুন Entry তে)
            if (excludeEntryId == 0)
            {
                DataTable nt = Proc("dbo.Cutting_SP_Entry_NextNo", P("@POID", poId)).Tables[0];
                txtCuttingNo.Text = Convert.ToInt32(nt.Rows[0]["NextNo"]).ToString("00");
            }
        }

        #endregion

        #region Roll / Size grid

        /// <summary>Grid/Repeater এর TextBox থেকে ব্যবহারকারীর দেওয়া মান ফিরিয়ে আনে।</summary>
        private void SyncGrids()
        {
            var rolls = Rolls;
            foreach (GridViewRow gr in gvRolls.Rows)
            {
                TextBox t = gr.FindControl("txtActl") as TextBox;
                if (t != null && gr.RowIndex < rolls.Count) rolls[gr.RowIndex].ActualBal = Dec(t.Text);
            }
            var sizes = Sizes;
            foreach (RepeaterItem it in rptSizes.Items)
            {
                if (it.ItemIndex >= sizes.Count) continue;
                TextBox n = it.FindControl("txtSizeName") as TextBox;
                TextBox r = it.FindControl("txtRatio") as TextBox;
                TextBox m = it.FindControl("txtMaxRatio") as TextBox;
                if (n != null) sizes[it.ItemIndex].Name = n.Text.Trim();
                if (r != null) sizes[it.ItemIndex].Ratio = Math.Max(0, Int(r.Text));
                if (m != null) sizes[it.ItemIndex].MaxRatio = Math.Max(0, Int(m.Text));
            }
            foreach (var s in sizes) { int q; s.OrderQty = PoSizeQty.TryGetValue(s.Name ?? "", out q) ? q : 0; }
        }

        private double MarkerYd()
        {
            double v = (double)Dec(txtMarkerLength.Text);
            return ddlMarkerLenUnit.SelectedValue == "CM" ? v / 91.44 : v / 36.0;
        }
        private double AllowYd()
        {
            double v = (double)Dec(txtAllowLength.Text);
            return ddlMarkerLenUnit.SelectedValue == "CM" ? v / 91.44 : v / 36.0;
        }

        /// <summary>সব হিসাব: Utilized / Th.Bal / Wastage, Total Lay, Cut Qty, Fabric, Consumption, Balance warning</summary>
        private void Recalc(bool sync = true)
        {
            if (sync) SyncGrids();
            double mYd = MarkerYd();
            foreach (var r in Rolls)
            {
                double lenYd = (r.Uom == "Meter") ? (double)r.Length / 0.9144 : (double)r.Length;
                double util = r.Lay * mYd;
                r.Util = (decimal)util;
                r.ThBal = (decimal)(lenYd - util);
                r.Waste = r.ThBal - r.ActualBal;
            }
            for (int i = 0; i < Rolls.Count; i++) Rolls[i].SlNo = i + 1;

            int totalLay = Rolls.Sum(r => r.Lay);
            int totalRatio = Sizes.Sum(s => s.Ratio);
            int cutQty = totalLay * totalRatio;
            double fabric = totalLay * (mYd + AllowYd());
            double consPcs = cutQty > 0 ? fabric / cutQty : 0;

            txtMarkerQty.Text = totalRatio.ToString();
            txtTotalLay.Text = totalLay.ToString();
            txtCuttingQty.Text = cutQty.ToString();
            txtFabricUse.Text = fabric.ToString("0.00", INV);
            txtConsPcs.Text = consPcs.ToString("0.00", INV);
            txtConsDzn.Text = (consPcs * 12).ToString("0.00", INV);

            int balance = VsOrderQty - VsPrevCut;
            lblWarn.Text = (VsOrderQty > 0 && cutQty > balance)
                ? "সতর্কতা: এই Entry র Cutting Qty (" + cutQty + ") অবশিষ্ট Cut Balance (" + balance + ") এর চেয়ে " + (cutQty - balance) + " পিস বেশি।"
                : "";

            gvRolls.DataSource = Rolls; gvRolls.DataBind();
            rptSizes.DataSource = Sizes; rptSizes.DataBind();
        }

        protected void Recalc_Changed(object sender, EventArgs e) { Recalc(true); }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                SyncGrids();
                if (Int(ddlPO.SelectedValue) <= 0) { ShowMessage("আগে Buyer → Style → PO সিলেক্ট করুন।"); return; }
                if (string.IsNullOrEmpty(ddlColor.SelectedValue)) { ShowMessage("Color সিলেক্ট করুন।"); return; }
                int lay = Int(txtLayQty.Text);
                if (lay <= 0) { ShowMessage("Lay Qty (Pcs) দিন।"); return; }
                if (string.IsNullOrWhiteSpace(txtRollNo.Text)) { ShowMessage("Roll No দিন।"); return; }
                if (Rolls.Any(r => r.RollNo == txtRollNo.Text.Trim() && r.Lot == txtLot.Text.Trim() && r.ColorCode == ddlColor.SelectedValue))
                { ShowMessage("এই Roll (একই Lot ও Color সহ) আগেই যুক্ত আছে।"); return; }

                Rolls.Insert(0, new RollRow
                {
                    PoNo = txtPoNo.Text,
                    ColorCode = ddlColor.SelectedValue,
                    ColorName = ddlColor.SelectedItem.Text,
                    Lot = txtLot.Text.Trim(),
                    RollNo = txtRollNo.Text.Trim(),
                    Shade = ddlShade.SelectedValue,
                    Lay = lay,
                    GSM = Dec(txtGSM.Text),
                    Length = Dec(txtLength.Text),
                    Uom = ddlLenUom.SelectedValue,
                    Weight = Dec(txtWeight.Text),
                    ActualBal = 0,
                    Shrink = ddlShrink.SelectedValue,
                    Delivery = txtDelivery.Text,
                    OrderPlace = txtOrderPlace.Text.Trim()
                });
                txtLot.Text = txtRollNo.Text = txtLength.Text = txtWeight.Text = txtLayQty.Text = "";
                Recalc(false);
            }
            catch (Exception ex) { ShowMessage("Error: " + ex.Message); }
        }

        protected void gvRolls_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "DelRow") return;
            SyncGrids();
            int i = Int(Convert.ToString(e.CommandArgument));
            if (i >= 0 && i < Rolls.Count) Rolls.RemoveAt(i);
            Recalc(false);
        }

        protected void rptSizes_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "DelSize") return;
            SyncGrids();
            int i = Int(Convert.ToString(e.CommandArgument));
            if (i >= 0 && i < Sizes.Count) Sizes.RemoveAt(i);
            Recalc(false);
        }

        protected void btnAddSize_Click(object sender, EventArgs e)
        {
            SyncGrids();
            string n = txtNewSize.Text.Trim();
            if (n.Length == 0) { ShowMessage("Size এর নাম দিন।"); return; }
            if (Sizes.Any(s => string.Equals(s.Name, n, StringComparison.OrdinalIgnoreCase))) { ShowMessage("এই Size আগেই আছে।"); return; }
            Sizes.Add(new SizeRow { Name = n, Ratio = 0, MaxRatio = 0 });
            txtNewSize.Text = "";
            Recalc(false);
        }

        /// <summary>PO র Size তালিকা আবার আনে, কিন্তু আগে দেওয়া Ratio গুলো ধরে রাখে।</summary>
        protected void btnRefreshRatio_Click(object sender, EventArgs e)
        {
            try
            {
                SyncGrids();
                int po = Int(ddlPO.SelectedValue);
                if (po <= 0) { Recalc(false); return; }
                var old = Sizes.ToDictionary(s => s.Name ?? "", s => s, StringComparer.OrdinalIgnoreCase);
                DataSet ds = Proc("dbo.Cutting_SP_Entry_PoSummary", P("@POID", po), P("@ExcludeEntryId", Int(hfEntryId.Value)));
                var list = new List<SizeRow>();
                foreach (DataRow r in ds.Tables[2].Rows)
                {
                    string code = Convert.ToString(r["SizeCode"]);
                    SizeRow o;
                    list.Add(new SizeRow
                    {
                        Name = code,
                        OrderQty = Convert.ToInt32(r["OrderQty"]),
                        Ratio = old.TryGetValue(code, out o) ? o.Ratio : 0,
                        MaxRatio = old.TryGetValue(code, out o) ? o.MaxRatio : 0
                    });
                }
                foreach (var s in Sizes) if (!list.Any(x => string.Equals(x.Name, s.Name, StringComparison.OrdinalIgnoreCase))) list.Add(s);
                Sizes = list;
                Recalc(false);
            }
            catch (Exception ex) { ShowMessage("Error: " + ex.Message); }
        }

        #endregion

        #region Save / Load / Delete / Clear

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                Recalc();
                int entryId = Int(hfEntryId.Value);
                int po = Int(ddlPO.SelectedValue), style = Int(ddlStyle.SelectedValue), buyer = Int(ddlBuyer.SelectedValue);
                if (Int(ddlFloor.SelectedValue) <= 0) { ShowMessage("Cutting (Floor) সিলেক্ট করুন।"); return; }
                if (Int(ddlLine.SelectedValue) <= 0) { ShowMessage("Line সিলেক্ট করুন।"); return; }
                if (buyer <= 0 || style <= 0 || po <= 0) { ShowMessage("Buyer, Style ও PO সিলেক্ট করুন।"); return; }
                if (Dec(txtMarkerLength.Text) <= 0) { ShowMessage("Marker Length দিন।"); return; }
                if (Int(txtBundleQty.Text) <= 0) { ShowMessage("Bundle Qty দিন।"); return; }
                if (Rolls.Count == 0) { ShowMessage("কমপক্ষে একটি Roll যুক্ত করুন।"); return; }
                if (Sizes.Sum(s => s.Ratio) <= 0) { ShowMessage("কমপক্ষে একটি Size এ Ratio দিন।"); return; }
                DateTime cd;
                if (!DateTime.TryParse(txtCuttingDate.Text + " " + (string.IsNullOrEmpty(txtCuttingTime.Text) ? "00:00" : txtCuttingTime.Text), INV, DateTimeStyles.None, out cd))
                { ShowMessage("Cutting Date সঠিক নয়।"); return; }

                var rx = new XElement("rolls", Rolls.Select((r, i) => new XElement("r",
                    new XAttribute("sl", i + 1), new XAttribute("color", r.ColorCode ?? ""), new XAttribute("cname", r.ColorName ?? ""),
                    new XAttribute("lot", r.Lot ?? ""), new XAttribute("roll", r.RollNo ?? ""), new XAttribute("shade", r.Shade ?? ""),
                    new XAttribute("lay", r.Lay), new XAttribute("gsm", r.GSM), new XAttribute("len", r.Length),
                    new XAttribute("uom", r.Uom ?? "Yard"), new XAttribute("wt", r.Weight), new XAttribute("actl", r.ActualBal),
                    new XAttribute("shr", r.Shrink ?? ""), new XAttribute("del", r.Delivery ?? ""), new XAttribute("ord", r.OrderPlace ?? ""))));
                var sx = new XElement("sizes", Sizes.Where(s => !string.IsNullOrWhiteSpace(s.Name)).Select((s, i) => new XElement("s",
                    new XAttribute("no", i + 1), new XAttribute("code", s.Name), new XAttribute("ratio", s.Ratio), new XAttribute("max", s.MaxRatio))));

                var pNewId = new SqlParameter("@NewEntryId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                var pNewNo = new SqlParameter("@NewCuttingNo", SqlDbType.Int) { Direction = ParameterDirection.Output };
                var pMsg = new SqlParameter("@ResultMessage", SqlDbType.NVarChar, 300) { Direction = ParameterDirection.Output };

                SqlConnection con = conn.openConnection();
                try
                {
                    using (SqlCommand cmd = new SqlCommand("dbo.Cutting_SP_Entry_Save", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddRange(new[] {
                            P("@EntryId", entryId), P("@FloorId", Int(ddlFloor.SelectedValue)), P("@CuttingTableId", Int(ddlLine.SelectedValue)),
                            P("@BuyerId", buyer), P("@StyleId", style), P("@POID", po), P("@CutType", ddlType.SelectedValue),
                            P("@IsTube", chkIsTube.Checked), P("@IsContract", chkContractCutting.Checked), P("@EmployeeId", txtEmployeeId.Text.Trim()),
                            P("@MarkerLength", Dec(txtMarkerLength.Text)), P("@MarkerLenUnit", ddlMarkerLenUnit.SelectedValue),
                            P("@MarkerWidth", Dec(txtMarkerWidth.Text)), P("@MarkerWidUnit", ddlMarkerWidUnit.SelectedValue),
                            P("@AllowLength", Dec(txtAllowLength.Text)), P("@AllowWidth", Dec(txtAllowWidth.Text)),
                            P("@BundleQty", Int(txtBundleQty.Text)), P("@MinBundleQty", Dec(txtMinBundleQty.Text)),
                            P("@BNS", Math.Max(1, Int(txtBNS.Text))), P("@SNS", Math.Max(1, Int(txtSNS.Text))),
                            P("@CuttingDate", cd), P("@Remarks", txtRemarks.Text.Trim()),
                            P("@FabricUse", Dec(txtFabricUse.Text)), P("@UserId", UserId)
                        });
                        cmd.Parameters.Add(new SqlParameter("@RollsXml", SqlDbType.Xml) { Value = rx.ToString() });
                        cmd.Parameters.Add(new SqlParameter("@SizesXml", SqlDbType.Xml) { Value = sx.ToString() });
                        cmd.Parameters.Add(pNewId); cmd.Parameters.Add(pNewNo); cmd.Parameters.Add(pMsg);
                        cmd.ExecuteNonQuery();
                    }
                }
                finally { if (con.State != ConnectionState.Closed) con.Close(); }

                string msg = Convert.ToString(pMsg.Value);
                if (msg != "OK") { ShowMessage(msg); return; }

                int newId = Convert.ToInt32(pNewId.Value);
                hfEntryId.Value = newId.ToString();
                txtCuttingNo.Text = Convert.ToInt32(pNewNo.Value).ToString("00");
                lblMode.Text = "Editing Entry #" + newId + " (Cutting No " + txtCuttingNo.Text + ")";
                ddlBuyer.Enabled = ddlStyle.Enabled = ddlPO.Enabled = false;
                LoadSaved();
                string extra = lblWarn.Text.Length > 0 ? " " + lblWarn.Text : "";
                ShowMessage("Saved. Cutting No: " + txtCuttingNo.Text + "." + extra);
            }
            catch (Exception ex) { ShowMessage("Save করা যায়নি: " + ex.Message); }
        }

        protected void gvSaved_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "EditEntry") return;
            try { LoadEntry(Int(Convert.ToString(e.CommandArgument))); }
            catch (Exception ex) { ShowMessage("Entry লোড করা যায়নি: " + ex.Message); }
        }

        private void LoadEntry(int id)
        {
            DataSet ds = Proc("dbo.Cutting_SP_Entry_Get", P("@EntryId", id));
            if (ds.Tables[0].Rows.Count == 0) { ShowMessage("Entry পাওয়া যায়নি।"); return; }
            DataRow m = ds.Tables[0].Rows[0];

            hfEntryId.Value = id.ToString();
            SafeSelect(ddlFloor, Convert.ToString(m["FloorId"]));
            LoadLines(); SafeSelect(ddlLine, Convert.ToString(m["CuttingTableId"]));
            LoadBuyers(); SafeSelect(ddlBuyer, Convert.ToString(m["BuyerId"]));
            LoadStyles(m["BuyerId"]); SafeSelect(ddlStyle, Convert.ToString(m["StyleId"]));
            LoadPOs(m["StyleId"]); SafeSelect(ddlPO, Convert.ToString(m["POID"]));
            ddlBuyer.Enabled = ddlStyle.Enabled = ddlPO.Enabled = false;   // PO বদলানো যাবে না (Cutting No PO এর সাথে বাঁধা)

            txtStyleDesc.Text = Convert.ToString(m["StyleDescription"]);
            txtCuttingNo.Text = Convert.ToInt32(m["CuttingNo"]).ToString("00");
            SafeSelect(ddlType, Convert.ToString(m["CutType"]));
            chkIsTube.Checked = Convert.ToBoolean(m["IsTube"]); chkContractCutting.Checked = Convert.ToBoolean(m["IsContract"]);
            txtEmployeeId.Text = Convert.ToString(m["EmployeeId"]);
            txtMarkerLength.Text = Convert.ToDecimal(m["MarkerLength"]).ToString("0.###", INV); SafeSelect(ddlMarkerLenUnit, Convert.ToString(m["MarkerLenUnit"]));
            txtMarkerWidth.Text = Convert.ToDecimal(m["MarkerWidth"]).ToString("0.###", INV); SafeSelect(ddlMarkerWidUnit, Convert.ToString(m["MarkerWidUnit"]));
            txtAllowLength.Text = Convert.ToDecimal(m["AllowLength"]).ToString("0.###", INV);
            txtAllowWidth.Text = Convert.ToDecimal(m["AllowWidth"]).ToString("0.###", INV);
            txtBundleQty.Text = Convert.ToString(m["BundleQty"]);
            txtMinBundleQty.Text = Convert.ToDecimal(m["MinBundleQty"]).ToString("0.##", INV);
            txtBNS.Text = Convert.ToString(m["BNS"]); txtSNS.Text = Convert.ToString(m["SNS"]);
            DateTime cd = Convert.ToDateTime(m["CuttingDate"]);
            txtCuttingDate.Text = cd.ToString("yyyy-MM-dd", INV); txtCuttingTime.Text = cd.ToString("HH:mm", INV);
            txtRemarks.Text = Convert.ToString(m["Remarks"]);

            // PO তথ্য (এই Entry বাদ দিয়ে আগের Cut যোগফল)
            Rolls = new List<RollRow>(); Sizes = new List<SizeRow>();
            LoadPoInfo(Convert.ToInt32(m["POID"]), id, false);

            string po = Convert.ToString(m["PONo"]);
            Rolls = ds.Tables[1].Rows.Cast<DataRow>().Select(r => new RollRow
            {
                PoNo = po,
                ColorCode = Convert.ToString(r["ColorCode"]),
                ColorName = Convert.ToString(r["ColorName"]),
                Lot = Convert.ToString(r["LotNo"]),
                RollNo = Convert.ToString(r["RollNo"]),
                Shade = Convert.ToString(r["Shade"]),
                Lay = Convert.ToInt32(r["LayQty"]),
                GSM = Convert.ToDecimal(r["GSM"]),
                Length = Convert.ToDecimal(r["RollLength"]),
                Uom = Convert.ToString(r["Uom"]),
                Weight = Convert.ToDecimal(r["WeightKg"]),
                ActualBal = Convert.ToDecimal(r["ActualBal"]),
                Shrink = Convert.ToString(r["ShrinkGroup"]),
                OrderPlace = Convert.ToString(r["OrderPlace"]),
                Delivery = r["DeliveryDate"] == DBNull.Value ? "" : Convert.ToDateTime(r["DeliveryDate"]).ToString("yyyy-MM-dd", INV)
            }).ToList();
            Sizes = ds.Tables[2].Rows.Cast<DataRow>().Select(r => new SizeRow
            {
                Name = Convert.ToString(r["SizeCode"]),
                Ratio = Convert.ToInt32(r["Ratio"]),
                MaxRatio = Convert.ToInt32(r["MaxRatio"])
            }).ToList();

            lblMode.Text = "Editing Entry #" + id + " (Cutting No " + txtCuttingNo.Text + ")";
            gvRolls.DataSource = null; gvRolls.DataBind();   // পুরনো সারির TextBox মান যেন SyncGrids এ না আসে
            rptSizes.DataSource = null; rptSizes.DataBind();
            Recalc(false);
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            int id = Int(hfEntryId.Value);
            if (id <= 0) { ShowMessage("মুছতে আগে তালিকা থেকে একটি Entry Select করুন।"); return; }
            try
            {
                Proc("dbo.Cutting_SP_Entry_Delete", P("@EntryId", id), P("@UserId", UserId));
                ResetForm(); LoadSaved();
                ShowMessage("Entry মুছে ফেলা হয়েছে।");
            }
            catch (Exception ex) { ShowMessage("Delete করা যায়নি: " + ex.Message); }
        }

        protected void btnClear_Click(object sender, EventArgs e) { ResetForm(); }

        #endregion

        #region Search list

        private void LoadSaved()
        {
            DateTime f, t;
            DataTable dt = Proc("dbo.Cutting_SP_Entry_List",
                P("@DateFrom", DateTime.TryParse(txtFromDate.Text, INV, DateTimeStyles.None, out f) ? (object)f : null),
                P("@DateTo", DateTime.TryParse(txtToDate.Text, INV, DateTimeStyles.None, out t) ? (object)t : null),
                P("@BuyerId", IdOrNull(ddlSBuyer.SelectedValue)), P("@StyleId", null), P("@POID", null),
                P("@FloorId", IdOrNull(ddlSFloor.SelectedValue))).Tables[0];

            var filters = new List<string>();
            if (!string.IsNullOrWhiteSpace(txtSPo.Text)) filters.Add("PONo LIKE '%" + txtSPo.Text.Trim().Replace("'", "''") + "%'");
            if (!string.IsNullOrWhiteSpace(txtSStyle.Text)) filters.Add("StyleNo LIKE '%" + txtSStyle.Text.Trim().Replace("'", "''") + "%'");
            dt.DefaultView.RowFilter = string.Join(" AND ", filters.ToArray());
            gvSaved.DataSource = dt.DefaultView; gvSaved.DataBind();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try { LoadSaved(); } catch (Exception ex) { ShowMessage("Search ব্যর্থ: " + ex.Message); }
        }

        #endregion

        #region Print (HTML view)

        protected void btnBundleChart_Click(object sender, EventArgs e) { OpenPrint("chart"); }
        protected void btnBundleCard_Click(object sender, EventArgs e) { OpenPrint("card"); }

        private void OpenPrint(string type)
        {
            int id = Int(hfEntryId.Value);
            if (id <= 0) { ShowMessage("রিপোর্টের আগে Entry Save করুন (বা তালিকা থেকে Select করুন)।"); return; }
            string url = "CuttingBundlePrint.aspx?id=" + id + "&type=" + type +
                         "&co=" + HttpUtility.UrlEncode(txtCompany.Text) +
                         "&sfx=" + HttpUtility.UrlEncode(txtSizeSuffix.Text) +
                         "&parts=" + HttpUtility.UrlEncode(txtParts.Text) +
                         "&code=" + HttpUtility.UrlEncode(txtShortCode.Text) +
                         "&slot=" + Math.Max(0, Int(txtSlot.Text)) + "&per=" + Math.Max(1, Int(txtPerPage.Text));
            ClientScript.RegisterStartupScript(this.GetType(), Guid.NewGuid().ToString(), "window.open('" + url.Replace("'", "\\'") + "','_blank');", true);
        }

        #endregion
    }
}
