using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI.WebControls;
using Nexa_ERP.Connection;

namespace Nexa_ERP.SchoolManagementSystem.ExaminationManagement
{
    public partial class MarksEntry : Nexa_ERP.Security.SecurePage
    {
        private readonly Database_SchoolConnection db = new Database_SchoolConnection();

        protected void Page_Load(object sender, EventArgs e)
        {
            pnlMsg.Visible = false;
            if (IsPostBack) return;
            BindYears();
            BindClasses();
            BindExams();
            BindSections();
            BindSubjects();
            LoadGrid();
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

        // DataBind() ব্যবহার না করে হাতে আইটেম যোগ করা হয় (SelectedValue error এড়াতে)
        private static void Fill(DropDownList ddl, DataTable dt, string text, string value, string first)
        {
            ddl.Items.Clear();
            ddl.ClearSelection();
            if (first != null) ddl.Items.Add(new ListItem(first, ""));
            foreach (DataRow r in dt.Rows)
                ddl.Items.Add(new ListItem(r[text].ToString(), r[value].ToString()));
        }

        private static int ToInt(string s)
        {
            int n;
            return int.TryParse(s, out n) ? n : 0;
        }

        // ---------- cascading dropdowns: Year, Class -> Exam; Class -> Section, Subject ----------
        private void BindYears()
        {
            Fill(ddlYear, Query("SELECT DISTINCT Academic_Year FROM TB_ExaminationInformation WHERE Is_Active=1 ORDER BY Academic_Year DESC"),
                 "Academic_Year", "Academic_Year", null);
            string cur = DateTime.Today.Year.ToString();
            if (ddlYear.Items.FindByValue(cur) != null) ddlYear.SelectedValue = cur;
        }

        private void BindClasses()
        {
            Fill(ddlClass, Query("SELECT Class_ID,Class_Name FROM TB_ClassInformation WHERE Is_Active=1 ORDER BY Class_Code"),
                 "Class_Name", "Class_ID", "-- Select class --");
        }

        private void BindExams()
        {
            DataTable dt = new DataTable();
            if (ddlYear.SelectedValue != "" && ddlClass.SelectedValue != "")
                dt = Query("SELECT Exam_ID,Exam_Name FROM TB_ExaminationInformation WHERE Academic_Year=@y AND Class_ID=@c AND Is_Active=1 ORDER BY Exam_Date",
                    new SqlParameter("@y", ToInt(ddlYear.SelectedValue)), new SqlParameter("@c", ToInt(ddlClass.SelectedValue)));
            Fill(ddlExam, dt, "Exam_Name", "Exam_ID", "-- Select examination --");
        }

        private void BindSections()
        {
            DataTable dt = new DataTable();
            if (ddlClass.SelectedValue != "")
                dt = Query("SELECT DISTINCT Section FROM TB_StudentInformation WHERE Class_ID=@c AND Is_Active=1 ORDER BY Section",
                    new SqlParameter("@c", ToInt(ddlClass.SelectedValue)));
            Fill(ddlSection, dt, "Section", "Section", "-- Select section --");
        }

        private void BindSubjects()
        {
            DataTable dt = new DataTable();
            if (ddlClass.SelectedValue != "")
                dt = Query(@"SELECT s.Subject_ID,s.Subject_Name FROM TB_ClassSubject cs
                             JOIN TB_SubjectInformation s ON s.Subject_ID=cs.Subject_ID
                             WHERE cs.Class_ID=@c AND s.Is_Active=1 ORDER BY s.Subject_Code",
                    new SqlParameter("@c", ToInt(ddlClass.SelectedValue)));
            Fill(ddlSubject, dt, "Subject_Name", "Subject_ID", "-- Select subject --");
        }

        protected void Year_Changed(object sender, EventArgs e) { BindExams(); LoadGrid(); }

        protected void Class_Changed(object sender, EventArgs e)
        {
            BindExams();
            BindSections();
            BindSubjects();
            LoadGrid();
        }

        protected void Selector_Changed(object sender, EventArgs e) { LoadGrid(); }

        // ---------- student list with saved marks ----------
        private void LoadGrid()
        {
            lblInfo.Text = "";
            pnlGrid.Visible = false;
            if (ddlExam.SelectedValue == "" || ddlSection.SelectedValue == "" || ddlSubject.SelectedValue == "")
            {
                lblInfo.Text = "Select year, class, examination, section and subject to load the students.";
                return;
            }

            DataTable dt = Query(@"
                SELECT s.Student_ID,s.Roll_No,s.Student_Name,cs.Full_Marks,cs.Pass_Marks,m.Obtained_Marks,m.Remarks
                FROM TB_StudentInformation s
                JOIN TB_ClassSubject cs ON cs.Class_ID=s.Class_ID AND cs.Subject_ID=@sub
                LEFT JOIN TB_ExaminationMarks m ON m.Student_ID=s.Student_ID AND m.Exam_ID=@exam AND m.Subject_ID=@sub
                WHERE s.Class_ID=@cls AND s.Section=@sec AND s.Is_Active=1
                ORDER BY s.Roll_No",
                new SqlParameter("@sub", ToInt(ddlSubject.SelectedValue)),
                new SqlParameter("@exam", ToInt(ddlExam.SelectedValue)),
                new SqlParameter("@cls", ToInt(ddlClass.SelectedValue)),
                new SqlParameter("@sec", ddlSection.SelectedValue));

            if (dt.Rows.Count == 0)
            {
                lblInfo.Text = "No active students found in this class and section.";
                return;
            }

            int entered = 0;
            foreach (DataRow r in dt.Rows) if (r["Obtained_Marks"] != DBNull.Value) entered++;
            lblSummary.Text = "Marks entered: " + entered + " of " + dt.Rows.Count + " students";
            gvMarks.DataSource = dt;
            gvMarks.DataBind();
            pnlGrid.Visible = true;
        }

        protected void gvMarks_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            DataRowView drv = (DataRowView)e.Row.DataItem;
            string full = Convert.ToDecimal(drv["Full_Marks"]).ToString(CultureInfo.InvariantCulture);
            string pass = Convert.ToDecimal(drv["Pass_Marks"]).ToString(CultureInfo.InvariantCulture);

            TextBox t = (TextBox)e.Row.FindControl("txtObt");
            t.Attributes["data-full"] = full;
            t.Attributes["data-pass"] = pass;
            t.Attributes["min"] = "0";
            t.Attributes["max"] = full;
            t.Attributes["step"] = "0.01";
            if (drv["Obtained_Marks"] != DBNull.Value)
                t.Text = Convert.ToDecimal(drv["Obtained_Marks"]).ToString("0.##", CultureInfo.InvariantCulture);

            ((TextBox)e.Row.FindControl("txtRemarks")).Text = drv["Remarks"].ToString();
        }

