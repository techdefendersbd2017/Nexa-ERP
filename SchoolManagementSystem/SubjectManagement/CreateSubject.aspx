<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CreateSubject.aspx.cs" Inherits="Nexa_ERP.SchoolManagementSystem.SubjectManagement.CreateSubject" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Subject Information - NexaERP</title>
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
            <div class="card-header"><h5 class="mb-0">Subject Management</h5></div>
            <div class="card-body row g-4">
                <div class="col-lg-5">
                    <asp:HiddenField ID="hfSubjectId" runat="server" Value="0" />
                    <label class="form-label fw-bold">Subject Name *</label>
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="100" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" ErrorMessage="Subject name is required." CssClass="text-danger" Display="Dynamic" />
                    <label class="form-label fw-bold mt-2">Subject Code *</label>
                    <asp:TextBox ID="txtCode" runat="server" CssClass="form-control" MaxLength="20" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtCode" ErrorMessage="Subject code is required." CssClass="text-danger" Display="Dynamic" />
                    <label class="form-label fw-bold mt-2">Classes and marks *</label>
                    <asp:GridView ID="gvClassMarks" runat="server" CssClass="table table-sm table-bordered align-middle" AutoGenerateColumns="False"
                        DataKeyNames="Class_ID" EmptyDataText="Add a class first.">
                        <Columns>
                            <asp:TemplateField HeaderText="Assign">
                                <ItemTemplate><asp:CheckBox ID="chk" runat="server" Checked='<%# Eval("Selected") %>' /></ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Class_Name" HeaderText="Class" />
                            <asp:TemplateField HeaderText="Full Marks">
                                <ItemTemplate><asp:TextBox ID="txtFull" runat="server" CssClass="form-control form-control-sm" TextMode="Number" step="0.01" Text='<%# Eval("Full_Marks", "{0:0.##}") %>' /></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Pass Marks">
                                <ItemTemplate><asp:TextBox ID="txtPass" runat="server" CssClass="form-control form-control-sm" TextMode="Number" step="0.01" Text='<%# Eval("Pass_Marks", "{0:0.##}") %>' /></ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                    <div class="my-3"><asp:CheckBox ID="chkActive" runat="server" Text="&nbsp;Active" Checked="true" /></div>
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-success px-4" OnClick="btnSave_Click" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-danger px-4" OnClick="btnDelete_Click" CausesValidation="false" OnClientClick="return confirm('Delete this subject?');" />
                    <asp:Button ID="btnClear" runat="server" Text="Refresh" CssClass="btn btn-secondary px-4" OnClick="btnClear_Click" CausesValidation="false" />
                </div>
                <div class="col-lg-7 table-responsive">
                    <asp:GridView ID="gvSubject" runat="server" CssClass="table table-bordered table-hover align-middle" AutoGenerateColumns="False"
                        DataKeyNames="Subject_ID" EmptyDataText="No subject yet." OnSelectedIndexChanged="gvSubject_SelectedIndexChanged">
                        <Columns>
                            <asp:BoundField DataField="Subject_Code" HeaderText="Code" />
                            <asp:BoundField DataField="Subject_Name" HeaderText="Subject" />
                            <asp:BoundField DataField="Classes" HeaderText="Classes (Full/Pass)" />
                            <asp:CheckBoxField DataField="Is_Active" HeaderText="Active" />
                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate><asp:Button runat="server" CommandName="Select" Text="Select" CssClass="btn btn-sm btn-primary" CausesValidation="false" /></ItemTemplate>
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
