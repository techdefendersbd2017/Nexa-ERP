<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StockReport.aspx.cs" Inherits="Nexa_ERP.Inventory.StoreReports.StockReport" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Stock Report</title>
    <script src="https://cdn.tailwindcss.com"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/7.3.1/css/all.min.css" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/tom-select@2.3.1/dist/css/tom-select.default.min.css" />
    <style>
        .ts-wrapper.single .ts-control { padding: 4px 8px; border: 1px solid #d1d5db; border-radius: 0.25rem; box-shadow: 0 1px 2px 0 rgb(0 0 0 / 0.05); background-image: none; min-height: 34px; }
        .ts-dropdown .active { background-color: #255C8C; color: #fff; }
    </style>
</head>
<body>
    <form id="form1" runat="server" class="min-h-screen p-2 mt-2">
        <div class="max-w-[1320px] w-full m-auto mb-2">
            <asp:Panel ID="pnlWho" runat="server" CssClass="flex items-center gap-2 rounded border px-3 py-2 text-sm bg-blue-50 border-blue-200 text-blue-800">
                <i class="fa-solid fa-boxes-stacked"></i><asp:Label ID="lblWho" runat="server"></asp:Label>
            </asp:Panel>
        </div>

        <div class="max-w-[1320px] w-full m-auto rounded-lg border">
            <div class="bg-[#255C8C] rounded-t-lg px-4 py-2">
                <p class="text-xl mb-1 font-medium text-white">Stock Report</p>
            </div>
            <div class="bg-[#ffffff] shadow-xl rounded-b-lg p-4">

                <fieldset class="border border-gray-400 rounded p-2">
                    <div class="grid grid-cols-5 gap-x-3 gap-y-2 w-full">
                        <div class="flex flex-col gap-0.5">
                            <label class="text-sm font-medium">Store</label>
                            <asp:DropDownList ID="ddlStore" runat="server" CssClass="searchable w-full">
                                <asp:ListItem Value="" Selected="True">--All My Stores--</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="flex flex-col gap-0.5">
                            <label class="text-sm font-medium">Item Name</label>
                            <asp:TextBox ID="txtItem" runat="server" placeholder="e.g Item Name" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-0.5">
                            <label class="text-sm font-medium">From</label>
                            <asp:TextBox ID="txtFrom" runat="server" TextMode="Date" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-0.5">
                            <label class="text-sm font-medium">To</label>
                            <asp:TextBox ID="txtTo" runat="server" TextMode="Date" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox>
                        </div>
                        <div class="flex items-end gap-2">
                            <asp:LinkButton ID="btnSearch" runat="server" OnClick="btnSearch_Click" CssClass="flex items-center gap-1.5 rounded bg-[#4F46E5] text-white px-4 py-1.5 shadow-sm hover:bg-[#4338CA] font-medium text-sm no-underline">
                                <i class="fa-solid fa-magnifying-glass text-xs"></i><span>Show</span>
                            </asp:LinkButton>
                            <asp:CheckBox ID="chkHideZero" runat="server" Checked="true" Text=" Hide zero" CssClass="text-sm" />
                        </div>
                    </div>
                </fieldset>

                <fieldset class="border border-gray-400 rounded p-2 mt-6">
                    <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Stock Summary</legend>
                    <div class="border border-gray-400 bg-gray-300 rounded w-full overflow-x-auto pt-6">
                        <asp:ListView ID="ListView1" runat="server">
                            <LayoutTemplate>
                                <table class="w-full text-sm bg-white">
                                    <thead class="bg-[#255C8C] text-white">
                                        <tr>
                                            <th class="px-2 py-1.5 text-left">#</th>
                                            <th class="px-2 py-1.5 text-left">Store</th>
                                            <th class="px-2 py-1.5 text-left">Item Name</th>
                                            <th class="px-2 py-1.5 text-left">Unit</th>
                                            <th class="px-2 py-1.5 text-right">Opening</th>
                                            <th class="px-2 py-1.5 text-right">Received (In)</th>
                                            <th class="px-2 py-1.5 text-right">Issued (Out)</th>
                                            <th class="px-2 py-1.5 text-right">Closing</th>
                                            <th class="px-2 py-1.5 text-right">Value</th>
                                        </tr>
                                    </thead>
                                    <tbody><asp:PlaceHolder ID="itemPlaceholder" runat="server" /></tbody>
                                </table>
                            </LayoutTemplate>
                            <ItemTemplate>
                                <tr class="border-b border-gray-200 hover:bg-blue-50">
                                    <td class="px-2 py-1"><%# Container.DataItemIndex + 1 %></td>
                                    <td class="px-2 py-1"><%# Eval("StoreName") %></td>
                                    <td class="px-2 py-1"><%# Eval("ItemName") %></td>
                                    <td class="px-2 py-1"><%# Eval("UnitName") %></td>
                                    <td class="px-2 py-1 text-right"><%# Eval("Opening", "{0:N2}") %></td>
                                    <td class="px-2 py-1 text-right text-green-700"><%# Eval("QtyIn", "{0:N2}") %></td>
                                    <td class="px-2 py-1 text-right text-red-700"><%# Eval("QtyOut", "{0:N2}") %></td>
                                    <td class="px-2 py-1 text-right font-semibold"><%# Eval("Closing", "{0:N2}") %></td>
                                    <td class="px-2 py-1 text-right"><%# Eval("StockValue", "{0:N2}") %></td>
                                </tr>
                            </ItemTemplate>
                            <EmptyDataTemplate><div class="bg-white text-center text-gray-500 py-4 text-sm">No stock found.</div></EmptyDataTemplate>
                        </asp:ListView>
                    </div>
                    <div class="text-right text-sm font-semibold mt-2 pr-2">Total Stock Value: <asp:Label ID="lblTotal" runat="server" Text="0.00"></asp:Label></div>
                </fieldset>
            </div>
        </div>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/tom-select@2.3.1/dist/js/tom-select.complete.min.js"></script>
    <script>
document.querySelectorAll('select.searchable').forEach(function (el) {
    new TomSelect(el, { create: false, allowEmptyOption: true, maxOptions: null, sortField: null });
});
</script>
</body>
</html>
