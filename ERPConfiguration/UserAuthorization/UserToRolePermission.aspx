<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserToRolePermission.aspx.cs" Inherits="Nexa_ERP.ERPConfiguration.UserAuthorization.UserToRolePermission" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>User To Role Permission - NexaERP</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>body { background: #f4f6f9; } .card { border-radius: 12px; }</style>
</head>
<body>
<form id="form1" runat="server">
<div class="container mt-4">
    <div class="card shadow">
        <div class="card-header bg-primary text-white">
            <h4 class="mb-0">User To Role Permission (Branch wise)</h4>
            <asp:Label ID="Label1" runat="server" />
        </div>
        <div class="card-body">
            <div class="row g-3 align-items-end">
                <div class="col-md-5">
                    <label class="form-label fw-bold">Branch</label>
                    <asp:DropDownList ID="ddlBranch" runat="server" AutoPostBack="true" CssClass="form-select"
                        OnSelectedIndexChanged="Selection_Changed" />
                </div>
                <div class="col-md-5">
                    <label class="form-label fw-bold">Role</label>
                    <asp:DropDownList ID="ddlRole" runat="server" AutoPostBack="true" CssClass="form-select"
                        OnSelectedIndexChanged="Selection_Changed" />
                </div>
                <div class="col-md-2 d-grid">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-success" OnClick="btnSave_Click"
                        OnClientClick="return confirm('এই ব্রাঞ্চে এই Role-এর ইউজার তালিকা সেভ করবেন?');" />
                </div>
            </div>
        </div>
    </div>
    <div class="card shadow mt-4">
        <div class="card-body">
            <p class="text-muted small">শুধু নির্বাচিত ব্রাঞ্চের পারমিশন পাওয়া সক্রিয় ইউজার দেখানো হয়।</p>
            <asp:GridView ID="gvModule" runat="server" CssClass="table table-bordered table-hover"
                AutoGenerateColumns="False" DataKeyNames="user_id"
                EmptyDataText="Select a branch and role. Only users with access to the branch are listed.">
                <Columns>
                    <asp:BoundField DataField="user_id" HeaderText="User ID" />
                    <asp:BoundField DataField="full_name" HeaderText="Name" />
                    <asp:BoundField DataField="email" HeaderText="Email" />
                    <asp:TemplateField>
                        <HeaderTemplate>
                            <input type="checkbox" onclick="toggleAll(this)" /> Assigned
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:CheckBox ID="chkAcction" runat="server" CssClass="item" Checked='<%# Eval("Assigned") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</div>
</form>
<script>
function toggleAll(source) {
    document.querySelectorAll('.item input[type=checkbox]').forEach(function (c) { c.checked = source.checked; });
}
</script>
</body>
</html>
