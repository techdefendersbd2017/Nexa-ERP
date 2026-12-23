<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SelectBranch.aspx.cs" Inherits="Nexa_ERP.SelectBranch" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>Select Branch - NexaERP</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body class="bg-light">
<form id="form1" runat="server">
<div class="container mt-5" style="max-width:640px">
<div class="card shadow">
<div class="card-header bg-primary text-white"><h5 class="mb-0">Select Branch</h5></div>
<div class="card-body">
    <asp:DropDownList ID="ddlBranch" runat="server" CssClass="form-select mb-3" />
    <asp:Button ID="btnEnter" runat="server" Text="Enter" CssClass="btn btn-success" OnClick="btnEnter_Click" />
    <a href="Default.aspx" class="btn btn-link">Login</a>
    <asp:Label ID="lblMessage" runat="server" CssClass="d-block text-danger mt-2" />
</div></div></div>
</form>
</body>
</html>
