using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.ERPConfiguration.BillingSystem
{
    public partial class BillList : BillingPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            BillingData.BindClients(ddlClient, false);
            txtFrom.Text = BillingData.Today.AddMonths(-3).ToString("yyyy-MM-dd");
            txtTo.Text = BillingData.Today.ToString("yyyy-MM-dd");
            LoadGrid();
        }

        private void LoadGrid()
        {
            try
            {
                gvBills.DataSource = BillingData.Table(@"
                    SELECT b.Bill_ID, b.Bill_No, c.Client_Name, b.Bill_Period, b.Bill_Date, b.Due_Date, b.Current_Amount,
                           b.Previous_Due + b.Current_Amount AS Total, b.Download_Token, b.Is_Cancelled,
                           CASE b.Is_Cancelled WHEN 1 THEN 'Cancelled' ELSE 'Active' END AS Status,
                           STUFF((SELECT ', ' + l.Channel + CASE l.Is_Sent WHEN 1 THEN ' OK' ELSE ' Failed' END
                                  FROM dbo.Billing_Send_Log l
                                  WHERE l.Log_ID IN (SELECT MAX(Log_ID) FROM dbo.Billing_Send_Log WHERE Bill_ID=b.Bill_ID GROUP BY Channel)
                                  FOR XML PATH('')), 1, 2, '') AS Send_Status
                    FROM dbo.Bill_Master b JOIN dbo.vw_Billing_Client c ON c.Client_ID=b.Client_ID
                    WHERE (@C=0 OR b.Client_ID=@C) AND b.Bill_Date BETWEEN @F AND @T
                    ORDER BY b.Bill_ID DESC",
                    BillingData.P("@C", Convert.ToInt32(ddlClient.SelectedValue)),
                    BillingData.P("@F", ReadDate(txtFrom.Text, "From")),
                    BillingData.P("@T", ReadDate(txtTo.Text, "To")));
                gvBills.DataBind();
            }
            catch (Exception ex) { Fail(ex); }
        }

        protected void btnShow_Click(object sender, EventArgs e)
        {
            LoadGrid();
        }

        protected void gvBills_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Email" && e.CommandName != "Sms" && e.CommandName != "CancelRow") return;
            int billId = (int)gvBills.DataKeys[Convert.ToInt32(e.CommandArgument)].Value;
            try
            {
                if (e.CommandName == "CancelRow")
                {
                    if (!EnsureDelete()) return;
                    // বিল মোছা হয় না, শুধু বাতিল চিহ্নিত হয়
                    BillingData.Execute("UPDATE dbo.Bill_Master SET Is_Cancelled=1 WHERE Bill_ID=@B", BillingData.P("@B", billId));
                    Alert("বিল বাতিল হয়েছে।");
                }
                else
                {
                    if (!EnsureAddOrEdit()) return;
                    Alert(BillingNotify.Send(billId, e.CommandName == "Email", e.CommandName == "Sms"));
                }
                LoadGrid();
            }
            catch (Exception ex) { Fail(ex); }
        }
    }
}
