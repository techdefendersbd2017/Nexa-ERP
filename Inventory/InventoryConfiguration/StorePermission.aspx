<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StorePermission.aspx.cs" Inherits="Nexa_ERP.Inventory.InventoryConfiguration.StorePermission" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Store Permission</title>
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
        <asp:HiddenField ID="hfPermissionId" runat="server" />

        <div class="max-w-[1320px] w-full m-auto rounded-lg border">
            <div class="bg-[#255C8C] rounded-t-lg px-4 py-2">
                <p class="text-xl mb-1 font-medium text-white">Store Permission Setup</p>
            </div>
            <div class="bg-[#ffffff] shadow-xl rounded-b-lg p-4">

                <fieldset class="border border-gray-400 rounded p-2">
                    <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Permission</legend>
                    <div class="grid grid-cols-4 gap-x-3 gap-y-2 w-full">
                        <div class="flex flex-col gap-0.5">
                            <label class="text-sm font-medium">Permission By</label>
                            <asp:RadioButtonList ID="rblType" runat="server" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rblType_Changed" CssClass="text-sm">
                                <asp:ListItem Value="R" Selected="True">Role</asp:ListItem>
                                <asp:ListItem Value="U">User</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <asp:Panel ID="pnlRole" runat="server" CssClass="flex flex-col gap-0.5">
                            <label class="text-sm font-medium">Role</label>
                            <asp:DropDownList ID="ddlRole" runat="server" CssClass="searchable w-full"></asp:DropDownList>
                        </asp:Panel>
                        <asp:Panel ID="pnlUser" runat="server" Visible="false" CssClass="flex flex-col gap-0.5">
                            <label class="text-sm font-medium">User Id</label>
                            <asp:TextBox ID="txtUserId" runat="server" placeholder="User Id or Username" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox>
                        </asp:Panel>
                        <div class="flex flex-col gap-0.5">
                            <label class="text-sm font-medium">Store</label>
                            <asp:DropDownList ID="ddlStore" runat="server" CssClass="searchable w-full"></asp:DropDownList>
                        </div>
                        <div class="flex items-end gap-5 text-sm col-span-4 pb-1.5">
                            <asp:CheckBox ID="chkReq" runat="server" Checked="true" Text=" Requisition" />
                            <asp:CheckBox ID="chkRcv" runat="server" Text=" Receive" />
                            <asp:CheckBox ID="chkIss" runat="server" Text=" Issue" />
                            <asp:CheckBox ID="chkActive" runat="server" Checked="true" Text=" Active" />
                        </div>
                    </div>
                    <div class="flex gap-3 mt-3">
                        <asp:LinkButton ID="btnSave" runat="server" OnClick="btnSave_Click" CssClass="flex items-center gap-1.5 rounded bg-[#16A34A] text-white px-4 py-1.5 shadow-sm hover:bg-[#15803D] font-medium text-sm no-underline">
                            <i class="fa-solid fa-floppy-disk"></i><span>Save</span>
                        </asp:LinkButton>
                        <asp:LinkButton ID="btnClear" runat="server" OnClick="btnClear_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#6B7280] text-white px-4 py-1.5 shadow-sm hover:bg-[#4B5563] font-medium text-sm no-underline">
                            <i class="fa-solid fa-rotate-left"></i><span>Clear</span>
                        </asp:LinkButton>
                    </div>
                </fieldset>

                <fieldset class="border border-gray-400 rounded p-2 mt-6">
                    <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Permission List</legend>
                    <div class="border border-gray-400 bg-gray-300 rounded w-full overflow-x-auto pt-6">
                        <asp:ListView ID="ListView1" runat="server" OnItemCommand="ListView1_ItemCommand">
                            <LayoutTemplate>
                                <table class="w-full text-sm bg-white">
                                    <thead class="bg-[#255C8C] text-white">
                                        <tr>
                                            <th class="px-2 py-1.5 text-left">Type</th>
                                            <th class="px-2 py-1.5 text-left">Role / User</th>
                                            <th class="px-2 py-1.5 text-left">Store</th>
                                            <th class="px-2 py-1.5 text-center">Requisition</th>
                                            <th class="px-2 py-1.5 text-center">Receive</th>
                                            <th class="px-2 py-1.5 text-center">Issue</th>
                                            <th class="px-2 py-1.5 text-center">Active</th>
                                            <th class="px-2 py-1.5 text-center">Action</th>
                                        </tr>
                                    </thead>
                                    <tbody><asp:PlaceHolder ID="itemPlaceholder" runat="server" /></tbody>
                                </table>
                            </LayoutTemplate>
                            <ItemTemplate>
                                <tr class="border-b border-gray-200 hover:bg-blue-50">
                                    <td class="px-2 py-1"><span class='px-2 py-0.5 rounded text-xs font-medium <%# Eval("PermType").ToString() == "User" ? "bg-purple-100 text-purple-700" : "bg-blue-100 text-blue-700" %>'><%# Eval("PermType") %></span></td>
                                    <td class="px-2 py-1"><%#: Eval("Target") %></td>
                                    <td class="px-2 py-1"><%#: Eval("StoreName") %></td>
                                    <td class="px-2 py-1 text-center"><%# Yes(Eval("CanRequisition")) %></td>
                                    <td class="px-2 py-1 text-center"><%# Yes(Eval("CanReceive")) %></td>
                                    <td class="px-2 py-1 text-center"><%# Yes(Eval("CanIssue")) %></td>
                                    <td class="px-2 py-1 text-center"><%# Yes(Eval("IsActive")) %></td>
                                    <td class="px-2 py-1 text-center whitespace-nowrap">
                                        <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditP" CommandArgument='<%# Eval("PermissionId") %>' CausesValidation="false" ToolTip="Edit" CssClass="mr-3 text-[#255C8C] no-underline"><i class="fa-solid fa-pen-to-square"></i></asp:LinkButton>
                                        <asp:LinkButton ID="lnkDel" runat="server" CommandName="DelP" CommandArgument='<%# Eval("PermissionId") %>' CausesValidation="false" ToolTip="Delete" OnClientClick="return confirm('Delete this permission?');" CssClass="text-red-600 no-underline"><i class="fa-solid fa-trash"></i></asp:LinkButton>
                                    </td>
                                </tr>
                            </ItemTemplate>
                            <EmptyDataTemplate><div class="bg-white text-center text-gray-500 py-4 text-sm">No permission set.</div></EmptyDataTemplate>
                        </asp:ListView>
                    </div>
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



