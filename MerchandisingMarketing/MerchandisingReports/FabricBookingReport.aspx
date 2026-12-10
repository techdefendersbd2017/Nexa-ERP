<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="FabricBookingSheet.aspx.cs" Inherits="Nexa_ERP.MasterConfiguration.BuyerManagement.FabricBookingSheet" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Fabrics Booking Sheet</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.1/font/bootstrap-icons.css" rel="stylesheet" />
    <style>
        body { background:#f8fafc; font-family:Arial,Helvetica,sans-serif; color:#000; }
        .filter-bar { background:#fff; border:1px solid #e2e8f0; border-radius:.375rem; padding:.75rem 1rem; margin:1rem auto; max-width:1180px; }

        /* ===== SHEET (A4 landscape) ===== */
        .sheet { background:#fff; width:1123px; margin:0 auto 2rem; padding:18px 24px; font-size:11px; box-shadow:0 0 6px rgba(0,0,0,.15); }
        .sheet .co { text-align:center; line-height:1.5; }
        .sheet .co .name { font-size:13px; font-weight:700; }
        .sheet .co .addr { font-size:11px; }
        .sheet .co .title { font-size:13px; font-weight:700; }
        .hdr { display:flex; justify-content:space-between; align-items:flex-start; margin-top:6px; }
        .hdr .logo { width:110px; }
        .hdr .logo img { max-width:100px; max-height:70px; }
        .hdr table { border-collapse:collapse; }
        .hdr td { padding:1px 4px; vertical-align:top; font-size:11px; }
        .hdr td.l { font-weight:700; white-space:nowrap; }
        .hdr .img { width:140px; height:84px; border:1px solid #000; text-align:center; }
        .hdr .img img { max-width:100%; max-height:100%; }

        .sheet table.t { border-collapse:collapse; margin-top:4px; }
        .sheet table.t th, .sheet table.t td { border:1px solid #000; padding:2px 4px; font-size:11px; text-align:center; vertical-align:middle; }
        .sheet table.t th { font-weight:700; }
        .sheet table.t th.ob { background:#c7d2fe; }
        .sheet table.t td.num { text-align:right; }
        .sheet table.t tr.gt td { background:#e6f7f1; font-weight:700; }
        .sheet table.t td.fin { background:#fff8e6; }
        .sec-title { text-align:center; font-weight:700; margin-top:6px; }
        .fab-line { margin-top:8px; font-size:11px; }

        /* স্বাক্ষর (ইউজারের সেট করা, যত খুশি) */
        .sign { display:flex; justify-content:space-between; gap:8px; margin-top:50px; }
        .sign div { flex:0 1 18%; min-width:0; text-align:center; border-top:1px solid #000; padding-top:3px; font-weight:700; font-size:11px; word-break:break-word; }

        /* ===== ডায়ালগ (Columns ও Signature) ===== */
        .dlg { display:none; position:fixed; inset:0; background:rgba(15,23,42,.45); z-index:1000; align-items:center; justify-content:center; }
        .dlg .dcard { width:480px; max-width:94vw; max-height:88vh; background:#fff; border-radius:12px; box-shadow:0 20px 50px rgba(0,0,0,.35); display:flex; flex-direction:column; padding:18px 20px 14px; }
        .dlg .hd { display:flex; justify-content:space-between; align-items:flex-start; }
        .dlg h3 { margin:0; font-size:16px; color:#0f172a; }
        .dlg .x { border:0; background:none; font-size:20px; line-height:1; cursor:pointer; color:#64748b; }
        .dlg .hint { font-size:12px; color:#64748b; margin:6px 0 10px; line-height:1.4; }
        .dlg select.tsel { width:100%; margin-bottom:8px; padding:5px 8px; border:1px solid #cbd5e1; border-radius:6px; font-size:13px; }
        .dlg .list { overflow-y:auto; border:1px solid #e2e8f0; border-radius:8px; flex:1; min-height:120px; }
        .crow { display:flex; align-items:center; gap:8px; padding:6px 8px; border-bottom:1px solid #f1f5f9; background:#fff; font-size:13px; color:#0f172a; }
        .crow:last-child { border-bottom:0; }
        .crow.over { background:#dbeafe; }
        .crow.off .lbl { color:#94a3b8; text-decoration:line-through; }
        .crow .grip { cursor:grab; color:#94a3b8; font-size:15px; user-select:none; }
        .crow input[type=checkbox] { width:16px; height:16px; cursor:pointer; accent-color:#2563eb; }
        .crow input[type=text] { flex:1; min-width:0; padding:5px 8px; border:1px solid #cbd5e1; border-radius:6px; font-size:13px; font-family:inherit; }
        .crow.off input[type=text] { color:#94a3b8; background:#f8fafc; }
        .crow .lbl { flex:1; cursor:pointer; }
        .crow .mv { border:1px solid #cbd5e1; background:#f8fafc; border-radius:4px; width:24px; height:22px; font-size:11px; cursor:pointer; padding:0; color:#334155; }
        .crow .mv:disabled { opacity:.35; cursor:default; }
        .crow .del { border:1px solid #fca5a5; background:#fef2f2; color:#b91c1c; border-radius:4px; width:24px; height:22px; font-size:13px; cursor:pointer; padding:0; line-height:1; }
        .dlg .ft { display:flex; justify-content:flex-end; gap:8px; margin-top:12px; flex-wrap:wrap; }
        .dlg .ft .sp { flex:1; }
        .dlg .ft button { padding:7px 14px; font-size:13px; border-radius:6px; cursor:pointer; border:1px solid #cbd5e1; background:#fff; color:#334155; }
        .dlg .ft button.pri { background:#0a74da; border-color:#0a74da; color:#fff; }
        .dlg .ft button.add { background:#16a34a; border-color:#16a34a; color:#fff; }
        .dlg .ft button:disabled { opacity:.6; cursor:default; }

        @page { size:A4 landscape; margin:8mm; }
        @media print {
            body { background:#fff; }
            .no-print, .dlg { display:none !important; }
            .sheet { box-shadow:none; margin:0; width:100%; padding:0; }
        }
    </style>
</head>
<body>
<form id="form1" runat="server">

    <div class="filter-bar no-print">
        <div class="row g-2 align-items-end">
            <div class="col-md-3">
                <label class="form-label mb-0 small">PO No</label>
                <asp:DropDownList ID="ddlPO" runat="server" CssClass="form-select form-select-sm" />
            </div>
            <div class="col-md-3">
                <label class="form-label mb-0 small">Booking Status</label>
                <asp:DropDownList ID="ddlBooked" runat="server" CssClass="form-select form-select-sm">
                    <asp:ListItem Value="1" Selected="True">Booked only</asp:ListItem>
                    <asp:ListItem Value="">All lines</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="col-md-6 text-end">
                <asp:LinkButton ID="btnShow" runat="server" CssClass="btn btn-sm btn-primary" OnClick="btnShow_Click"><i class="bi bi-search"></i> Show</asp:LinkButton>
                <button type="button" class="btn btn-sm btn-outline-secondary" onclick="openCols()" title="Alt + C"><i class="bi bi-layout-three-columns"></i> Columns</button>
                <button type="button" class="btn btn-sm btn-outline-secondary" onclick="openSigs()" title="Alt + S"><i class="bi bi-pencil-square"></i> Signature</button>
                <button type="button" class="btn btn-sm btn-outline-dark" onclick="window.print();"><i class="bi bi-printer"></i> Print / PDF</button>
                <a href="FabricBookingReport.aspx" class="btn btn-sm btn-outline-secondary"><i class="bi bi-arrow-left"></i> Report</a>
            </div>
        </div>
        <div class="small text-muted mt-1">Logged in as: <b><asp:Label ID="lblUser" runat="server" /></b></div>
    </div>

    <asp:Panel ID="pnlSheet" runat="server" Visible="false">
        <div class="sheet">
            <asp:Literal ID="litSheet" runat="server" />
        </div>
    </asp:Panel>

    <!-- window.RPT_TABLES / window.RPT_SIGNS (সার্ভার থেকে) -->
    <asp:Literal ID="litSettings" runat="server" />

</form>

<!-- Show / Hide Columns (টেবিল অনুযায়ী) -->
<div id="colDlg" class="dlg">
    <div class="dcard">
        <div class="hd">
            <h3>Show / Hide Columns (টেবিল অনুযায়ী)</h3>
            <button type="button" class="x" onclick="closeCols()">&times;</button>
        </div>
        <div class="hint">উপরের লিস্ট থেকে টেবিল বাছুন। টিক তুললে কলাম স্ক্রিন, প্রিন্ট ও PDF এ লুকানো থাকবে। ☰ ধরে টেনে বা ▲ ▼ দিয়ে কলাম আগে-পিছে করুন। Done চাপলে সব টেবিলের সেটিং ডাটাবেসে সেভ হবে এবং পরেরবার থেকে এভাবেই খুলবে। Shortcut: Alt + C</div>
        <select id="colTable" class="tsel" onchange="colSwitch()"></select>
        <div id="colList" class="list"></div>
        <div class="ft">
            <button type="button" onclick="colShowAll()">Show All</button>
            <button type="button" onclick="colReset()">Reset This Table</button>
            <button type="button" onclick="colResetAll()">Reset All</button>
            <span class="sp"></span>
            <button type="button" id="colDone" class="pri" onclick="colSave()">Done</button>
        </div>
    </div>
</div>

<!-- Signature Setup -->
<div id="sigDlg" class="dlg">
    <div class="dcard">
        <div class="hd">
            <h3>Signature Setup (ফুটার স্বাক্ষর)</h3>
            <button type="button" class="x" onclick="closeSigs()">&times;</button>
        </div>
        <div class="hint">নিজের প্রয়োজন মতো স্বাক্ষরের নাম লিখুন, নতুন যোগ করুন, মুছুন, ▲ ▼ দিয়ে আগে-পিছে করুন বা টিক তুলে লুকান। Done চাপলে সেটিং ডাটাবেসে আপনার ইউজারের নামে সেভ হবে এবং স্ক্রিন, প্রিন্ট ও PDF এ আসবে। সর্বোচ্চ ১০টি। Shortcut: Alt + S</div>
        <div id="sigList" class="list"></div>
        <div class="ft">
            <button type="button" class="add" id="sigAdd" onclick="sigAdd()">+ নতুন স্বাক্ষর</button>
            <span class="sp"></span>
            <button type="button" onclick="sigReset()">Reset Default</button>
            <button type="button" id="sigDone" class="pri" onclick="sigSave()">Done</button>
        </div>
    </div>
</div>

<script>
var colTables = [], colCur = 0, dragFrom = -1;
var sigData = [];
var SIG_MAX = 10;
var SHOW_POSTBACK = '<%= btnShow.UniqueID %>';

/* ===================== কলাম ডায়ালগ (টেবিল অনুযায়ী) ===================== */
function openCols() {
    colTables = JSON.parse(JSON.stringify(window.RPT_TABLES || []));
    if (!colTables.length) { alert('আগে PO সিলেক্ট করে Show চাপুন, তারপর কলাম সেটিং করুন।'); return; }
    var sel = document.getElementById('colTable');
    sel.innerHTML = '';
    colTables.forEach(function (t, i) {
        var o = document.createElement('option'); o.value = i; o.textContent = t.t; sel.appendChild(o);
    });
    colCur = 0; sel.selectedIndex = 0;
    colRender();
    document.getElementById('sigDlg').style.display = 'none';
    document.getElementById('colDlg').style.display = 'flex';
}
function closeCols() { document.getElementById('colDlg').style.display = 'none'; }
function colSwitch() { colCur = document.getElementById('colTable').selectedIndex; colRender(); }

function colMove(from, to) {
    var cols = colTables[colCur].cols;
    if (to < 0 || to >= cols.length || from === to) return;
    var it = cols.splice(from, 1)[0];
    cols.splice(to, 0, it);
    colRender();
}

function colRender() {
    var cols = colTables[colCur].cols;
    var list = document.getElementById('colList');
    list.innerHTML = '';
    cols.forEach(function (c, i) {
        var row = document.createElement('div');
        row.className = 'crow' + (c.v ? '' : ' off');
        row.draggable = true;

        var grip = document.createElement('span'); grip.className = 'grip'; grip.textContent = '\u2630';
        var cb = document.createElement('input'); cb.type = 'checkbox'; cb.checked = !!c.v;
        cb.onchange = function () { c.v = cb.checked; row.className = 'crow' + (c.v ? '' : ' off'); };
        var lbl = document.createElement('span'); lbl.className = 'lbl'; lbl.textContent = c.t;
        lbl.onclick = function () { cb.checked = !cb.checked; cb.onchange(); };
        var up = document.createElement('button'); up.type = 'button'; up.className = 'mv'; up.textContent = '\u25B2'; up.disabled = (i === 0);
        up.onclick = function () { colMove(i, i - 1); };
        var dn = document.createElement('button'); dn.type = 'button'; dn.className = 'mv'; dn.textContent = '\u25BC'; dn.disabled = (i === cols.length - 1);
        dn.onclick = function () { colMove(i, i + 1); };

        row.addEventListener('dragstart', function (e) { dragFrom = i; try { e.dataTransfer.setData('text/plain', String(i)); } catch (x) { } });
        row.addEventListener('dragover', function (e) { e.preventDefault(); row.classList.add('over'); });
        row.addEventListener('dragleave', function () { row.classList.remove('over'); });
        row.addEventListener('drop', function (e) { e.preventDefault(); row.classList.remove('over'); if (dragFrom > -1) colMove(dragFrom, i); dragFrom = -1; });

        row.appendChild(grip); row.appendChild(cb); row.appendChild(lbl); row.appendChild(up); row.appendChild(dn);
        list.appendChild(row);
    });
}

function colShowAll() { colTables[colCur].cols.forEach(function (c) { c.v = true; }); colRender(); }

/* সার্ভারে POST (action = savecols | savesign) — সফল হলে শীট আবার আঁকা হয় */
function postSettings(action, body, btn) {
    if (btn) btn.disabled = true;
    fetch(location.pathname + '?action=' + action, {
        method: 'POST',
        headers: { 'Content-Type': 'application/x-www-form-urlencoded; charset=UTF-8' },
        body: body,
        credentials: 'same-origin'
    })
        .then(function (r) { return r.json(); })
        .then(function (j) {
            if (j.ok) __doPostBack(SHOW_POSTBACK, '');
            else { alert(j.msg || 'সেভ করা যায়নি'); if (btn) btn.disabled = false; }
        })
        .catch(function (e) { alert('সেভ ব্যর্থ: ' + e); if (btn) btn.disabled = false; });
}

function colSave() {
    var payload = {};
    for (var i = 0; i < colTables.length; i++) {
        var t = colTables[i];
        if (!t.cols.some(function (c) { return c.v; })) { alert('"' + t.t + '" টেবিলে কমপক্ষে একটি কলাম দেখাতে হবে।'); return; }
        payload[t.k] = t.cols.map(function (c) { return { k: c.k, v: !!c.v }; });
    }
    postSettings('savecols', 'json=' + encodeURIComponent(JSON.stringify(payload)), document.getElementById('colDone'));
}
function colReset() {
    if (!confirm('"' + colTables[colCur].t + '" টেবিলের কলাম ডিফল্ট ক্রম ও অবস্থায় ফিরবে। নিশ্চিত?')) return;
    postSettings('savecols', 'reset=1&t=' + encodeURIComponent(colTables[colCur].k), null);
}
function colResetAll() {
    if (!confirm('সব টেবিলের কলাম ডিফল্টে ফিরবে। নিশ্চিত?')) return;
    postSettings('savecols', 'reset=1&t=all', null);
}

/* ===================== স্বাক্ষর ডায়ালগ ===================== */
function openSigs() {
    sigData = JSON.parse(JSON.stringify(window.RPT_SIGNS || []));
    sigRender();
    document.getElementById('colDlg').style.display = 'none';
    document.getElementById('sigDlg').style.display = 'flex';
}
function closeSigs() { document.getElementById('sigDlg').style.display = 'none'; }

function sigMove(from, to) {
    if (to < 0 || to >= sigData.length || from === to) return;
    var it = sigData.splice(from, 1)[0];
    sigData.splice(to, 0, it);
    sigRender();
}

function sigRender() {
    var list = document.getElementById('sigList');
    list.innerHTML = '';
    if (!sigData.length) {
        var em = document.createElement('div');
        em.className = 'crow';
        em.textContent = 'কোনো স্বাক্ষর নেই। নিচের "+ নতুন স্বাক্ষর" চাপুন।';
        list.appendChild(em);
    }
    sigData.forEach(function (s, i) {
        var row = document.createElement('div');
        row.className = 'crow' + (s.v ? '' : ' off');
        row.draggable = true;

        var grip = document.createElement('span'); grip.className = 'grip'; grip.textContent = '\u2630';
        var cb = document.createElement('input'); cb.type = 'checkbox'; cb.checked = !!s.v; cb.title = 'দেখাবে';
        cb.onchange = function () { s.v = cb.checked; row.className = 'crow' + (s.v ? '' : ' off'); };
        var tx = document.createElement('input'); tx.type = 'text'; tx.value = s.t; tx.maxLength = 60; tx.placeholder = 'স্বাক্ষরের নাম / পদবী';
        tx.oninput = function () { s.t = tx.value; };
        var up = document.createElement('button'); up.type = 'button'; up.className = 'mv'; up.textContent = '\u25B2'; up.disabled = (i === 0);
        up.onclick = function () { sigMove(i, i - 1); };
        var dn = document.createElement('button'); dn.type = 'button'; dn.className = 'mv'; dn.textContent = '\u25BC'; dn.disabled = (i === sigData.length - 1);
        dn.onclick = function () { sigMove(i, i + 1); };
        var del = document.createElement('button'); del.type = 'button'; del.className = 'del'; del.textContent = '\u00D7'; del.title = 'মুছুন';
        del.onclick = function () { sigData.splice(i, 1); sigRender(); };

        row.addEventListener('dragstart', function (e) { dragFrom = i; try { e.dataTransfer.setData('text/plain', String(i)); } catch (x) { } });
        row.addEventListener('dragover', function (e) { e.preventDefault(); row.classList.add('over'); });
        row.addEventListener('dragleave', function () { row.classList.remove('over'); });
        row.addEventListener('drop', function (e) { e.preventDefault(); row.classList.remove('over'); if (dragFrom > -1) sigMove(dragFrom, i); dragFrom = -1; });

        row.appendChild(grip); row.appendChild(cb); row.appendChild(tx); row.appendChild(up); row.appendChild(dn); row.appendChild(del);
        list.appendChild(row);
    });
    document.getElementById('sigAdd').disabled = sigData.length >= SIG_MAX;
}

function sigAdd() {
    if (sigData.length >= SIG_MAX) { alert('সর্বোচ্চ ' + SIG_MAX + 'টি স্বাক্ষর দেওয়া যাবে।'); return; }
    sigData.push({ t: '', v: true });
    sigRender();
    var inputs = document.querySelectorAll('#sigList input[type=text]');
    if (inputs.length) inputs[inputs.length - 1].focus();
}

function sigSave() {
    var payload = sigData
        .filter(function (s) { return (s.t || '').trim().length > 0; })
        .map(function (s) { return { t: s.t.trim(), v: !!s.v }; });
    postSettings('savesign', 'json=' + encodeURIComponent(JSON.stringify(payload)), document.getElementById('sigDone'));
}
function sigReset() {
    if (!confirm('স্বাক্ষর ডিফল্ট অবস্থায় ফিরবে। নিশ্চিত?')) return;
    postSettings('savesign', 'reset=1', null);
}

/* ===================== শর্টকাট ===================== */
document.addEventListener('keydown', function (e) {
    var cd = document.getElementById('colDlg'), sd = document.getElementById('sigDlg');
    var plain = e.altKey && !e.ctrlKey && !e.shiftKey;
    if (plain && (e.code === 'KeyC' || e.key === 'c' || e.key === 'C')) {
        e.preventDefault();
        if (cd.style.display === 'flex') closeCols(); else openCols();
    } else if (plain && (e.code === 'KeyS' || e.key === 's' || e.key === 'S')) {
        e.preventDefault();
        if (sd.style.display === 'flex') closeSigs(); else openSigs();
    } else if (e.key === 'Escape') {
        if (cd.style.display === 'flex') closeCols();
        if (sd.style.display === 'flex') closeSigs();
    }
});
</script>
</body>
</html>
