using Nexa_ERP.Connection;
using Nexa_ERP.HRMPayroll.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;

namespace Nexa_ERP.HRMPayroll.HRMPayrollReports.PayrollReports
{
    public partial class SalarySheetBangla : System.Web.UI.Page
    {
        PayrollDB conn = new PayrollDB();

        // আলাদা View লাগে না: আপনার SQL সরাসরি এখানে বসানো আছে (derived table হিসেবে ব্যবহার হয়)।
        const string SalarySelect =
            @"SELECT Employee_information_new.ID_no, TB_Designation.Designation_Bangla, TB_Designation.Grade, TB_Department.Bangla_Name AS Department, TB_Section.Section_bangla_Name, TB_Section.Section_Name,
                     TB_Designation.Desigation_name, TB_Department.Department_Name, Salary_Sheet_Information.Years, Salary_Sheet_Information.Months, Employee_information_new.Name,
                     Employee_information_new.Bangla_name, Employee_information_new.Joining_Date, Seperation_Status.Seperation_Name, TB_Line.Line_Name, TB_Line.Line_bangla_Name,
                     Salary_Sheet_Information.Bank_Holder, Salary_Sheet_Information.Bank_Account_Number, Salary_Sheet_Information.Old_Gross_Salary, Salary_Sheet_Information.Increment_Amount,
                     Salary_Sheet_Information.New_Gross_Salary, Salary_Sheet_Information.Basic_Salary, Salary_Sheet_Information.House_Rant, Salary_Sheet_Information.Medical_Allowance,
                     Salary_Sheet_Information.Convance_Allowance, Salary_Sheet_Information.Food_Allowance, Salary_Sheet_Information.Festival_Holiday, Salary_Sheet_Information.Casual_Leave,
                     Salary_Sheet_Information.Medival_Leave, Salary_Sheet_Information.Compansation_Leave, Salary_Sheet_Information.Earn_Leave, Salary_Sheet_Information.Meternaty_Leave,
                     Salary_Sheet_Information.Weekend_Leave, Salary_Sheet_Information.Special_Leave, Salary_Sheet_Information.General_Others_Leave, Salary_Sheet_Information.Present_Days,
                     Salary_Sheet_Information.Late_Days, Salary_Sheet_Information.Absent_Days, Salary_Sheet_Information.Total_Days, Salary_Sheet_Information.Gross_Payable_Amount,
                     Salary_Sheet_Information.Lanch_out_Minite, Salary_Sheet_Information.Lanch_out_Minite_Rate, Salary_Sheet_Information.OT_Rate, Salary_Sheet_Information.Compliance_OT_Hours,
                     Salary_Sheet_Information.Compliance_OT_Min, Salary_Sheet_Information.Compliance_OT_Amount, Salary_Sheet_Information.Extra_OT_Hours, Salary_Sheet_Information.Extra_OT_Min,
                     Salary_Sheet_Information.Extra_OT_Amount, Salary_Sheet_Information.Attendance_Bonus, Salary_Sheet_Information.Night_Bill_Amount, Salary_Sheet_Information.Holiday_Bill_Amount,
                     Salary_Sheet_Information.Others_Bill_Amount, Salary_Sheet_Information.Grand_total, Salary_Sheet_Information.Complicance_Grand_total, Salary_Sheet_Information.Absent_Deduction,
                     Salary_Sheet_Information.Lanch_out_Deduction, Salary_Sheet_Information.Lanch_Deduction, Salary_Sheet_Information.Salary_Advance_Deduction, Salary_Sheet_Information.Tax_Deduction,
                     Salary_Sheet_Information.Stamp_Deduction, Salary_Sheet_Information.Others_Deduction, Salary_Sheet_Information.Total_Deduction, Salary_Sheet_Information.Net_Pay_Amount,
                     Salary_Sheet_Information.Compliance_Net_Payment, TB_Company.Company_Name, TB_Company.Conmany_Bangla, TB_Company.Address, TB_Company.Bangla_Address, z_Test_ID.User_ID,
                     z_Test_ID.From_Code, TB_Catagory.Catagory_Name, Salary_Sheet_Information.Separetion_Date
              FROM Employee_information_new INNER JOIN
                     Salary_Sheet_Information ON Employee_information_new.ID_no = Salary_Sheet_Information.ID_no INNER JOIN
                     Seperation_Status ON Salary_Sheet_Information.Employee_Status = Seperation_Status.Seperation_Code INNER JOIN
                     TB_Department ON Salary_Sheet_Information.Dempartment_Code = TB_Department.Department_Code INNER JOIN
                     TB_Section ON Salary_Sheet_Information.Section_Code = TB_Section.Section_Code INNER JOIN
                     TB_Line ON Salary_Sheet_Information.Line_Code = TB_Line.Line_Code INNER JOIN
                     TB_Designation ON Salary_Sheet_Information.Designation_Code = TB_Designation.Designation_Code INNER JOIN
                     Employee_information_With_Code ON Employee_information_new.ID_no = Employee_information_With_Code.ID_no INNER JOIN
                     TB_Company ON Employee_information_With_Code.Company_Code = TB_Company.Company_Code INNER JOIN
                     z_Test_ID ON Employee_information_new.ID_no = z_Test_ID.ID_No INNER JOIN
                     TB_Catagory ON Salary_Sheet_Information.Catagory_Code = TB_Catagory.Catagory_Code";

        // ছবির টেবিল: Emp_Photo (Emp_no, Photo, N_photo)। Report With Photo টিক থাকলেই শুধু যুক্ত হয়।
        const string PhotoTable = "dbo.Emp_Photo";
        const string PhotoApply =
            " OUTER APPLY (SELECT TOP 1 ep.Photo AS Emp_Photo, ep.N_photo AS Emp_NPhoto FROM " + PhotoTable +
            " ep WHERE ep.Emp_no = Employee_information_new.ID_no) ph";

