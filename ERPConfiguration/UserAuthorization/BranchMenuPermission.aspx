<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BranchMenuPermission.aspx.cs" Inherits="Nexa_ERP.ERPConfiguration.UserAuthorization.BranchMenuPermission" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Branch Menu Permission</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        .tree details { margin: 2px 0; }
        .tree summary { cursor: pointer; padding: 4px 0; }
        .tree .children { margin-left: 12px; padding-left: 14px; border-left: 1px dashed #0d6efd; }
        .tree label { cursor: pointer; margin-left: 4px; }
        .tree .leaf { padding: 3px 0; }
        .hide { display: none !important; }
    </style>
</head>
<body class="bg-light">
<form id="form1" runat="server">
    <div class="container py-3" style="max-width:860px">
        <h5>ব্রাঞ্চভিত্তিক মেনু পারমিশন</h5>

        <asp:DropDownList ID="ddlBranch" runat="server" CssClass="form-select my-2"
            AutoPostBack="true" OnSelectedIndexChanged="ddlBranch_SelectedIndexChanged" />

        <div class="row g-2">
            <div class="col-md-6">
                <input type="search" id="txtSearch" class="form-control" placeholder="মডিউল, মেনু বা ফর্ম খুঁজুন..." />
            </div>
            <div class="col-md-3">
                <select id="selModule" class="form-select"><option value="">সব মডিউল</option></select>
            </div>
            <div class="col-md-3">
                <select id="selStatus" class="form-select">
                    <option value="">সব ফর্ম</option>
                    <option value="1">সিলেক্ট করা</option>
                    <option value="0">সিলেক্ট না করা</option>
                </select>
            </div>
        </div>

        <div class="d-flex flex-wrap gap-2 my-2 align-items-center">
            <button type="button" id="btnExpand" class="btn btn-sm btn-outline-secondary">সব খুলুন</button>
            <button type="button" id="btnCollapse" class="btn btn-sm btn-outline-secondary">সব বন্ধ করুন</button>
            <button type="button" id="btnCheck" class="btn btn-sm btn-outline-success">দৃশ্যমান সব সিলেক্ট</button>
            <button type="button" id="btnUncheck" class="btn btn-sm btn-outline-danger">দৃশ্যমান সব বাদ</button>
            <span id="spnCount" class="ms-auto text-muted small"></span>
        </div>

        <div id="tree" class="tree bg-white border rounded p-3 mb-2" style="max-height:60vh;overflow:auto">
            <asp:Literal ID="ltrTree" runat="server" />
            <div id="noResult" class="text-muted hide">কিছু পাওয়া যায়নি।</div>
        </div>

        <asp:Button ID="btnSave" runat="server" Text="পারমিশন সেভ করুন" CssClass="btn btn-primary"
            OnClick="btnSave_Click" />
        <asp:Label ID="lblMessage" runat="server" CssClass="ms-2" />
    </div>
</form>

<script>
(function () {
    var tree = document.getElementById('tree');
    var search = document.getElementById('txtSearch');
    var selModule = document.getElementById('selModule');
    var selStatus = document.getElementById('selStatus');

    function all(selector, root) {
        return Array.prototype.slice.call((root || tree).querySelectorAll(selector));
    }
    function nameOf(node) {
        return node.querySelector('summary label').textContent.toLowerCase();
    }

    var modules = all('details.module');
    modules.forEach(function (m, i) {
        selModule.add(new Option(m.querySelector('summary label').textContent, String(i)));
    });

    // প্যারেন্ট চেকবক্স: সব / কিছু / কোনোটি না
    function refresh() {
        all('details').forEach(function (d) {
            var leaves = all('.leaf input', d);
            var on = leaves.filter(function (c) { return c.checked; }).length;
            var box = d.querySelector('summary input');
            box.checked = on > 0 && on === leaves.length;
            box.indeterminate = on > 0 && on < leaves.length;
        });
        document.getElementById('spnCount').textContent =
            'সিলেক্ট: ' + all('.leaf input:checked').length + ' / ' + all('.leaf input').length;
    }

    function applyFilter() {
        var term = search.value.trim().toLowerCase();
        var status = selStatus.value;
        var filtering = term !== '' || status !== '' || selModule.value !== '';
        var found = false;

        modules.forEach(function (m, i) {
            var moduleShown = false;
            var moduleHit = nameOf(m).indexOf(term) > -1;

            all('details.menu', m).forEach(function (menu) {
                var menuHit = moduleHit || nameOf(menu).indexOf(term) > -1;
                var menuShown = false;

                all('.leaf', menu).forEach(function (leaf) {
                    var checked = leaf.querySelector('input').checked;
                    var show = (menuHit || leaf.textContent.toLowerCase().indexOf(term) > -1)
                        && (status === '' || checked === (status === '1'))
                        && (selModule.value === '' || selModule.value === String(i));
                    leaf.classList.toggle('hide', !show);
                    if (show) menuShown = true;
                });

                menu.classList.toggle('hide', !menuShown);
                if (filtering) menu.open = menuShown;
                if (menuShown) moduleShown = true;
            });

            m.classList.toggle('hide', !moduleShown);
            if (filtering) m.open = moduleShown;
            if (moduleShown) found = true;
        });

        document.getElementById('noResult').classList.toggle('hide', found);
    }

    function setVisible(boxes, value) {
        boxes.forEach(function (c) {
            if (!c.closest('.hide')) c.checked = value;
        });
        refresh();
    }

    tree.addEventListener('change', function (e) {
        var d = e.target.closest('details');
        if (e.target.parentNode.tagName === 'SUMMARY') {
            setVisible(all('.leaf input', d), e.target.checked);
        } else {
            refresh();
        }
    });

    search.addEventListener('input', applyFilter);
    search.addEventListener('keydown', function (e) {
        if (e.key === 'Enter') e.preventDefault();
    });
    selModule.addEventListener('change', applyFilter);
    selStatus.addEventListener('change', applyFilter);

    document.getElementById('btnExpand').onclick = function () {
        all('details').forEach(function (d) { d.open = true; });
    };
    document.getElementById('btnCollapse').onclick = function () {
        all('details').forEach(function (d) { d.open = false; });
    };
    document.getElementById('btnCheck').onclick = function () { setVisible(all('.leaf input'), true); };
    document.getElementById('btnUncheck').onclick = function () { setVisible(all('.leaf input'), false); };

    refresh();
    applyFilter();
})();
</script>
</body>
</html>
