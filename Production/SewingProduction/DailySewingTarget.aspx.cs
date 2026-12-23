using Nexa_ERP.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.Production.SewingProduction
{
    public partial class DailySewingTarget : System.Web.UI.Page
    {
        // 1-2 PM is lunch (the saved slot times are set in usp_SewingTarget_Save). Only the slot clock times live here; every calculation is in the stored procedures.
        private static readonly int[] SlotStartHour = { 8, 9, 10, 11, 12, 14, 15, 16 };

        #region Helpers / DTOs

        private sealed class ConScope : IDisposable
        {
            public SqlConnection Con { get; private set; }
            public ConScope(SqlConnection con) { Con = con; }
            public void Dispose() { if (Con != null && Con.State != ConnectionState.Closed) Con.Close(); }
        }

        [Serializable]
        public class DetailItem
        {
            public int RowNo { get; set; }
            public int BuyerId { get; set; }
            public string BuyerName { get; set; }
            public int StyleId { get; set; }
            public string StyleNo { get; set; }
            public int PoId { get; set; }
            public string PONo { get; set; }
            public string ColorCode { get; set; }
            public decimal SMV { get; set; }
            public int Manpower { get; set; }
            public decimal WorkHours { get; set; }
            public decimal Efficiency { get; set; }
            public int CalcTarget { get; set; }
            public bool IsManual { get; set; }
            public int DailyTarget { get; set; }
            public string Remarks { get; set; }
            public int ActualQty { get; set; }
            public decimal Achievement { get; set; }
            public int[] Hourly { get; set; }
        }

        public class LookupItem { public string Value; public string Text; }

        /// <summary>Result of dbo.usp_SewingTarget_CalcRow (all numbers are calculated in SQL).</summary>
        public class CalcResult
        {
            public decimal SMV;
            public int CalcTarget;
            public int DailyTarget;
            public bool IsManual;
            public string Formula;
            public string Message;
            public int[] Hourly = new int[8];
            public bool[] Work = new bool[8];
            public int[] Cum = new int[8];
            public int[] Pct = new int[8];
            public int HourTotal;
            public int Remaining;
            public string Badge;
            public string BadgeKey;
        }

        private class Rights { public bool CanApprove, CanRevise, CanOverride; }
        private Rights R = new Rights();

        private List<DetailItem> Items
        {
            get
            {
                var l = ViewState["Items"] as List<DetailItem>;
                if (l == null) { l = new List<DetailItem>(); ViewState["Items"] = l; }
                return l;
            }
        }
        private int? EditIdx { get { return ViewState["EditIdx"] as int?; } set { ViewState["EditIdx"] = value; } }
        private string CurStatus { get { return ViewState["Status"] as string ?? "New"; } set { ViewState["Status"] = value; } }
        private int CurTargetId { get { int i; return int.TryParse(hfTargetId.Value, out i) ? i : 0; } set { hfTargetId.Value = value > 0 ? value.ToString() : ""; } }
        private int UserId { get { return CurUser(); } }

        private static int CurUser()
        {
            var s = HttpContext.Current != null ? HttpContext.Current.Session : null;
            int i;
            return s != null && s["UserId"] != null && int.TryParse(s["UserId"].ToString(), out i) ? i : 0;
        }

        private static DataSet Run(string sp, params SqlParameter[] p)
        {
            var conn = new DatabaseConnectionMerchandising();
            using (var cs = new ConScope(conn.openConnection()))
            using (var cmd = new SqlCommand(sp, cs.Con) { CommandType = CommandType.StoredProcedure })
            {
                if (p != null && p.Length > 0) cmd.Parameters.AddRange(p);
                var ds = new DataSet();
                new SqlDataAdapter(cmd).Fill(ds);
                return ds;
            }
        }
        private static SqlParameter P(string n, object v) { return new SqlParameter(n, v ?? DBNull.Value); }
        private static SqlParameter Dec(string n, byte precision, byte scale, decimal v)
        {
            return new SqlParameter(n, SqlDbType.Decimal) { Precision = precision, Scale = scale, Value = v };
        }
        private static List<LookupItem> ToItems(DataTable dt, string val, string txt)
        {
            return dt.Rows.Cast<DataRow>().Select(r => new LookupItem { Value = r[val].ToString(), Text = r[txt].ToString() }).ToList();
        }
        private static void RequireLogin()
        {
            if (HttpContext.Current.Session == null || HttpContext.Current.Session["UserId"] == null)
                throw new UnauthorizedAccessException("Session expired. Please login again.");
        }

        /// <summary>Calls dbo.usp_SewingTarget_CalcRow. No calculation is done in C#.</summary>
        private static CalcResult CallCalc(int lineId, int buyerId, int styleId, int poId, string color, int manpower, decimal workHours,
                                           decimal efficiency, bool isManual, int manualTarget, int[] hourly, bool[] work, bool autoDist, bool fromHours, bool validate)
        {
            var slots = new DataTable();
            slots.Columns.Add("SlotNo", typeof(byte)); slots.Columns.Add("IsWork", typeof(bool)); slots.Columns.Add("TargetQty", typeof(int));
            for (int i = 0; i < 8; i++)
                slots.Rows.Add((byte)(i + 1), work == null || i >= work.Length ? true : work[i], hourly == null || i >= hourly.Length ? 0 : hourly[i]);

            var ps = new SqlParameter("@Slots", SqlDbType.Structured) { TypeName = "dbo.SewingSlotInputType", Value = slots };
            DataSet ds = Run("dbo.usp_SewingTarget_CalcRow",
                P("@LineId", lineId), P("@BuyerId", buyerId), P("@StyleId", styleId), P("@PoId", poId), P("@ColorCode", color),
                P("@Manpower", manpower), Dec("@WorkingHours", 5, 2, workHours), Dec("@Efficiency", 6, 2, efficiency),
                P("@IsManual", isManual), P("@ManualTarget", manualTarget), P("@UserId", CurUser()),
                P("@AutoDistribute", autoDist), P("@FromHours", fromHours), P("@Validate", validate), ps);

            var r = new CalcResult();
            DataRow m = ds.Tables[0].Rows[0];
            r.SMV = Convert.ToDecimal(m["SMV"]);
            r.CalcTarget = Convert.ToInt32(m["CalcTarget"]);
            r.DailyTarget = Convert.ToInt32(m["DailyTarget"]);
            r.IsManual = Convert.ToBoolean(m["IsManual"]);
            r.Formula = m["Formula"].ToString();
            r.Message = m["ErrMsg"].ToString();
            foreach (DataRow s in ds.Tables[1].Rows)
            {
                int k = Convert.ToInt32(s["SlotNo"]) - 1;
                r.Hourly[k] = Convert.ToInt32(s["TargetQty"]);
                r.Work[k] = Convert.ToBoolean(s["IsWork"]);
                r.Cum[k] = Convert.ToInt32(s["CumQty"]);
                r.Pct[k] = Convert.ToInt32(s["CumPct"]);
            }
            DataRow t = ds.Tables[2].Rows[0];
            r.HourTotal = Convert.ToInt32(t["HourTotal"]);
            r.Remaining = Convert.ToInt32(t["Remaining"]);
            r.Badge = t["Badge"].ToString();
            r.BadgeKey = t["BadgeKey"].ToString();
            return r;
        }

        #endregion

        #region AJAX page methods (dependent dropdowns + live calculation)

        [WebMethod(EnableSession = true)] public static List<LookupItem> GetLines(int floorId) { RequireLogin(); return ToItems(Run("dbo.usp_SewingTarget_GetLines", P("@FloorId", floorId)).Tables[0], "LineId", "LineName"); }
        [WebMethod(EnableSession = true)] public static List<LookupItem> GetBuyers(int lineId) { RequireLogin(); return ToItems(Run("dbo.usp_SewingTarget_GetBuyers", P("@LineId", lineId)).Tables[0], "BuyerId", "BuyerName"); }
        [WebMethod(EnableSession = true)] public static List<LookupItem> GetStyles(int lineId, int buyerId) { RequireLogin(); return ToItems(Run("dbo.usp_SewingTarget_GetStyles", P("@LineId", lineId), P("@BuyerId", buyerId)).Tables[0], "StyleId", "StyleText"); }
        [WebMethod(EnableSession = true)] public static List<LookupItem> GetOrders(int lineId, int styleId) { RequireLogin(); return ToItems(Run("dbo.usp_SewingTarget_GetOrders", P("@LineId", lineId), P("@StyleId", styleId)).Tables[0], "PoId", "PONo"); }
        [WebMethod(EnableSession = true)] public static List<LookupItem> GetColors(int poId) { RequireLogin(); return ToItems(Run("dbo.usp_SewingTarget_GetColors", P("@PoId", poId)).Tables[0], "ColorCode", "ColorCode"); }
        [WebMethod(EnableSession = true)]
        public static decimal GetSMV(int styleId)
        {
            RequireLogin();
            var dt = Run("dbo.usp_SewingTarget_GetSMV", P("@StyleId", styleId)).Tables[0];
            return dt.Rows.Count == 0 ? 0m : Convert.ToDecimal(dt.Rows[0][0]);
        }

        /// <summary>Live preview for the entry panel: SMV, target, hourly cumulative/%, totals - all from the stored procedure.</summary>
        [WebMethod(EnableSession = true)]
        public static CalcResult CalcRow(int lineId, int buyerId, int styleId, int poId, string colorCode, int manpower, decimal workHours,
                                         decimal efficiency, bool isManual, int manualTarget, int[] hourly, bool[] work, bool autoDist, bool fromHours)
        {
            RequireLogin();
            return CallCalc(lineId, buyerId, styleId, poId, colorCode, manpower, workHours, efficiency, isManual, manualTarget, hourly, work, autoDist, fromHours, false);
        }

        #endregion

        #region Page events

        protected void Page_Load(object sender, EventArgs e)
        {
            hfUserId.Value = UserId.ToString();
            LoadRights();

            if (!IsPostBack)
            {
                txtTargetDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                txtFromDate.Text = DateTime.Today.AddDays(-7).ToString("yyyy-MM-dd");
                txtToDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                LoadFloors();
                LoadList();
                ClearEntry();
                BindDetails();
            }
            else
            {
                // dropdown options were filled by JavaScript; rebuild them from the posted values
                BindCascade(FormInt(ddlFloor), FormInt(ddlLine), FormInt(ddlBuyer), FormInt(ddlStyle), FormInt(ddlOrder), Form(ddlColor));
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            string s = CurStatus;
            bool editable = s == "New" || s == "Draft" || s == "Rejected" || s == "Revised";
            bool canEdit = editable || (s == "Approved" && R.CanRevise);
            btnAdd.Enabled = canEdit;
            btnSave.Visible = editable;
            btnSubmit.Visible = editable;
            btnApprove.Visible = s == "Submitted" && R.CanApprove;
            btnReject.Visible = s == "Submitted" && R.CanApprove;
            btnRevise.Visible = s == "Approved" && R.CanRevise;
            chkManual.Enabled = R.CanOverride;
            chkCapOverride.Visible = R.CanOverride;

            lblStatus.Text = s;
            string color = s == "Approved" ? "bg-green-100 text-green-700" : s == "Submitted" ? "bg-blue-100 text-blue-700"
                         : s == "Rejected" ? "bg-red-100 text-red-600" : s == "Revised" ? "bg-amber-100 text-amber-700" : "bg-gray-200 text-gray-700";
            lblStatus.CssClass = "px-3 py-0.5 rounded-full font-semibold " + color;

            // totals come from the stored procedure
            int lineTarget = 0, totalMP = 0;
            try
            {
                var dt = new DataTable();
                dt.Columns.Add("Manpower", typeof(int)); dt.Columns.Add("WorkingHours", typeof(decimal)); dt.Columns.Add("DailyTarget", typeof(int));
                foreach (var i in Items) dt.Rows.Add(i.Manpower, i.WorkHours, i.DailyTarget);
                var p = new SqlParameter("@Items", SqlDbType.Structured) { TypeName = "dbo.SewingSummaryRowType", Value = dt };
                DataRow r = Run("dbo.usp_SewingTarget_CalcSummary", p).Tables[0].Rows[0];
                lineTarget = Convert.ToInt32(r["LineTarget"]);
                totalMP = Convert.ToInt32(r["TotalMP"]);
            }
            catch (Exception ex) { ShowMessage("Could not calculate totals. " + ex.Message, false); }
            lblLineTarget.Text = lineTarget.ToString();
            txtTotalTarget.Text = lineTarget.ToString();
            lblTotalMP.Text = totalMP.ToString();
        }

        #endregion

        #region Loading

        private string Form(Control c) { return (Request.Form[c.UniqueID] ?? "").Trim(); }
        private int FormInt(Control c) { int v; return int.TryParse(Form(c), out v) ? v : 0; }
        private TextBox HourBox(int n) { return new[] { txtH1, txtH2, txtH3, txtH4, txtH5, txtH6, txtH7, txtH8 }[n - 1]; }
        private CheckBox HourChk(int n) { return new[] { chkH1, chkH2, chkH3, chkH4, chkH5, chkH6, chkH7, chkH8 }[n - 1]; }
        private static int SelInt(DropDownList d) { int v; return int.TryParse(d.SelectedValue, out v) ? v : 0; }

        private void LoadRights()
        {
            try
            {
                var dt = Run("dbo.usp_SewingTarget_GetRights", P("@UserId", UserId)).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    R.CanApprove = Convert.ToBoolean(dt.Rows[0]["CanApprove"]);
                    R.CanRevise = Convert.ToBoolean(dt.Rows[0]["CanRevise"]);
                    R.CanOverride = Convert.ToBoolean(dt.Rows[0]["CanOverride"]);
                }
            }
            catch (Exception ex) { ShowMessage("Could not load user rights. " + ex.Message, false); }
        }

        private void LoadFloors()
        {
            try
            {
                var dt = Run("dbo.usp_Floor_GetList").Tables[0];
                Fill(ddlFloor, dt, "FloorName", "FloorId", "-- Select Floor --", null);
            }
            catch (Exception ex) { ShowMessage("Could not load floors. " + ex.Message, false); }
        }

        private static void Fill(DropDownList ddl, DataTable dt, string textF, string valueF, string placeholder, string selected)
        {
            ddl.Items.Clear();
            ddl.Items.Add(new ListItem(placeholder, ""));
            if (dt != null)
                foreach (DataRow r in dt.Rows) ddl.Items.Add(new ListItem(r[textF].ToString(), r[valueF].ToString()));
            ddl.ClearSelection();
            var it = string.IsNullOrEmpty(selected) ? null : ddl.Items.FindByValue(selected);
            if (it != null) it.Selected = true;
        }

        private void BindCascade(int floor, int line, int buyer, int style, int po, string color)
        {
            try
            {
                Fill(ddlLine, floor > 0 ? Run("dbo.usp_SewingTarget_GetLines", P("@FloorId", floor)).Tables[0] : null, "LineName", "LineId", "-- Select Line --", line.ToString());
                Fill(ddlBuyer, line > 0 ? Run("dbo.usp_SewingTarget_GetBuyers", P("@LineId", line)).Tables[0] : null, "BuyerName", "BuyerId", "-- Select Buyer --", buyer.ToString());
                Fill(ddlStyle, line > 0 && buyer > 0 ? Run("dbo.usp_SewingTarget_GetStyles", P("@LineId", line), P("@BuyerId", buyer)).Tables[0] : null, "StyleText", "StyleId", "-- Select Style --", style.ToString());
                Fill(ddlOrder, line > 0 && style > 0 ? Run("dbo.usp_SewingTarget_GetOrders", P("@LineId", line), P("@StyleId", style)).Tables[0] : null, "PONo", "PoId", "-- Select Order --", po.ToString());
                Fill(ddlColor, po > 0 ? Run("dbo.usp_SewingTarget_GetColors", P("@PoId", po)).Tables[0] : null, "ColorCode", "ColorCode", "-- Select Color --", color);
                if (floor > 0) { var f = ddlFloor.Items.FindByValue(floor.ToString()); if (f != null) { ddlFloor.ClearSelection(); f.Selected = true; } }
            }
            catch (Exception ex) { ShowMessage("Could not load dropdowns. " + ex.Message, false); }
        }

        private void LoadList()
        {
            try
            {
                DateTime f, t;
                if (!DateTime.TryParse(txtFromDate.Text, out f)) f = DateTime.Today.AddDays(-7);
                if (!DateTime.TryParse(txtToDate.Text, out t)) t = DateTime.Today;
                gvList.DataSource = Run("dbo.usp_SewingTarget_GetList", P("@FromDate", f), P("@ToDate", t)).Tables[0];
                gvList.DataBind();
            }
            catch (Exception ex) { ShowMessage("Could not load list. " + ex.Message, false); }
        }

        private void LoadTarget(int id)
        {
            DataSet ds = Run("dbo.usp_SewingTarget_GetById", P("@TargetId", id));
            if (ds.Tables[0].Rows.Count == 0) { ShowMessage("Target not found.", false); return; }
            DataRow m = ds.Tables[0].Rows[0];

            CurTargetId = id;
            CurStatus = m["Status"].ToString();
            lblRevNo.Text = "Rev: " + m["RevisionNo"];
            txtTargetDate.Text = Convert.ToDateTime(m["TargetDate"]).ToString("yyyy-MM-dd");

            var hourly = ds.Tables[2].Rows.Cast<DataRow>().ToLookup(r => Convert.ToInt32(r["DetailId"]));
            Items.Clear();
            int n = 1;
            foreach (DataRow r in ds.Tables[1].Rows)
            {
                int[] h = new int[8];
                foreach (DataRow hr in hourly[Convert.ToInt32(r["DetailId"])]) h[Convert.ToInt32(hr["SlotNo"]) - 1] = Convert.ToInt32(hr["TargetQty"]);
                Items.Add(new DetailItem
                {
                    RowNo = n++,
                    BuyerId = Convert.ToInt32(r["BuyerId"]),
                    BuyerName = r["BuyerName"].ToString(),
                    StyleId = Convert.ToInt32(r["StyleId"]),
                    StyleNo = r["StyleNo"].ToString(),
                    PoId = Convert.ToInt32(r["PoId"]),
                    PONo = r["PONo"].ToString(),
                    ColorCode = r["ColorCode"].ToString(),
                    SMV = Convert.ToDecimal(r["SMV"]),
                    Manpower = Convert.ToInt32(r["Manpower"]),
                    WorkHours = Convert.ToDecimal(r["WorkingHours"]),
                    Efficiency = Convert.ToDecimal(r["Efficiency"]),
                    CalcTarget = Convert.ToInt32(r["CalcTarget"]),
                    IsManual = Convert.ToBoolean(r["IsManual"]),
                    DailyTarget = Convert.ToInt32(r["DailyTarget"]),
                    Remarks = r["Remarks"].ToString(),
                    ActualQty = Convert.ToInt32(r["ActualQty"]),
                    Achievement = Convert.ToDecimal(r["Achievement"]),
                    Hourly = h
                });
            }
            BindCascade(Convert.ToInt32(m["FloorId"]), Convert.ToInt32(m["LineId"]), 0, 0, 0, null);
            ddlFloor.ClearSelection();
            var fi = ddlFloor.Items.FindByValue(m["FloorId"].ToString()); if (fi != null) fi.Selected = true;
            ClearEntry(false);
            BindDetails();
            gvHistory.DataSource = Run("dbo.usp_SewingTarget_GetHistory", P("@TargetId", id)).Tables[0];
            gvHistory.DataBind();
        }

        private void BindDetails() { gvDetails.DataSource = Items; gvDetails.DataBind(); }

        private void ClearEntry(bool keepCascade = true)
        {
            txtManpower.Text = ""; txtWorkHours.Text = "8"; txtEfficiency.Text = ""; txtSMV.Text = ""; txtCalcTarget.Text = "0";
            txtManualTarget.Text = "0"; chkManual.Checked = false; txtDailyTarget.Text = "0";
            for (int i = 1; i <= 8; i++) { HourBox(i).Text = "0"; HourChk(i).Checked = true; }
            EditIdx = null;
            if (!keepCascade) BindCascade(SelInt(ddlFloor), SelInt(ddlLine), 0, 0, 0, null);
        }

        #endregion

        #region Row grid

        protected void gvDetails_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int idx;
            if (!int.TryParse(e.CommandArgument as string, out idx) || idx < 0 || idx >= Items.Count) return;
            bool canEdit = CurStatus == "New" || CurStatus == "Draft" || CurStatus == "Rejected" || CurStatus == "Revised" || (CurStatus == "Approved" && R.CanRevise);
            if (!canEdit) { ShowMessage("This target is locked.", false); return; }

            if (e.CommandName == "DeleteRow")
            {
                Items.RemoveAt(idx);
                for (int i = 0; i < Items.Count; i++) Items[i].RowNo = i + 1;
                EditIdx = null;
                BindDetails();
            }
            else if (e.CommandName == "EditRow")
            {
                var it = Items[idx];
                EditIdx = idx;
                BindCascade(FormInt(ddlFloor), FormInt(ddlLine), it.BuyerId, it.StyleId, it.PoId, it.ColorCode);
                txtSMV.Text = it.SMV.ToString("0.##", CultureInfo.InvariantCulture);
                txtManpower.Text = it.Manpower.ToString();
                txtWorkHours.Text = it.WorkHours.ToString("0.##", CultureInfo.InvariantCulture);
                txtEfficiency.Text = it.Efficiency.ToString("0.##", CultureInfo.InvariantCulture);
                chkManual.Checked = it.IsManual;
                txtManualTarget.Text = it.DailyTarget.ToString();
                txtRemarks.Text = it.Remarks;
                for (int i = 0; i < 8; i++) HourBox(i + 1).Text = it.Hourly[i].ToString();
                ShowMessage("Row loaded. Change values and click Add to update the row.", true);
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            // only read the screen here; validation + calculation are done by dbo.usp_SewingTarget_CalcRow
            int buyer = FormInt(ddlBuyer), style = FormInt(ddlStyle), po = FormInt(ddlOrder), line = FormInt(ddlLine);
            string color = Form(ddlColor);

            int mp; int.TryParse(Form(txtManpower), out mp);
            decimal hrs, eff;
            decimal.TryParse(Form(txtWorkHours), NumberStyles.Any, CultureInfo.InvariantCulture, out hrs);
            decimal.TryParse(Form(txtEfficiency), NumberStyles.Any, CultureInfo.InvariantCulture, out eff);
            int manualQty = 0;
            if (chkManual.Checked && R.CanOverride && (!int.TryParse(Form(txtManualTarget), out manualQty) || manualQty < 0)) { ShowMessage("Enter a valid manual target.", false); return; }

            int[] h = new int[8]; bool[] work = new bool[8];
            for (int i = 0; i < 8; i++) { int v; int.TryParse(Form(HourBox(i + 1)), out v); h[i] = v; work[i] = true; }

            CalcResult r;
            try { r = CallCalc(line, buyer, style, po, color, mp, hrs, eff, chkManual.Checked, manualQty, h, work, false, false, true); }
            catch (Exception ex) { ShowMessage("Calculation failed. " + ex.Message, false); return; }
            if (!string.IsNullOrEmpty(r.Message)) { ShowMessage(r.Message, false); return; }

            int skip = EditIdx ?? -1;
            for (int i = 0; i < Items.Count; i++)
                if (i != skip && Items[i].StyleId == style && Items[i].PoId == po && Items[i].ColorCode == color)
                { ShowMessage("This Style/Order/Color is already added for the line.", false); return; }

            var item = new DetailItem
            {
                RowNo = skip >= 0 ? Items[skip].RowNo : Items.Count + 1,
                BuyerId = buyer,
                BuyerName = ddlBuyer.SelectedItem.Text,
                StyleId = style,
                StyleNo = ddlStyle.SelectedItem.Text,
                PoId = po,
                PONo = ddlOrder.SelectedItem.Text,
                ColorCode = color,
                SMV = r.SMV,
                Manpower = mp,
                WorkHours = hrs,
                Efficiency = eff,
                CalcTarget = r.CalcTarget,
                IsManual = r.IsManual,
                DailyTarget = r.DailyTarget,
                Remarks = Form(txtRemarks),
                Hourly = r.Hourly
            };
            if (skip >= 0) Items[skip] = item; else Items.Add(item);

            BindDetails();
            ClearEntry(false);
        }

        protected void btnClearRow_Click(object sender, EventArgs e) { ClearEntry(false); }

        #endregion

        #region Save / workflow

        private DataTable BuildDetailTable()
        {
            var t = new DataTable();
            t.Columns.Add("RowNo", typeof(int)); t.Columns.Add("BuyerId", typeof(int)); t.Columns.Add("StyleId", typeof(int)); t.Columns.Add("PoId", typeof(int));
            t.Columns.Add("ColorCode", typeof(string)); t.Columns.Add("Manpower", typeof(int)); t.Columns.Add("WorkingHours", typeof(decimal));
            t.Columns.Add("Efficiency", typeof(decimal)); t.Columns.Add("IsManual", typeof(bool)); t.Columns.Add("ManualTarget", typeof(int)); t.Columns.Add("Remarks", typeof(string));
            foreach (var i in Items) t.Rows.Add(i.RowNo, i.BuyerId, i.StyleId, i.PoId, i.ColorCode, i.Manpower, i.WorkHours, i.Efficiency, i.IsManual, i.DailyTarget, i.Remarks);
            return t;
        }

        private DataTable BuildHourlyTable()
        {
            var t = new DataTable();
            t.Columns.Add("RowNo", typeof(int)); t.Columns.Add("SlotNo", typeof(byte)); t.Columns.Add("SlotStart", typeof(TimeSpan));
            t.Columns.Add("SlotEnd", typeof(TimeSpan)); t.Columns.Add("TargetQty", typeof(int));
            foreach (var i in Items)
                for (int s = 0; s < 8; s++)
                    t.Rows.Add(i.RowNo, (byte)(s + 1), TimeSpan.FromHours(SlotStartHour[s]), TimeSpan.FromHours(SlotStartHour[s] + 1), i.Hourly[s]);
            return t;
        }

        /// <summary>Saves (or revises) the target. The procedure re-validates and re-calculates everything. Returns true on success.</summary>
        private bool DoSave(string reason, bool quiet)
        {
            DateTime date;
            if (!DateTime.TryParse(Form(txtTargetDate), out date)) { ShowMessage("Select a valid Target Date.", false); return false; }
            int floor = FormInt(ddlFloor), line = FormInt(ddlLine);
            if (floor == 0 || line == 0) { ShowMessage("Select Floor and Line.", false); return false; }
            if (Items.Count == 0) { ShowMessage("Add at least one style allocation.", false); return false; }

            try
            {
                var conn = new DatabaseConnectionMerchandising();
                using (var cs = new ConScope(conn.openConnection()))
                using (var cmd = new SqlCommand("dbo.usp_SewingTarget_Save", cs.Con) { CommandType = CommandType.StoredProcedure })
                {
                    cmd.Parameters.Add("@TargetId", SqlDbType.Int).Value = CurTargetId;
                    cmd.Parameters.Add("@TargetDate", SqlDbType.Date).Value = date.Date;
                    cmd.Parameters.Add("@FloorId", SqlDbType.Int).Value = floor;
                    cmd.Parameters.Add("@LineId", SqlDbType.Int).Value = line;
                    cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, 500).Value = DBNull.Value;   // master remarks not used; row remarks are saved per allocation
                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = UserId;
                    cmd.Parameters.Add("@AllowOverride", SqlDbType.Bit).Value = chkCapOverride.Checked;
                    cmd.Parameters.Add("@Reason", SqlDbType.NVarChar, 500).Value = (object)reason ?? DBNull.Value;
                    var pd = cmd.Parameters.Add("@Details", SqlDbType.Structured); pd.TypeName = "dbo.SewingTargetDetailType"; pd.Value = BuildDetailTable();
                    var ph = cmd.Parameters.Add("@Hourly", SqlDbType.Structured); ph.TypeName = "dbo.SewingHourlyType"; ph.Value = BuildHourlyTable();
                    var po = cmd.Parameters.Add("@NewTargetId", SqlDbType.Int); po.Direction = ParameterDirection.Output;
                    cmd.ExecuteNonQuery();
                    CurTargetId = Convert.ToInt32(po.Value);
                }
                LoadTarget(CurTargetId);
                LoadList();
                if (!quiet) ShowMessage("Target saved successfully.", true);
                return true;
            }
            catch (SqlException ex) { ShowMessage(ex.Message, false); return false; }
            catch (Exception ex) { ShowMessage("Save failed. " + ex.Message, false); return false; }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (CurStatus == "Approved") { ShowMessage("This target is approved. Use Revise with a reason.", false); return; }
            DoSave(null, false);
        }

        protected void btnRevise_Click(object sender, EventArgs e)
        {
            if (CurStatus != "Approved") { ShowMessage("Only approved targets are revised.", false); return; }
            DoSave(Form(txtRevisionReason), false);
        }

        private void SetStatus(string action)
        {
            try
            {
                Run("dbo.usp_SewingTarget_SetStatus", P("@TargetId", CurTargetId), P("@Action", action), P("@UserId", UserId), P("@Remarks", Form(txtRevisionReason)));
                LoadTarget(CurTargetId);
                LoadList();
                ShowMessage("Target " + action.ToLower() + (action == "Submit" ? "ted" : "d") + " successfully.", true);
            }
            catch (SqlException ex) { ShowMessage(ex.Message, false); }
            catch (Exception ex) { ShowMessage(action + " failed. " + ex.Message, false); }
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!DoSave(null, true)) return;          // always submit what is on screen
            SetStatus("Submit");
        }
        protected void btnApprove_Click(object sender, EventArgs e) { if (CurTargetId > 0) SetStatus("Approve"); }
        protected void btnReject_Click(object sender, EventArgs e) { if (CurTargetId > 0) SetStatus("Reject"); }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Items.Clear(); CurTargetId = 0; CurStatus = "New"; lblRevNo.Text = "Rev: 0";
            txtRemarks.Text = ""; txtRevisionReason.Text = "";
            ddlFloor.ClearSelection();
            BindCascade(0, 0, 0, 0, 0, null);
            ClearEntry();
            BindDetails();
            gvHistory.DataSource = null; gvHistory.DataBind();
        }

        protected void btnSearch_Click(object sender, EventArgs e) { LoadList(); }

        protected void gvList_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTarget(Convert.ToInt32(gvList.SelectedDataKey.Value));
        }

        #endregion

        private void ShowMessage(string message, bool ok)
        {
            string safe = (message ?? "").Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ");
            Page.ClientScript.RegisterStartupScript(GetType(), "msg_" + Guid.NewGuid().ToString("N"),
                "alert('" + (ok ? "Success: " : "Error: ") + safe + "');", true);
        }
    }
}