<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SewingTargetPermission.aspx.cs" Inherits="Nexa_ERP.Approval.IE.SewingTargetPermission" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Sewing Target Permission</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body { background: #eef2f6; font-size: 13px }
        .head { background: #255C8C; color: #fff; border-radius: 10px 10px 0 0; padding: 10px 16px }
        .box { background: #fff; border: 1px solid #d5dde6; border-radius: 0 0 10px 10px; padding: 14px }
        .grid th { background: #255C8C; color: #fff }
        .grid input[type=checkbox] { width: 18px; height: 18px }
    </style>
</head>
<body>
    <form id="form1" runat="server" class="container py-3">
        <div class="head d-flex justify-content-between align-items-center">
            <h5 class="m-0">Sewing Target Permission</h5>
            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-success btn-sm" OnClick="btnSave_Click" />
        </div>
        <div class="box">
            <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
            <div class="table-responsive">
                <asp:GridView ID="gv" runat="server" AutoGenerateColumns="false" DataKeyNames="UserId" CssClass="table table-bordered table-hover grid mb-0" EmptyDataText="No user found.">
                    <Columns>
                        <asp:BoundField DataField="UserId" HeaderText="ID" />
                        <asp:BoundField DataField="UserName" HeaderText="Username" />
                        <asp:BoundField DataField="FullName" HeaderText="Name" />
                        <asp:TemplateField HeaderText="Approve / Reject"><ItemTemplate><asp:CheckBox ID="chkApprove" runat="server" Checked='<%# Eval("CanApprove") %>' /></ItemTemplate></asp:TemplateField>
                        <asp:TemplateField HeaderText="Revise"><ItemTemplate><asp:CheckBox ID="chkRevise" runat="server" Checked='<%# Eval("CanRevise") %>' /></ItemTemplate></asp:TemplateField>
                        <asp:TemplateField HeaderText="Override"><ItemTemplate><asp:CheckBox ID="chkOverride" runat="server" Checked='<%# Eval("CanOverride") %>' /></ItemTemplate></asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>
