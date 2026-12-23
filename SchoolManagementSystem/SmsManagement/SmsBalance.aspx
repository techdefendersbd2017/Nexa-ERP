<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SmsBalance.aspx.cs" Inherits="Nexa_ERP.SchoolManagementSystem.SmsManagement.SmsBalance" %>
<!DOCTYPE html>
<html>
<head runat="server">
<meta charset="utf-8" /><meta name="viewport" content="width=device-width, initial-scale=1" />
<title>School SMS Balance</title>
<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
<style>.head{background:#16433a;color:#fff}</style>
</head>
<body class="bg-light">
<form id="form1" runat="server">
  <div class="head p-3"><h5 class="m-0">School SMS Balance</h5></div>
  <div class="container-fluid py-3">
    <asp:Panel ID="pnlMsg" runat="server" Visible="false"><asp:Literal ID="litMsg" runat="server" Mode="Encode" /></asp:Panel>
    <div class="row g-3">
      <div class="col-lg-4"><div class="card card-body">
        <label>School</label><asp:DropDownList ID="ddlSchool" runat="server" CssClass="form-select mb-2" />
        <label>SMS quantity (minus to reduce)</label><asp:TextBox ID="txtQty" runat="server" TextMode="Number" CssClass="form-control mb-2" />
        <label>Note</label><asp:TextBox ID="txtNote" runat="server" CssClass="form-control mb-3" MaxLength="200" />
        <asp:Button ID="btnSaveBalance" runat="server" Text="Add balance" CssClass="btn btn-success" OnClick="btnSave_Click" />
      </div></div>
      <div class="col-lg-8"><div class="card card-body table-responsive">
        <asp:GridView ID="gv" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered">
          <Columns>
            <asp:BoundField DataField="School_Name" HeaderText="School" />
            <asp:BoundField DataField="Allocated" HeaderText="Allocated" />
            <asp:BoundField DataField="Used" HeaderText="Used (sent)" />
            <asp:BoundField DataField="Held" HeaderText="On hold (pending)" />
            <asp:BoundField DataField="Remaining" HeaderText="Remaining" />
          </Columns>
        </asp:GridView>
        <h6 class="mt-3">Pending SMS (check the Alpha SMS report first)</h6>
        <asp:GridView ID="gvPending" runat="server" AutoGenerateColumns="false" DataKeyNames="Sms_ID" CssClass="table table-bordered" OnRowCommand="gvPending_RowCommand" EmptyDataText="No pending SMS.">
          <Columns>
            <asp:BoundField DataField="Created_Date" HeaderText="Time" DataFormatString="{0:dd-MM-yyyy HH:mm}" />
            <asp:BoundField DataField="Mobile_No" HeaderText="Mobile" />
            <asp:BoundField DataField="Sms_Parts" HeaderText="SMS count" />
            <asp:ButtonField CommandName="MarkSent" Text="Was sent" />
            <asp:ButtonField CommandName="MarkFailed" Text="Not sent (return balance)" />
          </Columns>
        </asp:GridView>
      </div></div>
    </div>
  </div>
</form>
</body>
</html>
