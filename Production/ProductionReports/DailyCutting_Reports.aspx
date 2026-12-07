<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DailyCutting_Reports.aspx.cs" Inherits="Nexa_ERP.Production.ProductionReports.DailyCutting_Reports" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Daily Cutting Report</title>
    <style>
        body { font-family: Segoe UI, Arial, sans-serif; font-size: 13px; background: #f4f6f9; margin: 0; color: #000; }
        .a4 { background: #fff; width: 210mm; min-height: 297mm; margin: 10px auto; padding: 10mm; box-sizing: border-box; box-shadow: 0 0 6px rgba(0,0,0,.25); font-size: 12px; }
        .a4 .co { text-align: center; font-size: 18px; font-weight: 700; margin: 0; }
        .a4 .addr { text-align: center; margin: 2px 0 2px; }
        .a4 .ttl { text-align: center; margin: 0 0 8px; font-size: 12px; }
        .a4 .err { color: #cf222e; font-weight: 600; text-align: center; margin: 10px 0; }
        .a4tbl { width: 100%; border-collapse: collapse; }
        .a4tbl th, .a4tbl td { border: 1px solid #000; padding: 3px 5px; height: 20px; }
        .a4tbl th { text-align: center; font-weight: 600; }
        .a4tbl td.c { text-align: center; }
        .a4tbl td.n { text-align: right; }
        .a4tbl tr.grp td { text-align: center; }
        .a4tbl tr.gt td { font-weight: 700; }
        .a4tbl tr { page-break-inside: avoid; }
        .a4tbl thead { display: table-header-group; }
        .diag { margin-top: 14px; padding: 8px; border: 1px dashed #999; background: #fffbe6; font-size: 11px; text-align: left; word-break: break-word; }

        @media print {
            @page { size: A4 portrait; margin: 10mm; }
            body { background: #fff; }
            .a4 { width: auto; min-height: 0; margin: 0; padding: 0; box-shadow: none; }
            .diag { display: none !important; }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="a4">
            <asp:Literal ID="litA4" runat="server" />
        </div>
    </form>
    <asp:Literal ID="litScript" runat="server" />
</body>
</html>
