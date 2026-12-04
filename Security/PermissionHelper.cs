using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Web;
using System.Web.Caching;
using Nexa_ERP.Connection;

namespace Nexa_ERP.Security
{
    /// <summary>
    /// বর্তমান পেজের জন্য লগইন করা ইউজারের Role-এর চারটি পারমিশন।
    /// </summary>
    public class FormPermission
    {
        public int FormId;
        public bool IsLoggedIn;      // Session["RoleId"] আছে কি না
        public bool FormRegistered;  // পেজের URL Form_Information-এ আছে কি না
        public bool CanView;
        public bool CanAdd;          // Add/Save
        public bool CanEdit;         // Edit/Update
        public bool CanDelete;
    }

    public static class PermissionHelper
    {
        private const string UrlMapCacheKey = "Nexa.FormUrlMap";
        private const string RequestItemKey = "Nexa.CurrentFormPermission";

        /// <summary>
        /// চলতি রিকোয়েস্টের পেজের পারমিশন রিটার্ন করে (একই রিকোয়েস্টে একবারই DB কোয়েরি হয়)।
        /// পারমিশন ক্যাশ করা হয় না, তাই Role Permission বদলালে সঙ্গে সঙ্গে কার্যকর হয়।
        /// </summary>
        public static FormPermission GetCurrent(HttpContext ctx)
        {
            FormPermission cached = ctx.Items[RequestItemKey] as FormPermission;
            if (cached != null) return cached;

            FormPermission p = new FormPermission();
            ctx.Items[RequestItemKey] = p;

            int roleId;
            object roleObj = ctx.Session == null ? null : ctx.Session["RoleId"];
            if (roleObj == null || !int.TryParse(roleObj.ToString(), out roleId))
                return p; // IsLoggedIn = false

            p.IsLoggedIn = true;

            int formId = ResolveFormId(ctx.Request.AppRelativeCurrentExecutionFilePath);
            if (formId == 0) return p; // FormRegistered = false

            p.FormRegistered = true;
            p.FormId = formId;

            using (SqlConnection con = new Database_Connection().openConnection())
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT View_Permission, Add_Permission, Edit_Permission, Delete_Permission
                  FROM RoleBasedPermission
                  WHERE Role_ID = @Role_ID AND Form_ID = @Form_ID", con))
            {
                cmd.Parameters.AddWithValue("@Role_ID", roleId);
                cmd.Parameters.AddWithValue("@Form_ID", formId);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        p.CanView   = r[0] != DBNull.Value && Convert.ToBoolean(r[0]);
                        p.CanAdd    = r[1] != DBNull.Value && Convert.ToBoolean(r[1]);
                        p.CanEdit   = r[2] != DBNull.Value && Convert.ToBoolean(r[2]);
                        p.CanDelete = r[3] != DBNull.Value && Convert.ToBoolean(r[3]);
                    }
                }
            }
            return p;
        }

        /// <summary>FormEntry-তে নতুন ফর্ম/URL সেভ বা পরিবর্তনের পর কল করলে URL ম্যাপ সঙ্গে সঙ্গে রিফ্রেশ হয়।</summary>
        public static void ClearUrlCache()
        {
            HttpRuntime.Cache.Remove(UrlMapCacheKey);
        }

        // ---------------------------------------------------------------

        private static int ResolveFormId(string appRelativePath)
        {
            string current = Normalize(appRelativePath);
            if (current.Length == 0) return 0;

            Dictionary<string, int> map = GetUrlMap();

            int id;
            if (map.TryGetValue(current, out id)) return id;

            // Form_Url-এ প্রিফিক্স আলাদা থাকলে (যেমন "/Nexa_ERP/..." বা শুধু সাব-পাথ) fallback মিল।
            // একাধিক মিললে অনুমান না করে 0 রিটার্ন করা হয়।
            int found = 0, count = 0;
            foreach (KeyValuePair<string, int> kv in map)
            {
                if (current.EndsWith("/" + kv.Key) || kv.Key.EndsWith("/" + current))
                {
                    found = kv.Value;
                    count++;
                }
            }
            return count == 1 ? found : 0;
        }

        private static Dictionary<string, int> GetUrlMap()
        {
            Dictionary<string, int> map = HttpRuntime.Cache[UrlMapCacheKey] as Dictionary<string, int>;
            if (map != null) return map;

            map = new Dictionary<string, int>();
            using (SqlConnection con = new Database_Connection().openConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT Form_ID, Form_Url FROM Form_Information WHERE Form_Url IS NOT NULL AND LTRIM(RTRIM(Form_Url)) <> ''", con))
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    string key = Normalize(Convert.ToString(r[1]));
                    if (key.Length > 0 && !map.ContainsKey(key))
                        map.Add(key, Convert.ToInt32(r[0]));
                }
            }
            HttpRuntime.Cache.Insert(UrlMapCacheKey, map, null,
                DateTime.UtcNow.AddMinutes(5), Cache.NoSlidingExpiration);
            return map;
        }

        // "~/ERPConfiguration/Roles.aspx?x=1" -> "erpconfiguration/roles.aspx"
        private static string Normalize(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return "";
            url = url.Trim().Replace('\\', '/');
            int q = url.IndexOfAny(new[] { '?', '#' });
            if (q >= 0) url = url.Substring(0, q);
            if (url.StartsWith("~/")) url = url.Substring(2);
            return url.TrimStart('/').ToLowerInvariant();
        }
    }
}
