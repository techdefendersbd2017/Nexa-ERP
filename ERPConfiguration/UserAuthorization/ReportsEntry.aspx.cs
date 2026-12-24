using Nexa_ERP.Connection;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.ERPConfiguration.UserAuthorization
{
    public partial class ReportsEntry : Nexa_ERP.Security.SecurePage
    {
        Database_Connection conn = new Database_Connection();

        long SelectedReportId
        {
            get { long id; return long.TryParse(hfReportID.Value, out id) ? id : 0; }
            set { hfReportID.Value = value.ToString(); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            ApplyButtonPermissions(btnSave, null);
            if (!IsPostBack)
            {
                string user = Request.QueryString["user"];
                if (!string.IsNullOrEmpty(user))
                    Label1.Text = "Welcome, " + HttpUtility.HtmlEncode(user);

                Moduleload();
                Menuload();
                Formload();
                LoadReports();
                LoadDesigns();
                LoadNextReportID();
                LoadNextSortingNo();
                LoadNextDesignID();
                ToggleDesignSection();
            }
        }

        // ================== ID Generators ==================
        long NextId(string table, string column)
        {
            using (SqlConnection con = conn.openConnection())
            using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(" + column + "),0)+1 FROM " + table, con))
                return Convert.ToInt64(cmd.ExecuteScalar());
        }
        void LoadNextReportID() { txtReportID.Text = NextId("Report_Information", "Report_ID").ToString(); }
        void LoadNextDesignID() { txtDesignID.Text = NextId("Report_Design", "Design_ID").ToString(); }

        void LoadNextSortingNo()
        {
            using (SqlConnection con = conn.openConnection())
            using (SqlCommand cmd = new SqlCommand(
                @"SELECT ISNULL(MAX(TRY_CAST(SortingNo AS INT)),0)+1 FROM Report_Information
                  WHERE Module_ID=@Module_ID AND Menu_ID=@Menu_ID AND Form_ID=@Form_ID", con))
            {
                cmd.Parameters.AddWithValue("@Module_ID", ddlmodule.SelectedValue);
                cmd.Parameters.AddWithValue("@Menu_ID", ddlMenu.SelectedValue);
                cmd.Parameters.AddWithValue("@Form_ID", Convert.ToInt64(ddlForm.SelectedValue));
                txtSortingNo.Text = Convert.ToString(cmd.ExecuteScalar());
            }
        }

        // ================== Loaders ==================
        void Moduleload()
        {
            try
            {
                using (SqlConnection con = conn.openConnection())
                using (SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Module_Information ORDER BY SortingNo ASC", con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    ddlmodule.DataSource = dt;
                    ddlmodule.DataTextField = "Module_Name";
                    ddlmodule.DataValueField = "Module_ID";
                    ddlmodule.DataBind();
                    ddlmodule.Items.Insert(0, new ListItem("--Select--", "0"));
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
        }

        void Menuload()
        {
            try
            {
                using (SqlConnection con = conn.openConnection())
                using (SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Menu_Information WHERE Module_ID=@Module_ID ORDER BY SortingNo ASC", con))
                {
                    da.SelectCommand.Parameters.AddWithValue("@Module_ID", ddlmodule.SelectedValue);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    ddlMenu.DataSource = dt;
                    ddlMenu.DataTextField = "Menu_Name";
                    ddlMenu.DataValueField = "Menu_ID";
                    ddlMenu.DataBind();
                    ddlMenu.Items.Insert(0, new ListItem("--Select--", "0"));
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
        }

        void Formload()
        {
            try
            {
                using (SqlConnection con = conn.openConnection())
                using (SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT Form_ID, Form_Name FROM Form_Information WHERE Module_ID=@Module_ID AND Menu_ID=@Menu_ID ORDER BY SortingNo ASC", con))
                {
                    da.SelectCommand.Parameters.AddWithValue("@Module_ID", ddlmodule.SelectedValue);
                    da.SelectCommand.Parameters.AddWithValue("@Menu_ID", ddlMenu.SelectedValue);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    ddlForm.DataSource = dt;
                    ddlForm.DataTextField = "Form_Name";
                    ddlForm.DataValueField = "Form_ID";
                    ddlForm.DataBind();
                    ddlForm.Items.Insert(0, new ListItem("--Select--", "0"));
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
        }

        void LoadReports()
        {
            using (SqlConnection con = conn.openConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT r.*, (SELECT COUNT(*) FROM Report_Design d WHERE d.Report_ID = r.Report_ID) AS DesignCount
                  FROM Report_Information r
                  WHERE r.Module_ID=@Module_ID AND r.Menu_ID=@Menu_ID AND r.Form_ID=@Form_ID
                  ORDER BY r.SortingNo ASC", con))
            {
                da.SelectCommand.Parameters.AddWithValue("@Module_ID", ddlmodule.SelectedValue);
                da.SelectCommand.Parameters.AddWithValue("@Menu_ID", ddlMenu.SelectedValue);
                da.SelectCommand.Parameters.AddWithValue("@Form_ID", Convert.ToInt64(ddlForm.SelectedValue));
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvReport.DataSource = dt;
                gvReport.DataBind();
            }
        }

        void LoadDesigns()
        {
            using (SqlConnection con = conn.openConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Report_Design WHERE Report_ID=@Report_ID ORDER BY Is_Default DESC, Design_Name", con))
            {
                da.SelectCommand.Parameters.AddWithValue("@Report_ID", SelectedReportId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvDesign.DataSource = dt;
                gvDesign.DataBind();
            }
        }

        void ToggleDesignSection()
        {
            bool has = SelectedReportId > 0;
            pnlNoReport.Visible = !has;
            btnSaveDesign.Enabled = has;
            btnSaveDesign.Style["opacity"] = has ? "1" : ".5";
        }

        // ================== Dropdown events ==================
        protected void ddlmodule_SelectedIndexChanged(object sender, EventArgs e)
        {
            Menuload();
            Formload();
            ClearReportForm();
            LoadReports();
        }

        protected void ddlMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            Formload();
            ClearReportForm();
            LoadReports();
        }

        protected void ddlForm_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearReportForm();
            LoadReports();
        }

        // ================== REPORT : Save / Clear / Select / Delete ==================
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!EnsureSave(!RecordExists("Report_Information", "Report_ID", txtReportID.Text))) return;

            if (ddlmodule.SelectedValue == "0" || ddlMenu.SelectedValue == "0" || ddlForm.SelectedValue == "0")
            { ShowAlert("Please select Module, Menu and Form."); return; }
            if (string.IsNullOrWhiteSpace(txtReportName.Text))
            { ShowAlert("Report Name is required."); return; }

            try
            {
                long reportId = Convert.ToInt64(txtReportID.Text);
                using (SqlConnection con = conn.openConnection())
                using (SqlCommand cmd = new SqlCommand("sp_ReportInformation_Upsert", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Report_ID", SqlDbType.BigInt).Value = reportId;
                    cmd.Parameters.Add("@Module_ID", SqlDbType.VarChar).Value = ddlmodule.SelectedValue;
                    cmd.Parameters.Add("@Menu_ID", SqlDbType.VarChar).Value = ddlMenu.SelectedValue;
                    cmd.Parameters.Add("@Form_ID", SqlDbType.BigInt).Value = Convert.ToInt64(ddlForm.SelectedValue);
                    cmd.Parameters.Add("@Report_Name", SqlDbType.VarChar).Value = txtReportName.Text.Trim();
                    cmd.Parameters.Add("@Report_Description", SqlDbType.VarChar).Value = txtDescription.Text.Trim();
                    cmd.Parameters.Add("@SortingNo", SqlDbType.Int).Value =
                        int.TryParse(txtSortingNo.Text, out int s) ? (object)s : DBNull.Value;
                    cmd.Parameters.Add("@is_active", SqlDbType.Bit).Value = chkIsActive.Checked;
                    cmd.ExecuteNonQuery();
                }

                // Save-এর পর এই Report-টিই Select থাকবে, যাতে সাথে সাথে Design যোগ করা যায়
                SelectedReportId = reportId;
                lblSelectedReport.Text = txtReportName.Text.Trim();
                Nexa_ERP.Security.PermissionHelper.ClearUrlCache();

                // পরবর্তী Entry-র জন্য ফর্ম খালি করে নতুন Report ID ও Sorting No দেখাও
                txtReportName.Text = "";
                txtDescription.Text = "";
                chkIsActive.Checked = true;
                gvReport.SelectedIndex = -1;
                ClearDesignForm();
                LoadNextReportID();
                LoadNextSortingNo();
                ShowAlert("Report saved successfully! এখন Design যোগ করুন।");
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }

            LoadReports();
            LoadDesigns();
            ToggleDesignSection();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearReportForm();
            LoadReports();
        }

        protected void gvReport_SelectedIndexChanged(object sender, EventArgs e)
        {
            long id = Convert.ToInt64(gvReport.SelectedDataKey.Value);
            try
            {
                using (SqlConnection con = conn.openConnection())
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Report_Information WHERE Report_ID=@Report_ID", con))
                {
                    cmd.Parameters.Add("@Report_ID", SqlDbType.BigInt).Value = id;
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            txtReportID.Text = r["Report_ID"].ToString();
                            txtReportName.Text = r["Report_Name"].ToString();
                            txtDescription.Text = r["Report_Description"].ToString();
                            txtSortingNo.Text = r["SortingNo"].ToString();
                            chkIsActive.Checked = r["is_active"] != DBNull.Value && Convert.ToBoolean(r["is_active"]);
                            lblSelectedReport.Text = txtReportName.Text;
                        }
                    }
                }
                SelectedReportId = id;
                ClearDesignForm();
                LoadDesigns();
                ToggleDesignSection();
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
        }

        protected void gvReport_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            DeleteReport(Convert.ToInt64(gvReport.DataKeys[e.RowIndex].Value));
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (SelectedReportId <= 0 || txtReportID.Text != SelectedReportId.ToString())
            { ShowAlert("Please select a report from the list first."); return; }
            DeleteReport(SelectedReportId);
        }

        void DeleteReport(long id)
        {
            if (!EnsureDelete()) return;
            try
            {
                using (SqlConnection con = conn.openConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "SET XACT_ABORT ON; BEGIN TRAN; DELETE FROM Report_Design WHERE Report_ID=@Report_ID; DELETE FROM Report_Information WHERE Report_ID=@Report_ID; COMMIT;", con))
                {
                    cmd.Parameters.Add("@Report_ID", SqlDbType.BigInt).Value = id;
                    cmd.ExecuteNonQuery();
                }
                ClearReportForm();
                LoadReports();
                ShowAlert("Deleted Successfully!");
            }
            catch (SqlException ex) when (ex.Number == 547)
            { ShowAlert("This report cannot be deleted because it is used in other records."); }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
        }

        // ================== DESIGN : Save / Clear / Select / SetDefault / Delete ==================
        protected void btnSaveDesign_Click(object sender, EventArgs e)
        {
            if (SelectedReportId <= 0) { ShowAlert("Please select a report first."); return; }
            if (!EnsureSave(!RecordExists("Report_Design", "Design_ID", txtDesignID.Text))) return;

            if (string.IsNullOrWhiteSpace(txtDesignName.Text) ||
                string.IsNullOrWhiteSpace(txtDesignUrl.Text) ||
                string.IsNullOrWhiteSpace(txtComplianceUrl.Text))
            { ShowAlert("Design Name, Original URL and Compliance URL are required."); return; }

            try
            {
                long designId = Convert.ToInt64(txtDesignID.Text);

                using (SqlConnection con = conn.openConnection())
                using (SqlTransaction tran = con.BeginTransaction())
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ReportDesign_Upsert", con, tran))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@Design_ID", SqlDbType.BigInt).Value = designId;
                        cmd.Parameters.Add("@Report_ID", SqlDbType.BigInt).Value = SelectedReportId;
                        cmd.Parameters.Add("@Design_Name", SqlDbType.VarChar).Value = txtDesignName.Text.Trim();
                        cmd.Parameters.Add("@Design_Url", SqlDbType.VarChar).Value = txtDesignUrl.Text.Trim();
                        cmd.Parameters.Add("@Is_Default", SqlDbType.Bit).Value = chkIsDefault.Checked;
                        cmd.Parameters.Add("@is_active", SqlDbType.Bit).Value = chkDesignActive.Checked;
                        cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE Report_Design SET Compliance_Url=@Compliance_Url WHERE Design_ID=@Design_ID AND Report_ID=@Report_ID", con, tran))
                    {
                        cmd.Parameters.Add("@Compliance_Url", SqlDbType.VarChar, 500).Value = txtComplianceUrl.Text.Trim();
                        cmd.Parameters.Add("@Design_ID", SqlDbType.BigInt).Value = designId;
                        cmd.Parameters.Add("@Report_ID", SqlDbType.BigInt).Value = SelectedReportId;
                        if (cmd.ExecuteNonQuery() == 0)
                            throw new Exception("Compliance URL could not be saved. Please check the Design ID.");
                    }

                    tran.Commit();
                }

                ClearDesignForm();
                ShowAlert("Design saved successfully!");
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }

            LoadDesigns();
            LoadReports();
        }

        protected void btnClearDesign_Click(object sender, EventArgs e)
        {
            ClearDesignForm();
        }

        protected void gvDesign_SelectedIndexChanged(object sender, EventArgs e)
        {
            long id = Convert.ToInt64(gvDesign.SelectedDataKey.Value);
            try
            {
                using (SqlConnection con = conn.openConnection())
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Report_Design WHERE Design_ID=@Design_ID", con))
                {
                    cmd.Parameters.Add("@Design_ID", SqlDbType.BigInt).Value = id;
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            txtDesignID.Text = r["Design_ID"].ToString();
                            txtDesignName.Text = r["Design_Name"].ToString();
                            txtDesignUrl.Text = r["Design_Url"].ToString();
                            txtComplianceUrl.Text = r["Compliance_Url"].ToString();
                            chkIsDefault.Checked = Convert.ToBoolean(r["Is_Default"]);
                            chkDesignActive.Checked = Convert.ToBoolean(r["is_active"]);
                        }
                    }
                }
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
        }

        protected void gvDesign_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "SetDefault") return;
            if (!EnsureSave(false)) return;
            try
            {
                using (SqlConnection con = conn.openConnection())
                using (SqlCommand cmd = new SqlCommand("sp_ReportDesign_SetDefault", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@Design_ID", SqlDbType.BigInt).Value = Convert.ToInt64(e.CommandArgument);
                    cmd.ExecuteNonQuery();
                }
                LoadDesigns();
                ShowAlert("Default design updated!");
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
        }

        protected void gvDesign_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            DeleteDesign(Convert.ToInt64(gvDesign.DataKeys[e.RowIndex].Value));
        }

        protected void btnDeleteDesign_Click(object sender, EventArgs e)
        {
            if (!RecordExists("Report_Design", "Design_ID", txtDesignID.Text))
            { ShowAlert("Please select a design from the Design List (Edit) first."); return; }
            DeleteDesign(Convert.ToInt64(txtDesignID.Text));
        }

        void DeleteDesign(long id)
        {
            if (!EnsureDelete()) return;
            try
            {
                using (SqlConnection con = conn.openConnection())
                using (SqlCommand cmd = new SqlCommand(
                    @"SET XACT_ABORT ON; BEGIN TRAN;
                      DECLARE @rid BIGINT, @wasDef BIT;
                      SELECT @rid = Report_ID, @wasDef = Is_Default FROM Report_Design WHERE Design_ID=@Design_ID;
                      DELETE FROM Report_Design WHERE Design_ID=@Design_ID;
                      -- Default মুছে গেলে বাকিদের একটিকে Default করে দাও
                      IF @wasDef = 1
                          UPDATE Report_Design SET Is_Default=1
                          WHERE Design_ID = (SELECT TOP 1 Design_ID FROM Report_Design WHERE Report_ID=@rid AND is_active=1 ORDER BY Design_ID);
                      COMMIT;", con))
                {
                    cmd.Parameters.Add("@Design_ID", SqlDbType.BigInt).Value = id;
                    cmd.ExecuteNonQuery();
                }
                ClearDesignForm();
                LoadDesigns();
                LoadReports();
                ShowAlert("Design deleted!");
            }
            catch (Exception ex) { ShowAlert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }
        }

        // ================== Helpers ==================
        void ClearReportForm()
        {
            txtReportName.Text = "";
            txtDescription.Text = "";
            chkIsActive.Checked = true;
            gvReport.SelectedIndex = -1;
            SelectedReportId = 0;
            lblSelectedReport.Text = "No report selected";
            LoadNextReportID();
            LoadNextSortingNo();
            ClearDesignForm();
            LoadDesigns();
            ToggleDesignSection();
        }

        void ClearDesignForm()
        {
            txtDesignName.Text = "";
            txtDesignUrl.Text = "";
            txtComplianceUrl.Text = "";
            chkIsDefault.Checked = false;
            chkDesignActive.Checked = true;
            gvDesign.SelectedIndex = -1;
            LoadNextDesignID();
        }

        void ShowAlert(string message)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "alert",
                "alert('" + HttpUtility.JavaScriptStringEncode(message) + "');", true);
        }

        /// <summary>
        /// অন্য কোনো পেজ থেকে Report ভিউ করার সময় এটি ব্যবহার করুন:
        /// Original   : ReportsEntry.GetDefaultDesignUrl(reportId);
        /// Compliance : ReportsEntry.GetDefaultDesignUrl(reportId, true);
        /// </summary>
        public static string GetDefaultDesignUrl(long reportId, bool isCompliance = false)
        {
            string sql = isCompliance
                ? @"SELECT TOP 1 Compliance_Url FROM Report_Design
                    WHERE Report_ID=@Report_ID AND is_active=1
                    ORDER BY Is_Default DESC, Design_ID"
                : "SELECT Design_Url FROM vw_Report_DefaultDesign WHERE Report_ID=@Report_ID";

            Database_Connection c = new Database_Connection();
            using (SqlConnection con = c.openConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Report_ID", SqlDbType.BigInt).Value = reportId;
                string url = Convert.ToString(cmd.ExecuteScalar());
                return string.IsNullOrWhiteSpace(url) ? null : url;
            }
        }
    }
}
