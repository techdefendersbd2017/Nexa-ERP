using Nexa_ERP.Connection;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Xml.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Nexa_ERP.HRMPayroll.Payrollinformation
{
    public partial class IncrementEntry : System.Web.UI.Page
    {
        static SqlConnection NewCon()
        {
            SqlConnection con = new PayrollDB().openConnection();
            if (con.State != ConnectionState.Open) con.Open();
            return con;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;
            string today = DateTime.Today.ToString("yyyy-MM-dd");
            txtIncEffDate.Text = today;
            txtProEffDate.Text = today;
            txtIwpEffDate.Text = today;
            LoadCombos();
        }

        void LoadCombos()
        {
            foreach (var d in new[] { ddlIncStatus, ddlProStatus, ddlIwpStatus })
            {
                Bind(d, "SELECT * FROM Seperation_Status", "Seperation_Name", "Seperation_Code", "Emp. Status");
                var active = d.Items.FindByText("Active");
                if (active != null) d.SelectedValue = active.Value;
            }
            foreach (var d in new[] { ddlIncCategory, ddlProCategory, ddlIwpCategory, ddlProNewCategory, ddlIwpNewCategory })
                Bind(d, "SELECT * FROM TB_Catagory", "Catagory_Name", "Catagory_Code", "Select Catagory");
            foreach (var d in new[] { ddlIncDepartment, ddlProDepartment, ddlIwpDepartment, ddlProNewDepartment, ddlIwpNewDepartment })
                Bind(d, "SELECT * FROM TB_Department", "Department_Name", "Department_Code", "Select Department");
            foreach (var d in new[] { ddlIncSection, ddlProSection, ddlIwpSection, ddlProNewSection, ddlIwpNewSection })
                Bind(d, "SELECT * FROM TB_Section", "Section_Name", "Section_Code", "Select Section");
            foreach (var d in new[] { ddlIncLine, ddlProLine, ddlIwpLine })
                Bind(d, "SELECT * FROM TB_Line", "Line_Name", "Line_Code", "--");
            foreach (var d in new[] { ddlIncDesignation, ddlProDesignation, ddlIwpDesignation })
                Bind(d, "SELECT * FROM TB_Designation ORDER BY Desigation_name", "Desigation_name", "Designation_Code", "Select Designation");
            foreach (var d in new[] { ddlProNewDesignation, ddlIwpNewDesignation })
                Bind(d, "SELECT * FROM TB_Designation ORDER BY Desigation_name", "Desigation_name", "Designation_Code", "Designation");
            foreach (var d in new[] { ddlIncFromMonth, ddlProFromMonth, ddlIwpFromMonth })
                Bind(d, "SELECT * FROM Months ORDER BY Month_Code ASC", "Month_name", "Month_Code", "Select");

            // প্রসিডিউর অনুযায়ী কোড: Fixed=2, Percentage=3
            foreach (var d in new[] { ddlIncType, ddlIwpIncType })
            {
                d.Items.Clear();
                d.Items.Add(new ListItem("Type", "0"));
                d.Items.Add(new ListItem("Fixed", "2"));
                d.Items.Add(new ListItem("Percentage", "3"));
            }
            // Basic=2, Gross=3
            foreach (var d in new[] { ddlIncFrom, ddlIwpIncWith })
            {
                d.Items.Clear();
                d.Items.Add(new ListItem("Increment From", "0"));
                d.Items.Add(new ListItem("Basic Salary", "2"));
                d.Items.Add(new ListItem("Gross Salary", "3"));
            }

            ddlProType.Items.Clear();
            ddlProType.Items.Add("No");
            ddlProType.Items.Add("Yes");
        }

        // ------------------------------------------------------------------ Helpers
        static DataTable Query(string sql)
        {
            using (var con = NewCon())
            using (var da = new SqlDataAdapter(sql, con))
            {
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        static void Bind(DropDownList d, string sql, string text, string value, string placeholder)
        {
            d.DataSource = Query(sql);
            d.DataTextField = text;
            d.DataValueField = value;
            d.DataBind();
            d.Items.Insert(0, new ListItem(placeholder, "0"));
            d.SelectedIndex = 0;
        }

        static string F(DropDownList d)
        {
            return d.SelectedValue == "0" ? "" : d.SelectedItem.Text;
        }

        void Toast(string msg, bool ok)
        {
            string js = "showNotification(" + HttpUtility.JavaScriptStringEncode(msg, true) + "," + (ok ? "true" : "false") + ");";
            ScriptManager.RegisterStartupScript(this, GetType(), Guid.NewGuid().ToString("N"), js, true);
        }

        static List<long> ParseIds(string text)
        {
            var list = new List<long>();
            foreach (var p in (text ?? "").Split(new[] { ',', ';', ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries))
            {
                long v;
                if (long.TryParse(p, out v)) list.Add(v);
            }
            return list.Distinct().ToList();
        }

        static List<long> IdsOf(DataTable dt)
        {
            return dt.AsEnumerable().Select(r => Convert.ToInt64(r["ID_no"])).Distinct().ToList();
        }

        static List<long> PostedIds(string name)
        {
            var raw = HttpContext.Current.Request.Form.GetValues(name);
            return ParseIds(raw == null ? "" : string.Join(",", raw));
        }

        static bool TryDate(string s, out DateTime d)
        {
            return DateTime.TryParse(s, out d);
        }

        static DataTable Fill(SqlCommand cmd)
        {
            var dt = new DataTable();
            using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
            return dt;
        }

        static string InIds(SqlCommand cmd, List<long> ids)
        {
            for (int i = 0; i < ids.Count; i++) cmd.Parameters.AddWithValue("@p" + i, ids[i]);
            return string.Join(",", ids.Select((x, i) => "@p" + i));
        }

        static void AddFilters(SqlCommand cmd, DropDownList status, DropDownList cat, DropDownList dept,
                               DropDownList sec, DropDownList line, DropDownList desig)
        {
            cmd.Parameters.AddWithValue("@Department", F(dept));
            cmd.Parameters.AddWithValue("@Section", F(sec));
            cmd.Parameters.AddWithValue("@Line", F(line));
            cmd.Parameters.AddWithValue("@Designation", F(desig));
            cmd.Parameters.AddWithValue("@Catagory", F(cat));
            cmd.Parameters.AddWithValue("@ID", "");
            cmd.Parameters.AddWithValue("@status", F(status));
        }

        static DataTable GetEmployees(string idText, DropDownList status, DropDownList cat, DropDownList dept,
                                      DropDownList sec, DropDownList line, DropDownList desig, DropDownList month)
        {
            var ids = ParseIds(idText);
            using (var con = NewCon())
            using (var cmd = new SqlCommand { Connection = con })
            {
                if (ids.Count > 0)
                    cmd.CommandText = "SELECT * FROM View_For_Increment WHERE ID_no IN (" + InIds(cmd, ids) + ")";
                else
                {
                    cmd.CommandText = "Pro_Monthly_Increment_View";
                    cmd.CommandType = CommandType.StoredProcedure;
                    AddFilters(cmd, status, cat, dept, sec, line, desig);
                    cmd.Parameters.AddWithValue("@Inc_From_Month", long.Parse(month.SelectedValue));
                }
                return Fill(cmd);
            }
        }

        static DataTable GetListByProc(string proc, string viewStatus, string idText, DropDownList status, DropDownList cat,
                                       DropDownList dept, DropDownList sec, DropDownList line, DropDownList desig, DropDownList month)
        {
            var ids = ParseIds(idText);
            using (var con = NewCon())
            using (var cmd = new SqlCommand { Connection = con })
            {
                if (ids.Count > 0)
                {
                    cmd.Parameters.AddWithValue("@st", viewStatus);
                    cmd.CommandText = "SELECT * FROM View_Increment WHERE Status_Name=@st AND ID_no IN (" + InIds(cmd, ids) + ")";
                }
                else
                {
                    cmd.CommandText = proc;
                    cmd.CommandType = CommandType.StoredProcedure;
                    AddFilters(cmd, status, cat, dept, sec, line, desig);
                    cmd.Parameters.AddWithValue("@Inc_From_Month", long.Parse(month.SelectedValue));
                }
                return Fill(cmd);
            }
        }

        static void RunPerEmployee(IEnumerable<long> ids, string proc, Action<SqlCommand, long> addParams)
        {
            using (var con = NewCon())
            using (var tx = con.BeginTransaction())
            {
                try
                {
                    foreach (var id in ids)
                        using (var cmd = new SqlCommand(proc, con, tx) { CommandType = CommandType.StoredProcedure })
                        {
                            addParams(cmd, id);
                            cmd.ExecuteNonQuery();
                        }
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        void BindGrid(GridView gv, Label lbl, DataTable dt, string sessKey)
        {
            Session[sessKey] = dt;
            gv.DataSource = dt;
            gv.DataBind();
            if (gv.HeaderRow != null) gv.HeaderRow.TableSection = TableRowSection.TableHeader;
            lbl.Text = dt.Rows.Count + " Records";
        }

        void Export(string sessKey, string fileName)
        {
            var dt = Session[sessKey] as DataTable;
            if (dt == null || dt.Rows.Count == 0) { Toast("Export করার মতো কোনো ডাটা নেই।", false); return; }

            var sb = new StringBuilder("<html><head><meta charset='utf-8'></head><body><table border='1'><tr>");
            foreach (DataColumn c in dt.Columns) sb.Append("<th>").Append(HttpUtility.HtmlEncode(c.ColumnName)).Append("</th>");
            sb.Append("</tr>");
            foreach (DataRow r in dt.Rows)
            {
                sb.Append("<tr>");
                foreach (DataColumn c in dt.Columns) sb.Append("<td>").Append(HttpUtility.HtmlEncode(Convert.ToString(r[c]))).Append("</td>");
                sb.Append("</tr>");
            }
            sb.Append("</table></body></html>");

            Response.Clear();
            Response.ContentType = "application/vnd.ms-excel";
            Response.Charset = "utf-8";
            Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xls");
            Response.Write(sb.ToString());
            Response.End();
        }

        protected void btnRefresh_Click(object sender, EventArgs e) { Response.Redirect(Request.RawUrl); }

        // ================================================================== INCREMENT
        protected void btnIncShow_Click(object sender, EventArgs e)
        {
            hfActiveTab.Value = "increment";
            try
            {
                var emp = GetEmployees(txtIncId.Text, ddlIncStatus, ddlIncCategory, ddlIncDepartment,
                                       ddlIncSection, ddlIncLine, ddlIncDesignation, ddlIncFromMonth);
                double value; double.TryParse(txtIncValue.Text, out value);
                long type = long.Parse(ddlIncType.SelectedValue);
                long from = type == 2 ? 3 : long.Parse(ddlIncFrom.SelectedValue);

                if (value == 0 || type == 0 || emp.Rows.Count == 0) { BindGrid(gvIncrement, lblIncCount, emp, "dtInc"); return; }

                DateTime eff;
                if (from == 0 || !TryDate(txtIncEffDate.Text, out eff))
                {
                    Toast("Increment From ও Effective Date দিন।", false);
                    BindGrid(gvIncrement, lblIncCount, emp, "dtInc");
                    return;
                }

                RunPerEmployee(IdsOf(emp), "Pro_Monthly_Increment", (cmd, id) =>
                {
                    cmd.Parameters.Add("@ID_No", SqlDbType.BigInt).Value = id;
                    cmd.Parameters.Add("@increment_type", SqlDbType.BigInt).Value = type;
                    cmd.Parameters.Add("@increment_Value", SqlDbType.Float).Value = value;
                    cmd.Parameters.Add("@increment_from", SqlDbType.BigInt).Value = from;
                    cmd.Parameters.Add("@efective_Date", SqlDbType.DateTime).Value = eff;
                });

                var after = GetListByProc("Pro_Monthly_Increment_View_after_increment", "Open", txtIncId.Text, ddlIncStatus,
                                          ddlIncCategory, ddlIncDepartment, ddlIncSection, ddlIncLine, ddlIncDesignation, ddlIncFromMonth);
                BindGrid(gvIncrement, lblIncCount, after, "dtInc");
                Toast(emp.Rows.Count + " জনের Increment প্রসেস হয়েছে। Save চাপলে নিশ্চিত হবে।", true);
            }
            catch (Exception ex) { Toast(Nexa_ERP.Security.ErrorHelper.Safe(ex), false); }
        }

        protected void btnIncOpenList_Click(object sender, EventArgs e)
        {
            hfActiveTab.Value = "increment";
            try
            {
                var dt = GetListByProc("Pro_Monthly_Increment_View_after_increment_Seve", "Pending", txtIncId.Text, ddlIncStatus,
                                       ddlIncCategory, ddlIncDepartment, ddlIncSection, ddlIncLine, ddlIncDesignation, ddlIncFromMonth);
                BindGrid(gvIncrement, lblIncCount, dt, "dtInc");
            }
            catch (Exception ex) { Toast(Nexa_ERP.Security.ErrorHelper.Safe(ex), false); }
        }

        // তিনটি ট্যাবের Save একই নিয়মে
        void Confirm(string tab, string postName, string dateText, string proc, string label)
        {
            hfActiveTab.Value = tab;
            try
            {
                var ids = PostedIds(postName);
                DateTime eff;
                if (ids.Count == 0) { Toast("কমপক্ষে একজন কর্মচারী নির্বাচন করুন।", false); return; }
                if (!TryDate(dateText, out eff)) { Toast("Effective Date দিন।", false); return; }

                RunPerEmployee(ids, proc, (cmd, id) =>
                {
                    cmd.Parameters.Add("@ID_No", SqlDbType.BigInt).Value = id;
                    cmd.Parameters.Add("@efective_Date", SqlDbType.DateTime).Value = eff;
                });
                Toast(label + " Save Successful (" + ids.Count + " জন)", true);
            }
            catch (Exception ex) { Toast(Nexa_ERP.Security.ErrorHelper.Safe(ex), false); }
        }

        protected void btnIncSave_Click(object sender, EventArgs e)
        {
            Confirm("increment", "selIdInc", txtIncEffDate.Text, "Pro_Monthly_Increment_Confirm", "Increment");
        }

        protected void btnIncExport_Click(object sender, EventArgs e) { Export("dtInc", "Increment"); }

        // ================================================================== PROMOTION
        protected void btnProShow_Click(object sender, EventArgs e)
        {
            hfActiveTab.Value = "promotion";
            try
            {
                var emp = GetEmployees(txtProId.Text, ddlProStatus, ddlProCategory, ddlProDepartment,
                                       ddlProSection, ddlProLine, ddlProDesignation, ddlProFromMonth);
                DateTime eff;
                if (!TryDate(txtProEffDate.Text, out eff)) { Toast("Effective Date দিন।", false); BindGrid(gvPromotion, lblProCount, emp, "dtPro"); return; }

                if (emp.Rows.Count > 0)
                {
                    RunPerEmployee(IdsOf(emp), "Pro_Monthly_Promotion", (cmd, id) =>
                    {
                        cmd.Parameters.Add("@ID_No", SqlDbType.BigInt).Value = id;
                        cmd.Parameters.Add("@promtion_Types", SqlDbType.VarChar).Value = ddlProType.SelectedItem.Text;
                        cmd.Parameters.Add("@promotion_Designation", SqlDbType.BigInt).Value = long.Parse(ddlProNewDesignation.SelectedValue);
                        cmd.Parameters.Add("@promotion_Catagory", SqlDbType.BigInt).Value = long.Parse(ddlProNewCategory.SelectedValue);
                        cmd.Parameters.Add("@efective_Date", SqlDbType.DateTime).Value = eff;
                        cmd.Parameters.Add("@New_Department", SqlDbType.BigInt).Value = long.Parse(ddlProNewDepartment.SelectedValue);
                        cmd.Parameters.Add("@New_Section", SqlDbType.BigInt).Value = long.Parse(ddlProNewSection.SelectedValue);
                    });
                }

                DataTable after;
                var ids = ParseIds(txtProId.Text);
                if (ids.Count > 0)
                {
                    after = Query("SELECT * FROM View_Promotion");
                    after.DefaultView.RowFilter = "ID_no IN (" + string.Join(",", ids) + ")";
                    after = after.DefaultView.ToTable();
                }
                else
                {
                    using (var con = NewCon())
                    using (var cmd = new SqlCommand("Pro_Monthly_Promotion_View_after_Promotion", con) { CommandType = CommandType.StoredProcedure })
                    {
                        AddFilters(cmd, ddlProStatus, ddlProCategory, ddlProDepartment, ddlProSection, ddlProLine, ddlProDesignation);
                        cmd.Parameters.AddWithValue("@Efective_Date", eff);
                        after = Fill(cmd);
                    }
                }
                BindGrid(gvPromotion, lblProCount, after, "dtPro");
                Toast("Process Successful", true);
            }
            catch (Exception ex) { Toast(Nexa_ERP.Security.ErrorHelper.Safe(ex), false); }
        }

        protected void btnProSave_Click(object sender, EventArgs e)
        {
            Confirm("promotion", "selIdPro", txtProEffDate.Text, "Pro_Monthly_Promotion_Confirm", "Promotion");
        }

        protected void btnProExport_Click(object sender, EventArgs e) { Export("dtPro", "Promotion"); }

        // ================================================================== INCREMENT WITH PROMOTION
        protected void btnIwpShow_Click(object sender, EventArgs e)
        {
            hfActiveTab.Value = "incrementWithPromotion";
            try
            {
                var emp = GetEmployees(txtIwpId.Text, ddlIwpStatus, ddlIwpCategory, ddlIwpDepartment,
                                       ddlIwpSection, ddlIwpLine, ddlIwpDesignation, ddlIwpFromMonth);
                double value; double.TryParse(txtIwpIncValue.Text, out value);
                long type = long.Parse(ddlIwpIncType.SelectedValue);
                long from = type == 2 ? 3 : long.Parse(ddlIwpIncWith.SelectedValue);

                DateTime eff;
                if (type == 0 || from == 0 || !TryDate(txtIwpEffDate.Text, out eff))
                {
                    Toast("Inc. Type, Inc. With ও Effective Date দিন।", false);
                    BindGrid(gvIwp, lblIwpCount, emp, "dtIwp");
                    return;
                }

                var ids = IdsOf(emp);
                if (ids.Count > 0)
                {
                    RunPerEmployee(ids, "Pro_Monthly_Promotion_With_Increment", (cmd, id) =>
                    {
                        cmd.Parameters.Add("@ID_No", SqlDbType.BigInt).Value = id;
                        cmd.Parameters.Add("@increment_type", SqlDbType.BigInt).Value = type;
                        cmd.Parameters.Add("@increment_Value", SqlDbType.Float).Value = value;
                        cmd.Parameters.Add("@increment_from", SqlDbType.BigInt).Value = from;
                        cmd.Parameters.Add("@promtion_Types", SqlDbType.VarChar).Value = "Yes";
                        cmd.Parameters.Add("@promotion_Designation", SqlDbType.BigInt).Value = long.Parse(ddlIwpNewDesignation.SelectedValue);
                        cmd.Parameters.Add("@promotion_Catagory", SqlDbType.BigInt).Value = long.Parse(ddlIwpNewCategory.SelectedValue);
                        cmd.Parameters.Add("@efective_Date", SqlDbType.DateTime).Value = eff;
                        cmd.Parameters.Add("@New_Department", SqlDbType.BigInt).Value = long.Parse(ddlIwpNewDepartment.SelectedValue);
                        cmd.Parameters.Add("@New_Section", SqlDbType.BigInt).Value = long.Parse(ddlIwpNewSection.SelectedValue);
                    });
                }

                DataTable after;
                using (var con = NewCon())
                using (var cmd = new SqlCommand("SELECT * FROM View_Promotion WHERE Efective_Date=@d", con))
                {
                    cmd.Parameters.AddWithValue("@d", eff);
                    after = Fill(cmd);
                }
                if (ids.Count > 0)
                {
                    after.DefaultView.RowFilter = "ID_no IN (" + string.Join(",", ids) + ")";
                    after = after.DefaultView.ToTable();
                }
                else after.Clear();

                BindGrid(gvIwp, lblIwpCount, after, "dtIwp");
                Toast("Process Successful", true);
            }
            catch (Exception ex) { Toast(Nexa_ERP.Security.ErrorHelper.Safe(ex), false); }
        }

        protected void btnIwpPending_Click(object sender, EventArgs e)
        {
            hfActiveTab.Value = "incrementWithPromotion";
            try
            {
                var dt = Query("SELECT * FROM View_Increment_Promotion WHERE Increment_Name='Promotion and Increment' AND Status_Name='Pending'");
                BindGrid(gvIwp, lblIwpCount, dt, "dtIwp");
            }
            catch (Exception ex) { Toast(Nexa_ERP.Security.ErrorHelper.Safe(ex), false); }
        }

        protected void btnIwpSave_Click(object sender, EventArgs e)
        {
            Confirm("incrementWithPromotion", "selIdIwp", txtIwpEffDate.Text, "Pro_Monthly_Promotion_Confirm", "Promotion and Increment");
        }

        protected void btnIwpExport_Click(object sender, EventArgs e) { Export("dtIwp", "IncrementWithPromotion"); }

        // ================================================================== EXCEL UPLOAD
        class UpRow
        {
            public int RowNo;
            public long Id, Type, From, Desig, Cat, Dept, Sec;
            public double Value;
            public DateTime Date;
        }

        static string[] UpColumns(string mode)
        {
            var inc = new[] { "Increment_Type", "Increment_Value", "Increment_From" };
            var pro = new[] { "New_Designation", "New_Category", "New_Department", "New_Section" };
            var list = new List<string> { "ID_No" };
            if (mode != "promotion") list.AddRange(inc);
            if (mode != "increment") list.AddRange(pro);
            list.Add("Effective_Date");
            return list.ToArray();
        }

        // নাম -> কোড
        static Dictionary<string, long> Map(string table, string nameCol, string codeCol)
        {
            var map = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow r in Query("SELECT " + nameCol + ", " + codeCol + " FROM " + table).Rows)
                map[Convert.ToString(r[0]).Trim()] = Convert.ToInt64(r[1]);
            return map;
        }

        static Dictionary<string, Dictionary<string, long>> Lookups()
        {
            return new Dictionary<string, Dictionary<string, long>>
            {
                { "New_Designation", Map("TB_Designation", "Desigation_name", "Designation_Code") },
                { "New_Category",    Map("TB_Catagory", "Catagory_Name", "Catagory_Code") },
                { "New_Department",  Map("TB_Department", "Department_Name", "Department_Code") },
                { "New_Section",     Map("TB_Section", "Section_Name", "Section_Code") }
            };
        }

        // ------------------------------------------------------------ Template
        protected void btnUpTemplate_Click(object sender, EventArgs e)
        {
            string mode = ddlUpMode.SelectedValue;
            var cols = UpColumns(mode);
            var data = new List<string[]> { cols };
            var lists = Lookups().ToDictionary(x => x.Key, x => x.Value.Keys.ToList());

            // নমুনা রো: ID "EX-" দিয়ে শুরু, তাই আপলোডের সময় বাদ যায়
            var today = DateTime.Today;
            string date = new DateTime(today.Year, today.Month, 1).AddMonths(1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            var samples = new[]
            {
                new[] { "EX-1001", "Fixed",      "500", "Gross Salary" },
                new[] { "EX-1002", "Percentage", "5",   "Basic Salary" },
                new[] { "EX-1003", "Percentage", "9",   "Gross Salary" }
            };
            foreach (var x in samples)
                data.Add(cols.Select(col =>
                {
                    if (col == "ID_No") return x[0];
                    if (col == "Increment_Type") return x[1];
                    if (col == "Increment_Value") return x[2];
                    if (col == "Increment_From") return x[3];
                    if (col == "Effective_Date") return date;
                    return lists[col].FirstOrDefault() ?? "";   // ডাটাবেজের আসল নাম
                }).ToArray());

            lists["Increment_Type"] = new List<string> { "Fixed", "Percentage" };
            lists["Increment_From"] = new List<string> { "Basic Salary", "Gross Salary" };
            var listRows = new List<string[]> { lists.Keys.ToArray() };
            for (int i = 0; i < lists.Values.Max(v => v.Count); i++)
                listRows.Add(lists.Values.Select(v => i < v.Count ? v[i] : "").ToArray());

            Response.Clear();
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            Response.AddHeader("Content-Disposition", "attachment; filename=" + mode + "_Template.xlsx");
            Response.BinaryWrite(XlsxLite.Write(data, listRows));
            Response.End();
        }

        // ------------------------------------------------------------ Read + Validate
        static List<UpRow> ReadExcel(Stream stream, string mode, List<string> errors)
        {
            var rows = new List<UpRow>();
            var seen = new HashSet<long>();
            var look = Lookups();

            var sheet = XlsxLite.Read(stream);
            if (!sheet.ContainsKey(1)) { errors.Add("১ নম্বর রো-তে হেডার নেই"); return rows; }
            var head = sheet[1].Where(c => c.Value.Trim() != "")
                               .ToDictionary(c => c.Value.Trim(), c => c.Key, StringComparer.OrdinalIgnoreCase);

            var missing = UpColumns(mode).Where(x => !head.ContainsKey(x)).ToList();
            if (missing.Count > 0) { errors.Add("কলাম পাওয়া যায়নি: " + string.Join(", ", missing)); return rows; }

            foreach (var pair in sheet.Where(x => x.Key > 1))
            {
                int n = pair.Key;
                var row = pair.Value;
                if (row.Values.All(string.IsNullOrWhiteSpace)) continue;
                Func<string, string> get = col => { string v; return row.TryGetValue(head[col], out v) ? v.Trim() : ""; };
                Action<string> err = m => errors.Add("Row " + n + ": " + m);
                if (get("ID_No").StartsWith("EX-", StringComparison.OrdinalIgnoreCase)) continue;   // নমুনা রো
                var u = new UpRow { RowNo = n };

                if (!long.TryParse(get("ID_No"), out u.Id)) { err("ID_No সঠিক নয়"); continue; }
                if (!seen.Add(u.Id)) err("ID " + u.Id + " একাধিকবার আছে");

                // Excel-এ তারিখ সংখ্যা হিসেবে থাকে
                string ds = get("Effective_Date");
                double serial;
                if (double.TryParse(ds, NumberStyles.Float, CultureInfo.InvariantCulture, out serial) && serial > 1 && serial < 2958465)
                    u.Date = DateTime.FromOADate(serial).Date;
                else if (!DateTime.TryParseExact(ds, new[] { "yyyy-MM-dd", "dd-MM-yyyy", "dd/MM/yyyy" },
                         CultureInfo.InvariantCulture, DateTimeStyles.None, out u.Date))
                    err("Effective_Date সঠিক নয়");

                if (mode != "promotion")
                {
                    string type = get("Increment_Type").ToLower();
                    // কোডগুলো Pro_Monthly_Increment অনুযায়ী: Type 2=Fixed, 3=Percentage; From 2=Basic, 3=Gross
                    if (type == "fixed") { u.Type = 2; u.From = 3; }
                    else if (type == "percentage")
                    {
                        u.Type = 3;
                        string from = get("Increment_From").ToLower();
                        if (from == "basic salary") u.From = 2;
                        else if (from == "gross salary") u.From = 3;
                        else err("Increment_From: Basic Salary / Gross Salary");
                    }
                    else err("Increment_Type: Fixed / Percentage");

                    if (!double.TryParse(get("Increment_Value"), NumberStyles.Float, CultureInfo.InvariantCulture, out u.Value) || u.Value <= 0)
                        err("Increment_Value ০-এর বেশি হতে হবে");
                }

                if (mode != "increment")
                {
                    Func<string, long> code = col =>
                    {
                        string name = get(col);
                        long v = 0;
                        if (name != "" && !look[col].TryGetValue(name, out v)) err(col + " '" + name + "' ডাটাবেজে নেই");
                        return v;
                    };
                    u.Desig = code("New_Designation");
                    u.Cat = code("New_Category");
                    u.Dept = code("New_Department");
                    u.Sec = code("New_Section");
                    if (u.Desig + u.Cat + u.Dept + u.Sec == 0) err("অন্তত একটি New_ কলাম পূরণ করুন");
                }
                rows.Add(u);
            }

            if (rows.Count == 0 && errors.Count == 0) errors.Add("ফাইলে কোনো ডাটা নেই");
            if (rows.Select(r => r.Date).Distinct().Count() > 1) errors.Add("এক ফাইলে সব Effective_Date একই হতে হবে");
            return rows;
        }

        // কর্মচারী আছে কি না, একই মাসে আগের এন্ট্রি আছে কি না; খালি New_ ঘরে বর্তমান কোড বসানো
        static void CheckDatabase(List<UpRow> rows, List<string> errors)
        {
            using (var con = NewCon())
            {
                foreach (var u in rows)
                {
                    var dt = new DataTable();
                    using (var da = new SqlDataAdapter(
                        "SELECT Designation_Code, Catagory_Code, Department_Code, Section_Code FROM Employee_information_With_Code WHERE ID_no=@id", con))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@id", u.Id);
                        da.Fill(dt);
                    }
                    if (dt.Rows.Count == 0) { errors.Add("Row " + u.RowNo + ": ID " + u.Id + " পাওয়া যায়নি"); continue; }

                    var cur = dt.Rows[0];
                    Func<int, long> old = i => cur[i] == DBNull.Value ? 0 : Convert.ToInt64(cur[i]);
                    if (u.Desig == 0) u.Desig = old(0);
                    if (u.Cat == 0) u.Cat = old(1);
                    if (u.Dept == 0) u.Dept = old(2);
                    if (u.Sec == 0) u.Sec = old(3);

                    using (var cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Monthly_Increment WHERE ID_no=@id AND YEAR(Efective_Date)=YEAR(@d) " +
                        "AND MONTH(Efective_Date)=MONTH(@d) AND (Increment_Status<>0 OR Efective_Date<>@d)", con))
                    {
                        cmd.Parameters.AddWithValue("@id", u.Id);
                        cmd.Parameters.Add("@d", SqlDbType.DateTime).Value = u.Date;
                        if ((int)cmd.ExecuteScalar() > 0)
                            errors.Add("Row " + u.RowNo + ": ID " + u.Id + " এর এই মাসে আগেই এন্ট্রি আছে");
                    }
                }
            }
        }

        // ------------------------------------------------------------ Upload
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            hfActiveTab.Value = "upload";
            lblUpResult.Text = "";
            try
            {
                if (!fuExcel.HasFile || !fuExcel.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                { Toast(".xlsx ফাইল নির্বাচন করুন।", false); return; }

                string mode = ddlUpMode.SelectedValue;
                var errors = new List<string>();
                var rows = ReadExcel(fuExcel.PostedFile.InputStream, mode, errors);
                if (errors.Count == 0) CheckDatabase(rows, errors);
                if (errors.Count > 0)
                {
                    lblUpResult.Text = string.Join("<br/>", errors.Take(100).Select(x => Server.HtmlEncode(x)));
                    Toast("ফাইলে ভুল আছে, কোনো ডাটা প্রসেস হয়নি।", false);
                    return;
                }

                var map = rows.ToDictionary(r => r.Id);
                string proc = mode == "increment" ? "Pro_Monthly_Increment"
                            : mode == "promotion" ? "Pro_Monthly_Promotion" : "Pro_Monthly_Promotion_With_Increment";

                RunPerEmployee(map.Keys, proc, (cmd, id) =>
                {
                    var u = map[id];
                    cmd.Parameters.AddWithValue("@ID_No", id);
                    cmd.Parameters.Add("@efective_Date", SqlDbType.DateTime).Value = u.Date;
                    if (mode != "promotion")
                    {
                        cmd.Parameters.AddWithValue("@increment_type", u.Type);
                        cmd.Parameters.Add("@increment_Value", SqlDbType.Float).Value = u.Value;
                        cmd.Parameters.AddWithValue("@increment_from", u.From);
                    }
                    if (mode != "increment")
                    {
                        cmd.Parameters.AddWithValue("@promtion_Types", "Yes");
                        cmd.Parameters.AddWithValue("@promotion_Designation", u.Desig);
                        cmd.Parameters.AddWithValue("@promotion_Catagory", u.Cat);
                        cmd.Parameters.AddWithValue("@New_Department", u.Dept);
                        cmd.Parameters.AddWithValue("@New_Section", u.Sec);
                    }
                });

                // সংশ্লিষ্ট ট্যাবের গ্রিডে দেখাও; সেখানকার Save বাটনেই confirm হবে
                DateTime eff = rows[0].Date;
                var result = new DataTable();
                string view = mode == "increment" ? "View_Increment" : "View_Promotion";
                using (var con = NewCon())
                using (var da = new SqlDataAdapter("SELECT * FROM " + view + " WHERE Efective_Date=@d", con))
                {
                    da.SelectCommand.Parameters.Add("@d", SqlDbType.DateTime).Value = eff;
                    da.Fill(result);
                }
                result.DefaultView.RowFilter = "ID_no IN (" + string.Join(",", map.Keys) + ")";
                result = result.DefaultView.ToTable();

                TextBox box = mode == "increment" ? txtIncEffDate : mode == "promotion" ? txtProEffDate : txtIwpEffDate;
                box.Text = eff.ToString("yyyy-MM-dd");

                if (mode == "increment") BindGrid(gvIncrement, lblIncCount, result, "dtInc");
                else if (mode == "promotion") BindGrid(gvPromotion, lblProCount, result, "dtPro");
                else BindGrid(gvIwp, lblIwpCount, result, "dtIwp");

                hfActiveTab.Value = mode;
                Toast(rows.Count + " জন প্রসেস হয়েছে, তালিকায় " + result.Rows.Count + " জন। যাচাই করে Save চাপুন।", true);
            }
            catch (Exception ex) { Toast(Nexa_ERP.Security.ErrorHelper.Safe(ex), false); }
        }
    }

    // কোনো NuGet লাইব্রেরি ছাড়া .xlsx পড়া ও লেখা
    static class XlsxLite
    {
        static readonly XNamespace N = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        static readonly XNamespace R = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        const string Pkg = "http://schemas.openxmlformats.org/package/2006/";
        const string Ct = "application/vnd.openxmlformats-officedocument.spreadsheetml.";

        static XDocument Load(ZipArchive zip, string name)
        {
            var entry = zip.GetEntry(name);
            if (entry == null) return null;
            using (var st = entry.Open()) return XDocument.Load(st);
        }

        // প্রথম শিট: রো নম্বর -> (কলাম নম্বর -> লেখা)
        public static SortedDictionary<int, Dictionary<int, string>> Read(Stream stream)
        {
            using (var zip = new ZipArchive(stream, ZipArchiveMode.Read))
            {
                var ss = Load(zip, "xl/sharedStrings.xml");
                var shared = ss == null ? new List<string>() : ss.Root.Elements(N + "si")
                    .Select(si => string.Concat(si.Descendants(N + "t")
                        .Where(t => t.Parent.Name != N + "rPh").Select(t => t.Value))).ToList();

                string rid = (string)Load(zip, "xl/workbook.xml").Descendants(N + "sheet").First().Attribute(R + "id");
                string target = (string)Load(zip, "xl/_rels/workbook.xml.rels").Root.Elements()
                    .First(x => (string)x.Attribute("Id") == rid).Attribute("Target");
                target = target.StartsWith("/") ? target.TrimStart('/') : "xl/" + target;

                var result = new SortedDictionary<int, Dictionary<int, string>>();
                foreach (var row in Load(zip, target).Descendants(N + "row"))
                {
                    var cells = new Dictionary<int, string>();
                    foreach (var c in row.Elements(N + "c"))
                    {
                        int col = 0;
                        foreach (char ch in ((string)c.Attribute("r")).TakeWhile(char.IsLetter))
                            col = col * 26 + (ch - 'A' + 1);
                        string type = (string)c.Attribute("t");
                        string v = (string)c.Element(N + "v") ?? "";
                        if (type == "s" && v != "") v = shared[int.Parse(v)];
                        else if (type == "inlineStr") v = string.Concat(c.Descendants(N + "t").Select(t => t.Value));
                        cells[col] = v;
                    }
                    result[(int)row.Attribute("r")] = cells;
                }
                return result;
            }
        }

        // Data ও Lists দুই শিটের ফাইল
        public static byte[] Write(List<string[]> data, List<string[]> lists)
        {
            using (var ms = new MemoryStream())
            {
                using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
                {
                    Action<string, string> add = (name, xml) =>
                    {
                        using (var w = new StreamWriter(zip.CreateEntry(name).Open(), new UTF8Encoding(false))) w.Write(xml);
                    };
                    Func<string, string, string> over = (part, kind) =>
                        "<Override PartName='/xl/" + part + "' ContentType='" + Ct + kind + "+xml'/>";
                    Func<string, string, string, string> rel = (id, type, to) =>
                        "<Relationship Id='" + id + "' Type='" + R.NamespaceName + "/" + type + "' Target='" + to + "'/>";
                    Func<List<string[]>, string> sheet = rows => new XElement(N + "worksheet",
                        new XElement(N + "sheetFormatPr", new XAttribute("defaultColWidth", 22), new XAttribute("defaultRowHeight", 15)),
                        new XElement(N + "sheetData", rows.Select(r => new XElement(N + "row",
                            r.Select(v => new XElement(N + "c", new XAttribute("t", "inlineStr"),
                                new XElement(N + "is", new XElement(N + "t", v)))))))).ToString();

                    add("[Content_Types].xml", "<Types xmlns='" + Pkg + "content-types'>" +
                        "<Default Extension='rels' ContentType='application/vnd.openxmlformats-package.relationships+xml'/>" +
                        over("workbook.xml", "sheet.main") + over("worksheets/sheet1.xml", "worksheet") +
                        over("worksheets/sheet2.xml", "worksheet") + "</Types>");
                    add("_rels/.rels", "<Relationships xmlns='" + Pkg + "relationships'>" +
                        rel("rId1", "officeDocument", "xl/workbook.xml") + "</Relationships>");
                    add("xl/workbook.xml", "<workbook xmlns='" + N.NamespaceName + "' xmlns:r='" + R.NamespaceName + "'><sheets>" +
                        "<sheet name='Data' sheetId='1' r:id='rId1'/><sheet name='Lists' sheetId='2' r:id='rId2'/></sheets></workbook>");
                    add("xl/_rels/workbook.xml.rels", "<Relationships xmlns='" + Pkg + "relationships'>" +
                        rel("rId1", "worksheet", "worksheets/sheet1.xml") + rel("rId2", "worksheet", "worksheets/sheet2.xml") + "</Relationships>");
                    add("xl/worksheets/sheet1.xml", sheet(data));
                    add("xl/worksheets/sheet2.xml", sheet(lists));
                }
                return ms.ToArray();
            }
        }
    }
}
