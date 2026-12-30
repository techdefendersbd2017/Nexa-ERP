using System;
using System.Data;
using System.Web;
using Nexa_ERP.Security;

namespace Nexa_ERP.ERPConfiguration.BillingSystem
{
    /// <summary>
    /// PDF download for the Email / SMS / popup link. No login needed;
    /// only someone holding the unguessable Download_Token gets the bill.
    /// </summary>
    public class BillDownload : IHttpHandler
    {
        public void ProcessRequest(HttpContext context)
        {
            try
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
                        string name = Convert.ToString(dt.Rows[0]["Bill_No"]);
                        foreach (char c in new[] { '/', '\\', '"', ',', ';', ':', '\r', '\n' })
                            name = name.Replace(c, '-');

                        context.Response.Clear();
                        context.Response.ContentType = "application/pdf";
                        context.Response.AddHeader("Content-Disposition", "attachment; filename=\"" + name + ".pdf\"");
                        context.Response.AddHeader("Content-Length", pdf.Length.ToString());
                        context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
                        context.Response.BinaryWrite(pdf);
                        return;
                    }
                }
                WriteText(context, 404, "Bill not found.");
            }
            catch (Exception ex)
            {
                ErrorHelper.Safe(ex);
                Exception root = ex.GetBaseException();
                // Full detail only on the local machine; visitors see just the error type.
                string detail = context.Request.IsLocal ? ex.ToString() : root.GetType().Name;
                WriteText(context, 500, "PDF could not be created.\r\n\r\n" + detail);
            }
        }

        static void WriteText(HttpContext context, int status, string text)
        {
            context.Response.Clear();
            context.Response.StatusCode = status;
            context.Response.TrySkipIisCustomErrors = true;
            context.Response.ContentType = "text/plain";
            context.Response.Write(text);
        }

        public bool IsReusable { get { return true; } }
    }
}
