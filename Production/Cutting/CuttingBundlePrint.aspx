<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CuttingBundlePrint.aspx.cs" Inherits="Nexa_ERP.Production.Cutting.CuttingBundlePrint" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>Bundle Print</title>
    <style>
        * { box-sizing: border-box; margin: 0; padding: 0; font-family: "Segoe UI", Tahoma, Arial, sans-serif; }
        body { background: #888; color: #111; }
        .toolbar { position: sticky; top: 0; z-index: 10; background: #f1f3f7; padding: 8px 14px; display: flex; gap: 8px; align-items: center; border-bottom: 1px solid #bbb; }
        .toolbar b { flex: 1; font-size: 14px; }
        .toolbar button { padding: 5px 14px; border: 1px solid #889; background: #fff; cursor: pointer; border-radius: 3px; font-size: 13px; }
        .toolbar button.pri { background: #2f6fed; color: #fff; border-color: #2457c0; }
        .stage { padding: 10px; }
        .sheet { background: #fff; margin: 0 auto 12px; padding: 8mm; }

        /* ===== Bundle Chart ===== */
        .chart { width: 297mm; }
        .chart .ttl { text-align: center; font-size: 16px; font-weight: 700; }
        .chart .co { text-align: center; font-size: 13px; margin-bottom: 4px; }
        .chart .info { display: grid; grid-template-columns: repeat(4, 1fr); gap: 2px 14px; margin: 6px 0; font-size: 11px; }
        .chart table { border-collapse: collapse; width: 100%; font-size: 10px; }
        .chart th, .chart td { border: 1px solid #333; padding: 2px 4px; font-size: 10px; text-align: center; }
        .chart th { background: #eee; }
        .chart .cell { white-space: nowrap; }
        .chart .sign { display: flex; justify-content: space-between; margin-top: 40px; font-size: 11px; }
        .chart .foot { display: flex; justify-content: space-between; margin-top: 10px; font-size: 9px; color: #444; }

        /* ===== Bundle Card ===== */
        .cards { width: 210mm; min-height: 297mm; display: grid; grid-template-columns: repeat(3, 1fr); grid-auto-rows: 55mm; gap: 2mm; align-content: start; }
        .card { border: 1px solid #000; padding: 3px 5px; font-size: 10px; line-height: 1.25; position: relative; }
        .card div { font-size: 10px; display: flex; }
        .card .k { width: 62px; flex: none; }
        .card .big { font-size: 15px; font-weight: 700; }
        .card .bn { position: absolute; right: 5px; bottom: 3px; font-weight: 700; font-size: 12px; }
        .card .rl { position: absolute; left: 5px; bottom: 3px; font-size: 11px; }
        .err { background: #fff; margin: 20px auto; padding: 20px; max-width: 600px; color: #b00020; }

        @media print {
            body { background: #fff; }
            .toolbar { display: none !important; }
            .stage { padding: 0; }
            .sheet { margin: 0; page-break-after: always; }
            .sheet:last-child { page-break-after: auto; }
        }
    </style>
    <asp:Literal ID="litPageStyle" runat="server"></asp:Literal>
</head>
<body>
    <form id="form1" runat="server">
        <div class="toolbar">
            <b><asp:Literal ID="litTitle" runat="server"></asp:Literal></b>
            <button type="button" class="pri" onclick="window.print()">&#128424; Print</button>
            <button type="button" onclick="window.close()">&#10005; Close</button>
        </div>
        <div class="stage">
            <asp:Literal ID="litHtml" runat="server"></asp:Literal>
        </div>
    </form>
</body>
</html>
