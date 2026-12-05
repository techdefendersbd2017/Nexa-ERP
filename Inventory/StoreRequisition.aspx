<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StoreRequisition.aspx.cs" Inherits="Nexa_ERP.Inventory.StoreRequisition" MaintainScrollPositionOnPostBack="true" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Store Requisition</title>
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

        <asp:HiddenField ID="hfReqId" runat="server" />

        <div class="max-w-[1320px] w-full m-auto mb-3 no-print">
            <asp:Panel ID="pnlWho" runat="server" CssClass="flex items-center gap-2 rounded border px-3 py-2 text-sm bg-blue-50 border-blue-200 text-blue-800">
                <i class="fa-solid fa-boxes-stacked"></i>
                <asp:Label ID="lblWho" runat="server"></asp:Label>
            </asp:Panel>
        </div>

        <%-- ========================= List page : Dashboard + Requisition List ============================ --%>
        <asp:Panel ID="pnlList" runat="server" DefaultButton="btnSearch">

            <div class="max-w-[1320px] w-full m-auto mb-4 no-print">
                <div class="grid grid-cols-2 md:grid-cols-6 gap-2">
                    <div class="bg-white rounded-lg border border-gray-200 border-l-4 border-l-gray-400 p-3 text-center shadow-sm"><div class="text-xs text-gray-500">Draft</div><div class="text-xl font-semibold text-gray-700"><asp:Literal ID="litDraft" runat="server" Text="0" /></div></div>
                    <div class="bg-white rounded-lg border border-gray-200 border-l-4 border-l-amber-500 p-3 text-center shadow-sm"><div class="text-xs text-gray-500">Pending</div><div class="text-xl font-semibold text-amber-600"><asp:Literal ID="litPending" runat="server" Text="0" /></div></div>
                    <div class="bg-white rounded-lg border border-gray-200 border-l-4 border-l-sky-500 p-3 text-center shadow-sm"><div class="text-xs text-gray-500">Approved</div><div class="text-xl font-semibold text-sky-600"><asp:Literal ID="litApproved" runat="server" Text="0" /></div></div>
                    <div class="bg-white rounded-lg border border-gray-200 border-l-4 border-l-green-500 p-3 text-center shadow-sm"><div class="text-xs text-gray-500">Issued</div><div class="text-xl font-semibold text-green-600"><asp:Literal ID="litIssued" runat="server" Text="0" /></div></div>
                    <div class="bg-white rounded-lg border border-gray-200 border-l-4 border-l-slate-700 p-3 text-center shadow-sm"><div class="text-xs text-gray-500">Completed</div><div class="text-xl font-semibold text-slate-700"><asp:Literal ID="litCompleted" runat="server" Text="0" /></div></div>
                    <div class="bg-white rounded-lg border border-gray-200 border-l-4 border-l-[#255C8C] p-3 text-center shadow-sm"><div class="text-xs text-gray-500">Total Value</div><div class="text-xl font-semibold text-[#255C8C]"><asp:Literal ID="litTotalValue" runat="server" Text="0.00" /></div></div>
                </div>
            </div>

            <div class="max-w-[1320px] w-full m-auto rounded-lg shadow border border-gray-200">
                <div class="bg-gradient-to-r from-[#255C8C] to-[#3479b5] flex flex-wrap gap-2 justify-between items-center rounded-t-lg px-5 py-3">
                    <p class="text-xl font-semibold text-white">Store Requisition List</p>
                    <asp:LinkButton ID="btnNew" runat="server" OnClick="btnNew_Click" CausesValidation="false" CssClass="flex gap-1.5 items-center bg-[#16A34A] hover:bg-[#15803D] text-white px-3 py-2 rounded shadow-md font-medium text-sm no-underline justify-center">
                        <i class="fa-solid fa-plus text-xs"></i><span>Add New</span>
                    </asp:LinkButton>
                </div>
                <div class="bg-white rounded-b-lg p-4">

                    <div class="grid grid-cols-12 gap-3 border border-gray-200 bg-slate-50/60 rounded-lg p-3">
                        <div class="col-span-12 grid grid-cols-1 md:grid-cols-3 gap-3 w-full">
                            <div class="flex flex-col gap-0.5 w-full">
                                <label class="text-sm font-medium">Requisition No</label>
                                <asp:TextBox ID="txtSearchReqNo" runat="server" MaxLength="30" placeholder="e.g REQ-2026-0001" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                            </div>
                            <div class="flex flex-col gap-0.5 w-full">
                                <label class="text-sm font-medium">Category</label>
                                <asp:DropDownList ID="ddlSearchCategory" runat="server" CssClass="searchable w-full">
                                    <asp:ListItem Value="" Selected="True">--All Category--</asp:ListItem>
                                    <asp:ListItem Value="GIR">General Internal Requisition</asp:ListItem>
                                    <asp:ListItem Value="PMR">Production Material Requisition</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="flex flex-col gap-0.5 w-full">
                                <label class="text-sm font-medium">Status</label>
                                <asp:DropDownList ID="ddlSearchStatus" runat="server" CssClass="searchable w-full">
                                    <asp:ListItem Value="" Selected="True">--All Status--</asp:ListItem>
                                    <asp:ListItem Value="Draft">Draft</asp:ListItem>
                                    <asp:ListItem Value="Pending">Pending</asp:ListItem>
                                    <asp:ListItem Value="Approved">Approved</asp:ListItem>
                                    <asp:ListItem Value="Issued">Issued</asp:ListItem>
                                    <asp:ListItem Value="Completed">Completed</asp:ListItem>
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
                        <div class="font-semibold text-sm text-[#255C8C] mb-3 pb-2 border-b border-gray-100">Requisition List</div>
                        <div class="border border-gray-200 rounded-md w-full overflow-x-auto">
                            <asp:ListView ID="lvList" runat="server" OnItemCommand="lvList_ItemCommand">
                                <LayoutTemplate>
                                    <table class="w-full text-sm bg-white whitespace-nowrap">
                                        <thead class="bg-slate-100 text-gray-600 uppercase text-xs border-b border-gray-200">
                                            <tr>
                                                <th class="px-3 py-2 text-left">Req No</th>
                                                <th class="px-3 py-2 text-left">Date</th>
                                                <th class="px-3 py-2 text-left">Category</th>
                                                <th class="px-3 py-2 text-left">Issuing Store</th>
                                                <th class="px-3 py-2 text-left">Receiving Store</th>
                                                <th class="px-3 py-2 text-left">Required Date</th>
                                                <th class="px-3 py-2 text-center">Items</th>
                                                <th class="px-3 py-2 text-right">Total Qty</th>
                                                <th class="px-3 py-2 text-right">Total Value</th>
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
                                        <td class="px-3 py-2 font-medium"><%#: Eval("ReqNo") %></td>
                                        <td class="px-3 py-2"><%#: Eval("ReqDate", "{0:dd-MMM-yyyy}") %></td>
                                        <td class="px-3 py-2"><%#: Eval("ReqCategory") %></td>
                                        <td class="px-3 py-2"><%#: Eval("IssuingStoreName") %></td>
                                        <td class="px-3 py-2"><%#: Eval("ReceivingStoreName") %></td>
                                        <td class="px-3 py-2"><%#: Eval("RequiredDate", "{0:dd-MMM-yyyy}") %></td>
                                        <td class="px-3 py-2 text-center"><%#: Eval("TotalItems") %></td>
                                        <td class="px-3 py-2 text-right"><%#: Eval("TotalQty", "{0:N2}") %></td>
                                        <td class="px-3 py-2 text-right"><%#: Eval("TotalValue", "{0:N2}") %></td>
                                        <td class="px-3 py-2"><%#: Eval("CreatedBy") %></td>
                                        <td class="px-3 py-2"><span class='px-2 py-0.5 rounded-full text-xs font-medium <%# GetStatusBadge(Eval("StatusText")) %>'><%#: Eval("StatusText") %></span></td>
                                        <td class="px-3 py-2 text-center">
                                            <asp:LinkButton ID="lnkView" runat="server" CommandName="ViewReq" CommandArgument='<%# Eval("ReqId") %>' CausesValidation="false" ToolTip="View" CssClass="inline-flex w-8 h-8 items-center justify-center rounded-md text-[#255C8C] hover:bg-blue-100 no-underline"><i class="fa-solid fa-eye"></i></asp:LinkButton>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                                <EmptyDataTemplate><div class="bg-white text-center text-gray-500 py-4 text-sm">No requisition found.</div></EmptyDataTemplate>
                            </asp:ListView>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <%-- ========================= New Store Requisition ============================ --%>
        <asp:Panel ID="pnlNew" runat="server" Visible="false">
            <div class="max-w-[1320px] w-full m-auto rounded-lg shadow border border-gray-200">
                <div class="bg-gradient-to-r from-[#255C8C] to-[#3479b5] flex flex-wrap gap-2 justify-between items-center rounded-t-lg px-5 py-3">
                    <p class="text-xl font-semibold text-white">New Store Requisition</p>
                    <asp:LinkButton ID="btnBackTop" runat="server" OnClick="btnBack_Click" CausesValidation="false" CssClass="flex gap-2 items-center bg-[#f0f0f0] hover:bg-[#cbd5e1] text-gray-700 px-3 py-2 rounded no-underline font-medium text-sm">
                        <i class="fa-solid fa-arrow-left text-gray-500"></i><span>Back To List</span>
                    </asp:LinkButton>
                </div>
                <div class="bg-white rounded-b-lg p-4">

                    <%-- Master Information --%>
                    <div class="border border-gray-200 rounded-lg p-3">
                        <div class="font-semibold text-sm text-[#255C8C] mb-3 pb-2 border-b border-gray-100">Master Information</div>
                        <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3 w-full">
                            <div class="flex flex-col gap-0.5">
                                <label class="text-sm font-medium">Requisition Category <span class="text-red-500">*</span></label>
                                <asp:DropDownList ID="ddlCategory" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged" CssClass="searchable w-full">
                                    <asp:ListItem Value="GIR" Selected="True">General Internal Requisition</asp:ListItem>
                                    <asp:ListItem Value="PMR">Production Material Requisition</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="flex flex-col gap-0.5">
                                <label class="text-sm font-medium">Company <span class="text-red-500">*</span></label>
                                <asp:DropDownList ID="ddlCompany" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlCompany_SelectedIndexChanged" CssClass="searchable w-full"></asp:DropDownList>
                            </div>
                            <div class="flex flex-col gap-0.5">
                                <label class="text-sm font-medium">Branch</label>
                                <asp:DropDownList ID="ddlBranch" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlBranch_SelectedIndexChanged" CssClass="searchable w-full"></asp:DropDownList>
                            </div>
                            <div class="flex flex-col gap-0.5">
                                <label class="text-sm font-medium">Building</label>
                                <asp:DropDownList ID="ddlBuilding" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlBuilding_SelectedIndexChanged" CssClass="searchable w-full"></asp:DropDownList>
                            </div>
                            <div class="flex flex-col gap-0.5">
                                <label class="text-sm font-medium">Floor</label>
                                <asp:DropDownList ID="ddlFloor" runat="server" CssClass="searchable w-full"></asp:DropDownList>
                            </div>
                            <div class="flex flex-col gap-0.5">
                                <label class="text-sm font-medium">Cost Center <span class="text-red-500">*</span></label>
                                <asp:DropDownList ID="ddlCostCenter" runat="server" CssClass="searchable w-full"></asp:DropDownList>
                            </div>
                            <div class="flex flex-col gap-0.5">
                                <label class="text-sm font-medium">Issuing Store <span class="text-red-500">*</span></label>
                                <asp:DropDownList ID="ddlIssuingStore" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlIssuingStore_SelectedIndexChanged" CssClass="searchable w-full"></asp:DropDownList>
                            </div>
                            <div class="flex flex-col gap-0.5">
                                <label class="text-sm font-medium">Receiving Store <span class="text-red-500">*</span></label>
                                <asp:DropDownList ID="ddlReceivingStore" runat="server" CssClass="searchable w-full"></asp:DropDownList>
                            </div>
                            <div class="flex flex-col gap-0.5">
                                <label class="text-sm font-medium">Requisition No</label>
                                <div class="info-box text-gray-500">Auto generated on save</div>
                            </div>
                            <div class="flex flex-col gap-0.5">
                                <label class="text-sm font-medium">Requisition Date</label>
                                <asp:TextBox ID="txtReqDate" runat="server" TextMode="Date" ReadOnly="true" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 bg-slate-50 shadow-sm"></asp:TextBox>
                            </div>
                            <div class="flex flex-col gap-0.5">
                                <label class="text-sm font-medium">Required Date <span class="text-red-500">*</span></label>
                                <asp:TextBox ID="txtRequiredDate" runat="server" TextMode="Date" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                            </div>
                            <div class="flex flex-col gap-0.5 sm:col-span-2 lg:col-span-4">
                                <label class="text-sm font-medium">Remarks / Reason for Requisition</label>
                                <asp:TextBox ID="txtRemarks" runat="server" MaxLength="500" placeholder="Why is this requisition being raised?" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                            </div>
                        </div>
                    </div>

                    <%-- Production reference (শুধু PMR এ) --%>
                    <asp:Panel ID="pnlProd" runat="server" Visible="false">
                        <div class="border border-green-300 rounded-lg p-3 mt-4">
                            <div class="font-semibold text-sm text-green-700 mb-3 pb-2 border-b border-green-100"><i class="fa-solid fa-shirt mr-1"></i>Garments Production &amp; Style Reference</div>
                            <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-3 w-full">
                                <div class="flex flex-col gap-0.5">
                                    <label class="text-sm font-medium">Customer <span class="text-red-500">*</span></label>
                                    <asp:DropDownList ID="ddlCustomer" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlCustomer_SelectedIndexChanged" CssClass="searchable w-full"></asp:DropDownList>
                                </div>
                                <div class="flex flex-col gap-0.5">
                                    <label class="text-sm font-medium">WO Receive Ref No <span class="text-red-500">*</span></label>
                                    <asp:DropDownList ID="ddlWOReceiveRef" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlWOReceiveRef_SelectedIndexChanged" CssClass="searchable w-full"></asp:DropDownList>
                                </div>
                                <div class="flex flex-col gap-0.5">
                                    <label class="text-sm font-medium">Work Order No <span class="text-red-500">*</span></label>
                                    <asp:DropDownList ID="ddlWorkOrder" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlWorkOrder_SelectedIndexChanged" CssClass="searchable w-full"></asp:DropDownList>
                                </div>
                                <div class="flex flex-col gap-0.5">
                                    <label class="text-sm font-medium">Style Item <span class="text-red-500">*</span></label>
                                    <asp:DropDownList ID="ddlWoItem" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlWoItem_SelectedIndexChanged" CssClass="searchable w-full"></asp:DropDownList>
                                </div>
                                <div class="flex flex-col gap-0.5">
                                    <label class="text-sm font-medium">Order Quantity</label>
                                    <div class="info-box"><asp:Label ID="lblOrderQty" runat="server"></asp:Label></div>
                                </div>
                            </div>
                        </div>
                    </asp:Panel>

                    <%-- Item select + Stock check --%>
                    <div class="border border-gray-200 rounded-lg p-3 mt-4">
                        <div class="font-semibold text-sm text-[#255C8C] mb-3 pb-2 border-b border-gray-100">Add Item (Stock is checked against the Issuing Store)</div>
                        <div class="grid grid-cols-1 md:grid-cols-4 gap-3 w-full">
                            <div class="flex flex-col gap-0.5 md:col-span-2">
                                <label class="text-sm font-medium">Item</label>
                                <asp:DropDownList ID="ddlItem" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlItem_SelectedIndexChanged" CssClass="searchable w-full">
                                    <asp:ListItem Value="" Selected="True">--Select Issuing Store first--</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="flex flex-col gap-0.5">
                                <label class="text-sm font-medium">Stock Status</label>
                                <div class="info-box"><asp:Label ID="lblStockInfo" runat="server" Text="Select an item to see stock."></asp:Label></div>
                            </div>
                            <div class="flex items-end">
                                <asp:LinkButton ID="btnAddItem" runat="server" OnClick="btnAddItem_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded-md bg-[#4F46E5] text-white px-4 py-2 shadow-sm hover:bg-[#4338CA] font-medium text-sm no-underline justify-center">
                                    <i class="fa-solid fa-plus text-xs"></i><span>Add Item</span>
                                </asp:LinkButton>
                            </div>
                        </div>
                    </div>

                    <%-- Requisition Item Grid --%>
                    <div class="border border-gray-200 rounded-lg p-3 mt-4">
                        <div class="font-semibold text-sm text-[#255C8C] mb-3 pb-2 border-b border-gray-100">Requisition Items</div>
                        <div class="border border-gray-200 rounded-md w-full overflow-x-auto">
                            <asp:ListView ID="lvLines" runat="server" OnItemCommand="lvLines_ItemCommand">
                                <LayoutTemplate>
                                    <table class="w-full text-sm bg-white whitespace-nowrap">
                                        <thead class="bg-slate-100 text-gray-600 uppercase text-xs border-b border-gray-200">
                                            <tr>
                                                <th class="px-3 py-2 text-left">#</th>
                                                <th class="px-3 py-2 text-left">Item Name</th>
                                                <th class="px-3 py-2 text-left">Unit</th>
                                                <th class="px-3 py-2 text-right">Available Stock</th>
                                                <th class="px-3 py-2 text-right">Req. Qty</th>
                                                <th class="px-3 py-2 text-right">Balance After</th>
                                                <th class="px-3 py-2 text-right">Unit Rate</th>
                                                <th class="px-3 py-2 text-right">Total Value</th>
                                                <th class="px-3 py-2 text-left">Remarks</th>
                                                <th class="px-3 py-2 text-center">Action</th>
                                            </tr>
                                        </thead>
                                        <tbody><asp:PlaceHolder ID="itemPlaceholder" runat="server" /></tbody>
                                    </table>
                                </LayoutTemplate>
                                <ItemTemplate>
                                    <tr class="sr-row border-b border-gray-100 hover:bg-gray-50" data-stock='<%# Eval("Stock", "{0:0.####}") %>' data-rate='<%# Eval("Rate", "{0:0.####}") %>'>
                                        <td class="px-3 py-2"><%# Container.DataItemIndex + 1 %></td>
                                        <td class="px-3 py-2"><%#: Eval("ItemName") %></td>
                                        <td class="px-3 py-2"><%#: Eval("UnitName") %></td>
                                        <td class="px-3 py-2 text-right"><%#: Eval("Stock", "{0:N2}") %></td>
                                        <td class="px-3 py-2 text-right">
                                            <asp:TextBox ID="txtReqQty" runat="server" Text='<%# Eval("Qty", "{0:0.####}") %>' CssClass="sr-qty w-24 text-right border rounded outline-none border-amber-400 bg-amber-50 px-2 py-0.5 focus:border-[#255C8C]"></asp:TextBox>
                                        </td>
                                        <td class="sr-bal px-3 py-2 text-right">0.00</td>
                                        <td class="px-3 py-2 text-right"><%#: Eval("Rate", "{0:N2}") %></td>
                                        <td class="sr-amt px-3 py-2 font-medium text-right">0.00</td>
                                        <td class="px-3 py-2">
                                            <asp:TextBox ID="txtLineRemarks" runat="server" Text='<%# Eval("Remarks") %>' MaxLength="200" CssClass="w-40 border rounded outline-none border-gray-300 px-2 py-0.5 focus:border-[#255C8C]"></asp:TextBox>
                                        </td>
                                        <td class="px-3 py-2 text-center">
                                            <asp:LinkButton ID="lnkRemove" runat="server" CommandName="RemoveLine" CommandArgument='<%# Container.DataItemIndex %>' CausesValidation="false" ToolTip="Remove" CssClass="inline-flex w-8 h-8 items-center justify-center rounded-md text-red-600 hover:bg-red-100 no-underline"><i class="fa-solid fa-trash"></i></asp:LinkButton>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                                <EmptyDataTemplate><div class="bg-white text-center text-gray-500 py-4 text-sm">Select an item and press Add Item. Items with no stock cannot be added.</div></EmptyDataTemplate>
                            </asp:ListView>
                        </div>
                        <div class="text-right text-base font-semibold mt-3 pr-2 text-[#255C8C]">Grand Total: <span id="grandTotal">0.00</span></div>
                    </div>

                    <div class="flex justify-between items-center mt-6">
                        <asp:LinkButton ID="btnBack" runat="server" OnClick="btnBack_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded-md bg-[#6B7280] text-white px-4 py-2 shadow-sm hover:bg-[#4B5563] font-medium text-sm no-underline">
                            <i class="fa-solid fa-arrow-left"></i><span>Back</span>
                        </asp:LinkButton>
                        <div class="flex gap-2">
                            <asp:LinkButton ID="btnSaveDraft" runat="server" OnClick="btnSaveDraft_Click" OnClientClick="return validateSr();" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded-md bg-[#475569] text-white px-4 py-2 shadow-sm hover:bg-[#334155] font-medium text-sm no-underline">
                                <i class="fa-regular fa-floppy-disk"></i><span>Save Draft</span>
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" OnClientClick="return validateSr() &amp;&amp; confirm('Confirm and submit this requisition for approval?');" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded-md bg-[#2EB85C] text-white px-4 py-2 shadow-sm hover:bg-[#1E7E34] font-medium text-sm no-underline">
                                <i class="fa-solid fa-paper-plane"></i><span>Confirm &amp; Submit</span>
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <%-- ========================= View / Cancel ============================ --%>
        <asp:Panel ID="pnlView" runat="server" Visible="false">
            <div class="max-w-[1320px] w-full m-auto rounded-lg shadow border border-gray-200">
                <div class="bg-gradient-to-r from-[#255C8C] to-[#3479b5] flex flex-wrap gap-2 justify-between items-center rounded-t-lg px-5 py-3">
                    <p class="text-xl font-semibold text-white"><asp:Label ID="lblViewTitle" runat="server" Text="Store Requisition"></asp:Label></p>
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
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Requisition No</label><div class="info-box"><asp:Label ID="lblVReqNo" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Date</label><div class="info-box"><asp:Label ID="lblVDate" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Category</label><div class="info-box"><asp:Label ID="lblVCategory" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Status</label><div class="info-box"><asp:Label ID="lblVStatus" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Company / Branch</label><div class="info-box"><asp:Label ID="lblVBranch" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Cost Center</label><div class="info-box"><asp:Label ID="lblVCostCenter" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Issuing Store</label><div class="info-box"><asp:Label ID="lblVIssuing" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Receiving Store</label><div class="info-box"><asp:Label ID="lblVReceiving" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Required Date</label><div class="info-box"><asp:Label ID="lblVRequired" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Created By</label><div class="info-box"><asp:Label ID="lblVBy" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5 sm:col-span-2"><label class="text-sm font-medium">Remarks</label><div class="info-box"><asp:Label ID="lblVRemarks" runat="server"></asp:Label></div></div>
                        </div>
                    </div>

                    <div class="border border-gray-200 rounded-lg p-3 mt-4">
                        <div class="font-semibold text-sm text-[#255C8C] mb-3 pb-2 border-b border-gray-100">Requisition Items</div>
                        <div class="border border-gray-200 rounded-md w-full overflow-x-auto">
                            <asp:ListView ID="lvView" runat="server">
                                <LayoutTemplate>
                                    <table class="w-full text-sm bg-white whitespace-nowrap">
                                        <thead class="bg-slate-100 text-gray-600 uppercase text-xs border-b border-gray-200">
                                            <tr>
                                                <th class="px-3 py-2 text-left">#</th>
                                                <th class="px-3 py-2 text-left">Item Name</th>
                                                <th class="px-3 py-2 text-left">Unit</th>
                                                <th class="px-3 py-2 text-right">Req. Qty</th>
                                                <th class="px-3 py-2 text-right">Unit Rate</th>
                                                <th class="px-3 py-2 text-right">Total Value</th>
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
                                        <td class="px-3 py-2 text-right"><%#: Eval("ReqQty", "{0:N2}") %></td>
                                        <td class="px-3 py-2 text-right"><%#: Eval("Rate", "{0:N2}") %></td>
                                        <td class="px-3 py-2 text-right"><%#: Eval("Amount", "{0:N2}") %></td>
                                        <td class="px-3 py-2"><%#: Eval("Remarks") %></td>
                                    </tr>
                                </ItemTemplate>
                                <EmptyDataTemplate><div class="bg-white text-center text-gray-500 py-4 text-sm">No item found.</div></EmptyDataTemplate>
                            </asp:ListView>
                        </div>
                        <div class="text-right text-base font-semibold mt-3 pr-2 text-[#255C8C]">Grand Total: <asp:Label ID="lblVTotal" runat="server" Text="0.00"></asp:Label></div>
                    </div>

                    <asp:Panel ID="pnlCancelBox" runat="server" Visible="false" CssClass="no-print">
                        <div class="border border-gray-200 rounded-lg p-3 mt-4">
                            <div class="font-semibold text-sm text-[#255C8C] mb-3 pb-2 border-b border-gray-100">Cancel Requisition</div>
                            <div class="flex flex-col gap-0.5 w-full">
                                <label class="text-sm font-medium">Cancel Reason <span class="text-red-500">*</span></label>
                                <asp:TextBox ID="txtCancelRemarks" runat="server" MaxLength="500" placeholder="e.g Reason" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                            </div>
                        </div>
                    </asp:Panel>

                    <div class="flex justify-between items-center mt-6 no-print">
                        <asp:LinkButton ID="btnBack2" runat="server" OnClick="btnBack_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded-md bg-[#6B7280] text-white px-4 py-2 shadow-sm hover:bg-[#4B5563] font-medium text-sm no-underline">
                            <i class="fa-solid fa-arrow-left"></i><span>Back</span>
                        </asp:LinkButton>
                        <asp:LinkButton ID="btnCancelReq" runat="server" Visible="false" OnClick="btnCancelReq_Click" OnClientClick="return confirm('Cancel this requisition?');" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded-md bg-[#DC2626] text-white px-4 py-2 shadow-sm hover:bg-[#B91C1C] font-medium text-sm no-underline">
                            <i class="fa-solid fa-ban"></i><span>Cancel Requisition</span>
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

function num(v) { return parseFloat(String(v).replace(/,/g, '')) || 0; }
function money(v) { return v.toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 }); }

