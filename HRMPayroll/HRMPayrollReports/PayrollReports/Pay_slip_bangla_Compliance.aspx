<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Pay_slip_bangla_Compliance.aspx.cs" Inherits="Nexa_ERP.HRMPayroll.HRMPayrollReports.PayrollReports.Pay_slip_bangla_Compliance" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <title>পে স্লিপ</title>
    <link href="https://fonts.googleapis.com/css2?family=Noto+Sans+Bengali:wght@400;700&display=swap" rel="stylesheet" crossorigin="anonymous" />
    <style>
        @page { size: A4 landscape; margin: 5mm; }
        * { box-sizing: border-box; }
        body { margin: 0; background: #e5e7eb; color: #000; font-family: 'Kalpurush','Nikosh','SolaimanLipi','Noto Sans Bengali','Vrinda',Arial,sans-serif; }
        .toolbar { position: sticky; top: 0; background: #1e293b; color: #fff; padding: 8px 16px; text-align: right; font-size: 13px; z-index: 5; }
        .msg { margin: 20px; padding: 14px; background: #fef2f2; border: 1px solid #fca5a5; color: #991b1b; }
        .pg { width: 287mm; height: 199mm; margin: 10px auto; background: #fff; overflow: hidden; break-after: page; page-break-after: always; }
        .pg:last-child { break-after: auto; page-break-after: auto; }
        .top { height: 10mm; display: flex; justify-content: space-between; align-items: center; font: 10px Arial, sans-serif; }
        .top .pd { flex: 1; margin-left: 10mm; font: 16px 'Kalpurush','Noto Sans Bengali',sans-serif; }
        .row { display: flex; height: 62.5mm; border-bottom: 1px dashed #000; padding: 2.5mm 0; }
        .half { width: 50%; padding-right: 3mm; }
        .half + .half { border-left: 1px dashed #000; padding: 0 0 0 3mm; }
        .slip { border: 1.5px solid #000; height: 100%; display: flex; flex-direction: column; }
        .hd { display: flex; justify-content: space-between; height: 10.5mm; padding: 0 1mm; white-space: nowrap; line-height: 1.2; }
        .co { font-size: 17px; font-weight: bold; }
        .ad, .sec { font-size: 9px; }
        .pay { font-size: 12px; }
        .tt { font-size: 13px; text-align: right; }
        .tt .sec { font-size: 11px; }
        table { width: 100%; border-collapse: collapse; table-layout: fixed; border-top: 1px solid #000; }
        th, td { border: 1px solid #000; padding: 0; text-align: center; vertical-align: middle; overflow: hidden; font-size: 8.5px; line-height: 1.1; }
        th { font-weight: normal; }
        tr > :first-child { border-left: 0; }
        tr > :last-child { border-right: 0; }
        thead tr:first-child { height: 4mm; }
        thead tr:last-child { height: 18mm; }
        tbody tr { height: 15mm; }
        .v { writing-mode: vertical-rl; transform: rotate(180deg); display: inline-block; white-space: nowrap; max-height: 21mm; }
        .stk div { height: 5mm; line-height: 5mm; border-bottom: 1px solid #000; white-space: nowrap; }
        .stk div:last-child { border-bottom: 0; }
        th.stk div { height: 5.5mm; line-height: 5.5mm; }
        .nm { vertical-align: top; text-align: left; padding: 1px 2px; font-size: 9.5px; }
        .sg { flex: 1; display: flex; justify-content: space-between; align-items: flex-end; padding: 0 5mm 0.5mm; font-size: 10px; }
        .sg span.l { border-top: 1px solid #000; width: 22mm; text-align: center; }
        @media print { body { background: #fff; } .toolbar { display: none; } .pg { margin: 0; } }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="toolbar">
            প্রদানের তারিখ: <input type="date" id="pdate" onchange="setPayDate(this.value)" />
            <button type="button" onclick="window.print()">Print</button>
            <button type="button" onclick="downloadPdf(this)">PDF</button>
            <button type="button" onclick="downloadOffice(false)">Word</button>
            <button type="button" onclick="downloadOffice(true)">Excel</button>
        </div>
        <asp:Literal ID="litReport" runat="server" />
    </form>
    <script>
function setPayDate(v) {
    if (v && v < '2000-01-01') return;
    var u = new URL(window.location.href);
    if (v) u.searchParams.set('pdate', v); else u.searchParams.delete('pdate');
    window.location.replace(u.toString());
}
document.getElementById('pdate').value = new URLSearchParams(window.location.search).get('pdate') || '';
</script>
    <script src="https://cdn.jsdelivr.net/npm/html-to-image@1.11.11/dist/html-to-image.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jspdf/2.5.1/jspdf.umd.min.js"></script>
    <script>
        var FILE = 'Compliance_Pay_Slip_' + (new URLSearchParams(location.search).get('from') || '').substring(0, 7);

        function pages() {
            var p = document.querySelectorAll('.pg');
            if (!p.length) alert('কোনো পে স্লিপ নেই।');
            return p;
        }

        // স্ক্রিনে যেমন দেখা যায় ঠিক তেমন PDF
        async function downloadPdf(btn) {
            var list = pages();
            if (!list.length) return;
            btn.disabled = true;
            try {
                var pdf = new jspdf.jsPDF({ orientation: 'landscape', unit: 'mm', format: 'a4' });
                for (var i = 0; i < list.length; i++) {
                    btn.textContent = 'PDF ' + (i + 1) + '/' + list.length;
                    var img = await htmlToImage.toJpeg(list[i], { quality: 0.92, pixelRatio: 2, backgroundColor: '#fff', style: { margin: '0' } });
                    if (i) pdf.addPage();
                    pdf.addImage(img, 'JPEG', 5, 5, 287, 199);
                }
                pdf.save(FILE + '.pdf');
            } catch (ex) {
                alert('PDF তৈরি হয়নি। Print থেকে Save as PDF ব্যবহার করুন।');
            }
            btn.disabled = false;
            btn.textContent = 'PDF';
        }

        // একটি স্লিপকে Word/Excel উপযোগী টেবিলে রূপান্তর
        function slipHtml(slip, excel) {
            var t = slip.querySelector('table').cloneNode(true);
            var w = Array.from(t.querySelectorAll('col')).map(function (c) { return parseFloat(c.style.width); });
            var vertical = excel ? 'mso-rotate:90;' : 'layout-flow:vertical;mso-layout-flow-alt:bottom-to-top;';
            var base = 'border:.5pt solid #000;text-align:center;vertical-align:middle;padding:0;font-weight:normal;';

            t.querySelectorAll('th,td').forEach(function (c) {
                var v = c.querySelector('.v'), st = base;
                if (v) { st += vertical; c.textContent = v.textContent; }
                else if (c.classList.contains('stk'))
                    c.innerHTML = Array.from(c.children).map(function (d) { return d.innerHTML; }).join('<br style="mso-data-placement:same-cell">');
                if (excel) st += "mso-number-format:'\\@';";
                c.setAttribute('style', st);
            });
            t.querySelectorAll('tbody td').forEach(function (c, i) {
                c.style.width = (w[i] * (excel ? 9 : 3.9)).toFixed(1) + 'pt';
                c.style.height = '48pt';
            });
            var h = t.querySelectorAll('thead tr');
            h[0].style.height = '14pt';
            h[1].style.height = '56pt';

            function text(s) { var e = slip.querySelector(s); return e ? e.innerHTML : ''; }
            function line(html, align) {
                return '<tr><td colspan="' + w.length + '" style="text-align:' + align + '">' + html + '</td></tr>';
            }
            var sign = Array.from(slip.querySelectorAll('.sg span')).map(function (s) { return s.textContent; }).join(' &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; ');

            var head = line('<b>' + text('.co') + '</b> &nbsp; ' + text('.pay') + ' &nbsp; ' + slip.querySelector('.tt').firstChild.textContent, 'center')
                     + line(text('.ad') + ' &nbsp; ' + text('.tt .sec'), 'center');

            return '<table style="border-collapse:collapse;width:100%">' + head
                 + t.querySelector('thead').innerHTML + t.querySelector('tbody').innerHTML
                 + line('<br><br>' + sign, 'center') + '</table>';
        }

        function downloadOffice(excel) {
            var list = pages();
            if (!list.length) return;
            var body = '';
            list.forEach(function (pg, p) {
                if (p && !excel) body += '<br clear="all" style="page-break-before:always">';
                body += '<p>' + pg.querySelector('.pd').textContent + '</p>';
                pg.querySelectorAll('.row').forEach(function (row) {
                    var s = row.querySelectorAll('.slip');
                    if (excel) body += slipHtml(s[0], true) + '<br>' + slipHtml(s[1], true) + '<br>';
                    else body += '<table style="width:100%;border-collapse:collapse"><tr><td style="width:50%;padding-right:6pt">' + slipHtml(s[0], false)
                               + '</td><td style="width:50%;padding-left:6pt;border-left:1pt dashed #000">' + slipHtml(s[1], false) + '</td></tr></table><p>&nbsp;</p>';
                });
            });
            var html = '<html xmlns:o="urn:schemas-microsoft-com:office:office" xmlns:x="urn:schemas-microsoft-com:office:excel" xmlns="http://www.w3.org/TR/REC-html40">'
                     + '<head><meta charset="utf-8"><style>@page S{size:841.9pt 595.3pt;mso-page-orientation:landscape;margin:14pt}div.S{page:S}'
                     + "body,td,th{font-family:'Nirmala UI',Vrinda;mso-bidi-font-family:Vrinda;font-size:6.5pt;mso-bidi-font-size:6.5pt}p{margin:0}</style></head>"
                     + '<body><div class="S">' + body + '</div></body></html>';
            var a = document.createElement('a');
            a.href = URL.createObjectURL(new Blob(['\ufeff', html], { type: excel ? 'application/vnd.ms-excel' : 'application/msword' }));
            a.download = FILE + (excel ? '.xls' : '.doc');
            a.click();
            setTimeout(function () { URL.revokeObjectURL(a.href); }, 1000);
        }
    </script>
</body>
</html>
