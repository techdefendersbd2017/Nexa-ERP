<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DeveloperUser.aspx.cs" Inherits="Nexa_ERP.ERPConfiguration.UserAuthorization.DeveloperUser" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Developer User</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>.user-list label { margin-left: 8px; }</style>
</head>
<body class="bg-light">
<form id="form1" runat="server">
    <div class="container py-3" style="max-width:600px">
        <h5>ডেভেলপার ইউজার নির্ধারণ</h5>
        <div class="bg-white border rounded p-3 my-2" style="max-height:65vh;overflow:auto">
            <asp:CheckBoxList ID="cblUsers" runat="server" CssClass="user-list" />
        </div>
        <asp:Button ID="btnSave" runat="server" Text="সেভ করুন" CssClass="btn btn-primary" OnClick="btnSave_Click" />
        <asp:Label ID="lblMessage" runat="server" CssClass="ms-2" />
    </div>
</form>
</body>
</html>
