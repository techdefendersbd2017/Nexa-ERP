using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Nexa_ERP.Connection;

namespace Nexa_ERP.SchoolManagementSystem.SubjectManagement
{
    public partial class CreateSubject : Nexa_ERP.Security.SecurePage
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

        private void BindClasses(int subjectId)
        {
            gvClassMarks.DataSource = Query(@"
                SELECT c.Class_ID, c.Class_Name,
                       CAST(CASE WHEN m.Class_ID IS NULL THEN 0 ELSE 1 END AS BIT) AS Selected,
                       ISNULL(m.Full_Marks,100) AS Full_Marks, ISNULL(m.Pass_Marks,33) AS Pass_Marks
                FROM TB_ClassInformation c
                LEFT JOIN TB_ClassSubject m ON m.Class_ID=c.Class_ID AND m.Subject_ID=@id
                WHERE c.Is_Active=1 OR m.Class_ID IS NOT NULL
                ORDER BY c.Class_Code", new SqlParameter("@id", subjectId));
            gvClassMarks.DataBind();
        }

        private void LoadGrid()
        {
            gvSubject.DataSource = Query(@"
                SELECT s.Subject_ID, s.Subject_Code, s.Subject_Name, s.Is_Active,
                  STUFF((SELECT ', ' + c.Class_Name + ' (' + CONVERT(VARCHAR(10),m.Full_Marks) + '/' + CONVERT(VARCHAR(10),m.Pass_Marks) + ')'
                         FROM TB_ClassSubject m JOIN TB_ClassInformation c ON c.Class_ID=m.Class_ID
                         WHERE m.Subject_ID=s.Subject_ID ORDER BY c.Class_Code
                         FOR XML PATH(''), TYPE).value('.','NVARCHAR(MAX)'), 1, 2, '') AS Classes
                FROM TB_SubjectInformation s ORDER BY s.Subject_Code");
            gvSubject.DataBind();
        }

        protected void gvSubject_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = (int)gvSubject.SelectedDataKey.Value;
            DataTable dt = Query("SELECT * FROM TB_SubjectInformation WHERE Subject_ID=@id", new SqlParameter("@id", id));
            if (dt.Rows.Count == 0) return;
            hfSubjectId.Value = id.ToString();
            txtName.Text = dt.Rows[0]["Subject_Name"].ToString();
            txtCode.Text = dt.Rows[0]["Subject_Code"].ToString();
            chkActive.Checked = (bool)dt.Rows[0]["Is_Active"];
            BindClasses(id);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int id = int.Parse(hfSubjectId.Value);
            if (!EnsureSave(id == 0) || !Page.IsValid) return;
            string name = txtName.Text.Trim(), code = txtCode.Text.Trim();
            if (name == "" || code == "") return;

            // টিক দেওয়া ক্লাসগুলোর মার্কস যাচাই: { Class_ID, Full, Pass }
            var rows = new List<Tuple<int, decimal, decimal>>();
            foreach (GridViewRow row in gvClassMarks.Rows)
            {
                if (!((CheckBox)row.FindControl("chk")).Checked) continue;
                decimal full, pass;
                if (!decimal.TryParse(((TextBox)row.FindControl("txtFull")).Text, out full) ||
                    !decimal.TryParse(((TextBox)row.FindControl("txtPass")).Text, out pass) ||
                    full <= 0 || full > 999 || pass < 0 || pass > full)
                {
                    ShowMessage("Full marks must be 1 to 999, and pass marks cannot exceed full marks.", false);
                    return;
                }
                rows.Add(Tuple.Create((int)gvClassMarks.DataKeys[row.RowIndex].Value, full, pass));
            }
            if (rows.Count == 0) { ShowMessage("Assign at least one class.", false); return; }

            try
            {
                using (SqlConnection con = db.openConnection())
                using (SqlTransaction tx = con.BeginTransaction())   // error হলে সব rollback হবে
                {
                    int subjectId;
                    using (SqlCommand cmd = new SqlCommand("Pro_SubjectInformation", con, tx))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlParameter pId = cmd.Parameters.Add("@Subject_ID", SqlDbType.Int);
                        pId.Direction = ParameterDirection.InputOutput;
                        pId.Value = id;
                        cmd.Parameters.AddWithValue("@Subject_Name", name);
                        cmd.Parameters.AddWithValue("@Subject_Code", code);
                        cmd.Parameters.AddWithValue("@Is_Active", chkActive.Checked);
                        cmd.ExecuteNonQuery();
                        subjectId = (int)pId.Value;
                    }
                    DbExec(con, tx, "DELETE FROM TB_ClassSubject WHERE Subject_ID=@id", subjectId);
                    foreach (var x in rows)
                        using (SqlCommand cmd = new SqlCommand(
                            "INSERT TB_ClassSubject(Subject_ID,Class_ID,Full_Marks,Pass_Marks) VALUES(@s,@c,@f,@p)", con, tx))
                        {
                            cmd.Parameters.AddWithValue("@s", subjectId);
                            cmd.Parameters.AddWithValue("@c", x.Item1);
                            cmd.Parameters.AddWithValue("@f", x.Item2);
                            cmd.Parameters.AddWithValue("@p", x.Item3);
                            cmd.ExecuteNonQuery();
                        }
                    tx.Commit();
                }
                Clear();
                ShowMessage(id == 0 ? "Saved successfully." : "Updated successfully.", true);
            }
            catch (SqlException ex)
            {
                ShowMessage(ex.Number == 2601 || ex.Number == 2627
                    ? "This subject name or code already exists." : "Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex), false);
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (!EnsureDelete()) return;
            if (hfSubjectId.Value == "0") { ShowMessage("Select a subject from the list first.", false); return; }

            string msg;
            bool ok;
            using (SqlConnection con = db.openConnection())
                ok = DeleteRecord(con, "TB_SubjectInformation", "Subject_ID", hfSubjectId.Value, out msg, "TB_ClassSubject");
            if (ok) Clear();
            ShowMessage(msg, ok);
        }

        protected void btnClear_Click(object sender, EventArgs e) { Clear(); }

        private void Clear()
        {
            hfSubjectId.Value = "0";
            txtName.Text = txtCode.Text = "";
            chkActive.Checked = true;
            gvSubject.SelectedIndex = -1;
            BindClasses(0);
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
