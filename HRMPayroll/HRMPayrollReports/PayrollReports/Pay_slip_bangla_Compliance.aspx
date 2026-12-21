<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Pay_slip_bangla_Compliance.aspx.cs" Inherits="Nexa_ERP.HRMPayroll.HRMPayrollReports.PayrollReports.Pay_slip_bangla_Compliance" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <title>পে স্লিপ</title>
    <link href="https://fonts.googleapis.com/css2?family=Noto+Sans+Bengali:wght@400;700&display=swap" rel="stylesheet" />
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
            <asp:Button ID="btnPDF" runat="server" Text="PDF" CommandArgument="pdf" OnClick="Export_Click" />
            <asp:Button ID="btnWord" runat="server" Text="Word" CommandArgument="doc" OnClick="Export_Click" />
            <asp:Button ID="btnExcel" runat="server" Text="Excel" CommandArgument="xls" OnClick="Export_Click" />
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
</body>
</html>
