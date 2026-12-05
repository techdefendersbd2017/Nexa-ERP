<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="purchaseRequisition.aspx.cs" Inherits="Nexa_ERP.Procurement.purchaseRequisition" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Purchase Requisition</title>
    <!-- tailwind css link -->
    <script src="https://cdn.tailwindcss.com"></script>
    <!-- icon link -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/7.3.1/css/all.min.css" />
    <!-- Tom Select (Searchable Dropdown) -->
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/tom-select@2.3.1/dist/css/tom-select.default.min.css" />

    <style>
        #Requisition {
            display: none !important;
        }

            #Requisition.active {
                display: block !important;
            }

        #Requisition-list {
            display: block !important;
        }

            #Requisition-list.active {
                display: none !important;
            }

        /* ---- Searchable dropdown কে অন্য input এর মতো দেখানোর জন্য ---- */
        .ts-wrapper.single .ts-control {
            padding: 4px 8px;
            border: 1px solid #d1d5db;
            border-radius: 0.25rem;
            box-shadow: 0 1px 2px 0 rgb(0 0 0 / 0.05);
            background-image: none;
            min-height: 34px;
        }

        .ts-wrapper.focus .ts-control {
            border-color: #255C8C;
            box-shadow: 0 1px 2px 0 rgb(0 0 0 / 0.05);
        }

        .ts-dropdown {
            border-radius: 0.25rem;
            z-index: 50;
        }

            .ts-dropdown .active {
                background-color: #255C8C;
                color: #fff;
            }

        .req-row { user-select: none; }

        /* readonly ফিল্ড */
        input[readonly] {
            background-color: #f3f4f6;
            cursor: not-allowed;
        }
    </style>

