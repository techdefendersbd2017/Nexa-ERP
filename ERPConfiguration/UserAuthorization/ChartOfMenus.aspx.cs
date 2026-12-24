using Nexa_ERP.Connection;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.AccountsModule.MasterData
{
    public partial class ChartOfMenus : Nexa_ERP.Security.SecurePage
    {
        SqlConnection con;
        Database_Connection conn = new Database_Connection();
        SqlCommand cmd;
        DataTable dt = new DataTable();

        protected void Page_Load(object sender, EventArgs e)
        {
            LoadDataFromDatabase();

            if (!IsPostBack)
            {
                LoadTree();     // build the tree only on first load; ViewState keeps
                                // the TreeView's nodes/expansion/selection afterwards
                ClearForm();
            }
        }

        private void LoadAllData()
        {
            LoadDataFromDatabase();
            LoadTree();
        }

        private void LoadDataFromDatabase()
        {
            dt.Clear();

            con = conn.openConnection();
            try
            {
                string query = @"SELECT * FROM ChartOfMenus
                                  WHERE Is_Active = 1
                                  ORDER BY SortingNo";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.Fill(dt);
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        private void LoadTree()
        {
            tvAccounts.Nodes.Clear();

            if (dt.Rows.Count == 0)
                return;

            // "=" can't be used to compare against NULL in DataTable.Select(), it must be "IS NULL".
            // Some rows may have Parent_ID = NULL, others Parent_ID = 0 for roots, so both are covered.
            DataRow[] roots = dt.Select("Parent_ID IS NULL OR Parent_ID = 0", "SortingNo");

            foreach (DataRow row in roots)
            {
                TreeNode node = new TreeNode();
                node.Text = row["Node_Name"].ToString();
                node.Value = row["COA_ID"].ToString();
                node.ToolTip = row["Node_Code"] == DBNull.Value ? "" : row["Node_Code"].ToString();

                tvAccounts.Nodes.Add(node);

                AddChildNodes(node, Convert.ToInt32(row["COA_ID"]), 2);
            }

            tvAccounts.ExpandAll();
        }

        private void AddChildNodes(TreeNode parentNode, int parentId, int level)
        {
            DataRow[] children = dt.Select("Parent_ID = " + parentId, "SortingNo");

            foreach (DataRow row in children)
            {
                int currentId = Convert.ToInt32(row["COA_ID"]);
                string currentName = row["Node_Name"].ToString();
                string currentCode = row["Node_Code"] == DBNull.Value ? "" : row["Node_Code"].ToString();

                string displayText = (level >= 5)
                    ? (string.IsNullOrEmpty(currentCode) ? currentId.ToString() : currentCode) + " - " + currentName
                    : currentName;

                TreeNode childNode = new TreeNode();
                childNode.Text = displayText;
                childNode.Value = currentId.ToString();
                childNode.ToolTip = currentCode;

                parentNode.ChildNodes.Add(childNode);

                AddChildNodes(childNode, currentId, level + 1);
            }
        }

        protected void tvAccounts_SelectedNodeChanged(object sender, EventArgs e)
        {

            btnSave.Visible = false;
            btnAddnew.Visible = Perm.CanAdd;
            btnUpdate.Visible = Perm.CanEdit;
            btnDelete.Visible = Perm.CanDelete;

            TreeNode selectedNode = tvAccounts.SelectedNode;
            if (selectedNode == null)
                return;

            int coaId = Convert.ToInt32(selectedNode.Value);
            DataRow[] rows = dt.Select("COA_ID = " + coaId);

            if (rows.Length == 0)
                return;

            DataRow row = rows[0];

            txtCoaID.Text = row["COA_ID"].ToString();
            txtParentID.Text = row["Parent_ID"] == DBNull.Value ? "0" : row["Parent_ID"].ToString();


            try
            {
                string sql = "Select * from ChartOfMenus where COA_ID=@p1";
                con = conn.openConnection();
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@p1", txtCoaID.Text);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        txtParentID.Text = reader[1].ToString();
                        txtNodeCode.Text = reader[2].ToString();
                        txtAccountName.Text = reader[3].ToString();
                        txtNodeType.Text = reader[4].ToString();
                        txtNodeLevel.Text = reader[5].ToString();
                        txtReferenceID.Text = reader[6].ToString();
                        txtIconClass.Text = reader[7].ToString();
                        txtURL.Text = reader[8].ToString();
                        txtSortingNo.Text = reader[9].ToString();
                        chkIsActive.Checked = reader[10] != DBNull.Value && Convert.ToBoolean(reader[5]); // ✅ CheckBox
                        chkIsLeaf.Checked = reader[11] != DBNull.Value && Convert.ToBoolean(reader[5]); // ✅ CheckBox
                    }
                }
                else
                {
                    //User_ID = string.Empty;
                }
                con.Close();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('" + Nexa_ERP.Security.ErrorHelper.Safe(ex).Replace("'", "") + "');", true);
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;
            if (!EnsureAdd()) return;

            try
            {
                int parentId = string.IsNullOrWhiteSpace(txtCoaID.Text) ? 0 : Convert.ToInt32(txtCoaID.Text.Trim());

                con = conn.openConnection();
                try
                {
                    SqlCommand cmd = new SqlCommand("ChartOfMenus_Insert", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Parent_ID", parentId);
                    cmd.Parameters.AddWithValue("@Node_Name", txtAccountName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Node_Type", string.IsNullOrWhiteSpace(txtNodeType.Text) ? (object)"Account" : txtNodeType.Text.Trim());
                    cmd.Parameters.AddWithValue("@Reference_ID", string.IsNullOrWhiteSpace(txtReferenceID.Text) ? (object)DBNull.Value : Convert.ToInt32(txtReferenceID.Text.Trim()));
                    cmd.Parameters.AddWithValue("@Icon_Class", string.IsNullOrWhiteSpace(txtIconClass.Text) ? (object)DBNull.Value : txtIconClass.Text.Trim());
                    cmd.Parameters.AddWithValue("@URL", string.IsNullOrWhiteSpace(txtURL.Text) ? (object)DBNull.Value : txtURL.Text.Trim());
                    cmd.Parameters.AddWithValue("@SortingNo", string.IsNullOrWhiteSpace(txtSortingNo.Text) ? 0 : Convert.ToInt32(txtSortingNo.Text.Trim()));

                    cmd.ExecuteNonQuery();

                    ShowAlert("Account saved successfully.");
                }
                finally
                {
                    if (con != null && con.State == ConnectionState.Open)
                        con.Close();
                }

                LoadAllData();
                ClearForm();
            }
            catch (Exception ex)
            {
                ShowAlert("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex).Replace("'", ""));
            }
        }

        // Update = edit the node currently loaded in the form (identified by txtCoaID,
        // which is populated by selecting a node in the tree).
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;
            if (!EnsureEdit()) return;

            if (string.IsNullOrWhiteSpace(txtCoaID.Text))
            {
                ShowAlert("Please select an account from the tree first.");
                return;
            }

            try
            {
                con = conn.openConnection();
                try
                {
                    SqlCommand cmd = new SqlCommand("ChartOfMenus_Update", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@COA_ID", Convert.ToInt32(txtCoaID.Text.Trim()));
                    cmd.Parameters.AddWithValue("@Node_Name", txtAccountName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Node_Type", string.IsNullOrWhiteSpace(txtNodeType.Text) ? (object)"Account" : txtNodeType.Text.Trim());
                    cmd.Parameters.AddWithValue("@Reference_ID", string.IsNullOrWhiteSpace(txtReferenceID.Text) ? (object)DBNull.Value : Convert.ToInt32(txtReferenceID.Text.Trim()));
                    cmd.Parameters.AddWithValue("@Icon_Class", string.IsNullOrWhiteSpace(txtIconClass.Text) ? (object)DBNull.Value : txtIconClass.Text.Trim());
                    cmd.Parameters.AddWithValue("@URL", string.IsNullOrWhiteSpace(txtURL.Text) ? (object)DBNull.Value : txtURL.Text.Trim());
                    cmd.Parameters.AddWithValue("@SortingNo", string.IsNullOrWhiteSpace(txtSortingNo.Text) ? 0 : Convert.ToInt32(txtSortingNo.Text.Trim()));
                    cmd.Parameters.AddWithValue("@Is_Active", chkIsActive.Checked);
                    cmd.Parameters.AddWithValue("@Is_Leaf", chkIsLeaf.Checked);

                    cmd.ExecuteNonQuery();

                    ShowAlert("Account updated successfully.");
                }
                finally
                {
                    if (con != null && con.State == ConnectionState.Open)
                        con.Close();
                }

                LoadAllData();
                ClearForm();
            }
            catch (Exception ex)
            {
                ShowAlert("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex).Replace("'", ""));
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (!EnsureDelete()) return;

            if (string.IsNullOrWhiteSpace(txtCoaID.Text))
            {
                ShowAlert("Please select an account from the tree first.");
                return;
            }

            int coaId = Convert.ToInt32(txtCoaID.Text.Trim());

            // Don't allow deleting a node that still has children in the loaded data.
            bool hasChildren = dt.Select("Parent_ID = " + coaId).Length > 0;
            if (hasChildren)
            {
                ShowAlert("This account has child accounts. Remove or reassign them before deleting.");
                return;
            }

            try
            {
                con = conn.openConnection();
                try
                {
                    // Soft delete, consistent with the WHERE Is_Active = 1 filter used when loading data.
                    string sql = "UPDATE ChartOfMenus SET Is_Active = 0 WHERE COA_ID = @COA_ID";
                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@COA_ID", coaId);
                    cmd.ExecuteNonQuery();

                    ShowAlert("Account deleted successfully.");
                }
                finally
                {
                    if (con != null && con.State == ConnectionState.Open)
                        con.Close();
                }

                LoadAllData();
                ClearForm();
            }
            catch (Exception ex)
            {
                ShowAlert("Error: " + Nexa_ERP.Security.ErrorHelper.Safe(ex).Replace("'", ""));
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            if (tvAccounts.SelectedNode != null)
                tvAccounts.SelectedNode.Selected = false;
        }

        private void ClearForm()
        {
            txtCoaID.Text = string.Empty;
            txtParentID.Text = "0";
            txtNodeCode.Text = string.Empty;
            txtAccountName.Text = string.Empty;
            txtNodeType.Text = string.Empty;
            txtNodeLevel.Text = "0";
            txtSortingNo.Text = "0";
            txtReferenceID.Text = string.Empty;
            txtIconClass.Text = string.Empty;
            txtURL.Text = string.Empty;
            chkIsActive.Checked = true;
            chkIsLeaf.Checked = true;

            btnSave.Visible = false;
            btnAddnew.Visible = Perm.CanAdd;
            btnAddnew.Visible = Perm.CanAdd;
            btnUpdate.Visible = Perm.CanEdit;
            btnDelete.Visible = Perm.CanDelete;
        }

        protected void btnExpand_Click(object sender, EventArgs e)
        {
            tvAccounts.ExpandAll();
        }

        protected void btnCollapse_Click(object sender, EventArgs e)
        {
            tvAccounts.CollapseAll();
            foreach (TreeNode node in tvAccounts.Nodes)
            {
                node.Expand();
            }
        }

        protected void btnOffDuty_Click(object sender, EventArgs e)
        {
            if (tvAccounts.SelectedNode != null)
            {
                tvAccounts.SelectedNode.Selected = false;
            }
            tvAccounts.CollapseAll();
            ClearForm();
        }

        private void ShowAlert(string message)
        {
            string script = "alert('" + message.Replace("'", "") + "');";
            ClientScript.RegisterStartupScript(this.GetType(), "alert" + Guid.NewGuid().ToString("N"), script, true);
        }

        protected void btnAddnew_Click(object sender, EventArgs e)
        {
            btnSave.Visible = Perm.CanAdd;
            btnAddnew.Visible = false;
            btnUpdate.Visible = false;
            btnDelete.Visible = false;
            txtNodeCode.Text = string.Empty;
            txtAccountName.Text = string.Empty;
            txtNodeType.Text = string.Empty;
            txtNodeLevel.Text = "0";
            txtSortingNo.Text = "0";
            txtReferenceID.Text = string.Empty;
            txtIconClass.Text = string.Empty;
            txtURL.Text = string.Empty;
            chkIsActive.Checked = true;
            chkIsLeaf.Checked = true;
        }
    }
}
