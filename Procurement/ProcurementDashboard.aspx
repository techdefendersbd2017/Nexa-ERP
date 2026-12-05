<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ProcurementDashboard.aspx.cs" Inherits="Nexa_ERP.Procurement.ProcurementDashboard" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Procurement Dashboard</title>
    <script src="https://cdn.tailwindcss.com"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/Chart.js/4.4.1/chart.umd.min.js"></script>
    <style>
        body { background:#f1f5f9; }
        .kpi { display:block; transition: transform .15s ease, box-shadow .15s ease; }
        .kpi:hover { transform: translateY(-3px); box-shadow: 0 10px 24px rgba(15,23,42,.12); }
        .qa { transition: transform .15s ease, box-shadow .15s ease, background .15s ease; }
        .qa:hover { transform: translateY(-2px); box-shadow: 0 8px 18px rgba(15,23,42,.10); background:#eef2ff; }
        .tbl th { font-weight:600; color:#64748b; background:#f8fafc; white-space:nowrap; }
        .tbl td, .tbl th { padding:.5rem .75rem; text-align:left; }
        .tbl tbody tr { border-top:1px solid #f1f5f9; }
        .tbl tbody tr:hover { background:#f8fafc; }
    </style>
</head>
<body class="min-h-screen text-slate-800">
<form id="form1" runat="server">

    <!-- Header -->
    <div class="bg-gradient-to-r from-slate-900 via-slate-800 to-indigo-900 text-white px-6 py-5 flex flex-wrap items-center justify-between gap-4">
        <div class="flex items-center gap-4">
            <span class="w-12 h-12 rounded-2xl bg-white/10 flex items-center justify-center text-xl">
                <i class="fa-solid fa-cart-shopping text-indigo-300"></i>
            </span>
            <div>
                <h1 class="text-xl font-bold">Procurement Dashboard</h1>
                <p class="text-xs text-slate-300 mt-1">
                    Today: <asp:Label ID="lblToday" runat="server" /> &nbsp;|&nbsp;
                    Period: <asp:Label ID="lblPeriod" runat="server" /> &nbsp;|&nbsp;
                    Updated: <asp:Label ID="lblUpdated" runat="server" />
                </p>
            </div>
        </div>
        <div class="flex items-center gap-2">
            <asp:DropDownList ID="ddlPeriod" runat="server" AutoPostBack="true"
                CssClass="text-sm bg-white text-slate-800 rounded-lg px-3 py-2 outline-none">
                <asp:ListItem Value="M" Text="This Month" Selected="True" />
                <asp:ListItem Value="30" Text="Last 30 Days" />
                <asp:ListItem Value="90" Text="Last 3 Months" />
                <asp:ListItem Value="Y" Text="This Year" />
                <asp:ListItem Value="A" Text="All Time" />
            </asp:DropDownList>
            <asp:LinkButton ID="btnRefresh" runat="server" OnClick="btnRefresh_Click"
                CssClass="bg-indigo-500 hover:bg-indigo-600 text-white text-sm px-4 py-2 rounded-lg">
                <i class="fa-solid fa-rotate mr-1"></i> Refresh
            </asp:LinkButton>
        </div>
    </div>

    <asp:Panel ID="pnlWarn" runat="server" Visible="false"
        CssClass="mx-6 mt-4 p-3 rounded-lg bg-amber-50 border border-amber-300 text-amber-800 text-sm">
        <asp:Literal ID="litWarn" runat="server" />
    </asp:Panel>

    <!-- Quick Actions -->
    <div class="px-6 pt-5">
        <div class="grid grid-cols-2 sm:grid-cols-4 xl:grid-cols-8 gap-3">
            <a href="javascript:void(0)" onclick="go('Procurement/purchaseRequisition.aspx','Purchase Requisition')" class="qa bg-white rounded-xl p-3 shadow flex flex-col items-center text-center gap-2">
                <span class="w-10 h-10 rounded-full bg-indigo-100 text-indigo-600 flex items-center justify-center"><i class="fa-solid fa-file-circle-plus"></i></span>
                <span class="text-xs font-semibold text-slate-700">New Requisition</span>
            </a>
            <a href="javascript:void(0)" onclick="go('Approval/purchaseRequisitionApproval.aspx','Requisition Approval')" class="qa bg-white rounded-xl p-3 shadow flex flex-col items-center text-center gap-2">
                <span class="w-10 h-10 rounded-full bg-amber-100 text-amber-600 flex items-center justify-center"><i class="fa-solid fa-circle-check"></i></span>
                <span class="text-xs font-semibold text-slate-700">Approval</span>
            </a>
            <a href="javascript:void(0)" onclick="go('Procurement/RequisitionDemand.aspx','Requisition Demand')" class="qa bg-white rounded-xl p-3 shadow flex flex-col items-center text-center gap-2">
                <span class="w-10 h-10 rounded-full bg-sky-100 text-sky-600 flex items-center justify-center"><i class="fa-solid fa-chart-simple"></i></span>
                <span class="text-xs font-semibold text-slate-700">Req. Demand</span>
            </a>
            <a href="javascript:void(0)" onclick="go('Procurement/ProcurementConsolidation.aspx','Procurement Group')" class="qa bg-white rounded-xl p-3 shadow flex flex-col items-center text-center gap-2">
                <span class="w-10 h-10 rounded-full bg-slate-200 text-slate-600 flex items-center justify-center"><i class="fa-solid fa-layer-group"></i></span>
                <span class="text-xs font-semibold text-slate-700">Procurement Group</span>
            </a>
            <a href="javascript:void(0)" onclick="go('Procurement/purchaseOrder.aspx','Purchase Order')" class="qa bg-white rounded-xl p-3 shadow flex flex-col items-center text-center gap-2">
                <span class="w-10 h-10 rounded-full bg-emerald-100 text-emerald-600 flex items-center justify-center"><i class="fa-solid fa-file-invoice"></i></span>
                <span class="text-xs font-semibold text-slate-700">Purchase Order</span>
            </a>
            <a href="javascript:void(0)" onclick="go('Procurement/supplierRateEntry.aspx','Supplier Rate Entry')" class="qa bg-white rounded-xl p-3 shadow flex flex-col items-center text-center gap-2">
                <span class="w-10 h-10 rounded-full bg-teal-100 text-teal-600 flex items-center justify-center"><i class="fa-solid fa-tags"></i></span>
                <span class="text-xs font-semibold text-slate-700">Supplier Rate</span>
            </a>
            <a href="javascript:void(0)" onclick="go('Procurement/SupplierSetup.aspx','Supplier Setup')" class="qa bg-white rounded-xl p-3 shadow flex flex-col items-center text-center gap-2">
                <span class="w-10 h-10 rounded-full bg-purple-100 text-purple-600 flex items-center justify-center"><i class="fa-solid fa-handshake"></i></span>
                <span class="text-xs font-semibold text-slate-700">Supplier Setup</span>
            </a>
            <a href="javascript:void(0)" onclick="go('Procurement/Reports/purchaseRequisitionReport.aspx','Requisition Report')" class="qa bg-white rounded-xl p-3 shadow flex flex-col items-center text-center gap-2">
                <span class="w-10 h-10 rounded-full bg-rose-100 text-rose-600 flex items-center justify-center"><i class="fa-solid fa-file-lines"></i></span>
                <span class="text-xs font-semibold text-slate-700">Reports</span>
            </a>
        </div>
    </div>

    <!-- KPI Cards -->
    <div class="p-6 grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-5 gap-5">

        <a href="javascript:void(0)" onclick="go('Procurement/purchaseRequisition.aspx','Purchase Requisition')" class="kpi bg-white rounded-2xl p-5 shadow border-t-4 border-blue-500">
            <div class="flex items-center justify-between">
                <span class="text-sm font-semibold text-slate-500">Total Requisition</span>
                <span class="w-10 h-10 rounded-full bg-blue-100 text-blue-600 flex items-center justify-center"><i class="fa-solid fa-file-lines"></i></span>
            </div>
            <div class="text-3xl font-bold mt-3"><asp:Label ID="lblReqTotal" runat="server" Text="0" /></div>
            <div class="text-xs text-slate-400 mt-1">In selected period</div>
        </a>

        <a href="javascript:void(0)" onclick="go('Approval/purchaseRequisitionApproval.aspx','Requisition Approval')" class="kpi bg-white rounded-2xl p-5 shadow border-t-4 border-amber-500">
            <div class="flex items-center justify-between">
                <span class="text-sm font-semibold text-slate-500">Pending Approval</span>
                <span class="w-10 h-10 rounded-full bg-amber-100 text-amber-600 flex items-center justify-center"><i class="fa-solid fa-hourglass-half"></i></span>
            </div>
            <div class="text-3xl font-bold mt-3"><asp:Label ID="lblPending" runat="server" Text="0" /></div>
            <div class="text-xs text-slate-400 mt-1">Submitted, waiting for approval</div>
        </a>

        <a href="javascript:void(0)" onclick="go('Procurement/purchaseOrder.aspx','Purchase Order')" class="kpi bg-white rounded-2xl p-5 shadow border-t-4 border-indigo-500">
            <div class="flex items-center justify-between">
                <span class="text-sm font-semibold text-slate-500">Awaiting PO</span>
                <span class="w-10 h-10 rounded-full bg-indigo-100 text-indigo-600 flex items-center justify-center"><i class="fa-solid fa-clipboard-check"></i></span>
            </div>
            <div class="text-3xl font-bold mt-3"><asp:Label ID="lblAwaitPo" runat="server" Text="0" /></div>
            <div class="text-xs text-slate-400 mt-1">Approved, PO not completed</div>
        </a>

        <a href="javascript:void(0)" onclick="go('Procurement/ProcurementConsolidation.aspx','Procurement Group')" class="kpi bg-white rounded-2xl p-5 shadow border-t-4 border-slate-500">
            <div class="flex items-center justify-between">
                <span class="text-sm font-semibold text-slate-500">Open Procurement Group</span>
                <span class="w-10 h-10 rounded-full bg-slate-200 text-slate-600 flex items-center justify-center"><i class="fa-solid fa-layer-group"></i></span>
            </div>
            <div class="text-3xl font-bold mt-3"><asp:Label ID="lblGroupOpen" runat="server" Text="0" /></div>
            <div class="text-xs text-slate-400 mt-1">Draft / Confirmed</div>
        </a>

        <a href="javascript:void(0)" onclick="go('Procurement/purchaseOrder.aspx','Purchase Order')" class="kpi bg-white rounded-2xl p-5 shadow border-t-4 border-emerald-500">
            <div class="flex items-center justify-between">
                <span class="text-sm font-semibold text-slate-500">Purchase Orders</span>
                <span class="w-10 h-10 rounded-full bg-emerald-100 text-emerald-600 flex items-center justify-center"><i class="fa-solid fa-file-invoice"></i></span>
            </div>
            <div class="text-3xl font-bold mt-3"><asp:Label ID="lblPoCount" runat="server" Text="0" /></div>
            <div class="text-xs text-slate-400 mt-1">Active POs in period</div>
        </a>

        <a href="javascript:void(0)" onclick="go('Procurement/purchaseOrder.aspx','Purchase Order')" class="kpi bg-white rounded-2xl p-5 shadow border-t-4 border-teal-500">
            <div class="flex items-center justify-between">
                <span class="text-sm font-semibold text-slate-500">PO Value</span>
                <span class="w-10 h-10 rounded-full bg-teal-100 text-teal-600 flex items-center justify-center"><i class="fa-solid fa-sack-dollar"></i></span>
            </div>
            <div class="text-3xl font-bold mt-3"><asp:Label ID="lblPoValue" runat="server" Text="0" /></div>
            <div class="text-xs text-slate-400 mt-1">Base currency, in period</div>
        </a>

        <a href="javascript:void(0)" onclick="go('Procurement/purchaseOrder.aspx','Purchase Order')" class="kpi bg-white rounded-2xl p-5 shadow border-t-4 border-orange-500">
            <div class="flex items-center justify-between">
                <span class="text-sm font-semibold text-slate-500">Open PO</span>
                <span class="w-10 h-10 rounded-full bg-orange-100 text-orange-600 flex items-center justify-center"><i class="fa-solid fa-box-open"></i></span>
            </div>
            <div class="text-3xl font-bold mt-3"><asp:Label ID="lblPoOpen" runat="server" Text="0" /></div>
            <div class="text-xs text-slate-400 mt-1">Value: <asp:Label ID="lblPoOpenValue" runat="server" Text="0" /></div>
        </a>

        <a href="javascript:void(0)" onclick="go('Procurement/purchaseOrder.aspx','Purchase Order')" class="kpi bg-white rounded-2xl p-5 shadow border-t-4 border-red-500">
            <div class="flex items-center justify-between">
                <span class="text-sm font-semibold text-slate-500">Overdue Delivery</span>
                <span class="w-10 h-10 rounded-full bg-red-100 text-red-600 flex items-center justify-center"><i class="fa-solid fa-triangle-exclamation"></i></span>
            </div>
            <div class="text-3xl font-bold mt-3"><asp:Label ID="lblOverdue" runat="server" Text="0" /></div>
            <div class="text-xs text-slate-400 mt-1">Open PO past delivery date</div>
        </a>

        <a href="javascript:void(0)" onclick="go('Procurement/purchaseOrder.aspx','Purchase Order')" class="kpi bg-white rounded-2xl p-5 shadow border-t-4 border-green-500">
            <div class="flex items-center justify-between">
                <span class="text-sm font-semibold text-slate-500">Goods Received</span>
                <span class="w-10 h-10 rounded-full bg-green-100 text-green-600 flex items-center justify-center"><i class="fa-solid fa-truck-ramp-box"></i></span>
            </div>
            <div class="text-3xl font-bold mt-3"><asp:Label ID="lblGrnCount" runat="server" Text="0" /></div>
            <div class="text-xs text-slate-400 mt-1">Value: <asp:Label ID="lblGrnValue" runat="server" Text="0" /></div>
        </a>

        <a href="javascript:void(0)" onclick="go('Procurement/SupplierSetup.aspx','Supplier Setup')" class="kpi bg-white rounded-2xl p-5 shadow border-t-4 border-purple-500">
            <div class="flex items-center justify-between">
                <span class="text-sm font-semibold text-slate-500">Active Supplier</span>
                <span class="w-10 h-10 rounded-full bg-purple-100 text-purple-600 flex items-center justify-center"><i class="fa-solid fa-handshake"></i></span>
            </div>
            <div class="text-3xl font-bold mt-3"><asp:Label ID="lblSupplier" runat="server" Text="0" /></div>
            <div class="text-xs text-slate-400 mt-1">New in period: <asp:Label ID="lblSupplierNew" runat="server" Text="0" /></div>
        </a>

    </div>

    <!-- ===================== Charts ===================== -->
    <div class="px-6 pb-5 grid grid-cols-1 lg:grid-cols-3 gap-5">

        <div class="bg-white rounded-2xl p-5 shadow lg:col-span-2">
            <h2 class="text-sm font-bold text-slate-700 mb-3">
                <i class="fa-solid fa-chart-column text-indigo-500 mr-1"></i> Requisition / PO / Goods Receive - Last 6 Months
            </h2>
            <div style="height:300px"><canvas id="chAct"></canvas></div>
        </div>

        <div class="bg-white rounded-2xl p-5 shadow">
            <h2 class="text-sm font-bold text-slate-700 mb-3">
                <i class="fa-solid fa-chart-pie text-amber-500 mr-1"></i> Requisition Status
            </h2>
            <div style="height:300px"><canvas id="chReqStatus"></canvas></div>
        </div>

        <div class="bg-white rounded-2xl p-5 shadow lg:col-span-2">
            <h2 class="text-sm font-bold text-slate-700 mb-3">
                <i class="fa-solid fa-chart-line text-teal-500 mr-1"></i> PO Value Trend - Last 6 Months (Base Currency)
            </h2>
            <div style="height:300px"><canvas id="chPoVal"></canvas></div>
        </div>

        <div class="bg-white rounded-2xl p-5 shadow">
            <h2 class="text-sm font-bold text-slate-700 mb-3">
                <i class="fa-solid fa-chart-pie text-emerald-500 mr-1"></i> PO Fulfilment Status
            </h2>
            <div style="height:300px"><canvas id="chPoStatus"></canvas></div>
        </div>

    </div>

    <!-- ===================== Lists ===================== -->
    <div class="px-6 pb-5 grid grid-cols-1 lg:grid-cols-3 gap-5">

        <!-- Recent Purchase Orders -->
        <div class="bg-white rounded-2xl p-5 shadow lg:col-span-2">
            <h2 class="text-sm font-bold text-slate-700 mb-3">
                <i class="fa-solid fa-file-invoice text-emerald-500 mr-1"></i> Recent Purchase Orders
            </h2>
            <div class="overflow-x-auto">
                <asp:Repeater ID="rptRecentPo" runat="server">
                    <HeaderTemplate>
                        <table class="tbl w-full text-xs">
                            <thead><tr><th>PO No</th><th>Supplier</th><th>Date</th><th>Delivery</th><th>Amount</th><th style="min-width:110px">Received</th><th>Status</th></tr></thead>
                            <tbody>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td class="font-semibold text-slate-700"><%#: Eval("PoNo") %></td>
                            <td><%#: Eval("SupplierName") %></td>
                            <td class="whitespace-nowrap"><%# Dt(Eval("PoDate")) %></td>
                            <td class="whitespace-nowrap"><%# Dt(Eval("DeliveryDate")) %></td>
                            <td class="whitespace-nowrap"><%# Money(Eval("PoAmount")) %> <span class="text-slate-400"><%#: Eval("CurrencyName") %></span></td>
                            <td>
                                <div class="flex items-center gap-2">
                                    <div class="flex-1 h-2 bg-slate-100 rounded-full overflow-hidden"><div class="h-2 bg-emerald-500 rounded-full" style="width:<%# Eval("RcvPct") %>%"></div></div>
                                    <span class="text-slate-500 w-9 text-right"><%# Eval("RcvPct") %>%</span>
                                </div>
                            </td>
                            <td><span class='px-2 py-0.5 rounded-full text-xs font-medium <%# PoBadge(Eval("PoStatusText")) %>'><%#: Eval("PoStatusText") %></span></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate></tbody></table></FooterTemplate>
                </asp:Repeater>
                <asp:Panel ID="pnlRecentPoEmpty" runat="server" Visible="false" CssClass="text-center text-sm text-slate-400 py-8">
                    <i class="fa-regular fa-folder-open text-2xl block mb-2"></i> No purchase order found.
                </asp:Panel>
            </div>
        </div>

        <!-- Top Suppliers -->
        <div class="bg-white rounded-2xl p-5 shadow">
            <h2 class="text-sm font-bold text-slate-700 mb-3">
                <i class="fa-solid fa-ranking-star text-purple-500 mr-1"></i> Top 5 Suppliers (by PO Value)
            </h2>
            <div style="height:280px"><canvas id="chSup"></canvas></div>
        </div>

        <!-- Awaiting PO -->
        <div class="bg-white rounded-2xl p-5 shadow lg:col-span-3 xl:col-span-3">
            <div class="grid grid-cols-1 xl:grid-cols-2 gap-6">
                <div>
                    <h2 class="text-sm font-bold text-slate-700 mb-3">
                        <i class="fa-solid fa-clipboard-check text-indigo-500 mr-1"></i> Approved Requisition - Waiting for PO
                    </h2>
                    <div class="overflow-x-auto">
                        <asp:Repeater ID="rptAwaitPo" runat="server">
                            <HeaderTemplate>
                                <table class="tbl w-full text-xs">
                                    <thead><tr><th>Requisition</th><th>Branch</th><th>Department</th><th>Priority</th><th>Est. Amount</th><th>Waiting</th></tr></thead>
                                    <tbody>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <tr>
                                    <td class="font-semibold text-slate-700"><%#: Eval("RequisitionNo") %></td>
                                    <td><%#: Eval("BranchName") %></td>
                                    <td><%#: Eval("DepartmentName") %></td>
                                    <td><span class='px-2 py-0.5 rounded-full text-xs font-medium <%# PriBadge(Eval("PriorityType")) %>'><%#: Eval("PriorityType") %></span></td>
                                    <td class="whitespace-nowrap"><%# Money(Eval("EstAmount")) %></td>
                                    <td class="whitespace-nowrap"><%# Eval("WaitDays") %> day(s)</td>
                                </tr>
                            </ItemTemplate>
                            <FooterTemplate></tbody></table></FooterTemplate>
                        </asp:Repeater>
                        <asp:Panel ID="pnlAwaitPoEmpty" runat="server" Visible="false" CssClass="text-center text-sm text-slate-400 py-8">
                            <i class="fa-regular fa-circle-check text-2xl block mb-2 text-green-400"></i> All approved requisitions have a PO.
                        </asp:Panel>
                    </div>
                </div>

                <div>
                    <h2 class="text-sm font-bold text-slate-700 mb-3">
                        <i class="fa-solid fa-hourglass-half text-amber-500 mr-1"></i> Requisition - Pending Approval
                    </h2>
                    <div class="overflow-x-auto">
                        <asp:Repeater ID="rptPending" runat="server">
                            <HeaderTemplate>
                                <table class="tbl w-full text-xs">
                                    <thead><tr><th>Requisition</th><th>Date</th><th>Branch</th><th>Requested By</th><th>Priority</th><th>Level</th><th>Age</th></tr></thead>
                                    <tbody>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <tr>
                                    <td class="font-semibold text-slate-700"><%#: Eval("RequisitionNo") %></td>
                                    <td class="whitespace-nowrap"><%# Dt(Eval("RequisitionDate")) %></td>
                                    <td><%#: Eval("BranchName") %></td>
                                    <td><%#: Eval("RequisitionBy") %></td>
                                    <td><span class='px-2 py-0.5 rounded-full text-xs font-medium <%# PriBadge(Eval("PriorityType")) %>'><%#: Eval("PriorityType") %></span></td>
                                    <td>L<%# Eval("CurrentLevel") %></td>
                                    <td class="whitespace-nowrap"><%# Eval("AgeDays") %> day(s)</td>
                                </tr>
                            </ItemTemplate>
                            <FooterTemplate></tbody></table></FooterTemplate>
                        </asp:Repeater>
                        <asp:Panel ID="pnlPendingEmpty" runat="server" Visible="false" CssClass="text-center text-sm text-slate-400 py-8">
                            <i class="fa-regular fa-circle-check text-2xl block mb-2 text-green-400"></i> No requisition is waiting for approval.
                        </asp:Panel>
                    </div>
                </div>
            </div>
        </div>

        <!-- Overdue deliveries -->
        <div class="bg-white rounded-2xl p-5 shadow lg:col-span-3 border-l-4 border-red-400">
            <h2 class="text-sm font-bold text-slate-700 mb-3">
                <i class="fa-solid fa-triangle-exclamation text-red-500 mr-1"></i> Overdue Deliveries (Open PO past Delivery Date)
            </h2>
            <div class="overflow-x-auto">
                <asp:Repeater ID="rptOverdue" runat="server">
                    <HeaderTemplate>
                        <table class="tbl w-full text-xs">
                            <thead><tr><th>PO No</th><th>Supplier</th><th>Delivery Date</th><th>Late By</th><th style="min-width:120px">Received</th><th>Status</th></tr></thead>
                            <tbody>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td class="font-semibold text-slate-700"><%#: Eval("PoNo") %></td>
                            <td><%#: Eval("SupplierName") %></td>
                            <td class="whitespace-nowrap"><%# Dt(Eval("DeliveryDate")) %></td>
                            <td class="whitespace-nowrap text-red-600 font-semibold"><%# Eval("LateDays") %> day(s)</td>
                            <td>
                                <div class="flex items-center gap-2">
                                    <div class="flex-1 h-2 bg-slate-100 rounded-full overflow-hidden"><div class="h-2 bg-orange-500 rounded-full" style="width:<%# Eval("RcvPct") %>%"></div></div>
                                    <span class="text-slate-500 w-9 text-right"><%# Eval("RcvPct") %>%</span>
                                </div>
                            </td>
                            <td><span class='px-2 py-0.5 rounded-full text-xs font-medium <%# PoBadge(Eval("PoStatusText")) %>'><%#: Eval("PoStatusText") %></span></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate></tbody></table></FooterTemplate>
                </asp:Repeater>
                <asp:Panel ID="pnlOverdueEmpty" runat="server" Visible="false" CssClass="text-center text-sm text-slate-400 py-6">
                    <i class="fa-regular fa-face-smile text-2xl block mb-2 text-green-400"></i> No overdue delivery. Everything is on schedule.
                </asp:Panel>
            </div>
        </div>

    </div>

    <script>
        var ROOT = '<%= ResolveUrl("~/") %>';

        // সাইডবারের iframe এর ভিতরে খুললে parent এর openFormInDashboard দিয়ে ফর্ম খুলবে (breadcrumb সহ)
        function go(rel, label) {
            try {
                if (window.parent && window.parent !== window && typeof window.parent.openFormInDashboard === 'function') {
                    window.parent.openFormInDashboard(ROOT + rel, null);
                    var tb = window.parent.document.getElementById('pageTitleBar');
                    if (tb && label) tb.innerHTML = '<i class="bi bi-file-earmark-text text-primary"></i> Procurement / ' + label;
                    return;
                }
            } catch (e) { }
            window.location.href = ROOT + rel;
        }

        var COL = { indigo: '#6366f1', green: '#22c55e', amber: '#f59e0b', red: '#ef4444', teal: '#14b8a6', purple: '#a855f7', blue: '#3b82f6' };
        Chart.defaults.color = '#64748b';

        function fmt(v) {
            var a = Math.abs(v);
            if (a >= 10000000) return (v / 10000000).toFixed(2).replace(/\.?0+$/, '') + ' Cr';
            if (a >= 100000) return (v / 100000).toFixed(2).replace(/\.?0+$/, '') + ' Lac';
            return Number(v).toLocaleString('en-US', { maximumFractionDigits: 2 });
        }

        // ডাটা না থাকলে চার্টের মাঝখানে লেখা দেখাবে
        var noData = {
            id: 'noData',
            afterDraw: function (chart) {
                var any = false;
                chart.data.datasets.forEach(function (ds) {
                    ds.data.forEach(function (v) { if (Number(v) > 0) any = true; });
                });
                if (any) return;
                var a = chart.chartArea, c = chart.ctx;
                c.save();
                c.fillStyle = '#94a3b8';
                c.font = '600 13px sans-serif';
                c.textAlign = 'center';
                c.textBaseline = 'middle';
                c.fillText('No data', (a.left + a.right) / 2, (a.top + a.bottom) / 2);
                c.restore();
            }
        };

        // বারের উপরে সংখ্যা (০ হলে দেখাবে না)
        var valueLabels = {
            id: 'valueLabels',
            afterDatasetsDraw: function (chart) {
                var c = chart.ctx;
                chart.data.datasets.forEach(function (ds, di) {
                    chart.getDatasetMeta(di).data.forEach(function (bar, i) {
                        var v = ds.data[i];
                        if (!v) return;
                        c.save();
                        c.fillStyle = '#475569';
                        c.font = '600 10px sans-serif';
                        c.textAlign = 'center';
                        c.fillText(v, bar.x, bar.y - 5);
                        c.restore();
                    });
                });
            }
        };

        // 1) Requisition / PO / GRN — গ্রুপড বার
        (function () {
            var el = document.getElementById('chAct'); if (!el) return;
            new Chart(el, {
                type: 'bar',
                data: {
                    labels: <%= MonLabels %>,
                    datasets: [
                        { label: 'Requisition',    data: <%= ActReqData %>, backgroundColor: COL.indigo, borderRadius: 4, maxBarThickness: 28 },
                        { label: 'Purchase Order', data: <%= ActPoData %>,  backgroundColor: COL.green,  borderRadius: 4, maxBarThickness: 28 },
                        { label: 'Goods Receive',  data: <%= ActGrnData %>, backgroundColor: COL.amber,  borderRadius: 4, maxBarThickness: 28 }
                    ]
                },
                options: {
                    responsive: true, maintainAspectRatio: false,
                    layout: { padding: { top: 20 } },
                    plugins: { legend: { display: true, position: 'bottom' } },
                    scales: {
                        y: { beginAtZero: true, ticks: { precision: 0 }, grid: { color: '#e2e8f0' } },
                        x: { grid: { display: false } }
                    }
                },
                plugins: [valueLabels, noData]
            });
        })();

        // ডোনাট চার্ট বানানোর সাধারণ ফাংশন
        function makeDoughnut(id, labels, data, colors) {
            var el = document.getElementById(id); if (!el) return;
            new Chart(el, {
                type: 'doughnut',
                data: { labels: labels, datasets: [{ data: data, backgroundColor: colors, borderColor: '#fff', borderWidth: 2 }] },
                options: {
                    responsive: true, maintainAspectRatio: false, cutout: '62%',
                    plugins: { legend: { position: 'bottom', labels: { boxWidth: 12, padding: 14 } } }
                },
                plugins: [noData]
            });
        }
        makeDoughnut('chReqStatus', <%= ReqStLabels %>, <%= ReqStData %>, <%= ReqStColors %>);
        makeDoughnut('chPoStatus',  <%= PoStLabels %>,  <%= PoStData %>,  <%= PoStColors %>);

        // 2) PO Value ট্রেন্ড — লাইন
        (function () {
            var el = document.getElementById('chPoVal'); if (!el) return;
            new Chart(el, {
                type: 'line',
                data: {
                    labels: <%= MonLabels %>,
                    datasets: [{
                        label: 'PO Value', data: <%= PoValData %>,
                        borderColor: COL.teal, backgroundColor: 'rgba(20,184,166,.15)',
                        fill: true, tension: .35, pointRadius: 4, pointBackgroundColor: COL.teal
                    }]
                },
                options: {
                    responsive: true, maintainAspectRatio: false,
                    plugins: {
                        legend: { display: false },
                        tooltip: { callbacks: { label: function (c) { return ' ' + fmt(c.parsed.y); } } }
                    },
                    scales: {
                        y: { beginAtZero: true, ticks: { callback: function (v) { return fmt(v); } }, grid: { color: '#e2e8f0' } },
                        x: { grid: { display: false } }
                    }
                },
                plugins: [noData]
            });
        })();

        // 3) Top 5 Supplier — অনুভূমিক বার
        (function () {
            var el = document.getElementById('chSup'); if (!el) return;
            new Chart(el, {
                type: 'bar',
                data: {
                    labels: <%= SupLabels %>,
                    datasets: [{ label: 'PO Value', data: <%= SupData %>, backgroundColor: ['#a855f7', '#6366f1', '#3b82f6', '#14b8a6', '#94a3b8'], borderRadius: 4, maxBarThickness: 28 }]
                },
                options: {
                    indexAxis: 'y', responsive: true, maintainAspectRatio: false,
                    plugins: {
                        legend: { display: false },
                        tooltip: { callbacks: { label: function (c) { return ' ' + fmt(c.parsed.x); } } }
                    },
                    scales: {
                        x: { beginAtZero: true, ticks: { callback: function (v) { return fmt(v); } }, grid: { color: '#e2e8f0' } },
                        y: { grid: { display: false } }
                    }
                },
                plugins: [noData]
            });
})();
</script>

</form>
</body>
</html>