        static readonly string[] BnMonths = { "জানুয়ারি", "ফেব্রুয়ারি", "মার্চ", "এপ্রিল", "মে", "জুন", "জুলাই", "আগস্ট", "সেপ্টেম্বর", "অক্টোবর", "নভেম্বর", "ডিসেম্বর" };
        static readonly CultureInfo CI = CultureInfo.InvariantCulture;

        // PDF এর মতো প্রতি পৃষ্ঠায় ১০টি সারি (শেষ পৃষ্ঠায় "মোট" সারিও একটি সারি ধরা হয়)
        const int RowsPerPage = 10;

        // ---------- সেটিং (NexaMaster ডাটাবেসে সেভ হয়) ----------
        // একই ReportKey + UserCode এর জন্য: কলামের সেটিং Report_Column_Settings এ, স্বাক্ষরের সেটিং Report_Signature_Settings এ।
        const string ReportKey = "SalarySheetBangla";
        const int MaxSigns = 10;       // সর্বোচ্চ স্বাক্ষর সংখ্যা
        const int MaxSignLen = 60;     // প্রতিটি স্বাক্ষরের সর্বোচ্চ অক্ষর

        bool compliance;          // Report Type এর নামে "Compliance" থাকলে Compliance হিসাব
        bool photo;               // Report With Photo টিক দেওয়া থাকলে true (query string: photo=1)
        string reportName = "";   // Report Type এর নাম (rn)
        List<SigItem> signs;      // এই ইউজারের স্বাক্ষরের তালিকা (সেভ করা বা ডিফল্ট)

        // ডাটাবেসে জমা থাকা একটি কলামের অবস্থা: k = কলামের key, v = দেখাবে কিনা
        public class ColSet
        {
            public string k { get; set; }
            public bool v { get; set; }
        }

        // ডাটাবেসে জমা থাকা একটি স্বাক্ষর: t = লেখা, v = দেখাবে কিনা (তালিকার ক্রমই ফুটারের ক্রম)
        public class SigItem
        {
            public string t { get; set; }
            public bool v { get; set; }
        }

        // ---------- কলামের বর্ণনা ----------
        class Cn
        {
            public string Key;
            public string Label;
            public bool Ident;
            public bool Visible = true;

            public double W;
            public string Head;
            public string[] StackHead;
            public string Group;
            public bool VHead;
            public int Rot;                  // 0 = কখনো না, 1 = সবসময়, 2 = লেখা বড় হলে খাড়া
            public bool Left;
            public bool Bold;
            public bool Raw;
            public Func<DataRow, int, string[]> Val;
            public Func<List<DataRow>, string[]> Tot;
            public string FS;   // ফন্ট সাইজ (যেমন "13px")
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // সেটিং সেভ/রিসেটের অনুরোধ (JS থেকে POST আসে) — রিপোর্ট আঁকার আগেই শেষ
            string act = Request.QueryString["action"];
            if (act == "savecols") { SaveColumns(); return; }
            if (act == "savesign") { SaveSigns(); return; }

            string rcStr = Request.QueryString["rc"];
            reportName = Request.QueryString["rn"] ?? "";
            compliance = reportName.IndexOf("compliance", StringComparison.OrdinalIgnoreCase) >= 0;
            photo = Request.QueryString["photo"] == "1";

            long rc;
            if (!long.TryParse(rcStr, out rc))
            {
                Msg("রিপোর্ট ব্যাচ নম্বর (rc) পাওয়া যায়নি। Payroll_Reports পেজ থেকে রিপোর্ট খুলুন।");
                return;
            }

            DateTime from;
            if (!DateTime.TryParseExact(Request.QueryString["from"] ?? "", "yyyy-MM-dd", CI, DateTimeStyles.None, out from))
                from = DateTime.Today;

            DataTable dt;
            try
            {
                dt = LoadData(rc, from.Year, from.Month);
            }
            catch (Exception ex)
            {
                Msg("ডাটা লোড ব্যর্থ: " + Nexa_ERP.Security.ErrorHelper.Safe(ex));
                return;
            }

            if (dt.Rows.Count == 0)
            {
                Msg("নির্বাচিত কর্মচারী ও মাস (" + BnMonths[from.Month - 1] + "-" + Bn(from.Year.ToString()) + ") এর কোনো বেতন তথ্য পাওয়া যায়নি।");
                return;
            }

            litReport.Text = BuildReport(dt, from);
        }

        DataTable LoadData(long rc, int year, int month)
        {
            using (SqlConnection con = conn.openConnection())
            {
                if (con.State != ConnectionState.Open) con.Open();

                string sel = SalarySelect;
                if (photo)
                {
                    sel = sel.Replace("SELECT Employee_information_new.ID_no,",
                                      "SELECT Employee_information_new.ID_no, ph.Emp_Photo, ph.Emp_NPhoto,");
                    sel += PhotoApply;
                }

                string sql = "SELECT v.* FROM (" + sel + ") v" +
                             " WHERE User_ID=@u AND From_Code=@rc" +
                             " AND TRY_CAST(Years AS int)=@y AND TRY_CAST(Months AS int)=@m";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.CommandTimeout = 120;
                    cmd.Parameters.Add("@u", SqlDbType.BigInt).Value = HRFilters.UserCode;
                    cmd.Parameters.Add("@rc", SqlDbType.BigInt).Value = rc;
                    cmd.Parameters.Add("@y", SqlDbType.Int).Value = year;
                    cmd.Parameters.Add("@m", SqlDbType.Int).Value = month;

                    var dt = new DataTable();
                    using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
                    return dt;
                }
            }
        }

