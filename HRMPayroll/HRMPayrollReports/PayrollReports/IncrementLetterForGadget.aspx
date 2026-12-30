<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="IncrementLetterForGadget.aspx.cs" Inherits="Nexa_ERP.HRMPayroll.HRMPayrollReports.PayrollReports.IncrementLetterForGadget" %>

<!DOCTYPE html>
<html>
<head runat="server">
<meta charset="utf-8" />
<title>ইনক্রিমেন্ট লেটার</title>
<style>
  body{margin:0;background:#d9dde1;color:#000;font-family:'SolaimanLipi','Nirmala UI',Vrinda,sans-serif;font-size:11.5pt;line-height:1.5}
  .bar{background:#fff;padding:10px 16px;border-bottom:1px solid #999;display:flex;flex-wrap:wrap;gap:10px 24px;align-items:center}
  .msg{color:#b00020;font-weight:bold}
  .page{box-sizing:border-box;width:210mm;height:296mm;overflow:hidden;margin:10px auto;padding:12mm 15mm;background:#fff}
  .head{display:flex;align-items:center;gap:8mm;border-bottom:2px solid #000;padding-bottom:2mm;text-align:center}
  .head img{max-width:38mm;max-height:24mm}
  .head div{flex:1}
  .head h1{margin:0;font-size:24pt}
  .info{margin:8mm 0 4mm;border-collapse:collapse}
  .info td{padding:1px 0}
  .info td:first-child{width:32mm}
  .pay{display:flex;justify-content:space-between;margin:2mm 0}
  .pay table{width:48%;border-collapse:collapse}
  .pay td,.pay th{border:1px solid #000;padding:1px 6px}
  .pay th,.c{text-align:center}
  .r{text-align:right}
  .sign{display:flex;align-items:flex-end;gap:10mm;min-height:36mm;margin-top:8mm}
  .line{width:60mm;text-align:center}
  .line img{display:block;margin:0 auto}
  .line span{display:block;border-top:1px solid #000}
  .db{font-family:<%= DbFont %>}
  @page{size:A4;margin:0}
  @media print{body{background:#fff}.bar{display:none}.page{margin:0;page-break-after:always}.page:last-child{page-break-after:auto}}
</style>
</head>
<body>
<form id="form1" runat="server">
  <div class="bar">
    <span>সিগনেচার: <asp:FileUpload ID="fuSign" runat="server" accept=".png,.jpg,.jpeg" />
      প্রস্থ (mm) <asp:TextBox ID="txtSignW" runat="server" Width="40" Text="40" />
      <asp:CheckBox ID="chkSign" runat="server" Text="দেখাও" Checked="true" /></span>
    <span>সিল: <asp:FileUpload ID="fuSeal" runat="server" accept=".png,.jpg,.jpeg" />
      প্রস্থ (mm) <asp:TextBox ID="txtSealW" runat="server" Width="40" Text="30" />
      <asp:CheckBox ID="chkSeal" runat="server" Text="দেখাও" Checked="true" /></span>
    <asp:Button ID="btnSave" runat="server" Text="সংরক্ষণ করুন" OnClick="btnSave_Click" />
    <button type="button" onclick="window.print()">প্রিন্ট করুন</button>
    <asp:Label ID="lblMsg" runat="server" CssClass="msg" EnableViewState="false" />
  </div>

  <asp:Repeater ID="rpt" runat="server">
    <ItemTemplate>
      <div class="page">
        <div class="head">
          <%# Eval("Logo") %>
          <div>
            <h1 class="db"><%#: Eval("Company") %></h1>
            <span class="db"><%#: Eval("Address") %></span>
          </div>
        </div>

        <p>প্রতি,</p>
        <table class="info">
          <tr><td>নাম</td><td>ঃ <span class="db"><%#: Eval("Name") %></span></td></tr>
          <tr><td>পদবী</td><td>ঃ <span class="db"><%#: Eval("OldDesig") %></span></td></tr>
          <tr><td>কার্ড নং</td><td>ঃ <%#: Eval("Card") %></td></tr>
          <tr><td>যোগদান তারিখ</td><td>ঃ <%#: Eval("Joining") %> ইং</td></tr>
          <tr><td>সেকশন</td><td>ঃ <span class="db"><%#: Eval("Section") %></span></td></tr>
        </table>

        <p><b>বিষয়:- বাংলাদেশ গেজেট (২০-ডিসেম্বর-২০২৩) অনুযায়ী মজুরী বৃদ্ধি করন প্রসঙ্গে।</b></p>
        <p>এই মর্মে আপনাকে জানানো যাচ্ছে যে, বাংলাদেশ সরকার ঘোষিত সর্বশেষ মজুরি বৃদ্ধি ২০-ডিসেম্বর-২০২৩ ইং মোতাবেক
        আপনার বর্তমান বেতন এর সাথে নিম্ন বর্ণিত “ছক” মোতাবেক আপনার বেতন সমন্বয় করা হইল যাহা ঃ-</p>

        <div class="pay">
          <table>
            <tr><th colspan="2">পূর্বের বেতন কাঠামোর বিবরণ ঃ-</th></tr>
            <tr><td colspan="2" class="c">মজুরির বিবরণ</td></tr>
            <tr><td colspan="2">পদবী ঃ- <span class="db"><%#: Eval("OldDesig") %></span></td></tr>
            <tr><td colspan="2">গ্রেড ঃ- <span class="db"><%#: Eval("OldGrade") %></span></td></tr>
            <tr><td>মূল মজুরি</td><td class="r"><%#: Eval("OldBasic") %>/=</td></tr>
            <tr><td>বাড়ী ভাড়া</td><td class="r"><%#: Eval("OldRent") %>/=</td></tr>
            <tr><td>চিকিৎসা ভাতা</td><td class="r"><%#: Eval("OldMedical") %>/=</td></tr>
            <tr><td>খাদ্য ভাতা</td><td class="r"><%#: Eval("OldFood") %>/=</td></tr>
            <tr><td>যাতায়াত</td><td class="r"><%#: Eval("OldTransport") %>/=</td></tr>
            <tr><td class="r">মোট বেতন=</td><td class="r"><%#: Eval("OldGross") %>/=</td></tr>
          </table>
          <table>
            <tr><th colspan="2"><%#: Eval("Effective") %> ইং হইতে কার্যকর নতুন (বর্তমান) বেতন কাঠামোর বিবরণঃ-</th></tr>
            <tr><td colspan="2" class="c">মজুরির বিবরণ</td></tr>
            <tr><td colspan="2">পদবী ঃ- <span class="db"><%#: Eval("NewDesig") %></span></td></tr>
            <tr><td colspan="2">গ্রেড ঃ- <span class="db"><%#: Eval("NewGrade") %></span></td></tr>
            <tr><td>মূল মজুরি</td><td class="r"><%#: Eval("Basic") %>/=</td></tr>
            <tr><td>বাড়ী ভাড়া</td><td class="r"><%#: Eval("Rent") %>/=</td></tr>
            <tr><td>চিকিৎসা ভাতা</td><td class="r"><%#: Eval("Medical") %>/=</td></tr>
            <tr><td>খাদ্য ভাতা</td><td class="r"><%#: Eval("Food") %>/=</td></tr>
            <tr><td>যাতায়াত</td><td class="r"><%#: Eval("Transport") %>/=</td></tr>
            <tr><td class="r">মোট বেতন=</td><td class="r"><%#: Eval("NewGross") %>/=</td></tr>
          </table>
        </div>

        <p>উপরোল্লিখিত “ছক” মোতাবেক আপনার বর্তমান বেতন কাঠামো নির্ধারন করা হইল। যা <%#: Eval("Effective") %> ইং তারিখ হইতে কার্যকর করা হইবে।</p>
        <p>ধন্যবাদান্তে,</p>

        <div class="sign">
          <div class="line"><%= SignHtml %><span>মানব সম্পদ বিভাগ</span></div>
          <div><%= SealHtml %></div>
        </div>

        <p>অনুলিপি<br />১. ব্যক্তিগত নথি।</p>
      </div>
    </ItemTemplate>
  </asp:Repeater>
</form>
</body>
</html>
