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
        // সমস্যা খোঁজার জন্য আসল SQL error দেখাবে। কাজ ঠিক হলে false করে দিন।
        const bool ShowSqlError = true;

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

            // আগে সব নিচের dropdown খালি করা, যাতে error হলেও পুরনো selection না থাকে
            for (int i = index; i < 7; i++)
            {
                Chain[i].Items.Clear();
                Chain[i].Items.Add(new ListItem("-- Select " + levels[i] + " --", ""));
            }

            // শুধু সেই level load হবে যার আগেরটা select করা আছে
            if (index >= 7 || (index > 0 && Chain[index - 1].SelectedValue == "")) return;

            try
            {
                DataSet ds = Run("dbo.usp_HP_List", P("@Level", levels[index]), P("@Date", Date),
                    P("@FloorId", Id(ddlFloor)), P("@LineId", Id(ddlLine)), P("@BuyerId", Id(ddlBuyer)),
                    P("@StyleId", Id(ddlStyle)), P("@PoId", Id(ddlPO)), P("@Color", ddlColor.SelectedValue));

                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    ShowAlert(index == 0
                        ? Date.ToString("dd-MMM-yyyy") + " তারিখে কোনো Approved Sewing Target নেই। Daily Sewing Target পেজে Save, Submit ও Approve করুন।"
                        : "No " + levels[index] + " data found for this selection.");
                    return;
                }

                foreach (DataRow r in ds.Tables[0].Rows)
                    Chain[index].Items.Add(new ListItem(Convert.ToString(r["Name"]), Convert.ToString(r["Id"])));
            }
            catch (Exception ex) { ShowError("usp_HP_List (" + levels[index] + ")", ex); }
        }

        void LoadData()
        {
            litHours.Text = litTarget.Text = litMP.Text = litOutput.Text = "0";
            chkContract.Checked = false;
            rptHours.DataSource = null;
            rptHours.DataBind();

            // Line select না করা পর্যন্ত data আনার কিছু নেই
            if (Id(ddlLine) == 0)
            {
                gv.DataSource = new DataTable();
                gv.DataBind();
                return;
            }

            try
            {
                DataSet ds = RunLoad();
                if (ds.Tables.Count < 3)
                    throw new Exception("usp_HP_Load must return 3 result sets, but returned " + ds.Tables.Count + ".");

                int hours = 0;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow s = ds.Tables[0].Rows[0];
                    hours = Num(s["TargetHours"]);
                    litHours.Text = hours.ToString();
                    litTarget.Text = Num(s["DailyTarget"]).ToString();
                    litMP.Text = Num(s["Manpower"]).ToString();
                    litOutput.Text = Num(s["TodayOutput"]).ToString();
                }

                var saved = SavedHours(ds);
                rptHours.DataSource = Enumerable.Range(1, Math.Max(hours, 0)).Select(n => new
                {
                    No = n,
                    Css = "hr" + (saved.Contains(n) ? " done" : "") + (n == Hour ? " cur" : "")
                }).ToList();
                rptHours.DataBind();

                gv.DataSource = ds.Tables[2];
                gv.DataBind();

                DataRow old = ds.Tables[2].Rows.Cast<DataRow>().FirstOrDefault(r => r["IsContract"] != DBNull.Value);
                chkContract.Checked = old != null && Convert.ToBoolean(old["IsContract"]);

                if (hours == 0) ShowAlert("No sewing target found for this Line and Date.");
                else if (ds.Tables[2].Rows.Count == 0) ShowAlert("Target আছে, কিন্তু এই Line, PO ও Color-এর কোনো Sewing Input পাওয়া যায়নি।");
            }
            catch (Exception ex) { ShowError("usp_HP_Load", ex); }
        }

        DataSet RunLoad()
        {
            return Run("dbo.usp_HP_Load", P("@Date", Date), P("@LineId", Id(ddlLine)), P("@HourNo", Hour),
                P("@BuyerId", Id(ddlBuyer)), P("@StyleId", Id(ddlStyle)), P("@PoId", Id(ddlPO)),
                P("@Color", ddlColor.SelectedValue), P("@Size", ddlSize.SelectedValue));
        }

        static int Num(object v) { return v == DBNull.Value ? 0 : Convert.ToInt32(v); }

        static int[] SavedHours(DataSet ds)
        {
            return ds.Tables[1].Rows.Cast<DataRow>().Select(r => Num(r["HourNo"])).ToArray();
        }

        void ShowError(string where, Exception ex)
        {
            string safe = Nexa_ERP.Security.ErrorHelper.Safe(ex);   // App_Data/error.log এ লেখা হয়
            ShowAlert(where + ": " + (ShowSqlError ? ex.Message : safe));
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

                bool isNew = !SavedHours(RunLoad()).Contains(Hour);
                if (!EnsureSave(isNew)) return false;

                Run("dbo.usp_HP_Save", P("@Date", Date), P("@LineId", Id(ddlLine)), P("@HourNo", Hour),
                    P("@Contract", chkContract.Checked), P("@UserId", Convert.ToInt32(Session["UserId"])),
                    new SqlParameter("@Rows", SqlDbType.Structured) { TypeName = "dbo.HPRowType", Value = rows });
                ShowAlert("Saved Successfully!");
                return true;
            }
            catch (SqlException ex) when (ex.Number >= 50000) { ShowAlert(ex.Message); return false; }
            catch (Exception ex) { ShowError("Save", ex); return false; }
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