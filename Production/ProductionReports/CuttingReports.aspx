<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CuttingReports.aspx.cs" Inherits="Nexa_ERP.Production.Cutting.Reports.CuttingReports" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Cutting Reports</title>
    <!-- HRMReports পেজের মতোই একই CDN গুলো -->
    <script src="https://cdn.tailwindcss.com"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css">
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700&family=Noto+Sans+Bengali:wght@400;500;600&display=swap" rel="stylesheet">
    <style>
        body { font-family: 'Inter', 'Noto Sans Bengali', sans-serif; }
        ::-webkit-scrollbar{width:6px;height:6px}
        ::-webkit-scrollbar-track{background:#f1f5f9}
        ::-webkit-scrollbar-thumb{background:#cbd5e1;border-radius:3px}
        ::-webkit-scrollbar-thumb:hover{background:#94a3b8}

        /* ---- Filter fields (HRMReports এর .fld এর মতো) ---- */
        .fld{display:block;width:100%;height:34px;padding:0 10px;border:1px solid #d9dce5;border-radius:6px;
             background:#f6f7fb;font-size:13px;color:#1e293b;transition:border-color .15s, box-shadow .15s, background .15s}
        .fld:hover{border-color:#b6bccb}
        .fld:focus{outline:none;border-color:#2563eb;box-shadow:0 0 0 3px rgba(37,99,235,.15);background:#fff}
        select.fld{cursor:pointer;padding:0 6px}
        select.fld:disabled{cursor:not-allowed;opacity:.6}
        input.fld::placeholder{color:#a0a7b5}
        .lbl{display:block;font-size:12.5px;font-weight:500;color:#475569;margin-bottom:5px}

        /* ---- Result table ---- */
        #reportTable thead th{position:sticky;top:0;z-index:5;background:#f8fafc;box-shadow:inset 0 -1px 0 #e2e8f0}
        #reportTable tbody tr:hover{background:#f8fafc}
        #reportTable td.num, #reportTable th.num{text-align:right;font-variant-numeric:tabular-nums}
        #reportTable tfoot td{background:#f1f5f9;font-weight:600;border-top:2px solid #cbd5e1}

        .print-only{display:none}
        @media print {
            .no-print{display:none !important}
            .print-only{display:block !important}
            body, form, .scroll-area{height:auto !important;overflow:visible !important;background:#fff !important}
            #reportTable thead th{position:static}
            .print-card{border:0 !important;box-shadow:none !important}
        }
    </style>
</head>
<body class="bg-slate-100 text-slate-800 antialiased min-h-screen">
<form id="form1" runat="server" autocomplete="off" class="max-w-6xl mx-auto px-6 py-6">

    <div class="flex items-center gap-3 mb-4">
        <div class="w-10 h-10 rounded-lg bg-blue-600 text-white flex items-center justify-center"><i class="fa-solid fa-scissors"></i></div>
        <div>
            <h1 class="text-lg font-bold text-slate-800 leading-tight">Cutting Reports</h1>
            <p class="text-xs text-slate-500">Production &rsaquo; Cutting. রিপোর্ট বাছুন, ফিল্টার দিন, তারপর View report চাপুন। রিপোর্ট নতুন ট্যাবে খুলবে।</p>
        </div>
    </div>

    <section class="bg-white border border-slate-200 rounded-xl shadow-sm p-5">
        <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-x-4 gap-y-4">
            <div class="lg:col-span-2">
                <label class="lbl" for="ddRType">Report</label>
                <asp:DropDownList ID="ddRType" runat="server" ClientIDMode="Static" CssClass="fld" />
            </div>
            <div>
                <label class="lbl" for="ddBranch">Branch</label>
                <asp:DropDownList ID="ddBranch" runat="server" ClientIDMode="Static" CssClass="fld" />
            </div>
            <div>
                <label class="lbl" for="txtFromDate">From date</label>
                <asp:TextBox ID="txtFromDate" runat="server" ClientIDMode="Static" TextMode="Date" CssClass="fld" />
            </div>
            <div>
                <label class="lbl" for="txtTillDate">Till date</label>
                <asp:TextBox ID="txtTillDate" runat="server" ClientIDMode="Static" TextMode="Date" CssClass="fld" />
            </div>

            <div>
                <label class="lbl" for="ddBuyer">Buyer</label>
                <asp:DropDownList ID="ddBuyer" runat="server" ClientIDMode="Static" CssClass="fld" AutoPostBack="true" OnSelectedIndexChanged="ddBuyer_SelectedIndexChanged" />
            </div>
            <div>
                <label class="lbl" for="ddStyle">Style</label>
                <asp:DropDownList ID="ddStyle" runat="server" ClientIDMode="Static" CssClass="fld" AutoPostBack="true" OnSelectedIndexChanged="ddStyle_SelectedIndexChanged" />
            </div>
            <div>
                <label class="lbl" for="ddPo">PO</label>
                <asp:DropDownList ID="ddPo" runat="server" ClientIDMode="Static" CssClass="fld" AutoPostBack="true" OnSelectedIndexChanged="ddPo_SelectedIndexChanged" />
            </div>
            <div>
                <label class="lbl" for="ddColor">Color <span class="text-slate-400 font-normal">(PO বাছলে আসবে)</span></label>
                <asp:DropDownList ID="ddColor" runat="server" ClientIDMode="Static" CssClass="fld" />
            </div>
            <div>
                <label class="lbl" for="ddFloor">Floor</label>
                <asp:DropDownList ID="ddFloor" runat="server" ClientIDMode="Static" CssClass="fld" />
            </div>
        </div>

        <div class="flex justify-end items-center gap-2 mt-5 pt-4 border-t border-slate-100">
            <asp:LinkButton ID="btnClear" runat="server" ClientIDMode="Static" OnClick="btnClear_Click"
                CssClass="h-9 px-4 rounded-lg border border-slate-300 bg-white hover:bg-slate-50 text-slate-700 text-sm font-medium flex items-center gap-2 transition">
                <i class="fa-solid fa-eraser text-xs"></i><span>Clear</span>
            </asp:LinkButton>
            <asp:LinkButton ID="btnShow" runat="server" ClientIDMode="Static" OnClick="btnShow_Click" OnClientClick="return onViewClick();"
                CssClass="h-9 px-6 rounded-lg bg-blue-600 hover:bg-blue-700 text-white text-sm font-medium flex items-center gap-2 shadow-sm transition">
                <i class="fa-regular fa-eye text-xs"></i><span>View report</span>
            </asp:LinkButton>
        </div>
    </section>

    <div id="toastContainer" class="fixed bottom-5 right-5 z-50 flex flex-col space-y-2 pointer-events-none"></div>
</form>

<script>
// @ts-nocheck
const esc = s => String(s).replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));

// View report: রিপোর্ট নতুন ট্যাবে খুলবে (ফর্ম সাবমিট নতুন ট্যাবে যায়, এই ট্যাবের ফিল্টার ঠিক থাকে)
function onViewClick() {
    const dd = document.getElementById('ddRType');
    if (!dd || !dd.value) { showNotification('আগে একটি Report বাছুন।'); return false; }
    const f = document.forms[0];
    f.target = '_blank';
    setTimeout(function () { f.target = ''; }, 1000);
    return true;
}

function showNotification(message) {
    const container = document.getElementById('toastContainer');
    const toast = document.createElement('div');
    toast.className = "bg-slate-900 text-white text-xs px-4 py-2.5 rounded-xl shadow-lg pointer-events-auto flex items-center space-x-2 transition transform translate-y-2 opacity-0";
    toast.innerHTML = '<i class="fa-solid fa-circle-info text-blue-400"></i><span>' + esc(message) + '</span>';
    container.appendChild(toast);
    setTimeout(() => toast.classList.remove('translate-y-2', 'opacity-0'), 10);
    setTimeout(() => { toast.classList.add('translate-y-2', 'opacity-0'); setTimeout(() => toast.remove(), 300); }, 3500);
}
</script>
</body>
</html>
