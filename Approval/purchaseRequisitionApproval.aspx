<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="purchaseRequisitionApproval.aspx.cs" Inherits="Nexa_ERP.Procurement.purchaseRequisitionApproval" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Purchase Requisition Approval</title>
    <script src="https://cdn.tailwindcss.com"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/7.3.1/css/all.min.css" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/tom-select@2.3.1/dist/css/tom-select.default.min.css" />

    <style>
        .ts-wrapper.single .ts-control {
            padding: 4px 8px; border: 1px solid #d1d5db; border-radius: 0.25rem;
            box-shadow: 0 1px 2px 0 rgb(0 0 0 / 0.05); background-image: none; min-height: 34px;
        }
        .ts-wrapper.focus .ts-control { border-color: #255C8C; }
        .ts-dropdown { border-radius: 0.25rem; z-index: 50; }
        .ts-dropdown .active { background-color: #255C8C; color: #fff; }

        .info-box {
            background-color: #f3f4f6; border: 1px solid #d1d5db; border-radius: 0.25rem;
            padding: 4px 8px; min-height: 34px; font-size: 0.875rem; display: flex; align-items: center;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server" class="min-h-screen p-2 mt-2">

        <asp:HiddenField ID="hfUserId" runat="server" />
        <asp:HiddenField ID="hfRoleId" runat="server" />
        <asp:HiddenField ID="hfRequisitionId" runat="server" />

        <%-- ========== লগইন করা ইউজার ও Role (Role না পেলে সতর্কবার্তা) ============ --%>
        <div class="max-w-[1320px] w-full m-auto mb-2">
            <asp:Panel ID="pnlWho" runat="server" CssClass="flex items-center gap-2 rounded border px-3 py-2 text-sm bg-blue-50 border-blue-200 text-blue-800">
                <i class="fa-solid fa-user-shield"></i>
                <asp:Label ID="lblWho" runat="server"></asp:Label>
            </asp:Panel>
        </div>

        <%-- ========================= Approval List ============================ --%>
        <asp:Panel ID="pnlList" runat="server">
            <div class="max-w-[1320px] w-full m-auto rounded-lg border">

                <div class="bg-[#255C8C] flex justify-between items-center rounded-t-lg px-4 py-2">
                    <p class="text-xl mb-1 font-medium text-white">Purchase Requisition Approval</p>
                </div>

                <div class="bg-[#ffffff] shadow-xl rounded-b-lg p-4">

                    <div class="bg-[#FBFCFE] w-full">
                        <fieldset class="grid grid-cols-12 gap-x-3 gap-y-2 border border-gray-400 rounded p-2">
                            <div class="col-span-12 flex flex-col">
                                <div class="grid grid-cols-4 gap-x-3 gap-y-2 w-full">

                                    <div class="flex flex-col gap-0.5 w-full">
                                        <label class="text-sm font-medium">Show</label>
                                        <asp:DropDownList ID="ddlView" runat="server" CssClass="searchable w-full">
                                            <asp:ListItem Value="mine" Selected="True">Waiting for my approval</asp:ListItem>
                                            <asp:ListItem Value="all">All requisitions</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="flex flex-col gap-0.5 w-full">
                                        <label class="text-sm font-medium">Branch</label>
                                        <asp:DropDownList ID="ddlSearchBranch" runat="server" CssClass="searchable w-full">
                                            <asp:ListItem Value="" Selected="True">--Select Branch--</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="flex flex-col gap-0.5 w-full">
                                        <label class="text-sm font-medium">Department</label>
                                        <asp:DropDownList ID="ddlSearchDepartment" runat="server" CssClass="searchable w-full">
                                            <asp:ListItem Value="" Selected="True">--Select Department--</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div class="flex flex-col gap-0.5 w-full">
                                        <label class="text-sm font-medium">Requisition No</label>
                                        <asp:TextBox ID="txtSearchRequisitionNo" placeholder="e.g Requisition No" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out"></asp:TextBox>
                                    </div>
                                    <div class="flex flex-col gap-0.5 w-full">
                                        <label class="text-sm font-medium">Requisition Status</label>
                                        <asp:DropDownList ID="ddlRequisitionStatus" runat="server" CssClass="searchable w-full">
                                            <asp:ListItem Value="" Selected="True">--All Status--</asp:ListItem>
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

                    <fieldset class="border border-gray-400 rounded p-2 mt-6">
                        <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Requisition List</legend>
                        <div class="border border-gray-400 bg-gray-300 rounded w-full h-full overflow-y-auto overflow-x-auto pt-6">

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
                                                <th class="px-2 py-1.5 text-left">Priority</th>
                                                <th class="px-2 py-1.5 text-left">Req. By</th>
                                                <th class="px-2 py-1.5 text-center">Items</th>
                                                <th class="px-2 py-1.5 text-left">Status</th>
                                                <th class="px-2 py-1.5 text-left">Pending At</th>
                                                <th class="px-2 py-1.5 text-center">Progress</th>
                                                <th class="px-2 py-1.5 text-center">Action</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <asp:PlaceHolder ID="itemPlaceholder" runat="server" />
                                        </tbody>
                                    </table>
                                </LayoutTemplate>

                                <ItemTemplate>
                                    <tr class="border-b border-gray-200 hover:bg-blue-50">
                                        <td class="px-2 py-1"><%# Eval("RequisitionNo") %></td>
                                        <td class="px-2 py-1"><%# Eval("RequisitionDate", "{0:dd-MMM-yyyy}") %></td>
                                        <td class="px-2 py-1"><%# Eval("BranchName") %></td>
                                        <td class="px-2 py-1"><%# Eval("DepartmentName") %></td>
                                        <td class="px-2 py-1"><%# Eval("RequisitionTypeName") %></td>
                                        <td class="px-2 py-1"><%# Eval("PriorityType") %></td>
                                        <td class="px-2 py-1"><%# Eval("RequisitionBy") %></td>
                                        <td class="px-2 py-1 text-center"><%# Eval("TotalItems") %></td>
                                        <td class="px-2 py-1">
                                            <span class='px-2 py-0.5 rounded text-xs font-medium <%# GetBadgeClass(Eval("StatusId")) %>'><%# Eval("StatusName") %></span>
                                        </td>
                                        <td class="px-2 py-1"><%# GetPendingText(Eval("StatusId"), Eval("PendingLevel"), Eval("PendingRole")) %></td>
                                        <td class="px-2 py-1 text-center"><%# Eval("ApprovedLevels") %> / <%# Eval("TotalLevels") %></td>
                                        <td class="px-2 py-1 text-center whitespace-nowrap">
                                            <asp:LinkButton ID="lnkApproveNow" runat="server"
                                                CommandName="ViewReq" CommandArgument='<%# Eval("RequisitionId") %>'
                                                CausesValidation="false" ToolTip="Review and Approve / Reject"
                                                Visible='<%# Convert.ToInt32(Eval("IsMyTurn")) == 1 %>'
                                                CssClass="mr-3 inline-flex items-center gap-1 rounded bg-[#16A34A] text-white px-2 py-0.5 text-xs font-medium hover:bg-[#15803D] no-underline">
                                                <i class="fa-solid fa-circle-check"></i><span>Approve</span>
                                            </asp:LinkButton>
                                            <asp:LinkButton ID="lnkView" runat="server"
                                                CommandName="ViewReq" CommandArgument='<%# Eval("RequisitionId") %>'
                                                CausesValidation="false" ToolTip="View"
                                                CssClass="text-[#255C8C] hover:text-[#1d4970] no-underline">
                                                <i class="fa-solid fa-eye"></i>
                                            </asp:LinkButton>
                                            <a href='../Procurement/Reports/purchaseRequisitionReport.aspx?id=<%# Eval("RequisitionId") %>' target="_blank"
                                                class="ml-3 text-[#255C8C] hover:text-[#1d4970] no-underline" title="View Report">
                                                <i class="fa-solid fa-file-lines"></i>
                                            </a>
                                        </td>
                                    </tr>
                                </ItemTemplate>

                                <EmptyDataTemplate>
                                    <div class="bg-white text-center text-gray-500 py-4 text-sm">No requisition found.</div>
                                </EmptyDataTemplate>
                            </asp:ListView>

                        </div>
                    </fieldset>
                </div>
            </div>
        </asp:Panel>

        <%-- ========================= Approval Detail ============================ --%>
        <asp:Panel ID="pnlDetail" runat="server" Visible="false">
            <div class="max-w-[1320px] w-full m-auto rounded-lg border">

                <div class="bg-[#255C8C] flex justify-between items-center rounded-t-lg px-4 py-2">
                    <p class="text-xl mb-1 font-medium text-white">
                        <asp:Label ID="lblFormTitle" runat="server" Text="Requisition Approval"></asp:Label>
                    </p>
                    <asp:LinkButton ID="btnBackTop" runat="server" OnClick="btnBack_Click" CausesValidation="false" CssClass="flex gap-2 items-center bg-[#f0f0f0] hover:bg-[#cbd5e1] text-gray-700 transition-all duration-200 px-3 py-2 rounded cursor-pointer no-underline font-medium text-sm">
                        <i class="fa-solid fa-arrow-left text-gray-500"></i>
                        <span>Back To List</span>
                    </asp:LinkButton>
                </div>

                <div class="bg-[#ffffff] shadow-xl rounded-b-lg p-4">

                    <%-- ========== Master Information (Read Only) ============ --%>
                    <fieldset class="border border-gray-400 rounded p-2">
                        <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Master Information</legend>
                        <div class="grid grid-cols-3 gap-x-3 gap-y-2 w-full">
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Requisition No</label><div class="info-box"><asp:Label ID="lblReqNo" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Requisition Date</label><div class="info-box"><asp:Label ID="lblReqDate" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Status</label><div class="info-box"><asp:Label ID="lblStatus" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Branch</label><div class="info-box"><asp:Label ID="lblBranch" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Department</label><div class="info-box"><asp:Label ID="lblDepartment" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Requisition Type</label><div class="info-box"><asp:Label ID="lblReqType" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Receiving Store</label><div class="info-box"><asp:Label ID="lblStore" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Purchase Type</label><div class="info-box"><asp:Label ID="lblPurchaseType" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Priority Type</label><div class="info-box"><asp:Label ID="lblPriority" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Requisition By</label><div class="info-box"><asp:Label ID="lblReqBy" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5 col-span-2"><label class="text-sm font-medium">Remarks</label><div class="info-box"><asp:Label ID="lblMasterRemarks" runat="server"></asp:Label></div></div>
                        </div>
                    </fieldset>

                    <%-- ========== Items (Read Only) ============ --%>
                    <fieldset class="border border-gray-400 rounded p-2 mt-6">
                        <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Requisition Information</legend>
                        <div class="border border-gray-400 bg-gray-300 rounded w-full h-full overflow-y-auto overflow-x-auto pt-6">
                            <asp:ListView ID="ListView2" runat="server">
                                <LayoutTemplate>
                                    <table class="w-full text-sm bg-white">
                                        <thead class="bg-[#255C8C] text-white">
                                            <tr>
                                                <th class="px-2 py-1.5 text-left">#</th>
                                                <th class="px-2 py-1.5 text-left">Item Name</th>
                                                <th class="px-2 py-1.5 text-right">Req. Qty</th>
                                                <th class="px-2 py-1.5 text-right">Approved Qty</th>
                                                <th class="px-2 py-1.5 text-right">Stock Qty</th>
                                                <th class="px-2 py-1.5 text-left">Unit</th>
                                                <th class="px-2 py-1.5 text-right">Rate</th>
                                                <th class="px-2 py-1.5 text-right">Amount</th>
                                                <th class="px-2 py-1.5 text-left">Currency</th>
                                                <th class="px-2 py-1.5 text-left">Origin</th>
                                                <th class="px-2 py-1.5 text-left">Specification</th>
                                                <th class="px-2 py-1.5 text-left">Remarks</th>
                                            </tr>
                                        </thead>
                                        <tbody><asp:PlaceHolder ID="itemPlaceholder" runat="server" /></tbody>
                                    </table>
                                </LayoutTemplate>
                                <ItemTemplate>
                                    <tr class="border-b border-gray-200 hover:bg-gray-50">
                                        <td class="px-2 py-1"><%# Container.DataItemIndex + 1 %></td>
                                        <td class="px-2 py-1"><%# Eval("ItemName") %></td>
                                        <td class="px-2 py-1 text-right"><%# Eval("ReqQty", "{0:N2}") %></td>
                                        <td class="px-2 py-1 text-right">
                                            <asp:HiddenField ID="hfItemId" runat="server" Value='<%# Eval("ItemId") %>' />
                                            <%-- Req. Qty অপরিবর্তিত থাকে; Authorized Person শুধু Approved Qty বদলাতে পারে --%>
                                            <asp:Label ID="lblApprQty" runat="server" Visible='<%# !CanEditQty %>' Text='<%# Eval("ApprQty", "{0:N2}") %>'></asp:Label>
                                            <asp:TextBox ID="txtApprQty" runat="server" Visible='<%# CanEditQty %>' Text='<%# Eval("ApprQty", "{0:0.####}") %>' ToolTip="Authorized approver can set the approved quantity (Req. Qty stays unchanged)" CssClass="w-24 text-right border rounded outline-none border-amber-400 bg-amber-50 px-2 py-0.5 focus:border-[#255C8C]"></asp:TextBox>
                                        </td>
                                        <td class="px-2 py-1 text-right"><%# Eval("StockQty", "{0:N2}") %></td>
                                        <td class="px-2 py-1"><%# Eval("UnitName") %></td>
                                        <td class="px-2 py-1 text-right"><%# Eval("Rate", "{0:N2}") %></td>
                                        <td class="px-2 py-1 text-right"><%# Eval("Amount", "{0:N2}") %></td>
                                        <td class="px-2 py-1"><%# Eval("CurrencyText") %></td>
                                        <td class="px-2 py-1"><%# Eval("Origin") %></td>
                                        <td class="px-2 py-1"><%# Eval("ItemSpecification") %></td>
                                        <td class="px-2 py-1"><%# Eval("Remarks") %></td>
                                    </tr>
                                </ItemTemplate>
                                <EmptyDataTemplate>
                                    <div class="bg-white text-center text-gray-500 py-4 text-sm">No item found.</div>
                                </EmptyDataTemplate>
                            </asp:ListView>
                        </div>
                    </fieldset>

                    <%-- ========== Approval Chain ============ --%>
                    <fieldset class="border border-gray-400 rounded p-2 mt-6">
                        <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Approval Chain</legend>
                        <div class="border border-gray-400 bg-gray-300 rounded w-full overflow-x-auto pt-6">
                            <asp:ListView ID="ListView3" runat="server">
                                <LayoutTemplate>
                                    <table class="w-full text-sm bg-white">
                                        <thead class="bg-[#255C8C] text-white">
                                            <tr>
                                                <th class="px-2 py-1.5 text-left">Level</th>
                                                <th class="px-2 py-1.5 text-left">Approver Role</th>
                                                <th class="px-2 py-1.5 text-left">Status</th>
                                                <th class="px-2 py-1.5 text-left">Action By</th>
                                                <th class="px-2 py-1.5 text-left">Date</th>
                                                <th class="px-2 py-1.5 text-left">Remarks</th>
                                            </tr>
                                        </thead>
                                        <tbody><asp:PlaceHolder ID="itemPlaceholder" runat="server" /></tbody>
                                    </table>
                                </LayoutTemplate>
                                <ItemTemplate>
                                    <tr class="border-b border-gray-200">
                                        <td class="px-2 py-1">Level <%# Eval("LevelNo") %></td>
                                        <td class="px-2 py-1"><%# Eval("RoleName") %></td>
                                        <td class="px-2 py-1">
                                            <span class='px-2 py-0.5 rounded text-xs font-medium <%# GetApprovalBadge(Eval("ApprovalStatus")) %>'><%# GetApprovalText(Eval("ApprovalStatus")) %></span>
                                        </td>
                                        <td class="px-2 py-1"><%# Eval("ActionBy") %></td>
                                        <td class="px-2 py-1"><%# Eval("ActionDate", "{0:dd-MMM-yyyy hh:mm tt}") %></td>
                                        <td class="px-2 py-1"><%# Eval("Remarks") %></td>
                                    </tr>
                                </ItemTemplate>
                                <EmptyDataTemplate>
                                    <div class="bg-white text-center text-gray-500 py-4 text-sm">No approval chain found.</div>
                                </EmptyDataTemplate>
                            </asp:ListView>
                        </div>
                    </fieldset>

                    <%-- ========== Approval Section ============ --%>
                    <fieldset class="border border-gray-400 rounded p-2 mt-6">
                        <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Approval</legend>

                        <asp:Panel ID="pnlDecision" runat="server" Visible="false" CssClass="mb-2 rounded border px-3 py-2 text-sm bg-gray-50 border-gray-300 text-gray-700">
                            <asp:Label ID="lblDecision" runat="server"></asp:Label>
                        </asp:Panel>

                        <asp:Panel ID="pnlRemarks" runat="server">
                            <div class="flex flex-col gap-0.5 w-full">
                                <label class="text-sm font-medium">Approval Remarks <span class="text-gray-400 font-normal">(Reject করতে হলে আবশ্যক)</span></label>
                                <asp:TextBox ID="txtApprovalRemarks" runat="server" TextMode="MultiLine" Rows="2" placeholder="e.g Approval Remarks" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out"></asp:TextBox>
                            </div>
                        </asp:Panel>
                    </fieldset>

                    <%-- ========== Buttons ============ --%>
                    <div class="flex justify-between items-center mt-6">
                        <div class="flex gap-4 items-center">
                            <asp:LinkButton ID="btnBack" runat="server" OnClick="btnBack_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#6B7280] text-white px-4 py-1.5 shadow-sm hover:bg-[#4B5563] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                                <i class="fa-solid fa-arrow-left"></i><span>Back</span>
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnPrint" runat="server" OnClientClick="return openReport();" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#255C8C] text-white px-4 py-1.5 shadow-sm hover:bg-[#1d4970] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                                <i class="fa-solid fa-print"></i><span>Print</span>
                            </asp:LinkButton>
                        </div>

                        <asp:Panel ID="pnlActions" runat="server" CssClass="flex gap-4 items-center">
                            <asp:LinkButton ID="btnReject" runat="server" OnClick="btnReject_Click" OnClientClick="return confirm('Reject this requisition?');" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#DC2626] text-white px-4 py-1.5 shadow-sm hover:bg-[#B91C1C] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                                <i class="fa-solid fa-circle-xmark"></i><span>Reject</span>
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnApprove" runat="server" OnClick="btnApprove_Click" OnClientClick="return confirm('Approve this requisition?');" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#16A34A] text-white px-4 py-1.5 shadow-sm hover:bg-[#15803D] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                                <i class="fa-solid fa-circle-check"></i><span>Approve</span>
                            </asp:LinkButton>
                        </asp:Panel>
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

        function openReport() {
    var id = document.getElementById('<%= hfRequisitionId.ClientID %>').value;
    if (id) window.open('../Procurement/Reports/purchaseRequisitionReport.aspx?id=' + id, '_blank');
    return false;
}
</script>
</body>
</html>
