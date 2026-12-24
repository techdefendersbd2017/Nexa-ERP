<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SelectBranch.aspx.cs" Inherits="Nexa_ERP.SelectBranch" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Select Branch - NexaERP</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>.chk label { margin-left: 8px; }</style>
</head>
<body class="bg-light">
<form id="form1" runat="server">
<div class="container mt-5" style="max-width:640px">
<div class="card shadow">
<div class="card-header bg-primary text-white"><h5 class="mb-0">Select Branch</h5></div>
<div class="card-body">
    <asp:DropDownList ID="ddlBranch" runat="server" CssClass="form-select mb-3" />
    <asp:CheckBox ID="chkDefault" runat="server" CssClass="chk d-block mb-3" Text="এই ব্রাঞ্চকে ডিফল্ট রাখুন" />
    <asp:Button ID="btnEnter" runat="server" Text="Enter" CssClass="btn btn-success" OnClick="btnEnter_Click" />
    <asp:Button ID="btnClear" runat="server" Text="ডিফল্ট বাতিল" CssClass="btn btn-outline-secondary" Visible="false" OnClick="btnClear_Click" />
    <a href="Default.aspx" class="btn btn-link">Login</a>
    <asp:Label ID="lblMessage" runat="server" CssClass="d-block text-danger mt-2" />
</div></div></div>
</form>
</body>
</html>
