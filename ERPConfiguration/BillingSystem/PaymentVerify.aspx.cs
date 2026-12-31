using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Nexa_ERP.Security;

namespace Nexa_ERP.ERPConfiguration.BillingSystem
{
    public partial class PaymentVerify : BillingPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadGrid();
        }

        private void LoadGrid()
        {
            gvPending.DataSource = BillingData.Table(@"
                SELECT r.Request_ID, c.Client_Name, r.Payment_Date, r.Amount, r.Payment_Method, r.Reference_No, r.Remarks
                FROM dbo.Billing_Payment_Request r JOIN dbo.vw_Billing_Client c ON c.Client_ID=r.Client_ID
                WHERE r.Status=0 ORDER BY r.Request_ID");
            gvPending.DataBind();
        }

        protected void gvPending_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            bool approve = e.CommandName == "Approve";
            if (!approve && e.CommandName != "RejectRow") return;
            if (!EnsureAdd()) return;
            try
            {
                int id = (int)gvPending.DataKeys[Convert.ToInt32(e.CommandArgument)].Value;
                Verify(id, approve);
                txtNote.Text = "";
                LoadGrid();
                Alert(approve ? "Approve হয়েছে, পেমেন্ট হিসাবে যোগ হয়েছে।" : "Reject হয়েছে।");
            }
            catch (Exception ex) { Fail(ex); }
        }

        /// <summary>Status বদলানো ও পেমেন্ট সেভ একই transaction-এ, যাতে দুইবার entry না হয়।</summary>
        private void Verify(int id, bool approve)
        {
            using (SqlConnection con = BranchContext.OpenMaster())
            using (SqlTransaction tx = con.BeginTransaction())
            {
                var row = new DataTable();
                using (var cmd = new SqlCommand(@"UPDATE dbo.Billing_Payment_Request
                        SET Status=@S, Verify_Note=@N, Verified_By=@U, Verified_At=GETDATE()
                        OUTPUT inserted.Client_ID, inserted.Payment_Date, inserted.Amount,
                               inserted.Payment_Method, inserted.Reference_No, inserted.Remarks
                        WHERE Request_ID=@R AND Status=0", con, tx))
                {
                    cmd.Parameters.AddWithValue("@S", approve ? 1 : 2);
                    cmd.Parameters.AddWithValue("@N", txtNote.Text.Trim());
                    cmd.Parameters.AddWithValue("@U", CurrentUserId);
                    cmd.Parameters.AddWithValue("@R", id);
                    using (var reader = cmd.ExecuteReader()) row.Load(reader);
                }
                if (row.Rows.Count == 0) throw new ApplicationException("এটি আগেই যাচাই করা হয়েছে।");

                if (approve)
                {
                    DataRow r = row.Rows[0];
                    using (var cmd = new SqlCommand("dbo.sp_Billing_Payment_Save", con, tx) { CommandType = CommandType.StoredProcedure })
                    {
                        foreach (string name in new[] { "Client_ID", "Payment_Date", "Amount", "Payment_Method", "Reference_No", "Remarks" })
                            cmd.Parameters.AddWithValue("@" + name, r[name]);
                        cmd.Parameters.AddWithValue("@Created_By", CurrentUserId);
                        cmd.ExecuteNonQuery();
                    }
                }
                tx.Commit();
            }
        }
    }
}
