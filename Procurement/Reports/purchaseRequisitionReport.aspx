<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="purchaseRequisitionReport.aspx.cs" Inherits="Nexa_ERP.Procurement.purchaseRequisitionReport" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Purchase Requisition Report</title>
    <script src="https://cdn.tailwindcss.com"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/7.3.1/css/all.min.css" />

    <style>
        @page {
            size: A4 landscape;
            margin: 10mm;
        }

        @media print {
            body {
                background: #fff !important;
            }

            .no-print {
                display: none !important;
            }

            .report-sheet {
                box-shadow: none !important;
                border: none !important;
                margin: 0 !important;
                max-width: 100% !important;
                padding: 0 !important;
            }
        }

        .report-table th, .report-table td {
            border: 1px solid #9ca3af;
        }
    </style>
</head>
<body class="bg-gray-100">
    <form id="form1" runat="server" class="p-3">

        <%-- ========== Toolbar (Print এর সময় দেখাবে না) ========== --%>
        <div class="no-print max-w-[1200px] w-full m-auto mb-3 flex flex-wrap justify-between items-center gap-3 bg-[#255C8C] rounded-lg px-4 py-2">

            <div class="flex items-center gap-2">
                <a href="purchaseRequisition.aspx" onclick="sessionStorage.setItem('PI_Page','List');"
                    class="flex gap-2 items-center bg-[#f0f0f0] hover:bg-[#cbd5e1] text-gray-700 transition-all duration-200 px-3 py-1.5 rounded cursor-pointer no-underline font-medium text-sm">
                    <i class="fa-solid fa-arrow-left text-gray-500"></i>
                    <span>Back To List</span>
                </a>
            </div>

            <%-- Requisition No দিয়ে খুঁজে Report দেখা --%>
            <div class="flex items-center gap-2">
                <asp:TextBox ID="txtFindNo" runat="server" placeholder="Requisition No e.g PR-202611-0001"
                    CssClass="w-64 border rounded outline-none border-gray-300 px-2 py-1 text-sm"></asp:TextBox>
                <asp:LinkButton ID="btnView" runat="server" OnClick="btnView_Click" CausesValidation="false"
                    CssClass="flex items-center gap-1.5 rounded bg-[#4F46E5] text-white px-4 py-1.5 shadow-sm hover:bg-[#4338CA] cursor-pointer transition duration-200 font-medium text-sm no-underline justify-center">
                    <i class="fa-solid fa-magnifying-glass text-xs"></i>
                    <span>View</span>
                </asp:LinkButton>

                <button type="button" onclick="window.print();"
                    class="flex items-center gap-1.5 rounded bg-[#16A34A] text-white px-4 py-1.5 shadow-sm hover:bg-[#15803D] cursor-pointer transition duration-200 font-medium text-sm">
                    <i class="fa-solid fa-print"></i>
                    <span>Print</span>
                </button>
            </div>
        </div>

        <%-- ========== মেসেজ (পাওয়া না গেলে) ========== --%>
        <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="no-print max-w-[1200px] w-full m-auto">
            <div class="bg-white border border-gray-300 rounded-lg shadow p-6 text-center text-gray-600 text-sm">
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </div>
        </asp:Panel>

        <%-- ========== Report ========== --%>
        <asp:Panel ID="pnlReport" runat="server" Visible="false">
            <div class="report-sheet max-w-[1200px] w-full m-auto bg-white border border-gray-300 rounded-lg shadow-xl p-8">

                <%-- Header --%>
                <div class="text-center border-b-2 border-gray-700 pb-3 mb-4">
                    <p class="text-2xl font-bold text-[#255C8C] uppercase">
                        <asp:Label ID="lblBranchTitle" runat="server"></asp:Label>
                    </p>
                    <p class="text-lg font-semibold mt-1 tracking-wide">PURCHASE REQUISITION</p>
                </div>

                <%-- Master Information --%>
                <div class="grid grid-cols-3 gap-x-8 gap-y-1.5 text-sm mb-5">

                    <div class="flex"><span class="w-36 font-semibold">Requisition No</span><span class="mr-2">:</span><asp:Label ID="lblReqNo" runat="server"></asp:Label></div>
                    <div class="flex"><span class="w-36 font-semibold">Requisition Date</span><span class="mr-2">:</span><asp:Label ID="lblReqDate" runat="server"></asp:Label></div>
                    <div class="flex"><span class="w-36 font-semibold">Status</span><span class="mr-2">:</span><asp:Label ID="lblStatus" runat="server"></asp:Label></div>

                    <div class="flex"><span class="w-36 font-semibold">Branch</span><span class="mr-2">:</span><asp:Label ID="lblBranch" runat="server"></asp:Label></div>
                    <div class="flex"><span class="w-36 font-semibold">Requisition Type</span><span class="mr-2">:</span><asp:Label ID="lblReqType" runat="server"></asp:Label></div>
                    <div class="flex"><span class="w-36 font-semibold">Purchase Type</span><span class="mr-2">:</span><asp:Label ID="lblPurchaseType" runat="server"></asp:Label></div>

                    <div class="flex"><span class="w-36 font-semibold">Receiving Store</span><span class="mr-2">:</span><asp:Label ID="lblStore" runat="server"></asp:Label></div>
                    <div class="flex"><span class="w-36 font-semibold">Priority</span><span class="mr-2">:</span><asp:Label ID="lblPriority" runat="server"></asp:Label></div>
                    <div class="flex"><span class="w-36 font-semibold">Requisition By</span><span class="mr-2">:</span><asp:Label ID="lblReqBy" runat="server"></asp:Label></div>

                    <div class="flex col-span-3"><span class="w-36 font-semibold">Remarks</span><span class="mr-2">:</span><asp:Label ID="lblRemarks" runat="server"></asp:Label></div>
                </div>

                <%-- Items --%>
                <asp:ListView ID="lvItems" runat="server">
                    <LayoutTemplate>
                        <table class="report-table w-full text-sm border-collapse">
                            <thead class="bg-gray-200">
                                <tr>
                                    <th class="px-2 py-1.5 text-center w-10">SL</th>
                                    <th class="px-2 py-1.5 text-left">Item Name</th>
                                    <th class="px-2 py-1.5 text-left">Specification</th>
                                    <th class="px-2 py-1.5 text-center">Unit</th>
                                    <th class="px-2 py-1.5 text-right">Req. Qty</th>
                                    <th class="px-2 py-1.5 text-right">Approved Qty</th>
                                    <th class="px-2 py-1.5 text-right">Stock Qty</th>
                                    <th class="px-2 py-1.5 text-right">Rate</th>
                                    <th class="px-2 py-1.5 text-center">Currency</th>
                                    <th class="px-2 py-1.5 text-right">Amount</th>
                                    <th class="px-2 py-1.5 text-left">Origin</th>
                                    <th class="px-2 py-1.5 text-left">Remarks</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:PlaceHolder ID="itemPlaceholder" runat="server" />
                            </tbody>
                        </table>
                    </LayoutTemplate>

                    <ItemTemplate>
                        <tr>
                            <td class="px-2 py-1 text-center"><%# Container.DataItemIndex + 1 %></td>
                            <td class="px-2 py-1"><%# Server.HtmlEncode(Convert.ToString(Eval("ItemName"))) %></td>
                            <td class="px-2 py-1"><%# Server.HtmlEncode(Convert.ToString(Eval("ItemSpecification"))) %></td>
                            <td class="px-2 py-1 text-center"><%# Server.HtmlEncode(Convert.ToString(Eval("UnitName"))) %></td>
                            <td class="px-2 py-1 text-right"><%# Eval("ReqQty", "{0:N2}") %></td>
                            <td class="px-2 py-1 text-right"><%# Eval("ApprQty", "{0:N2}") %></td>
                            <td class="px-2 py-1 text-right"><%# Eval("StockQty", "{0:N2}") %></td>
                            <td class="px-2 py-1 text-right"><%# Eval("Rate", "{0:N2}") %></td>
                            <td class="px-2 py-1 text-center"><%# Server.HtmlEncode(Convert.ToString(Eval("CurrencyCode"))) %></td>
                            <td class="px-2 py-1 text-right"><%# Eval("Amount", "{0:N2}") %></td>
                            <td class="px-2 py-1"><%# Server.HtmlEncode(Convert.ToString(Eval("Origin"))) %></td>
                            <td class="px-2 py-1"><%# Server.HtmlEncode(Convert.ToString(Eval("Remarks"))) %></td>
                        </tr>
                    </ItemTemplate>

                    <EmptyDataTemplate>
                        <div class="border border-gray-400 text-center text-gray-500 py-4 text-sm">No item found.</div>
                    </EmptyDataTemplate>
                </asp:ListView>

                <p class="text-sm mt-2 font-semibold">Total Items : <asp:Label ID="lblTotalItems" runat="server"></asp:Label></p>

                <%-- Signature --%>
                <div class="grid grid-cols-3 gap-12 mt-20 text-sm text-center">
                    <div>
                        <div class="border-t border-gray-700 pt-1 font-semibold">Prepared By</div>
                        <div class="text-xs text-gray-600 mt-0.5"><asp:Label ID="lblPreparedBy" runat="server"></asp:Label></div>
                    </div>
                    <div>
                        <div class="border-t border-gray-700 pt-1 font-semibold">Checked By</div>
                    </div>
                    <div>
                        <div class="border-t border-gray-700 pt-1 font-semibold">Approved By</div>
                    </div>
                </div>

                <p class="text-xs text-gray-500 mt-6 text-right">Printed on: <asp:Label ID="lblPrintedOn" runat="server"></asp:Label></p>
            </div>
        </asp:Panel>

    </form>
</body>
</html>
