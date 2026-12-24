using System;
using System.Data;
using System.Data.SqlClient;
using Nexa_ERP.Connection;

namespace Nexa_ERP.SchoolManagementSystem.ClassManagement
{
    public partial class CreateClass : Nexa_ERP.Security.SecurePage
    {
        private readonly Database_SchoolConnection db = new Database_SchoolConnection();

        protected void Page_Load(object sender, EventArgs e)
        {
            pnlMsg.Visible = false;
            if (!IsPostBack) LoadGrid();
        }

        private DataTable Query(string sql, params SqlParameter[] p)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = db.openConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                da.SelectCommand.Parameters.AddRange(p);
                da.Fill(dt);
            }
            return dt;
        }

        private void LoadGrid()
        {
            gvClass.DataSource = Query("SELECT Class_ID,Class_Code,Class_Name,Is_Active FROM TB_ClassInformation ORDER BY Class_Code");
            gvClass.DataBind();
        }

        protected void gvClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = Query("SELECT * FROM TB_ClassInformation WHERE Class_ID=@id",
                new SqlParameter("@id", gvClass.SelectedDataKey.Value));
            if (dt.Rows.Count == 0) return;
            DataRow r = dt.Rows[0];
            hfClassId.Value = r["Class_ID"].ToString();
            txtName.Text = r["Class_Name"].ToString();
            txtCode.Text = r["Class_Code"].ToString();
            chkActive.Checked = (bool)r["Is_Active"];
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int id = int.Parse(hfClassId.Value);
            if (!EnsureSave(id == 0) || !Page.IsValid) return;
            if (txtName.Text.Trim() == "" || txtCode.Text.Trim() == "") return;

            try
            {
                using (SqlConnection con = db.openConnection())
                using (SqlCommand cmd = new SqlCommand("Pro_ClassInformation", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Class_ID", id);
                    cmd.Parameters.AddWithValue("@Class_Name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Class_Code", txtCode.Text.Trim());
                    cmd.Parameters.AddWithValue("@Is_Active", chkActive.Checked);
                    cmd.ExecuteNonQuery();
                }
                Clear();
                ShowMessage(id == 0 ? "Saved successfully." : "Updated successfully.", true);
            }
            catch (SqlException ex)
            {
                ShowMessage(ex.Number == 2601 || ex.Number == 2627
                    ? "This class name or code already exists." : "Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex), false);
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (!EnsureDelete()) return;
            if (hfClassId.Value == "0") { ShowMessage("Select a class from the list first.", false); return; }

            string msg;
            bool ok;
            using (SqlConnection con = db.openConnection())
                ok = DeleteRecord(con, "TB_ClassInformation", "Class_ID", hfClassId.Value, out msg);
            if (ok) Clear();
            ShowMessage(msg, ok);
        }

        protected void btnClear_Click(object sender, EventArgs e) { Clear(); }

        private void Clear()
        {
            hfClassId.Value = "0";
            txtName.Text = txtCode.Text = "";
            chkActive.Checked = true;
            gvClass.SelectedIndex = -1;
            LoadGrid();
        }

        private void ShowMessage(string msg, bool success)
        {
            lblMsg.Text = Server.HtmlEncode(msg);
            pnlMsg.CssClass = success ? "alert alert-success py-2" : "alert alert-danger py-2";
            pnlMsg.Visible = true;
        }
    }
}
