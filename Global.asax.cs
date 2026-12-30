using System;
using System.Web;
using System.Web.UI;
using Nexa_ERP.Security;

namespace Nexa_ERP
{
    public class Global : HttpApplication
    {
        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            // অন্য সাইটের iframe-এ এই ERP খোলা যাবে না
            Response.AppendHeader("X-Frame-Options", "SAMEORIGIN");

            // /dashboard/{module}/{page} ঠিকানায় ড্যাশবোর্ড পেজই চলবে
            string path = Request.AppRelativeCurrentExecutionFilePath + Request.PathInfo;
            if (path.Equals("~/dashboard", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("~/dashboard/", StringComparison.OrdinalIgnoreCase))
            {
                Context.RewritePath("~/Deahboard.aspx");
            }
        }

        // AcquireRequestState ব্যবহার করা হয়েছে, যাতে [WebMethod] কলও (ScriptModule চালানোর আগে) যাচাই হয়
        protected void Application_AcquireRequestState(object sender, EventArgs e)
        {
            Page page = Context.Handler as Page;
            if (page == null) return;

            string path = Context.Request.AppRelativeCurrentExecutionFilePath;
            if (path.Equals("~/Default.aspx", StringComparison.OrdinalIgnoreCase)) return;

            if (Context.Session == null || Context.Session["User_ID"] == null)
            {
                Go("~/Default.aspx", 401);
                return;
            }

            // লগইনের সময় দেওয়া টোকেন ছাড়া শুধু session cookie দিয়ে ঢোকা যাবে না
            HttpCookie auth = Context.Request.Cookies["NexaAuth"];
            if (auth == null || auth.Value != Convert.ToString(Context.Session["AuthToken"]))
            {
                Context.Session.Clear();
                Context.Session.Abandon();
                Go("~/Default.aspx", 401);
                return;
            }

            int userId;
            if (!int.TryParse(Convert.ToString(Context.Session["User_ID"]), out userId) ||
                !AccessControl.IsUserActive(userId))
            {
                Context.Session.Clear();
                Context.Session.Abandon();
                Go("~/Default.aspx", 401);
                return;
            }

            // লগআউটের পর Back চাপলে পুরোনো পেজ দেখাবে না
            Context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();

            if (path.Equals("~/SelectBranch.aspx", StringComparison.OrdinalIgnoreCase)) return;

            int branchId = BranchContext.VerifiedBranchId();
            if (branchId == 0)
            {
                Context.Session.Remove("BranchId");
                Context.Session.Remove("BranchName");
                Context.Session.Remove("RoleId");
                Go("~/SelectBranch.aspx", 403);
                return;
            }

            // প্রতি রিকোয়েস্টে DB থেকে নতুন করে বসে, তাই পুরোনো Role থেকে যায় না
            Context.Session["UserId"] = userId.ToString();
            int roleId = AccessControl.PrimaryRoleId(userId, branchId);
            if (roleId > 0) Context.Session["RoleId"] = roleId.ToString();
            else Context.Session.Remove("RoleId");

            if (!BranchMenuGuard.CanOpen(path, branchId, userId))
            {
                Context.Response.StatusCode = 403;
                Context.Response.TrySkipIisCustomErrors = true;
                Context.Response.ContentType = "text/html; charset=utf-8";
                Context.Response.Write("এই পেজটি দেখার অনুমতি আপনার নেই।");
                CompleteRequest();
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

        private void Go(string url, int ajaxStatus)
        {
            bool isJson = (Context.Request.ContentType ?? "")
                .StartsWith("application/json", StringComparison.OrdinalIgnoreCase);
            if (isJson)
            {
                Context.Response.StatusCode = ajaxStatus;
                Context.Response.TrySkipIisCustomErrors = true;
            }
            else
            {
                Context.Response.Redirect(url, false);
            }
            CompleteRequest();
        }
    }
}