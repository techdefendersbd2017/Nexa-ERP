using Nexa_ERP.Connection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.HRMPayroll.HRConfiguration.PayrollSetting
{
    public partial class CreateSalaryBreakdownPolicy : System.Web.UI.Page
    {
        PayrollDB conn = new PayrollDB();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) Run(LoadGrid);
        }

        void Run(Action work)
        {
            try { work(); }
            catch (Exception ex) { Alert("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
        }

        void Alert(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                "alert('" + HttpUtility.JavaScriptStringEncode(message) + "');", true);
        }

        SqlConnection Open()
        {
            SqlConnection con = conn.openConnection();
            if (con.State != ConnectionState.Open) con.Open();
            return con;
        }

        DataTable Query(string sql, string code = null)
        {
            var dt = new DataTable();
            using (SqlConnection con = Open())
            using (var cmd = new SqlCommand(sql, con))
            {
                if (code != null) cmd.Parameters.AddWithValue("@code", code);
                using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
            }
            return dt;
        }

        void LoadGrid()
        {
            gvSalaryPolicy.DataSource = Query("SELECT * FROM Brackdown_Policy ORDER BY Brackdown_Code");
            gvSalaryPolicy.DataBind();
        }

        protected void gvSalaryPolicy_SelectedIndexChanged(object sender, EventArgs e)
        {
            Run(() =>
            {
                string code = Convert.ToString(gvSalaryPolicy.SelectedDataKey.Value);
                DataTable dt = Query("SELECT * FROM Brackdown_Policy WHERE Brackdown_Code=@code", code);
                if (dt.Rows.Count == 0) return;

                // কলামের ক্রম ডেস্কটপ ফর্মের মতো
                DataRow r = dt.Rows[0];
                hfPolicyId.Value = code;
                txtPolicyName.Text = r[1].ToString();
                Select(ddlPolicyType, r[2]);
                txtBasicPercent.Text = Number(r[3]);
                txtHouseRentPercent.Text = Number(r[4]);
                txtMedicalPercent.Text = Number(r[5]);
                txtFoodAllowance.Text = Number(r[6]);
                txtConveyancePercent.Text = Number(r[7]);
                Select(ddlOTRate, r[8]);
                Select(ddlAbsentDeduction, r[9]);
                txtDays.Text = r[10].ToString();
                chkIsActive.Checked = dt.Columns.Count > 11 && r[11] != DBNull.Value && Convert.ToBoolean(r[11]);
                btnSave.Text = "Update";
            });
        }

        // ডাটাবেজে তালিকার বাইরের মান থাকলে সেটিও দেখাবে
        static void Select(DropDownList ddl, object value)
        {
            string v = Convert.ToString(value).Trim();
            if (ddl.Items.FindByValue(v) == null) ddl.Items.Add(new ListItem(v, v));
            ddl.SelectedValue = v;
        }

        static string Number(object value)
        {
            return value == DBNull.Value ? "" : Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (txtPolicyName.Text.Trim() == "" || ddlPolicyType.SelectedValue == "" ||
                ddlAbsentDeduction.SelectedValue == "" || ddlOTRate.SelectedValue == "")
            {
                Alert("Name, Breakdown Type, Absent Deduction ও OT Rate দিন।");
                return;
            }

            var values = new Dictionary<string, string>
            {
                { "@Brackdown_Code", hfPolicyId.Value == "" ? "0" : hfPolicyId.Value },
                { "@Brackdown_Name", txtPolicyName.Text.Trim() },
                { "@Brackdown_Type", ddlPolicyType.SelectedValue },
                { "@Basic_Salary", txtBasicPercent.Text.Trim() },
                { "@Hous_Rant", txtHouseRentPercent.Text.Trim() },
                { "@Medical_Allowance", txtMedicalPercent.Text.Trim() },
                { "@Food_Allowance", txtFoodAllowance.Text.Trim() },
                { "@Transport_allowance", txtConveyancePercent.Text.Trim() },
                { "@absent_Deduction", ddlAbsentDeduction.SelectedValue },
                { "@ot_Rate", ddlOTRate.SelectedValue },
                { "@Days", txtDays.Text.Trim() },
                { "@IsActive", chkIsActive.Checked ? "True" : "False" }
            };

            Run(() =>
            {
                using (SqlConnection con = Open())
                using (var cmd = new SqlCommand("Pro_Brackdown_Policy", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    // প্রোসিডিউরে যে প্যারামিটার আছে শুধু সেগুলোতে মান যাবে
                    SqlCommandBuilder.DeriveParameters(cmd);

                    var missing = new List<string>();
                    foreach (var item in values)
                    {
                        if (!cmd.Parameters.Contains(item.Key))
                        {
                            if (item.Key != "@IsActive") missing.Add(item.Key);
                            continue;
                        }
                        SqlParameter p = cmd.Parameters[item.Key];
                        if (item.Value == "") p.Value = DBNull.Value;
                        else if (p.SqlDbType == SqlDbType.Bit) p.Value = item.Value == "True" || item.Value == "1";
                        else p.Value = item.Value;
                    }

                    // কোনো ফিল্ড বাদ পড়লে অসম্পূর্ণ ডাটা সেভ না করে থামবে
                    if (missing.Count > 0)
                    {
                        Alert("Pro_Brackdown_Policy তে এই প্যারামিটার নেই: " + string.Join(", ", missing));
                        return;
                    }

                    cmd.ExecuteNonQuery();
                }

                Alert(hfPolicyId.Value == "" ? "Save Successful" : "Update Successful");
                ClearForm();
                LoadGrid();
            });
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            ClearForm();
            Run(LoadGrid);
        }

        void ClearForm()
        {
            hfPolicyId.Value = "";
            txtPolicyName.Text = txtBasicPercent.Text = txtHouseRentPercent.Text = "";
            txtMedicalPercent.Text = txtFoodAllowance.Text = txtConveyancePercent.Text = txtDays.Text = "";
            ddlPolicyType.SelectedIndex = ddlAbsentDeduction.SelectedIndex = ddlOTRate.SelectedIndex = 0;
            chkIsActive.Checked = true;
            gvSalaryPolicy.SelectedIndex = -1;
            btnSave.Text = "Save";
        }
    }
}