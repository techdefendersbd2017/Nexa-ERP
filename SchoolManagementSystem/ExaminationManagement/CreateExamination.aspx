<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CreateExamination.aspx.cs" Inherits="Nexa_ERP.SchoolManagementSystem.ExaminationManagement.CreateExamination" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Examination Information - NexaERP</title>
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
            <div class="card-header"><h5 class="mb-0">Examination Management</h5></div>
            <div class="card-body row g-4">
                <div class="col-lg-4">
                    <asp:HiddenField ID="hfExamId" runat="server" Value="0" />
                    <label class="form-label fw-bold">Examination Name *</label>
                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="100" list="examNames" placeholder="Half Yearly" />
                    <datalist id="examNames"><option value="1st Term" /><option value="2nd Term" /><option value="Half Yearly" /><option value="Annual" /><option value="Final Exam" /></datalist>
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtName" ErrorMessage="Examination name is required." CssClass="text-danger" Display="Dynamic" />
                    <label class="form-label fw-bold mt-2">Academic Year *</label>
                    <asp:DropDownList ID="ddlYear" runat="server" CssClass="form-select" />
                    <label class="form-label fw-bold mt-2">Class *</label>
                    <asp:DropDownList ID="ddlClass" runat="server" CssClass="form-select" />
                    <div class="form-check mt-1">
                        <input type="checkbox" id="chkAll" runat="server" class="form-check-input" onclick="document.getElementById('ddlClass').disabled=this.checked" />
                        <label class="form-check-label" for="chkAll">Create for all active classes (new exam only)</label>
                    </div>
                    <label class="form-label fw-bold mt-2">Examination Date *</label>
                    <asp:TextBox ID="txtDate" runat="server" CssClass="form-control" TextMode="Date" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtDate" ErrorMessage="Examination date is required." CssClass="text-danger" Display="Dynamic" />
                    <label class="form-label fw-bold mt-2">Remarks</label>
                    <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" MaxLength="200" />
                    <div class="my-3"><asp:CheckBox ID="chkActive" runat="server" Text="&nbsp;Active" Checked="true" /></div>
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-success px-4" OnClick="btnSave_Click" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-danger px-4" OnClick="btnDelete_Click" CausesValidation="false" OnClientClick="return confirm('Delete this examination?');" />
                    <asp:Button ID="btnClear" runat="server" Text="Refresh" CssClass="btn btn-secondary px-4" OnClick="btnClear_Click" CausesValidation="false" />
                </div>
                <div class="col-lg-8 table-responsive">
                    <asp:GridView ID="gvExam" runat="server" CssClass="table table-bordered table-hover align-middle" AutoGenerateColumns="False"
                        DataKeyNames="Exam_ID" EmptyDataText="No examination yet." OnSelectedIndexChanged="gvExam_SelectedIndexChanged">
                        <Columns>
                            <asp:BoundField DataField="Academic_Year" HeaderText="Year" />
                            <asp:BoundField DataField="Exam_Name" HeaderText="Examination" />
                            <asp:BoundField DataField="Class_Name" HeaderText="Class" />
                            <asp:BoundField DataField="Exam_Date" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
                            <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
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
<script>document.getElementById('ddlClass').disabled = document.getElementById('chkAll').checked;</script>
</body>
</html>
