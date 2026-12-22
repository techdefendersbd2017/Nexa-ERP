<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CreateSchoolName.aspx.cs" Inherits="Nexa_ERP.SchoolManagementSystem.SchoolInformation.CreateSchoolName" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>School Information - NexaERP</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body { background:#f3f6f5; font-size:14px; }
        .card-header { background:#16433a; color:#fff; }
        .logo { width:80px; height:80px; object-fit:contain; border:1px solid #ced4da; border-radius:6px; }
    </style>
</head>
<body>
<form id="form1" runat="server">
    <div class="container-fluid py-3 px-4">
        <asp:Panel ID="pnlMsg" runat="server" Visible="false"><asp:Label ID="lblMsg" runat="server" /></asp:Panel>
        <div class="card shadow-sm">
            <div class="card-header"><h5 class="mb-0">School Information</h5></div>
            <div class="card-body row g-4">
                <div class="col-lg-5">
                    <asp:HiddenField ID="hfSchoolCode" runat="server" Value="0" />
                    <label class="form-label fw-bold">School Name *</label>
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="150" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" ErrorMessage="School name is required." CssClass="text-danger" Display="Dynamic" />
                    <label class="form-label fw-bold mt-2">School Address *</label>
                    <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" MaxLength="300" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtAddress" ErrorMessage="Address is required." CssClass="text-danger" Display="Dynamic" />
                    <label class="form-label fw-bold mt-2">Mobile Number *</label>
                    <asp:TextBox ID="txtMobile" runat="server" CssClass="form-control" MaxLength="14" placeholder="01XXXXXXXXX" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtMobile" ErrorMessage="Mobile number is required." CssClass="text-danger" Display="Dynamic" />
                    <asp:RegularExpressionValidator runat="server" ControlToValidate="txtMobile" ValidationExpression="(\+88)?01[3-9]\d{8}" ErrorMessage="Enter a number like 01712345678." CssClass="text-danger" Display="Dynamic" />
                    <label class="form-label fw-bold mt-2">Email Address</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" MaxLength="100" />
                    <label class="form-label fw-bold mt-2">EIIN / School Code</label>
                    <asp:TextBox ID="txtEiin" runat="server" CssClass="form-control" MaxLength="20" />
                    <label class="form-label fw-bold mt-2">School Logo (JPG/PNG, max 2 MB)</label>
                    <div class="d-flex gap-3 align-items-center">
                        <asp:FileUpload ID="fuLogo" runat="server" CssClass="form-control" accept=".jpg,.jpeg,.png" onchange="previewLogo(this)" />
                        <asp:Image ID="imgLogo" runat="server" ClientIDMode="Static" CssClass="logo" AlternateText="Logo" />
                    </div>
                    <div class="my-3"><asp:CheckBox ID="chkActive" runat="server" Text="&nbsp;Active" Checked="true" /></div>
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-success px-4" OnClick="btnSave_Click" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-danger px-4" OnClick="btnDelete_Click" CausesValidation="false" OnClientClick="return confirm('Delete this school?');" />
                    <asp:Button ID="btnClear" runat="server" Text="Refresh" CssClass="btn btn-secondary px-4" OnClick="btnClear_Click" CausesValidation="false" />
                </div>
                <div class="col-lg-7 table-responsive">
                    <asp:GridView ID="gvSchool" runat="server" CssClass="table table-bordered table-hover align-middle" AutoGenerateColumns="False"
                        DataKeyNames="School_Code" EmptyDataText="No school yet. Fill in the form and press Save." OnSelectedIndexChanged="gvSchool_SelectedIndexChanged">
                        <Columns>
                            <asp:BoundField DataField="School_Code" HeaderText="Code" />
                            <asp:BoundField DataField="School_Name" HeaderText="School Name" />
                            <asp:BoundField DataField="Mobile_No" HeaderText="Mobile" />
                            <asp:BoundField DataField="EIIN_Code" HeaderText="EIIN" />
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
<script>
    function previewLogo(input) {
        var f = input.files[0];
        if (!f) return;
        if (f.size > 2 * 1024 * 1024) { alert('Logo must be under 2 MB.'); input.value = ''; return; }
        document.getElementById('imgLogo').src = URL.createObjectURL(f);
    }
</script>
</body>
</html>
