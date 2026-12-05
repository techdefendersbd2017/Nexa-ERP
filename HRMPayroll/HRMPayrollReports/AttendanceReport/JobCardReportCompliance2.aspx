<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="JobCardReportCompliance2.aspx.cs" Inherits="Nexa_ERP.HRMPayroll.HRMPayrollReports.AttendanceReport.JobCardReportCompliance2" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Employee Job Card</title>
    <style>
        :root { --ink:#000; --line:#555; }
        * { box-sizing:border-box; }
        html,body { margin:0; padding:0; background:#e5e7eb; }
        body { font-family:Arial,'Segoe UI','Noto Sans Bengali',sans-serif; color:var(--ink); font-size:11.5px; line-height:1.35; }

        .bar { position:sticky; top:0; z-index:10; display:flex; gap:10px; align-items:center; justify-content:space-between;
               padding:10px 20px; background:#fff; border-bottom:1px solid #d1d5db; }
        .bar b { font-size:14px; }
        .bar span { font-size:12px; color:#64748b; }
        .bar button { height:32px; padding:0 16px; border:0; border-radius:8px; background:#2563eb; color:#fff; font-size:13px; cursor:pointer; }
        .bar button:hover { background:#1d4ed8; }
        .msg { max-width:760px; margin:40px auto; padding:18px 22px; background:#fff; border:1px solid #fca5a5; border-radius:10px;
               font-size:14px; color:#7f1d1d; }

        /* ---- A4 page (প্রতিটি কর্মী আলাদা পাতায়) ---- */
        .page { width:210mm; min-height:297mm; margin:16px auto; padding:10mm 10mm 12mm; background:#fff; box-shadow:0 2px 10px rgba(0,0,0,.18); page-break-after:always; }
        .page:last-child { page-break-after:auto; }

        .co { text-align:center; font-size:22px; font-weight:700; color:#008000; line-height:1.2; }
        .ttl { text-align:center; font-size:13px; font-weight:700; padding-bottom:2px; border-bottom:1px solid #000; }

        table.info { width:100%; border-collapse:collapse; font-size:11px; font-weight:700; margin:4px 0 6px; }
        table.info td { padding:2px 2px; vertical-align:top; }
        table.info td.l { width:105px; }
        table.info td.l2 { width:130px; }
        table.info td.s { width:10px; }
        table.info td:nth-child(3) { width:240px; }

        table.rp { width:100%; border-collapse:collapse; font-size:11px; }
        table.rp th, table.rp td { border:1px solid #000; padding:0 4px; height:6.9mm; vertical-align:middle; }
        table.rp th { height:8mm; background:#c0c0c0; font-weight:700; text-align:center; }
        table.rp thead { display:table-header-group; }
        table.rp tr { page-break-inside:avoid; }
        table.rp td.c { text-align:center; }
        table.rp td.st { text-align:center; font-weight:700; }
        table.rp tr.wo td { background:#c0c0c0; }
        table.rp tr.pre td.st { color:#008000; }
        table.rp tr.late td.st { color:#cccc00; }
        table.rp tr.abs td.st { color:#d00000; }

        table.sm { width:100%; border-collapse:separate; border-spacing:0; border:1px solid #000; margin-top:2px; font-size:10px; font-weight:700; page-break-inside:avoid; }
        table.sm td { padding:1px 1px; white-space:nowrap; }
        table.sm td.s { width:6px; }
        table.sm td.v { padding-right:6px; }

        @media print {
            @page { size:A4; margin:8mm; }
            html,body { background:#fff; }
            body { -webkit-print-color-adjust:exact; print-color-adjust:exact; }
            .no-print { display:none !important; }
            .page { margin:0; box-shadow:none; width:auto; min-height:0; padding:0; }
        }
    </style>
</head>
<body>
<form id="form1" runat="server">
    <div class="bar no-print">
        <div><b><asp:Literal ID="litTitle" runat="server" Text="Employee Job Card" /></b>
             <span>&nbsp;·&nbsp;<asp:Literal ID="litCount" runat="server" /></span></div>
        <button type="button" onclick="window.print()">Print</button>
    </div>
    <asp:Literal ID="litReport" runat="server" />
</form>
</body>
</html>
