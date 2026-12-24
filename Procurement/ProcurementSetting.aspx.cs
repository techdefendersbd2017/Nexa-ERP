using Nexa_ERP.Connection;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.Procurement
{
    /// <summary>
    /// কোন ব্রাঞ্চ Centralized (C) আর কোনটি Branch-wise (B) তা ঠিক করার পেজ।
    /// Role Permission: Save (Add/Edit), Delete সবই SecurePage দিয়ে নিয়ন্ত্রিত।
    /// </summary>
    public partial class ProcurementSetting : Nexa_ERP.Security.SecurePage
    {
        private static SqlConnection OpenDb()
        {
            return new DatabaseConnectionMerchandising().openConnection();
        }

        private string MyUserId
        {
            get { return Session["UserId"] != null ? Session["UserId"].ToString() : ""; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            ApplyButtonPermissions(btnSave, null);
            if (IsPostBack) return;

            LoadBranches();
            LoadList();
        }

        private void LoadBranches()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand("SELECT BranchID, BranchName FROM dbo.BranchInformation ORDER BY BranchName", con))
                {
                    new SqlDataAdapter(cmd).Fill(dt);
                }
            }
            catch (Exception ex) { Alert("Branch list load failed: " + Nexa_ERP.Security.ErrorHelper.Safe(ex)); }

            ddlBranch.Items.Clear();
            ddlBranch.Items.Add(new ListItem("-- All Branches (Default) --", "0"));
            ddlProcBranch.Items.Clear();
            ddlProcBranch.Items.Add(new ListItem("-- Select --", ""));
            foreach (DataRow r in dt.Rows)
            {
                string id = Convert.ToString(r["BranchID"]);
                string name = Convert.ToString(r["BranchName"]);
                ddlBranch.Items.Add(new ListItem(name, id));
                ddlProcBranch.Items.Add(new ListItem(name, id));
            }
        }

        private void LoadList()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT s.SettingId, s.BranchId,
                             CASE WHEN s.BranchId IS NULL THEN N'All Branches (Default)' ELSE ISNULL(b.BranchName, N'Branch ' + CAST(s.BranchId AS NVARCHAR(10))) END AS BranchText,
                             s.ProcurementMode, pb.BranchName AS ProcBranchName, s.Remarks, s.IsActive
                      FROM   dbo.ProcurementSetting s
                             LEFT JOIN dbo.BranchInformation b  ON b.BranchID  = s.BranchId
                             LEFT JOIN dbo.BranchInformation pb ON pb.BranchID = s.ProcurementBranchId
                      ORDER BY CASE WHEN s.BranchId IS NULL THEN 0 ELSE 1 END, b.BranchName", con))
                {
                    new SqlDataAdapter(cmd).Fill(dt);
                }
            }
            catch (SqlException ex)
            {
                // 208 = টেবিল নেই (SQL স্ক্রিপ্ট এখনো চালানো হয়নি)
                if (ex.Number != 208) Alert(Nexa_ERP.Security.ErrorHelper.Safe(ex));
            }
            catch (Exception ex) { Alert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); }

            lvSettings.DataSource = dt;
            lvSettings.DataBind();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string sid = (hfSettingId.Value ?? "").Trim();
            bool isNew = sid == "" || sid == "0";
            if (!EnsureSave(isNew)) return;

            int settingId;
            int.TryParse(sid, out settingId);

            string mode = rblMode.SelectedValue;
            if (mode != "C" && mode != "B") { Alert("Select a procurement mode."); return; }

            int branchId;
            int.TryParse(ddlBranch.SelectedValue, out branchId);

            int procBranch;
            bool hasProc = int.TryParse(ddlProcBranch.SelectedValue, out procBranch) && procBranch > 0;
            if (mode == "C" && !hasProc)
            {
                Alert("Select the Head Office / buying branch for centralized procurement.");
                return;
            }

            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand(isNew
                    ? @"INSERT dbo.ProcurementSetting (BranchId, ProcurementMode, ProcurementBranchId, IsActive, Remarks, CreatedBy)
                        VALUES (NULLIF(@B, 0), @M, @PB, @A, @R, @U)"
                    : @"UPDATE dbo.ProcurementSetting
                           SET BranchId = CASE WHEN BranchId IS NULL THEN NULL ELSE NULLIF(@B, 0) END,
                               ProcurementMode = @M, ProcurementBranchId = @PB, IsActive = @A, Remarks = @R,
                               ModifiedBy = @U, ModifiedOn = GETDATE()
                         WHERE SettingId = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = settingId;
                    cmd.Parameters.Add("@B", SqlDbType.Int).Value = branchId;
                    cmd.Parameters.Add("@M", SqlDbType.Char, 1).Value = mode;
                    cmd.Parameters.Add("@PB", SqlDbType.Int).Value = hasProc ? (object)procBranch : DBNull.Value;
                    cmd.Parameters.Add("@A", SqlDbType.Bit).Value = chkActive.Checked;
                    cmd.Parameters.Add("@R", SqlDbType.NVarChar, 200).Value = txtRemarks.Text.Trim();
                    cmd.Parameters.Add("@U", SqlDbType.NVarChar, 50).Value = MyUserId;

                    if (cmd.ExecuteNonQuery() == 0) { Alert("Setting not found."); return; }
                }
            }
            catch (SqlException ex)
            {
                // 2601 / 2627 = এই ব্রাঞ্চের সেটিং আগেই আছে
                Alert(ex.Number == 2601 || ex.Number == 2627
                    ? "A setting already exists for this branch. Edit it instead."
                    : Nexa_ERP.Security.ErrorHelper.Safe(ex));
                return;
            }
            catch (Exception ex) { Alert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); return; }

            ClearForm();
            LoadList();
            Alert(isNew ? "Setting saved." : "Setting updated.");
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            hfSettingId.Value = string.Empty;
            ddlBranch.Enabled = true;
            ddlBranch.ClearSelection();
            ddlBranch.SelectedIndex = 0;
            rblMode.SelectedValue = "B";
            ddlProcBranch.ClearSelection();
            ddlProcBranch.SelectedIndex = 0;
            txtRemarks.Text = string.Empty;
            chkActive.Checked = true;
        }

        protected void lvSettings_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            if (e.CommandName == "DelS")
            {
                DeleteSetting(id);
            }
            else if (e.CommandName == "EditS")
            {
                LoadForEdit(id);
            }
        }

        private void LoadForEdit(int id)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.ProcurementSetting WHERE SettingId = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    new SqlDataAdapter(cmd).Fill(dt);
                }
            }
            catch (Exception ex) { Alert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); return; }

            if (dt.Rows.Count == 0) { Alert("Setting not found."); return; }
            DataRow r = dt.Rows[0];

            ClearForm();
            hfSettingId.Value = id.ToString();

            bool isDefault = r["BranchId"] == DBNull.Value;
            SetSelected(ddlBranch, isDefault ? "0" : Convert.ToString(r["BranchId"]));
            ddlBranch.Enabled = !isDefault;    // ডিফল্ট সেটিংয়ের ব্রাঞ্চ বদলানো যাবে না

            rblMode.SelectedValue = Convert.ToString(r["ProcurementMode"]) == "C" ? "C" : "B";
            SetSelected(ddlProcBranch, r["ProcurementBranchId"] == DBNull.Value ? "" : Convert.ToString(r["ProcurementBranchId"]));
            txtRemarks.Text = r["Remarks"] == DBNull.Value ? "" : Convert.ToString(r["Remarks"]);
            chkActive.Checked = Convert.ToBoolean(r["IsActive"]);
        }

        private void DeleteSetting(int id)
        {
            if (!EnsureDelete()) return;

            int rows;
            try
            {
                using (SqlConnection con = OpenDb())
                using (SqlCommand cmd = new SqlCommand(
                    "DELETE FROM dbo.ProcurementSetting WHERE SettingId = @Id AND BranchId IS NOT NULL", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    rows = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex) { Alert(Nexa_ERP.Security.ErrorHelper.Safe(ex)); return; }

            if (rows == 0)
            {
                Alert("Nothing deleted. The default (All Branches) setting cannot be deleted; edit it instead.");
                return;
            }

            if (hfSettingId.Value == id.ToString()) ClearForm();
            LoadList();
            Alert("Deleted Successfully!");
        }

        private static void SetSelected(DropDownList ddl, string value)
        {
            ddl.ClearSelection();
            ListItem li = ddl.Items.FindByValue(value);
            if (li != null) li.Selected = true;
        }
    }
}
