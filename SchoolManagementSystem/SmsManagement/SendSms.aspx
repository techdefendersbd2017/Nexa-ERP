<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SendSms.aspx.cs" Inherits="Nexa_ERP.SchoolManagementSystem.SmsManagement.SendSms" %>
<!DOCTYPE html>
<html>
<head runat="server">
<meta charset="utf-8" /><meta name="viewport" content="width=device-width, initial-scale=1" />
<title>Send Result SMS</title>
<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
<style>.head{background:#16433a;color:#fff}</style>
</head>
<body class="bg-light">
<form id="form1" runat="server">
  <div class="head p-3"><h5 class="m-0">Send Result SMS</h5></div>
  <div class="container-fluid py-3">
    <asp:Panel ID="pnlMsg" runat="server" Visible="false"><asp:Literal ID="litMsg" runat="server" Mode="Encode" /></asp:Panel>
    <div class="card card-body mb-3"><div class="row g-2 align-items-end">
      <div class="col-md-3">Class<asp:DropDownList ID="ddlClass" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlClass_Changed" /></div>
      <div class="col-md-4">Examination<asp:DropDownList ID="ddlExam" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlExam_Changed" /></div>
      <div class="col-md-5">
        <asp:Button ID="btnSaveFinalize" runat="server" Text="Finalize result" CssClass="btn btn-warning" OnClick="btnFinalize_Click" OnClientClick="return confirm('Marks will be locked. Finalize?');" />
        <asp:Button ID="btnSaveSend" runat="server" Text="Send SMS to ticked students" CssClass="btn btn-success" OnClick="btnSend_Click" OnClientClick="return confirm('Send SMS to the ticked students?');" />
      </div>
    </div></div>
    <label class="mb-2"><input type="checkbox" onclick="var c=this.checked;document.querySelectorAll('#gv input[type=checkbox]').forEach(function(x){x.checked=c});" /> Select all</label>
    <div class="table-responsive bg-white">
      <asp:GridView ID="gv" runat="server" ClientIDMode="Static" AutoGenerateColumns="false" DataKeyNames="Student_ID" CssClass="table table-bordered" EmptyDataText="No students to show.">
        <Columns>
          <asp:TemplateField><ItemTemplate><asp:CheckBox ID="chk" runat="server" /></ItemTemplate></asp:TemplateField>
          <asp:BoundField DataField="Roll_No" HeaderText="Roll" />
          <asp:BoundField DataField="Student_Name" HeaderText="Student" />
          <asp:BoundField DataField="Mobile_No" HeaderText="Guardian mobile" NullDisplayText="No number" />
          <asp:BoundField DataField="Message" HeaderText="Message" NullDisplayText="Result incomplete" />
          <asp:BoundField DataField="Status" HeaderText="SMS status" NullDisplayText="Not sent" />
        </Columns>
      </asp:GridView>
    </div>
  </div>
</form>
</body>
</html>
