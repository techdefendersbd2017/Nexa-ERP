using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Web.Security;
using System.Web.UI.WebControls;
using Nexa_ERP.Connection;

namespace Nexa_ERP.SchoolManagementSystem.SmsManagement
{
    public partial class SendSms : Nexa_ERP.Security.SecurePage
    {
        private const string DefaultApiUrl = "https://api.sms.net.bd/sendsms";

        private readonly Database_SchoolConnection db = new Database_SchoolConnection();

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

        private static SqlParameter P(string name, object value) { return new SqlParameter(name, value); }

        private int ExamId
        {
            get { int n; return int.TryParse(ddlExam.SelectedValue, out n) ? n : 0; }
        }

        private bool IsFinal()
        {
            return Query("SELECT 1 FROM TB_ResultFinal WHERE Exam_ID=@e", P("@e", ExamId)).Rows.Count > 0;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            pnlMsg.Visible = false;
            if (IsPostBack) return;
            ddlClass.Items.Add(new ListItem("-- Select class --", "0"));
            foreach (DataRow r in Query("SELECT Class_ID,Class_Name FROM TB_ClassInformation WHERE Is_Active=1 ORDER BY Class_ID").Rows)
                ddlClass.Items.Add(new ListItem(r["Class_Name"].ToString(), r["Class_ID"].ToString()));
            ddlExam.Items.Add(new ListItem("-- Select examination --", "0"));
            LoadGrid();
        }

        protected void ddlClass_Changed(object sender, EventArgs e)
        {
            ddlExam.Items.Clear();
            ddlExam.Items.Add(new ListItem("-- Select examination --", "0"));
            foreach (DataRow r in Query("SELECT Exam_ID,Exam_Name,Academic_Year FROM TB_ExaminationInformation WHERE Class_ID=@c AND Is_Active=1 ORDER BY Academic_Year DESC,Exam_Date DESC",
                P("@c", int.Parse(ddlClass.SelectedValue))).Rows)
                ddlExam.Items.Add(new ListItem(r["Exam_Name"] + " - " + r["Academic_Year"], r["Exam_ID"].ToString()));
            LoadGrid();
        }

        protected void ddlExam_Changed(object sender, EventArgs e) { LoadGrid(); }

