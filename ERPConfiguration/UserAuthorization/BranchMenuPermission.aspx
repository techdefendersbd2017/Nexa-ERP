<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BranchMenuPermission.aspx.cs" Inherits="Nexa_ERP.ERPConfiguration.UserAuthorization.BranchMenuPermission" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Branch Menu Permission</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        .menu-list label { margin-left: 8px; }
        .menu-list td { padding: 4px 0; border-bottom: 1px solid #eee; }
    </style>
</head>
<body class="bg-light">
<form id="form1" runat="server">
    <div class="container py-3" style="max-width:760px">
        <h5>ব্রাঞ্চভিত্তিক মেনু পারমিশন</h5>
        <asp:DropDownList ID="ddlBranch" runat="server" CssClass="form-select my-2"
            AutoPostBack="true" OnSelectedIndexChanged="ddlBranch_SelectedIndexChanged" />
        <asp:CheckBox ID="chkAll" runat="server" Text=" সব সিলেক্ট" AutoPostBack="true"
            OnCheckedChanged="chkAll_CheckedChanged" />
        <div class="bg-white border rounded p-3 my-2" style="max-height:60vh;overflow:auto">
            <asp:CheckBoxList ID="cblForms" runat="server" CssClass="menu-list w-100" />
        </div>
        <asp:Button ID="btnSave" runat="server" Text="পারমিশন সেভ করুন" CssClass="btn btn-primary"
            OnClick="btnSave_Click" />
        <asp:Label ID="lblMessage" runat="server" CssClass="ms-2" />
    </div>
</form>
</body>
</html>
