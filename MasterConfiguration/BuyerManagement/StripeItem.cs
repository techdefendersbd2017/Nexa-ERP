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
    /// <summary>এক repeat-এর একটি স্ট্রাইপ (Yarn Color + Yarn Desc + Measure + Unit)</summary>
    [Serializable]
    public class StripeItem
    {
        public string YarnColor { get; set; }
        public string YarnDesc { get; set; }
        public decimal Measure { get; set; }   // স্ট্রাইপের মাপ (mm / cm / inch / Ends / %)
        public string Unit { get; set; }       // মাপের একক
    }

    /// <summary>
    /// Yarn Dyed + Stripe Fabric এর প্যাটার্ন হ্যান্ডলার।
    /// প্যাটার্ন একটা string হিসেবে HiddenField / ViewState / গ্রিড-রো তে ঘোরে:
    ///     "Navy|30/1 CVC|30|mm~White|30/1 CVC|50|mm~Red|30/1 CVC|20|mm"
    ///      রো আলাদা = ~    ফিল্ড আলাদা = |   (রঙ | সুতা | মাপ | একক)
    /// মোট মাপ = ১০০%; প্রতিটি স্ট্রাইপের % = তার মাপ / মোট মাপ।
    /// পুরোনো ডাটা ("রঙ|সুতা|ends") এখনও পড়া যায় (একক ফাঁকা ধরা হয়)।
    /// </summary>
    public static class StripeHelper
    {
        private const char RowSep = '~';
        private const char FldSep = '|';

        private static string Clean(string s)
        {
            return (s ?? "").Replace(RowSep, ' ').Replace(FldSep, ' ').Trim();
        }

        private static string Num(decimal v)
        {
            return v.ToString("0.####", CultureInfo.InvariantCulture);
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
                decimal m;
                decimal.TryParse(f.Length > 2 ? f[2].Trim() : "0", NumberStyles.Number, CultureInfo.InvariantCulture, out m);
                list.Add(new StripeItem
                {
                    YarnColor = Clean(f.Length > 0 ? f[0] : ""),
                    YarnDesc = Clean(f.Length > 1 ? f[1] : ""),
                    Measure = m,
                    Unit = Clean(f.Length > 3 ? f[3] : "")
                });
            }
            return list;
        }

        public static string Serialize(IEnumerable<StripeItem> items)
        {
            if (items == null) return "";
            return string.Join(RowSep.ToString(),
                items.Select(i => Clean(i.YarnColor) + FldSep + Clean(i.YarnDesc) + FldSep + Num(i.Measure) + FldSep + Clean(i.Unit)));
        }

        // ---------- validation ----------
        /// <summary>সমস্যা থাকলে বার্তা, ঠিক থাকলে null</summary>
        public static string Validate(List<StripeItem> items)
        {
            if (items == null || items.Count < 2)
                return "Stripe fabric needs at least 2 stripe rows (e.g. Navy 30, White 50).";

            foreach (StripeItem i in items)
            {
                if (string.IsNullOrWhiteSpace(i.YarnColor))
                    return "Enter Yarn Color for every stripe row.";
                if (i.Measure <= 0m || i.Measure > 100000m)
                    return "Measurement must be greater than 0 (stripe: " + i.YarnColor + ").";
            }

            int distinct = items.Select(i => i.YarnColor.ToUpperInvariant()).Distinct().Count();
            if (distinct < 2)
                return "A stripe needs at least 2 different yarn colors.";

            return null;
        }

        // ---------- display ----------
        /// <summary>"Navy 30 mm (30%), White 50 mm (50%), Red 20 mm (20%) | Total 100 mm = 100%"</summary>
        public static string Summary(string pattern)
        {
            List<StripeItem> items = Parse(pattern);
            if (items.Count == 0) return "";
            decimal tot = items.Sum(i => i.Measure);
            if (tot <= 0m) return "";
            string unit = items[0].Unit;
            string u = string.IsNullOrEmpty(unit) ? "" : " " + unit;

            return string.Join(", ", items.Select(i =>
                       i.YarnColor + " " + Num(i.Measure) + u + " (" + (i.Measure * 100m / tot).ToString("0.#", CultureInfo.InvariantCulture) + "%)")) +
                   " | Total " + Num(tot) + u + " = 100%";
        }

        public static string SummaryHtml(string pattern)
        {
            string s = Summary(pattern);
            return s.Length == 0 ? "" : "<span class='badge bg-info text-dark'>Stripe</span> " + HttpUtility.HtmlEncode(s);
        }

        // ---------- হিসাব ----------
        /// <summary>লাইনের মোট Kg কে yarn color অনুযায়ী ভাগ করে (মাপের অনুপাতে, মোট = ১০০%)</summary>
        public static Dictionary<string, decimal> SplitKg(string pattern, decimal totalKg)
        {
            Dictionary<string, decimal> r = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            List<StripeItem> items = Parse(pattern);
            decimal tot = items.Sum(i => i.Measure);
            if (tot <= 0m) return r;

            foreach (StripeItem i in items)
            {
                decimal kg = totalKg * i.Measure / tot;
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

                    // দশমিক যাতে গোল না হয়ে যায়, তাই precision/scale দেওয়া
                    SqlParameter pm = new SqlParameter("@Ends", SqlDbType.Decimal);
                    pm.Precision = 18; pm.Scale = 4; pm.Value = i.Measure;
                    c.Parameters.Add(pm);

                    c.Parameters.AddWithValue("@Unit", string.IsNullOrEmpty(i.Unit) ? (object)DBNull.Value : i.Unit);
                    c.ExecuteNonQuery();
                }
            }
        }

        /// <summary>POEntry_GetPOFabricStripe এর ফলাফল থেকে key -> pattern map</summary>
        public static Dictionary<string, string> LoadPatterns(DataTable dt)
        {
            bool hasUnit = dt.Columns.Contains("Unit");
            Dictionary<string, string> map = new Dictionary<string, string>();
            foreach (var g in dt.AsEnumerable().GroupBy(r => Convert.ToString(r["StripeKey"])))
                map[g.Key] = Serialize(g.OrderBy(r => Convert.ToInt32(r["SeqNo"])).Select(r => new StripeItem
                {
                    YarnColor = Convert.ToString(r["YarnColor"]),
                    YarnDesc = Convert.ToString(r["YarnDesc"]),
                    Measure = Convert.ToDecimal(r["Ends"]),
                    Unit = hasUnit ? Convert.ToString(r["Unit"]) : ""
                }));
            return map;
        }
    }
}
