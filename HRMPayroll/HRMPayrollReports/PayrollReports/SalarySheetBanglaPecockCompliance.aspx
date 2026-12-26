<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SalarySheetBanglaPecockCompliance.aspx.cs" Inherits="Nexa_ERP.HRMPayroll.HRMPayrollReports.PayrollReports.SalarySheetBanglaPecockCompliance" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <title>মাসিক বেতন পত্র (কমপ্লায়েন্স)</title>
    <link href="https://fonts.googleapis.com/css2?family=Noto+Sans+Bengali:wght@400;700&display=swap" rel="stylesheet" crossorigin="anonymous" />
    <style>
        @page { size: A4 landscape; margin: 5mm; }
        * { box-sizing: border-box; }
        body { font-family: 'Kalpurush', 'Nikosh', 'SolaimanLipi', 'Noto Sans Bengali', 'Vrinda', Arial, sans-serif; margin: 0; background: #e5e7eb; color: #000; }

        .toolbar { position: sticky; top: 0; background: #1e293b; padding: 8px 16px; text-align: right; z-index: 10; }
        .toolbar button { padding: 6px 16px; font-size: 13px; cursor: pointer; border: 0; border-radius: 4px; background: #2563eb; color: #fff; margin-left: 6px; }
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

        tr.dr { height: 54px; }
        tr.dr td { font-size: 9.5px; text-align: center; vertical-align: middle; }
        tr.dr td.l { text-align: left; vertical-align: top; padding: 2px; }
        td.b { font-weight: bold; }
        td.stk { padding: 0; }
        td.stk .s { height: 17px; line-height: 17px; border-bottom: 1px solid #000; text-align: center; font-size: 9.5px; white-space: nowrap; }
        td.stk .s:last-child { border-bottom: 0; }
        .rv { writing-mode: vertical-rl; transform: rotate(180deg); display: inline-block; line-height: 1; white-space: nowrap; }

        tr.tr td { height: 44px; font-size: 9.5px; font-weight: bold; text-align: center; vertical-align: middle; }
        tr.tr td.tl { font-size: 17px; }

        /* ---- স্বাক্ষর ---- */
        .sign { position: absolute; left: 0; right: 0; bottom: 6mm; display: flex; justify-content: space-between; padding: 0 4px; font: bold 12px Arial, sans-serif; }
        .sign div { width: 112px; border-top: 1px solid #000; text-align: center; padding-top: 3px; line-height: 1.15; }

        /* ---- সারসংক্ষেপ পৃষ্ঠা ---- */
        .pnr { position: absolute; right: 14mm; top: 5mm; font: bold 11px Arial, sans-serif; }
        .sh { position: absolute; left: 13mm; right: 19mm; top: 12mm; height: 13.5mm; text-align: center; border-bottom: 2px solid #000; display: flex; flex-direction: column; justify-content: flex-end; }
        .sh .co { font-size: 28px; font-weight: bold; line-height: 1.15; }
        .sh .ad { font-size: 14px; line-height: 1.2; }
        .sr { position: absolute; left: 13mm; right: 19mm; top: 35.5mm; display: flex; justify-content: space-between; align-items: flex-start; }
        .sr .sec { font-size: 29px; line-height: 1.3; }
        .sr .pdt { font-size: 20.5px; margin-top: 2px; }
        .sr .tt { font-size: 31px; font-weight: bold; line-height: 1.5; }
        .paybox { position: absolute; left: 102.5mm; top: 51mm; width: 76mm; height: 10mm; line-height: 9mm; border-top: 2px solid #000; border-bottom: 1px solid #000; text-align: center; font-size: 31px; font-weight: bold; white-space: nowrap; }
        .sumwrap table { position: absolute; top: 66mm; border-collapse: collapse; }
        .sumwrap table:first-child { left: 18mm; }
        .sumwrap table:last-child { left: 137mm; }
        .sumwrap td { font-size: 23.5px; height: 7.2mm; padding: 0; line-height: 1.1; white-space: nowrap; }
        .sumwrap td.lb { width: 64mm; text-align: right; padding-right: 4px; }
        .sumwrap td.cl { text-align: center; }
        .sumwrap td.vl { text-align: left; padding-left: 2px; }
        .sumwrap table:last-child td.vl { padding-left: 6px; }
        .sumwrap tr.b td { font-weight: bold; }

        /* সারসংক্ষেপ পৃষ্ঠার স্বাক্ষর (PDF এর অবস্থান অনুযায়ী) */
        .pg.sum .sign { top: 161mm; bottom: auto; height: 14mm; display: block; padding: 0; font-size: 13px; }
        .pg.sum .sign div { position: absolute; top: 0; width: 29mm; border-top-width: 2px; }
        .pg.sum .sign div:nth-child(1) { left: 4mm; }
        .pg.sum .sign div:nth-child(2) { left: 68.5mm; width: 32mm; }
        .pg.sum .sign div:nth-child(3) { left: 142mm; }
        .pg.sum .sign div:nth-child(4) { left: 198mm; }
        .pg.sum .sign div:nth-child(5) { left: 254mm; }

        @media print {
            body { background: #fff; }
            .toolbar { display: none; }
            .pg { margin: 0; }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="toolbar">
            <label style="color:#fff;font-size:13px;margin-right:10px;">প্রদানের তারিখ:
                <input type="date" id="pdate" onchange="setPayDate(this.value)" />
            </label>
            <button type="button" onclick="window.print()">Print</button>
            <button type="button" onclick="downloadPdf(this)">PDF</button>
            <button type="button" onclick="downloadOffice(false)">Word</button>
            <button type="button" onclick="downloadOffice(true)">Excel</button>
        </div>
        <asp:Literal ID="litReport" runat="server" />
    </form>
    <script>
function setPayDate(v) {
    // হাতে সাল টাইপ করার সময় অসম্পূর্ণ সালে (যেমন 0002) যেন রিলোড না হয়
    if (v && v < '2000-01-01') return;

    var u = new URL(window.location.href);
    if (v) u.searchParams.set('pdate', v);
    else u.searchParams.delete('pdate');
    window.location.replace(u.toString());
}

document.getElementById('pdate').value =
    new URLSearchParams(window.location.search).get('pdate') || '';
</script>
    <script src="https://cdn.jsdelivr.net/npm/html-to-image@1.11.11/dist/html-to-image.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jspdf/2.5.1/jspdf.umd.min.js"></script>
    <script>
/* SalarySheetBangla: PDF / Word / Excel ডাউনলোড */
(function () {
    var FILE = 'Salary_Sheet_Compliance_' + (new URLSearchParams(location.search).get('from') || '').substring(0, 7);
    var NL = '\r\n';

    function getPages() {
        var p = Array.from(document.querySelectorAll('.pg'));
        if (!p.length) alert('কোনো বেতন পত্র নেই।');
        return p;
    }
    /* ===================== PDF: স্ক্রিনে যেমন, ঠিক তেমন ===================== */
    window.downloadPdf = async function (btn) {
        var list = getPages();
        if (!list.length) return;
        btn.disabled = true;
        try {
            var w = 287, h = 199, format = 'a4';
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
        return e ? keepBr(e) : '';
    }
    function keepBr(e) {
        return e.innerHTML.replace(/<br\s*\/?>/gi, '<br style="mso-data-placement:same-cell">');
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
                [txt(pg, '.sr .sec') + '<br style="mso-data-placement:same-cell">' + txt(pg, '.sr .pdt'), 'font-size:13pt;'],
                ['<b>' + txt(pg, '.sr .tt') + '</b>', 'text-align:right;font-size:16pt;']]);
            html += '<tr>' + td('<b>' + txt(pg, '.paybox') + '</b>', n, center + 'font-size:15pt;') + '</tr>';

            var tables = pg.querySelectorAll('.sumwrap table');
            var a = tables[0].rows, b = tables[1].rows;
            for (var i = 0; i < Math.max(a.length, b.length); i++) {
                var cells = [];
                [a[i], b[i]].forEach(function (r) {
                    var st = 'font-size:12pt;' + (r && r.className === 'b' ? 'font-weight:bold;' : '');
                    cells.push([r ? esc(r.cells[0].textContent) + ' :' : '', st + 'text-align:right;']);
                    cells.push([r ? esc(r.cells[2].textContent) : '', st + 'text-align:left;']);
                });
                html += line(widths, [0.28, 0.18, 0.34, 0.2], cells);
            }
        }

        // স্বাক্ষর
        var signs = Array.from(pg.querySelectorAll('.sign div')).map(function (d) {
            return '_______________<br style="mso-data-placement:same-cell">' + keepBr(d);
        });
        if (signs.length) {
            html += '<tr style="height:24pt">' + td('&nbsp;', n) + '</tr>';
            html += line(widths, signs.map(function () { return 1 / signs.length; }),
                signs.map(function (s) { return [s, center + 'font-weight:bold;']; }));
        }
        return html;
    }

    window.downloadOffice = function (excel) {
        var list = getPages();
        if (!list.length) return;

        var sheet = document.querySelector('table.sheet');
        var widths = Array.from(sheet.querySelectorAll('col')).map(function (c) { return parseFloat(c.style.width); });
        var total = widths.reduce(function (a, b) { return a + b; }, 0);
        var pageW = 812;                                    // pt, মার্জিন বাদে
        var size = '841.9pt 595.3pt';

        var cols = '<colgroup>' + widths.map(function (w) {
            var pt = w / total * pageW;
            return '<col width="' + Math.round(pt * 4 / 3) + '" style="width:' + pt.toFixed(1) + 'pt">';
        }).join('') + '</colgroup>';
        var open = '<table style="border-collapse:collapse;table-layout:fixed;width:' + pageW + 'pt;mso-padding-alt:0 0 0 0">' + cols;

        var body = '', breaks = [], rowCount = 0;
        list.forEach(function (pg, p) {
            var box = document.createElement('table');
            box.innerHTML = '<tbody>' + pageRows(pg, widths, excel, pageW) + '</tbody>';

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
                + '<x:PaperSizeIndex>' + 9 + '</x:PaperSizeIndex><x:FitHeight>0</x:FitHeight></x:Print></x:WorksheetOptions>'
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
