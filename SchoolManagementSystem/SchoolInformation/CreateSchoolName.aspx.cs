using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using Nexa_ERP.Connection;

namespace Nexa_ERP.SchoolManagementSystem.SchoolInformation
{
    public partial class CreateSchoolName : Nexa_ERP.Security.SecurePage
    {
        private readonly Database_SchoolConnection db = new Database_SchoolConnection();

        protected void Page_Load(object sender, EventArgs e)
        {
            pnlMsg.Visible = false;
            if (!IsPostBack) LoadGrid();
        }

        private void LoadGrid()
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = db.openConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(
                "SELECT School_Code,School_Name,Mobile_No,EIIN_Code,Is_Active FROM TB_SchoolInformation ORDER BY School_Name", con))
            {
                da.Fill(dt);
            }
            gvSchool.DataSource = dt;
            gvSchool.DataBind();
        }

        protected void gvSchool_SelectedIndexChanged(object sender, EventArgs e)
        {
            using (SqlConnection con = db.openConnection())
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM TB_SchoolInformation WHERE School_Code=@code", con))
            {
                cmd.Parameters.AddWithValue("@code", gvSchool.SelectedDataKey.Value);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return;
                    hfSchoolCode.Value = r["School_Code"].ToString();
                    txtName.Text = r["School_Name"].ToString();
                    txtAddress.Text = r["School_Address"].ToString();
                    txtMobile.Text = r["Mobile_No"].ToString();
                    txtEmail.Text = r["Email"].ToString();
                    txtEiin.Text = r["EIIN_Code"].ToString();
                    chkActive.Checked = (bool)r["Is_Active"];
                    byte[] logo = r["School_Logo"] as byte[];
                    imgLogo.ImageUrl = logo == null ? "" :
                        "data:image/" + (logo[0] == 0x89 ? "png" : "jpeg") + ";base64," + Convert.ToBase64String(logo);
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int code = int.Parse(hfSchoolCode.Value);
            if (!EnsureSave(code == 0) || !Page.IsValid) return;

            byte[] logo = null;
            if (fuLogo.HasFile)
            {
                string ext = Path.GetExtension(fuLogo.FileName).ToLowerInvariant();
                byte[] b = fuLogo.FileBytes;
                bool isImage = b.Length > 3 && ((b[0] == 0x89 && b[1] == 0x50) || (b[0] == 0xFF && b[1] == 0xD8));
                if ((ext != ".jpg" && ext != ".jpeg" && ext != ".png") || !isImage || b.Length > 2 * 1024 * 1024)
                {
                    ShowMessage("Choose a JPG or PNG logo under 2 MB.", false);
                    return;
                }
                logo = b;
            }

            try
            {
                using (SqlConnection con = db.openConnection())
                using (SqlCommand cmd = new SqlCommand("Pro_SchoolInformation", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter pCode = cmd.Parameters.Add("@School_Code", SqlDbType.Int);
                    pCode.Direction = ParameterDirection.InputOutput;
                    pCode.Value = code;
                    cmd.Parameters.AddWithValue("@School_Name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@School_Address", txtAddress.Text.Trim());
                    cmd.Parameters.AddWithValue("@Mobile_No", txtMobile.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@EIIN_Code", txtEiin.Text.Trim());
                    cmd.Parameters.Add("@School_Logo", SqlDbType.VarBinary, -1).Value = (object)logo ?? DBNull.Value;
                    cmd.Parameters.AddWithValue("@Is_Active", chkActive.Checked);
                    cmd.ExecuteNonQuery();
                }
                Clear();
                ShowMessage(code == 0 ? "Saved successfully." : "Updated successfully.", true);
            }
            catch (SqlException ex)
            {
                ShowMessage(ex.Number == 2601 || ex.Number == 2627
                    ? "This school name or EIIN already exists." : "Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex), false);
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (!EnsureDelete()) return;
            if (hfSchoolCode.Value == "0") { ShowMessage("Select a school from the list first.", false); return; }

            string msg;
            bool ok;
            using (SqlConnection con = db.openConnection())
                ok = DeleteRecord(con, "TB_SchoolInformation", "School_Code", hfSchoolCode.Value, out msg);
            if (ok) Clear();
            ShowMessage(msg, ok);
        }

        protected void btnClear_Click(object sender, EventArgs e) { Clear(); }

        private void Clear()
        {
            hfSchoolCode.Value = "0";
            txtName.Text = txtAddress.Text = txtMobile.Text = txtEmail.Text = txtEiin.Text = "";
            chkActive.Checked = true;
            imgLogo.ImageUrl = "";
            gvSchool.SelectedIndex = -1;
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
