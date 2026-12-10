<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RoleBasedPermission.aspx.cs" Inherits="Nexa_ERP.ERPConfiguration.RoleBasedPermission" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Role-based Permission- NexaERP</title>

    <!-- Bootstrap -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>

    <style>
        body { background: #f4f6f9; }
        .card { border-radius: 12px; }
        .form-control, .form-select { border-radius: 8px; }
        .btn { border-radius: 8px; }
    </style>

    <script type="text/javascript">
// Header checkbox দিয়ে ওই কলামের সব checkbox টিক/আনটিক করে।
// src      = header CheckBox (asp:CheckBox এর বাইরের span বা input)
// itemName = সারির checkbox এর ID (যেমন 'chkAdd', 'chkRptView')
// যে GridView(table) এর ভেতরে header আছে, শুধু সেটাই বদলায়।
function toggleCol(src, itemName) {
    var hdr = (src.tagName === 'INPUT') ? src : src.getElementsByTagName('input')[0];
    var table = hdr.closest('table');
    var inputs = table.getElementsByTagName('input');
    for (var i = 0; i < inputs.length; i++) {
        // সারির ID হয় ..._chkAdd_0, ..._chkAdd_1 ; header এর ID এ '_' থাকে না
        if (inputs[i].type === 'checkbox' && inputs[i].id.indexOf(itemName + '_') !== -1) {
            var tr = inputs[i].closest('tr');
            if (tr && tr.style.display === 'none') continue;   // search-এ লুকানো সারি বাদ
            inputs[i].checked = hdr.checked;
        }
    }
}

// ---------- Report Permission: নাম দিয়ে সার্চ (browser-এ ফিল্টার; টিক চিহ্ন হারায় না) ----------
// একাধিক শব্দ দিলে সবগুলো মিলতে হবে (যেমন "active list")। Save সব সারির টিক পাঠায়, লুকানো সারিসহ।
function filterReports() {
    var box = document.getElementById('txtReportSearch');
    var info = document.getElementById('rptCount');
    var grid = document.querySelector('table[id$="gvReport"]');
    if (!box || !grid) { if (info) info.textContent = ''; return; }

    var terms = (box.value || '').toLowerCase().split(/\s+/).filter(function (x) { return x.length > 0; });
    var rows = grid.getElementsByTagName('tr');
    var total = 0, shown = 0;
    for (var i = 0; i < rows.length; i++) {
        var cells = rows[i].getElementsByTagName('td');
        if (cells.length < 3) continue;                       // header / empty-data সারি বাদ
        total++;
        var name = (cells[2].textContent || '').toLowerCase();    // Report Name কলাম
        var ok = true;
        for (var t = 0; t < terms.length; t++) { if (name.indexOf(terms[t]) === -1) { ok = false; break; } }
        rows[i].style.display = ok ? '' : 'none';
        if (ok) shown++;
    }
    if (info) info.textContent = (terms.length ? shown + ' / ' + total : total) + ' report(s)';
}
function clearReportSearch() {
    var box = document.getElementById('txtReportSearch');
    if (box) { box.value = ''; box.focus(); }
    filterReports();
}
document.addEventListener('DOMContentLoaded', filterReports);
</script>
</head>
<body>
<form id="form1" runat="server">
<div class="container mt-4">

    <div class="card shadow">
        <div class="card-header bg-primary text-white">
            <h4 class="mb-0">Role-based Permission</h4>
            <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
        </div>

        <div class="card-body">
            <asp:HiddenField ID="hfUserId" runat="server" />

            <div class="row g-3">
                <div class="col-md-6">
                    <label>Role Name</label>
                    <asp:DropDownList ID="ddlRole" AutoPostBack="true" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddlRole_SelectedIndexChanged"></asp:DropDownList>
                </div>

                <div class="col-md-6">
                    <label>Module Name</label>
                    <asp:DropDownList ID="ddlmodule" AutoPostBack="true" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddlmodule_SelectedIndexChanged"></asp:DropDownList>
                </div>

                <div class="col-md-6">
                    <label>Menu Name</label>
                    <asp:DropDownList ID="ddlMenu" AutoPostBack="true" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddlMenu_SelectedIndexChanged"></asp:DropDownList>
                </div>

                <div class="col-md-6">
                    <label>Form Name</label>
                    <asp:DropDownList ID="ddlForm" AutoPostBack="true" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddlForm_SelectedIndexChanged"></asp:DropDownList>
                </div>
            </div>

            <div class="mt-3 text-end">
                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-success" OnClick="btnSave_Click"/>
                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-secondary" OnClick="btnClear_Click"/>
            </div>
        </div>
    </div>

    <!-- ================= Form Permission ================= -->
    <div class="card shadow mt-4">
        <div class="card-header bg-dark text-white">
            <h5 class="mb-0">Form Permission</h5>
        </div>
        <div class="card-body">
            <asp:GridView ID="gvModule" runat="server" CssClass="table table-bordered table-hover"
                AutoGenerateColumns="False" DataKeyNames="Form_ID" OnRowDataBound="gvModule_RowDataBound1">
                <Columns>

                    <asp:BoundField DataField="Form_ID" HeaderText="ID" />
                    <asp:BoundField DataField="Form_Name" HeaderText="Menu Name" />

                    <asp:TemplateField HeaderText="View">
                        <HeaderTemplate>
                            <asp:CheckBox ID="chkViewHdr" runat="server" Text=" View" OnClick="toggleCol(this, 'chkViewAll')" />
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:CheckBox ID="chkViewAll" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Add/Save">
                        <HeaderTemplate>
                            <asp:CheckBox ID="chkAddHdr" runat="server" Text=" Add" OnClick="toggleCol(this, 'chkAdd')" />
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:CheckBox ID="chkAdd" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Edit/Update">
                        <HeaderTemplate>
                            <asp:CheckBox ID="chkEditHdr" runat="server" Text=" Edit" OnClick="toggleCol(this, 'chkEdit')" />
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:CheckBox ID="chkEdit" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Delete">
                        <HeaderTemplate>
                            <asp:CheckBox ID="chkDeleteHdr" runat="server" Text=" Delete" OnClick="toggleCol(this, 'chkDelete')" />
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:CheckBox ID="chkDelete" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <!-- ================= Report Permission ================= -->
    <div class="card shadow mt-4 mb-4">
        <div class="card-header bg-info text-white d-flex flex-wrap justify-content-between align-items-center gap-2">
            <h5 class="mb-0">Report Permission</h5>
            <div class="d-flex align-items-center gap-2">
                <span id="rptCount" class="small"></span>
                <%-- name নেই: ফর্মে সাবমিট হয় না। Enter চাপলে Save চালু হওয়া আটকাতে return false --%>
                <input type="text" id="txtReportSearch" class="form-control form-control-sm" style="width: 260px;"
                    placeholder="Search report name..." autocomplete="off"
                    oninput="filterReports()" onkeydown="if (event.key === 'Enter') { return false; }" />
                <button type="button" class="btn btn-sm btn-light" onclick="clearReportSearch()">Clear</button>
            </div>
        </div>
        <div class="card-body">
            <asp:GridView ID="gvReport" runat="server" CssClass="table table-bordered table-hover"
                AutoGenerateColumns="False" DataKeyNames="Report_ID" OnRowDataBound="gvReport_RowDataBound">
                <Columns>
                    <asp:BoundField DataField="Report_ID" HeaderText="ID" />
                    <asp:BoundField DataField="Form_Name" HeaderText="Form Name" />
                    <asp:BoundField DataField="Report_Name" HeaderText="Report Name" />

                    <asp:TemplateField HeaderText="View">
                        <HeaderTemplate>
                            <asp:CheckBox ID="chkRptViewHdr" runat="server" Text=" View" OnClick="toggleCol(this, 'chkRptView')" />
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:CheckBox ID="chkRptView" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <div class="text-muted text-center p-3">এই Role / Module / Menu-তে কোনো Report পাওয়া যায়নি</div>
                </EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>

</div>
</form>
</body>
</html>


