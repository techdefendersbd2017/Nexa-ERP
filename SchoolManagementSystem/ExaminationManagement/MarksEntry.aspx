<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MarksEntry.aspx.cs" Inherits="Nexa_ERP.SchoolManagementSystem.ExaminationManagement.MarksEntry" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Marks Entry - NexaERP</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body { background:#f3f6f5; font-size:14px; }
        .card-header { background:#16433a; color:#fff; }
        .obt { max-width:130px; }
        .res { display:inline-block; min-width:50px; }
    </style>
</head>
<body>
<form id="form1" runat="server">
<div class="container-fluid py-3 px-4">
    <asp:Panel ID="pnlMsg" runat="server" Visible="false"><asp:Label ID="lblMsg" runat="server" /></asp:Panel>
    <div class="card shadow-sm">
        <div class="card-header"><h5 class="mb-0">Examination Marks Entry</h5></div>
        <div class="card-body">
            <div class="row g-3 mb-3">
                <div class="col-6 col-md-2"><label class="form-label fw-bold">Academic Year</label>
                    <asp:DropDownList ID="ddlYear" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Year_Changed" /></div>
                <div class="col-6 col-md-2"><label class="form-label fw-bold">Class</label>
                    <asp:DropDownList ID="ddlClass" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Class_Changed" /></div>
                <div class="col-6 col-md-3"><label class="form-label fw-bold">Examination</label>
                    <asp:DropDownList ID="ddlExam" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Selector_Changed" /></div>
                <div class="col-6 col-md-2"><label class="form-label fw-bold">Section</label>
                    <asp:DropDownList ID="ddlSection" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Selector_Changed" /></div>
                <div class="col-12 col-md-3"><label class="form-label fw-bold">Subject</label>
                    <asp:DropDownList ID="ddlSubject" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Selector_Changed" /></div>
            </div>
            <asp:Label ID="lblInfo" runat="server" CssClass="text-muted d-block mb-2" />
            <asp:Panel ID="pnlGrid" runat="server" Visible="false">
                <div class="d-flex justify-content-between align-items-center mb-2">
                    <asp:Label ID="lblSummary" runat="server" CssClass="badge bg-secondary p-2" />
                    <span class="text-muted small">Press Enter to move to the next student. Empty rows are not saved.</span>
                </div>
                <div class="table-responsive">
                    <asp:GridView ID="gvMarks" runat="server" CssClass="table table-bordered table-hover align-middle" AutoGenerateColumns="False"
                        DataKeyNames="Student_ID" OnRowDataBound="gvMarks_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="Roll_No" HeaderText="Roll" />
                            <asp:BoundField DataField="Student_Name" HeaderText="Student Name" />
                            <asp:BoundField DataField="Full_Marks" HeaderText="Full Marks" DataFormatString="{0:0.##}" />
                            <asp:TemplateField HeaderText="Obtained Marks">
                                <ItemTemplate><asp:TextBox ID="txtObt" runat="server" CssClass="form-control form-control-sm obt" TextMode="Number" /></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Result">
                                <ItemTemplate><span class="res"></span></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Remarks">
                                <ItemTemplate><asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control form-control-sm" MaxLength="100" /></ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
                <asp:Button ID="btnSave" runat="server" Text="Save All Marks" CssClass="btn btn-success px-4" OnClick="btnSave_Click" />
            </asp:Panel>
        </div>
    </div>
</div>
</form>
<script>
function calc(inp) {
    var res = inp.closest('tr').querySelector('.res'), v = inp.value.trim();
    if (v === '') { res.textContent = ''; res.className = 'res'; inp.classList.remove('is-invalid'); return; }
    var n = parseFloat(v), full = parseFloat(inp.dataset.full), pass = parseFloat(inp.dataset.pass);
    if (isNaN(n) || n < 0 || n > full) { inp.classList.add('is-invalid'); res.textContent = 'Invalid'; res.className = 'res text-danger'; return; }
    inp.classList.remove('is-invalid');
    var ok = n >= pass;
    res.textContent = ok ? 'Pass' : 'Fail';
    res.className = 'res fw-bold ' + (ok ? 'text-success' : 'text-danger');
}
document.addEventListener('input', function (e) { if (e.target.classList.contains('obt')) calc(e.target); });
document.addEventListener('keydown', function (e) {
    if (e.key !== 'Enter' || !e.target.classList.contains('obt')) return;
    e.preventDefault();
    var all = Array.prototype.slice.call(document.querySelectorAll('.obt'));
    var next = all[all.indexOf(e.target) + 1];
    if (next) { next.focus(); next.select(); }
});
Array.prototype.forEach.call(document.querySelectorAll('.obt'), calc);
</script>
</body>
</html>