        // ================= কলামের তালিকা (ডিফল্ট ক্রম, PDF এর ক্রমে) =================
        List<Cn> BuildCols()
        {
            var c = new List<Cn>();

            c.Add(new Cn { Key = "sl", Ident = true, W = 21, Head = "ক্রমিক নং", VHead = true, Val = (r, i) => new[] { Bn((i + 1).ToString()) } });
            c.Add(new Cn { Key = "name", Ident = true, W = 92, Head = "নাম", Left = true, FS = "20PX", Val = (r, i) => new[] { Pick(r, "Bangla_name", "Name") } });

            if (photo)
                c.Add(new Cn { Key = "photo", Ident = true, W = 36, Head = "ছবি", Raw = true, Val = (r, i) => new[] { PhotoHtml(r) } });

            c.Add(new Cn { Key = "card", Ident = true, W = 18, Head = "কার্ড", VHead = true, Rot = 1, Val = (r, i) => new[] { Bn(S(r, "ID_no")) } });
            c.Add(new Cn { Key = "line", Ident = true, W = 21, Head = "লাইন", VHead = true, Rot = 2, Val = (r, i) => new[] { Bn(Pick(r, "Line_bangla_Name", "Line_Name")) } });
            c.Add(new Cn { Key = "join", Ident = true, W = 18, Head = "যোগদানের তারিখ", VHead = true, Rot = 1, Val = (r, i) => new[] { Bn(Dt(r, "Joining_Date")) } });
            c.Add(new Cn { Key = "grade", Ident = true, W = 20, Head = "গ্রেড", VHead = true, Val = (r, i) => new[] { Bn(S(r, "Grade")) } });
            c.Add(new Cn { Key = "desig", Ident = true, W = 71, Head = "পদবী", Bold = true, Val = (r, i) => new[] { Pick(r, "Designation_Bangla", "Desigation_name") } });

            string dtl = "বিস্তারিত";
            c.Add(Money("মূল বেতন", 18, "Basic_Salary", false, dtl));
            c.Add(Money("বাড়ি ভাড়া", 18, "House_Rant", false, dtl));
            var oth = new Cn { Key = "detail_other", Label = "বিস্তারিত › অন্যান্য (চিকিৎসা + যাতায়াত + খাদ্য)", W = 18, Head = "অন্যান্য", VHead = true, Group = dtl, Rot = 2 };
            oth.Val = (r, i) => new[] { M(D(r, "Medical_Allowance") + D(r, "Convance_Allowance") + D(r, "Food_Allowance")) };
            c.Add(oth);

            c.Add(Money("পূর্বের মোট বেতন", 19, "Old_Gross_Salary", false));
            c.Add(Money("মজুরী বৃদ্ধি", 18, "Increment_Amount", false));
            c.Add(Money("বর্তমান মোট বেতন", 18, "New_Gross_Salary", true));

            string lg = "ছুটির হিসাব";
            c.Add(Cnt("উৎসব", 14, "Festival_Holiday", lg));
            c.Add(Cnt("নৈমিত্তিক", 14, "Casual_Leave", lg));
            c.Add(Cnt("অসুস্থতা", 14, "Medival_Leave", lg));
            c.Add(Cnt("ক্ষতিপূরণ মূলক", 14, "Compansation_Leave", lg));
            c.Add(Cnt("অন্যান্য", 14, "General_Others_Leave", lg));
            c.Add(Cnt("অর্জিত", 14, "Earn_Leave", lg));
            c.Add(Cnt("মাতৃত্ব / ১৩-১", 14, "Meternaty_Leave", lg));
            c.Add(Cnt("সাপ্তাহিক", 14, "Weekend_Leave", lg));
            c.Add(Cnt("বিশেষ ছুটি", 14, "Special_Leave", lg));

            c.Add(Cnt("উপস্থিত", 16, "Present_Days", null));
            c.Add(Cnt("বিলম্ব দিন", 16, "Late_Days", null));
            c.Add(Cnt("অনুপস্থিত", 16, "Absent_Days", null));
            var td = Cnt("মোট দিন", 16, "Total_Days", null); td.Bold = true; c.Add(td);
            c.Add(Cnt("লাঞ্চআউট মিনিট", 16, "Lanch_out_Minite", null));
            c.Add(Money("প্রদেয় টাকা", 19, "Gross_Payable_Amount", true));

            c.Add(new Cn
            {
                Key = "ot",
                Label = "ওভার টাইম (প্রতি ঘন্টা / মোট ঘন্টা / মোট টাকা)",
                W = 50,
                StackHead = new[] { "ওভার", "প্রতি ঘন্টা", "মোট ঘন্টা", "মোট টাকা" },
                Val = (r, i) => new[] {
                    H2(D(r, "OT_Rate")),
                    H2(OtHrs(r, "Extra_OT_Hours", "Extra_OT_Min")),
                    M(D(r, "Extra_OT_Amount")) },
                Tot = l => new[] {
                    "",
                    H2(l.Sum(x => OtHrs(x, "Extra_OT_Hours", "Extra_OT_Min"))),
                    P(l.Sum(x => D(x, "Extra_OT_Amount"))) }
            });

            c.Add(Money("হাজিরা বোনাস", 17, "Attendance_Bonus", true));
            c.Add(Money("নাইট বিল", 17, "Night_Bill_Amount", true));
            c.Add(Money("হলিডে বিল", 17, "Holiday_Bill_Amount", true));
            var ob = Money("অন্যান্য", 17, "Others_Bill_Amount", true); ob.Label = "অন্যান্য বিল"; c.Add(ob);
            c.Add(new Cn
            {
                Key = "grand",
                W = 24,
                Head = "মোট টাকা",
                VHead = true,
                Rot = 2,
                Val = (r, i) => new[] { M(GrandOf(r)) },
                Tot = l => new[] { P(l.Sum(x => GrandOf(x))) }
            });

            string dg = "কর্তন";
            c.Add(Money("অনুপস্থিত", 17, "Absent_Deduction", true, dg));
            c.Add(Money("লাঞ্চ আউট", 17, "Lanch_out_Deduction", true, dg));
            c.Add(Money("লাঞ্চ", 17, "Lanch_Deduction", true, dg));
            c.Add(Money("অগ্রীম", 17, "Salary_Advance_Deduction", true, dg));
            c.Add(Money("অন্যান্য", 17, "Others_Deduction", true, dg));
            c.Add(Money("স্ট্যাম্প", 17, "Stamp_Deduction", true, dg));

            c.Add(new Cn
            {
                Key = "net",
                W = 38,
                Head = "মোট প্রদেয় টাকা",
                Bold = true,
                Val = (r, i) => new[] { M(NetOf(r)) },
                Tot = l => new[] { P(l.Sum(x => NetOf(x))) }
            });
            c.Add(new Cn { Key = "sign", W = 90, Head = "স্বাক্ষর", Val = (r, i) => new[] { "" } });

            return c;
        }

