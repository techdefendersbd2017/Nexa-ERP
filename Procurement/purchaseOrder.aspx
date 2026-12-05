<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="purchaseOrder.aspx.cs" Inherits="Nexa_ERP.Procurement.purchaseOrder" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Purchase Order</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <script src="https://cdn.tailwindcss.com"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/7.3.1/css/all.min.css" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/tom-select@2.3.1/dist/css/tom-select.default.min.css" />
    <style>
        .ts-wrapper.single .ts-control { padding: 7px 10px; border: 1px solid #d1d5db; border-radius: .375rem; box-shadow: 0 1px 2px 0 rgb(0 0 0 / .05); background: #fff; min-height: 38px; }
        .ts-wrapper.single.focus .ts-control { border-color: #255C8C; box-shadow: 0 0 0 3px rgb(37 92 140 / .15); }
        .ts-dropdown { border-radius: .375rem; box-shadow: 0 10px 25px rgb(0 0 0 / .12); z-index: 50; }
        .ts-dropdown .active { background-color: #255C8C; color: #fff; }
        .ts-dropdown .highlight { background: #fde68a; color: #111827; }
        .info-box { background: #f8fafc; border: 1px solid #e5e7eb; border-radius: .375rem; padding: 6px 10px; min-height: 38px; font-size: .875rem; display: flex; align-items: center; flex-wrap: wrap; }
        .bad { border-color: #dc2626 !important; background: #fef2f2 !important; }
        @media print {
            .no-print { display: none !important; }
            body { background: #fff !important; }
            .shadow, .shadow-md { box-shadow: none !important; }
        }
    </style>
</head>
<body class="bg-slate-100 text-gray-800">
    <form id="form1" runat="server" class="min-h-screen p-3">

        <asp:HiddenField ID="hfLoadedReq" runat="server" />
        <asp:HiddenField ID="hfPoId" runat="server" />

        <div class="max-w-[1320px] w-full m-auto mb-3 no-print">
            <asp:Panel ID="pnlWho" runat="server" CssClass="flex items-center gap-2 rounded border px-3 py-2 text-sm bg-blue-50 border-blue-200 text-blue-800">
                <i class="fa-solid fa-user-tie"></i>
                <asp:Label ID="lblWho" runat="server"></asp:Label>
            </asp:Panel>
        </div>

        <%-- ========================= List page : Worklist + PO List ============================ --%>
        <asp:Panel ID="pnlList" runat="server" DefaultButton="btnSearch">

            <%-- ---- Purchase Manager এর Worklist : Approved কিন্তু PO বাকি আছে এমন Requisition ---- --%>
            <asp:Panel ID="pnlWork" runat="server" DefaultButton="btnSearchReq">
                <div class="max-w-[1320px] w-full m-auto rounded-lg shadow border border-gray-200 mb-5">
                    <div class="bg-gradient-to-r from-[#B45309] to-[#D97706] flex flex-wrap gap-2 justify-between items-center rounded-t-lg px-5 py-3">
                        <p class="text-xl font-semibold text-white"><i class="fa-solid fa-inbox mr-2"></i>Approved Requisitions — Waiting for Purchase Order</p>
                        <div class="flex items-center gap-2">
                            <asp:TextBox ID="txtSearchReq" runat="server" MaxLength="30" placeholder="Requisition No" CssClass="h-[34px] w-44 text-sm border rounded-md outline-none border-amber-200 px-3 bg-white/95 focus:ring-2 focus:ring-white/40"></asp:TextBox>
                            <asp:LinkButton ID="btnSearchReq" runat="server" OnClick="btnSearchReq_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded-md bg-white/20 hover:bg-white/30 text-white px-3 py-1.5 font-medium text-sm no-underline">
                                <i class="fa-solid fa-magnifying-glass text-xs"></i><span>Find</span>
                            </asp:LinkButton>
                        </div>
                    </div>
                    <div class="bg-white rounded-b-lg p-4">
                        <div class="border border-gray-200 rounded-md w-full overflow-x-auto">
                            <asp:ListView ID="lvWork" runat="server" OnItemCommand="lvWork_ItemCommand">
                                <LayoutTemplate>
                                    <table class="w-full text-sm bg-white whitespace-nowrap">
                                        <thead class="bg-amber-50 text-gray-600 uppercase text-xs border-b border-gray-200">
                                            <tr>
                                                <th class="px-3 py-2 text-left">Requisition</th>
                                                <th class="px-3 py-2 text-left">Date</th>
                                                <th class="px-3 py-2 text-left">Branch / Dept</th>
                                                <th class="px-3 py-2 text-left">Receiving Store</th>
                                                <th class="px-3 py-2 text-left">Priority</th>
                                                <th class="px-3 py-2 text-center">Items</th>
                                                <th class="px-3 py-2 text-right">Approved Qty</th>
                                                <th class="px-3 py-2 text-right">PO Done</th>
                                                <th class="px-3 py-2 text-right">PO Balance</th>
                                                <th class="px-3 py-2 text-right">Est. Amount</th>
                                                <th class="px-3 py-2 text-left">PO Status</th>
                                                <th class="px-3 py-2 text-center">Action</th>
                                            </tr>
                                        </thead>
                                        <tbody><asp:PlaceHolder ID="itemPlaceholder" runat="server" /></tbody>
                                    </table>
                                </LayoutTemplate>
                                <ItemTemplate>
                                    <tr class="border-b border-gray-100 hover:bg-amber-50/50">
                                        <td class="px-3 py-2 font-medium"><%#: Eval("RequisitionNo") %></td>
                                        <td class="px-3 py-2"><%#: Eval("RequisitionDate", "{0:dd-MMM-yyyy}") %></td>
                                        <td class="px-3 py-2"><%#: Eval("BranchName") %> <span class="text-gray-400">/</span> <%#: Eval("DepartmentName") %></td>
                                        <td class="px-3 py-2"><%#: Eval("StoreName") %></td>
                                        <td class="px-3 py-2"><span class='px-2 py-0.5 rounded-full text-xs font-medium <%# GetPriorityBadge(Eval("PriorityType")) %>'><%#: Eval("PriorityType") %></span></td>
                                        <td class="px-3 py-2 text-center"><%#: Eval("TotalItems") %></td>
                                        <td class="px-3 py-2 text-right"><%#: Eval("ApprovedQty", "{0:N2}") %></td>
                                        <td class="px-3 py-2 text-right"><%#: Eval("PoQty", "{0:N2}") %></td>
                                        <td class="px-3 py-2 text-right font-semibold"><%#: Eval("BalanceQty", "{0:N2}") %></td>
                                        <td class="px-3 py-2 text-right"><%#: Eval("EstAmount", "{0:N2}") %></td>
                                        <td class="px-3 py-2"><span class='px-2 py-0.5 rounded-full text-xs font-medium <%# GetPoBadge(Eval("PoStatusText")) %>'><%#: Eval("PoStatusText") %></span></td>
                                        <td class="px-3 py-2 text-center">
                                            <asp:LinkButton ID="lnkCreate" runat="server" CommandName="CreatePo" CommandArgument='<%# Eval("RequisitionId") %>' CausesValidation="false"
                                                CssClass="inline-flex items-center gap-1 rounded bg-[#16A34A] hover:bg-[#15803D] text-white px-2.5 py-1 text-xs font-medium no-underline">
                                                <i class="fa-solid fa-file-circle-plus"></i><span>Create PO</span>
                                            </asp:LinkButton>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                                <EmptyDataTemplate><div class="bg-white text-center text-gray-500 py-5 text-sm"><i class="fa-regular fa-circle-check mr-1 text-green-600"></i>No approved requisition is waiting for a Purchase Order.</div></EmptyDataTemplate>
                            </asp:ListView>
                        </div>
                    </div>
                </div>
            </asp:Panel>

            <div class="max-w-[1320px] w-full m-auto rounded-lg shadow border border-gray-200">
                <div class="bg-gradient-to-r from-[#255C8C] to-[#3479b5] flex flex-wrap gap-2 justify-between items-center rounded-t-lg px-5 py-3">
                    <p class="text-xl font-semibold text-white">Purchase Order List</p>
                    <%-- শুধু Purchase Manager এর জন্য দেখাবে --%>
                    <asp:LinkButton ID="btnNew" runat="server" OnClick="btnNew_Click" CausesValidation="false" CssClass="flex gap-1.5 items-center bg-[#16A34A] hover:bg-[#15803D] text-white px-3 py-2 rounded shadow-md font-medium text-sm no-underline justify-center">
                        <i class="fa-solid fa-plus text-xs"></i><span>Add New</span>
                    </asp:LinkButton>
                </div>
                <div class="bg-white rounded-b-lg p-4">

                    <div class="grid grid-cols-12 gap-3 border border-gray-200 bg-slate-50/60 rounded-lg p-3">
                        <div class="col-span-12 grid grid-cols-1 md:grid-cols-3 gap-3 w-full">
                            <div class="flex flex-col gap-0.5 w-full">
                                <label class="text-sm font-medium">Supplier</label>
                                <asp:DropDownList ID="ddlSearchSupplier" runat="server" CssClass="searchable w-full">
                                    <asp:ListItem Value="" Selected="True">--Select Supplier--</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="flex flex-col gap-0.5 w-full">
                                <label class="text-sm font-medium">PO No</label>
                                <asp:TextBox ID="txtSearchPoNo" runat="server" MaxLength="30" placeholder="e.g PO No" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                            </div>
                            <div class="flex flex-col gap-0.5 w-full">
                                <label class="text-sm font-medium">PO Status</label>
                                <asp:DropDownList ID="ddlPoStatus" runat="server" CssClass="searchable w-full">
                                    <asp:ListItem Value="" Selected="True">--All Status--</asp:ListItem>
                                    <asp:ListItem Value="Pending">Pending (nothing received)</asp:ListItem>
                                    <asp:ListItem Value="Partial">Partially Received</asp:ListItem>
                                    <asp:ListItem Value="Completed">Completed (fully received)</asp:ListItem>
                                    <asp:ListItem Value="Cancelled">Cancelled</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="flex flex-col gap-0.5 w-full">
                                <label class="text-sm font-medium">From</label>
                                <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                            </div>
                            <div class="flex flex-col gap-0.5 w-full">
                                <label class="text-sm font-medium">To</label>
                                <asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                            </div>
                            <div class="flex items-end">
                                <asp:LinkButton ID="btnSearch" runat="server" OnClick="btnSearch_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded-md bg-[#4F46E5] text-white px-4 py-2 shadow-sm hover:bg-[#4338CA] font-medium text-sm no-underline justify-center">
                                    <i class="fa-solid fa-magnifying-glass text-xs"></i><span>Search</span>
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>

                    <div class="border border-gray-200 rounded-lg p-3 mt-4">
                        <div class="font-semibold text-sm text-[#255C8C] mb-3 pb-2 border-b border-gray-100">Purchase Order List</div>
                        <div class="border border-gray-200 rounded-md w-full overflow-x-auto">
                            <asp:ListView ID="ListView1" runat="server" OnItemCommand="ListView1_ItemCommand">
                                <LayoutTemplate>
                                    <table class="w-full text-sm bg-white whitespace-nowrap">
                                        <thead class="bg-slate-100 text-gray-600 uppercase text-xs border-b border-gray-200">
                                            <tr>
                                                <th class="px-3 py-2 text-left">PO No</th>
                                                <th class="px-3 py-2 text-left">PO Date</th>
                                                <th class="px-3 py-2 text-left">Supplier</th>
                                                <th class="px-3 py-2 text-left">Requisition</th>
                                                <th class="px-3 py-2 text-left">Store</th>
                                                <th class="px-3 py-2 text-center">Items</th>
                                                <th class="px-3 py-2 text-right">Total Amount</th>
                                                <th class="px-3 py-2 text-right">PO Qty</th>
                                                <th class="px-3 py-2 text-right">Received</th>
                                                <th class="px-3 py-2 text-left">Created By</th>
                                                <th class="px-3 py-2 text-left">Status</th>
                                                <th class="px-3 py-2 text-center">Action</th>
                                            </tr>
                                        </thead>
                                        <tbody><asp:PlaceHolder ID="itemPlaceholder" runat="server" /></tbody>
                                    </table>
                                </LayoutTemplate>
                                <ItemTemplate>
                                    <tr class="border-b border-gray-100 hover:bg-blue-50">
                                        <td class="px-3 py-2 font-medium"><%#: Eval("PoNo") %></td>
                                        <td class="px-3 py-2"><%#: Eval("PoDate", "{0:dd-MMM-yyyy}") %></td>
                                        <td class="px-3 py-2"><%#: Eval("SupplierName") %></td>
                                        <td class="px-3 py-2"><%#: Eval("RequisitionNo") %></td>
                                        <td class="px-3 py-2"><%#: Eval("StoreName") %></td>
                                        <td class="px-3 py-2 text-center"><%#: Eval("TotalItems") %></td>
                                        <td class="px-3 py-2 text-right"><%#: Eval("PoAmount", "{0:N2}") %> <span class="text-xs text-gray-400"><%#: Eval("CurrencyName") %></span></td>
                                        <td class="px-3 py-2 text-right"><%#: Eval("PoQty", "{0:N2}") %></td>
                                        <td class="px-3 py-2 text-right"><%#: Eval("ReceivedQty", "{0:N2}") %></td>
                                        <td class="px-3 py-2"><%#: Eval("CreatedBy") %></td>
                                        <td class="px-3 py-2"><span class='px-2 py-0.5 rounded-full text-xs font-medium <%# GetPoBadge(Eval("PoStatusText")) %>'><%#: Eval("PoStatusText") %></span></td>
                                        <td class="px-3 py-2 text-center">
                                            <asp:LinkButton ID="lnkView" runat="server" CommandName="ViewPo" CommandArgument='<%# Eval("PoId") %>' CausesValidation="false" ToolTip="View" CssClass="inline-flex w-8 h-8 items-center justify-center rounded-md text-[#255C8C] hover:bg-blue-100 no-underline"><i class="fa-solid fa-eye"></i></asp:LinkButton>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                                <EmptyDataTemplate><div class="bg-white text-center text-gray-500 py-4 text-sm">No purchase order found.</div></EmptyDataTemplate>
                            </asp:ListView>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <%-- ========================= New Purchase Order ============================ --%>
        <asp:Panel ID="pnlNew" runat="server" Visible="false">
            <div class="max-w-[1320px] w-full m-auto rounded-lg shadow border border-gray-200">
                <div class="bg-gradient-to-r from-[#255C8C] to-[#3479b5] flex flex-wrap gap-2 justify-between items-center rounded-t-lg px-5 py-3">
                    <p class="text-xl font-semibold text-white">New Purchase Order</p>
                    <asp:LinkButton ID="btnBackTop" runat="server" OnClick="btnBack_Click" CausesValidation="false" CssClass="flex gap-2 items-center bg-[#f0f0f0] hover:bg-[#cbd5e1] text-gray-700 px-3 py-2 rounded no-underline font-medium text-sm">
                        <i class="fa-solid fa-arrow-left text-gray-500"></i><span>Back To List</span>
                    </asp:LinkButton>
                </div>
                <div class="bg-white rounded-b-lg p-4">

                    <div class="border border-gray-200 rounded-lg p-3">
                        <div class="font-semibold text-sm text-[#255C8C] mb-3 pb-2 border-b border-gray-100">Select Requisition</div>
                        <div class="grid grid-cols-1 md:grid-cols-3 gap-3 w-full">
                            <div class="flex flex-col gap-0.5 md:col-span-2">
                                <label class="text-sm font-medium">Approved Requisition</label>
                                <asp:DropDownList ID="ddlRequisition" runat="server" CssClass="searchable w-full">
                                    <asp:ListItem Value="" Selected="True">--Search Requisition No--</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="flex items-end">
                                <asp:LinkButton ID="btnLoad" runat="server" OnClick="btnLoad_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded-md bg-[#4F46E5] text-white px-4 py-2 shadow-sm hover:bg-[#4338CA] font-medium text-sm no-underline justify-center">
                                    <i class="fa-solid fa-rotate text-xs"></i><span>Load</span>
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>

                    <div class="border border-gray-200 rounded-lg p-3 mt-4">
                        <div class="font-semibold text-sm text-[#255C8C] mb-3 pb-2 border-b border-gray-100">Requisition Information</div>
                        <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3 w-full">
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Requisition Type</label><div class="info-box"><asp:Label ID="lblReqType" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Branch</label><div class="info-box"><asp:Label ID="lblBranch" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Department</label><div class="info-box"><asp:Label ID="lblDept" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Receiving Store</label><div class="info-box"><asp:Label ID="lblStore" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Priority Type</label><div class="info-box"><asp:Label ID="lblPriority" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Purchase Type</label><div class="info-box"><asp:Label ID="lblPurchaseType" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Requisition By</label><div class="info-box"><asp:Label ID="lblReqBy" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Approved On</label><div class="info-box"><asp:Label ID="lblApproved" runat="server"></asp:Label></div></div>
                        </div>
                    </div>

                    <div class="border border-gray-200 rounded-lg p-3 mt-4">
                        <div class="font-semibold text-sm text-[#255C8C] mb-3 pb-2 border-b border-gray-100">Purchase Order Information</div>
                        <div class="grid grid-cols-1 md:grid-cols-3 gap-3 w-full">
                            <div class="flex flex-col gap-0.5">
                                <label class="text-sm font-medium">Supplier <span class="text-red-500">*</span></label>
                                <asp:DropDownList ID="ddlSupplier" runat="server" CssClass="searchable w-full">
                                    <asp:ListItem Value="" Selected="True">--Select Supplier--</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="flex flex-col gap-0.5">
                                <label class="text-sm font-medium">PO Date <span class="text-red-500">*</span></label>
                                <asp:TextBox ID="txtPoDate" runat="server" TextMode="Date" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                            </div>
                            <div class="flex flex-col gap-0.5">
                                <label class="text-sm font-medium">Expected Delivery Date</label>
                                <asp:TextBox ID="txtDeliveryDate" runat="server" TextMode="Date" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                            </div>
                            <div class="flex gap-1 items-end">
                                <div class="flex flex-col gap-0.5 w-full">
                                    <label class="text-sm font-medium">Currency <span class="text-red-500">*</span> <span class="text-gray-400 font-normal text-xs">/ Conv. Rate</span></label>
                                    <asp:DropDownList ID="ddlCurrency" runat="server" CssClass="searchable w-full">
                                        <asp:ListItem Value="" Selected="True">--Select Currency--</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <asp:TextBox ID="txtConvRate" runat="server" Text="1" ToolTip="Conv. Rate (1 unit = ? local currency)" CssClass="w-[95px] h-[38px] text-sm border rounded-md outline-none border-gray-300 p-1.5 focus:border-[#255C8C] shadow-sm text-right"></asp:TextBox>
                            </div>
                            <div class="flex flex-col gap-0.5 md:col-span-2">
                                <label class="text-sm font-medium">Payment Terms</label>
                                <asp:TextBox ID="txtPaymentTerms" runat="server" MaxLength="200" placeholder="e.g 30 days credit after delivery" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                            </div>
                            <div class="flex flex-col gap-0.5 md:col-span-3">
                                <label class="text-sm font-medium">Remarks</label>
                                <asp:TextBox ID="txtRemarks" runat="server" MaxLength="500" placeholder="e.g Remarks" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <div class="border border-gray-200 rounded-lg p-3 mt-4">
                        <div class="font-semibold text-sm text-[#255C8C] mb-3 pb-2 border-b border-gray-100">Purchase Order Details</div>
                        <div class="border border-gray-200 rounded-md w-full overflow-x-auto">
                            <asp:ListView ID="ListView2" runat="server">
                                <LayoutTemplate>
                                    <table class="w-full text-sm bg-white whitespace-nowrap">
                                        <thead class="bg-slate-100 text-gray-600 uppercase text-xs border-b border-gray-200">
                                            <tr>
                                                <th class="px-3 py-2 text-left">#</th>
                                                <th class="px-3 py-2 text-left">Item Name</th>
                                                <th class="px-3 py-2 text-left">Unit</th>
                                                <th class="px-3 py-2 text-right">Approved Qty</th>
                                                <th class="px-3 py-2 text-right">Already PO</th>
                                                <th class="px-3 py-2 text-right">Balance</th>
                                                <th class="px-3 py-2 text-right">PO Qty</th>
                                                <th class="px-3 py-2 text-right">Rate</th>
                                                <th class="px-3 py-2 text-right">Amount</th>
                                                <th class="px-3 py-2 text-left">Remarks</th>
                                            </tr>
                                        </thead>
                                        <tbody><asp:PlaceHolder ID="itemPlaceholder" runat="server" /></tbody>
                                    </table>
                                </LayoutTemplate>
                                <ItemTemplate>
                                    <tr class="po-row border-b border-gray-100 hover:bg-gray-50" data-balance='<%# Eval("BalanceQty", "{0:0.####}") %>'>
                                        <td class="px-3 py-2"><%# Container.DataItemIndex + 1 %></td>
                                        <td class="px-3 py-2"><%#: Eval("ItemName") %></td>
                                        <td class="px-3 py-2"><%#: Eval("UnitName") %></td>
                                        <td class="px-3 py-2 text-right"><%#: Eval("ApprovedQty", "{0:N2}") %></td>
                                        <td class="px-3 py-2 text-right"><%#: Eval("PoQty", "{0:N2}") %></td>
                                        <td class="px-3 py-2 text-right"><%#: Eval("BalanceQty", "{0:N2}") %></td>
                                        <td class="px-3 py-2 text-right">
                                            <asp:HiddenField ID="hfItemId" runat="server" Value='<%# Eval("ItemId") %>' />
                                            <asp:TextBox ID="txtPoQty" runat="server" Text='<%# Eval("BalanceQty", "{0:0.####}") %>' CssClass="po-qty w-24 text-right border rounded outline-none border-amber-400 bg-amber-50 px-2 py-0.5 focus:border-[#255C8C]"></asp:TextBox>
                                        </td>
                                        <td class="px-3 py-2 text-right">
                                            <asp:TextBox ID="txtRate" runat="server" Text='<%# Eval("Rate", "{0:0.####}") %>' CssClass="po-rate w-24 text-right border rounded outline-none border-amber-400 bg-amber-50 px-2 py-0.5 focus:border-[#255C8C]"></asp:TextBox>
                                        </td>
                                        <td class="po-amt px-3 py-2 font-medium text-right">0.00</td>
                                        <td class="px-3 py-2">
                                            <asp:TextBox ID="txtItemRemarks" runat="server" MaxLength="200" CssClass="w-40 border rounded outline-none border-gray-300 px-2 py-0.5 focus:border-[#255C8C]"></asp:TextBox>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                                <EmptyDataTemplate><div class="bg-white text-center text-gray-500 py-4 text-sm">Select a requisition and press Load.</div></EmptyDataTemplate>
                            </asp:ListView>
                        </div>
                        <div class="text-right text-base font-semibold mt-3 pr-2 text-[#255C8C]">Grand Total: <span id="grandTotal">0.00</span></div>
                    </div>

                    <div class="flex justify-between items-center mt-6">
                        <asp:LinkButton ID="btnBack" runat="server" OnClick="btnBack_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded-md bg-[#6B7280] text-white px-4 py-2 shadow-sm hover:bg-[#4B5563] font-medium text-sm no-underline">
                            <i class="fa-solid fa-arrow-left"></i><span>Back</span>
                        </asp:LinkButton>
                        <asp:LinkButton ID="btnSave" runat="server" OnClick="btnSave_Click" OnClientClick="return validatePo() &amp;&amp; confirm('Create this Purchase Order?');" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded-md bg-[#2EB85C] text-white px-4 py-2 shadow-sm hover:bg-[#1E7E34] font-medium text-sm no-underline">
                            <i class="fa-solid fa-save"></i><span>Save PO</span>
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <%-- ========================= View / Cancel Purchase Order ============================ --%>
        <asp:Panel ID="pnlView" runat="server" Visible="false">
            <div class="max-w-[1320px] w-full m-auto rounded-lg shadow border border-gray-200">
                <div class="bg-gradient-to-r from-[#255C8C] to-[#3479b5] flex flex-wrap gap-2 justify-between items-center rounded-t-lg px-5 py-3">
                    <p class="text-xl font-semibold text-white"><asp:Label ID="lblViewTitle" runat="server" Text="Purchase Order"></asp:Label></p>
                    <div class="flex gap-2 no-print">
                        <button type="button" onclick="window.print();" class="flex gap-2 items-center bg-white/20 hover:bg-white/30 text-white px-3 py-2 rounded font-medium text-sm">
                            <i class="fa-solid fa-print"></i><span>Print</span>
                        </button>
                        <asp:LinkButton ID="btnBackTop2" runat="server" OnClick="btnBack_Click" CausesValidation="false" CssClass="flex gap-2 items-center bg-[#f0f0f0] hover:bg-[#cbd5e1] text-gray-700 px-3 py-2 rounded no-underline font-medium text-sm">
                            <i class="fa-solid fa-arrow-left text-gray-500"></i><span>Back To List</span>
                        </asp:LinkButton>
                    </div>
                </div>
                <div class="bg-white rounded-b-lg p-4">

                    <div class="border border-gray-200 rounded-lg p-3">
                        <div class="font-semibold text-sm text-[#255C8C] mb-3 pb-2 border-b border-gray-100">Master Information</div>
                        <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3 w-full">
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">PO No</label><div class="info-box"><asp:Label ID="lblVPoNo" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">PO Date</label><div class="info-box"><asp:Label ID="lblVPoDate" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Supplier</label><div class="info-box"><asp:Label ID="lblVSupplier" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Status</label><div class="info-box"><asp:Label ID="lblVStatus" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Requisition No</label><div class="info-box"><asp:Label ID="lblVReq" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Deliver To (Store)</label><div class="info-box"><asp:Label ID="lblVStore" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Currency</label><div class="info-box"><asp:Label ID="lblVCurrency" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Expected Delivery</label><div class="info-box"><asp:Label ID="lblVDelivery" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Payment Terms</label><div class="info-box"><asp:Label ID="lblVPayment" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Created By</label><div class="info-box"><asp:Label ID="lblVBy" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5 sm:col-span-2"><label class="text-sm font-medium">Remarks</label><div class="info-box"><asp:Label ID="lblVRemarks" runat="server"></asp:Label></div></div>
                        </div>
                    </div>

                    <div class="border border-gray-200 rounded-lg p-3 mt-4">
                        <div class="font-semibold text-sm text-[#255C8C] mb-3 pb-2 border-b border-gray-100">Purchase Order Details</div>
                        <div class="border border-gray-200 rounded-md w-full overflow-x-auto">
                            <asp:ListView ID="ListView3" runat="server">
                                <LayoutTemplate>
                                    <table class="w-full text-sm bg-white whitespace-nowrap">
                                        <thead class="bg-slate-100 text-gray-600 uppercase text-xs border-b border-gray-200">
                                            <tr>
                                                <th class="px-3 py-2 text-left">#</th>
                                                <th class="px-3 py-2 text-left">Item Name</th>
                                                <th class="px-3 py-2 text-left">Unit</th>
                                                <th class="px-3 py-2 text-right">PO Qty</th>
                                                <th class="px-3 py-2 text-right">Rate</th>
                                                <th class="px-3 py-2 text-right">Amount</th>
                                                <th class="px-3 py-2 text-right">Received</th>
                                                <th class="px-3 py-2 text-right">Balance</th>
                                                <th class="px-3 py-2 text-left">Remarks</th>
                                            </tr>
                                        </thead>
                                        <tbody><asp:PlaceHolder ID="itemPlaceholder" runat="server" /></tbody>
                                    </table>
                                </LayoutTemplate>
                                <ItemTemplate>
                                    <tr class="border-b border-gray-200">
                                        <td class="px-3 py-2"><%# Container.DataItemIndex + 1 %></td>
                                        <td class="px-3 py-2"><%#: Eval("ItemName") %></td>
                                        <td class="px-3 py-2"><%#: Eval("UnitName") %></td>
                                        <td class="px-3 py-2 text-right"><%#: Eval("PoQty", "{0:N2}") %></td>
                                        <td class="px-3 py-2 text-right"><%#: Eval("Rate", "{0:N2}") %></td>
                                        <td class="px-3 py-2 text-right"><%#: Eval("Amount", "{0:N2}") %></td>
                                        <td class="px-3 py-2 text-right"><%#: Eval("ReceivedQty", "{0:N2}") %></td>
                                        <td class="px-3 py-2 text-right"><%#: Eval("BalanceQty", "{0:N2}") %></td>
                                        <td class="px-3 py-2"><%#: Eval("Remarks") %></td>
                                    </tr>
                                </ItemTemplate>
                                <EmptyDataTemplate><div class="bg-white text-center text-gray-500 py-4 text-sm">No item found.</div></EmptyDataTemplate>
                            </asp:ListView>
                        </div>
                        <div class="text-right text-base font-semibold mt-3 pr-2 text-[#255C8C]">Grand Total: <asp:Label ID="lblVTotal" runat="server" Text="0.00"></asp:Label></div>
                    </div>

                    <div class="border border-gray-200 rounded-lg p-3 mt-4">
                        <div class="font-semibold text-sm text-[#255C8C] mb-3 pb-2 border-b border-gray-100">Goods Receive History</div>
                        <div class="border border-gray-200 rounded-md w-full overflow-x-auto">
                            <asp:ListView ID="lvGrn" runat="server">
                                <LayoutTemplate>
                                    <table class="w-full text-sm bg-white whitespace-nowrap">
                                        <thead class="bg-slate-100 text-gray-600 uppercase text-xs border-b border-gray-200">
                                            <tr>
                                                <th class="px-3 py-2 text-left">Receive No</th>
                                                <th class="px-3 py-2 text-left">Date</th>
                                                <th class="px-3 py-2 text-left">Challan</th>
                                                <th class="px-3 py-2 text-right">Total Qty</th>
                                                <th class="px-3 py-2 text-left">Received By</th>
                                                <th class="px-3 py-2 text-left">Status</th>
                                            </tr>
                                        </thead>
                                        <tbody><asp:PlaceHolder ID="itemPlaceholder" runat="server" /></tbody>
                                    </table>
                                </LayoutTemplate>
                                <ItemTemplate>
                                    <tr class="border-b border-gray-100">
                                        <td class="px-3 py-2"><%#: Eval("ReceiveNo") %></td>
                                        <td class="px-3 py-2"><%#: Eval("ReceiveDate", "{0:dd-MMM-yyyy}") %></td>
                                        <td class="px-3 py-2"><%#: Eval("ChallanNo") %></td>
                                        <td class="px-3 py-2 text-right"><%#: Eval("TotalQty", "{0:N2}") %></td>
                                        <td class="px-3 py-2"><%#: Eval("ReceivedBy") %></td>
                                        <td class="px-3 py-2"><span class='px-2 py-0.5 rounded-full text-xs font-medium <%# Convert.ToInt32(Eval("StatusId")) == 1 ? "bg-green-100 text-green-700" : "bg-red-100 text-red-700" %>'><%# Convert.ToInt32(Eval("StatusId")) == 1 ? "Received" : "Cancelled" %></span></td>
                                    </tr>
                                </ItemTemplate>
                                <EmptyDataTemplate><div class="bg-white text-center text-gray-500 py-4 text-sm">Nothing received against this PO yet.</div></EmptyDataTemplate>
                            </asp:ListView>
                        </div>
                    </div>

                    <asp:Panel ID="pnlCancelBox" runat="server" Visible="false" CssClass="no-print">
                        <div class="border border-gray-200 rounded-lg p-3 mt-4">
                            <div class="font-semibold text-sm text-[#255C8C] mb-3 pb-2 border-b border-gray-100">Cancel Purchase Order</div>
                            <div class="flex flex-col gap-0.5 w-full">
                                <label class="text-sm font-medium">Cancel Reason <span class="text-gray-400 font-normal">(আবশ্যক)</span></label>
                                <asp:TextBox ID="txtCancelRemarks" runat="server" MaxLength="500" placeholder="e.g Reason" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                            </div>
                        </div>
                    </asp:Panel>

                    <div class="flex justify-between items-center mt-6 no-print">
                        <asp:LinkButton ID="btnBack2" runat="server" OnClick="btnBack_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded-md bg-[#6B7280] text-white px-4 py-2 shadow-sm hover:bg-[#4B5563] font-medium text-sm no-underline">
                            <i class="fa-solid fa-arrow-left"></i><span>Back</span>
                        </asp:LinkButton>
                        <asp:LinkButton ID="btnCancelPo" runat="server" Visible="false" OnClick="btnCancelPo_Click" OnClientClick="return confirm('Cancel this Purchase Order?');" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded-md bg-[#DC2626] text-white px-4 py-2 shadow-sm hover:bg-[#B91C1C] font-medium text-sm no-underline">
                            <i class="fa-solid fa-ban"></i><span>Cancel PO</span>
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/tom-select@2.3.1/dist/js/tom-select.complete.min.js"></script>
    <script>
document.querySelectorAll('select.searchable').forEach(function (el) {
    new TomSelect(el, { create: false, allowEmptyOption: true, maxOptions: null, sortField: null });
});

// Amount ও Grand Total লাইভ হিসাব (সার্ভারে Save এর সময় আবার যাচাই হয়)
function num(v) { return parseFloat(String(v).replace(/,/g, '')) || 0; }
function money(v) { return v.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 }); }

function recalc() {
    var total = 0;
    document.querySelectorAll('tr.po-row').forEach(function (tr) {
        var qty = tr.querySelector('.po-qty'), rate = tr.querySelector('.po-rate');
        var q = num(qty.value), r = num(rate.value), a = q * r;
        qty.classList.toggle('bad', q < 0 || q > num(tr.getAttribute('data-balance')));
        rate.classList.toggle('bad', q > 0 && r <= 0);
        tr.querySelector('.po-amt').textContent = money(a);
        total += a;
    });
    var g = document.getElementById('grandTotal');
    if (g) g.textContent = money(total);
}

function validatePo() {
    var rows = Array.prototype.slice.call(document.querySelectorAll('tr.po-row'));
    if (!rows.length) { alert('Select a requisition and press Load.'); return false; }
    recalc();
    if (document.querySelector('tr.po-row .bad')) { alert('লাল চিহ্নিত Qty / Rate ঠিক করুন (Qty, Balance এর বেশি হবে না; Rate 0 এর বেশি হতে হবে)।'); return false; }
    if (!rows.some(function (tr) { return num(tr.querySelector('.po-qty').value) > 0; })) { alert('Enter PO Qty for at least one item.'); return false; }
    return true;
}

document.addEventListener('input', function (e) {
    if (e.target.classList && (e.target.classList.contains('po-qty') || e.target.classList.contains('po-rate'))) recalc();
});
// Grid এ Enter চাপলে ভুল করে পেজ Submit হবে না
document.addEventListener('keydown', function (e) {
    if (e.key === 'Enter' && e.target.closest && e.target.closest('tr.po-row')) e.preventDefault();
});
recalc();
</script>
</body>
</html>
