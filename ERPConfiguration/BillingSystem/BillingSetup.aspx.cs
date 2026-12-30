using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.ERPConfiguration.BillingSystem
{
    public partial class BillingSetup : BillingPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ApplyButtonPermissions(btnSave, null);
            if (IsPostBack) return;
            Clear();
            LoadGrid();
        }

        private void LoadRefs()
        {
            bool branch = ddlType.SelectedValue == "B";
            ddlRef.DataSource = BillingData.Table(branch
                ? "SELECT Branch_ID AS ID, Branch_Name AS Name FROM dbo.Branch_Information WHERE Is_Active=1 ORDER BY Branch_Name"
                : "SELECT Group_ID AS ID, Group_Name AS Name FROM dbo.Group_Information WHERE Is_Active=1 ORDER BY Group_Name");
            ddlRef.DataTextField = "Name";
            ddlRef.DataValueField = "ID";
            ddlRef.DataBind();
            ddlRef.Items.Insert(0, new ListItem("-- Select --", "0"));
        }

        private void LoadGrid()
        {
            gvClients.DataSource = BillingData.Table(@"
                SELECT c.Client_ID, c.Client_Name, CASE c.Client_Type WHEN 'G' THEN 'Group' ELSE 'Branch' END AS Type_Name,
                       c.Send_Email, c.Send_Mobile, CASE c.Is_Active WHEN 1 THEN 'Active' ELSE 'Inactive' END AS Status,
                       ISNULL((SELECT SUM(Debit-Credit) FROM dbo.vw_Billing_Ledger l WHERE l.Client_ID=c.Client_ID),0) AS Balance
                FROM dbo.vw_Billing_Client c ORDER BY c.Client_Name");
            gvClients.DataBind();
        }

        private void Clear()
        {
            hfClientId.Value = "0";
            ddlType.Enabled = ddlRef.Enabled = true;
            ddlType.SelectedValue = "G";
            LoadRefs();
            txtEmail.Text = txtMobile.Text = txtCloseUntil.Text = "";
            txtOpening.Text = txtGrace.Text = "0";
            txtDueDays.Text = "7";
            txtOpeningDate.Text = BillingData.Today.ToString("yyyy-MM-dd");
            chkPopup.Checked = chkActive.Checked = true;
        }

        protected void ddlType_Changed(object sender, EventArgs e)
        {
            LoadRefs();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(hfClientId.Value);
            if (!EnsureSave(id == 0)) return;
            try
            {
                int refId = Convert.ToInt32(ddlRef.SelectedValue);
                if (id == 0 && refId == 0) throw new ApplicationException("Group / Branch সিলেক্ট করুন।");

                BillingData.Proc("dbo.sp_Billing_Client_Save",
                    BillingData.P("@Client_ID", id),
                    BillingData.P("@Client_Type", ddlType.SelectedValue),
                    BillingData.P("@Ref_ID", refId),
                    BillingData.P("@Billing_Email", txtEmail.Text.Trim()),
                    BillingData.P("@Billing_Mobile", txtMobile.Text.Trim()),
                    BillingData.P("@Opening_Balance", ReadMoney(txtOpening.Text, "শুরুর বকেয়া")),
                    BillingData.P("@Opening_Date", ReadDate(txtOpeningDate.Text, "শুরুর বকেয়ার তারিখ")),
                    BillingData.P("@Due_Days", ReadInt(txtDueDays.Text, "পরিশোধের সময়")),
                    BillingData.P("@Grace_Days", ReadInt(txtGrace.Text, "Grace দিন")),
                    BillingData.P("@Popup_Enabled", chkPopup.Checked),
                    BillingData.P("@Close_Allowed_Until", txtCloseUntil.Text == "" ? null : (object)ReadDate(txtCloseUntil.Text, "ছাড়ের তারিখ")),
                    BillingData.P("@Is_Active", chkActive.Checked));
                Clear();
                LoadGrid();
                Alert("Save Successfully!");
            }
            catch (Exception ex) { Fail(ex); }
        }

        protected void gvClients_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Pick") return;
            int id = (int)gvClients.DataKeys[Convert.ToInt32(e.CommandArgument)].Value;
            DataTable dt = BillingData.Table("SELECT * FROM dbo.Billing_Client WHERE Client_ID=@C", BillingData.P("@C", id));
            if (dt.Rows.Count == 0) return;
            DataRow r = dt.Rows[0];

            hfClientId.Value = id.ToString();
            ddlType.SelectedValue = Convert.ToString(r["Client_Type"]);
            LoadRefs();
            string refId = Convert.ToString(r[ddlType.SelectedValue == "B" ? "Branch_ID" : "Group_ID"]);
            if (ddlRef.Items.FindByValue(refId) != null) ddlRef.SelectedValue = refId;
            ddlType.Enabled = ddlRef.Enabled = false;

            txtEmail.Text = Convert.ToString(r["Billing_Email"]);
            txtMobile.Text = Convert.ToString(r["Billing_Mobile"]);
            txtOpening.Text = Convert.ToString(r["Opening_Balance"]);
            txtOpeningDate.Text = Convert.ToDateTime(r["Opening_Date"]).ToString("yyyy-MM-dd");
            txtDueDays.Text = Convert.ToString(r["Due_Days"]);
            txtGrace.Text = Convert.ToString(r["Grace_Days"]);
            txtCloseUntil.Text = r["Close_Allowed_Until"] == DBNull.Value ? "" : Convert.ToDateTime(r["Close_Allowed_Until"]).ToString("yyyy-MM-dd");
            chkPopup.Checked = Convert.ToBoolean(r["Popup_Enabled"]);
            chkActive.Checked = Convert.ToBoolean(r["Is_Active"]);
        }
    }
}