        static Cn Money(string head, double w, string field, bool total, string group = null)
        {
            var c = new Cn { Key = field, W = w, Head = head, VHead = true, Group = group, Rot = 2 };
            c.Val = (r, i) => new[] { M(D(r, field)) };
            if (total) c.Tot = l => new[] { P(l.Sum(x => D(x, field))) };
            return c;
        }

        static Cn Cnt(string head, double w, string field, string group)
        {
            var c = new Cn { Key = field, W = w, Head = head, VHead = true, Group = group };
            c.Val = (r, i) => new[] { Dy(D(r, field)) };
            return c;
        }

        decimal GrandOf(DataRow r) { return compliance ? D(r, "Complicance_Grand_total") : D(r, "Grand_total"); }
        decimal NetOf(DataRow r) { return compliance ? D(r, "Compliance_Net_Payment") : D(r, "Net_Pay_Amount"); }
        static decimal OtHrs(DataRow r, string h, string m) { return D(r, h) + D(r, m) / 60m; }

        // ================= কলাম সেটিং: লোড / প্রয়োগ / সেভ =================
        static string LabelOf(Cn c)
        {
            if (!string.IsNullOrEmpty(c.Label)) return c.Label;
            string h = c.Head ?? (c.StackHead != null ? c.StackHead[0] : "");
            return c.Group != null ? c.Group + " › " + h : h;
        }

        List<ColSet> LoadSettings()
        {
            try
            {
                using (SqlConnection con = new Database_Connection().openConnection())
                using (var cmd = new SqlCommand(
                    "IF OBJECT_ID('dbo.Report_Column_Settings','U') IS NULL SELECT NULL " +
                    "ELSE SELECT ColumnsJson FROM dbo.Report_Column_Settings WHERE ReportKey=@r AND UserCode=@u", con))
                {
                    cmd.Parameters.Add("@r", SqlDbType.NVarChar, 100).Value = ReportKey;
                    cmd.Parameters.Add("@u", SqlDbType.BigInt).Value = HRFilters.UserCode;
                    object o = cmd.ExecuteScalar();
                    if (o == null || o == DBNull.Value) return null;
                    return new JavaScriptSerializer().Deserialize<List<ColSet>>(Convert.ToString(o));
                }
            }
            catch
            {
                return null;
            }
        }

        List<Cn> ApplySettings(List<Cn> defs)
        {
            var saved = LoadSettings();
            if (saved == null || saved.Count == 0) return defs;

            var res = new List<Cn>();
            foreach (var s in saved)
            {
                var c = defs.FirstOrDefault(x => x.Key == s.k);
                if (c != null && !res.Contains(c)) { c.Visible = s.v; res.Add(c); }
            }

            for (int i = 0; i < defs.Count; i++)
            {
                if (res.Contains(defs[i])) continue;
                int pos = 0;
                for (int j = i - 1; j >= 0; j--)
                {
                    int idx = res.IndexOf(defs[j]);
                    if (idx >= 0) { pos = idx + 1; break; }
                }
                defs[i].Visible = true;
                res.Insert(pos, defs[i]);
            }

            if (!res.Any(x => x.Visible)) foreach (var x in res) x.Visible = true;
            return res;
        }

        string ColsScript(List<Cn> all)
        {
            string json = new JavaScriptSerializer().Serialize(
                all.Select(c => new { k = c.Key, t = LabelOf(c), v = c.Visible }).ToList());
            json = json.Replace("</", "<\\/");
            return "<script>window.RPT_COLS=" + json + ";</script>";
        }