        // ---------- save all ----------
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!EnsureAddOrEdit()) return;

            int examId = ToInt(ddlExam.SelectedValue), subjectId = ToInt(ddlSubject.SelectedValue), classId = ToInt(ddlClass.SelectedValue);
            if (examId == 0 || subjectId == 0 || classId == 0 || ddlSection.SelectedValue == "") return;

            // Full/Pass মার্কস সার্ভার থেকেই নেওয়া হয়; পরীক্ষা, ক্লাস ও বিষয় মিলছে কি না যাচাই
            DataTable cs = Query(@"SELECT cs.Full_Marks,cs.Pass_Marks FROM TB_ClassSubject cs
                                   JOIN TB_ExaminationInformation x ON x.Class_ID=cs.Class_ID
                                   WHERE x.Exam_ID=@e AND x.Class_ID=@c AND x.Is_Active=1 AND cs.Subject_ID=@s",
                new SqlParameter("@e", examId), new SqlParameter("@c", classId), new SqlParameter("@s", subjectId));
            if (cs.Rows.Count == 0) { ShowMessage("The examination, class and subject do not match. Reload the page.", false); return; }
            decimal full = (decimal)cs.Rows[0]["Full_Marks"], pass = (decimal)cs.Rows[0]["Pass_Marks"];

            HashSet<int> valid = new HashSet<int>();
            foreach (DataRow r in Query("SELECT Student_ID FROM TB_StudentInformation WHERE Class_ID=@c AND Section=@sec AND Is_Active=1",
                new SqlParameter("@c", classId), new SqlParameter("@sec", ddlSection.SelectedValue)).Rows)
                valid.Add((int)r["Student_ID"]);

            List<string> errors = new List<string>();
            List<object[]> entries = new List<object[]>();   // { Student_ID, marks, remarks }
            foreach (GridViewRow row in gvMarks.Rows)
            {
                string text = ((TextBox)row.FindControl("txtObt")).Text.Trim();
                if (text == "") continue;
                int studentId = (int)gvMarks.DataKeys[row.RowIndex].Value;
                if (!valid.Contains(studentId)) continue;

                decimal v;
                if (!decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out v) || v < 0 || v > full)
                {
                    errors.Add(row.Cells[0].Text);
                    continue;
                }
                entries.Add(new object[] { studentId, v, ((TextBox)row.FindControl("txtRemarks")).Text.Trim() });
            }

            if (errors.Count > 0)
            {
                ShowMessage("Marks must be between 0 and " + full.ToString("0.##") + ". Check roll: " + string.Join(", ", errors.ToArray()) + ". Nothing was saved.", false);
                return;
            }
            if (entries.Count == 0) { ShowMessage("No marks entered.", false); return; }

            try
            {
                using (SqlConnection con = db.openConnection())
                using (SqlTransaction tx = con.BeginTransaction())   // সবাই একসাথে সেভ হবে, না হলে কেউ না
                {
                    foreach (object[] x in entries)
                    {
                        using (SqlCommand cmd = new SqlCommand("Pro_ExaminationMarks", con, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@Exam_ID", examId);
                            cmd.Parameters.AddWithValue("@Subject_ID", subjectId);
                            cmd.Parameters.AddWithValue("@Student_ID", (int)x[0]);
                            cmd.Parameters.Add("@Obtained_Marks", SqlDbType.Decimal).Value = (decimal)x[1];
                            cmd.Parameters["@Obtained_Marks"].Precision = 5; cmd.Parameters["@Obtained_Marks"].Scale = 2;
                            cmd.Parameters.Add("@Full_Marks", SqlDbType.Decimal).Value = full;
                            cmd.Parameters["@Full_Marks"].Precision = 5; cmd.Parameters["@Full_Marks"].Scale = 2;
                            cmd.Parameters.Add("@Pass_Marks", SqlDbType.Decimal).Value = pass;
                            cmd.Parameters["@Pass_Marks"].Precision = 5; cmd.Parameters["@Pass_Marks"].Scale = 2;
                            cmd.Parameters.AddWithValue("@Remarks", (string)x[2]);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    tx.Commit();
                }
                LoadGrid();
                ShowMessage("Marks saved for " + entries.Count + " student(s).", true);
            }
            catch (SqlException ex)
            {
                ShowMessage("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex), false);
            }
        }

        private void ShowMessage(string msg, bool success)
        {
            lblMsg.Text = Server.HtmlEncode(msg);
            pnlMsg.CssClass = success ? "alert alert-success py-2" : "alert alert-danger py-2";
            pnlMsg.Visible = true;
        }
    }
}
