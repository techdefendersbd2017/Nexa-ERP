using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.ERPConfiguration.BillingSystem
{
    public partial class ClientLedger : BillingPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            BillingData.BindClients(ddlClient, false);
            txtFrom.Text = new DateTime(BillingData.Today.Year, 1, 1).ToString("yyyy-MM-dd");
            txtTo.Text = BillingData.Today.ToString("yyyy-MM-dd");
        }

        protected void btnShow_Click(object sender, EventArgs e)
        {
            try
            {
                gvLedger.DataSource = BillingData.Table(@"
                    ;WITH L AS (
                        SELECT @F AS Entry_Date, 0 AS Sort_No, 0 AS Ref_ID, CAST(N'আগের ব্যালেন্স' AS NVARCHAR(300)) AS Particulars,
                               CAST(0 AS DECIMAL(18,2)) AS Debit, CAST(0 AS DECIMAL(18,2)) AS Credit,
                               CAST(ISNULL(SUM(Debit-Credit),0) AS DECIMAL(18,2)) AS Net
                        FROM dbo.vw_Billing_Ledger WHERE Client_ID=@C AND Entry_Date < @F
                        UNION ALL
                        SELECT Entry_Date, Sort_No, Ref_ID, Particulars, Debit, Credit, CAST(Debit-Credit AS DECIMAL(18,2))
                        FROM dbo.vw_Billing_Ledger WHERE Client_ID=@C AND Entry_Date BETWEEN @F AND @T
                    )
                    SELECT Entry_Date, Particulars, Debit, Credit,
                           SUM(Net) OVER (ORDER BY Entry_Date, Sort_No, Ref_ID ROWS UNBOUNDED PRECEDING) AS Balance
                    FROM L ORDER BY Entry_Date, Sort_No, Ref_ID",
                    BillingData.P("@C", Convert.ToInt32(ddlClient.SelectedValue)),
                    BillingData.P("@F", ReadDate(txtFrom.Text, "From")),
                    BillingData.P("@T", ReadDate(txtTo.Text, "To")));
                gvLedger.DataBind();
            }
            catch (Exception ex) { Fail(ex); }
        }
    }
}
