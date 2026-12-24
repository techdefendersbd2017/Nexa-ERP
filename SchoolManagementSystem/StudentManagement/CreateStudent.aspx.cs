using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Web.UI.WebControls;
using Nexa_ERP.Connection;

namespace Nexa_ERP.SchoolManagementSystem.StudentManagement
{
    public partial class CreateStudent : Nexa_ERP.Security.SecurePage
    {
        private readonly Database_SchoolConnection db = new Database_SchoolConnection();

        protected void Page_Load(object sender, EventArgs e)
        {
            pnlMsg.Visible = false;
            if (!IsPostBack) Clear();   // Clear() নিজেই ড্রপডাউন ও গ্রিড লোড করে
        }

        // ---------- helpers ----------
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

        // DataBind() ব্যবহার না করে হাতে আইটেম যোগ করা হয়, যাতে আগের SelectedValue নিয়ে error না হয়
        private static void Fill(DropDownList ddl, DataTable dt, string text, string value, string first)
        {
            ddl.Items.Clear();
            ddl.ClearSelection();
            ddl.Items.Add(new ListItem(first, ""));
            foreach (DataRow r in dt.Rows)
                ddl.Items.Add(new ListItem(r[text].ToString(), r[value].ToString()));
        }

        private void BindFormClasses()
        {
            Fill(ddlClass, Query("SELECT Class_ID,Class_Name FROM TB_ClassInformation WHERE Is_Active=1 ORDER BY Class_Code"),
                 "Class_Name", "Class_ID", "-- Select class --");
        }

        private void BindFilters()
        {
            string cls = ddlFilterClass.SelectedValue, sec = ddlFilterSection.SelectedValue;
            Fill(ddlFilterClass, Query("SELECT Class_ID,Class_Name FROM TB_ClassInformation ORDER BY Class_Code"),
                 "Class_Name", "Class_ID", "All classes");
            Fill(ddlFilterSection, Query("SELECT DISTINCT Section FROM TB_StudentInformation ORDER BY Section"),
                 "Section", "Section", "All sections");
            if (ddlFilterClass.Items.FindByValue(cls) != null) ddlFilterClass.SelectedValue = cls;
            if (ddlFilterSection.Items.FindByValue(sec) != null) ddlFilterSection.SelectedValue = sec;
        }

        // ---------- list, search, filter, paging ----------
        private string FilterWhere()
        {
            string w = " WHERE 1=1";
            if (txtSearch.Text.Trim() != "")
                w += " AND (s.Student_Name LIKE @q OR s.Admission_No LIKE @q OR s.Mobile_No LIKE @q)";
            if (ddlFilterClass.SelectedValue != "") w += " AND s.Class_ID=@cls";
            if (ddlFilterSection.SelectedValue != "") w += " AND s.Section=@sec";
            return w;
        }

        private List<SqlParameter> FilterParams()
        {
            var p = new List<SqlParameter>();
            string q = txtSearch.Text.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
            if (q != "") p.Add(new SqlParameter("@q", "%" + q + "%"));
            if (ddlFilterClass.SelectedValue != "") p.Add(new SqlParameter("@cls", int.Parse(ddlFilterClass.SelectedValue)));
            if (ddlFilterSection.SelectedValue != "") p.Add(new SqlParameter("@sec", ddlFilterSection.SelectedValue));
            return p;
        }

        private void LoadGrid()
        {
            string where = FilterWhere();
            int total = (int)Query("SELECT COUNT(*) FROM TB_StudentInformation s" + where, FilterParams().ToArray()).Rows[0][0];

            int size = gvStudent.PageSize;
            if (gvStudent.PageIndex > 0 && gvStudent.PageIndex * size >= total)
                gvStudent.PageIndex = Math.Max(0, (total - 1) / size);

            var p = FilterParams();
            p.Add(new SqlParameter("@off", gvStudent.PageIndex * size));
            p.Add(new SqlParameter("@size", size));
            gvStudent.VirtualItemCount = total;
            gvStudent.DataSource = Query(
                @"SELECT s.Student_ID,s.Admission_No,s.Student_Name,c.Class_Name,s.Section,s.Roll_No,s.Mobile_No,s.Is_Active
                  FROM TB_StudentInformation s JOIN TB_ClassInformation c ON c.Class_ID=s.Class_ID" + where +
                @" ORDER BY c.Class_Code,s.Section,s.Roll_No OFFSET @off ROWS FETCH NEXT @size ROWS ONLY", p.ToArray());
            gvStudent.DataBind();
        }

        protected void Filter_Changed(object sender, EventArgs e) { gvStudent.PageIndex = 0; LoadGrid(); }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlFilterClass.SelectedIndex = 0;
            ddlFilterSection.SelectedIndex = 0;
            gvStudent.PageIndex = 0;
            LoadGrid();
        }

