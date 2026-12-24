<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RoleToModulePermission.aspx.cs" Inherits="Nexa_ERP.ERPConfiguration.UserAuthorization.RoleToModulePermission" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>Branch wise Role Permission - NexaERP</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body { background: #f4f6f9; }
        .card { border-radius: 12px; }
        .node { border: 1px solid #e3e7ee; border-radius: 8px; background: #fff; margin-bottom: 8px; }
        .node > summary { padding: 8px 12px; cursor: pointer; }
        .node > .children { padding: 4px 12px 8px 28px; }
        .leaf { display: flex; flex-wrap: wrap; gap: 4px 18px; padding: 6px 0; border-bottom: 1px dashed #e3e7ee; }
        .leaf .name { min-width: 260px; }
        .reports { flex-basis: 100%; padding-left: 26px; font-size: .9rem; }
        label { cursor: pointer; }
    </style>
</head>
<body>
<form id="form1" runat="server">
<div class="container my-4">
    <div class="card shadow">
        <div class="card-header bg-primary text-white"><h4 class="mb-0">Branch wise Role → Module / Menu / Form Permission</h4></div>
        <div class="card-body">
            <div class="row g-3 align-items-end">
                <div class="col-md-5">
                    <label class="form-label fw-bold">Branch</label>
                    <asp:DropDownList ID="ddlBranch" runat="server" CssClass="form-select" />
                </div>
                <div class="col-md-5">
                    <label class="form-label fw-bold">Role</label>
                    <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-select" />
                </div>
                <div class="col-md-2 d-grid">
                    <asp:Button ID="btnLoad" runat="server" Text="Load Permission" CssClass="btn btn-primary" OnClick="btnLoad_Click" />
                </div>
            </div>
            <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
        </div>
    </div>

    <asp:Panel ID="pnlMatrix" runat="server" Visible="false" CssClass="mt-3">
        <div class="alert alert-info py-2"><asp:Label ID="lblLoaded" runat="server" /></div>
        <div class="d-flex flex-wrap gap-2 mb-2">
            <input type="search" id="txtSearch" class="form-control w-auto flex-grow-1" placeholder="Search module / menu / form..." />
            <button type="button" class="btn btn-outline-secondary" onclick="openAll(true)">Expand all</button>
            <button type="button" class="btn btn-outline-secondary" onclick="openAll(false)">Collapse all</button>
            <button type="button" class="btn btn-outline-primary" onclick="checkAll(true)">Select all</button>
            <button type="button" class="btn btn-outline-danger" onclick="checkAll(false)">Deselect all</button>
        </div>
        <div class="mb-2 fw-bold" id="counts"></div>
        <div id="tree"><asp:Literal ID="ltrTree" runat="server" EnableViewState="false" /></div>
        <div class="d-flex gap-2 mt-3">
            <asp:Button ID="btnSave" runat="server" Text="Save Permissions" CssClass="btn btn-success px-4"
                OnClick="btnSave_Click" OnClientClick="return confirmSave();" />
            <button type="button" class="btn btn-secondary" onclick="resetTree()">Reset</button>
        </div>
    </asp:Panel>
</div>
</form>
<script>
var tree = document.getElementById('tree');
function boxes(sel) { return tree ? Array.prototype.slice.call(tree.querySelectorAll(sel)) : []; }

// parent বন্ধ থাকলে child বন্ধ (module > menu > form > add/edit/delete/report)
function sync() {
    if (!tree) return;
    boxes('input[data-level]').forEach(function (parent) {
        var scope = parent.closest('[data-node]');
        boxes('input').forEach(function (child) {
            if (child === parent || !scope.contains(child) || child.getAttribute('data-parent') !== parent.id) return;
            child.disabled = parent.disabled || !parent.checked;
            if (child.disabled) child.checked = false;
        });
    });
    var n = function (name) { return boxes('input[name=' + name + ']:checked').length + '/' + boxes('input[name=' + name + ']').length; };
    document.getElementById('counts').textContent =
        'Module ' + n('mod') + '  |  Menu ' + n('menu') + '  |  Form ' + n('form') + '  |  Report ' + n('rpt');
}
function openAll(open) { boxes('details').forEach(function (d) { d.open = open; }); }
function checkAll(value) {
    // উপর থেকে নিচে: parent আগে চালু হলে child চালু করা যায়
    boxes('input').forEach(function (c) { c.disabled = false; c.checked = value; });
    sync();
}
function resetTree() { boxes('input').forEach(function (c) { c.disabled = false; c.checked = c.defaultChecked; }); sync(); }
function confirmSave() {
    var removed = boxes('input').filter(function (c) { return c.defaultChecked && !c.checked; }).length;
    return removed === 0 || confirm(removed + ' টি পারমিশন বাতিল হবে। সেভ করবেন?');
}
if (tree) {
    tree.addEventListener('change', sync);
    document.getElementById('txtSearch').addEventListener('input', function () {
        var term = this.value.trim().toLowerCase();
        function visit(node, parentHit) {
            var hit = parentHit || (node.getAttribute('data-name') || '').toLowerCase().indexOf(term) > -1;
            var childHit = false;
            var holder = node.querySelector(':scope > .children');
            if (holder) Array.prototype.forEach.call(holder.children, function (c) { if (visit(c, hit)) childHit = true; });
            node.style.display = (hit || childHit) ? '' : 'none';
            if (term && childHit) node.open = true;
            return hit || childHit;
        }
        Array.prototype.forEach.call(tree.children, function (c) { visit(c, false); });
    });
    document.getElementById('txtSearch').addEventListener('keydown', function (e) { if (e.key === 'Enter') e.preventDefault(); });
    sync();
}
</script>
</body>
</html>
