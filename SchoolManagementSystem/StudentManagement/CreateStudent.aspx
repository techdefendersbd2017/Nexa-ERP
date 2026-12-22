<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CreateStudent.aspx.cs" Inherits="Nexa_ERP.SchoolManagementSystem.StudentManagement.CreateStudent" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Student Information - NexaERP</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body { background:#f3f6f5; font-size:14px; }
        .card-header { background:#16433a; color:#fff; }
        .photo { width:100px; height:120px; object-fit:cover; border:1px solid #ced4da; border-radius:6px; background:#fff; }
        .pager td { padding-top:.5rem; }
        .pager table { margin:auto; }
        .pager a, .pager span { display:inline-block; padding:.2rem .6rem; margin:0 2px; border:1px solid #ced4da; border-radius:4px; text-decoration:none; color:#16433a; }
        .pager span { background:#16433a; color:#fff; border-color:#16433a; }
    </style>
</head>
<body>
<form id="form1" runat="server">
<div class="container-fluid py-3 px-4">
    <asp:Panel ID="pnlMsg" runat="server" Visible="false"><asp:Label ID="lblMsg" runat="server" /></asp:Panel>

    <div class="card shadow-sm mb-3">
        <div class="card-header"><h5 class="mb-0">Student Information</h5></div>
        <div class="card-body">
            <asp:HiddenField ID="hfStudentId" runat="server" Value="0" />
            <div class="row g-3">
                <div class="col-md-3">
                    <label class="form-label fw-bold">Student ID / Admission No *</label>
                    <asp:TextBox ID="txtAdmNo" runat="server" CssClass="form-control" MaxLength="30" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtAdmNo" ErrorMessage="Admission number is required." CssClass="text-danger" Display="Dynamic" />
                </div>
                <div class="col-md-5">
                    <label class="form-label fw-bold">Student Name *</label>
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="100" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" ErrorMessage="Student name is required." CssClass="text-danger" Display="Dynamic" />
                </div>
                <div class="col-md-4 d-flex align-items-start gap-3">
                    <asp:Image ID="imgPhoto" runat="server" ClientIDMode="Static" CssClass="photo" AlternateText="Photo" />
                    <div>
                        <label class="form-label fw-bold">Photo (JPG/PNG, max 1 MB)</label>
                        <asp:FileUpload ID="fuPhoto" runat="server" CssClass="form-control form-control-sm" accept=".jpg,.jpeg,.png" onchange="previewPhoto(this)" />
                    </div>
                </div>
                <div class="col-md-4">
                    <label class="form-label fw-bold">Father's Name</label>
                    <asp:TextBox ID="txtFather" runat="server" CssClass="form-control" MaxLength="100" />
                </div>
                <div class="col-md-4">
                    <label class="form-label fw-bold">Mother's Name</label>
                    <asp:TextBox ID="txtMother" runat="server" CssClass="form-control" MaxLength="100" />
                </div>
                <div class="col-md-2">
                    <label class="form-label fw-bold">Date of Birth *</label>
                    <asp:TextBox ID="txtDob" runat="server" CssClass="form-control" TextMode="Date" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtDob" ErrorMessage="Date of birth is required." CssClass="text-danger" Display="Dynamic" />
                </div>
                <div class="col-md-2">
                    <label class="form-label fw-bold">Gender *</label>
                    <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select">
                        <asp:ListItem Text="Male" Value="Male" /><asp:ListItem Text="Female" Value="Female" /><asp:ListItem Text="Other" Value="Other" />
                    </asp:DropDownList>
                </div>
                <div class="col-md-3">
                    <label class="form-label fw-bold">Class *</label>
                    <asp:DropDownList ID="ddlClass" runat="server" CssClass="form-select" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="ddlClass" InitialValue="" ErrorMessage="Select a class." CssClass="text-danger" Display="Dynamic" />
                </div>
                <div class="col-md-2">
                    <label class="form-label fw-bold">Section *</label>
                    <asp:TextBox ID="txtSection" runat="server" CssClass="form-control" MaxLength="10" placeholder="A" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtSection" ErrorMessage="Section is required." CssClass="text-danger" Display="Dynamic" />
                </div>
                <div class="col-md-2">
                    <label class="form-label fw-bold">Roll Number *</label>
                    <asp:TextBox ID="txtRoll" runat="server" CssClass="form-control" TextMode="Number" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtRoll" ErrorMessage="Roll number is required." CssClass="text-danger" Display="Dynamic" />
                    <asp:RangeValidator runat="server" ControlToValidate="txtRoll" Type="Integer" MinimumValue="1" MaximumValue="9999" ErrorMessage="Roll must be 1 to 9999." CssClass="text-danger" Display="Dynamic" />
                </div>
                <div class="col-md-3">
                    <label class="form-label fw-bold">Mobile Number</label>
                    <asp:TextBox ID="txtMobile" runat="server" CssClass="form-control" MaxLength="14" placeholder="01XXXXXXXXX" />
                    <asp:RegularExpressionValidator runat="server" ControlToValidate="txtMobile" ValidationExpression="(\+88)?01[3-9]\d{8}" ErrorMessage="Enter a number like 01712345678." CssClass="text-danger" Display="Dynamic" />
                </div>
                <div class="col-md-3">
                    <label class="form-label fw-bold">Admission Date *</label>
                    <asp:TextBox ID="txtAdmDate" runat="server" CssClass="form-control" TextMode="Date" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtAdmDate" ErrorMessage="Admission date is required." CssClass="text-danger" Display="Dynamic" />
                </div>
                <div class="col-md-4">
                    <label class="form-label fw-bold">Address</label>
                    <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" MaxLength="300" />
                </div>
                <div class="col-md-2 d-flex align-items-end"><asp:CheckBox ID="chkActive" runat="server" Text="&nbsp;Active" Checked="true" /></div>
            </div>
            <div class="mt-3">
                <asp:Button ID="btnSave" runat="server" Text="Add / Update Student" CssClass="btn btn-success px-4" OnClick="btnSave_Click" />
                <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-danger px-4" OnClick="btnDelete_Click" CausesValidation="false" OnClientClick="return confirm('Delete this student?');" />
                <asp:Button ID="btnClear" runat="server" Text="New / Refresh" CssClass="btn btn-secondary px-4" OnClick="btnClear_Click" CausesValidation="false" />
            </div>
        </div>
    </div>

    <div class="card shadow-sm">
        <div class="card-body">
            <div class="row g-2 mb-3">
                <div class="col-md-4"><asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Search name, admission no or mobile" /></div>
                <div class="col-md-3"><asp:DropDownList ID="ddlFilterClass" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" /></div>
                <div class="col-md-2"><asp:DropDownList ID="ddlFilterSection" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" /></div>
                <div class="col-md-3">
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="Filter_Changed" CausesValidation="false" />
                    <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="btn btn-outline-secondary" OnClick="btnReset_Click" CausesValidation="false" />
                </div>
            </div>
            <div class="table-responsive">
                <asp:GridView ID="gvStudent" runat="server" CssClass="table table-bordered table-hover align-middle" AutoGenerateColumns="False"
                    DataKeyNames="Student_ID" AllowPaging="true" AllowCustomPaging="true" PageSize="10" PagerStyle-CssClass="pager"
                    PagerSettings-Mode="NumericFirstLast" EmptyDataText="No student found."
                    OnPageIndexChanging="gvStudent_PageIndexChanging" OnSelectedIndexChanged="gvStudent_SelectedIndexChanged">
                    <Columns>
                        <asp:BoundField DataField="Admission_No" HeaderText="Student ID" />
                        <asp:BoundField DataField="Student_Name" HeaderText="Name" />
                        <asp:BoundField DataField="Class_Name" HeaderText="Class" />
                        <asp:BoundField DataField="Section" HeaderText="Section" />
                        <asp:BoundField DataField="Roll_No" HeaderText="Roll" />
                        <asp:BoundField DataField="Mobile_No" HeaderText="Mobile" />
                        <asp:CheckBoxField DataField="Is_Active" HeaderText="Active" />
                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate><asp:Button runat="server" CommandName="Select" Text="Edit" CssClass="btn btn-sm btn-primary" CausesValidation="false" /></ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</div>
</form>
<script>
function previewPhoto(input) {
    var f = input.files[0];
    if (!f) return;
    if (f.size > 1024 * 1024) { alert('Photo must be under 1 MB.'); input.value = ''; return; }
    document.getElementById('imgPhoto').src = URL.createObjectURL(f);
}
</script>
</body>
</html>
