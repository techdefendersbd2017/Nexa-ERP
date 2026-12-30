using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Nexa_ERP.Security;

namespace Nexa_ERP.ERPConfiguration.BillingSystem
{
    /// <summary>বিলিং-এর সব ডাটা NexaMaster ডাটাবেজে।</summary>
    public static class BillingData
    {
        /// <summary>সার্ভার যে দেশেই থাকুক, বাংলাদেশের তারিখ (UTC+6)।</summary>
        public static DateTime Today
        {
            get { return DateTime.UtcNow.AddHours(6).Date; }
        }

        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        public static DataTable Table(string sql, params SqlParameter[] parameters)
        {
            return AccessControl.Table(sql, parameters);
        }

        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = BranchContext.OpenMaster())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }

        public static void Proc(string name, params SqlParameter[] parameters)
        {
            using (SqlConnection con = BranchContext.OpenMaster())
            using (var cmd = new SqlCommand(name, con) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.AddRange(parameters);
                cmd.ExecuteNonQuery();
            }
        }

        public static Dictionary<string, string> Settings()
        {
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow r in Table("SELECT Setting_Key, Setting_Value FROM dbo.Billing_Setting").Rows)
                map[Convert.ToString(r[0])] = Convert.ToString(r[1]);
            return map;
        }

        public static string Setting(Dictionary<string, string> map, string key)
        {
            string v;
            return map.TryGetValue(key, out v) ? v : "";
        }

        public static void BindClients(DropDownList ddl, bool activeOnly)
        {
            ddl.DataSource = Table(@"SELECT Client_ID,
                    Client_Name + CASE Client_Type WHEN 'G' THEN N' (Group)' ELSE N' (Branch)' END AS Title
                FROM dbo.vw_Billing_Client WHERE (@A = 0 OR Is_Active = 1) ORDER BY Client_Name",
                P("@A", activeOnly));
            ddl.DataTextField = "Title";
            ddl.DataValueField = "Client_ID";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("-- Select Client --", "0"));
        }

        public static decimal Balance(int clientId)
        {
            return Convert.ToDecimal(Table(
                "SELECT ISNULL(SUM(Debit-Credit),0) FROM dbo.vw_Billing_Ledger WHERE Client_ID=@C",
                P("@C", clientId)).Rows[0][0]);
        }
    }
}
