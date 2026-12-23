using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI.WebControls;
using Nexa_ERP.Connection;

namespace Nexa_ERP.SchoolManagementSystem.Result
{
    public partial class StudentResult : Nexa_ERP.Security.SecurePage
    {
        private readonly Database_SchoolConnection db = new Database_SchoolConnection();

        private DataSet Query(string sql, CommandType type, params SqlParameter[] p)
        {
            using (SqlConnection con = db.openConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.CommandType = type;
                cmd.Parameters.AddRange(p);
                DataSet ds = new DataSet();
                new SqlDataAdapter(cmd).Fill(ds);
                return ds;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            pnlMsg.Visible = false;
            if (IsPostBack) return;
            ddlClass.Items.Add(new ListItem("-- Select --", "0"));
            foreach (DataRow r in Query("SELECT Class_ID, Class_Name FROM TB_ClassInformation WHERE Is_Active=1 ORDER BY Class_ID", CommandType.Text).Tables[0].Rows)
                ddlClass.Items.Add(new ListItem(r["Class_Name"].ToString(), r["Class_ID"].ToString()));
            ddlExam.Items.Add(new ListItem("-- Select --", "0"));
        }

        protected void ddlClass_Changed(object sender, EventArgs e)
        {
            pnlSheet.Visible = false;
            ddlExam.Items.Clear();
            ddlExam.Items.Add(new ListItem("-- Select --", "0"));
            DataTable t = Query("SELECT Exam_ID, Exam_Name, Academic_Year FROM TB_ExaminationInformation WHERE Class_ID=@c AND Is_Active=1 ORDER BY Academic_Year DESC, Exam_Date DESC",
                CommandType.Text, new SqlParameter("@c", int.Parse(ddlClass.SelectedValue))).Tables[0];
            foreach (DataRow r in t.Rows)
                ddlExam.Items.Add(new ListItem(r["Exam_Name"] + " - " + r["Academic_Year"], r["Exam_ID"].ToString()));
        }

        protected void btnShow_Click(object sender, EventArgs e)
        {
            pnlSheet.Visible = false;
            int examId, no;
            if (!int.TryParse(ddlExam.SelectedValue, out examId) || examId <= 0 || !int.TryParse(txtNo.Text, out no) || no <= 0)
            {
                ShowMessage("Select a class and examination, then enter a valid number.");
                return;
            }

            // ddlBy value theke column thik hoy, user text SQL e jay na
            string column = ddlBy.SelectedValue == "ID" ? "Student_ID" : "Roll_No";
            DataTable found = Query("SELECT r.Student_ID FROM View_StudentResult r JOIN TB_StudentInformation s ON s.Student_ID=r.Student_ID WHERE r.Exam_ID=@e AND s." + column + "=@n AND (@s=N'' OR s.Section=@s)",
                CommandType.Text, new SqlParameter("@e", examId), new SqlParameter("@n", no),
                new SqlParameter("@s", txtSection.Text.Trim().ToUpper())).Tables[0];
            if (found.Rows.Count == 0) { ShowMessage("No student found for this examination."); return; }
            if (found.Rows.Count > 1) { ShowMessage("This roll exists in more than one section. Enter the section."); return; }

            DataSet ds = Query("Pro_StudentResult", CommandType.StoredProcedure,
                new SqlParameter("@Exam_ID", examId), new SqlParameter("@Student_ID", (int)found.Rows[0][0]));
            DataRow h = ds.Tables[0].Rows[0];
            ShowSchool();
            litExam.Text = h["Exam_Name"] + " - " + h["Academic_Year"];
            litStudent.Text = "<b>Name:</b> " + Enc(h["Student_Name"]) + " &nbsp; <b>Student ID:</b> " + h["Student_ID"] +
                "<br/><b>Class:</b> " + Enc(h["Class_Name"]) + " &nbsp; <b>Section:</b> " + Enc(h["Section"]) + " &nbsp; <b>Roll:</b> " + h["Roll_No"];
            gvSubjects.DataSource = ds.Tables[1];
            gvSubjects.DataBind();

            string total = "Total full marks: " + h["Total_Full"];
            if (h["Result_Status"].ToString() == "Incomplete")
                total += "<br/>Result: Incomplete (some marks are not entered)";
            else
                total += "<br/>Total obtained: " + h["Total_Obtained"] + "<br/>Percentage: " + h["Percentage"] +
                    "%<br/>GPA: " + h["GPA"] + " &nbsp; Grade: " + Enc(h["Grade"]) + " &nbsp; Result: " + h["Result_Status"];
            litTotal.Text = total;
            pnlSheet.Visible = true;
        }

        private void ShowSchool()
        {
            DataTable t = Query("SELECT TOP 1 School_Name, School_Address, School_Logo FROM TB_SchoolInformation WHERE Is_Active=1 ORDER BY School_Code DESC", CommandType.Text).Tables[0];
            imgLogo.Visible = false;
            if (t.Rows.Count == 0) return;
            litSchool.Text = t.Rows[0]["School_Name"].ToString();
            litAddress.Text = t.Rows[0]["School_Address"].ToString();
            byte[] logo = t.Rows[0]["School_Logo"] as byte[];
            if (logo == null || logo.Length < 4) return;
            string mime = logo[0] == 0x89 ? "image/png" : "image/jpeg";
            imgLogo.ImageUrl = "data:" + mime + ";base64," + Convert.ToBase64String(logo);
            imgLogo.Visible = true;
        }

        private static string Enc(object value)
        {
            return HttpUtility.HtmlEncode(Convert.ToString(value));
        }

        private void ShowMessage(string message)
        {
            litMsg.Text = HttpUtility.HtmlEncode(message);
            pnlMsg.Visible = true;
        }
    }
}
