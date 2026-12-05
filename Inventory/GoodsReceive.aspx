<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="GoodsReceive.aspx.cs" Inherits="Nexa_ERP.Inventory.GoodsReceive" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Goods Receive</title>
    <script src="https://cdn.tailwindcss.com"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/7.3.1/css/all.min.css" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/tom-select@2.3.1/dist/css/tom-select.default.min.css" />
    <style>
        .ts-wrapper.single .ts-control { padding: 4px 8px; border: 1px solid #d1d5db; border-radius: 0.25rem; box-shadow: 0 1px 2px 0 rgb(0 0 0 / 0.05); background-image: none; min-height: 34px; }
        .ts-wrapper.focus .ts-control { border-color: #255C8C; }
        .ts-dropdown { border-radius: 0.25rem; z-index: 50; }
        .ts-dropdown .active { background-color: #255C8C; color: #fff; }
        .info-box { background-color: #f3f4f6; border: 1px solid #d1d5db; border-radius: 0.25rem; padding: 4px 8px; min-height: 34px; font-size: 0.875rem; display: flex; align-items: center; }
        .bad { border-color: #dc2626 !important; background: #fef2f2 !important; }
    </style>
</head>
<body>
    <form id="form1" runat="server" class="min-h-screen p-2 mt-2">

        <asp:HiddenField ID="hfPoId" runat="server" />

        <div class="max-w-[1320px] w-full m-auto mb-2">
            <asp:Panel ID="pnlWho" runat="server" CssClass="flex items-center gap-2 rounded border px-3 py-2 text-sm bg-blue-50 border-blue-200 text-blue-800">
                <i class="fa-solid fa-warehouse"></i>
                <asp:Label ID="lblWho" runat="server"></asp:Label>
            </asp:Panel>
        </div>

        <%-- ========================= Purchase Order List (Receive এর জন্য) ============================ --%>
        <asp:Panel ID="pnlList" runat="server" DefaultButton="btnSearch">
            <div class="max-w-[1320px] w-full m-auto rounded-lg border">
                <div class="bg-[#255C8C] flex justify-between items-center rounded-t-lg px-4 py-2">
                    <p class="text-xl mb-1 font-medium text-white">Goods Receive</p>
                </div>
                <div class="bg-[#ffffff] shadow-xl rounded-b-lg p-4">

                    <fieldset class="grid grid-cols-12 gap-x-3 gap-y-2 border border-gray-400 rounded p-2">
                        <div class="col-span-12 grid grid-cols-1 md:grid-cols-3 lg:grid-cols-5 gap-x-3 gap-y-2 w-full">
                            <div class="flex flex-col gap-0.5 w-full">
                                <label class="text-sm font-medium">Receive Status</label>
                                <asp:DropDownList ID="ddlRcvStatus" runat="server" CssClass="searchable w-full">
                                    <asp:ListItem Value="O" Selected="True">Pending + Partial</asp:ListItem>
                                    <asp:ListItem Value="P">Pending (not received)</asp:ListItem>
                                    <asp:ListItem Value="H">Partially Received</asp:ListItem>
                                    <asp:ListItem Value="C">Completed</asp:ListItem>
                                    <asp:ListItem Value="">All</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="flex flex-col gap-0.5 w-full">
                                <label class="text-sm font-medium">Store</label>
                                <asp:DropDownList ID="ddlStore" runat="server" CssClass="searchable w-full">
                                    <asp:ListItem Value="" Selected="True">--All My Stores--</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="flex flex-col gap-0.5 w-full">
                                <label class="text-sm font-medium">PO No</label>
                                <asp:TextBox ID="txtSearchPoNo" runat="server" MaxLength="30" placeholder="e.g PO No" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox>
                            </div>
                            <div class="flex flex-col gap-0.5 w-full">
                                <label class="text-sm font-medium">Supplier</label>
                                <asp:TextBox ID="txtSearchSupplier" runat="server" MaxLength="100" placeholder="e.g Supplier name" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox>
                            </div>
                            <div class="flex items-end">
                                <asp:LinkButton ID="btnSearch" runat="server" OnClick="btnSearch_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#4F46E5] text-white px-4 py-1.5 shadow-sm hover:bg-[#4338CA] font-medium text-sm no-underline justify-center">
                                    <i class="fa-solid fa-magnifying-glass text-xs"></i><span>Search</span>
                                </asp:LinkButton>
                            </div>
                        </div>
                    </fieldset>

                    <fieldset class="border border-gray-400 rounded p-2 mt-6">
                        <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Purchase Order List (waiting for goods)</legend>
                        <div class="border border-gray-400 bg-gray-300 rounded w-full overflow-x-auto pt-6">
                            <asp:ListView ID="ListView1" runat="server" OnItemCommand="ListView1_ItemCommand">
                                <LayoutTemplate>
                                    <table class="w-full text-sm bg-white whitespace-nowrap">
                                        <thead class="bg-[#255C8C] text-white">
                                            <tr>
                                                <th class="px-2 py-1.5 text-left">PO No</th>
                                                <th class="px-2 py-1.5 text-left">PO Date</th>
                                                <th class="px-2 py-1.5 text-left">Supplier</th>
                                                <th class="px-2 py-1.5 text-left">Requisition</th>
                                                <th class="px-2 py-1.5 text-left">Store</th>
                                                <th class="px-2 py-1.5 text-left">Exp. Delivery</th>
                                                <th class="px-2 py-1.5 text-right">PO Qty</th>
                                                <th class="px-2 py-1.5 text-right">Received</th>
                                                <th class="px-2 py-1.5 text-right">Balance</th>
                                                <th class="px-2 py-1.5 text-left">Receive Status</th>
                                                <th class="px-2 py-1.5 text-center">Action</th>
                                            </tr>
                                        </thead>
                                        <tbody><asp:PlaceHolder ID="itemPlaceholder" runat="server" /></tbody>
                                    </table>
                                </LayoutTemplate>
                                <ItemTemplate>
                                    <tr class="border-b border-gray-200 hover:bg-blue-50">
                                        <td class="px-2 py-1 font-medium"><%#: Eval("PoNo") %></td>
                                        <td class="px-2 py-1"><%#: Eval("PoDate", "{0:dd-MMM-yyyy}") %></td>
                                        <td class="px-2 py-1"><%#: Eval("SupplierName") %></td>
                                        <td class="px-2 py-1"><%#: Eval("RequisitionNo") %></td>
                                        <td class="px-2 py-1"><%#: Eval("StoreName") %></td>
                                        <td class="px-2 py-1"><%#: Eval("DeliveryDate", "{0:dd-MMM-yyyy}") %></td>
                                        <td class="px-2 py-1 text-right"><%#: Eval("PoQty", "{0:N2}") %></td>
                                        <td class="px-2 py-1 text-right"><%#: Eval("ReceivedQty", "{0:N2}") %></td>
                                        <td class="px-2 py-1 text-right"><%#: Eval("BalanceQty", "{0:N2}") %></td>
                                        <td class="px-2 py-1">
                                            <span class='px-2 py-0.5 rounded text-xs font-medium <%# GetRcvBadge(Eval("ReceivedQty"), Eval("BalanceQty")) %>'><%# GetRcvText(Eval("ReceivedQty"), Eval("BalanceQty")) %></span>
                                        </td>
                                        <td class="px-2 py-1 text-center whitespace-nowrap">
                                            <asp:LinkButton ID="lnkOpen" runat="server" CommandName="Open" CommandArgument='<%# Eval("PoId") %>' CausesValidation="false"
                                                Visible='<%# Convert.ToDecimal(Eval("BalanceQty")) > 0 %>'
                                                CssClass="mr-3 inline-flex items-center gap-1 rounded bg-[#16A34A] text-white px-2 py-0.5 text-xs font-medium hover:bg-[#15803D] no-underline">
                                                <i class="fa-solid fa-box-open"></i><span>Receive</span>
                                            </asp:LinkButton>
                                            <asp:LinkButton ID="lnkView" runat="server" CommandName="Open" CommandArgument='<%# Eval("PoId") %>' CausesValidation="false" ToolTip="View"
                                                CssClass="text-[#255C8C] hover:text-[#1d4970] no-underline"><i class="fa-solid fa-eye"></i></asp:LinkButton>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                                <EmptyDataTemplate>
                                    <div class="bg-white text-center text-gray-500 py-4 text-sm">No purchase order found. (Goods can be received only against a Purchase Order created by the Purchase Manager.)</div>
                                </EmptyDataTemplate>
                            </asp:ListView>
                        </div>
                    </fieldset>
                </div>
            </div>
        </asp:Panel>

        <%-- ========================= Receive Detail ============================ --%>
        <asp:Panel ID="pnlDetail" runat="server" Visible="false">
            <div class="max-w-[1320px] w-full m-auto rounded-lg border">
                <div class="bg-[#255C8C] flex justify-between items-center rounded-t-lg px-4 py-2">
                    <p class="text-xl mb-1 font-medium text-white"><asp:Label ID="lblFormTitle" runat="server" Text="Goods Receive"></asp:Label></p>
                    <asp:LinkButton ID="btnBackTop" runat="server" OnClick="btnBack_Click" CausesValidation="false" CssClass="flex gap-2 items-center bg-[#f0f0f0] hover:bg-[#cbd5e1] text-gray-700 px-3 py-2 rounded no-underline font-medium text-sm">
                        <i class="fa-solid fa-arrow-left text-gray-500"></i><span>Back To List</span>
                    </asp:LinkButton>
                </div>

                <div class="bg-[#ffffff] shadow-xl rounded-b-lg p-4">

                    <fieldset class="border border-gray-400 rounded p-2">
                        <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Purchase Order Information</legend>
                        <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-x-3 gap-y-2 w-full">
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">PO No</label><div class="info-box"><asp:Label ID="lblPoNo" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">PO Date</label><div class="info-box"><asp:Label ID="lblPoDate" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Supplier</label><div class="info-box"><asp:Label ID="lblSupplier" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Requisition No</label><div class="info-box"><asp:Label ID="lblReqNo" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Receiving Store</label><div class="info-box"><asp:Label ID="lblStore" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">Currency</label><div class="info-box"><asp:Label ID="lblCurrency" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">PO Created By</label><div class="info-box"><asp:Label ID="lblPoBy" runat="server"></asp:Label></div></div>
                            <div class="flex flex-col gap-0.5"><label class="text-sm font-medium">PO Remarks</label><div class="info-box"><asp:Label ID="lblMasterRemarks" runat="server"></asp:Label></div></div>
                        </div>
                    </fieldset>

                    <asp:Panel ID="pnlMsg" runat="server" Visible="false" CssClass="mt-4 rounded border px-3 py-2 text-sm bg-gray-50 border-gray-300 text-gray-700">
                        <asp:Label ID="lblMsg" runat="server"></asp:Label>
                    </asp:Panel>

                    <fieldset class="border border-gray-400 rounded p-2 mt-6">
                        <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Items to Receive</legend>
                        <div class="border border-gray-400 bg-gray-300 rounded w-full overflow-x-auto pt-6">
                            <asp:ListView ID="ListView2" runat="server">
                                <LayoutTemplate>
                                    <table class="w-full text-sm bg-white">
                                        <thead class="bg-[#255C8C] text-white">
                                            <tr>
                                                <th class="px-2 py-1.5 text-left">#</th>
                                                <th class="px-2 py-1.5 text-left">Item Name</th>
                                                <th class="px-2 py-1.5 text-left">Unit</th>
                                                <th class="px-2 py-1.5 text-right">PO Qty</th>
                                                <th class="px-2 py-1.5 text-right">Already Received</th>
                                                <th class="px-2 py-1.5 text-right">Balance</th>
                                                <th class="px-2 py-1.5 text-right">Receive Qty</th>
                                            </tr>
                                        </thead>
                                        <tbody><asp:PlaceHolder ID="itemPlaceholder" runat="server" /></tbody>
                                    </table>
                                </LayoutTemplate>
                                <ItemTemplate>
                                    <tr class="rcv-row border-b border-gray-200 hover:bg-gray-50" data-balance='<%# Eval("BalanceQty", "{0:0.####}") %>'>
                                        <td class="px-2 py-1"><%# Container.DataItemIndex + 1 %></td>
                                        <td class="px-2 py-1"><%#: Eval("ItemName") %></td>
                                        <td class="px-2 py-1"><%#: Eval("UnitName") %></td>
                                        <td class="px-2 py-1 text-right"><%#: Eval("PoQty", "{0:N2}") %></td>
                                        <td class="px-2 py-1 text-right"><%#: Eval("ReceivedQty", "{0:N2}") %></td>
                                        <td class="px-2 py-1 text-right"><%#: Eval("BalanceQty", "{0:N2}") %></td>
                                        <td class="px-2 py-1 text-right">
                                            <asp:HiddenField ID="hfItemId" runat="server" Value='<%# Eval("ItemId") %>' />
                                            <asp:TextBox ID="txtRcvQty" runat="server" Text='<%# Eval("BalanceQty", "{0:0.####}") %>'
                                                Enabled='<%# CanReceiveNow && Convert.ToDecimal(Eval("BalanceQty")) > 0 %>'
                                                CssClass="rcv-qty w-24 text-right border rounded outline-none border-amber-400 bg-amber-50 px-2 py-0.5 focus:border-[#255C8C]"></asp:TextBox>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                                <EmptyDataTemplate><div class="bg-white text-center text-gray-500 py-4 text-sm">No item found.</div></EmptyDataTemplate>
                            </asp:ListView>
                        </div>
                    </fieldset>

                    <asp:Panel ID="pnlEntry" runat="server">
                        <fieldset class="border border-gray-400 rounded p-2 mt-6">
                            <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Receive Information</legend>
                            <div class="grid grid-cols-1 md:grid-cols-3 gap-x-3 gap-y-2 w-full">
                                <div class="flex flex-col gap-0.5">
                                    <label class="text-sm font-medium">Receive Date</label>
                                    <asp:TextBox ID="txtReceiveDate" runat="server" TextMode="Date" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox>
                                </div>
                                <div class="flex flex-col gap-0.5">
                                    <label class="text-sm font-medium">Challan / Invoice No</label>
                                    <asp:TextBox ID="txtChallan" runat="server" MaxLength="50" placeholder="e.g Challan No" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox>
                                </div>
                                <div class="flex flex-col gap-0.5">
                                    <label class="text-sm font-medium">Remarks <span class="text-gray-400 font-normal">(Cancel করতে হলে আবশ্যক)</span></label>
                                    <asp:TextBox ID="txtRemarks" runat="server" MaxLength="500" placeholder="e.g Remarks" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox>
                                </div>
                            </div>
                        </fieldset>
                    </asp:Panel>

                    <fieldset class="border border-gray-400 rounded p-2 mt-6">
                        <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Receive History</legend>
                        <div class="border border-gray-400 bg-gray-300 rounded w-full overflow-x-auto pt-6">
                            <asp:ListView ID="ListView3" runat="server" OnItemCommand="ListView3_ItemCommand">
                                <LayoutTemplate>
                                    <table class="w-full text-sm bg-white">
                                        <thead class="bg-[#255C8C] text-white">
                                            <tr>
                                                <th class="px-2 py-1.5 text-left">Receive No</th>
                                                <th class="px-2 py-1.5 text-left">Date</th>
                                                <th class="px-2 py-1.5 text-left">Challan</th>
                                                <th class="px-2 py-1.5 text-right">Total Qty</th>
                                                <th class="px-2 py-1.5 text-left">Received By</th>
                                                <th class="px-2 py-1.5 text-left">Status</th>
                                                <th class="px-2 py-1.5 text-left">Remarks</th>
                                                <th class="px-2 py-1.5 text-center">Action</th>
                                            </tr>
                                        </thead>
                                        <tbody><asp:PlaceHolder ID="itemPlaceholder" runat="server" /></tbody>
                                    </table>
                                </LayoutTemplate>
                                <ItemTemplate>
                                    <tr class="border-b border-gray-200">
                                        <td class="px-2 py-1"><%#: Eval("ReceiveNo") %></td>
                                        <td class="px-2 py-1"><%#: Eval("ReceiveDate", "{0:dd-MMM-yyyy}") %></td>
                                        <td class="px-2 py-1"><%#: Eval("ChallanNo") %></td>
                                        <td class="px-2 py-1 text-right"><%#: Eval("TotalQty", "{0:N2}") %></td>
                                        <td class="px-2 py-1"><%#: Eval("ReceivedBy") %></td>
                                        <td class="px-2 py-1">
                                            <span class='px-2 py-0.5 rounded text-xs font-medium <%# Convert.ToInt32(Eval("StatusId")) == 1 ? "bg-green-100 text-green-700" : "bg-red-100 text-red-700" %>'><%# Convert.ToInt32(Eval("StatusId")) == 1 ? "Received" : "Cancelled" %></span>
                                        </td>
                                        <td class="px-2 py-1"><%#: Eval("Remarks") %></td>
                                        <td class="px-2 py-1 text-center">
                                            <asp:LinkButton ID="lnkCancel" runat="server" CommandName="CancelRcv" CommandArgument='<%# Eval("ReceiveId") %>' CausesValidation="false"
                                                Visible='<%# Convert.ToInt32(Eval("StatusId")) == 1 && CanReceiveNow %>'
                                                OnClientClick="return confirm('Cancel this receive? Stock will be reversed.');"
                                                CssClass="inline-flex items-center gap-1 rounded bg-[#DC2626] text-white px-2 py-0.5 text-xs font-medium hover:bg-[#B91C1C] no-underline">
                                                <i class="fa-solid fa-ban"></i><span>Cancel</span>
                                            </asp:LinkButton>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                                <EmptyDataTemplate><div class="bg-white text-center text-gray-500 py-4 text-sm">Nothing received yet.</div></EmptyDataTemplate>
                            </asp:ListView>
                        </div>
                    </fieldset>

                    <div class="flex justify-between items-center mt-6">
                        <asp:LinkButton ID="btnBack" runat="server" OnClick="btnBack_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#6B7280] text-white px-4 py-1.5 shadow-sm hover:bg-[#4B5563] font-medium text-sm no-underline">
                            <i class="fa-solid fa-arrow-left"></i><span>Back</span>
                        </asp:LinkButton>
                        <asp:LinkButton ID="btnReceive" runat="server" OnClick="btnReceive_Click" OnClientClick="return validateRcv() &amp;&amp; confirm('Receive these items into stock?');" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#16A34A] text-white px-4 py-1.5 shadow-sm hover:bg-[#15803D] font-medium text-sm no-underline">
                            <i class="fa-solid fa-box-open"></i><span>Receive</span>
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

// Receive Qty, Balance এর বেশি হলে সাথে সাথে লাল দেখাবে (সার্ভার/DB তেও আবার যাচাই হয়)
function checkRcv() {
    var any = false, bad = false;
    document.querySelectorAll('tr.rcv-row').forEach(function (tr) {
        var box = tr.querySelector('.rcv-qty');
        if (!box || box.disabled) return;
        var q = num(box.value), over = q < 0 || q > num(tr.getAttribute('data-balance'));
        box.classList.toggle('bad', over);
        if (over) bad = true;
        if (q > 0) any = true;
    });
    return { any: any, bad: bad };
}

function validateRcv() {
    var r = checkRcv();
    if (r.bad) { alert('লাল চিহ্নিত Receive Qty ঠিক করুন (Balance এর বেশি হবে না)।'); return false; }
    if (!r.any) { alert('Enter at least one Receive Qty.'); return false; }
    return true;
}

document.addEventListener('input', function (e) {
    if (e.target.classList && e.target.classList.contains('rcv-qty')) checkRcv();
});
document.addEventListener('keydown', function (e) {
    if (e.key === 'Enter' && e.target.closest && e.target.closest('tr.rcv-row')) e.preventDefault();
});
checkRcv();
</script>
</body>
</html>
