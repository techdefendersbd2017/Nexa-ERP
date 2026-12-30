using System;
using System.Data;
using System.Web;

namespace Nexa_ERP.ERPConfiguration.BillingSystem
{
    /// <summary>
    /// Email/SMS/পপআপের লিংক থেকে বিলের PDF। লগইন লাগে না;
    /// অনুমান করা যায় না এমন Download_Token যার কাছে আছে শুধু সে-ই পায়।
    /// </summary>
    public class BillDownload : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            Guid token;
            if (Guid.TryParse(context.Request.QueryString["t"], out token))
            {
                DataTable dt = BillingData.Table(
                    "SELECT Bill_ID, Bill_No FROM dbo.Bill_Master WHERE Download_Token=@T AND Is_Cancelled=0 AND Client_ID IS NOT NULL",
                    BillingData.P("@T", token));
                if (dt.Rows.Count == 1)
                {
                    byte[] pdf = BillingNotify.Pdf(Convert.ToInt32(dt.Rows[0]["Bill_ID"]));
                    context.Response.ContentType = "application/pdf";
                    context.Response.AddHeader("Content-Disposition", "attachment; filename=" + dt.Rows[0]["Bill_No"] + ".pdf");
                    context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
                    context.Response.BinaryWrite(pdf);
                    return;
                }
            }
            context.Response.StatusCode = 404;
            context.Response.Write("Bill not found.");
        }

        public bool IsReusable { get { return true; } }
    }
}