        protected void gvStudent_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvStudent.PageIndex = e.NewPageIndex;
            LoadGrid();
        }

        // ---------- select ----------
        protected void gvStudent_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = (int)gvStudent.SelectedDataKey.Value;
            DataTable dt = Query("SELECT * FROM TB_StudentInformation WHERE Student_ID=@id", new SqlParameter("@id", id));
            if (dt.Rows.Count == 0) return;
            DataRow r = dt.Rows[0];

            hfStudentId.Value = id.ToString();
            txtAdmNo.Text = r["Admission_No"].ToString();
            txtName.Text = r["Student_Name"].ToString();
            txtFather.Text = r["Father_Name"].ToString();
            txtMother.Text = r["Mother_Name"].ToString();
            txtDob.Text = ((DateTime)r["Date_Of_Birth"]).ToString("yyyy-MM-dd");
            ddlGender.SelectedValue = r["Gender"].ToString();
            string cid = r["Class_ID"].ToString();
            if (ddlClass.Items.FindByValue(cid) == null)   // ক্লাসটি পরে Inactive হলেও দেখাবে
                ddlClass.Items.Add(new ListItem(Query("SELECT Class_Name FROM TB_ClassInformation WHERE Class_ID=@c",
                    new SqlParameter("@c", cid)).Rows[0][0].ToString(), cid));
            ddlClass.SelectedValue = cid;
            txtSection.Text = r["Section"].ToString();
            txtRoll.Text = r["Roll_No"].ToString();
            txtMobile.Text = r["Mobile_No"].ToString();
            txtAddress.Text = r["Address"].ToString();
            txtAdmDate.Text = ((DateTime)r["Admission_Date"]).ToString("yyyy-MM-dd");
            chkActive.Checked = (bool)r["Is_Active"];
            byte[] photo = r["Photo"] as byte[];
            imgPhoto.ImageUrl = photo == null ? "" :
                "data:image/" + (photo[0] == 0x89 ? "png" : "jpeg") + ";base64," + Convert.ToBase64String(photo);
        }

        // ---------- save ----------
        protected void btnSave_Click(object sender, EventArgs e)
        {
            int id = int.Parse(hfStudentId.Value);
            if (!EnsureSave(id == 0) || !Page.IsValid) return;

            DateTime dob, adm;
            if (!DateTime.TryParseExact(txtDob.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dob) ||
                !DateTime.TryParseExact(txtAdmDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out adm))
            { ShowMessage("Enter valid dates.", false); return; }
            if (dob >= DateTime.Today) { ShowMessage("Date of birth must be in the past.", false); return; }
            if (adm < dob) { ShowMessage("Admission date cannot be before the date of birth.", false); return; }

            byte[] photo = null;
            if (fuPhoto.HasFile)
            {
                string ext = Path.GetExtension(fuPhoto.FileName).ToLowerInvariant();
                byte[] b = fuPhoto.FileBytes;
                bool isImage = b.Length > 3 && ((b[0] == 0x89 && b[1] == 0x50) || (b[0] == 0xFF && b[1] == 0xD8));
                if ((ext != ".jpg" && ext != ".jpeg" && ext != ".png") || !isImage || b.Length > 1024 * 1024)
                { ShowMessage("Choose a JPG or PNG photo under 1 MB.", false); return; }
                photo = b;
            }

            try
            {
                using (SqlConnection con = db.openConnection())
                using (SqlCommand cmd = new SqlCommand("Pro_StudentInformation", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter pId = cmd.Parameters.Add("@Student_ID", SqlDbType.Int);
                    pId.Direction = ParameterDirection.InputOutput;
                    pId.Value = id;
                    cmd.Parameters.AddWithValue("@Admission_No", txtAdmNo.Text.Trim());
                    cmd.Parameters.AddWithValue("@Student_Name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Father_Name", txtFather.Text.Trim());
                    cmd.Parameters.AddWithValue("@Mother_Name", txtMother.Text.Trim());
                    cmd.Parameters.Add("@Date_Of_Birth", SqlDbType.Date).Value = dob;
                    cmd.Parameters.AddWithValue("@Gender", ddlGender.SelectedValue);
                    cmd.Parameters.AddWithValue("@Class_ID", int.Parse(ddlClass.SelectedValue));
                    cmd.Parameters.AddWithValue("@Section", txtSection.Text.Trim().ToUpperInvariant());
                    cmd.Parameters.AddWithValue("@Roll_No", int.Parse(txtRoll.Text));
                    cmd.Parameters.AddWithValue("@Mobile_No", txtMobile.Text.Trim());
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());
                    cmd.Parameters.Add("@Photo", SqlDbType.VarBinary, -1).Value = (object)photo ?? DBNull.Value;
                    cmd.Parameters.Add("@Admission_Date", SqlDbType.Date).Value = adm;
                    cmd.Parameters.AddWithValue("@Is_Active", chkActive.Checked);
                    cmd.ExecuteNonQuery();
                }
                Clear();
                ShowMessage(id == 0 ? "Student added successfully." : "Student updated successfully.", true);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                    ShowMessage(ex.Message.Contains("UQ_Student_Admission")
                        ? "This student ID / admission number already exists."
                        : "This roll number is already used in the same class and section.", false);
                else ShowMessage("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex), false);
            }
        }

        // ---------- delete / clear ----------
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (!EnsureDelete()) return;
            if (hfStudentId.Value == "0") { ShowMessage("Select a student from the list first.", false); return; }

            string msg;
            bool ok;
            using (SqlConnection con = db.openConnection())
                ok = DeleteRecord(con, "TB_StudentInformation", "Student_ID", hfStudentId.Value, out msg);
            if (ok) Clear();
            ShowMessage(msg, ok);
        }

        protected void btnClear_Click(object sender, EventArgs e) { Clear(); }

        private void Clear()
        {
            hfStudentId.Value = "0";
            txtAdmNo.Text = txtName.Text = txtFather.Text = txtMother.Text = txtDob.Text = "";
            txtSection.Text = txtRoll.Text = txtMobile.Text = txtAddress.Text = "";
            txtAdmDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            ddlGender.SelectedIndex = 0;
            BindFormClasses();
            chkActive.Checked = true;
            imgPhoto.ImageUrl = "";
            gvStudent.SelectedIndex = -1;
            BindFilters();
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
