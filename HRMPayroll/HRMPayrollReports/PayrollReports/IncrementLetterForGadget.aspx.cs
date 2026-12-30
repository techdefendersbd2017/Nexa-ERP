using Nexa_ERP.Connection;
using Nexa_ERP.HRMPayroll.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;

namespace Nexa_ERP.HRMPayroll.HRMPayrollReports.PayrollReports
{
    public partial class IncrementLetterForGadget : System.Web.UI.Page
    {
        PayrollDB conn = new PayrollDB();

        // বাংলা লেখা হিজিবিজি দেখালে "SutonnyMJ" দিন
        protected const string DbFont = "inherit";

        long rc;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!long.TryParse(Request.QueryString["rc"], out rc))
            {
                lblMsg.Text = "রিপোর্ট ব্যাচ নম্বর (rc) পাওয়া যায়নি। Payroll_Reports পেজ থেকে রিপোর্ট খুলুন।";
                return;
            }
            if (!IsPostBack) Run(BindReport);
        }

        void Run(Action work)
        {
            try { work(); }
            catch (Exception ex) { lblMsg.Text = "ডাটা লোড ব্যর্থ: " + Server.HtmlEncode(ex.Message); }
        }

        // Pay_slip_bangla_original পেজের মতো একই কানেকশন
        SqlConnection Open()
        {
            SqlConnection con = conn.openConnection();
            if (con.State != ConnectionState.Open) con.Open();
            return con;
        }

        static string Mime(byte[] b)
        {
            if (b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47) return "image/png";
            if (b[0] == 0xFF && b[1] == 0xD8) return "image/jpeg";
            if (b[0] == 0x47 && b[1] == 0x49 && b[2] == 0x46) return "image/gif";
            if (b[0] == 0x42 && b[1] == 0x4D) return "image/bmp";
            return null;
        }

        static string Img(object value, string style)
        {
            byte[] b = value as byte[];
            if (b == null || b.Length < 4 || Mime(b) == null) return "";
            return "<img alt='' style='" + style + "' src='data:" + Mime(b) + ";base64," + Convert.ToBase64String(b) + "' />";
        }

        void BindReport()
        {
            const string sql = @"
SELECT * FROM (
SELECT n.ID_no, n.Bangla_name, n.Joining_Date,
    od.Designation_Bangla AS Old_Designation_Bangla, nd.Designation_Bangla AS New_Designation_Bangla,
    d.Bangla_Name AS Old_Department_Name_Bangla, s.Section_bangla_Name AS Old_Section_bangla_Name,
    m.Efective_Date, m.Old_Gross_Salary, m.Increment_Amount, m.New_Gross, m.Increment_Status, m.Promotion_Status,
    b.Basic_Salary, b.Hous_Rant, b.Food_Allowance, b.Medicl_Allowance, b.Transport_Allowance, b.OT_Rate,
    c.Conmany_Bangla, c.Bangla_Address, c.Company_Logo, z.User_ID, z.From_Code,
    od.Old_Grade AS Old_Grade, nd.Grade AS New_Grade,
    ROW_NUMBER() OVER (PARTITION BY n.ID_no ORDER BY m.Efective_Date DESC) AS rn
FROM Employee_information_new n
INNER JOIN Employee_information_With_Code w ON n.ID_no = w.ID_no
INNER JOIN Monthly_Increment m ON w.ID_no = m.ID_no
INNER JOIN TB_Designation od ON m.Old_Designation = od.Designation_Code
INNER JOIN TB_Designation nd ON m.Promotion_Designation = nd.Designation_Code
INNER JOIN TB_Department d ON m.Old_Department = d.Department_Code
INNER JOIN TB_Section s ON m.Old_Section = s.Section_Code
INNER JOIN Brack_Down_System b ON w.ID_no = b.ID_no
INNER JOIN TB_Company c ON w.Company_Code = c.Company_Code
INNER JOIN z_Test_ID z ON n.ID_no = z.ID_No
WHERE z.User_ID = @u AND z.From_Code = @rc
) t
WHERE rn = 1
ORDER BY ID_no";

            var t = new DataTable();
            using (SqlConnection con = Open())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.CommandTimeout = 120;
                cmd.Parameters.Add("@u", SqlDbType.BigInt).Value = HRFilters.UserCode;
                cmd.Parameters.Add("@rc", SqlDbType.BigInt).Value = rc;
                using (var da = new SqlDataAdapter(cmd)) da.Fill(t);
            }

            var list = new List<object>();
            foreach (DataRow r in t.Rows)
            {
                decimal gross = Num(r["Old_Gross_Salary"]);

                // ২০২৩ গেজেটের আগের ভাতা। সাধারণ ইনক্রিমেন্টে Brack_Down_System এর বর্তমান ভাতা ব্যবহার করুন
                decimal medical = 750, food = 1250, transport = 450;

                // বাড়ী ভাড়া = মূলের ৫০%। বাকি পয়সা বাড়ী ভাড়ায় যায়, যাতে মোট ঠিক থাকে
                decimal fixedPart = medical + food + transport;
                decimal basic = Math.Round((gross - fixedPart) / 1.5m, 0, MidpointRounding.AwayFromZero);

                list.Add(new
                {
                    Logo = Img(r["Company_Logo"], ""),
                    Company = r["Conmany_Bangla"].ToString(),
                    Address = r["Bangla_Address"].ToString(),
                    Name = r["Bangla_name"].ToString(),
                    Card = Bn(r["ID_no"].ToString()),
                    Joining = Date(r["Joining_Date"]),
                    Effective = Date(r["Efective_Date"]),
                    Section = r["Old_Department_Name_Bangla"] + "-" + r["Old_Section_bangla_Name"],
                    OldDesig = r["Old_Designation_Bangla"].ToString(),
                    NewDesig = r["New_Designation_Bangla"].ToString(),
                    OldGrade = Bn(r["Old_Grade"].ToString()),
                    NewGrade = Bn(r["New_Grade"].ToString()),
                    OldBasic = Money(basic),
                    OldRent = Money(gross - fixedPart - basic),
                    OldMedical = Money(medical),
                    OldFood = Money(food),
                    OldTransport = Money(transport),
                    OldGross = Money(gross),
                    Basic = Money(Num(r["Basic_Salary"])),
                    Rent = Money(Num(r["Hous_Rant"])),
                    Medical = Money(Num(r["Medicl_Allowance"])),
                    Food = Money(Num(r["Food_Allowance"])),
                    Transport = Money(Num(r["Transport_Allowance"])),
                    NewGross = Money(Num(r["New_Gross"]))
                });
            }
            rpt.DataSource = list;
            rpt.DataBind();
            if (list.Count == 0) lblMsg.Text = "কোনো তথ্য পাওয়া যায়নি।";
        }

        static decimal Num(object v) { return v == DBNull.Value ? 0 : Convert.ToDecimal(v); }
        static string Money(decimal v) { return Bn(v.ToString("N0", new CultureInfo("en-IN"))); }
        static string Date(object v) { return v == DBNull.Value ? "" : Bn(Convert.ToDateTime(v).ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)); }
        static string Bn(string s) { return new string(s.Select(c => c >= '0' && c <= '9' ? (char)('০' + (c - '0')) : c).ToArray()); }
    }
}