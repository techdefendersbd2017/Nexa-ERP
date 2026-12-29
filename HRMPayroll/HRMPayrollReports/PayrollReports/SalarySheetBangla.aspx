<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SalarySheetBangla.aspx.cs" Inherits="Nexa_ERP.HRMPayroll.HRMPayrollReports.PayrollReports.SalarySheetBangla" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <title>মাসিক বেতন পত্র</title>
    <link href="https://fonts.googleapis.com/css2?family=Noto+Sans+Bengali:wght@400;700&display=swap" rel="stylesheet" crossorigin="anonymous" />
    <style>
        @page { size: A4 landscape; margin: 5mm; }
        * { box-sizing: border-box; }
        body { font-family: 'Kalpurush', 'Nikosh', 'SolaimanLipi', 'Noto Sans Bengali', 'Vrinda', Arial, sans-serif; margin: 0; background: #e5e7eb; color: #000; }

        .toolbar { position: sticky; top: 0; background: #1e293b; padding: 8px 16px; text-align: right; z-index: 10; }
        .toolbar button { padding: 6px 16px; font-size: 13px; cursor: pointer; border: 0; border-radius: 4px; background: #2563eb; color: #fff; margin-left: 6px; }
        .toolbar button.alt { background: #475569; }
        .msg { margin: 20px; padding: 14px; background: #fef2f2; border: 1px solid #fca5a5; color: #991b1b; font-size: 14px; }

        /* ---- পৃষ্ঠা: A4 landscape (৫ মিমি মার্জিন বাদে 287 x 199 মিমি) ---- */
        .pg { position: relative; width: 287mm; height: 199mm; margin: 10px auto; background: #fff; overflow: hidden; page-break-after: always; break-after: page; }
        .pg:last-child { page-break-after: auto; break-after: auto; }

        /* ---- বিস্তারিত পৃষ্ঠার হেডার ---- */
        .box { border: 1.5px solid #000; }
        .ph { display: flex; justify-content: space-between; align-items: flex-start; padding: 3px 6px 4px; }
        .ph .co { font-size: 20px; font-weight: bold; line-height: 1.15; }
        .ph .ad { font-size: 11.5px; }
        .ph .pn { font: bold 10px Arial, sans-serif; text-align: center; }
        .ph .pay { font-size: 13px; text-align: center; margin-top: 8px; }
        .ph .tt { font-size: 15px; font-weight: bold; text-align: right; }
        .ph .sec { font-size: 15px; text-align: right; }

        /* ---- টেবিল ---- */
        table.sheet { width: 100%; border-collapse: collapse; table-layout: fixed; }
        table.sheet th, table.sheet td { border: 1px solid #000; padding: 0 1px; overflow: hidden; }
        table.sheet thead th { background: #d9d9d9; font-weight: bold; font-size: 8px; line-height: 1.1; text-align: center; vertical-align: middle; }
        table.sheet thead th.stkh { padding: 0; vertical-align: top; }
        .stkh div { height: 16px; line-height: 16px; border-bottom: 1px solid #000; font-size: 8px; white-space: nowrap; }
        .stkh div:last-child { border-bottom: 0; }
        .vt, .vt2 { writing-mode: vertical-rl; transform: rotate(180deg); display: inline-block; line-height: 1.05; }
        .vt { max-height: 64px; }
        .vt2 { max-height: 46px; }

        tr.dr { height: 70px; }
        tr.dr td { font-size: 9.5px; text-align: center; vertical-align: middle; }
        tr.dr td.l { text-align: left; vertical-align: top; padding: 2px; font-size: 14px !important; line-height: 1.15; }
        td.b { font-weight: bold; }
        td.stk { padding: 0; }
        td.stk .s { height: 19px; line-height: 19px; border-bottom: 1px solid #000; text-align: center; font-size: 9.5px; white-space: nowrap; }
        td.stk .s:last-child { border-bottom: 0; }
        .rv { writing-mode: vertical-rl; transform: rotate(180deg); display: inline-block; line-height: 1; white-space: nowrap; }

        tr.tr td { height: 40px; font-size: 9.5px; font-weight: bold; text-align: center; vertical-align: middle; }
        tr.tr td.tl { font-size: 17px; }

        /* ---- স্বাক্ষর (ইউজারের তৈরি করা, যত খুশি) ---- */
        .sign { position: absolute; left: 0; right: 0; bottom: 3mm; display: flex; justify-content: space-between; gap: 8px; padding: 0 4px; font: bold 12px Arial, 'Noto Sans Bengali', 'Kalpurush', sans-serif; }
        .sign div { flex: 0 1 112px; min-width: 0; border-top: 1px solid #000; text-align: center; padding-top: 3px; line-height: 1.15; word-break: break-word; }

        /* ---- সারসংক্ষেপ পৃষ্ঠা ---- */
        .pnr { position: absolute; right: 10px; top: 4px; font: bold 10px Arial, sans-serif; }
        .sh { text-align: center; border-bottom: 1px solid #000; padding-bottom: 8px; margin: 22px 6px 0; }
        .sh .co { font-size: 32px; font-weight: bold; line-height: 1.2; }
        .sh .ad { font-size: 14px; }
        .sr { display: flex; justify-content: space-between; align-items: flex-end; padding: 22px 8px 0; }
        .sr .sec { font-size: 24px; }
        .sr .tt { font-size: 26px; font-weight: bold; }
        .paybox { width: 300px; margin: 14px auto 12px; border-top: 1px solid #000; border-bottom: 2px solid #000; text-align: center; font-size: 24px; font-weight: bold; padding: 2px 0; }
        .sumwrap { display: flex; justify-content: center; gap: 70px; margin-top: 8px; }
        .sumwrap table { border-collapse: collapse; }
        .sumwrap td { font-size: 19px; padding: 2px 3px; line-height: 1.3; }
        .sumwrap td.lb { text-align: right; }
        .sumwrap td.cl { width: 14px; text-align: center; }
        .sumwrap td.vl { text-align: left; min-width: 110px; }
        .sumwrap tr.b td { font-weight: bold; }

        /* ---- ডায়ালগ (Columns ও Signature দুটোর জন্য) ---- */
        .dlg { display: none; position: fixed; inset: 0; background: rgba(15,23,42,.45); z-index: 100; align-items: center; justify-content: center; font-family: 'Segoe UI', 'Noto Sans Bengali', Arial, sans-serif; }
        .dlg .card { width: 460px; max-width: 94vw; max-height: 88vh; background: #fff; border-radius: 12px; box-shadow: 0 20px 50px rgba(0,0,0,.35); display: flex; flex-direction: column; padding: 18px 20px 14px; }
        .dlg .hd { display: flex; justify-content: space-between; align-items: flex-start; }
        .dlg h3 { margin: 0; font-size: 16px; color: #0f172a; }
        .dlg .x { border: 0; background: none; font-size: 20px; line-height: 1; cursor: pointer; color: #64748b; }
        .dlg .hint { font-size: 12px; color: #64748b; margin: 6px 0 10px; line-height: 1.4; }
        .dlg .list { overflow-y: auto; border: 1px solid #e2e8f0; border-radius: 8px; flex: 1; min-height: 120px; }
        .crow { display: flex; align-items: center; gap: 8px; padding: 6px 8px; border-bottom: 1px solid #f1f5f9; background: #fff; font-size: 13px; color: #0f172a; }
        .crow:last-child { border-bottom: 0; }
        .crow.over { background: #dbeafe; }
        .crow.off .lbl { color: #94a3b8; text-decoration: line-through; }
        .crow .grip { cursor: grab; color: #94a3b8; font-size: 15px; user-select: none; }
        .crow input[type=checkbox] { width: 16px; height: 16px; cursor: pointer; accent-color: #2563eb; }
        .crow input[type=text] { flex: 1; min-width: 0; padding: 5px 8px; border: 1px solid #cbd5e1; border-radius: 6px; font-size: 13px; font-family: inherit; }
        .crow.off input[type=text] { color: #94a3b8; background: #f8fafc; }
        .crow .lbl { flex: 1; }
        .crow .mv { border: 1px solid #cbd5e1; background: #f8fafc; border-radius: 4px; width: 24px; height: 22px; font-size: 11px; cursor: pointer; padding: 0; color: #334155; }
        .crow .mv:disabled { opacity: .35; cursor: default; }
        .crow .del { border: 1px solid #fca5a5; background: #fef2f2; color: #b91c1c; border-radius: 4px; width: 24px; height: 22px; font-size: 13px; cursor: pointer; padding: 0; line-height: 1; }
        .dlg .ft { display: flex; justify-content: flex-end; gap: 8px; margin-top: 12px; }
        .dlg .ft .sp { flex: 1; }
        .dlg .ft button { padding: 7px 16px; font-size: 13px; border-radius: 6px; cursor: pointer; border: 1px solid #cbd5e1; background: #fff; color: #334155; }
        .dlg .ft button.pri { background: #0a74da; border-color: #0a74da; color: #fff; }
        .dlg .ft button.add { background: #16a34a; border-color: #16a34a; color: #fff; }
        .dlg .ft button:disabled { opacity: .6; cursor: default; }

        @media print {
            body { background: #fff; }
            .toolbar, .dlg { display: none !important; }
            .pg { margin: 0; }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="toolbar">
            <button type="button" class="alt" onclick="openSigs()" title="Alt + S">&#9998; Signature</button>
            <button type="button" class="alt" onclick="openCols()" title="Alt + C">&#9638; Columns</button>
            <button type="button" onclick="window.print()">Print</button>
            <button type="button" onclick="downloadPdf(this)">PDF</button>
            <button type="button" onclick="downloadOffice(false)">Word</button>
            <button type="button" onclick="downloadOffice(true)">Excel</button>
        </div>
        <asp:Literal ID="litReport" runat="server" />
    </form>

    <!-- Show / Hide Columns -->
    <div id="colDlg" class="dlg">
        <div class="card">
            <div class="hd">
                <h3>Show / Hide Columns</h3>
                <button type="button" class="x" onclick="closeCols()">&times;</button>
            </div>
            <div class="hint">টিক তুললে কলাম স্ক্রিন, প্রিন্ট ও PDF এ লুকানো থাকবে। ☰ ধরে টেনে বা ▲ ▼ দিয়ে কলাম আগে-পিছে করুন। Done চাপলে সেটিং ডাটাবেসে সেভ হবে এবং পরেরবার থেকে এভাবেই খুলবে। Shortcut: Alt + C</div>
            <div id="colList" class="list"></div>
            <div class="ft">
                <button type="button" onclick="colShowAll()">Show All</button>
                <button type="button" onclick="colReset()">Reset Default</button>
                <button type="button" id="colDone" class="pri" onclick="colSave()">Done</button>
            </div>
        </div>
    </div>

    <!-- Signature Setup -->
    <div id="sigDlg" class="dlg">
        <div class="card">
            <div class="hd">
                <h3>Signature Setup (ফুটার স্বাক্ষর)</h3>
                <button type="button" class="x" onclick="closeSigs()">&times;</button>
            </div>
            <div class="hint">নিজের প্রয়োজন মতো স্বাক্ষরের নাম লিখুন, নতুন যোগ করুন, মুছুন, ▲ ▼ দিয়ে আগে-পিছে করুন বা টিক তুলে লুকান। Done চাপলে সেটিং ডাটাবেসে (NexaMaster) আপনার ইউজারের নামে সেভ হবে এবং স্ক্রিন, প্রিন্ট ও PDF এ আসবে। সর্বোচ্চ ১০টি। Shortcut: Alt + S</div>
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
var colData = [];
var dragFrom = -1;
var sigData = [];
var SIG_MAX = 10;

/* ===================== কলাম ডায়ালগ ===================== */
function openCols() {
    colData = JSON.parse(JSON.stringify(window.RPT_COLS || []));
    if (!colData.length) { alert('কোনো কলাম পাওয়া যায়নি। রিপোর্ট লোড হওয়ার পর চেষ্টা করুন।'); return; }
    colRender();
    document.getElementById('sigDlg').style.display = 'none';
    document.getElementById('colDlg').style.display = 'flex';
}
function closeCols() { document.getElementById('colDlg').style.display = 'none'; }

function colMove(from, to) {
    if (to < 0 || to >= colData.length || from === to) return;
    var it = colData.splice(from, 1)[0];
    colData.splice(to, 0, it);
    colRender();
}

function colRender() {
    var list = document.getElementById('colList');
    list.innerHTML = '';
    colData.forEach(function (c, i) {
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
        var dn = document.createElement('button'); dn.type = 'button'; dn.className = 'mv'; dn.textContent = '\u25BC'; dn.disabled = (i === colData.length - 1);
        dn.onclick = function () { colMove(i, i + 1); };

        row.addEventListener('dragstart', function (e) { dragFrom = i; try { e.dataTransfer.setData('text/plain', String(i)); } catch (x) { } });
        row.addEventListener('dragover', function (e) { e.preventDefault(); row.classList.add('over'); });
        row.addEventListener('dragleave', function () { row.classList.remove('over'); });
        row.addEventListener('drop', function (e) { e.preventDefault(); row.classList.remove('over'); if (dragFrom > -1) colMove(dragFrom, i); dragFrom = -1; });

        row.appendChild(grip); row.appendChild(cb); row.appendChild(lbl); row.appendChild(up); row.appendChild(dn);
        list.appendChild(row);
    });
}

function colShowAll() { colData.forEach(function (c) { c.v = true; }); colRender(); }

/* সার্ভারে POST (action = savecols | savesign) */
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
            if (j.ok) location.reload();          // সার্ভার নতুন সেটিং দিয়ে রিপোর্ট আবার আঁকবে
            else { alert(j.msg || 'সেভ করা যায়নি'); if (btn) btn.disabled = false; }
        })
        .catch(function (e) { alert('সেভ ব্যর্থ: ' + e); if (btn) btn.disabled = false; });
}

function colSave() {
    if (!colData.some(function (c) { return c.v; })) { alert('কমপক্ষে একটি কলাম দেখাতে হবে।'); return; }
    var payload = colData.map(function (c) { return { k: c.k, v: !!c.v }; });
    postSettings('savecols', 'json=' + encodeURIComponent(JSON.stringify(payload)), document.getElementById('colDone'));
}

function colReset() {
    if (!confirm('সব কলাম ডিফল্ট ক্রম ও অবস্থায় ফিরবে। নিশ্চিত?')) return;
    postSettings('savecols', 'reset=1', null);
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
    <script src="https://cdn.jsdelivr.net/npm/html-to-image@1.11.11/dist/html-to-image.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jspdf/2.5.1/jspdf.umd.min.js"></script>
    <script>
/* SalarySheetBangla: PDF / Word / Excel ডাউনলোড */
(function () {
    var FILE = 'Salary_Sheet_' + (new URLSearchParams(location.search).get('from') || '').substring(0, 7);
    var NL = '\r\n';

    function getPages() {
        var p = Array.from(document.querySelectorAll('.pg'));
        if (!p.length) alert('কোনো বেতন পত্র নেই।');
        return p;
    }
    // ছবি সহ রিপোর্ট legal (345mm), ছবি ছাড়া A4 (287mm)
    function isLegal(pg) { return pg.offsetWidth * 25.4 / 96 > 300; }

    /* ===================== PDF: স্ক্রিনে যেমন, ঠিক তেমন ===================== */
    window.downloadPdf = async function (btn) {
        var list = getPages();
        if (!list.length) return;
        btn.disabled = true;
        try {
            var legal = isLegal(list[0]);
            var w = legal ? 345 : 287, h = legal ? 205 : 199;
            var format = legal ? 'legal' : 'a4';
            var pdf = new jspdf.jsPDF({ orientation: 'landscape', unit: 'mm', format: format, compress: true });
            await document.fonts.ready;
            var fontCss;
            try { fontCss = await htmlToImage.getFontEmbedCSS(list[0]); } catch (e) { }

            for (var i = 0; i < list.length; i++) {
                btn.textContent = 'PDF ' + (i + 1) + '/' + list.length;
                var opt = { quality: 0.92, pixelRatio: 2, backgroundColor: '#fff', style: { margin: '0' } };
                if (fontCss) opt.fontEmbedCSS = fontCss;
                var img = await htmlToImage.toJpeg(list[i], opt);
                if (i) pdf.addPage(format, 'landscape');
                pdf.addImage(img, 'JPEG', 5, 5, w, h);
            }
            pdf.save(FILE + '.pdf');
        } catch (ex) {
            console.error(ex);
            alert('PDF তৈরি হয়নি। Print থেকে Save as PDF ব্যবহার করুন।');
        }
        btn.disabled = false;
        btn.textContent = 'PDF';
    };

    /* ===================== Word / Excel ===================== */
    function esc(s) {
        return String(s).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
    }
    function txt(root, sel) {
        var e = root.querySelector(sel);
        return e ? esc(e.textContent) : '';
    }
    function td(html, span, style) {
        return '<td colspan="' + span + '" style="border:none;' + (style || '') + '">' + html + '</td>';
    }

    // মোট কলামগুলোকে প্রস্থ অনুপাতে কয়েকটি অংশে ভাগ করা (colspan এর জন্য)
    function spans(widths, fr) {
        var n = widths.length, total = widths.reduce(function (a, b) { return a + b; }, 0);
        if (n < fr.length) return null;
        var out = [], col = 0, acc = 0, target = 0;
        for (var p = 0; p < fr.length; p++) {
            target += fr[p] * total;
            var left = fr.length - p - 1, c = 0;
            while (col < n - left && (c === 0 || left === 0 || acc + widths[col] / 2 <= target)) {
                acc += widths[col]; col++; c++;
            }
            out.push(c);
        }
        return out;
    }
    // এক সারিতে কয়েকটি অংশ; কলাম খুব কম হলে এক ঘরে জোড়া লাগে
    function line(widths, fr, cells) {
        var s = spans(widths, fr);
        if (!s) return '<tr>' + td(cells.map(function (c) { return c[0]; }).join(' &nbsp; '), widths.length, 'text-align:center;') + '</tr>';
        return '<tr>' + cells.map(function (c, i) { return td(c[0], s[i], c[1]); }).join('') + '</tr>';
    }

    // বিস্তারিত টেবিল
    function sheetRows(table, widths, excel, pageW) {
        var t = table.cloneNode(true);
        var total = widths.reduce(function (a, b) { return a + b; }, 0);
        var vertical = excel ? 'mso-rotate:90;' : 'layout-flow:vertical;mso-layout-flow-alt:bottom-to-top;';
        var base = 'border:.5pt solid #000;text-align:center;vertical-align:middle;padding:0;';

        t.querySelectorAll('th,td').forEach(function (c) {
            var st = base, head = c.tagName === 'TH';
            var v = c.querySelector('.vt,.vt2,.rv');
            var stack = c.matches('.stk,.stkh');

            if (head) st += 'background:#d9d9d9;font-weight:bold;font-size:6pt;';
            else if (c.classList.contains('b') || c.closest('tr.tr')) st += 'font-weight:bold;';
            if (c.style.fontSize) st += 'font-size:11pt;';          // নামের কলাম
            if (c.classList.contains('l')) st += 'text-align:left;vertical-align:top;';

            if (v) { st += vertical; c.textContent = v.textContent; }
            else if (stack)
                c.innerHTML = Array.from(c.children).map(function (d) { return d.innerHTML; })
                    .join('<br style="mso-data-placement:same-cell">');
            if (excel) st += "mso-number-format:'\\@';";

            c.removeAttribute('class');
            c.setAttribute('style', st);
        });

        var head = t.querySelectorAll('thead tr');
        head[0].style.height = '14pt';
        if (head[1]) head[1].style.height = '48pt';
        t.querySelectorAll('tbody tr').forEach(function (tr) {
            tr.removeAttribute('class');
            tr.style.height = '38pt';
            if (tr.children.length === widths.length)
                Array.from(tr.children).forEach(function (c, i) {
                    c.style.width = (widths[i] / total * pageW).toFixed(1) + 'pt';
                });
        });
        return t.querySelector('thead').innerHTML + t.querySelector('tbody').innerHTML;
    }

    // একটি পৃষ্ঠার সব সারি
    function pageRows(pg, widths, excel, pageW) {
        var n = widths.length, html = '';
        var center = 'text-align:center;';

        if (pg.querySelector('.ph')) {                       // বিস্তারিত পৃষ্ঠার হেডার
            var fr = [0.4, 0.22, 0.38];
            html += line(widths, fr, [
                ['<b>' + txt(pg, '.ph .co') + '</b>', 'font-size:14pt;'],
                [txt(pg, '.pn'), center],
                ['<b>' + txt(pg, '.ph .tt') + '</b>', 'text-align:right;font-size:11pt;']]);
            html += line(widths, fr, [
                [txt(pg, '.ph .ad'), ''],
                [txt(pg, '.ph .pay'), center],
                [txt(pg, '.ph .sec'), 'text-align:right;']]);
            html += sheetRows(pg.querySelector('table.sheet'), widths, excel, pageW);
        } else {                                             // সারসংক্ষেপ পৃষ্ঠা
            html += '<tr>' + td(txt(pg, '.pnr'), n, 'text-align:right;') + '</tr>';
            html += '<tr>' + td('<b>' + txt(pg, '.sh .co') + '</b>', n, center + 'font-size:22pt;') + '</tr>';
            html += '<tr>' + td(txt(pg, '.sh .ad'), n, center + 'font-size:10pt;border-bottom:.5pt solid #000;') + '</tr>';
            html += line(widths, [0.5, 0.5], [
                [txt(pg, '.sr .sec'), 'font-size:15pt;'],
                ['<b>' + txt(pg, '.sr .tt') + '</b>', 'text-align:right;font-size:16pt;']]);
            html += '<tr>' + td('<b>' + txt(pg, '.paybox') + '</b>', n, center + 'font-size:15pt;') + '</tr>';

            var tables = pg.querySelectorAll('.sumwrap table');
            var a = tables[0].rows, b = tables[1].rows;
            for (var i = 0; i < Math.max(a.length, b.length); i++) {
                var cells = [];
                [a[i], b[i]].forEach(function (r) {
                    var st = 'font-size:12pt;' + (r && r.className === 'b' ? 'font-weight:bold;' : '');
                    cells.push([r ? esc(r.cells[0].textContent) + ' ঃ' : '', st + 'text-align:right;']);
                    cells.push([r ? esc(r.cells[2].textContent) : '', st + 'text-align:left;']);
                });
                html += line(widths, [0.28, 0.18, 0.34, 0.2], cells);
            }
        }

        // স্বাক্ষর
        var signs = Array.from(pg.querySelectorAll('.sign div')).map(function (d) {
            return '_______________<br style="mso-data-placement:same-cell">' + esc(d.textContent);
        });
        if (signs.length) {
            html += '<tr style="height:24pt">' + td('&nbsp;', n) + '</tr>';
            html += line(widths, signs.map(function () { return 1 / signs.length; }),
                signs.map(function (s) { return [s, center + 'font-weight:bold;']; }));
        }
        return html;
    }

    // ছবি ছোট করে base64 বানানো (Word ফাইলের ভেতরে রাখার জন্য)
    function photoData(img) {
        try {
            var c = document.createElement('canvas');
            c.width = 80; c.height = 100;
            var s = Math.max(80 / img.naturalWidth, 100 / img.naturalHeight);
            var w = img.naturalWidth * s, h = img.naturalHeight * s;
            c.getContext('2d').drawImage(img, (80 - w) / 2, (100 - h) / 2, w, h);
            return c.toDataURL('image/jpeg', 0.85).split(',')[1];
        } catch (e) { return null; }
    }

    window.downloadOffice = function (excel) {
        var list = getPages();
        if (!list.length) return;

        var sheet = document.querySelector('table.sheet');
        var widths = Array.from(sheet.querySelectorAll('col')).map(function (c) { return parseFloat(c.style.width); });
        var total = widths.reduce(function (a, b) { return a + b; }, 0);
        var legal = isLegal(list[0]);
        var pageW = legal ? 978 : 812;                      // pt, মার্জিন বাদে
        var size = legal ? '1008pt 612pt' : '841.9pt 595.3pt';

        var cols = '<colgroup>' + widths.map(function (w) {
            var pt = w / total * pageW;
            return '<col width="' + Math.round(pt * 4 / 3) + '" style="width:' + pt.toFixed(1) + 'pt">';
        }).join('') + '</colgroup>';
        var open = '<table style="border-collapse:collapse;table-layout:fixed;width:' + pageW + 'pt;mso-padding-alt:0 0 0 0">' + cols;

        var images = [], body = '', breaks = [], rowCount = 0;
        list.forEach(function (pg, p) {
            var box = document.createElement('table');
            box.innerHTML = '<tbody>' + pageRows(pg, widths, excel, pageW) + '</tbody>';

            var originals = pg.querySelectorAll('img.emp');
            box.querySelectorAll('img').forEach(function (img, i) {
                var data = excel ? null : photoData(originals[i]);
                if (!data) { img.remove(); return; }
                var name = 'file:///C:/nexa/img' + images.length + '.jpg';
                images.push({ name: name, data: data });
                img.setAttribute('src', name);
                img.setAttribute('width', '30');
                img.setAttribute('height', '38');
                img.removeAttribute('class');
            });

            var rows = box.querySelector('tbody').innerHTML;
            if (excel) {
                if (p) breaks.push(rowCount);
                rowCount += box.rows.length;
                body += rows;
            } else {
                if (p) body += '<br clear="all" style="page-break-before:always">';
                body += open + rows + '</table>';
            }
        });
        if (excel) body = open + body + '</table>';

        var xml = '';
        if (excel) {
            xml = '<!--[if gte mso 9]><xml><x:ExcelWorkbook><x:ExcelWorksheets><x:ExcelWorksheet>'
                + '<x:Name>Salary Sheet</x:Name><x:WorksheetOptions><x:FitToPage/><x:Print><x:ValidPrinterInfo/>'
                + '<x:PaperSizeIndex>' + (legal ? 5 : 9) + '</x:PaperSizeIndex><x:FitHeight>0</x:FitHeight></x:Print></x:WorksheetOptions>'
                + (breaks.length ? '<x:PageBreaks><x:RowBreaks>' + breaks.map(function (r) {
                    return '<x:RowBreak><x:Row>' + r + '</x:Row></x:RowBreak>';
                }).join('') + '</x:RowBreaks></x:PageBreaks>' : '')
                + '</x:ExcelWorksheet></x:ExcelWorksheets></x:ExcelWorkbook></xml><![endif]-->';
        }

        var html = '<html xmlns:o="urn:schemas-microsoft-com:office:office" xmlns:x="urn:schemas-microsoft-com:office:excel" xmlns="http://www.w3.org/TR/REC-html40">'
            + '<head><meta charset="utf-8">' + xml
            + '<style>@page S{size:' + size + ';mso-page-orientation:landscape;margin:14pt}'
            + '@page{margin:.2in;mso-page-orientation:landscape}div.S{page:S}'
            + "body,td,th{font-family:'Nirmala UI',Vrinda;mso-bidi-font-family:Vrinda;font-size:7pt;mso-bidi-font-size:7pt}p{margin:0}</style></head>"
            + '<body><div class="S">' + body + '</div></body></html>';

        var content = '\ufeff' + html;
        // ছবি থাকলে Word ফাইল MHTML হিসেবে (ছবি ফাইলের ভেতরেই থাকে)
        if (images.length) {
            var B = '----=_NexaPart';
            content = 'MIME-Version: 1.0' + NL + 'Content-Type: multipart/related; boundary="' + B + '"' + NL + NL
                + '--' + B + NL + 'Content-Location: file:///C:/nexa/report.htm' + NL
                + 'Content-Transfer-Encoding: 8bit' + NL + 'Content-Type: text/html; charset="utf-8"' + NL + NL + html + NL;
            images.forEach(function (im) {
                content += '--' + B + NL + 'Content-Location: ' + im.name + NL
                    + 'Content-Transfer-Encoding: base64' + NL + 'Content-Type: image/jpeg' + NL + NL
                    + im.data.match(/.{1,76}/g).join(NL) + NL;
            });
            content += '--' + B + '--' + NL;
        }

        var a = document.createElement('a');
        a.href = URL.createObjectURL(new Blob([content], { type: excel ? 'application/vnd.ms-excel' : 'application/msword' }));
        a.download = FILE + (excel ? '.xls' : '.doc');
        document.body.appendChild(a);
        a.click();
        a.remove();
        setTimeout(function () { URL.revokeObjectURL(a.href); }, 1000);
    };
})();
    </script>
</body>
</html>
