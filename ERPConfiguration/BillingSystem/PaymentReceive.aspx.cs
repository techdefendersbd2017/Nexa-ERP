using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.ERPConfiguration.BillingSystem
{
    public partial class PaymentReceive : BillingPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ApplyButtonPermissions(btnSave, null);
            if (IsPostBack) return;
            BillingData.BindClients(ddlClient, false);
            txtDate.Text = BillingData.Today.ToString("yyyy-MM-dd");
            LoadGrid();
            if (Request.QueryString["saved"] == "1") Alert("পেমেন্ট সেভ হয়েছে।");
        }

        private void LoadGrid()
        {
            gvPayments.DataSource = BillingData.Table(@"
                SELECT TOP 100 p.Payment_ID, c.Client_Name, p.Payment_Date, p.Amount, p.Payment_Method, p.Reference_No
                FROM dbo.Payment_Receive p JOIN dbo.vw_Billing_Client c ON c.Client_ID=p.Client_ID
                WHERE p.Is_Cancelled=0 AND (@C=0 OR p.Client_ID=@C) ORDER BY p.Payment_ID DESC",
                BillingData.P("@C", Convert.ToInt32(ddlClient.SelectedValue)));
            gvPayments.DataBind();
        }

        protected void ddlClient_Changed(object sender, EventArgs e)
        {
            int clientId = Convert.ToInt32(ddlClient.SelectedValue);
            lblBalance.Text = clientId == 0 ? "" : "মোট বকেয়া: " + BillingData.Balance(clientId).ToString("N2");
            LoadGrid();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!EnsureAdd()) return;
            try
            {
                int clientId = Convert.ToInt32(ddlClient.SelectedValue);
                if (clientId == 0) throw new ApplicationException("Client সিলেক্ট করুন।");
                BillingData.Proc("dbo.sp_Billing_Payment_Save",
                    BillingData.P("@Client_ID", clientId),
                    BillingData.P("@Payment_Date", ReadDate(txtDate.Text, "তারিখ")),
                    BillingData.P("@Amount", ReadMoney(txtAmount.Text, "টাকার পরিমাণ")),
                    BillingData.P("@Payment_Method", ddlMethod.SelectedValue),
                    BillingData.P("@Reference_No", txtRef.Text.Trim()),
                    BillingData.P("@Remarks", txtRemarks.Text.Trim()),
                    BillingData.P("@Created_By", CurrentUserId));
                // Refresh (F5) করলে যেন একই পেমেন্ট দুইবার না হয়
                Response.Redirect("PaymentReceive.aspx?saved=1", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex) { Fail(ex); }
        }

        protected void gvPayments_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "CancelRow" || !EnsureDelete()) return;
            try
            {
                int id = (int)gvPayments.DataKeys[Convert.ToInt32(e.CommandArgument)].Value;
                BillingData.Execute("UPDATE dbo.Payment_Receive SET Is_Cancelled=1 WHERE Payment_ID=@P", BillingData.P("@P", id));
                LoadGrid();
                lblBalance.Text = "";
                Alert("পেমেন্ট বাতিল হয়েছে।");
            }
            catch (Exception ex) { Fail(ex); }
        }
    }
}
