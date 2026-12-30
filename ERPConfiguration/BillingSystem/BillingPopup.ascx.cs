using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web.UI;
using Nexa_ERP.Security;

namespace Nexa_ERP.ERPConfiguration.BillingSystem
{
    /// <summary>লগইনের পর ড্যাশবোর্ডে বিলের পপআপ। শেষ তারিখ পার হলে বন্ধ করা যায় না।</summary>
    public partial class BillingPopup : UserControl
    {
        protected bool IsLocked;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["User_ID"] == null || BranchMenuGuard.IsDeveloper(Session["User_ID"])) return;
                int branchId = BranchContext.VerifiedBranchId();
                if (branchId == 0) return;

                DataTable dt = BillingData.Table("EXEC dbo.sp_Billing_Popup @Branch_ID, @Today",
                    BillingData.P("@Branch_ID", branchId), BillingData.P("@Today", BillingData.Today));
                if (dt.Rows.Count == 0) return;

                DataRow r = dt.Rows[0];
                Dictionary<string, string> s = BillingData.Settings();
                IsLocked = Convert.ToBoolean(r["Is_Locked"]);
                litMessage.Text = BillingData.Setting(s, IsLocked ? "OverdueMessage" : "PopupMessage");
                litClient.Text = Convert.ToString(r["Client_Name"]);
                litAmount.Text = Convert.ToDecimal(r["Balance"]).ToString("#,##0.00", CultureInfo.InvariantCulture);
                litDue.Text = Convert.ToDateTime(r["Due_Date"]).ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture);

                lnkBill.Visible = r["Download_Token"] != DBNull.Value;
                if (lnkBill.Visible)
                    lnkBill.NavigateUrl = "~/ERPConfiguration/BillingSystem/BillDownload.ashx?t=" + ((Guid)r["Download_Token"]).ToString("N");
                pnlBill.Visible = true;
            }
            catch (Exception ex)
            {
                ErrorHelper.Safe(ex);   // বিলিং-এর সমস্যায় ড্যাশবোর্ড যেন বন্ধ না হয়
            }
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Default.aspx");
        }
    }
}
