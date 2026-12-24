using Nexa_ERP.Connection;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.Procurement
{
    public partial class SupplierSetup : Nexa_ERP.Security.SecurePage
    {
        // প্রতিবার নতুন object, কারণ using শেষে Dispose হলে পুরনো connection এর ConnectionString মুছে যায়
        private static SqlConnection OpenDb()
        {
            return new DatabaseConnectionMerchandising().openConnection();
        }

        private string MyUserId
        {
            get { return Session["UserId"] != null ? Session["UserId"].ToString().Trim() : ""; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (MyUserId.Length == 0)
            {
                Deny("Session expired. Please log in again.");
                return;
            }

            // শুধু Purchase Manager এই পেজ ব্যবহার করতে পারবে
            bool allowed;
            try { allowed = IsPurchaseManager(); }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                Deny("Database connection failed. Please try again or contact the administrator.");
                return;
            }

            if (!allowed)
            {
                Deny("Access denied. Only a Purchase Manager can manage Suppliers.");
                return;
            }
            if (IsPostBack) return;

            LoadCurrency();
            LoadList();
        }

        private void Deny(string message)
        {
            Response.Write("<div style='padding:20px;font-family:sans-serif;color:#991b1b'>" + HttpUtility.HtmlEncode(message) + "</div>");
            Response.End();
        }

        // User এর নিজের সারি থাকলে সেটাই চূড়ান্ত, না থাকলে Role এর সারি
        private bool IsPurchaseManager()
        {
            int roleId;
            bool hasRole = int.TryParse(Convert.ToString(Session["RoleId"]), out roleId);

            using (SqlConnection con = OpenDb())
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT TOP 1 IsActive FROM dbo.PurchaseManager
                  WHERE  UserId = @U OR RoleId = @R
                  ORDER BY CASE WHEN UserId IS NOT NULL THEN 0 ELSE 1 END", con))
            {
                cmd.Parameters.Add("@U", SqlDbType.NVarChar, 50).Value = MyUserId;
                cmd.Parameters.Add("@R", SqlDbType.Int).Value = hasRole ? (object)roleId : DBNull.Value;
                object active = cmd.ExecuteScalar();
                return active != null && Convert.ToBoolean(active);
            }
        }

        private void LoadCurrency()
        {
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand("SELECT CurrencyId, CurrencyName FROM dbo.vw_PO_Currency ORDER BY CurrencyName", con))
                {
                    ddlCurrency.DataSource = Fill(cmd);
                    ddlCurrency.DataTextField = "CurrencyName";
                    ddlCurrency.DataValueField = "CurrencyId";
                    ddlCurrency.DataBind();
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
            ddlCurrency.Items.Insert(0, new ListItem("--Select Currency--", ""));
        }

        private void LoadList()
        {
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT TOP 500 SupplierId, SupplierCode, SupplierName, ContactPerson, Mobile, Email, City, BinNo, IsActive
                      FROM   dbo.Supplier
                      WHERE  @S = N''
                          OR CHARINDEX(@S, SupplierName) > 0
                          OR CHARINDEX(@S, SupplierCode) > 0
                          OR CHARINDEX(@S, Mobile) > 0
                      ORDER BY SupplierId DESC", con))
                {
                    cmd.Parameters.Add("@S", SqlDbType.NVarChar, 100).Value = txtSearch.Text.Trim();
                    ListView1.DataSource = Fill(cmd);
                    ListView1.DataBind();
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
        }

        protected void btnSearch_Click(object sender, EventArgs e) { LoadList(); }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string __sid = (hfSupplierId.Value ?? "").Trim();
            if (!EnsureSave(__sid == "" || __sid == "0")) return;

            int id, creditDays = 0, currencyId;
            int.TryParse(hfSupplierId.Value, out id);

            if (txtName.Text.Trim().Length == 0) { ShowAlert("Supplier Name is required."); return; }
            if (txtMobile.Text.Trim().Length == 0) { ShowAlert("Mobile is required."); return; }
            string email = txtEmail.Text.Trim();
            if (email.Length > 0 && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) { ShowAlert("Invalid Email."); return; }
            if (!Regex.IsMatch(txtMobile.Text.Trim(), @"^\+?[0-9][0-9 \-]{5,28}$")) { ShowAlert("Invalid Mobile number."); return; }
            string days = txtCreditDays.Text.Trim();
            if (days.Length > 0 && (!int.TryParse(days, out creditDays) || creditDays < 0)) { ShowAlert("Credit Days must be 0 or more."); return; }

            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand(
                    id > 0
                    ? @"UPDATE dbo.Supplier
                        SET      SupplierName = @SupplierName,
                                 ContactPerson = @ContactPerson,
                                 Designation = @Designation,
                                 Mobile = @Mobile,
                                 Phone = @Phone,
                                 Email = @Email,
                                 Website = @Website,
                                 Address = @Address,
                                 City = @City,
                                 Country = @Country,
                                 TradeLicenseNo = @TradeLicenseNo,
                                 BinNo = @BinNo,
                                 TinNo = @TinNo,
                                 PaymentTerms = @PaymentTerms,
                                 BankName = @BankName,
                                 BankBranch = @BankBranch,
                                 AccountName = @AccountName,
                                 AccountNo = @AccountNo,
                                 RoutingNo = @RoutingNo,
                                 SwiftCode = @SwiftCode,
                                 Remarks = @Remarks,
                                 CreditDays = @CreditDays,
                                 CurrencyId = @CurrencyId,
                                 IsActive = @IsActive,
                                 UpdatedBy = @By, UpdatedDate = GETDATE()
                        WHERE  SupplierId = @Id"
                    : @"INSERT dbo.Supplier (SupplierName, ContactPerson, Designation, Mobile, Phone, Email, Website, Address, City, Country, TradeLicenseNo, BinNo, TinNo, PaymentTerms, BankName, BankBranch, AccountName, AccountNo, RoutingNo, SwiftCode, Remarks, CreditDays, CurrencyId, IsActive, CreatedBy)
                        VALUES (@SupplierName, @ContactPerson, @Designation, @Mobile, @Phone, @Email, @Website, @Address, @City, @Country, @TradeLicenseNo, @BinNo, @TinNo, @PaymentTerms, @BankName, @BankBranch, @AccountName, @AccountNo, @RoutingNo, @SwiftCode, @Remarks, @CreditDays, @CurrencyId, @IsActive, @By)", con))
                {
                    cmd.Parameters.Add("@SupplierName", SqlDbType.NVarChar, 200).Value = txtName.Text.Trim();
                    cmd.Parameters.Add("@ContactPerson", SqlDbType.NVarChar, 100).Value = Optional(txtContact);
                    cmd.Parameters.Add("@Designation", SqlDbType.NVarChar, 100).Value = Optional(txtDesignation);
                    cmd.Parameters.Add("@Mobile", SqlDbType.NVarChar, 30).Value = txtMobile.Text.Trim();
                    cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 30).Value = Optional(txtPhone);
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = Optional(txtEmail);
                    cmd.Parameters.Add("@Website", SqlDbType.NVarChar, 150).Value = Optional(txtWebsite);
                    cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 500).Value = Optional(txtAddress);
                    cmd.Parameters.Add("@City", SqlDbType.NVarChar, 100).Value = Optional(txtCity);
                    cmd.Parameters.Add("@Country", SqlDbType.NVarChar, 100).Value = Optional(txtCountry);
                    cmd.Parameters.Add("@TradeLicenseNo", SqlDbType.NVarChar, 50).Value = Optional(txtTradeLicense);
                    cmd.Parameters.Add("@BinNo", SqlDbType.NVarChar, 50).Value = Optional(txtBin);
                    cmd.Parameters.Add("@TinNo", SqlDbType.NVarChar, 50).Value = Optional(txtTin);
                    cmd.Parameters.Add("@PaymentTerms", SqlDbType.NVarChar, 200).Value = Optional(txtPaymentTerms);
                    cmd.Parameters.Add("@BankName", SqlDbType.NVarChar, 150).Value = Optional(txtBankName);
                    cmd.Parameters.Add("@BankBranch", SqlDbType.NVarChar, 150).Value = Optional(txtBankBranch);
                    cmd.Parameters.Add("@AccountName", SqlDbType.NVarChar, 150).Value = Optional(txtAccountName);
                    cmd.Parameters.Add("@AccountNo", SqlDbType.NVarChar, 50).Value = Optional(txtAccountNo);
                    cmd.Parameters.Add("@RoutingNo", SqlDbType.NVarChar, 30).Value = Optional(txtRouting);
                    cmd.Parameters.Add("@SwiftCode", SqlDbType.NVarChar, 30).Value = Optional(txtSwift);
                    cmd.Parameters.Add("@Remarks", SqlDbType.NVarChar, 500).Value = Optional(txtRemarks);
                    cmd.Parameters.Add("@CreditDays", SqlDbType.Int).Value = creditDays;
                    cmd.Parameters.Add("@CurrencyId", SqlDbType.Int).Value =
                        int.TryParse(ddlCurrency.SelectedValue, out currencyId) ? (object)currencyId : DBNull.Value;
                    cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = chkActive.Checked;
                    cmd.Parameters.Add("@By", SqlDbType.NVarChar, 50).Value = MyUserId;
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                    if (cmd.ExecuteNonQuery() == 0) { ShowAlert("Supplier not found."); return; }
                }
            }
            catch (SqlException ex)
            {
                // 2627 / 2601 = একই নামের Supplier আগে থেকেই আছে
                ShowAlert(ex.Number == 2627 || ex.Number == 2601 ? "This Supplier Name already exists." : Nexa_ERP.Security.ErrorHelper.Safe(ex));
                return;
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); return; }

            ClearForm();
            LoadList();
            ShowAlert(id > 0 ? "Supplier updated." : "Supplier saved.");
        }

        protected void btnClear_Click(object sender, EventArgs e) { ClearForm(); }

        protected void ListView1_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;
            if (e.CommandName == "DelS") { DeleteSupplier(id); return; }
            if (e.CommandName != "EditS") return;

            try
            {
                DataTable dt;
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Supplier WHERE SupplierId = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    dt = Fill(cmd);
                }
                if (dt.Rows.Count == 0) { ShowAlert("Supplier not found."); return; }

                DataRow r = dt.Rows[0];
                ClearForm();
                hfSupplierId.Value = id.ToString();
                txtName.Text = Convert.ToString(r["SupplierName"]);
                txtContact.Text = Convert.ToString(r["ContactPerson"]);
                txtDesignation.Text = Convert.ToString(r["Designation"]);
                txtMobile.Text = Convert.ToString(r["Mobile"]);
                txtPhone.Text = Convert.ToString(r["Phone"]);
                txtEmail.Text = Convert.ToString(r["Email"]);
                txtWebsite.Text = Convert.ToString(r["Website"]);
                txtAddress.Text = Convert.ToString(r["Address"]);
                txtCity.Text = Convert.ToString(r["City"]);
                txtCountry.Text = Convert.ToString(r["Country"]);
                txtTradeLicense.Text = Convert.ToString(r["TradeLicenseNo"]);
                txtBin.Text = Convert.ToString(r["BinNo"]);
                txtTin.Text = Convert.ToString(r["TinNo"]);
                txtPaymentTerms.Text = Convert.ToString(r["PaymentTerms"]);
                txtBankName.Text = Convert.ToString(r["BankName"]);
                txtBankBranch.Text = Convert.ToString(r["BankBranch"]);
                txtAccountName.Text = Convert.ToString(r["AccountName"]);
                txtAccountNo.Text = Convert.ToString(r["AccountNo"]);
                txtRouting.Text = Convert.ToString(r["RoutingNo"]);
                txtSwift.Text = Convert.ToString(r["SwiftCode"]);
                txtRemarks.Text = Convert.ToString(r["Remarks"]);
                txtCreditDays.Text = Convert.ToString(r["CreditDays"]);
                string currency = Convert.ToString(r["CurrencyId"]);
                if (currency.Length > 0)
                {
                    // Currency টি Inactive হলেও Update এর সময় যেন মুছে না যায়
                    if (ddlCurrency.Items.FindByValue(currency) == null)
                        ddlCurrency.Items.Add(new ListItem(GetCurrencyName(currency), currency));
                    ddlCurrency.SelectedValue = currency;
                }
                chkActive.Checked = Convert.ToBoolean(r["IsActive"]);
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
        }

        private void ClearForm()
        {
            hfSupplierId.Value = string.Empty;
            txtName.Text = string.Empty;
            txtContact.Text = string.Empty;
            txtDesignation.Text = string.Empty;
            txtMobile.Text = string.Empty;
            txtPhone.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtWebsite.Text = string.Empty;
            txtAddress.Text = string.Empty;
            txtCity.Text = string.Empty;
            txtCountry.Text = string.Empty;
            txtTradeLicense.Text = string.Empty;
            txtBin.Text = string.Empty;
            txtTin.Text = string.Empty;
            txtPaymentTerms.Text = string.Empty;
            txtBankName.Text = string.Empty;
            txtBankBranch.Text = string.Empty;
            txtAccountName.Text = string.Empty;
            txtAccountNo.Text = string.Empty;
            txtRouting.Text = string.Empty;
            txtSwift.Text = string.Empty;
            txtRemarks.Text = string.Empty;
            txtCreditDays.Text = "0";
            ddlCurrency.SelectedIndex = 0;
            chkActive.Checked = true;
        }

        private string GetCurrencyName(string currencyId)
        {
            using (SqlConnection con = OpenDb())
            using (SqlCommand cmd = new SqlCommand("SELECT CurrencyName FROM dbo.Currency WHERE CurrencyId = @Id", con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = int.Parse(currencyId);
                string name = Convert.ToString(cmd.ExecuteScalar());
                return (name.Length > 0 ? name : currencyId) + " (Inactive)";
            }
        }

        private static DataTable Fill(SqlCommand cmd)
        {
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // ফাঁকা ঘর ডাটাবেসে NULL হিসেবে যাবে
        private static object Optional(TextBox box)
        {
            string text = box.Text.Trim();
            return text.Length == 0 ? (object)DBNull.Value : text;
        }

        private void ShowAlert(string message)
        {
            string safe = HttpUtility.JavaScriptStringEncode(message ?? string.Empty);
            ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), "alert('" + safe + "');", true);
        }

        // Delete: কোনো PO/Requisition ইত্যাদিতে ব্যবহৃত Supplier মুছবে না
        private void DeleteSupplier(int id)
        {
            if (!EnsureDelete()) return;

            SqlConnection __c = null;
            try
            {
                __c = OpenDb();
                string __msg;
                bool __ok = DeleteRecord(__c, "dbo.Supplier", "SupplierId", id.ToString(), out __msg);
                if (__c.State != ConnectionState.Closed) __c.Close();
                if (__ok)
                {
                    ClearForm();
                    LoadList();
                }
                Alert(__msg);
            }
            catch (Exception ex)
            {
                Alert("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
            finally
            {
                if (__c != null && __c.State != ConnectionState.Closed) __c.Close();
            }
        }
    }
}
