<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BillingSettings.aspx.cs" Inherits="Nexa_ERP.ERPConfiguration.BillingSystem.BillingSettings" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Billing Settings - NexaERP</title>
    <link href="Billing.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">
    <h3>Billing Settings</h3>
    <div class="row">
        <div class="card wide">
            <div class="head ">সেটিং</div>
            <div class="body">
                <div class="fields">
                <div><label>আপনার কোম্পানির নাম (PDF এ)</label><asp:TextBox ID="txtIssuerName" runat="server" MaxLength="1000" /></div>
                <div><label>ফোন</label><asp:TextBox ID="txtIssuerPhone" runat="server" MaxLength="1000" /></div>
                <div><label>Email</label><asp:TextBox ID="txtIssuerEmail" runat="server" MaxLength="1000" /></div>
                <div class="full"><label>ঠিকানা</label><asp:TextBox ID="txtIssuerAddress" runat="server" TextMode="MultiLine" Rows="3" MaxLength="1000" /></div>
                <div class="full"><label>পেমেন্ট তথ্য (Bank/bKash - ইংরেজিতে লিখুন, PDF এ যাবে)</label><asp:TextBox ID="txtPaymentInfo" runat="server" TextMode="MultiLine" Rows="3" MaxLength="1000" /></div>
                <div><label>ERP এর পাবলিক URL (SMS/Email লিংকের জন্য)</label><asp:TextBox ID="txtPublicUrl" runat="server" MaxLength="1000" /></div>
                <div><label>শেষ তারিখের কত দিন আগে থেকে পপআপ</label><asp:TextBox ID="txtDaysBefore" runat="server" MaxLength="1000" /></div>
                <div class="full"><label>পপআপ মেসেজ</label><asp:TextBox ID="txtPopupMessage" runat="server" TextMode="MultiLine" Rows="3" MaxLength="1000" /></div>
                <div class="full"><label>তারিখ পার হলে মেসেজ</label><asp:TextBox ID="txtOverdueMessage" runat="server" TextMode="MultiLine" Rows="3" MaxLength="1000" /></div>
                <div class="full"><label>SMS টেক্সট — {Client} {BillNo} {Amount} {DueDate} {Link}</label><asp:TextBox ID="txtSmsText" runat="server" TextMode="MultiLine" Rows="3" MaxLength="1000" /></div>
                <div class="full"><label>Email টেক্সট — {Client} {BillNo} {Amount} {DueDate} {Link}</label><asp:TextBox ID="txtEmailText" runat="server" TextMode="MultiLine" Rows="6" MaxLength="1000" /></div>
                </div>
                <div class="actions"><asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn " OnClick="btnSave_Click" /></div>
            </div>
        </div>
    </div>
</form>
</body>
</html>
