using Nexa_ERP.Connection;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace Nexa_ERP.Production.SewingProduction
{
    public partial class SewingLineToLineTransfer : Page
    {
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();

        int UserId { get { return Convert.ToInt32(Session["UserId"] ?? 0); } }
        static SqlParameter P(string n, object v) { return new SqlParameter(n, v ?? DBNull.Value); }
        static int Val(DropDownList d) { int v; int.TryParse(d.SelectedValue, out v); return v; }
        object Date { get { DateTime d; return DateTime.TryParse(txtDate.Text, out d) ? (object)d : null; } }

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

        void Msg(string m)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "msg",
                "setTimeout(function(){alert('" + HttpUtility.JavaScriptStringEncode(m) + "');},100);", true);
        }

        void Fill(DropDownList d, string level)
        {
            d.ClearSelection();
            d.DataSource = Proc("dbo.usp_SLT_List", P("@Level", level), P("@Date", Date),
                P("@FromLineId", Val(ddlFrom)), P("@PoId", Val(ddlPO)),
                P("@Color", ddlColor.SelectedValue), P("@ToFloorId", Val(ddlFloor))).Tables[0];
            d.DataTextField = "Name"; d.DataValueField = "Id"; d.DataBind();
            d.Items.Insert(0, new ListItem("-- Select --", ""));
        }

        // Source বদলালে Destination আবার load হয়
        void LoadDestination()
        {
            ddlTo.Items.Clear();
            Fill(ddlFloor, "ToFloor");
            Fill(ddlTo, "ToLine");
            lblNoTarget.Visible = ddlColor.SelectedValue != "" && ddlFloor.Items.Count == 1;
        }

        string RowsXml()
        {
            return new XElement("rows", gv.Rows.Cast<GridViewRow>().Select(r => new XElement("r",
                new XAttribute("s", gv.DataKeys[r.RowIndex].Value),
                new XAttribute("q", ((TextBox)r.FindControl("txtQty")).Text)))).ToString();
        }

        void Calc(string xml, bool all = false)
        {
            var ds = Proc("dbo.usp_SLT_Calc", P("@Date", Date), P("@FromLineId", Val(ddlFrom)), P("@ToLineId", Val(ddlTo)),
                P("@PoId", Val(ddlPO)), P("@Color", ddlColor.SelectedValue), P("@All", all), P("@RowsXml", xml));
            gv.DataSource = ds.Tables[0]; gv.DataBind();
            foreach (GridViewRow r in gv.Rows)
                if ((bool)ds.Tables[0].Rows[r.RowIndex]["IsOver"])
                    ((TextBox)r.FindControl("txtQty")).Style["background"] = "#fecaca";
            DataRow t = ds.Tables[1].Rows[0];
            lblBalance.Text = t["Balance"].ToString(); lblQty.Text = t["Qty"].ToString();
            lblAfter.Text = t["AfterQty"].ToString(); txtTarget.Text = t["ToTarget"].ToString();
            lblOver.Visible = Convert.ToInt32(t["OverCount"]) > 0;
            btnSave.Enabled = !lblOver.Visible;
            btnSave.Style["opacity"] = btnSave.Enabled ? "1" : "0.5";
        }

        void LoadHistory()
        {
            gvHistory.DataSource = Proc("dbo.usp_SLT_History").Tables[0];
            gvHistory.DataBind();
        }

        void ResetForm()
        {
            txtDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtReason.Text = "";
            ddlPO.Items.Clear(); ddlColor.Items.Clear(); ddlFloor.Items.Clear(); ddlFrom.ClearSelection();
            Fill(ddlFrom, "From");
            From_Changed(null, null);
            LoadHistory();
        }

        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) ResetForm(); }

        protected void From_Changed(object sender, EventArgs e)
        {
            ddlColor.Items.Clear();
            Fill(ddlPO, "PO"); Fill(ddlColor, "Color");
            LoadDestination(); Calc(null);
        }

        protected void PO_Changed(object sender, EventArgs e) { Fill(ddlColor, "Color"); LoadDestination(); Calc(null); }
        protected void Color_Changed(object sender, EventArgs e) { LoadDestination(); Calc(null); }
        protected void Date_Changed(object sender, EventArgs e) { LoadDestination(); Calc(RowsXml()); }
        protected void Floor_Changed(object sender, EventArgs e) { Fill(ddlTo, "ToLine"); Calc(RowsXml()); }
        protected void To_Changed(object sender, EventArgs e) { Calc(RowsXml()); }
        protected void Qty_Changed(object sender, EventArgs e) { Calc(RowsXml()); }
        protected void All_Click(object sender, EventArgs e) { Calc(null, true); }
        protected void Clear_Click(object sender, EventArgs e) { ResetForm(); }

        protected void Save_Click(object sender, EventArgs e)
        {
            if (Date == null || Val(ddlFrom) == 0 || Val(ddlPO) == 0 || ddlColor.SelectedValue == "" || Val(ddlTo) == 0 || txtReason.Text.Trim() == "")
            { Msg("Date, From Line, PO, Color, To Line ও Reason দিন।"); return; }
            try
            {
                var ds = Proc("dbo.usp_SLT_Save", P("@Date", Date), P("@FromLineId", Val(ddlFrom)), P("@ToLineId", Val(ddlTo)),
                    P("@PoId", Val(ddlPO)), P("@Color", ddlColor.SelectedValue), P("@Reason", txtReason.Text.Trim()),
                    P("@UserId", UserId), P("@RowsXml", RowsXml()));
                ResetForm();
                Msg("Transfer হয়েছে: " + ds.Tables[0].Rows[0][0]);
            }
            catch (SqlException ex) { Msg(ex.Message); }
        }

        protected void History_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "CancelTransfer") return;
            try
            {
                Proc("dbo.usp_SLT_Cancel", P("@TransferId", Convert.ToInt32(e.CommandArgument)), P("@UserId", UserId));
                ResetForm();
                Msg("Transfer Cancel হয়েছে।");
            }
            catch (SqlException ex) { Msg(ex.Message); }
        }
    }
}