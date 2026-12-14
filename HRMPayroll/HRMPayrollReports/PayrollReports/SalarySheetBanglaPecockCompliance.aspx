<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SalarySheetBanglaPecockCompliance.aspx.cs" Inherits="Nexa_ERP.HRMPayroll.HRMPayrollReports.PayrollReports.SalarySheetBanglaPecockCompliance" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <title>মাসিক বেতন পত্র (কমপ্লায়েন্স)</title>
    <link href="https://fonts.googleapis.com/css2?family=Noto+Sans+Bengali:wght@400;700&display=swap" rel="stylesheet" />
    <style>
        @page { size: A4 landscape; margin: 5mm; }
        * { box-sizing: border-box; }
        body { font-family: 'Kalpurush', 'Nikosh', 'SolaimanLipi', 'Noto Sans Bengali', 'Vrinda', Arial, sans-serif; margin: 0; background: #e5e7eb; color: #000; }

        .toolbar { position: sticky; top: 0; background: #1e293b; padding: 8px 16px; text-align: right; z-index: 10; }
        .toolbar button { padding: 6px 16px; font-size: 13px; cursor: pointer; border: 0; border-radius: 4px; background: #2563eb; color: #fff; }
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
</body>
</html>