</head>
<body>
    <form id="form1" runat="server" class="min-h-screen p-2 mt-2">


        <%-- ========================= purchase requisition list open ============================ --%>
        <div class="max-w-[1320px] w-full m-auto rounded-lg border" id="Requisition-list">

            <div class="bg-[#255C8C] flex justify-between items-center rounded-t-lg px-4 py-2">
                <div class="text-white">
                    <p class="text-xl mb-1 font-medium">Purchase Requisition List</p>
                </div>
                <!-- Green Add New Button -->
                <asp:LinkButton ID="lnkAddNew" runat="server" CssClass="flex gap-1.5 items-center bg-[#16A34A] hover:bg-[#15803D] text-white transition-all duration-200 px-3 py-2 rounded cursor-pointer shadow-md font-medium text-sm no-underline justify-center ">
                    <i class="fa-solid fa-plus text-xs"></i>
                    <span>Add New</span>
                </asp:LinkButton>
            </div>

            <div class="bg-[#ffffff] shadow-xl rounded-b-lg p-4">
                <asp:HiddenField ID="HiddenField1" runat="server" />

                <%-- main container --%>
                <div class="bg-[#FBFCFE] w-full">

                    <fieldset class="grid grid-cols-12 gap-x-3 gap-y-2 border border-gray-400 rounded p-2">

                        <div class="col-span-12 flex flex-col">

                            <div class="grid grid-cols-3 gap-x-3 gap-y-2 w-full">

                                <div class="flex flex-col gap-0.5 w-full">
                                    <label class="text-sm font-medium">Branch</label>
                                    <asp:DropDownList ID="ddlSearchBranch" runat="server" CssClass="searchable w-full">
                                        <asp:ListItem Value="" Selected="True">--Select Branch--</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="flex flex-col gap-0.5 w-full">
                                    <label class="text-sm font-medium">Requisition No</label>
                                    <asp:TextBox ID="txtSearchRequisitionNo" placeholder="e.g Requisition No" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out"></asp:TextBox>
                                </div>
                                <div class="flex flex-col gap-0.5 w-full">
                                    <label class="text-sm font-medium">Requisition Status</label>
                                    <asp:DropDownList ID="ddlRequisitionStatus" runat="server" CssClass="searchable w-full">
                                        <asp:ListItem Value="" Selected="True">--Select Req. Status--</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="flex flex-col gap-0.5 w-full">
                                    <label class="text-sm font-medium">From</label>
                                    <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out"></asp:TextBox>
                                </div>
                                <div class="flex flex-col gap-0.5 w-full">
                                    <label class="text-sm font-medium">To</label>
                                    <asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out"></asp:TextBox>
                                </div>
                                <!-- Search Button -->
                                <div class="flex items-end">
                                    <asp:LinkButton ID="btnSearch" runat="server" OnClick="btnSearch_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#4F46E5] text-white px-4 py-1.5 shadow-sm hover:bg-[#4338CA] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                                        <i class="fa-solid fa-magnifying-glass text-xs"></i>
                                        <span>Search</span>
                                    </asp:LinkButton>
                                </div>
                            </div>
                        </div>
                    </fieldset>

                </div>

                <%-- ========== Requisition List ============ --%>
                <fieldset class="border border-gray-400 rounded p-2 mt-6">
                    <div class="">
                        <div class="border border-gray-400 bg-gray-300 rounded w-full h-full  overflow-y-auto overflow-x-auto pt-6">

                            <asp:ListView ID="ListView1" runat="server" OnItemCommand="ListView1_ItemCommand">
                                <LayoutTemplate>
                                    <table class="w-full text-sm bg-white">
                                        <thead class="bg-[#255C8C] text-white">
                                            <tr>
                                                <th class="px-2 py-1.5 text-left">Req. No</th>
                                                <th class="px-2 py-1.5 text-left">Date</th>
                                                <th class="px-2 py-1.5 text-left">Branch</th>
                                                <th class="px-2 py-1.5 text-left">Department</th>
                                                <th class="px-2 py-1.5 text-left">Type</th>
                                                <th class="px-2 py-1.5 text-left">Store</th>
                                                <th class="px-2 py-1.5 text-left">Purchase</th>
                                                <th class="px-2 py-1.5 text-left">Priority</th>
                                                <th class="px-2 py-1.5 text-left">Req. By</th>
                                                <th class="px-2 py-1.5 text-center">Items</th>
                                                <th class="px-2 py-1.5 text-left">Status</th>
                                                <th class="px-2 py-1.5 text-center">Action</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <asp:PlaceHolder ID="itemPlaceholder" runat="server" />
                                        </tbody>
                                    </table>
                                </LayoutTemplate>

                                <ItemTemplate>
                                    <tr class="req-row border-b border-gray-200 hover:bg-blue-50 cursor-pointer" data-id='<%# Eval("RequisitionId") %>' title="Double click to edit">
                                        <td class="px-2 py-1"><%# Eval("RequisitionNo") %></td>
                                        <td class="px-2 py-1"><%# Eval("RequisitionDate", "{0:dd-MMM-yyyy}") %></td>
                                        <td class="px-2 py-1"><%# Eval("BranchName") %></td>
                                        <td class="px-2 py-1"><%# Eval("DepartmentName") %></td>
                                        <td class="px-2 py-1"><%# Eval("RequisitionTypeName") %></td>
                                        <td class="px-2 py-1"><%# Eval("StoreName") %></td>
                                        <td class="px-2 py-1"><%# Eval("PurchaseType") %></td>
                                        <td class="px-2 py-1"><%# Eval("PriorityType") %></td>
                                        <td class="px-2 py-1"><%# Eval("RequisitionBy") %></td>
                                        <td class="px-2 py-1 text-center"><%# Eval("TotalItems") %></td>
                                        <td class="px-2 py-1"><%# Eval("StatusName") %></td>
                                        <td class="px-2 py-1 text-center">
                                            <a href='Reports/purchaseRequisitionReport.aspx?id=<%# Eval("RequisitionId") %>' target="_blank"
                                                onclick="event.stopPropagation();" ondblclick="event.stopPropagation();"
                                                class="text-[#255C8C] hover:text-[#1d4970] no-underline" title="View Report">
                                                <i class="fa-solid fa-file-lines"></i>
                                            </a>
                                            <%-- শুধু Submitted (StatusId = 2) এবং কোনো Approver এখনও Action না নিলে দেখাবে --%>
                                            <asp:LinkButton ID="lnkReturnDraft" runat="server"
                                                CommandName="ReturnToDraft"
                                                CommandArgument='<%# Eval("RequisitionId") %>'
                                                CausesValidation="false"
                                                Visible='<%# Convert.ToInt32(Eval("StatusId")) == 2 %>'
                                                OnClientClick="return confirm('Return this requisition to Draft?');"
                                                ToolTip="Return to Draft"
                                                CssClass="ml-3 text-amber-600 hover:text-amber-800 no-underline">
                                                <i class="fa-solid fa-rotate-left"></i>
                                            </asp:LinkButton>
                                            <%-- শুধু Draft (StatusId = 1) মোছা যাবে; পারমিশন না থাকলে বাটন নিজে থেকে লুকায় --%>
                                            <asp:LinkButton ID="lnkDelete" runat="server"
                                                CommandName="DeleteReq"
                                                CommandArgument='<%# Eval("RequisitionId") %>'
                                                CausesValidation="false"
                                                Visible='<%# Convert.ToInt32(Eval("StatusId")) == 1 %>'
                                                OnClientClick="return confirm('Delete this draft requisition? This cannot be undone.');"
                                                ToolTip="Delete Draft"
                                                CssClass="ml-3 text-red-600 hover:text-red-800 no-underline">
                                                <i class="fa-solid fa-trash"></i>
                                            </asp:LinkButton>
                                        </td>
                                    </tr>
                                </ItemTemplate>

                                <EmptyDataTemplate>
                                    <div class="bg-white text-center text-gray-500 py-4 text-sm">No requisition found.</div>
                                </EmptyDataTemplate>
                            </asp:ListView>

                        </div>
                    </div>
                </fieldset>
            </div>
        </div>

        <%-- ========================= purchase requisition list close ============================ --%>



        <%-- ========================= purchase requisition ============================ --%>

        <div class="max-w-[1320px] w-full m-auto rounded-lg border" id="Requisition">

            <div class="bg-[#255C8C] flex justify-between items-center rounded-t-lg px-4 py-2">
                <div class="text-white">
                    <p class="text-xl mb-1 font-medium"><asp:Label ID="lblFormTitle" runat="server" Text="Purchase Requisition"></asp:Label></p>
                </div>
                <asp:LinkButton ID="lnkBackToList" runat="server" CssClass="flex gap-2 items-center bg-[#f0f0f0] hover:bg-[#cbd5e1] text-gray-700 transition-all duration-200 px-3 py-2 rounded cursor-pointer no-underline font-medium text-sm">
                    <i class="fa-solid fa-arrow-left text-gray-500"></i>
                    <span>Back To List</span>
                </asp:LinkButton>
            </div>

            <div class="bg-[#ffffff] shadow-xl rounded-b-lg p-4">
                <asp:HiddenField ID="hfUserId" runat="server" />
                <%-- Edit mode এ থাকলে এখানে RequisitionId থাকবে (খালি মানে নতুন) --%>
                <asp:HiddenField ID="hfRequisitionId" runat="server" />
                <%-- ডবল ক্লিক করা রো এর Id --%>
                <asp:HiddenField ID="hfEditId" runat="server" />
                <asp:LinkButton ID="btnLoadEdit" runat="server" OnClick="btnLoadEdit_Click" CausesValidation="false" Style="display: none"></asp:LinkButton>

                <%-- ========== Master Information ============ --%>
                <div class="bg-[#FBFCFE] w-full">

                    <fieldset class="grid grid-cols-12 gap-x-3 gap-y-2 border border-gray-400 rounded p-2">
                        <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Master Information</legend>

                        <div class="col-span-12 flex flex-col">

                            <div class="grid grid-cols-3 gap-x-3 gap-y-2 w-full">

                                <%-- Branch (Searchable, DB) — বদলালে ওই Branch এর Store লোড হবে --%>
                                <div class="flex flex-col gap-0.5 w-full">
                                    <label class="text-sm font-medium">Branch</label>
                                    <asp:DropDownList ID="ddlBranch" runat="server" CssClass="searchable w-full"
                                        AutoPostBack="true" OnSelectedIndexChanged="ddlBranch_SelectedIndexChanged">
                                        <asp:ListItem Value="" Selected="True">--Select Branch--</asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <%-- Department (Searchable, DB) — Approval Layer এর ভিত্তি --%>
                                <div class="flex flex-col gap-0.5 w-full">
                                    <label class="text-sm font-medium">Department</label>
                                    <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="searchable w-full">
                                        <asp:ListItem Value="" Selected="True">--Select Department--</asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <%-- Requisition Type (Searchable, DB) --%>
                                <div class="flex flex-col gap-0.5 w-full">
                                    <label class="text-sm font-medium">Requisition Type</label>
                                    <asp:DropDownList ID="ddlRequisitionType" runat="server" CssClass="searchable w-full">
                                        <asp:ListItem Value="" Selected="True">--Select Requisition Type--</asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <%-- Requisition No (Auto Generate, Read Only) --%>
                                <div class="flex flex-col gap-0.5 w-full">
                                    <label class="text-sm font-medium">Requisition No</label>
                                    <asp:TextBox ID="txtRequisitionNo" runat="server" placeholder="Auto Generate" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm"></asp:TextBox>
                                </div>

                                <%-- Requisition Date (Input) --%>
                                <div class="flex flex-col gap-0.5 w-full">
                                    <label class="text-sm font-medium">Requisition Date</label>
                                    <asp:TextBox ID="txtRequisitionDate" runat="server" TextMode="Date" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out"></asp:TextBox>
                                </div>

                                <%-- Purchase Type (Searchable, Static) --%>
                                <div class="flex flex-col gap-0.5 w-full">
                                    <label class="text-sm font-medium">Purchase Type</label>
                                    <asp:DropDownList ID="ddlPurchaseType" runat="server" CssClass="searchable w-full">
                                        <asp:ListItem Value="" Selected="True">--Select Purchase Type--</asp:ListItem>
                                        <asp:ListItem Value="Local">Local</asp:ListItem>
                                        <asp:ListItem Value="Foreign">Foreign</asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <%-- Receiving Store (Searchable, DB — Branch অনুযায়ী) --%>
                                <div class="flex flex-col gap-0.5 w-full">
                                    <label class="text-sm font-medium">Receiving Store</label>
                                    <asp:DropDownList ID="ddlReceivingStore" runat="server" CssClass="searchable w-full">
                                        <asp:ListItem Value="" Selected="True">--Select Receiving Store--</asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <%-- Priority Type (Searchable, Static) --%>
                                <div class="flex flex-col gap-0.5 w-full">
                                    <label class="text-sm font-medium">Priority Type</label>
                                    <asp:DropDownList ID="ddlPriorityType" runat="server" CssClass="searchable w-full">
                                        <asp:ListItem Value="" Selected="True">--Select Priority Type--</asp:ListItem>
                                        <asp:ListItem Value="Normal">Normal</asp:ListItem>
                                        <asp:ListItem Value="Urgent">Urgent</asp:ListItem>
                                        <asp:ListItem Value="Very Urgent">Very Urgent</asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <div class="flex flex-col gap-0.5 w-full">
                                    <label class="text-sm font-medium">Requisition By</label>
                                    <asp:TextBox ID="txtRequisitionBy" placeholder="e.g Requisition By" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out"></asp:TextBox>
                                </div>

                                <div class="flex flex-col gap-0.5 w-full">
                                    <label class="text-sm font-medium">Remarks</label>
                                    <asp:TextBox ID="txtMasterRemarks" placeholder="e.g Remarks" runat="server" TextMode="MultiLine" Rows="2" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out"></asp:TextBox>
                                </div>

                            </div>
                        </div>
                    </fieldset>

                </div>

                <%-- ========== Requisition Details ============ --%>

                <fieldset class="border border-gray-400 rounded p-2 mt-6">
                    <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Requisition Details</legend>

                    <div class="grid grid-cols-4 gap-x-3 gap-y-2">

                        <%-- Item Name (Searchable, DB) --%>
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Item Name</label>
                            <asp:DropDownList ID="ddlItemName" runat="server" CssClass="searchable w-full">
                                <asp:ListItem Value="" Selected="True">--Select Item--</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Req. Qty</label>
                            <asp:TextBox ID="txtRequisitionQty" placeholder="0" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out"></asp:TextBox>
                        </div>

                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Stock Qty</label>
                            <asp:TextBox ID="txtStockQty" placeholder="0" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out"></asp:TextBox>
                        </div>

                        <%-- Unit (Read Only — Item সিলেক্ট করলে আপনা আপনি বসবে) --%>
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Unit</label>
                            <asp:TextBox ID="txtUnit" placeholder="Auto" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm"></asp:TextBox>
                        </div>

                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Rate</label>
                            <asp:TextBox ID="txtRate" placeholder="0.00" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out"></asp:TextBox>
                        </div>

                        <%-- Currency (Searchable, DB) --%>
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Currency</label>
                            <asp:DropDownList ID="ddlCurrency" runat="server" CssClass="searchable w-full">
                                <asp:ListItem Value="" Selected="True">--Select Currency--</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Origin</label>
                            <asp:TextBox ID="txtOrigin" placeholder="e.g Origin" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out"></asp:TextBox>
                        </div>

                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Item Specification</label>
                            <asp:TextBox ID="txtItemSpecification" placeholder="e.g Item Specification" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out"></asp:TextBox>
                        </div>

                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Remarks</label>
                            <asp:TextBox ID="txtRemarks" placeholder="e.g Remarks" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out"></asp:TextBox>
                        </div>

                        <div class="flex gap-3 items-end col-span-2">

                            <!-- Add Item Button : চাপলে নিচের গ্রিডে নামবে, ডাটাবেসে যাবে না -->
                            <asp:LinkButton ID="btnAddItem" runat="server" OnClick="btnAddItem_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#16A34A] text-white px-4 py-1.5 shadow-sm hover:bg-[#15803D] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                                <i class="fa-solid fa-plus text-xs"></i>
                                <span>Add Item</span>
                            </asp:LinkButton>

                            <!-- Reset Button -->
                            <asp:LinkButton ID="btnReset" runat="server" OnClick="btnReset_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#DC2626] text-white px-4 py-1.5 shadow-sm hover:bg-[#B91C1C] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                                <i class="fa-solid fa-rotate-right text-xs"></i>
                                <span>Reset</span>
                            </asp:LinkButton>

                        </div>
                    </div>

                </fieldset>



                <%-- ========== Requisition Information ============ --%>

                <fieldset class="border border-gray-400 rounded p-2 mt-6">
                    <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Requisition Information</legend>

                    <div class="">
                        <div class="border border-gray-400 bg-gray-300 rounded w-full h-full  overflow-y-auto overflow-x-auto pt-6">

                            <asp:ListView ID="ListView2" runat="server" OnItemCommand="ListView2_ItemCommand">
                                <LayoutTemplate>
                                    <table class="w-full text-sm bg-white">
                                        <thead class="bg-[#255C8C] text-white">
                                            <tr>
                                                <th class="px-2 py-1.5 text-left">#</th>
                                                <th class="px-2 py-1.5 text-left">Item Name</th>
                                                <th class="px-2 py-1.5 text-right">Req. Qty</th>
                                                <th class="px-2 py-1.5 text-right">Stock Qty</th>
                                                <th class="px-2 py-1.5 text-left">Unit</th>
                                                <th class="px-2 py-1.5 text-right">Rate</th>
                                                <th class="px-2 py-1.5 text-left">Currency</th>
                                                <th class="px-2 py-1.5 text-left">Origin</th>
                                                <th class="px-2 py-1.5 text-left">Specification</th>
                                                <th class="px-2 py-1.5 text-left">Remarks</th>
                                                <th class="px-2 py-1.5 text-center">Action</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <asp:PlaceHolder ID="itemPlaceholder" runat="server" />
                                        </tbody>
                                    </table>
                                </LayoutTemplate>

                                <ItemTemplate>
                                    <tr class="border-b border-gray-200 hover:bg-gray-50">
                                        <td class="px-2 py-1"><%# Container.DataItemIndex + 1 %></td>
                                        <td class="px-2 py-1"><%# Eval("ItemName") %></td>
                                        <td class="px-2 py-1 text-right"><%# Eval("ReqQty", "{0:N2}") %></td>
                                        <td class="px-2 py-1 text-right"><%# Eval("StockQty", "{0:N2}") %></td>
                                        <td class="px-2 py-1"><%# Eval("UnitName") %></td>
                                        <td class="px-2 py-1 text-right"><%# Eval("Rate", "{0:N2}") %></td>
                                        <td class="px-2 py-1"><%# Eval("CurrencyText") %></td>
                                        <td class="px-2 py-1"><%# Eval("Origin") %></td>
                                        <td class="px-2 py-1"><%# Eval("ItemSpecification") %></td>
                                        <td class="px-2 py-1"><%# Eval("Remarks") %></td>
                                        <td class="px-2 py-1 text-center">
                                            <asp:LinkButton ID="lnkRemove" runat="server"
                                                CommandName="RemoveItem"
                                                CommandArgument='<%# Eval("ItemId") %>'
                                                CausesValidation="false"
                                                OnClientClick="return confirm('Remove this item?');"
                                                CssClass="text-red-600 hover:text-red-800 no-underline">
                                                <i class="fa-solid fa-trash"></i>
                                            </asp:LinkButton>
                                        </td>
                                    </tr>
                                </ItemTemplate>

                                <EmptyDataTemplate>
                                    <div class="bg-white text-center text-gray-500 py-4 text-sm">No item added yet.</div>
                                </EmptyDataTemplate>
                            </asp:ListView>

                        </div>
                    </div>
                </fieldset>


                <!-- below btn -->
                <div class="space-x-4 flex justify-between items-center mt-6">

                    <div class="flex gap-4 items-center">
                        <!-- Create New Button  -->
                        <asp:LinkButton ID="btnCreateNew" runat="server" OnClick="btnCreateNew_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#16A34A] text-white px-4 py-1.5 shadow-sm hover:bg-[#15803D] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                            <i class="fa-solid fa-plus"></i>
                            <span>Create New</span>
                        </asp:LinkButton>

                        <!-- Print Button -->
                        <asp:LinkButton ID="btnPrint" runat="server" OnClick="btnPrint_Click" OnClientClick="return openReport();" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#255C8C] text-white px-4 py-1.5 shadow-sm hover:bg-[#1d4970] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                            <i class="fa-solid fa-print"></i>
                            <span>Print</span>
                        </asp:LinkButton>

                        <!-- Cancel Button -->
                        <asp:LinkButton ID="btnCancel" runat="server" OnClick="btnCancel_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#DC2626] text-white px-4 py-1.5 shadow-sm hover:bg-[#B91C1C] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                            <i class="fa-solid fa-x"></i>
                            <span>Cancel</span>
                        </asp:LinkButton>
                    </div>

                    <div class="flex gap-4 items-center">

                        <!-- Save Button : গ্রিডের সব আইটেম একসাথে সেভ হবে -->
                        <asp:LinkButton ID="btnSave" runat="server" OnClick="btnSave_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#2EB85C] text-white px-4 py-1.5 shadow-sm hover:bg-[#1E7E34] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                            <i class="fa-solid fa-save"></i>
                            <span>Save</span>
                        </asp:LinkButton>

                        <!-- Submit Button -->
                        <asp:LinkButton ID="btnSubmitted" runat="server" OnClick="btnSubmitted_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#4F46E5] text-white px-4 py-1.5 shadow-sm hover:bg-[#4338CA] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                            <i class="fa-solid fa-paper-plane"></i>
                            <span>Submitted</span>
                        </asp:LinkButton>

                    </div>
                </div>
            </div>
        </div>
    </form>


    <!-- Tom Select (Searchable Dropdown) -->
    <script src="https://cdn.jsdelivr.net/npm/tom-select@2.3.1/dist/js/tom-select.complete.min.js"></script>

    <script>
        // =========================================================
        //  1) Searchable Dropdown — class="searchable" থাকা সব <select>
        // =========================================================
        document.querySelectorAll('select.searchable').forEach(function (el) {
            new TomSelect(el, {
                create: false,
                allowEmptyOption: true,
                maxOptions: null,          // সব option দেখাবে
                sortField: null            // server যে order এ পাঠিয়েছে সেটাই থাকবে
            });
        });

        // =========================================================
        //  2) Item সিলেক্ট করলে Unit আপনা আপনি বসবে
        // =========================================================
        var ddlItem = document.getElementById('<%= ddlItemName.ClientID %>');
        var txtUnit = document.getElementById('<%= txtUnit.ClientID %>');

        ddlItem.addEventListener('change', function () {
            var opt = ddlItem.options[ddlItem.selectedIndex];
            txtUnit.value = (opt && opt.getAttribute('data-unit')) ? opt.getAttribute('data-unit') : '';
        });

        // =========================================================
        //  3) List <-> Form পেজ টগল
        // =========================================================
        const requisitionPage = document.getElementById('Requisition');
        const addNewBtn = document.getElementById('lnkAddNew');
        const requisitionListPage = document.getElementById('Requisition-list');
        const backToListBtn = document.getElementById('lnkBackToList');

        addNewBtn.addEventListener('click', function (e) {
            e.preventDefault();
            requisitionPage.classList.add('active');
            requisitionListPage.classList.add('active');
            sessionStorage.setItem('PI_Page', 'Requisition');
        });

        backToListBtn.addEventListener('click', function (e) {
            e.preventDefault();
            requisitionPage.classList.remove('active');
            requisitionListPage.classList.remove('active');
            sessionStorage.setItem('PI_Page', 'List');
        });

        // =========================================================
        //  4) List এর রো তে ডবল ক্লিক => Edit mode
        // =========================================================
        var hfEditId = document.getElementById('<%= hfEditId.ClientID %>');
        var hfReqId = document.getElementById('<%= hfRequisitionId.ClientID %>');

        document.querySelectorAll('tr.req-row').forEach(function (tr) {
            tr.addEventListener('dblclick', function () {
                hfEditId.value = tr.getAttribute('data-id');
                sessionStorage.setItem('PI_Page', 'Requisition');
                __doPostBack('<%= btnLoadEdit.UniqueID %>', '');
            });
        });

        // Edit করার পর "Add New" চাপলে ফর্ম খালি করে নতুন মুডে যাবে
        addNewBtn.addEventListener('click', function () {
            if (hfReqId.value) {
                sessionStorage.setItem('PI_Page', 'Requisition');
                __doPostBack('<%= btnCreateNew.UniqueID %>', '');
            }
        });

// Print বাটন: Save করা রিকুইজিশন খোলা থাকলে Report পেজ নতুন ট্যাবে খুলবে
function openReport() {
    if (hfReqId && hfReqId.value) {
        window.open('Reports/purchaseRequisitionReport.aspx?id=' + hfReqId.value, '_blank');
        return false;   // postback বন্ধ
    }
    return true;        // নতুন ফর্ম হলে আগের মতো window.print()
}

if (sessionStorage.getItem('PI_Page') === 'Requisition') {
    requisitionPage.classList.add('active');
    requisitionListPage.classList.add('active');
} else {
    requisitionPage.classList.remove('active');
    requisitionListPage.classList.remove('active');
}
</script>
</body>
</html>


