using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Nexa_ERP.Connection;

namespace Nexa_ERP.SchoolManagementSystem.SmsManagement
{
    public partial class SmsBalance : Nexa_ERP.Security.SecurePage
    {
        private readonly Database_SchoolConnection db = new Database_SchoolConnection();

        private DataTable Query(string sql, params SqlParameter[] p)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = db.openConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                da.SelectCommand.Parameters.AddRange(p);
                da.Fill(dt);
            }
            return dt;
        }

        private DataTable Summary()
        {
            return Query(@"SELECT s.School_Code, s.School_Name, q.Allocated, u.Used, u.Held, q.Allocated-u.Used-u.Held AS Remaining
                FROM TB_SchoolInformation s
                CROSS APPLY (SELECT ISNULL(SUM(Sms_Qty),0) AS Allocated FROM TB_SmsQuota WHERE School_Code=s.School_Code) q
                CROSS APPLY (SELECT ISNULL(SUM(CASE WHEN Status='Sent' THEN Sms_Parts ELSE 0 END),0) AS Used, ISNULL(SUM(CASE WHEN Status='Pending' THEN Sms_Parts ELSE 0 END),0) AS Held FROM TB_SmsHistory WHERE School_Code=s.School_Code) u
                WHERE s.Is_Active=1 ORDER BY s.School_Name");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            pnlMsg.Visible = false;
            if (IsPostBack) return;
            ddlSchool.Items.Add(new ListItem("-- Select school --", "0"));
            foreach (DataRow r in Summary().Rows)
                ddlSchool.Items.Add(new ListItem(r["School_Name"].ToString(), r["School_Code"].ToString()));
            LoadGrid();
        }

        private void LoadGrid()
        {
            gv.DataSource = Summary();
            gv.DataBind();
            gvPending.DataSource = Query("SELECT Sms_ID,Created_Date,Mobile_No,Sms_Parts FROM TB_SmsHistory WHERE Status='Pending' ORDER BY Sms_ID");
            gvPending.DataBind();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!EnsureAddOrEdit()) return;
            int school = int.Parse(ddlSchool.SelectedValue), qty;
            if (school == 0 || !int.TryParse(txtQty.Text, out qty) || qty == 0)
            {
                ShowMessage("Select a school and enter a quantity.", false);
                return;
            }
            DataRow[] row = Summary().Select("School_Code=" + school);
            if (row.Length == 0 || Convert.ToInt32(row[0]["Remaining"]) + (long)qty < 0)
            {
                ShowMessage("You cannot reduce more than the remaining balance.", false);
                return;
            }
            Query("INSERT TB_SmsQuota(School_Code,Sms_Qty,Note) VALUES(@s,@q,@n)",
                new SqlParameter("@s", school), new SqlParameter("@q", qty), new SqlParameter("@n", txtNote.Text.Trim()));
            txtQty.Text = txtNote.Text = "";
            LoadGrid();
            ShowMessage("Balance updated.", true);
        }

        protected void gvPending_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "MarkSent" && e.CommandName != "MarkFailed") return;
            if (!EnsureAddOrEdit()) return;
            int id = (int)gvPending.DataKeys[Convert.ToInt32(e.CommandArgument)].Value;
            // ekhono pathano cholche emon record jate na bodlay, tai 2 minute opekkha
            Query("UPDATE TB_SmsHistory SET Status=@st,Updated_Date=GETDATE() WHERE Sms_ID=@id AND Status='Pending' AND Created_Date<DATEADD(MINUTE,-2,GETDATE())",
                new SqlParameter("@st", e.CommandName == "MarkSent" ? "Sent" : "Failed"), new SqlParameter("@id", id));
            LoadGrid();
            ShowMessage("Updated. A record newer than 2 minutes stays pending.", true);
        }

        private void ShowMessage(string msg, bool success)
        {
            litMsg.Text = msg;
            pnlMsg.CssClass = success ? "alert alert-success py-2" : "alert alert-danger py-2";
            pnlMsg.Visible = true;
        }
    }
}
