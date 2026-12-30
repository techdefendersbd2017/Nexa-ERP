using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.ERPConfiguration.BillingSystem
{
    public partial class BillType : BillingPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ApplyButtonPermissions(btnSave, null);
            if (!IsPostBack) LoadGrid();
        }

        private void LoadGrid()
        {
            gvTypes.DataSource = BillingData.Table("SELECT * FROM dbo.Bill_Type ORDER BY Type_Name");
            gvTypes.DataBind();
        }

        private void Clear()
        {
            hfTypeId.Value = "0";
            txtName.Text = "";
            txtRate.Text = "0";
            chkActive.Checked = true;
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(hfTypeId.Value);
            if (!EnsureSave(id == 0)) return;
            try
            {
                BillingData.Proc("dbo.usp_BillType_Save",
                    BillingData.P("@BillType_ID", id),
                    BillingData.P("@Type_Name", txtName.Text.Trim()),
                    BillingData.P("@Default_Rate", ReadMoney(txtRate.Text, "Rate")),
                    BillingData.P("@Is_Active", chkActive.Checked));
                Clear();
                LoadGrid();
                Alert("Save Successfully!");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601) Alert("এই নামের বিল টাইপ আগে থেকেই আছে।");
                else Fail(ex);
            }
            catch (Exception ex) { Fail(ex); }
        }

        protected void gvTypes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Pick") return;
            int id = (int)gvTypes.DataKeys[Convert.ToInt32(e.CommandArgument)].Value;
            DataTable dt = BillingData.Table("SELECT * FROM dbo.Bill_Type WHERE BillType_ID=@I", BillingData.P("@I", id));
            if (dt.Rows.Count == 0) return;
            hfTypeId.Value = id.ToString();
            txtName.Text = Convert.ToString(dt.Rows[0]["Type_Name"]);
            txtRate.Text = Convert.ToString(dt.Rows[0]["Default_Rate"]);
            chkActive.Checked = Convert.ToBoolean(dt.Rows[0]["Is_Active"]);
        }
    }
}