        private DataTable Students()
        {
            DataTable dt = Query(@"SELECT s.Student_ID,s.Roll_No,s.Student_Name,s.Mobile_No,c.Class_Name,e.Exam_Name,
                r.Total_Full,r.Total_Obtained,r.GPA,r.Grade,r.Result_Status,h.Status,
                (SELECT TOP 1 School_Name FROM TB_SchoolInformation WHERE Is_Active=1 ORDER BY School_Code DESC) AS School_Name
                FROM View_StudentResult r
                JOIN TB_StudentInformation s ON s.Student_ID=r.Student_ID
                JOIN TB_ExaminationInformation e ON e.Exam_ID=r.Exam_ID
                JOIN TB_ClassInformation c ON c.Class_ID=e.Class_ID
                OUTER APPLY (SELECT TOP 1 Status FROM TB_SmsHistory WHERE Exam_ID=r.Exam_ID AND Student_ID=r.Student_ID ORDER BY Sms_ID DESC) h
                WHERE r.Exam_ID=@e ORDER BY s.Section,s.Roll_No", P("@e", ExamId));
            dt.Columns.Add("Message", typeof(string));
            foreach (DataRow r in dt.Rows)
                if (r["Result_Status"].ToString() != "Incomplete")
                    r["Message"] = string.Format("Dear Guardian, Your child {0}, Roll: {1}, Class: {2}, has obtained {3:0.##} out of {4:0.##} in {5}. GPA: {6}, Grade: {7}, Result: {8}. - {9}",
                        r["Student_Name"], r["Roll_No"], r["Class_Name"], r["Total_Obtained"], r["Total_Full"],
                        r["Exam_Name"], r["GPA"], r["Grade"], r["Result_Status"], r["School_Name"]);
            return dt;
        }

        private void LoadGrid()
        {
            gv.DataSource = Students();
            gv.DataBind();
            bool final = ExamId > 0 && IsFinal();
            btnSaveFinalize.Enabled = ExamId > 0 && !final;
            btnSaveSend.Enabled = final;
        }

        protected void btnFinalize_Click(object sender, EventArgs e)
        {
            if (!EnsureAddOrEdit() || ExamId == 0) return;
            DataTable t = Students();
            if (t.Rows.Count == 0 || t.Select("Result_Status='Incomplete'").Length > 0)
            {
                ShowMessage("Cannot finalize: enter all marks first.", false);
                return;
            }
            Query("IF NOT EXISTS(SELECT 1 FROM TB_ResultFinal WHERE Exam_ID=@e) INSERT TB_ResultFinal(Exam_ID) VALUES(@e)", P("@e", ExamId));
            LoadGrid();
            ShowMessage("Result finalized. You can now send SMS.", true);
        }

        // 1) Web.config er AlphaSmsApiKey  2) SMS Gateway page er Active record
        private bool TryGetGateway(out string apiUrl, out string key)
        {
            apiUrl = (ConfigurationManager.AppSettings["AlphaSmsApiUrl"] ?? "").Trim();
            if (apiUrl == "") apiUrl = DefaultApiUrl;

            key = (ConfigurationManager.AppSettings["AlphaSmsApiKey"] ?? "").Trim();
            if (key != "") return true;

            // ekadhik Active record thakle je key ta pora jay seta nibe
            foreach (DataRow g in Query("SELECT Api_Url,Api_Key FROM TB_SmsGateway WHERE Is_Active=1").Rows)
            {
                string readKey = ReadStoredKey(Convert.ToString(g["Api_Key"]).Trim());
                if (readKey == null) continue;

                string url = Convert.ToString(g["Api_Url"]).Trim();
                if (url != "") apiUrl = url;
                key = readKey;
                return true;
            }
            return false;
        }

        private static string ReadStoredKey(string stored)
        {
            // database e sorasori (plain) Alpha SMS key rakha thakle
            if (Regex.IsMatch(stored, @"^[A-Za-z0-9]{40}$")) return stored;

            try
            {
                byte[] plain = MachineKey.Unprotect(Convert.FromBase64String(stored), "SmsApiKey");
                if (plain == null) return null;
                string key = Encoding.UTF8.GetString(plain).Trim();
                return key == "" ? null : key;
            }
            catch (FormatException) { return null; }
            catch (System.Security.Cryptography.CryptographicException) { return null; }
        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            if (!EnsureAddOrEdit() || !IsFinal()) return;

            List<int> ticked = new List<int>();
            foreach (GridViewRow row in gv.Rows)
                if (((CheckBox)row.FindControl("chk")).Checked) ticked.Add((int)gv.DataKeys[row.RowIndex].Value);
            if (ticked.Count == 0) { ShowMessage("অন্তত একজন শিক্ষার্থী টিক দিন।", false); return; }

            string apiUrl, key;
            if (!TryGetGateway(out apiUrl, out key))
            {
                ShowMessage("SMS পাঠানো যায়নি: SMS Gateway-এর API key পাওয়া যায়নি বা পড়া যাচ্ছে না। অ্যাডমিনকে জানান (Web.config-এ AlphaSmsApiKey দিন)।", false);
                return;
            }

            Server.ScriptTimeout = 900;
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            int sent = 0, failed = 0, skipped = 0, unknown = 0;
            string reason = "";
            foreach (DataRow r in Students().Rows)
            {
                if (!ticked.Contains((int)r["Student_ID"])) continue;
                string mobile = Regex.Replace(Convert.ToString(r["Mobile_No"]), @"\D", "");
                if (mobile.StartsWith("01")) mobile = "88" + mobile;
                if (r["Message"] == DBNull.Value) { skipped++; reason += " | Roll " + r["Roll_No"] + ": result incomplete"; continue; }
                if (!Regex.IsMatch(mobile, @"^8801[3-9]\d{8}$")) { skipped++; reason += " | Roll " + r["Roll_No"] + ": wrong or missing mobile number (" + r["Mobile_No"] + ")"; continue; }

                int smsId;
                try
                {
                    // age Pending save: unique index duplicate atkay
                    smsId = (int)Query("INSERT TB_SmsHistory(Exam_ID,Student_ID,Mobile_No,Message) VALUES(@e,@s,@m,@t); SELECT CAST(SCOPE_IDENTITY() AS int)",
                        P("@e", ExamId), P("@s", r["Student_ID"]), P("@m", mobile), P("@t", r["Message"])).Rows[0][0];
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 50000) { reason += " | " + ex.Message; break; }   // balance shesh
                    if (ex.Number != 2601 && ex.Number != 2627) throw;
                    skipped++;
                    reason += " | Roll " + r["Roll_No"] + ": SMS already Sent or Pending";
                    continue;
                }

                string status, error = "";
                try
                {
                    NameValueCollection data = new NameValueCollection();
                    data.Add("api_key", key);
                    data.Add("msg", r["Message"].ToString());
                    data.Add("to", mobile);
                    using (WebClient web = new WebClient())
                    {
                        string body = Encoding.UTF8.GetString(web.UploadValues(apiUrl, data));
                        Dictionary<string, object> json = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(body);
                        status = Convert.ToString(json["error"]) == "0" ? "Sent" : "Failed";
                        if (status == "Failed") error = Convert.ToString(json["msg"]);
                    }
                }
                catch (WebException ex)
                {
                    // gateway porjonto request pouchayni hole Failed (balance katbe na)
                    HttpWebResponse hr = ex.Response as HttpWebResponse;
                    bool notSent = ex.Status == WebExceptionStatus.NameResolutionFailure
                        || ex.Status == WebExceptionStatus.ProxyNameResolutionFailure
                        || ex.Status == WebExceptionStatus.ConnectFailure
                        || ex.Status == WebExceptionStatus.TrustFailure
                        || ex.Status == WebExceptionStatus.SecureChannelFailure
                        || (hr != null && (int)hr.StatusCode >= 400 && (int)hr.StatusCode < 500);
                    status = notSent ? "Failed" : "Pending";
                    error = Nexa_ERP.Security.ErrorHelper.Safe(ex);
                }
                catch (Exception ex)
                {
                    // gateway message peyeche kina jana nei, tai Pending thakbe
                    status = "Pending";
                    error = Nexa_ERP.Security.ErrorHelper.Safe(ex);
                }
                if (error.Length > 500) error = error.Substring(0, 500);
                if (error != "") reason += " | Roll " + r["Roll_No"] + ": " + error;
                Query("UPDATE TB_SmsHistory SET Status=@st,Error_Message=NULLIF(@er,N''),Updated_Date=GETDATE() WHERE Sms_ID=@id",
                    P("@st", status), P("@er", error), P("@id", smsId));
                if (status == "Sent") sent++; else if (status == "Failed") failed++; else unknown++;
            }
            LoadGrid();
            ShowMessage("Sent: " + sent + ", Failed: " + failed + ", Pending (unknown): " + unknown + ", Skipped: " + skipped + reason, failed + unknown == 0);
        }

        private void ShowMessage(string msg, bool success)
        {
            litMsg.Text = msg;
            pnlMsg.CssClass = success ? "alert alert-success py-2" : "alert alert-warning py-2";
            pnlMsg.Visible = true;
        }
    }
}
