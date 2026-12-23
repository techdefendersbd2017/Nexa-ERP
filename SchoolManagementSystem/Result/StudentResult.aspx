<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StudentResult.aspx.cs" Inherits="Nexa_ERP.SchoolManagementSystem.Result.StudentResult" %>
<!DOCTYPE html>
<html>
<head runat="server">
<meta charset="utf-8" /><meta name="viewport" content="width=device-width, initial-scale=1" />
<title>Student Result</title>
<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
<style>
.head{background:#16433a;color:#fff}
#sheet th,#sheet td{padding:.35rem .5rem}
@page{size:A4;margin:12mm}
@media print{.no-print{display:none!important}.card{border:0}body{background:#fff!important}}
</style>
</head>
<body class="bg-light">
<form id="form1" runat="server">
  <div class="head p-3 no-print"><h5 class="m-0">Individual Student Result</h5></div>
  <div class="container py-3">
    <asp:Panel ID="pnlMsg" runat="server" Visible="false" CssClass="alert alert-warning no-print"><asp:Literal ID="litMsg" runat="server" /></asp:Panel>
    <div class="card card-body mb-3 no-print">
      <div class="row g-2 align-items-end">
        <div class="col-md-2">Class<asp:DropDownList ID="ddlClass" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlClass_Changed" /></div>
        <div class="col-md-3">Examination<asp:DropDownList ID="ddlExam" runat="server" CssClass="form-select" /></div>
        <div class="col-md-1">Section<asp:TextBox ID="txtSection" runat="server" CssClass="form-control" MaxLength="10" /></div>
        <div class="col-md-2">Search by<asp:DropDownList ID="ddlBy" runat="server" CssClass="form-select"><asp:ListItem Value="Roll">Roll No</asp:ListItem><asp:ListItem Value="ID">Student ID</asp:ListItem></asp:DropDownList></div>
        <div class="col-md-2">Number<asp:TextBox ID="txtNo" runat="server" CssClass="form-control" TextMode="Number" /></div>
        <div class="col-md-2"><asp:Button ID="btnShow" runat="server" Text="Show result" CssClass="btn btn-success w-100" OnClick="btnShow_Click" /></div>
      </div>
    </div>
    <asp:Panel ID="pnlSheet" runat="server" Visible="false">
      <div class="card card-body" id="sheet">
        <div class="text-center mb-3">
          <asp:Image ID="imgLogo" runat="server" Height="80" AlternateText="School logo" />
          <h3 class="m-0"><asp:Literal ID="litSchool" runat="server" Mode="Encode" /></h3>
          <div><asp:Literal ID="litAddress" runat="server" Mode="Encode" /></div>
          <h5 class="mt-2"><asp:Literal ID="litExam" runat="server" Mode="Encode" /></h5>
        </div>
        <p><asp:Literal ID="litStudent" runat="server" /></p>
        <asp:GridView ID="gvSubjects" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
          <Columns>
            <asp:BoundField DataField="Subject_Name" HeaderText="Subject" />
            <asp:BoundField DataField="Full_Marks" HeaderText="Full marks" />
            <asp:BoundField DataField="Obtained_Marks" HeaderText="Obtained" NullDisplayText="Not entered" />
            <asp:BoundField DataField="Grade" HeaderText="Grade" NullDisplayText="-" />
            <asp:BoundField DataField="Grade_Point" HeaderText="Point" NullDisplayText="-" />
          </Columns>
        </asp:GridView>
        <p class="fw-bold"><asp:Literal ID="litTotal" runat="server" /></p>
        <div class="d-flex justify-content-between mt-5"><span>Class teacher</span><span>Head teacher</span></div>
      </div>
      <button type="button" class="btn btn-outline-success mt-3 no-print" onclick="window.print()">Print / Save as PDF</button>
    </asp:Panel>
  </div>
</form>
</body>
</html>
