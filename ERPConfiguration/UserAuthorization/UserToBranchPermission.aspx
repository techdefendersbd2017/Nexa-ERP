<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RoleToBranchPermission.aspx.cs" Inherits="Nexa_ERP.ERPConfiguration.UserAuthorization.RoleToBranchPermission" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>Role To Branch Permission - NexaERP</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body class="bg-light">
<form id="form1" runat="server">
<div class="container mt-5" style="max-width:640px">
<div class="card shadow">
<div class="card-header bg-primary text-white"><h5 class="mb-0">Role To Branch Permission</h5></div>
<div class="card-body">
    <label>Role</label>
    <asp:DropDownList ID="ddlRole" runat="server" AutoPostBack="true" CssClass="form-select mb-3" OnSelectedIndexChanged="ddlRole_SelectedIndexChanged" />
    <asp:GridView ID="gvBranch" runat="server" CssClass="table table-bordered" AutoGenerateColumns="False" DataKeyNames="Branch_ID">
        <Columns>
            <asp:BoundField DataField="Branch_Name" HeaderText="Branch" />
            <asp:TemplateField HeaderText="Access">
                <ItemTemplate>
                    <asp:CheckBox ID="chkAccess" runat="server" Checked='<%# Convert.ToBoolean(Eval("Permission_Status")) %>' />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-success" OnClick="btnSave_Click" />
</div></div></div>
</form>
</body>
</html>
