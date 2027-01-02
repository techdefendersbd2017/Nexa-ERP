<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SectionWise_Salary_Summary.aspx.cs" Inherits="Nexa_ERP.HRMPayroll.HRMPayrollReports.PayrollReports.SectionWise_Salary_Summary" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <title>সেকশন ভিত্তিক বেতন সারসংক্ষেপ</title>
    <link href="https://fonts.googleapis.com/css2?family=Noto+Sans+Bengali:wght@400;700&display=swap" rel="stylesheet" />
    <style>
        @page { size: A4 landscape; margin: 7mm; }
        * { box-sizing: border-box; }
        body { margin: 0; background: #e5e7eb; color: #000; font-family: 'Kalpurush','Nikosh','SolaimanLipi','Noto Sans Bengali','Vrinda',Arial,sans-serif; }
        .toolbar { position: sticky; top: 0; background: #1e293b; color: #fff; padding: 8px 16px; text-align: right; }
        .msg { margin: 20px; padding: 14px; background: #fef2f2; border: 1px solid #fca5a5; color: #991b1b; }
        .sheet { width: 283mm; margin: 10px auto; background: #fff; }
        .hd { text-align: center; line-height: 1.35; margin-bottom: 2mm; }
        .co { font-size: 20px; font-weight: bold; }
        .ad { font-size: 11px; }
        .tt { font-size: 14px; font-weight: bold; }
        table { width: 100%; border-collapse: collapse; }
        th, td { border: 1px solid #000; padding: 2px; font-size: 10px; text-align: right; }
        th { text-align: center; }
        td.sl { text-align: center; }
        td.nm { text-align: left; }
        thead { display: table-header-group; }
        tr { break-inside: avoid; page-break-inside: avoid; }
        tr.total td { font-weight: bold; background: #f3f4f6; }
        .sg { display: flex; justify-content: space-between; margin-top: 18mm; font-size: 11px; break-inside: avoid; }
        .sg span { border-top: 1px solid #000; width: 38mm; text-align: center; }
        @media print {
            body { background: #fff; -webkit-print-color-adjust: exact; print-color-adjust: exact; }
            .toolbar { display: none; }
            .sheet { width: 100%; margin: 0; }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="toolbar">
            <button type="button" onclick="window.print()">Print / PDF</button>
            <button type="button" onclick="downloadOffice(false)">Word</button>
            <button type="button" onclick="downloadOffice(true)">Excel</button>
        </div>
        <asp:Literal ID="litReport" runat="server" />
    </form>
    <script>
function downloadOffice(excel) {
    var sheet = document.querySelector('.sheet');
    if (!sheet) { alert('কোনো তথ্য নেই।'); return; }

    var head = sheet.querySelector('.hd').innerHTML;
    var table = sheet.querySelector('table').cloneNode(true);

    // Excel-এ যোগ-বিয়োগ করার জন্য সংখ্যা ইংরেজি ডিজিটে
    if (excel) {
        table.querySelectorAll('td').forEach(function (c) {
            c.textContent = c.textContent.replace(/[০-৯]/g, function (d) { return d.charCodeAt(0) - 0x09E6; });
            if (c.classList.contains('time')) c.setAttribute('style', "mso-number-format:'\\@'");
        });
    }

    var html = '<html xmlns:o="urn:schemas-microsoft-com:office:office" xmlns:x="urn:schemas-microsoft-com:office:excel" xmlns="http://www.w3.org/TR/REC-html40">'
        + '<head><meta charset="utf-8"><style>@page S{size:841.9pt 595.3pt;mso-page-orientation:landscape;margin:18pt}div.S{page:S}'
        + "body,td,th{font-family:'Nirmala UI',Vrinda;font-size:7pt;mso-bidi-font-size:7pt}"
        + 'table{border-collapse:collapse;width:100%}th,td{border:.5pt solid #000;padding:1pt}</style></head>'
        + '<body><div class="S"><div style="text-align:center">' + head + '</div>' + table.outerHTML + '</div></body></html>';

    var a = document.createElement('a');
    a.href = URL.createObjectURL(new Blob(['\ufeff', html], { type: excel ? 'application/vnd.ms-excel' : 'application/msword' }));
    a.download = 'Section_Wise_Salary_Summary_' + (new URLSearchParams(location.search).get('from') || '').substring(0, 7) + (excel ? '.xls' : '.doc');
    a.click();
    setTimeout(function () { URL.revokeObjectURL(a.href); }, 1000);
}
</script>
</body>
</html>
