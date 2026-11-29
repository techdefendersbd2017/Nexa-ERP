<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="purchaseRequisitionApprovalSetup.aspx.cs" Inherits="Nexa_ERP.MasterConfiguration.ApprovalLayerSetup.purchaseRequisitionApprovalSetup" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Approval Layer Setup</title>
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
    </style>
</head>
<body>
    <form id="form1" runat="server" class="min-h-screen p-2 mt-2">
        <asp:HiddenField ID="hfUserId" runat="server" />

        <div class="max-w-[1320px] w-full m-auto rounded-lg border">

            <div class="bg-[#255C8C] flex justify-between items-center rounded-t-lg px-4 py-2">
                <p class="text-xl mb-1 font-medium text-white">Purchase Requisition — Approval Layer Setup</p>
            </div>

            <div class="bg-[#ffffff] shadow-xl rounded-b-lg p-4">

                <%-- ========== Department & Add Layer ============ --%>
                <fieldset class="border border-gray-400 rounded p-2">
                    <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Layer Configuration</legend>

                    <div class="grid grid-cols-3 gap-x-3 gap-y-2">
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Department</label>
                            <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="searchable w-full"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlDepartment_SelectedIndexChanged">
                                <asp:ListItem Value="" Selected="True">--Select Department--</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Approver Role (পরের Level)</label>
                            <asp:DropDownList ID="ddlRole" runat="server" CssClass="searchable w-full">
                                <asp:ListItem Value="" Selected="True">--Select Role--</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="flex items-end">
                            <asp:LinkButton ID="btnAddLayer" runat="server" OnClick="btnAddLayer_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#16A34A] text-white px-4 py-1.5 shadow-sm hover:bg-[#15803D] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                                <i class="fa-solid fa-plus text-xs"></i>
                                <span>Add Level</span>
                            </asp:LinkButton>
                        </div>
                    </div>

                    <p class="text-xs text-gray-500 mt-2">
                        একটি Department এ যত খুশি Level রাখা যাবে (২, ৩ বা আরও বেশি)। Level ১ থেকে ক্রমানুসারে Approval হবে।
                        পরিবর্তন শুধু এরপর Submit হওয়া Requisition এ প্রযোজ্য হবে; আগে Submit হওয়া গুলো আগের Chain এই চলবে।
                    </p>

                    <div class="border border-gray-400 bg-gray-300 rounded w-full overflow-x-auto pt-6 mt-3">
                        <asp:ListView ID="ListView1" runat="server" OnItemCommand="ListView1_ItemCommand">
                            <LayoutTemplate>
                                <table class="w-full text-sm bg-white">
                                    <thead class="bg-[#255C8C] text-white">
                                        <tr>
                                            <th class="px-2 py-1.5 text-left w-24">Level</th>
                                            <th class="px-2 py-1.5 text-left">Approver Role</th>
                                            <th class="px-2 py-1.5 text-center w-40">Action</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <asp:PlaceHolder ID="itemPlaceholder" runat="server" />
                                    </tbody>
                                </table>
                            </LayoutTemplate>
                            <ItemTemplate>
                                <tr class="border-b border-gray-200 hover:bg-gray-50">
                                    <td class="px-2 py-1">Level <%# Eval("LevelNo") %></td>
                                    <td class="px-2 py-1"><%# Eval("RoleName") %></td>
                                    <td class="px-2 py-1 text-center whitespace-nowrap">
                                        <asp:LinkButton ID="lnkUp" runat="server" CommandName="Up" CommandArgument='<%# Eval("LayerId") %>' CausesValidation="false" ToolTip="Move Up" CssClass="text-gray-600 hover:text-gray-900 no-underline">
                                            <i class="fa-solid fa-arrow-up"></i>
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="lnkDown" runat="server" CommandName="Down" CommandArgument='<%# Eval("LayerId") %>' CausesValidation="false" ToolTip="Move Down" CssClass="ml-3 text-gray-600 hover:text-gray-900 no-underline">
                                            <i class="fa-solid fa-arrow-down"></i>
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteLayer" CommandArgument='<%# Eval("LayerId") %>' CausesValidation="false"
                                            OnClientClick="return confirm('Remove this level?');" ToolTip="Remove" CssClass="ml-3 text-red-600 hover:text-red-800 no-underline">
                                            <i class="fa-solid fa-trash"></i>
                                        </asp:LinkButton>
                                    </td>
                                </tr>
                            </ItemTemplate>
                            <EmptyDataTemplate>
                                <div class="bg-white text-center text-gray-500 py-4 text-sm">এই Department এর জন্য কোনো Approval Level নেই।</div>
                            </EmptyDataTemplate>
                        </asp:ListView>
                    </div>
                </fieldset>

                <%-- ========== All Departments Summary ============ --%>
                <fieldset class="border border-gray-400 rounded p-2 mt-6">
                    <legend class="text-sm font-medium px-2 text-[#255C8C] italic">All Departments</legend>
                    <div class="border border-gray-400 bg-gray-300 rounded w-full overflow-x-auto pt-6">
                        <asp:ListView ID="ListView2" runat="server" OnItemCommand="ListView2_ItemCommand">
                            <LayoutTemplate>
                                <table class="w-full text-sm bg-white">
                                    <thead class="bg-[#255C8C] text-white">
                                        <tr>
                                            <th class="px-2 py-1.5 text-left">Department</th>
                                            <th class="px-2 py-1.5 text-center w-24">Levels</th>
                                            <th class="px-2 py-1.5 text-left">Approval Chain</th>
                                            <th class="px-2 py-1.5 text-center w-28">Action</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <asp:PlaceHolder ID="itemPlaceholder" runat="server" />
                                    </tbody>
                                </table>
                            </LayoutTemplate>
                            <ItemTemplate>
                                <tr class="border-b border-gray-200 hover:bg-blue-50">
                                    <td class="px-2 py-1"><%# Eval("DepartmentName") %></td>
                                    <td class="px-2 py-1 text-center"><%# Eval("TotalLevels") %></td>
                                    <td class="px-2 py-1"><%# string.IsNullOrEmpty(Convert.ToString(Eval("Chain"))) ? "<span class='text-red-500'>Not configured</span>" : Eval("Chain") %></td>
                                    <td class="px-2 py-1 text-center">
                                        <asp:LinkButton ID="lnkConfigure" runat="server" CommandName="Configure" CommandArgument='<%# Eval("DepartmentId") %>' CausesValidation="false" CssClass="text-[#255C8C] hover:text-[#1d4970] no-underline text-sm">
                                            <i class="fa-solid fa-gear"></i> Configure
                                        </asp:LinkButton>
                                    </td>
                                </tr>
                            </ItemTemplate>
                            <EmptyDataTemplate>
                                <div class="bg-white text-center text-gray-500 py-4 text-sm">No department found.</div>
                            </EmptyDataTemplate>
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
