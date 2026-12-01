<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="purchaseRequisitionApprovalSetup.aspx.cs" Inherits="Nexa_ERP.MasterConfiguration.ApprovalLayerSetup.purchaseRequisitionApprovalSetup" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Purchase Requisition Approval Layer Setup</title>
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
        .ts-dropdown .active .sub { color: #dbeafe; }

        /* User / Role বাটন */
        .seg { display: inline-flex; background: #f3f4f6; border: 1px solid #d1d5db; border-radius: .25rem; padding: 2px; height: 34px; }
        .seg input { position: absolute; opacity: 0; }
        .seg label { flex: 1; display: flex; align-items: center; justify-content: center; padding: 0 12px; border-radius: .2rem; cursor: pointer; font-weight: 500; color: #4b5563; }
        .seg input:checked + label { background: #255C8C; color: #fff; }
        .seg input:focus-visible + label { outline: 2px solid #f59e0b; }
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

                    <div class="grid grid-cols-1 md:grid-cols-12 gap-x-3 gap-y-2">
                        <div class="md:col-span-3 flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Department</label>
                            <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="searchable w-full"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlDepartment_SelectedIndexChanged">
                                <asp:ListItem Value="" Selected="True">--Select Department--</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="md:col-span-2 flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Add To</label>
                            <asp:DropDownList ID="ddlLevel" runat="server" CssClass="searchable w-full"></asp:DropDownList>
                        </div>

                        <div class="md:col-span-2 flex flex-col gap-0.5">
                            <label class="text-sm font-medium">Approver By</label>
                            <asp:RadioButtonList ID="rblType" runat="server" RepeatLayout="Flow" RepeatDirection="Horizontal"
                                AutoPostBack="true" OnSelectedIndexChanged="rblType_Changed" CssClass="seg text-sm">
                                <asp:ListItem Value="R" Selected="True">Role</asp:ListItem>
                                <asp:ListItem Value="U">User</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>

                        <asp:Panel ID="pnlRole" runat="server" CssClass="md:col-span-3 flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Approver Role (পরের Level)</label>
                            <asp:DropDownList ID="ddlRole" runat="server" CssClass="searchable w-full"></asp:DropDownList>
                        </asp:Panel>

                        <asp:Panel ID="pnlUser" runat="server" Visible="false" CssClass="md:col-span-3 flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Approver User (পরের Level)</label>
                            <asp:DropDownList ID="ddlUser" runat="server" CssClass="user-search w-full"></asp:DropDownList>
                        </asp:Panel>

                        <div class="md:col-span-2 flex items-end">
                            <asp:LinkButton ID="btnAddLayer" runat="server" OnClick="btnAddLayer_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#16A34A] text-white px-4 py-1.5 shadow-sm hover:bg-[#15803D] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                                <i class="fa-solid fa-plus text-xs"></i>
                                <span>Add Level</span>
                            </asp:LinkButton>
                        </div>
                    </div>

                    <p class="text-xs text-gray-500 mt-2">
                        একটি Department এ সর্বোচ্চ ৪টি Level রাখা যাবে। প্রতিটি Level এ Role অথবা নির্দিষ্ট User দেওয়া যাবে। Level ১ থেকে ক্রমানুসারে Approval হবে; শেষ Level টিই Final। একই Level এ একাধিক Role/User রাখতে "Add To" থেকে সেই Level বেছে নিন — ওই Level এর যেকোনো একজন Approve করলেই পরের Level এ যাবে।
                        পরিবর্তন শুধু এরপর Submit হওয়া Requisition এ প্রযোজ্য হবে; আগে Submit হওয়া গুলো আগের Chain এই চলবে।
                    </p>

                    <div class="border border-gray-400 bg-gray-300 rounded w-full overflow-x-auto pt-6 mt-3">
                        <asp:ListView ID="ListView1" runat="server" OnItemCommand="ListView1_ItemCommand">
                            <LayoutTemplate>
                                <table class="w-full text-sm bg-white">
                                    <thead class="bg-[#255C8C] text-white">
                                        <tr>
                                            <th class="px-2 py-1.5 text-left w-40">Level</th>
                                            <th class="px-2 py-1.5 text-left w-24">Type</th>
                                            <th class="px-2 py-1.5 text-left">Approver</th>
                                            <th class="px-2 py-1.5 text-center w-40">Action</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <asp:PlaceHolder ID="itemPlaceholder" runat="server" />
                                    </tbody>
                                </table>
                            </LayoutTemplate>
                            <ItemTemplate>
                                <tr class='border-b border-gray-200 hover:bg-gray-50 <%# (bool)Eval("IsFirst") ? "border-t-2 border-t-gray-400" : "" %>'>
                                    <td class="px-2 py-1 font-medium"><%# (bool)Eval("IsFirst") ? "Level " + Eval("LevelNo") + ((bool)Eval("IsFinal") ? " <span class='ml-1 px-2 py-0.5 rounded-full text-xs font-medium bg-green-100 text-green-700'>Final</span>" : "") : "" %></td>
                                    <td class="px-2 py-1"><span class='px-2 py-0.5 rounded-full text-xs font-medium <%# Eval("ApproverType").ToString() == "User" ? "bg-purple-100 text-purple-700" : "bg-blue-100 text-blue-700" %>'><%#: Eval("ApproverType") %></span></td>
                                    <td class="px-2 py-1">
                                        <div class="font-medium"><%#: Eval("ApproverName") %></div>
                                        <div class="text-xs text-gray-500"><%#: Eval("SubText") %></div>
                                    </td>
                                    <td class="px-2 py-1 text-center whitespace-nowrap">
                                        <asp:LinkButton ID="lnkUp" runat="server" CommandName="Up" CommandArgument='<%# Eval("LayerId") %>' Visible='<%# (bool)Eval("IsFirst") %>' CausesValidation="false" ToolTip="Move Level Up" CssClass="text-gray-600 hover:text-gray-900 no-underline">
                                            <i class="fa-solid fa-arrow-up"></i>
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="lnkDown" runat="server" CommandName="Down" CommandArgument='<%# Eval("LayerId") %>' Visible='<%# (bool)Eval("IsFirst") %>' CausesValidation="false" ToolTip="Move Level Down" CssClass="ml-3 text-gray-600 hover:text-gray-900 no-underline">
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
                                    <td class="px-2 py-1"><%#: Eval("DepartmentName") %></td>
                                    <td class="px-2 py-1 text-center"><%# Eval("TotalLevels") %></td>
                                    <td class="px-2 py-1"><%# string.IsNullOrEmpty(Convert.ToString(Eval("Chain"))) ? "<span class='text-red-500'>Not configured</span>" : Server.HtmlEncode(Convert.ToString(Eval("Chain"))) %></td>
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
// Department ও Role ড্রপডাউন
document.querySelectorAll('select.searchable').forEach(function (el) {
    new TomSelect(el, { create: false, allowEmptyOption: true, maxOptions: null, sortField: null });
});

// User সাজেশন : Option Text = "UserName|Full Name|UserId"
document.querySelectorAll('select.user-search').forEach(function (el) {
    function parts(data) {
        var p = data.text.split('|');
        return { user: p[0] || '', name: p[1] || '', id: p[2] || '' };
    }
    new TomSelect(el, {
        create: false,
        maxOptions: 50,
        searchField: ['text'],
        placeholder: 'User Name বা Name টাইপ করুন...',
        render: {
            option: function (data, escape) {
                var u = parts(data);
                return '<div><div class="font-medium">' + escape(u.name || u.user) + '</div>' +
                    '<div class="sub text-xs text-gray-500">' + escape(u.user) +
                    (u.id && u.id !== u.user ? ' &middot; ID: ' + escape(u.id) : '') + '</div></div>';
            },
            item: function (data, escape) {
                var u = parts(data);
                return '<div>' + escape(u.user) + (u.name ? ' — ' + escape(u.name) : '') + '</div>';
            },
            no_results: function () {
                return '<div class="no-results">কোনো User পাওয়া যায়নি</div>';
            }
        }
    });
});
</script>
</body>
</html>