        void SaveColumns()
        {
            var ser = new JavaScriptSerializer();
            bool ok = false;
            string msg = "";

            try
            {
                bool reset = Request.Form["reset"] == "1";
                string json = Request.Form["json"] ?? "";

                using (SqlConnection con = new Database_Connection().openConnection())
                {
                    EnsureTable(con);

                    if (reset)
                    {
                        using (var cmd = new SqlCommand("DELETE FROM dbo.Report_Column_Settings WHERE ReportKey=@r AND UserCode=@u", con))
                        {
                            cmd.Parameters.Add("@r", SqlDbType.NVarChar, 100).Value = ReportKey;
                            cmd.Parameters.Add("@u", SqlDbType.BigInt).Value = HRFilters.UserCode;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        var list = ser.Deserialize<List<ColSet>>(json);
                        if (list == null || list.Count == 0 || !list.Any(x => x.v))
                            throw new Exception("কমপক্ষে একটি কলাম দেখাতে হবে।");

                        string clean = ser.Serialize(list.Select(x => new ColSet { k = x.k, v = x.v }).ToList());

                        using (var cmd = new SqlCommand(
                            "UPDATE dbo.Report_Column_Settings SET ColumnsJson=@j, UpdatedAt=GETDATE() WHERE ReportKey=@r AND UserCode=@u; " +
                            "IF @@ROWCOUNT=0 INSERT INTO dbo.Report_Column_Settings (ReportKey, UserCode, ColumnsJson) VALUES (@r, @u, @j);", con))
                        {
                            cmd.Parameters.Add("@r", SqlDbType.NVarChar, 100).Value = ReportKey;
                            cmd.Parameters.Add("@u", SqlDbType.BigInt).Value = HRFilters.UserCode;
                            cmd.Parameters.Add("@j", SqlDbType.NVarChar, -1).Value = clean;
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                ok = true;
            }
            catch (Exception ex)
            {
                msg = Nexa_ERP.Security.ErrorHelper.Safe(ex);
            }

            Response.Clear();
            Response.ContentType = "application/json";
            Response.Write(ser.Serialize(new { ok = ok, msg = msg }));
            Response.End();
        }

        static void EnsureTable(SqlConnection con)
        {
            using (var cmd = new SqlCommand(
                "IF OBJECT_ID('dbo.Report_Column_Settings','U') IS NULL " +
                "CREATE TABLE dbo.Report_Column_Settings (" +
                " ID int IDENTITY(1,1) PRIMARY KEY," +
                " ReportKey nvarchar(100) NOT NULL," +
                " UserCode bigint NOT NULL," +
                " ColumnsJson nvarchar(max) NOT NULL," +
                " UpdatedAt datetime NOT NULL DEFAULT GETDATE()," +
                " CONSTRAINT UQ_Report_Column_Settings UNIQUE (ReportKey, UserCode))", con))
            {
                cmd.ExecuteNonQuery();
            }
        }

        // ================= স্বাক্ষর সেটিং: ডিফল্ট / লোড / সেভ =================

        // ডাটাবেসে কিছু সেভ না থাকলে এই ছয়টি স্বাক্ষর আসে (আগের মতোই)
        static List<SigItem> DefaultSigns()
        {
            return new List<SigItem>
            {
                new SigItem { t = "Prepared By", v = true },
                new SigItem { t = "HR Depart.", v = true },
                new SigItem { t = "Manager (HR & Comp.)", v = true },
                new SigItem { t = "Accounts Department", v = true },
                new SigItem { t = "GM (Marketing & Operation)", v = true },
                new SigItem { t = "Managing Director", v = true }
            };
        }

        // এই ইউজারের সেভ করা স্বাক্ষর। সেভ না থাকলে বা ডাটাবেসে সমস্যা হলে null (= ডিফল্ট)।
        // ফাঁকা তালিকা "[]" সেভ থাকলে ফাঁকা তালিকাই ফেরে (মানে ইউজার সব স্বাক্ষর মুছে দিয়েছে)।
        List<SigItem> LoadSigns()
        {
            try
            {
                using (SqlConnection con = new Database_Connection().openConnection())
                using (var cmd = new SqlCommand(
                    "IF OBJECT_ID('dbo.Report_Signature_Settings','U') IS NULL SELECT NULL " +
                    "ELSE SELECT SignJson FROM dbo.Report_Signature_Settings WHERE ReportKey=@r AND UserCode=@u", con))
                {
                    cmd.Parameters.Add("@r", SqlDbType.NVarChar, 100).Value = ReportKey;
                    cmd.Parameters.Add("@u", SqlDbType.BigInt).Value = HRFilters.UserCode;
                    object o = cmd.ExecuteScalar();
                    if (o == null || o == DBNull.Value) return null;
                    var list = new JavaScriptSerializer().Deserialize<List<SigItem>>(Convert.ToString(o));
                    return list;
                }
            }
            catch
            {
                return null;   // সেটিং না পেলেও রিপোর্ট ডিফল্ট স্বাক্ষরে ঠিকই খুলবে
            }
        }

        // JS এর "Signature Setup" ডায়ালগের জন্য তালিকা
        string SignsScript(List<SigItem> list)
        {
            string json = new JavaScriptSerializer().Serialize(
                list.Select(s => new { t = s.t, v = s.v }).ToList());
            json = json.Replace("</", "<\\/");
            return "<script>window.RPT_SIGNS=" + json + ";</script>";
        }

        // JS থেকে আসা POST: json=[{t,v},...] সেভ করে, অথবা reset=1 হলে সেটিং মুছে ডিফল্টে ফেরে
        void SaveSigns()
        {
            var ser = new JavaScriptSerializer();
            bool ok = false;
            string msg = "";

            try
            {
                bool reset = Request.Form["reset"] == "1";
                string json = Request.Form["json"] ?? "";

                using (SqlConnection con = new Database_Connection().openConnection())
                {
                    EnsureSignTable(con);

                    if (reset)
                    {
                        using (var cmd = new SqlCommand("DELETE FROM dbo.Report_Signature_Settings WHERE ReportKey=@r AND UserCode=@u", con))
                        {
                            cmd.Parameters.Add("@r", SqlDbType.NVarChar, 100).Value = ReportKey;
                            cmd.Parameters.Add("@u", SqlDbType.BigInt).Value = HRFilters.UserCode;
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        var list = ser.Deserialize<List<SigItem>>(json) ?? new List<SigItem>();

                        // পরিষ্কার: ফাঁকা লেখা বাদ, দৈর্ঘ্য সীমা, সর্বোচ্চ সংখ্যা
                        var clean = list
                            .Where(x => x != null && !string.IsNullOrWhiteSpace(x.t))
                            .Select(x => new SigItem
                            {
                                t = x.t.Trim().Length > MaxSignLen ? x.t.Trim().Substring(0, MaxSignLen) : x.t.Trim(),
                                v = x.v
                            })
                            .Take(MaxSigns)
                            .ToList();

                        string cj = ser.Serialize(clean);

                        using (var cmd = new SqlCommand(
                            "UPDATE dbo.Report_Signature_Settings SET SignJson=@j, UpdatedAt=GETDATE() WHERE ReportKey=@r AND UserCode=@u; " +
                            "IF @@ROWCOUNT=0 INSERT INTO dbo.Report_Signature_Settings (ReportKey, UserCode, SignJson) VALUES (@r, @u, @j);", con))
                        {
                            cmd.Parameters.Add("@r", SqlDbType.NVarChar, 100).Value = ReportKey;
                            cmd.Parameters.Add("@u", SqlDbType.BigInt).Value = HRFilters.UserCode;
                            cmd.Parameters.Add("@j", SqlDbType.NVarChar, -1).Value = cj;
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                ok = true;
            }
            catch (Exception ex)
            {
                msg = Nexa_ERP.Security.ErrorHelper.Safe(ex);
            }

            Response.Clear();
            Response.ContentType = "application/json";
            Response.Write(ser.Serialize(new { ok = ok, msg = msg }));
            Response.End();
        }

        // টেবিল না থাকলে নিজেই তৈরি করে (NexaMaster ডাটাবেসে)
        static void EnsureSignTable(SqlConnection con)
        {
            using (var cmd = new SqlCommand(
                "IF OBJECT_ID('dbo.Report_Signature_Settings','U') IS NULL " +
                "CREATE TABLE dbo.Report_Signature_Settings (" +
                " ID int IDENTITY(1,1) PRIMARY KEY," +
                " ReportKey nvarchar(100) NOT NULL," +
                " UserCode bigint NOT NULL," +
                " SignJson nvarchar(max) NOT NULL," +
                " UpdatedAt datetime NOT NULL DEFAULT GETDATE()," +
                " CONSTRAINT UQ_Report_Signature_Settings UNIQUE (ReportKey, UserCode))", con))
            {
                cmd.ExecuteNonQuery();
            }
        }

        // ================= রিপোর্ট তৈরি =================
        string BuildReport(DataTable dt, DateTime from)
        {
            var rows = dt.Rows.Cast<DataRow>().ToList();
            DataRow first = rows[0];

            string company = Pick(first, "Conmany_Bangla", "Company_Name");
            string address = Pick(first, "Bangla_Address", "Address");
            string title = "মাসিক বেতন পত্র- " + BnMonths[from.Month - 1] + "-" + Bn(from.Year.ToString());

            var allCols = ApplySettings(BuildCols());
            var cols = allCols.Where(x => x.Visible).ToList();

            // স্বাক্ষর: সেভ করা থাকলে সেটি, নইলে ডিফল্ট
            signs = LoadSigns();
            var signsForDialog = signs ?? DefaultSigns();
            if (signs == null) signs = signsForDialog;

            var pages = new List<string>();

            var groups = rows.GroupBy(r => Pick(r, "Section_bangla_Name", "Section_Name")).OrderBy(g => g.Key);
            foreach (var g in groups)
            {
                var list = g.OrderBy(r => NumKey(r)).ThenBy(r => S(r, "ID_no")).ToList();
                string sec = "সেকশনঃ " + g.Key;
                string pay = PayLabel(list);

                pages.Add(SummaryPage(company, address, title, sec, pay, list));
                DetailPages(pages, cols, company, address, title, sec, pay, list);
            }

            var sb = new StringBuilder();
            for (int i = 0; i < pages.Count; i++)
                sb.Append(pages[i].Replace("@@PG@@", (i + 1).ToString()).Replace("@@TOT@@", pages.Count.ToString()));

            string pageCss = photo
                ? "<style>@page{size:legal landscape;margin:5mm;} .pg{width:345mm;height:205mm;} " +
                  ".emp{width:40px;height:50px;object-fit:cover;display:block;margin:0 auto;}</style>"
                : "";
            return pageCss + sb.ToString() + ColsScript(allCols) + SignsScript(signsForDialog);
        }

        // ---------- সারসংক্ষেপ পৃষ্ঠা ----------
        string SummaryPage(string company, string address, string title, string sec, string pay, List<DataRow> rows)
        {
            decimal comp = rows.Sum(r => D(r, "Compliance_OT_Amount"));
            decimal ext = rows.Sum(r => D(r, "Extra_OT_Amount"));

            var left = new List<string[]>();
            left.Add(new[] { "মোট শ্রমিক", Bn(rows.Count.ToString()), "b" });
            left.Add(new[] { "বর্তমান মোট বেতন", M(rows.Sum(r => D(r, "New_Gross_Salary"))), "" });
            left.Add(new[] { "মোট প্রাপ্য বেতন", M(rows.Sum(r => D(r, "Gross_Payable_Amount"))), "" });
            left.Add(new[] { "কমপ্লায়েন্স ও.টি", M(comp), "" });
            left.Add(new[] { "অতিরিক্ত ও.টি", M(ext), "" });
            left.Add(new[] { "মোট ও.টি টাকা", M(comp + ext), "b" });
            left.Add(new[] { "হাজিরা বোনাস", M(rows.Sum(r => D(r, "Attendance_Bonus"))), "" });
            left.Add(new[] { "নাইট বিল", M(rows.Sum(r => D(r, "Night_Bill_Amount"))), "" });
            left.Add(new[] { "হলিডে বিল", M(rows.Sum(r => D(r, "Holiday_Bill_Amount"))), "" });
            left.Add(new[] { "অন্যান্য", M(rows.Sum(r => D(r, "Others_Bill_Amount"))), "" });
            left.Add(new[] { "মোট টাকা", M(rows.Sum(r => GrandOf(r))), "" });

            var right = new List<string[]>();
            right.Add(new[] { "অনুপস্থিত কর্তনের টাকা", M(rows.Sum(r => D(r, "Absent_Deduction"))), "" });
            right.Add(new[] { "লাঞ্চ আউট কর্তন", M(rows.Sum(r => D(r, "Lanch_out_Deduction"))), "" });
            right.Add(new[] { "লাঞ্চ  কর্তন", M(rows.Sum(r => D(r, "Lanch_Deduction"))), "" });
            right.Add(new[] { "অগ্রীম কর্তন", M(rows.Sum(r => D(r, "Salary_Advance_Deduction"))), "" });
            right.Add(new[] { "অন্যান্য কর্তন", M(rows.Sum(r => D(r, "Others_Deduction"))), "" });
            right.Add(new[] { "স্ট্যাম্প কর্তন", M(rows.Sum(r => D(r, "Stamp_Deduction"))), "" });
            right.Add(new[] { "মোট কর্তন", M(rows.Sum(r => D(r, "Total_Deduction"))), "" });
            right.Add(new[] { "মোট প্রদেয় টাকা", M(rows.Sum(r => NetOf(r))), "b" });

            var sb = new StringBuilder();
            sb.Append("<div class='pg'><div class='pnr'>Page @@PG@@ of @@TOT@@</div>");
            sb.Append("<div class='sh'><div class='co'>").Append(H(company)).Append("</div><div class='ad'>").Append(H(address)).Append("</div></div>");
            sb.Append("<div class='sr'><span class='sec'>").Append(H(sec)).Append("</span><span class='tt'>").Append(H(title)).Append("</span></div>");
            sb.Append("<div class='paybox'>").Append(H(pay)).Append("</div>");
            sb.Append("<div class='sumwrap'>").Append(SumCol(left)).Append(SumCol(right)).Append("</div>");
            sb.Append(SignHtml()).Append("</div>");
            return sb.ToString();
        }

        static string SumCol(List<string[]> items)
        {
            var sb = new StringBuilder("<table>");
            foreach (var it in items)
                sb.Append(it[2] == "b" ? "<tr class='b'>" : "<tr>")
                  .Append("<td class='lb'>").Append(H(it[0])).Append("</td><td class='cl'>ঃ</td><td class='vl'>").Append(H(it[1])).Append("</td></tr>");
            return sb.Append("</table>").ToString();
        }

        // ---------- বিস্তারিত পৃষ্ঠা ----------
        void DetailPages(List<string> pages, List<Cn> cols, string company, string address, string title, string sec, string pay, List<DataRow> list)
        {
            int n = list.Count;
            int items = n + 1;   // সারি + "মোট" সারি

            for (int start = 0; start < items; start += RowsPerPage)
            {
                int end = Math.Min(start + RowsPerPage, items);
                var sb = new StringBuilder();

                sb.Append("<div class='pg'><div class='box'><div class='ph'>");
                sb.Append("<div><div class='co'>").Append(H(company)).Append("</div><div class='ad'>").Append(H(address)).Append("</div></div>");
                sb.Append("<div><div class='pn'>Page @@PG@@ of @@TOT@@</div><div class='pay'>").Append(H(pay)).Append("</div></div>");
                sb.Append("<div><div class='tt'>").Append(H(title)).Append("</div><div class='sec'>").Append(H(sec)).Append("</div></div>");
                sb.Append("</div>");

                sb.Append("<table class='sheet'>").Append(ColGroup(cols)).Append(THead(cols)).Append("<tbody>");
                for (int i = start; i < end; i++)
                {
                    if (i < n) sb.Append(DataRowHtml(cols, list[i], i));
                    else sb.Append(TotalRowHtml(cols, list));
                }
                sb.Append("</tbody></table></div>");
                sb.Append(SignHtml()).Append("</div>");

                pages.Add(sb.ToString());
            }
        }

        static string ColGroup(List<Cn> cols)
        {
            double total = cols.Sum(c => c.W);
            var sb = new StringBuilder("<colgroup>");
            foreach (var c in cols)
                sb.Append("<col style='width:").Append((c.W * 100 / total).ToString("0.###", CI)).Append("%' />");
            return sb.Append("</colgroup>").ToString();
        }

        static string THead(List<Cn> cols)
        {
            var r1 = new StringBuilder("<tr>");
            var r2 = new StringBuilder("<tr>");

            for (int i = 0; i < cols.Count; i++)
            {
                var c = cols[i];
                if (c.Group == null)
                {
                    if (c.StackHead != null)
                    {
                        r1.Append("<th rowspan='2' class='stkh'>");
                        foreach (string s in c.StackHead) r1.Append("<div>").Append(H(s)).Append("</div>");
                        r1.Append("</th>");
                    }
                    else if (c.VHead)
                        r1.Append("<th rowspan='2'><div class='vt'>").Append(H(c.Head)).Append("</div></th>");
                    else
                        r1.Append("<th rowspan='2'>").Append(H(c.Head)).Append("</th>");
                }
                else
                {
                    if (i == 0 || cols[i - 1].Group != c.Group)
                    {
                        int span = 0;
                        for (int j = i; j < cols.Count && cols[j].Group == c.Group; j++) span++;
                        r1.Append("<th colspan='").Append(span).Append("'>").Append(H(c.Group)).Append("</th>");
                    }
                    r2.Append("<th><div class='vt2'>").Append(H(c.Head)).Append("</div></th>");
                }
            }
            return "<thead>" + r1.Append("</tr>") + r2.Append("</tr>") + "</thead>";
        }

        string DataRowHtml(List<Cn> cols, DataRow r, int idx)
        {
            var sb = new StringBuilder("<tr class='dr'>");
            foreach (var c in cols) sb.Append(CellHtml(c, c.Val(r, idx)));
            return sb.Append("</tr>").ToString();
        }

        string TotalRowHtml(List<Cn> cols, List<DataRow> list)
        {
            int lead = 0;
            while (lead < cols.Count && cols[lead].Ident) lead++;
            if (lead == 0 && cols.Count > 0 && cols[0].Tot == null) lead = 1;

            var sb = new StringBuilder("<tr class='tr'>");
            if (lead > 0)
                sb.Append("<td colspan='").Append(lead).Append("' class='tl'>মোট = ").Append(Bn(list.Count.ToString())).Append(" জন</td>");

            for (int k = lead; k < cols.Count; k++)
            {
                var c = cols[k];
                if (c.Tot == null) { sb.Append("<td></td>"); continue; }
                sb.Append(CellHtml(c, c.Tot(list)));
            }
            return sb.Append("</tr>").ToString();
        }

        static string CellHtml(Cn c, string[] v)
        {
            if (v.Length == 3)
                return "<td class='stk'><div class='s'>" + H(v[0]) + "</div><div class='s'>" + H(v[1]) + "</div><div class='s'>" + H(v[2]) + "</div></td>";

            string cls = (c.Left ? "l" : "c") + (c.Bold ? " b" : "");
            string st = string.IsNullOrEmpty(c.FS) ? "" : " style='font-size:" + c.FS + "'";

            if (c.Raw) return "<td class='" + cls + "'" + st + ">" + v[0] + "</td>";

            string t = H(v[0]);
            bool rot = c.Rot == 1 || (c.Rot == 2 && v[0].Length >= 4);
            return "<td class='" + cls + "'" + st + ">" + (rot ? "<div class='rv'>" + t + "</div>" : t) + "</td>";
        }

        // ইউজারের সেট করা স্বাক্ষর (শুধু যেগুলো "দেখাবে" টিক দেওয়া); একটিও না থাকলে ফুটার ফাঁকা
        string SignHtml()
        {
            var vis = (signs ?? DefaultSigns()).Where(s => s.v && !string.IsNullOrWhiteSpace(s.t)).ToList();
            if (vis.Count == 0) return "";

            var sb = new StringBuilder("<div class='sign'>");
            foreach (var s in vis) sb.Append("<div>").Append(H(s.t)).Append("</div>");
            return sb.Append("</div>").ToString();
        }

        // ================= ছবি =================
        string PhotoHtml(DataRow r)
        {
            string src = PhotoSrc(r, "Emp_NPhoto") ?? PhotoSrc(r, "Emp_Photo");
            return src == null ? "" : "<img class='emp' src='" + HttpUtility.HtmlAttributeEncode(src) + "' />";
        }

        string PhotoSrc(DataRow r, string col)
        {
            if (!r.Table.Columns.Contains(col) || r[col] == DBNull.Value) return null;

            var b = r[col] as byte[];
            if (b != null)
            {
                if (b.Length < 4) return null;
                return "data:" + Mime(b) + ";base64," + Convert.ToBase64String(b);
            }

            string p = Convert.ToString(r[col]).Trim();
            if (p.Length == 0) return null;
            if (p.StartsWith("http", StringComparison.OrdinalIgnoreCase) || p.StartsWith("data:", StringComparison.OrdinalIgnoreCase)) return p;
            return ResolveUrl(p.StartsWith("~") ? p : "~/" + p.TrimStart('/', '\\').Replace('\\', '/'));
        }

        static string Mime(byte[] b)
        {
            if (b[0] == 0x89 && b[1] == 0x50) return "image/png";
            if (b[0] == 0x47 && b[1] == 0x49) return "image/gif";
            if (b[0] == 0x42 && b[1] == 0x4D) return "image/bmp";
            return "image/jpeg";
        }

        // ================= সাহায্যকারী =================
        string PayLabel(List<DataRow> rows)
        {
            string l = (reportName ?? "").ToLowerInvariant();
            if (l.Contains("bank") || reportName.Contains("ব্যাংক")) return "ব্যাংক প্রদেয়";
            if (l.Contains("cash") || reportName.Contains("ক্যাশ")) return "ক্যাশ প্রদেয়";

            bool anyBank = rows.Any(r => IsBank(r));
            bool anyCash = rows.Any(r => !IsBank(r));
            if (anyBank && anyCash) return "ক্যাশ ও ব্যাংক প্রদেয়";
            return anyBank ? "ব্যাংক প্রদেয়" : "ক্যাশ প্রদেয়";
        }

        static long NumKey(DataRow r)
        {
            long x;
            return long.TryParse(S(r, "ID_no"), out x) ? x : long.MaxValue;
        }

        static string S(DataRow r, string c)
        {
            return r.Table.Columns.Contains(c) && r[c] != DBNull.Value ? Convert.ToString(r[c]).Trim() : "";
        }

        static string Pick(DataRow r, params string[] cols)
        {
            foreach (var c in cols) { string v = S(r, c); if (v.Length > 0) return v; }
            return "";
        }

        static decimal D(DataRow r, string c)
        {
            if (!r.Table.Columns.Contains(c) || r[c] == DBNull.Value) return 0m;
            decimal v;
            return decimal.TryParse(Convert.ToString(r[c], CI), NumberStyles.Any, CI, out v) ? v : 0m;
        }

        static string Dt(DataRow r, string c)
        {
            if (!r.Table.Columns.Contains(c) || r[c] == DBNull.Value) return "";
            DateTime d;
            return DateTime.TryParse(Convert.ToString(r[c], CI), CI, DateTimeStyles.None, out d)
                ? d.ToString("dd-MM-yy", CI) : S(r, c);
        }

        static bool IsBank(DataRow r)
        {
            string h = S(r, "Bank_Holder").ToLowerInvariant();
            if (h == "1" || h == "true" || h == "yes" || h == "y" || h == "bank" || h == "হ্যাঁ") return true;
            if (h.Length == 0) return S(r, "Bank_Account_Number").Length > 0;
            return false;
        }

        static string M(decimal v) { return Bn(v.ToString("N0", CI)); }
        static string P(decimal v) { return Bn(Math.Round(v, 0, MidpointRounding.AwayFromZero).ToString("0", CI)); }
        static string H2(decimal v) { return Bn(v.ToString("0.00", CI)); }
        static string Dy(decimal v) { return Bn(v.ToString("0.##", CI)); }

        static string H(string s) { return HttpUtility.HtmlEncode(s ?? ""); }

        static string Bn(string s)
        {
            const string bn = "০১২৩৪৫৬৭৮৯";
            var sb = new StringBuilder();
            foreach (char ch in s) sb.Append(ch >= '0' && ch <= '9' ? bn[ch - '0'] : ch);
            return sb.ToString();
        }

        void Msg(string text)
        {
            litReport.Text = "<div class='msg'>" + H(text) + "</div>";
        }
    }
}
