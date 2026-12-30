using System;
using System.Globalization;
using Nexa_ERP.Security;

namespace Nexa_ERP.ERPConfiguration.BillingSystem
{
    /// <summary>
    /// বিলিং পেজের বেস ক্লাস: SecurePage-এর পারমিশনের সাথে অতিরিক্ত শর্ত - শুধু Developer ইউজার।
    /// (ক্লায়েন্টের Admin যেন নিজের বিল তৈরি/মুছতে না পারে।)
    /// </summary>
    public class BillingPage : SecurePage
    {
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            if (!BranchMenuGuard.IsDeveloper(Session["User_ID"]))
            {
                Response.StatusCode = 403;
                Response.TrySkipIisCustomErrors = true;
                Response.ContentType = "text/html; charset=utf-8";
                Response.Write("এই পেজটি দেখার অনুমতি আপনার নেই।");
                Response.End();
            }
        }

        protected int CurrentUserId
        {
            get { return Convert.ToInt32(Session["User_ID"]); }
        }

        /// <summary>Date TextBox-এর মান (yyyy-MM-dd)। ভুল হলে বার্তাসহ Exception।</summary>
        protected static DateTime ReadDate(string text, string field)
        {
            DateTime d;
            if (!DateTime.TryParseExact((text ?? "").Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
                throw new ApplicationException(field + " সঠিকভাবে দিন।");
            return d;
        }

        protected static decimal ReadMoney(string text, string field)
        {
            decimal v;
            if (!decimal.TryParse((text ?? "").Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out v))
                throw new ApplicationException(field + " সঠিক সংখ্যা দিন।");
            return v;
        }

        protected static int ReadInt(string text, string field)
        {
            int v;
            if (!int.TryParse((text ?? "").Trim(), out v) || v < 0)
                throw new ApplicationException(field + " সঠিক সংখ্যা দিন।");
            return v;
        }

        protected void Fail(Exception ex)
        {
            Alert(ErrorHelper.Safe(ex));
        }
    }
}
