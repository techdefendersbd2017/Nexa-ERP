using System;
using System.Web;
using System.Web.UI;
using Nexa_ERP.Security;

namespace Nexa_ERP
{
    public class Global : HttpApplication
    {
        // সব .aspx পেজে লগইন ও ব্রাঞ্চ অ্যাক্সেস বাধ্যতামূলক
        protected void Application_PostAcquireRequestState(object sender, EventArgs e)
        {
            Page page = Context.Handler as Page;
            if (page == null) return;

            string path = Context.Request.AppRelativeCurrentExecutionFilePath;
            if (path.Equals("~/Default.aspx", StringComparison.OrdinalIgnoreCase)) return;

            if (Context.Session == null || Context.Session["User_ID"] == null)
            {
                Go("~/Default.aspx");
                return;
            }
            if (path.Equals("~/SelectBranch.aspx", StringComparison.OrdinalIgnoreCase)) return;

            int branchId = BranchContext.VerifiedBranchId();
            if (branchId == 0)
            {
                Go("~/SelectBranch.aspx");
                return;
            }

            // অন্য ট্যাবে ব্রাঞ্চ বদলালে পুরোনো ফর্ম নতুন ব্রাঞ্চে সেভ হতে পারবে না
            string key = Context.Session.SessionID + "|" + branchId;
            page.PreInit += (s, a) => page.ViewStateUserKey = key;
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            Exception ex = Server.GetLastError();
            if (ex is HttpException && ex.InnerException is System.Web.UI.ViewStateException)
            {
                Server.ClearError();
                Response.Clear();
                Response.ContentType = "text/html; charset=utf-8";
                Response.Write("ব্রাঞ্চ বা সেশন পরিবর্তন হয়েছে। মেনু থেকে পেজটি আবার খুলুন।");
            }
        }

        private void Go(string url)
        {
            Context.Response.Redirect(url, false);
            CompleteRequest();
        }
    }
}