// Balance, Value ও Grand Total লাইভ হিসাব (সার্ভারে Save এর সময় Stock আবার যাচাই হয়)
function recalc() {
    var total = 0;
    document.querySelectorAll('tr.sr-row').forEach(function (tr) {
        var qtyEl = tr.querySelector('.sr-qty');
        var stock = num(tr.getAttribute('data-stock')), rate = num(tr.getAttribute('data-rate'));
        var q = num(qtyEl.value), bal = stock - q;
        qtyEl.classList.toggle('bad', q <= 0 || q > stock);
        var balCell = tr.querySelector('.sr-bal');
        balCell.textContent = money(bal);
        balCell.classList.toggle('text-red-600', bal < 0);
        var a = q * rate;
        tr.querySelector('.sr-amt').textContent = money(a);
        total += a;
    });
    var g = document.getElementById('grandTotal');
    if (g) g.textContent = money(total);
}

function validateSr() {
    var rows = Array.prototype.slice.call(document.querySelectorAll('tr.sr-row'));
    if (!rows.length) { alert('Add at least one item to the requisition.'); return false; }
    recalc();
    if (document.querySelector('tr.sr-row .bad')) { alert('Fix the red Qty: it must be greater than 0 and not more than the Available Stock.'); return false; }
    return true;
}

document.addEventListener('input', function (e) {
    if (e.target.classList && e.target.classList.contains('sr-qty')) recalc();
});
// Grid এ Enter চাপলে ভুল করে পেজ Submit হবে না
document.addEventListener('keydown', function (e) {
    if (e.key === 'Enter' && e.target.closest && e.target.closest('tr.sr-row')) e.preventDefault();
});
recalc();
</script>
</body>
</html>
