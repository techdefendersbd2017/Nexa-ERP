using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;

namespace Nexa_ERP.MasterConfiguration.BuyerManagement
{
    /// <summary>এক repeat-এর একটি স্ট্রাইপ (Yarn Color + Yarn Desc + Ends)</summary>
    [Serializable]
    public class StripeItem
    {
        public string YarnColor { get; set; }
        public string YarnDesc { get; set; }
        public int Ends { get; set; }
    }

    /// <summary>
    /// Yarn Dyed + Stripe Fabric এর প্যাটার্ন হ্যান্ডলার।
    /// প্যাটার্ন একটা string হিসেবে HiddenField / ViewState / গ্রিড-রো তে ঘোরে:
    ///     "Navy|30/1 CVC|2~White|30/1 CVC|1~Navy|30/1 CVC|2"
    ///      রো আলাদা = ~    ফিল্ড আলাদা = |
    /// </summary>
    public static class StripeHelper
    {
        private const char RowSep = '~';
        private const char FldSep = '|';

        private static string Clean(string s)
        {
            return (s ?? "").Replace(RowSep, ' ').Replace(FldSep, ' ').Trim();
        }

        public static string NewKey() { return Guid.NewGuid().ToString("N"); }

        // ---------- parse / serialize ----------
        public static List<StripeItem> Parse(string pattern)
        {
            List<StripeItem> list = new List<StripeItem>();
            if (string.IsNullOrWhiteSpace(pattern)) return list;

            foreach (string row in pattern.Split(RowSep))
            {
                if (string.IsNullOrWhiteSpace(row)) continue;
                string[] f = row.Split(FldSep);
                int ends;
                int.TryParse(f.Length > 2 ? f[2].Trim() : "0", NumberStyles.Integer, CultureInfo.InvariantCulture, out ends);
                list.Add(new StripeItem
                {
                    YarnColor = Clean(f.Length > 0 ? f[0] : ""),
                    YarnDesc = Clean(f.Length > 1 ? f[1] : ""),
                    Ends = ends
                });
            }
            return list;
        }

        public static string Serialize(IEnumerable<StripeItem> items)
        {
            if (items == null) return "";
            return string.Join(RowSep.ToString(),
                items.Select(i => Clean(i.YarnColor) + FldSep + Clean(i.YarnDesc) + FldSep + i.Ends.ToString(CultureInfo.InvariantCulture)));
        }

        // ---------- validation ----------
        /// <summary>সমস্যা থাকলে বার্তা, ঠিক থাকলে null</summary>
        public static string Validate(List<StripeItem> items)
        {
            if (items == null || items.Count < 2)
                return "Stripe fabric needs at least 2 stripe rows (e.g. Navy x2, White x1).";

            foreach (StripeItem i in items)
            {
                if (string.IsNullOrWhiteSpace(i.YarnColor))
                    return "Enter Yarn Color for every stripe row.";
                if (i.Ends <= 0 || i.Ends > 9999)
                    return "Ends must be a whole number between 1 and 9999 (stripe: " + i.YarnColor + ").";
            }

            int distinct = items.Select(i => i.YarnColor.ToUpperInvariant()).Distinct().Count();
            if (distinct < 2)
                return "A stripe needs at least 2 different yarn colors.";

            return null;
        }

        // ---------- display ----------
        /// <summary>"Navy x2, White x1 (Total 3 ends)"</summary>
        public static string Summary(string pattern)
        {
            List<StripeItem> items = Parse(pattern);
            if (items.Count == 0) return "";
            return string.Join(", ", items.Select(i => i.YarnColor + " x" + i.Ends)) +
                   " (Total " + items.Sum(i => i.Ends) + " ends)";
        }

        public static string SummaryHtml(string pattern)
        {
            string s = Summary(pattern);
            return s.Length == 0 ? "" : "<span class='badge bg-info text-dark'>Stripe</span> " + HttpUtility.HtmlEncode(s);
        }

        // ---------- হিসাব ----------
        /// <summary>লাইনের মোট Kg কে yarn color অনুযায়ী ভাগ করে (Ends অনুপাতে)</summary>
        public static Dictionary<string, decimal> SplitKg(string pattern, decimal totalKg)
        {
            Dictionary<string, decimal> r = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            List<StripeItem> items = Parse(pattern);
            int tot = items.Sum(i => i.Ends);
            if (tot <= 0) return r;

            foreach (StripeItem i in items)
            {
                decimal kg = totalKg * i.Ends / tot;
                decimal old; r.TryGetValue(i.YarnColor, out old);
                r[i.YarnColor] = old + kg;
            }
            return r;
        }

        // ---------- DB ----------
        /// <summary>একটি স্ট্রাইপ ডিজাইন (একটি key) এর সব রো সেভ করে। transaction এর ভেতরে ডাকুন।</summary>
        public static void Save(SqlConnection con, SqlTransaction tx, int poId, string stripeKey, string pattern)
        {
            int seq = 0;
            foreach (StripeItem i in Parse(pattern))
            {
                seq++;
                using (SqlCommand c = new SqlCommand("POEntry_SavePOFabricStripe", con, tx))
                {
                    c.CommandType = CommandType.StoredProcedure;
                    c.Parameters.AddWithValue("@POID", poId);
                    c.Parameters.AddWithValue("@StripeKey", stripeKey);
                    c.Parameters.AddWithValue("@SeqNo", seq);
                    c.Parameters.AddWithValue("@YarnColor", i.YarnColor);
                    c.Parameters.AddWithValue("@YarnDesc", string.IsNullOrEmpty(i.YarnDesc) ? (object)DBNull.Value : i.YarnDesc);
                    c.Parameters.AddWithValue("@Ends", i.Ends);
                    c.ExecuteNonQuery();
                }
            }
        }

        /// <summary>POEntry_GetPOFabricStripe এর ফলাফল থেকে key -> pattern map</summary>
        public static Dictionary<string, string> LoadPatterns(DataTable dt)
        {
            Dictionary<string, string> map = new Dictionary<string, string>();
            foreach (var g in dt.AsEnumerable().GroupBy(r => Convert.ToString(r["StripeKey"])))
                map[g.Key] = Serialize(g.OrderBy(r => Convert.ToInt32(r["SeqNo"])).Select(r => new StripeItem
                {
                    YarnColor = Convert.ToString(r["YarnColor"]),
                    YarnDesc = Convert.ToString(r["YarnDesc"]),
                    Ends = Convert.ToInt32(r["Ends"])
                }));
            return map;
        }
    }
}
