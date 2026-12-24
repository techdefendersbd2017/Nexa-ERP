using Nexa_ERP.Connection;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Nexa_ERP.Procurement
{
    public partial class purchaseRequisitionReport : Nexa_ERP.Security.SecurePage
    {
        SqlConnection con;
        DatabaseConnectionMerchandising conn = new DatabaseConnectionMerchandising();

        // =============================================================
        //  Page Load  —  ?id=5 থাকলে সেই রিকুইজিশনের Report দেখাবে
        // =============================================================
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            int id;
            if (int.TryParse(Request.QueryString["id"], out id))
                LoadReport(id);
            else
                ShowMessage("Enter a Requisition No above, or open a report from the Requisition List.");
        }

        // Requisition No লিখে View চাপলে
        protected void btnView_Click(object sender, EventArgs e)
        {
            string no = txtFindNo.Text.Trim();
            if (no.Length == 0)
            {
                ShowMessage("Please enter a Requisition No.");
                return;
            }

            object id = null;
            try
            {
                con = conn.openConnection();
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT RequisitionId FROM dbo.PurchaseRequisitionMaster WHERE RequisitionNo = @No", con))
                {
                    cmd.Parameters.Add("@No", SqlDbType.NVarChar, 30).Value = no;
                    id = cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                ShowMessage(Nexa_ERP.Security.ErrorHelper.Safe(ex));
                return;
            }
            finally { CloseConnection(); }

            if (id == null)
            {
                ShowMessage("No requisition found with number: " + no);
                return;
            }

            Response.Redirect("purchaseRequisitionReport.aspx?id=" + Convert.ToInt32(id));
        }

        // =============================================================
        //  Report লোড
        // =============================================================
        private void LoadReport(int reqId)
        {
            DataTable master = new DataTable();
            DataTable items = new DataTable();

            try
            {
                con = conn.openConnection();

                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT m.RequisitionNo, m.RequisitionDate, m.PurchaseType, m.PriorityType,
                             m.RequisitionBy, m.Remarks,
                             b.BranchName, t.RequisitionTypeName, s.StoreName, st.StatusName
                      FROM   dbo.PurchaseRequisitionMaster m
                             LEFT JOIN dbo.BranchInformation b  ON b.BranchID = m.BranchId
                             LEFT JOIN dbo.RequisitionType   t  ON t.RequisitionTypeId = m.RequisitionTypeId
                             LEFT JOIN dbo.CrateStore        s  ON s.StoreId = m.ReceivingStoreId
                             LEFT JOIN dbo.RequisitionStatus st ON st.StatusId = m.StatusId
                      WHERE  m.RequisitionId = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = reqId;
                    new SqlDataAdapter(cmd).Fill(master);
                }

                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT i.ItemName, d.ItemSpecification, u.UnitName,
                             d.ReqQty, ISNULL(d.ApprovedQty, d.ReqQty) AS ApprQty, d.StockQty, d.Rate,
                             c.CurrencyCode,
                             ISNULL(d.ReqQty, 0) * ISNULL(d.Rate, 0) AS Amount,
                             d.Origin, d.Remarks
                      FROM   dbo.PurchaseRequisitionDetails d
                             INNER JOIN dbo.ItemName i ON i.ItemId = d.ItemId
                             LEFT JOIN  dbo.ItemUnit u ON u.UnitId = i.UnitId
                             LEFT JOIN  dbo.Currency c ON c.CurrencyId = d.CurrencyId
                      WHERE  d.RequisitionId = @Id
                      ORDER BY i.ItemName", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = reqId;
                    new SqlDataAdapter(cmd).Fill(items);
                }
            }
            catch (Exception ex)
            {
                ShowMessage(Nexa_ERP.Security.ErrorHelper.Safe(ex));
                return;
            }
            finally { CloseConnection(); }

            if (master.Rows.Count == 0)
            {
                ShowMessage("Requisition not found.");
                return;
            }

            DataRow m = master.Rows[0];

            lblBranchTitle.Text = Enc(m["BranchName"]);
            lblReqNo.Text = Enc(m["RequisitionNo"]);
            lblReqDate.Text = Convert.ToDateTime(m["RequisitionDate"]).ToString("dd-MMM-yyyy");
            lblStatus.Text = Enc(m["StatusName"]);
            lblBranch.Text = Enc(m["BranchName"]);
            lblReqType.Text = Enc(m["RequisitionTypeName"]);
            lblPurchaseType.Text = Enc(m["PurchaseType"]);
            lblStore.Text = Enc(m["StoreName"]);
            lblPriority.Text = Enc(m["PriorityType"]);
            lblReqBy.Text = Enc(m["RequisitionBy"]);
            lblRemarks.Text = Enc(m["Remarks"]);
            lblPreparedBy.Text = Enc(m["RequisitionBy"]);

            lvItems.DataSource = items;
            lvItems.DataBind();
            lblTotalItems.Text = items.Rows.Count.ToString();

            lblPrintedOn.Text = DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt");

            pnlReport.Visible = true;
            pnlMessage.Visible = false;
        }

        // =============================================================
        //  Helpers
        // =============================================================
        private string Enc(object value)
        {
            return (value == null || value == DBNull.Value)
                ? string.Empty
                : Server.HtmlEncode(value.ToString());
        }

        private void ShowMessage(string text)
        {
            pnlReport.Visible = false;
            pnlMessage.Visible = true;
            lblMessage.Text = Server.HtmlEncode(text);
        }

        private void CloseConnection()
        {
            if (con != null && con.State == ConnectionState.Open)
                con.Close();
        }
    }
}
