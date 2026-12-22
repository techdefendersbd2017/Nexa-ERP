<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CreateClass.aspx.cs" Inherits="Nexa_ERP.SchoolManagementSystem.ClassManagement.CreateClass" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Class Information - NexaERP</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body { background:#f3f6f5; font-size:14px; }
        .card-header { background:#16433a; color:#fff; }
    </style>
</head>
<body>
<form id="form1" runat="server">
    <div class="container-fluid py-3 px-4">
        <asp:Panel ID="pnlMsg" runat="server" Visible="false"><asp:Label ID="lblMsg" runat="server" /></asp:Panel>
        <div class="card shadow-sm">
            <div class="card-header"><h5 class="mb-0">Class Management</h5></div>
            <div class="card-body row g-4">
                <div class="col-lg-4">
                    <asp:HiddenField ID="hfClassId" runat="server" Value="0" />
                    <label class="form-label fw-bold">Class Name *</label>
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="50" placeholder="Class 1" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" ErrorMessage="Class name is required." CssClass="text-danger" Display="Dynamic" />
                    <label class="form-label fw-bold mt-2">Class Code *</label>
                    <asp:TextBox ID="txtCode" runat="server" CssClass="form-control" MaxLength="20" placeholder="C01" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCode" ErrorMessage="Class code is required." CssClass="text-danger" Display="Dynamic" />
                    <div class="my-3"><asp:CheckBox ID="chkActive" runat="server" Text="&nbsp;Active" Checked="true" /></div>
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-success px-4" OnClick="btnSave_Click" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-danger px-4" OnClick="btnDelete_Click" CausesValidation="false" OnClientClick="return confirm('Delete this class?');" />
                    <asp:Button ID="btnClear" runat="server" Text="Refresh" CssClass="btn btn-secondary px-4" OnClick="btnClear_Click" CausesValidation="false" />
                </div>
                <div class="col-lg-8 table-responsive">
                    <asp:GridView ID="gvClass" runat="server" CssClass="table table-bordered table-hover align-middle" AutoGenerateColumns="False"
                        DataKeyNames="Class_ID" EmptyDataText="No class yet. Fill in the form and press Save." OnSelectedIndexChanged="gvClass_SelectedIndexChanged">
                        <Columns>
                            <asp:BoundField DataField="Class_Code" HeaderText="Code" />
                            <asp:BoundField DataField="Class_Name" HeaderText="Class Name" />
                            <asp:CheckBoxField DataField="Is_Active" HeaderText="Active" />
                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                    <asp:Button runat="server" CommandName="Select" Text="Select" CssClass="btn btn-sm btn-primary" CausesValidation="false" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</form>
</body>
</html>
