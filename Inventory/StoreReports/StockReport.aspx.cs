using Nexa_ERP.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.Inventory.StoreReports
{
    public partial class StockReport : System.Web.UI.Page
    {
        SqlConnection con;
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();

        private string MyUserId
        {
            get { return Session["UserId"] != null ? Session["UserId"].ToString() : ""; }
        }

        // ⚠ Permission Role অনুযায়ী — Role সবসময় Session থেকে
        private int MyRoleId
        {
            get
            {
                int r;
                return (Session["RoleId"] != null && int.TryParse(Session["RoleId"].ToString(), out r)) ? r : 0;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            txtFrom.Text = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).ToString("yyyy-MM-dd");
            txtTo.Text = DateTime.Today.ToString("yyyy-MM-dd");

            // যে Store এ Receive বা Issue Permission আছে, শুধু সেগুলোর Stock দেখা যাবে
            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT s.StoreId, s.StoreName
                      FROM   dbo.CrateStore s
                             INNER JOIN dbo.fn_EffectiveStorePermission(@U, @R) p ON p.StoreId = s.StoreId
                      WHERE  (p.CanReceive = 1 OR p.CanIssue = 1)
                      ORDER BY s.StoreName", con))
                {
                    cmd.Parameters.Add("@U", SqlDbType.NVarChar, 50).Value = MyUserId;
                    cmd.Parameters.Add("@R", SqlDbType.Int).Value = MyRoleId;
                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    ddlStore.DataSource = dt;
                    ddlStore.DataTextField = "StoreName";
                    ddlStore.DataValueField = "StoreId";
                    ddlStore.DataBind();
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }

            ddlStore.Items.Insert(0, new ListItem("--All My Stores--", ""));

            if (ddlStore.Items.Count <= 1)
            {
                lblWho.Text = "User: " + MyUserId + " | Role Id: " + MyRoleId + " — You have no store permission. Please contact the administrator.";
                pnlWho.CssClass = "flex items-center gap-2 rounded border px-3 py-2 text-sm bg-red-50 border-red-300 text-red-800";
            }
            else lblWho.Text = "User: " + MyUserId + " | Role Id: " + MyRoleId;

            LoadStock();
        }

        protected void btnSearch_Click(object sender, EventArgs e) { LoadStock(); }

        private void LoadStock()
        {
            int storeId;
            int? pStore = int.TryParse(ddlStore.SelectedValue, out storeId) ? (int?)storeId : null;
            DateTime from, to;
            if (!DateTime.TryParse(txtFrom.Text, CultureInfo.InvariantCulture, DateTimeStyles.None, out from)) from = new DateTime(1900, 1, 1);
            if (!DateTime.TryParse(txtTo.Text, CultureInfo.InvariantCulture, DateTimeStyles.None, out to)) to = DateTime.Today;

            const string sql = @"
                SELECT  s.StoreName, i.ItemName, u.UnitName,
                        SUM(CASE WHEN l.TxnDate <  @From THEN l.InQty - l.OutQty ELSE 0 END) AS Opening,
                        SUM(CASE WHEN l.TxnDate >= @From AND l.TxnDate <= @To THEN l.InQty  ELSE 0 END) AS QtyIn,
                        SUM(CASE WHEN l.TxnDate >= @From AND l.TxnDate <= @To THEN l.OutQty ELSE 0 END) AS QtyOut,
                        SUM(CASE WHEN l.TxnDate <= @To THEN l.InQty - l.OutQty ELSE 0 END) AS Closing,
                        SUM(CASE WHEN l.TxnDate <= @To THEN (l.InQty - l.OutQty) * ISNULL(l.Rate, 0) ELSE 0 END) AS StockValue
                FROM    dbo.StockLedger l
                        INNER JOIN dbo.fn_EffectiveStorePermission(@U, @R) p ON p.StoreId = l.StoreId
                               AND (p.CanReceive = 1 OR p.CanIssue = 1)
                        INNER JOIN dbo.ItemName i ON i.ItemId = l.ItemId
                        LEFT JOIN  dbo.ItemUnit u ON u.UnitId = i.UnitId
                        LEFT JOIN  dbo.CrateStore s ON s.StoreId = l.StoreId
                WHERE   (@StoreId IS NULL OR l.StoreId = @StoreId)
                  AND   (@Item = '' OR i.ItemName LIKE '%' + @Item + '%')
                GROUP BY s.StoreName, i.ItemName, u.UnitName
                HAVING  @HideZero = 0
                        OR SUM(CASE WHEN l.TxnDate <= @To THEN l.InQty - l.OutQty ELSE 0 END) <> 0
                        OR SUM(CASE WHEN l.TxnDate >= @From AND l.TxnDate <= @To THEN l.InQty + l.OutQty ELSE 0 END) <> 0
                ORDER BY s.StoreName, i.ItemName";

            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@U", SqlDbType.NVarChar, 50).Value = MyUserId;
                    cmd.Parameters.Add("@R", SqlDbType.Int).Value = MyRoleId;
                    cmd.Parameters.Add("@StoreId", SqlDbType.Int).Value = (object)pStore ?? DBNull.Value;
                    cmd.Parameters.Add("@Item", SqlDbType.NVarChar, 100).Value = txtItem.Text.Trim();
                    cmd.Parameters.Add("@From", SqlDbType.Date).Value = from;
                    cmd.Parameters.Add("@To", SqlDbType.Date).Value = to;
                    cmd.Parameters.Add("@HideZero", SqlDbType.Bit).Value = chkHideZero.Checked;

                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    ListView1.DataSource = dt;
                    ListView1.DataBind();

                    decimal total = 0;
                    foreach (DataRow r in dt.Rows) total += r["StockValue"] == DBNull.Value ? 0 : Convert.ToDecimal(r["StockValue"]);
                    lblTotal.Text = total.ToString("N2");
                }
            }
            catch (SqlException ex) { if (ex.Number != 208) ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            finally { CloseConnection(); }
        }

        private void CloseConnection()
        {
            if (con != null && con.State == ConnectionState.Open) con.Close();
        }

        private void ShowAlert(string message)
        {
            string safe = (message ?? string.Empty).Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ");
            ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), "alert('" + safe + "');", true);
        }
    }
}
