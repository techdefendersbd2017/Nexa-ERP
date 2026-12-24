<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserToBranchPermission.aspx.cs" Inherits="Nexa_ERP.ERPConfiguration.UserAuthorization.UserToBranchPermission" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>User To Branch Permission - NexaERP</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body class="bg-light">
<form id="form1" runat="server">
    <asp:HiddenField ID="hfUserId" runat="server" />
    <div class="container py-3" style="max-width:760px">
        <h5>User To Branch Permission</h5>
        <asp:Label ID="Label1" runat="server" CssClass="d-block text-muted mb-2" />
        <asp:DropDownList ID="ddlbranch" runat="server" AutoPostBack="true" CssClass="form-select mb-3"
            OnSelectedIndexChanged="ddlbranch_SelectedIndexChanged" />
        <asp:GridView ID="gvModule" runat="server" CssClass="table table-bordered bg-white" AutoGenerateColumns="False"
            DataKeyNames="user_id" OnRowDataBound="gvModule_RowDataBound">
            <Columns>
                <asp:BoundField DataField="full_name" HeaderText="User" />
                <asp:BoundField DataField="email" HeaderText="Email" />
                <asp:TemplateField HeaderText="Access">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkAction" runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-success" OnClick="btnSave_Click" />
    </div>
</form>
</body>
</html>
