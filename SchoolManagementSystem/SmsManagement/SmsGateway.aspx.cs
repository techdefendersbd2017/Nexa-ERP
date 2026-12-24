using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;   // reference: System.Web.Extensions
using System.Web.Security;
using Nexa_ERP.Connection;

namespace Nexa_ERP.SchoolManagementSystem.SmsManagement
{
    public partial class SmsGateway : Nexa_ERP.Security.SecurePage
    {
        private readonly Database_SchoolConnection db = new Database_SchoolConnection();
        private const string Purpose = "SmsApiKey";

        protected void Page_Load(object sender, EventArgs e)
        {
            pnlMsg.Visible = false;
            if (IsPostBack) return;
            ClearForm();
            LoadGrid();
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
            gv.DataSource = Query("SELECT Gateway_ID,Provider_Name,Api_Url,Sender_ID,Is_Active FROM TB_SmsGateway ORDER BY Provider_Name");
            gv.DataBind();
        }

        private DataRow Find(int id)
        {
            DataTable dt = Query("SELECT * FROM TB_SmsGateway WHERE Gateway_ID=@id", new SqlParameter("@id", id));
            return dt.Rows.Count == 0 ? null : dt.Rows[0];
        }

        protected void gv_Selected(object sender, EventArgs e)
        {
            DataRow r = Find((int)gv.SelectedDataKey.Value);
            if (r == null) return;
            hfId.Value = r["Gateway_ID"].ToString();
            txtName.Text = r["Provider_Name"].ToString();
            txtUrl.Text = r["Api_Url"].ToString();
            txtSender.Text = r["Sender_ID"].ToString();
            chkActive.Checked = (bool)r["Is_Active"];
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int id = int.Parse(hfId.Value);
            if (!EnsureSave(id == 0)) return;

            string name = txtName.Text.Trim(), url = txtUrl.Text.Trim(), key = txtKey.Text.Trim();
            Uri uri;
            if (name == "" || !Uri.TryCreate(url, UriKind.Absolute, out uri) || uri.Scheme != Uri.UriSchemeHttps)
            {
                ShowMessage("Enter a provider name and an https API URL.", false);
                return;
            }
            // URL bodlale key abar dite hobe, jate saved key onno server e na jay
            DataRow old = id == 0 ? null : Find(id);
            if (key == "" && (old == null || old["Api_Url"].ToString() != url))
            {
                ShowMessage("Enter the API key (required for a new gateway or a changed URL).", false);
                return;
            }

            try
            {
                using (SqlConnection con = db.openConnection())
                using (SqlCommand cmd = new SqlCommand("Pro_SmsGateway", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter pid = cmd.Parameters.Add("@Gateway_ID", SqlDbType.Int);
                    pid.Direction = ParameterDirection.InputOutput;
                    pid.Value = id;
                    cmd.Parameters.AddWithValue("@Provider_Name", name);
                    cmd.Parameters.AddWithValue("@Api_Url", url);
                    cmd.Parameters.AddWithValue("@Api_Key", key == "" ? "" : Convert.ToBase64String(MachineKey.Protect(Encoding.UTF8.GetBytes(key), Purpose)));
                    cmd.Parameters.AddWithValue("@Sender_ID", txtSender.Text.Trim());
                    cmd.Parameters.AddWithValue("@Is_Active", chkActive.Checked);
                    cmd.ExecuteNonQuery();
                }
                ClearForm();
                LoadGrid();
                ShowMessage("Gateway saved.", true);
            }
            catch (SqlException ex)
            {
                ShowMessage(ex.Number == 2627 || ex.Number == 2601 ? "This provider name already exists." : "Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex), false);
            }
        }

        protected void btnClear_Click(object sender, EventArgs e) { ClearForm(); }

        private void ClearForm()
        {
            hfId.Value = "0";
            txtName.Text = "Alpha SMS";
            txtUrl.Text = "https://api.sms.net.bd/sendsms";
            txtSender.Text = "";
            chkActive.Checked = true;
            gv.SelectedIndex = -1;
        }

        protected void btnBalance_Click(object sender, EventArgs e)
        {
            if (!EnsureAddOrEdit()) return;
            DataRow r = Find(int.Parse(hfId.Value));
            if (r == null) { ShowMessage("Click Edit on a saved gateway first.", false); return; }
            try
            {
                string key = Encoding.UTF8.GetString(MachineKey.Unprotect(Convert.FromBase64String(r["Api_Key"].ToString()), Purpose));
                // Alpha SMS er balance endpoint, send URL er host theke
                string url = new Uri(new Uri(r["Api_Url"].ToString()), "/user/balance/").ToString() + "?api_key=" + Uri.EscapeDataString(key);
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
                req.Timeout = 15000;
                using (WebResponse res = req.GetResponse())
                using (StreamReader reader = new StreamReader(res.GetResponseStream()))
                {
                    Dictionary<string, object> json = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(reader.ReadToEnd());
                    if (Convert.ToString(json["error"]) == "0")
                        ShowMessage("Balance: " + ((Dictionary<string, object>)json["data"])["balance"] + " Tk", true);
                    else
                        ShowMessage("Gateway error: " + json["msg"], false);
                }
            }
            catch (System.Security.Cryptography.CryptographicException)
            {
                ShowMessage("The saved key cannot be read on this server. Enter it again and save.", false);
            }
            catch (WebException ex)
            {
                ShowMessage("Could not connect: " + ex.Status, false);
            }
            catch (Exception)
            {
                ShowMessage("Unexpected response from the gateway.", false);
            }
        }

        private void ShowMessage(string msg, bool success)
        {
            litMsg.Text = msg;
            pnlMsg.CssClass = success ? "alert alert-success py-2" : "alert alert-danger py-2";
            pnlMsg.Visible = true;
        }
    }
}
