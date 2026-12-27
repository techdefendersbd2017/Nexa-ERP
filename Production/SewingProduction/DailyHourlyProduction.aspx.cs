using Nexa_ERP.Connection;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.Production.SewingProduction
{
    public partial class DailyHourlyProduction : Nexa_ERP.Security.SecurePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ApplyButtonPermissions(btnSave, null);
            ApplyButtonPermissions(btnSaveNew, null);
            if (!IsPostBack)
            {
                txtDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                ResetFrom(0);
                LoadData();
            }
        }

        DateTime Date { get { DateTime d; return DateTime.TryParse(txtDate.Text, out d) ? d : DateTime.Today; } }
        int Hour { get { int h; return int.TryParse(txtHour.Text, out h) && h > 0 ? h : 1; } }
        static int Id(DropDownList d) { int v; return int.TryParse(d.SelectedValue, out v) ? v : 0; }
        static SqlParameter P(string n, object v) { return new SqlParameter(n, v); }
        DropDownList[] Chain { get { return new[] { ddlFloor, ddlLine, ddlBuyer, ddlStyle, ddlPO, ddlColor, ddlSize }; } }

        static DataSet Run(string sp, params SqlParameter[] p)
        {
            using (SqlConnection con = new DatabaseConnectionMerchandising().openConnection())
            using (var cmd = new SqlCommand(sp, con) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddRange(p);
                var ds = new DataSet();
                new SqlDataAdapter(cmd).Fill(ds);
                return ds;
            }
        }

        // index থেকে নিচের সব dropdown নতুন করে load হবে (0 = Floor ... 6 = Size)
        void ResetFrom(int index)
        {
            string[] levels = { "Floor", "Line", "Buyer", "Style", "PO", "Color", "Size" };
            try
            {
                for (int i = index; i < 7; i++)
                {
                    DropDownList d = Chain[i];
                    d.Items.Clear();
                    if (i == 0 || Chain[i - 1].SelectedValue != "")
                    {
                        d.DataSource = Run("dbo.usp_HP_List", P("@Level", levels[i]), P("@Date", Date),
                            P("@FloorId", Id(ddlFloor)), P("@LineId", Id(ddlLine)), P("@BuyerId", Id(ddlBuyer)),
                            P("@StyleId", Id(ddlStyle)), P("@PoId", Id(ddlPO)), P("@Color", ddlColor.SelectedValue)).Tables[0];
                        d.DataTextField = "Name";
                        d.DataValueField = "Id";
                        d.DataBind();
                    }
                    d.Items.Insert(0, new ListItem("-- Select " + levels[i] + " --", ""));
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
        }

        void LoadData()
        {
            try
            {
                DataSet ds = Run("dbo.usp_HP_Load", P("@Date", Date), P("@LineId", Id(ddlLine)), P("@HourNo", Hour),
                    P("@BuyerId", Id(ddlBuyer)), P("@StyleId", Id(ddlStyle)), P("@PoId", Id(ddlPO)),
                    P("@Color", ddlColor.SelectedValue), P("@Size", ddlSize.SelectedValue));
                DataRow s = ds.Tables[0].Rows[0];
                int hours = Convert.ToInt32(s["TargetHours"]);
                litHours.Text = hours.ToString();
                litTarget.Text = s["DailyTarget"].ToString();
                litMP.Text = s["Manpower"].ToString();
                litOutput.Text = s["TodayOutput"].ToString();

                var saved = ds.Tables[1].Rows.Cast<DataRow>().Select(r => Convert.ToInt32(r["HourNo"])).ToList();
                rptHours.DataSource = Enumerable.Range(1, hours).Select(n => new
                {
                    No = n,
                    Css = "hr" + (saved.Contains(n) ? " done" : "") + (n == Hour ? " cur" : "")
                }).ToList();
                rptHours.DataBind();

                gv.DataSource = ds.Tables[2];
                gv.DataBind();

                DataRow old = ds.Tables[2].Rows.Cast<DataRow>().FirstOrDefault(r => r["IsContract"] != DBNull.Value);
                chkContract.Checked = old != null && Convert.ToBoolean(old["IsContract"]);
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
        }

        protected void Cascade_Changed(object sender, EventArgs e)
        {
            ResetFrom(Array.IndexOf(Chain, (DropDownList)sender) + 1);
            LoadData();
        }

        protected void Date_Changed(object sender, EventArgs e) { ResetFrom(0); LoadData(); }
        protected void Filter_Changed(object sender, EventArgs e) { LoadData(); }

        protected void rptHours_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            txtHour.Text = e.CommandArgument.ToString();
            LoadData();
        }

        bool Save()
        {
            if (Id(ddlLine) == 0) { ShowAlert("Select Floor and Line."); return false; }
            try
            {
                var rows = new DataTable();
                rows.Columns.Add("PoId", typeof(int));
                rows.Columns.Add("ColorCode", typeof(string));
                rows.Columns.Add("SizeName", typeof(string));
                rows.Columns.Add("OutputQty", typeof(int));
                rows.Columns.Add("HoldQty", typeof(int));
                rows.Columns.Add("RejectQty", typeof(int));
                rows.Columns.Add("Remarks", typeof(string));

                foreach (GridViewRow r in gv.Rows)
                {
                    int[] q = new int[3];
                    string[] ids = { "txtOut", "txtHold", "txtRej" };
                    for (int i = 0; i < 3; i++)
                    {
                        string v = ((TextBox)r.FindControl(ids[i])).Text.Trim();
                        if (v != "" && (!int.TryParse(v, out q[i]) || q[i] < 0)) { ShowAlert("Enter valid quantities."); return false; }
                    }
                    string note = ((TextBox)r.FindControl("txtRem")).Text.Trim();
                    var k = gv.DataKeys[r.RowIndex];
                    rows.Rows.Add(k["PoId"], k["ColorCode"], k["SizeName"], q[0], q[1], q[2], note != "" ? note : txtRemarks.Text.Trim());
                }
                if (rows.Rows.Count == 0) { ShowAlert("No rows to save."); return false; }

                bool isNew = !Run("dbo.usp_HP_Load", P("@Date", Date), P("@LineId", Id(ddlLine)), P("@HourNo", Hour))
                    .Tables[1].Rows.Cast<DataRow>().Any(x => Convert.ToInt32(x["HourNo"]) == Hour);
                if (!EnsureSave(isNew)) return false;

                Run("dbo.usp_HP_Save", P("@Date", Date), P("@LineId", Id(ddlLine)), P("@HourNo", Hour),
                    P("@Contract", chkContract.Checked), P("@UserId", Convert.ToInt32(Session["UserId"])),
                    new SqlParameter("@Rows", SqlDbType.Structured) { TypeName = "dbo.HPRowType", Value = rows });
                ShowAlert("Saved Successfully!");
                return true;
            }
            catch (SqlException ex) when (ex.Number >= 50000) { ShowAlert(ex.Message); return false; }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); return false; }
        }

        protected void btnSave_Click(object sender, EventArgs e) { if (Save()) LoadData(); }

        protected void btnSaveNew_Click(object sender, EventArgs e)
        {
            if (!Save()) return;
            int last;
            int.TryParse(litHours.Text, out last);
            if (Hour < last) txtHour.Text = (Hour + 1).ToString();
            txtRemarks.Text = "";
            LoadData();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            txtHour.Text = "1";
            txtRemarks.Text = "";
            ResetFrom(0);
            LoadData();
        }

        void ShowAlert(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                "alert('" + HttpUtility.JavaScriptStringEncode(message) + "');", true);
        }
    }
}