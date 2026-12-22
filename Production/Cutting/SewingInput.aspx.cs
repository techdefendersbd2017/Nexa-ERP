using Nexa_ERP.Connection;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace Nexa_ERP.Production.Cutting
{
    public partial class SewingInput : Page
    {
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();

        int Id { get { return int.Parse(hfId.Value); } }
        int UserId { get { return Convert.ToInt32(Session["UserId"] ?? 0); } }
        static SqlParameter P(string n, object v) { return new SqlParameter(n, v ?? DBNull.Value); }
        static object Nz(string s) { return string.IsNullOrWhiteSpace(s) ? null : s.Trim(); }
        static int Val(DropDownList d) { int v; int.TryParse(d.SelectedValue, out v); return v; }

        DataSet Proc(string name, params SqlParameter[] ps)
        {
            SqlConnection con = conn.openConnection();
            try
            {
                using (var cmd = new SqlCommand(name, con) { CommandType = CommandType.StoredProcedure })
                {
                    cmd.Parameters.AddRange(ps);
                    var ds = new DataSet();
                    new SqlDataAdapter(cmd).Fill(ds);
                    return ds;
                }
            }
            finally { con.Close(); }
        }

        void Msg(string m, string then = "")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                "setTimeout(function(){alert('" + HttpUtility.JavaScriptStringEncode(m) + "');" + then + "},100);", true);
        }

        static void Fill(DropDownList d, object data, string text, string value)
        {
            d.ClearSelection();
            d.DataSource = data; d.DataTextField = text; d.DataValueField = value; d.DataBind();
            d.Items.Insert(0, new ListItem("-- Select --", ""));
        }

        static void Pick(DropDownList d, object v)
        {
            d.ClearSelection();
            var li = d.Items.FindByValue(Convert.ToString(v));
            if (li != null) li.Selected = true;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            ResetForm();
            LoadList();
        }

        void ResetForm()
        {
            var ds = Proc("dbo.usp_SewingInput_Lists");
            Fill(ddlFloor, ds.Tables[0], "FloorName", "FloorId");
            LoadLines();
            hfId.Value = "0";
            ddlBuyer.Items.Clear(); ddlStyle.Items.Clear(); ddlPO.Items.Clear(); ddlColor.Items.Clear();
            LoadFilters(1);
            LockSource(false);
            txtInputNo.Text = txtReceived.Text = txtRemarks.Text = "";
            txtDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            ddlShift.SelectedIndex = 0;
            chkSizeSet.Checked = false;
            Calc(null);
        }

        void LockSource(bool locked)
        {
            ddlBuyer.Enabled = ddlStyle.Enabled = ddlPO.Enabled = ddlColor.Enabled = !locked;
        }

        // level: 1 = Buyer থেকে, 2 = Style থেকে, 3 = PO থেকে, 4 = শুধু Color reload
        void LoadFilters(int level)
        {
            if (level <= 3) ddlPO.ClearSelection();
            if (level <= 2) ddlStyle.ClearSelection();
            var ds = Proc("dbo.usp_SewingInput_Filter",
                P("@BuyerId", Val(ddlBuyer)), P("@StyleId", Val(ddlStyle)), P("@POId", Val(ddlPO)));
            if (level <= 1) Fill(ddlBuyer, ds.Tables[0], "Name", "Id");
            if (level <= 2) Fill(ddlStyle, ds.Tables[1], "Name", "Id");
            if (level <= 3) Fill(ddlPO, ds.Tables[2], "Name", "Id");
            Fill(ddlColor, ds.Tables[3], "Name", "Id");
        }

        void LoadLines()
        {
            var view = Proc("dbo.usp_SewingInput_Lists").Tables[1].DefaultView;
            view.RowFilter = "FloorId = " + Val(ddlFloor);
            Fill(ddlLine, view, "LineName", "LineId");
        }

        // grid এর typed value গুলো procedure এ পাঠানোর জন্য; কোনো হিসাব এখানে হয় না
        string RowsXml()
        {
            return new XElement("rows", gv.Rows.Cast<GridViewRow>().Select(r => new XElement("r",
                new XAttribute("c", gv.DataKeys[r.RowIndex]["ColorCode"]),
                new XAttribute("s", gv.DataKeys[r.RowIndex]["SizeCode"]),
                new XAttribute("q", ((TextBox)r.FindControl("txtQty")).Text)))).ToString();
        }

        void Calc(string xml)
        {
            var ds = Proc("dbo.usp_SewingInput_Calc", P("@POId", Val(ddlPO)), P("@ColorCode", Nz(ddlColor.SelectedValue)),
                P("@InputId", Id), P("@RowsXml", xml));
            gv.DataSource = ds.Tables[0]; gv.DataBind();
            DataRow h = ds.Tables[1].Rows.Count > 0 ? ds.Tables[1].Rows[0] : null;
            Func<string, string> v = c => h == null ? "" : Convert.ToString(h[c]);
            txtCutNo.Text = v("CuttingNo"); txtCutFloor.Text = v("FloorName");
            txtShip.Text = h == null || h["DeliveryDate"] == DBNull.Value ? "" : Convert.ToDateTime(h["DeliveryDate"]).ToString("dd-MMM-yyyy");
            lblCut.Text = v("TotalCut"); lblPrev.Text = v("TotalPrev");
            lblInput.Text = v("TotalInput"); lblBalance.Text = v("TotalBalance");
        }

        void LoadList()
        {
            gvSaved.DataSource = Proc("dbo.usp_SewingInput_List", P("@From", Nz(txtFrom.Text)), P("@To", Nz(txtTo.Text)), P("@Search", Nz(txtSearch.Text))).Tables[0];
            gvSaved.DataBind();
        }

        protected void ddlBuyer_Changed(object sender, EventArgs e) { LoadFilters(2); Calc(null); }
        protected void ddlStyle_Changed(object sender, EventArgs e) { LoadFilters(3); Calc(null); }
        protected void ddlPO_Changed(object sender, EventArgs e) { LoadFilters(4); Calc(null); }
        protected void ddlColor_Changed(object sender, EventArgs e) { Calc(null); }
        protected void ddlFloor_Changed(object sender, EventArgs e) { LoadLines(); }
        protected void Qty_Changed(object sender, EventArgs e) { Calc(RowsXml()); }
        protected void btnSearch_Click(object sender, EventArgs e) { LoadList(); }
        protected void btnClear_Click(object sender, EventArgs e) { ResetForm(); }
        protected void btnSave_Click(object sender, EventArgs e) { Save(false); }
        protected void btnPrint_Click(object sender, EventArgs e) { Save(true); }

        void Save(bool print)
        {
            try
            {
                int po = Val(ddlPO), floor = Val(ddlFloor), line = Val(ddlLine);
                DateTime date;
                if (po == 0 || ddlColor.SelectedValue == "" || floor == 0 || line == 0 || !DateTime.TryParse(txtDate.Text, out date))
                { Msg("Buyer, Style, PO, Color, Date, Sewing Floor ও Line দিন।"); return; }

                var newId = new SqlParameter("@NewId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                var msg = new SqlParameter("@Msg", SqlDbType.NVarChar, 300) { Direction = ParameterDirection.Output };
                string xml = RowsXml();
                Proc("dbo.usp_SewingInput_Save", P("@InputId", Id), P("@POId", po), P("@ColorCode", ddlColor.SelectedValue),
                    P("@InputDate", date), P("@Shift", ddlShift.SelectedValue), P("@FloorId", floor), P("@LineId", line),
                    P("@ReceivedBy", txtReceived.Text.Trim()), P("@Remarks", txtRemarks.Text.Trim()),
                    P("@IsSizeSet", chkSizeSet.Checked), P("@UserId", UserId), P("@RowsXml", xml), newId, msg);

                if (Convert.ToString(msg.Value) != "OK") { Calc(xml); Msg(Convert.ToString(msg.Value)); return; }
                LoadEntry((int)newId.Value);
                LoadList();
                Msg("Saved: " + txtInputNo.Text, print ? "window.print();" : "");
            }
            catch (Exception ex) { Msg("Save করা যায়নি: " + ex.Message); }
        }

        bool LoadEntry(int id)
        {
            var t = Proc("dbo.usp_SewingInput_Get", P("@InputId", id)).Tables[0];
            if (t.Rows.Count == 0) return false;
            DataRow m = t.Rows[0];
            hfId.Value = id.ToString();
            LoadFilters(1); Pick(ddlBuyer, m["BuyerId"]);
            LoadFilters(2); Pick(ddlStyle, m["StyleId"]);
            LoadFilters(3); Pick(ddlPO, m["POID"]);
            LoadFilters(4); Pick(ddlColor, m["ColorCode"]);
            LockSource(true);
            Pick(ddlFloor, m["FloorId"]); LoadLines(); Pick(ddlLine, m["LineId"]);
            Pick(ddlShift, m["Shift"]);
            txtInputNo.Text = Convert.ToString(m["InputNo"]);
            txtDate.Text = Convert.ToDateTime(m["InputDate"]).ToString("yyyy-MM-dd");
            txtReceived.Text = Convert.ToString(m["ReceivedBy"]);
            txtRemarks.Text = Convert.ToString(m["Remarks"]);
            chkSizeSet.Checked = (bool)m["IsSizeSet"];
            Calc(null);
            return true;
        }

        protected void gvSaved_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Pick") return;
            if (!LoadEntry((int)gvSaved.DataKeys[Convert.ToInt32(e.CommandArgument)].Value))
            {
                LoadList();
                Msg("Entry টি পাওয়া যায়নি।");
                return;
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "page", "setPage('Form');", true);
            if (Val(ddlPO) == 0 || ddlColor.SelectedValue == "")
                Msg("এই Entry-র Cutting আর Active নেই, তাই তথ্য পুরোপুরি দেখানো যাচ্ছে না।");
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Id == 0) { Msg("আগে তালিকা থেকে একটি Entry Select করুন।"); return; }
            try
            {
                Proc("dbo.usp_SewingInput_Delete", P("@InputId", Id), P("@UserId", UserId));
                ResetForm(); LoadList();
                Msg("Entry মুছে ফেলা হয়েছে।");
            }
            catch (Exception ex) { Msg("Delete করা যায়নি: " + ex.Message); }
        }
    }
}
