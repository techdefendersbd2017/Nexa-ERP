using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using Nexa_ERP.Security;

namespace Nexa_ERP.ERPConfiguration.BillingSystem
{
    /// <summary>সাধারণ user পেমেন্টের তথ্য জমা দেয়; Developer যাচাই করে।</summary>
    public partial class PaymentSubmit : Page
    {
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            if (Session["User_ID"] == null)
            {
                Response.Redirect("~/Default.aspx", true);
                return;
            }
            ViewStateUserKey = Session.SessionID;
        }

        /// <summary>লগইন করা Branch-এর Client। বকেয়া না থাকলে 0।</summary>
        private int ClientId
        {
            get { return (int)(ViewState["ClientId"] ?? 0); }
            set { ViewState["ClientId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            txtDate.Text = BillingData.Today.ToString("yyyy-MM-dd");
            litPayInfo.Text = BillingData.Setting(BillingData.Settings(), "PaymentInfo");
            FindClient();
            pnlForm.Visible = ClientId > 0;
            if (ClientId == 0) { lblClient.Text = "আপনার কোনো বকেয়া বিল পাওয়া যায়নি।"; return; }
            lblClient.Text = "মোট বকেয়া: " + BillingData.Balance(ClientId).ToString("N2");
            LoadGrid();
            if (Request.QueryString["saved"] == "1") Message("জমা হয়েছে। যাচাইয়ের পর হিসাবে যোগ হবে।");
        }

        private void FindClient()
        {
            int branchId = BranchContext.VerifiedBranchId();
            if (branchId == 0) return;
            DataTable dt = BillingData.Table("EXEC dbo.sp_Billing_Popup @Branch_ID, @Today",
                BillingData.P("@Branch_ID", branchId), BillingData.P("@Today", BillingData.Today));
            if (dt.Rows.Count == 0) return;

            if (dt.Columns.Contains("Client_ID"))
            {
                ClientId = Convert.ToInt32(dt.Rows[0]["Client_ID"]);
                return;
            }
            DataTable c = BillingData.Table("SELECT Client_ID FROM dbo.vw_Billing_Client WHERE Client_Name=@N",
                BillingData.P("@N", Convert.ToString(dt.Rows[0]["Client_Name"])));
            if (c.Rows.Count == 1) ClientId = Convert.ToInt32(c.Rows[0][0]);
        }

        private void LoadGrid()
        {
            gvMine.DataSource = BillingData.Table(@"
                SELECT TOP 50 Payment_Date, Amount, Payment_Method, Reference_No, Verify_Note,
                       CASE Status WHEN 0 THEN 'Pending' WHEN 1 THEN 'Approved' ELSE 'Rejected' END AS Status_Name
                FROM dbo.Billing_Payment_Request WHERE Client_ID=@C ORDER BY Request_ID DESC",
                BillingData.P("@C", ClientId));
            gvMine.DataBind();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (ClientId == 0) return;
            DateTime date;
            decimal amount;
            string method = ddlMethod.SelectedValue, trx = txtRef.Text.Trim().ToUpperInvariant();
            if (!DateTime.TryParseExact(txtDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date)
                || date > BillingData.Today) { Message("সঠিক তারিখ দিন।"); return; }
            if (!decimal.TryParse(txtAmount.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out amount)
                || amount <= 0 || amount > 100000000) { Message("সঠিক টাকার পরিমাণ দিন।"); return; }
            if (method != "Cash" && trx == "") { Message("TrxID / Reference দিন।"); return; }

            try
            {
                BillingData.Execute(@"INSERT dbo.Billing_Payment_Request
                        (Client_ID, Payment_Date, Amount, Payment_Method, Reference_No, Remarks, Created_By)
                    VALUES(@C,@D,@A,@M,@R,@N,@U)",
                    BillingData.P("@C", ClientId), BillingData.P("@D", date), BillingData.P("@A", amount),
                    BillingData.P("@M", method), BillingData.P("@R", trx),
                    BillingData.P("@N", txtRemarks.Text.Trim()),
                    BillingData.P("@U", Convert.ToInt32(Session["User_ID"])));
                Response.Redirect("PaymentSubmit.aspx?saved=1", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627) Message("এই TrxID আগেই জমা দেওয়া হয়েছে।");
                else Message(ErrorHelper.Safe(ex));
            }
        }

        private void Message(string text)
        {
            ClientScript.RegisterStartupScript(GetType(), "msg",
                "alert(" + System.Web.HttpUtility.JavaScriptStringEncode(text, true) + ");", true);
        }
    }
}
