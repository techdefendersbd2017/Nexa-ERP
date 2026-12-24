using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI.WebControls;
using Nexa_ERP.Connection;

namespace Nexa_ERP.SchoolManagementSystem.ExaminationManagement
{
    public partial class CreateExamination : Nexa_ERP.Security.SecurePage
    {
        private readonly Database_SchoolConnection db = new Database_SchoolConnection();

        protected void Page_Load(object sender, EventArgs e)
        {
            pnlMsg.Visible = false;
            if (!IsPostBack) Clear();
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

        private void BindYears()
        {
            ddlYear.Items.Clear();
            ddlYear.ClearSelection();
            int y = DateTime.Today.Year;
            for (int i = y + 1; i >= y - 3; i--) ddlYear.Items.Add(new ListItem(i.ToString(), i.ToString()));
            ddlYear.SelectedValue = y.ToString();
        }

        private void BindClasses()
        {
            ddlClass.Items.Clear();
            ddlClass.ClearSelection();
            ddlClass.Items.Add(new ListItem("-- Select class --", ""));
            foreach (DataRow r in Query("SELECT Class_ID,Class_Name FROM TB_ClassInformation WHERE Is_Active=1 ORDER BY Class_Code").Rows)
                ddlClass.Items.Add(new ListItem(r["Class_Name"].ToString(), r["Class_ID"].ToString()));
        }

        private void LoadGrid()
        {
            gvExam.DataSource = Query(@"
                SELECT x.Exam_ID,x.Academic_Year,x.Exam_Name,c.Class_Name,x.Exam_Date,x.Remarks,x.Is_Active
                FROM TB_ExaminationInformation x JOIN TB_ClassInformation c ON c.Class_ID=x.Class_ID
                ORDER BY x.Academic_Year DESC, x.Exam_Date DESC, c.Class_Code");
            gvExam.DataBind();
        }

        protected void gvExam_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = (int)gvExam.SelectedDataKey.Value;
            DataTable dt = Query("SELECT * FROM TB_ExaminationInformation WHERE Exam_ID=@id", new SqlParameter("@id", id));
            if (dt.Rows.Count == 0) return;
            DataRow r = dt.Rows[0];

            hfExamId.Value = id.ToString();
            chkAll.Checked = false;
            txtName.Text = r["Exam_Name"].ToString();
            string y = r["Academic_Year"].ToString();
            if (ddlYear.Items.FindByValue(y) == null) ddlYear.Items.Add(new ListItem(y, y));
            ddlYear.SelectedValue = y;
            string cid = r["Class_ID"].ToString();
            if (ddlClass.Items.FindByValue(cid) == null)   // ক্লাস পরে Inactive হলেও দেখাবে
                ddlClass.Items.Add(new ListItem(Query("SELECT Class_Name FROM TB_ClassInformation WHERE Class_ID=@c",
                    new SqlParameter("@c", cid)).Rows[0][0].ToString(), cid));
            ddlClass.SelectedValue = cid;
            txtDate.Text = ((DateTime)r["Exam_Date"]).ToString("yyyy-MM-dd");
            txtRemarks.Text = r["Remarks"].ToString();
            chkActive.Checked = (bool)r["Is_Active"];
        }

        private int SaveExam(SqlConnection con, SqlTransaction tx, int id, int classId, DateTime date)
        {
            using (SqlCommand cmd = new SqlCommand("Pro_ExaminationInformation", con, tx))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter pId = cmd.Parameters.Add("@Exam_ID", SqlDbType.Int);
                pId.Direction = ParameterDirection.InputOutput;
                pId.Value = id;
                cmd.Parameters.AddWithValue("@Exam_Name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@Academic_Year", int.Parse(ddlYear.SelectedValue));
                cmd.Parameters.AddWithValue("@Class_ID", classId);
                cmd.Parameters.Add("@Exam_Date", SqlDbType.Date).Value = date;
                cmd.Parameters.AddWithValue("@Remarks", txtRemarks.Text.Trim());
                cmd.Parameters.AddWithValue("@Is_Active", chkActive.Checked);
                cmd.ExecuteNonQuery();
                return (int)pId.Value;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int id = int.Parse(hfExamId.Value);
            if (!EnsureSave(id == 0) || !Page.IsValid) return;

            DateTime date;
            if (!DateTime.TryParseExact(txtDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            { ShowMessage("Enter a valid examination date.", false); return; }

            bool all = id == 0 && chkAll.Checked;
            if (!all && ddlClass.SelectedValue == "") { ShowMessage("Select a class.", false); return; }

            try
            {
                if (all)
                {
                    int added = 0, skipped = 0;
                    using (SqlConnection con = db.openConnection())
                    using (SqlTransaction tx = con.BeginTransaction())
                    {
                        foreach (DataRow c in Query("SELECT Class_ID FROM TB_ClassInformation WHERE Is_Active=1").Rows)
                        {
                            int classId = (int)c["Class_ID"];
                            using (SqlCommand chk = new SqlCommand(
                                "SELECT COUNT(1) FROM TB_ExaminationInformation WHERE Academic_Year=@y AND Class_ID=@c AND Exam_Name=@n", con, tx))
                            {
                                chk.Parameters.AddWithValue("@y", int.Parse(ddlYear.SelectedValue));
                                chk.Parameters.AddWithValue("@c", classId);
                                chk.Parameters.AddWithValue("@n", txtName.Text.Trim());
                                if ((int)chk.ExecuteScalar() > 0) { skipped++; continue; }
                            }
                            SaveExam(con, tx, 0, classId, date);
                            added++;
                        }
                        tx.Commit();
                    }
                    Clear();
                    ShowMessage("Created for " + added + " class(es)" + (skipped > 0 ? "; " + skipped + " already existed." : "."), true);
                }
                else
                {
                    using (SqlConnection con = db.openConnection())
                        SaveExam(con, null, id, int.Parse(ddlClass.SelectedValue), date);
                    Clear();
                    ShowMessage(id == 0 ? "Saved successfully." : "Updated successfully.", true);
                }
            }
            catch (SqlException ex)
            {
                ShowMessage(ex.Number == 2601 || ex.Number == 2627
                    ? "This examination already exists for the same class and year." : "Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex), false);
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (!EnsureDelete()) return;
            if (hfExamId.Value == "0") { ShowMessage("Select an examination from the list first.", false); return; }

            string msg;
            bool ok;
            using (SqlConnection con = db.openConnection())
                ok = DeleteRecord(con, "TB_ExaminationInformation", "Exam_ID", hfExamId.Value, out msg);
            if (ok) Clear();
            ShowMessage(msg, ok);
        }

        protected void btnClear_Click(object sender, EventArgs e) { Clear(); }

        private void Clear()
        {
            hfExamId.Value = "0";
            txtName.Text = txtRemarks.Text = "";
            txtDate.Text = "";
            chkAll.Checked = false;
            chkActive.Checked = true;
            BindYears();
            BindClasses();
            gvExam.SelectedIndex = -1;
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
