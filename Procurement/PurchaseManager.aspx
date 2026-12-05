<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="purchaseManager.aspx.cs" Inherits="Nexa_ERP.Procurement.purchaseManager" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Purchase Manager Setup</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <script src="https://cdn.tailwindcss.com"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/7.3.1/css/all.min.css" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/tom-select@2.3.1/dist/css/tom-select.default.min.css" />
    <style>
        /* Tom Select */
        .ts-wrapper.single .ts-control { padding: 7px 10px; border: 1px solid #d1d5db; border-radius: .375rem; box-shadow: 0 1px 2px 0 rgb(0 0 0 / .05); background: #fff; min-height: 38px; }
        .ts-wrapper.single.focus .ts-control { border-color: #255C8C; box-shadow: 0 0 0 3px rgb(37 92 140 / .15); }
        .ts-dropdown { border-radius: .375rem; box-shadow: 0 10px 25px rgb(0 0 0 / .12); }
        .ts-dropdown .active { background-color: #255C8C; color: #fff; }
        .ts-dropdown .active .sub { color: #dbeafe; }
        .ts-dropdown .highlight { background: #fde68a; color: #111827; border-radius: 2px; }

        /* User / Role বাটন */
        .seg { display: inline-flex; background: #f3f4f6; border: 1px solid #d1d5db; border-radius: .375rem; padding: 3px; height: 38px; }
        .seg input { position: absolute; opacity: 0; }
        .seg label { flex: 1; display: flex; align-items: center; justify-content: center; border-radius: .25rem; cursor: pointer; font-weight: 500; color: #4b5563; }
        .seg input:checked + label { background: #255C8C; color: #fff; }
        .seg input:focus-visible + label { outline: 2px solid #f59e0b; }

        /* Active সুইচ */
        .switch { display: inline-flex; align-items: center; gap: 8px; height: 38px; }
        .switch input { appearance: none; width: 40px; height: 22px; border-radius: 999px; background: #d1d5db; position: relative; cursor: pointer; transition: .2s; }
        .switch input::after { content: ""; position: absolute; top: 2px; left: 2px; width: 18px; height: 18px; border-radius: 50%; background: #fff; transition: .2s; }
        .switch input:checked { background: #16A34A; }
        .switch input:checked::after { left: 20px; }
        .switch input:focus-visible { outline: 2px solid #f59e0b; }
        .switch label { cursor: pointer; font-weight: 500; }
    </style>
</head>
<body class="bg-slate-100 text-gray-800">
    <form id="form1" runat="server" class="min-h-screen p-3">
        <asp:HiddenField ID="hfManagerId" runat="server" />

        <div class="max-w-[1320px] w-full m-auto space-y-4">

            <!-- Header -->
            <div class="bg-gradient-to-r from-[#255C8C] to-[#3479b5] rounded-lg px-5 py-4 shadow flex items-center gap-3">
                <div class="w-10 h-10 rounded-lg bg-white/15 flex items-center justify-center text-white text-lg">
                    <i class="fa-solid fa-user-tie"></i>
                </div>
                <div>
                    <p class="text-xl font-semibold text-white">Purchase Manager Setup</p>
                    <p class="text-xs text-blue-100">Purchase Order তৈরি ও Cancel করার অনুমতি</p>
                </div>
            </div>

            <div class="rounded-lg border-l-4 border-blue-500 bg-blue-50 px-4 py-2.5 text-sm text-blue-900 flex gap-2">
                <i class="fa-solid fa-circle-info mt-1"></i>
                <span>শুধু Purchase Manager Purchase Order তৈরি ও Cancel করতে পারবে। User এর নিজের সারি থাকলে Role এর সারি উপেক্ষিত হয়
                (Role Manager হলেও কোনো User কে বন্ধ করতে চাইলে তার নামে <b>Active</b> বন্ধ করে Save করুন)।</span>
            </div>

            <!-- Entry form -->
            <div class="bg-white rounded-lg shadow border border-gray-200">
                <div class="px-4 py-2.5 border-b border-gray-200 font-semibold text-[#255C8C]">
                    <i class="fa-solid fa-user-plus mr-1"></i> <span id="formTitle">নতুন Purchase Manager</span>
                </div>
                <div class="p-4">
                    <div class="grid grid-cols-1 md:grid-cols-12 gap-4">
                        <div class="md:col-span-2 flex flex-col gap-1">
                            <label class="text-sm font-medium">Manager By</label>
                            <asp:RadioButtonList ID="rblType" runat="server" RepeatLayout="Flow" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rblType_Changed" CssClass="seg text-sm">
                                <asp:ListItem Value="U" Selected="True">User</asp:ListItem>
                                <asp:ListItem Value="R">Role</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <asp:Panel ID="pnlUser" runat="server" CssClass="md:col-span-4 flex flex-col gap-1">
                            <label class="text-sm font-medium">User Name / Name <span class="text-red-500">*</span></label>
                            <asp:DropDownList ID="ddlUser" runat="server" CssClass="user-search w-full"></asp:DropDownList>
                        </asp:Panel>
                        <asp:Panel ID="pnlRole" runat="server" Visible="false" CssClass="md:col-span-4 flex flex-col gap-1">
                            <label class="text-sm font-medium">Role <span class="text-red-500">*</span></label>
                            <asp:DropDownList ID="ddlRole" runat="server" CssClass="searchable w-full"></asp:DropDownList>
                        </asp:Panel>
                        <div class="md:col-span-4 flex flex-col gap-1">
                            <label class="text-sm font-medium">Remarks</label>
                            <asp:TextBox ID="txtRemarks" runat="server" MaxLength="200" placeholder="e.g Remarks" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                        </div>
                        <div class="md:col-span-2 flex flex-col gap-1">
                            <span class="text-sm font-medium">Status</span>
                            <asp:CheckBox ID="chkActive" runat="server" Checked="true" Text="Active" CssClass="switch text-sm" />
                        </div>
                    </div>
                    <div class="flex justify-end gap-3 mt-4 pt-3 border-t border-gray-100">
                        <asp:LinkButton ID="btnClear" runat="server" OnClick="btnClear_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded-md border border-gray-300 bg-white text-gray-700 px-4 py-2 shadow-sm hover:bg-gray-100 font-medium text-sm no-underline">
                            <i class="fa-solid fa-rotate-left"></i><span>Clear</span>
                        </asp:LinkButton>
                        <asp:LinkButton ID="btnSave" runat="server" OnClick="btnSave_Click" CssClass="flex items-center gap-1.5 rounded-md bg-[#16A34A] text-white px-6 py-2 shadow-sm hover:bg-[#15803D] font-medium text-sm no-underline">
                            <i class="fa-solid fa-floppy-disk"></i><span id="saveText">Save</span>
                        </asp:LinkButton>
                    </div>
                </div>
            </div>

            <!-- List -->
            <div class="bg-white rounded-lg shadow border border-gray-200">
                <div class="px-4 py-2.5 border-b border-gray-200 flex flex-wrap items-center justify-between gap-2">
                    <div class="font-semibold text-[#255C8C]">
                        <i class="fa-solid fa-list mr-1"></i> Purchase Manager List
                        <span id="rowCount" class="ml-1 rounded-full bg-blue-100 text-blue-700 text-xs px-2 py-0.5">0</span>
                    </div>
                    <div class="relative">
                        <i class="fa-solid fa-magnifying-glass absolute left-3 top-2.5 text-gray-400 text-sm"></i>
                        <input type="text" id="listSearch" placeholder="তালিকায় খুঁজুন..." autocomplete="off" class="w-64 text-sm border border-gray-300 rounded-md pl-9 pr-3 py-1.5 outline-none focus:border-[#255C8C]" />
                    </div>
                </div>
                <div class="overflow-x-auto">
                    <asp:ListView ID="ListView1" runat="server" OnItemCommand="ListView1_ItemCommand">
                        <LayoutTemplate>
                            <table class="w-full text-sm">
                                <thead class="bg-slate-50 text-gray-600 uppercase text-xs border-b border-gray-200">
                                    <tr>
                                        <th class="px-4 py-2 text-left">Type</th>
                                        <th class="px-4 py-2 text-left">User / Role</th>
                                        <th class="px-4 py-2 text-left">Remarks</th>
                                        <th class="px-4 py-2 text-center">Status</th>
                                        <th class="px-4 py-2 text-center">Action</th>
                                    </tr>
                                </thead>
                                <tbody><asp:PlaceHolder ID="itemPlaceholder" runat="server" /></tbody>
                            </table>
                        </LayoutTemplate>
                        <ItemTemplate>
                            <tr class="data-row border-b border-gray-100 hover:bg-blue-50">
                                <td class="px-4 py-2"><span class='px-2 py-0.5 rounded-full text-xs font-medium <%# Eval("PermType").ToString() == "User" ? "bg-purple-100 text-purple-700" : "bg-blue-100 text-blue-700" %>'><%#: Eval("PermType") %></span></td>
                                <td class="px-4 py-2">
                                    <div class="font-medium"><%#: Eval("Target") %></div>
                                    <div class="text-xs text-gray-500"><%#: Eval("SubText") %></div>
                                </td>
                                <td class="px-4 py-2 text-gray-600"><%#: Eval("Remarks") %></td>
                                <td class="px-4 py-2 text-center"><%# StatusBadge(Eval("IsActive")) %></td>
                                <td class="px-4 py-2 text-center whitespace-nowrap">
                                    <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditM" CommandArgument='<%# Eval("ManagerId") %>' CausesValidation="false" ToolTip="Edit" CssClass="inline-flex w-8 h-8 items-center justify-center rounded-md text-[#255C8C] hover:bg-blue-100 no-underline"><i class="fa-solid fa-pen-to-square"></i></asp:LinkButton>
                                    <asp:LinkButton ID="lnkDel" runat="server" CommandName="DelM" CommandArgument='<%# Eval("ManagerId") %>' CausesValidation="false" ToolTip="Delete" OnClientClick="return confirm('Delete this purchase manager?');" CssClass="inline-flex w-8 h-8 items-center justify-center rounded-md text-red-600 hover:bg-red-100 no-underline"><i class="fa-solid fa-trash"></i></asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                        <EmptyDataTemplate>
                            <div class="text-center text-gray-500 py-8 text-sm">
                                <i class="fa-solid fa-users-slash text-2xl text-gray-300 block mb-2"></i>
                                No purchase manager set. Nobody can create a Purchase Order yet.
                            </div>
                        </EmptyDataTemplate>
                    </asp:ListView>
                    <div id="noMatch" class="hidden text-center text-gray-500 py-6 text-sm">কিছু পাওয়া যায়নি।</div>
                </div>
            </div>
        </div>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/tom-select@2.3.1/dist/js/tom-select.complete.min.js"></script>
    <script>
        // Role ড্রপডাউন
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

        // Edit মোড
if (document.getElementById('<%= hfManagerId.ClientID %>').value) {
    document.getElementById('saveText').textContent = 'Update';
    document.getElementById('formTitle').textContent = 'Purchase Manager সম্পাদনা';
}

// তালিকা সার্চ
(function () {
    var box = document.getElementById('listSearch');
    var rows = document.querySelectorAll('tr.data-row');
    document.getElementById('rowCount').textContent = rows.length;
    box.addEventListener('keydown', function (e) { if (e.key === 'Enter') e.preventDefault(); });
    box.addEventListener('input', function () {
        var q = box.value.trim().toLowerCase(), shown = 0;
        rows.forEach(function (r) {
            var match = r.textContent.toLowerCase().indexOf(q) > -1;
            r.style.display = match ? '' : 'none';
            if (match) shown++;
        });
        document.getElementById('noMatch').classList.toggle('hidden', !rows.length || shown > 0);
    });
})();
</script>
</body>
</html>
