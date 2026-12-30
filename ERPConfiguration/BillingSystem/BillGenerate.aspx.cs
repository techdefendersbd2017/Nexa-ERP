using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.ERPConfiguration.BillingSystem
{
    public partial class BillGenerate : BillingPage
    {
        // সেভের আগ পর্যন্ত আইটেম ViewState-এ থাকে
        private DataTable BillItems
        {
            get
            {
                DataTable dt = ViewState["Items"] as DataTable;
                if (dt == null)
                {
                    dt = new DataTable("Items");
                    dt.Columns.Add("BillType_ID", typeof(int));
                    dt.Columns.Add("Type_Name", typeof(string));
                    dt.Columns.Add("Description", typeof(string));
                    dt.Columns.Add("Qty", typeof(decimal));
                    dt.Columns.Add("Rate", typeof(decimal));
                    dt.Columns.Add("Amount", typeof(decimal));
                    ViewState["Items"] = dt;
                }
                return dt;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            ApplyButtonPermissions(btnSaveBill, null);
            if (IsPostBack) return;

            BillingData.BindClients(ddlClient, true);
            ddlBillType.DataSource = BillingData.Table("SELECT BillType_ID, Type_Name FROM dbo.Bill_Type WHERE Is_Active=1 ORDER BY Type_Name");
            ddlBillType.DataTextField = "Type_Name";
            ddlBillType.DataValueField = "BillType_ID";
            ddlBillType.DataBind();
            ddlBillType.Items.Insert(0, new ListItem("-- Select --", "0"));

            txtBillDate.Text = BillingData.Today.ToString("yyyy-MM-dd");
            txtDueDate.Text = BillingData.Today.AddDays(7).ToString("yyyy-MM-dd");
            txtPeriod.Text = BillingData.Today.ToString("MMMM yyyy", System.Globalization.CultureInfo.InvariantCulture);
            BindItems();
        }

        private void BindItems()
        {
            gvItems.DataSource = BillItems;
            gvItems.DataBind();
            decimal total = 0;
            foreach (DataRow r in BillItems.Rows) total += (decimal)r["Amount"];
            lblTotal.Text = "বর্তমান বিল: " + total.ToString("N2");
        }

        private void ShowBalance()
        {
            int clientId = Convert.ToInt32(ddlClient.SelectedValue);
            lblBalance.Text = clientId == 0 ? "" : "আগের বকেয়া: " + BillingData.Balance(clientId).ToString("N2");
        }

        protected void ddlClient_Changed(object sender, EventArgs e)
        {
            ShowBalance();
            DataTable dt = BillingData.Table("SELECT Due_Days FROM dbo.Billing_Client WHERE Client_ID=@C",
                BillingData.P("@C", Convert.ToInt32(ddlClient.SelectedValue)));
            if (dt.Rows.Count == 0) return;
            try
            {
                txtDueDate.Text = ReadDate(txtBillDate.Text, "বিলের তারিখ").AddDays((int)dt.Rows[0][0]).ToString("yyyy-MM-dd");
            }
            catch (Exception ex) { Fail(ex); }
        }

        protected void ddlBillType_Changed(object sender, EventArgs e)
        {
            DataTable dt = BillingData.Table("SELECT Default_Rate FROM dbo.Bill_Type WHERE BillType_ID=@I",
                BillingData.P("@I", Convert.ToInt32(ddlBillType.SelectedValue)));
            txtRate.Text = dt.Rows.Count == 0 ? "" : Convert.ToString(dt.Rows[0][0]);
        }

        protected void btnAddItem_Click(object sender, EventArgs e)
        {
            try
            {
                int typeId = Convert.ToInt32(ddlBillType.SelectedValue);
                if (typeId == 0) throw new ApplicationException("বিল টাইপ সিলেক্ট করুন।");
                decimal qty = Math.Round(ReadMoney(txtQty.Text, "Qty"), 2), rate = Math.Round(ReadMoney(txtRate.Text, "Rate"), 2);
                if (qty <= 0 || rate < 0) throw new ApplicationException("Qty ০ এর বেশি এবং Rate ০ বা বেশি হতে হবে।");

                BillItems.Rows.Add(typeId, ddlBillType.SelectedItem.Text, txtDesc.Text.Trim(), qty, rate, Math.Round(qty * rate, 2));
                ddlBillType.SelectedIndex = 0;
                txtDesc.Text = txtRate.Text = "";
                txtQty.Text = "1";
                BindItems();
            }
            catch (Exception ex) { Fail(ex); }
        }

        protected void gvItems_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "RemoveRow") return;
            int i = Convert.ToInt32(e.CommandArgument);
            if (i >= 0 && i < BillItems.Rows.Count) BillItems.Rows.RemoveAt(i);
            BindItems();
        }

        protected void btnSaveBill_Click(object sender, EventArgs e)
        {
            if (!EnsureAdd()) return;
            int billId;
            try
            {
                int clientId = Convert.ToInt32(ddlClient.SelectedValue);
                if (clientId == 0) throw new ApplicationException("Client সিলেক্ট করুন।");
                if (txtPeriod.Text.Trim() == "") throw new ApplicationException("বিল Period দিন।");
                if (BillItems.Rows.Count == 0) throw new ApplicationException("অন্তত একটি বিল আইটেম যোগ করুন।");

                DataTable tvp = BillItems.DefaultView.ToTable(false, "BillType_ID", "Description", "Qty", "Rate");
                DateTime billDate = ReadDate(txtBillDate.Text, "বিলের তারিখ"), dueDate = ReadDate(txtDueDate.Text, "শেষ তারিখ");

                using (SqlConnection con = Nexa_ERP.Security.BranchContext.OpenMaster())
                using (var cmd = new SqlCommand("dbo.sp_Billing_Bill_Save", con) { CommandType = CommandType.StoredProcedure })
                {
                    cmd.Parameters.AddWithValue("@Client_ID", clientId);
                    cmd.Parameters.AddWithValue("@Bill_Period", txtPeriod.Text.Trim());
                    cmd.Parameters.AddWithValue("@Bill_Date", billDate);
                    cmd.Parameters.AddWithValue("@Due_Date", dueDate);
                    cmd.Parameters.AddWithValue("@Remarks", txtRemarks.Text.Trim());
                    cmd.Parameters.AddWithValue("@Created_By", CurrentUserId);
                    SqlParameter p = cmd.Parameters.AddWithValue("@Items", tvp);
                    p.SqlDbType = SqlDbType.Structured;
                    p.TypeName = "dbo.BillItemType";
                    billId = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex) { Fail(ex); return; }

            // বিল সেভ হয়ে গেছে; পাঠাতে সমস্যা হলে Bill List থেকে আবার পাঠানো যাবে
            ViewState.Remove("Items");
            BindItems();
            txtRemarks.Text = "";
            ShowBalance();

            string result;
            try { result = BillingNotify.Send(billId, chkEmail.Checked, chkSms.Checked); }
            catch (Exception ex) { result = "পাঠানো যায়নি: " + Nexa_ERP.Security.ErrorHelper.Safe(ex); }
            Alert("বিল তৈরি হয়েছে। " + result);
        }
    }
}
