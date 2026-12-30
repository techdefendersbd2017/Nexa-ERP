using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.ERPConfiguration.BillingSystem
{
    public partial class BillingSettings : BillingPage
    {
        private static readonly string[] Keys = { "IssuerName", "IssuerPhone", "IssuerEmail", "IssuerAddress", "PaymentInfo", "PublicUrl", "DaysBefore", "PopupMessage", "OverdueMessage", "SmsText", "EmailText" };

        private TextBox Box(string key)
        {
            return (TextBox)form1.FindControl("txt" + key);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            ApplyButtonPermissions(btnSave, null);
            if (IsPostBack) return;
            var map = BillingData.Settings();
            foreach (string k in Keys) Box(k).Text = BillingData.Setting(map, k);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!EnsureEdit()) return;
            try
            {
                ReadInt(txtDaysBefore.Text, "কত দিন আগে");
                foreach (string k in Keys)
                {
                    string value = Box(k).Text.Trim();
                    if (value.Length > 1000) throw new ApplicationException("লেখা ১০০০ অক্ষরের বেশি হতে পারবে না।");
                    BillingData.Execute(@"UPDATE dbo.Billing_Setting SET Setting_Value=@V WHERE Setting_Key=@K;
                        IF @@ROWCOUNT=0 INSERT dbo.Billing_Setting(Setting_Key, Setting_Value) VALUES(@K,@V);",
                        BillingData.P("@K", k), BillingData.P("@V", value));
                }
                Alert("Save Successfully!");
            }
            catch (Exception ex) { Fail(ex); }
        }
    }
}
