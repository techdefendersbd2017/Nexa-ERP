using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Serialization;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Nexa_ERP.Security;

namespace Nexa_ERP.ERPConfiguration.BillingSystem
{
    /// <summary>বিলের PDF তৈরি, Email ও SMS পাঠানো।</summary>
    public static class BillingNotify
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        public static DataRow Bill(int billId)
        {
            DataTable dt = BillingData.Table(@"
                SELECT b.Bill_ID, b.Bill_No, b.Bill_Period, b.Bill_Date, b.Due_Date, b.Previous_Due, b.Current_Amount,
                       b.Remarks, b.Download_Token, b.Is_Cancelled, c.Client_ID, c.Client_Name, c.Client_Address,
                       c.Send_Email, c.Send_Mobile
                FROM dbo.Bill_Master b JOIN dbo.vw_Billing_Client c ON c.Client_ID=b.Client_ID
                WHERE b.Bill_ID=@B", BillingData.P("@B", billId));
            if (dt.Rows.Count == 0) throw new ApplicationException("Bill not found.");
            return dt.Rows[0];
        }

        // ---------------- PDF ----------------
        // iTextSharp 5 বাংলা যুক্তাক্ষর সাজাতে পারে না, তাই PDF ইংরেজিতে।
        public static byte[] Pdf(int billId)
        {
            DataRow b = Bill(billId);
            DataTable items = BillingData.Table(@"
                SELECT t.Type_Name, d.Description, d.Qty, d.Rate, d.Amount
                FROM dbo.Bill_Detail d JOIN dbo.Bill_Type t ON t.BillType_ID=d.BillType_ID
                WHERE d.Bill_ID=@B ORDER BY d.Detail_ID", BillingData.P("@B", billId));
            Dictionary<string, string> s = BillingData.Settings();

            var title = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
            var bold = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
            var normal = FontFactory.GetFont(FontFactory.HELVETICA, 10);

            using (var ms = new MemoryStream())
            {
                var doc = new Document(PageSize.A4, 40, 40, 40, 40);
                PdfWriter.GetInstance(doc, ms);
                doc.Open();

                doc.Add(new Paragraph(BillingData.Setting(s, "IssuerName"), title));
                doc.Add(new Paragraph(BillingData.Setting(s, "IssuerAddress"), normal));
                doc.Add(new Paragraph("Phone: " + BillingData.Setting(s, "IssuerPhone") + "   Email: " + BillingData.Setting(s, "IssuerEmail"), normal));
                doc.Add(new Paragraph(Convert.ToBoolean(b["Is_Cancelled"]) ? "INVOICE (CANCELLED)" : "INVOICE", title) { SpacingBefore = 14, Alignment = Element.ALIGN_RIGHT });

                var head = new PdfPTable(2) { WidthPercentage = 100, SpacingBefore = 8 };
                head.SetWidths(new float[] { 3, 2 });
                head.AddCell(Cell("Bill To:\n" + b["Client_Name"] + "\n" + b["Client_Address"], normal, Element.ALIGN_LEFT));
                head.AddCell(Cell("Bill No: " + b["Bill_No"] + "\nPeriod: " + b["Bill_Period"] +
                                  "\nBill Date: " + Date(b["Bill_Date"]) + "\nDue Date: " + Date(b["Due_Date"]), normal, Element.ALIGN_LEFT));
                doc.Add(head);

                var grid = new PdfPTable(5) { WidthPercentage = 100, SpacingBefore = 14, HeaderRows = 1 };
                grid.SetWidths(new float[] { 3, 4, 1.2f, 1.8f, 2 });
                foreach (string h in new[] { "Item", "Description", "Qty", "Rate", "Amount (BDT)" })
                {
                    PdfPCell c = Cell(h, bold, Element.ALIGN_CENTER);
                    c.BackgroundColor = new BaseColor(225, 232, 240);
                    grid.AddCell(c);
                }
                foreach (DataRow r in items.Rows)
                {
                    grid.AddCell(Cell(Convert.ToString(r["Type_Name"]), normal, Element.ALIGN_LEFT));
                    grid.AddCell(Cell(Convert.ToString(r["Description"]), normal, Element.ALIGN_LEFT));
                    grid.AddCell(Cell(Money(r["Qty"]), normal, Element.ALIGN_RIGHT));
                    grid.AddCell(Cell(Money(r["Rate"]), normal, Element.ALIGN_RIGHT));
                    grid.AddCell(Cell(Money(r["Amount"]), normal, Element.ALIGN_RIGHT));
                }
                decimal current = Convert.ToDecimal(b["Current_Amount"]), previous = Convert.ToDecimal(b["Previous_Due"]);
                Total(grid, "Current Bill", current, bold);
                Total(grid, previous < 0 ? "Advance Adjusted" : "Previous Due", previous, bold);
                Total(grid, "Total Payable", current + previous, bold);
                doc.Add(grid);

                if (Convert.ToString(b["Remarks"]) != "")
                    doc.Add(new Paragraph("Remarks: " + b["Remarks"], normal) { SpacingBefore = 10 });
                if (BillingData.Setting(s, "PaymentInfo") != "")
                    doc.Add(new Paragraph("Payment Information:\n" + BillingData.Setting(s, "PaymentInfo"), normal) { SpacingBefore = 14 });
                doc.Add(new Paragraph("Outstanding balance on " + Date(BillingData.Today) + ": BDT " +
                        Money(BillingData.Balance(Convert.ToInt32(b["Client_ID"]))), bold)
                { SpacingBefore = 14 });
                doc.Add(new Paragraph("This is a computer generated invoice.", normal) { SpacingBefore = 30 });

                doc.Close();
                return ms.ToArray();
            }
        }

        private static PdfPCell Cell(string text, Font font, int align)
        {
            return new PdfPCell(new Phrase(text, font)) { Padding = 6, HorizontalAlignment = align };
        }

        private static void Total(PdfPTable grid, string label, decimal amount, Font font)
        {
            PdfPCell c = Cell(label, font, Element.ALIGN_RIGHT);
            c.Colspan = 4;
            grid.AddCell(c);
            grid.AddCell(Cell(Money(amount), font, Element.ALIGN_RIGHT));
        }

        private static string Money(object v) { return Convert.ToDecimal(v).ToString("#,##0.00", Inv); }
        private static string Date(object v) { return Convert.ToDateTime(v).ToString("dd-MMM-yyyy", Inv); }

        // ---------------- পাঠানো ----------------

        /// <summary>Email ও SMS দুটোই পাঠায়। একটা ব্যর্থ হলেও অন্যটা যায়; ফলাফল লগে থাকে।</summary>
        public static string Send(int billId, bool email, bool sms)
        {
            DataRow b = Bill(billId);
            if (Convert.ToBoolean(b["Is_Cancelled"])) return "বাতিল বিল পাঠানো যাবে না।";

            Dictionary<string, string> s = BillingData.Settings();
            string link = DownloadUrl(s, (Guid)b["Download_Token"]);
            string result = "";
            if (email) result += " Email: " + SendOne(b, "Email", Convert.ToString(b["Send_Email"]), () => Email(b, s, link)) + ".";
            if (sms) result += " SMS: " + SendOne(b, "SMS", Convert.ToString(b["Send_Mobile"]), () => Sms(b, s, link)) + ".";
            return result.Trim();
        }

        private static string SendOne(DataRow b, string channel, string to, Action send)
        {
            bool ok = false;
            string message = "Sent";
            try { send(); ok = true; }
            catch (Exception ex)
            {
                // SMTP/SMS-এর কারণ ডেভেলপারকে দেখানো হয় (এই পেজ শুধু ডেভেলপারের)
                message = ex.InnerException == null ? ex.Message : ex.Message + " " + ex.InnerException.Message;
                ErrorHelper.Safe(ex);
            }
            if (message.Length > 500) message = message.Substring(0, 500);
            BillingData.Execute(
                "INSERT dbo.Billing_Send_Log(Bill_ID, Channel, Sent_To, Is_Sent, Message) VALUES(@B,@C,@T,@S,@M)",
                BillingData.P("@B", b["Bill_ID"]), BillingData.P("@C", channel), BillingData.P("@T", to),
                BillingData.P("@S", ok), BillingData.P("@M", message));
            return ok ? "পাঠানো হয়েছে" : "ব্যর্থ (" + message + ")";
        }

        public static string DownloadUrl(Dictionary<string, string> s, Guid token)
        {
            string root = BillingData.Setting(s, "PublicUrl").Trim();
            if (root == "")
            {
                HttpRequest req = HttpContext.Current.Request;
                root = req.Url.GetLeftPart(UriPartial.Authority) + VirtualPathUtility.ToAbsolute("~/");
            }
            return root.TrimEnd('/') + "/ERPConfiguration/BillingSystem/BillDownload.ashx?t=" + token.ToString("N");
        }

        private static string Fill(string template, DataRow b, string link)
        {
            decimal total = Convert.ToDecimal(b["Previous_Due"]) + Convert.ToDecimal(b["Current_Amount"]);
            return template.Replace("{Client}", Convert.ToString(b["Client_Name"]))
                           .Replace("{BillNo}", Convert.ToString(b["Bill_No"]))
                           .Replace("{Amount}", Money(total))
                           .Replace("{DueDate}", Date(b["Due_Date"]))
                           .Replace("{Link}", link);
        }

        private static string BillingConfigPath()
        {
            return System.Web.Hosting.HostingEnvironment.MapPath("~/Billing.config");
        }

        private static string Config(string key)
        {
            string value = (ConfigurationManager.AppSettings[key] ?? "").Trim();
            if (value != "") return value;

            // Web.config থেকে না পেলে সরাসরি Billing.config ফাইল পড়া হবে
            string path = BillingConfigPath();
            if (path == null || !File.Exists(path)) return "";

            var doc = new System.Xml.XmlDocument();
            doc.Load(path);
            foreach (System.Xml.XmlNode node in doc.SelectNodes("/appSettings/add"))
            {
                var element = node as System.Xml.XmlElement;
                if (element != null && element.GetAttribute("key") == key)
                    return element.GetAttribute("value").Trim();
            }
            return "";
        }

        private static void Email(DataRow b, Dictionary<string, string> s, string link)
        {
            string to = Convert.ToString(b["Send_Email"]).Trim();
            string host = Config("Billing.SmtpHost"), user = Config("Billing.SmtpUser"), from = Config("Billing.SmtpFrom");
            if (to == "") throw new ApplicationException("ক্লায়েন্টের Email নেই");
            if (host == "" || user == "") throw new ApplicationException("Billing.config-এ SMTP সেটিং নেই। ফাইল খোঁজা হয়েছে: " + BillingConfigPath()
                    + (File.Exists(BillingConfigPath()) ? " (ফাইল আছে, key মিলছে না)" : " (ফাইল পাওয়া যায়নি)"));

            int port;
            if (!int.TryParse(Config("Billing.SmtpPort"), out port)) port = 587;
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            using (var mail = new MailMessage())
            using (var smtp = new SmtpClient(host, port))
            {
                mail.From = new MailAddress(from == "" ? user : from, BillingData.Setting(s, "IssuerName"), Encoding.UTF8);
                mail.To.Add(to.Replace(';', ','));
                mail.Subject = "Invoice " + b["Bill_No"] + " - " + b["Bill_Period"];
                mail.SubjectEncoding = mail.BodyEncoding = Encoding.UTF8;
                mail.Body = Fill(BillingData.Setting(s, "EmailText"), b, link);
                mail.Attachments.Add(new Attachment(new MemoryStream(Pdf(Convert.ToInt32(b["Bill_ID"]))),
                    b["Bill_No"] + ".pdf", "application/pdf"));
                smtp.EnableSsl = true;
                smtp.Credentials = new NetworkCredential(user, Config("Billing.SmtpPassword"));
                smtp.Timeout = 30000;
                // কোন server-এ connect হচ্ছে তা error message-এ দেখানো হয়
                try { smtp.Send(mail); }
                catch (SmtpException ex)
                {
                    throw new ApplicationException(host + ":" + port + " - " + ex.Message, ex);
                }
            }
        }

        private static void Sms(DataRow b, Dictionary<string, string> s, string link)
        {
            string key = Config("AlphaSmsApiKey"), url = Config("AlphaSmsApiUrl");
            if (key == "") throw new ApplicationException("Web.config-এ AlphaSmsApiKey নেই");
            if (url == "") url = "https://api.sms.net.bd/sendsms";

            var numbers = new List<string>();
            foreach (string part in Convert.ToString(b["Send_Mobile"]).Split(',', ';', '/'))
            {
                string m = Regex.Replace(part, @"\D", "");
                if (m.StartsWith("01")) m = "88" + m;
                if (Regex.IsMatch(m, @"^8801[3-9]\d{8}$")) numbers.Add(m);
            }
            if (numbers.Count == 0) throw new ApplicationException("সঠিক মোবাইল নম্বর নেই");

            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            var data = new System.Collections.Specialized.NameValueCollection();
            data.Add("api_key", key);
            data.Add("msg", Fill(BillingData.Setting(s, "SmsText"), b, link));
            data.Add("to", string.Join(",", numbers));
            using (var web = new WebClient())
            {
                string body = Encoding.UTF8.GetString(web.UploadValues(url, data));
                var json = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(body);
                if (Convert.ToString(json["error"]) != "0") throw new ApplicationException(Convert.ToString(json["msg"]));
            }
        }
    }
}