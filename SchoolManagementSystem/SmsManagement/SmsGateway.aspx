<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SmsGateway.aspx.cs" Inherits="Nexa_ERP.SchoolManagementSystem.SmsManagement.SmsGateway" %>
<!DOCTYPE html>
<html>
<head runat="server">
<meta charset="utf-8" /><meta name="viewport" content="width=device-width, initial-scale=1" />
<title>SMS Gateway Configuration</title>
<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
<style>.head{background:#16433a;color:#fff}</style>
</head>
<body class="bg-light">
<form id="form1" runat="server">
  <div class="head p-3"><h5 class="m-0">SMS Gateway Configuration</h5></div>
  <div class="container-fluid py-3">
    <asp:Panel ID="pnlMsg" runat="server" Visible="false"><asp:Literal ID="litMsg" runat="server" Mode="Encode" /></asp:Panel>
    <div class="row g-3">
      <div class="col-lg-4"><div class="card card-body">
        <asp:HiddenField ID="hfId" runat="server" Value="0" />
        <label>Provider name</label><asp:TextBox ID="txtName" runat="server" CssClass="form-control mb-2" MaxLength="50" />
        <label>API URL</label><asp:TextBox ID="txtUrl" runat="server" CssClass="form-control mb-2" MaxLength="300" />
        <label>API key / token</label><asp:TextBox ID="txtKey" runat="server" TextMode="Password" CssClass="form-control" autocomplete="new-password" />
        <small class="text-muted mb-2">Leave blank to keep the saved key.</small>
        <label>Sender ID (optional)</label><asp:TextBox ID="txtSender" runat="server" CssClass="form-control mb-2" MaxLength="30" />
        <div class="mb-3"><asp:CheckBox ID="chkActive" runat="server" Text="&nbsp;Active" Checked="true" /></div>
        <div>
          <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-success" OnClick="btnSave_Click" />
          <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-secondary" OnClick="btnClear_Click" />
          <asp:Button ID="btnBalance" runat="server" Text="Check balance" CssClass="btn btn-outline-primary" OnClick="btnBalance_Click" />
        </div>
      </div></div>
      <div class="col-lg-8"><div class="card card-body table-responsive">
        <asp:GridView ID="gv" runat="server" AutoGenerateColumns="false" DataKeyNames="Gateway_ID" CssClass="table table-bordered" OnSelectedIndexChanged="gv_Selected" EmptyDataText="No gateway saved yet.">
          <Columns>
            <asp:CommandField ShowSelectButton="true" SelectText="Edit" />
            <asp:BoundField DataField="Provider_Name" HeaderText="Provider" />
            <asp:BoundField DataField="Api_Url" HeaderText="API URL" />
            <asp:BoundField DataField="Sender_ID" HeaderText="Sender ID" />
            <asp:CheckBoxField DataField="Is_Active" HeaderText="Active" />
          </Columns>
        </asp:GridView>
      </div></div>
    </div>
  </div>
</form>
</body>
</html>
