<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SupplierSetup.aspx.cs" Inherits="Nexa_ERP.Procurement.SupplierSetup" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Supplier Information</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <script src="https://cdn.tailwindcss.com"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/7.3.1/css/all.min.css" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/tom-select@2.3.1/dist/css/tom-select.default.min.css" />
    <style>
        .ts-wrapper.single .ts-control { padding: 7px 10px; border: 1px solid #d1d5db; border-radius: .375rem; background: #fff; min-height: 38px; }
        .ts-dropdown .active { background-color: #255C8C; color: #fff; }
    </style>
</head>
<body class="bg-slate-100 text-gray-800">
    <form id="form1" runat="server" class="min-h-screen p-3">
        <asp:HiddenField ID="hfSupplierId" runat="server" />

        <div class="max-w-[1320px] w-full m-auto space-y-4">
            <div class="bg-gradient-to-r from-[#255C8C] to-[#3479b5] rounded-lg px-5 py-4 shadow">
                <p class="text-xl font-semibold text-white"><i class="fa-solid fa-truck-field mr-2"></i>Supplier Information</p>
            </div>

            <asp:Panel ID="pnlForm" runat="server" DefaultButton="btnSave" CssClass="bg-white rounded-lg shadow border border-gray-200 p-4">
                    <div class="font-semibold text-sm text-[#255C8C] mb-3 pb-2 border-b border-gray-100"><i class="fa-solid fa-address-card mr-1"></i> সাধারণ তথ্য</div>
                    <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3">
                        <div class="flex flex-col gap-1 sm:col-span-2">
                            <label class="text-sm font-medium">Supplier Name <span class="text-red-500">*</span></label>
                            <asp:TextBox ID="txtName" runat="server" MaxLength="200" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-1">
                            <label class="text-sm font-medium">Contact Person</label>
                            <asp:TextBox ID="txtContact" runat="server" MaxLength="100" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-1">
                            <label class="text-sm font-medium">Designation</label>
                            <asp:TextBox ID="txtDesignation" runat="server" MaxLength="100" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-1">
                            <label class="text-sm font-medium">Mobile <span class="text-red-500">*</span></label>
                            <asp:TextBox ID="txtMobile" runat="server" MaxLength="30" TextMode="Phone" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-1">
                            <label class="text-sm font-medium">Phone</label>
                            <asp:TextBox ID="txtPhone" runat="server" MaxLength="30" TextMode="Phone" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-1">
                            <label class="text-sm font-medium">Email</label>
                            <asp:TextBox ID="txtEmail" runat="server" MaxLength="150" TextMode="Email" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-1">
                            <label class="text-sm font-medium">Website</label>
                            <asp:TextBox ID="txtWebsite" runat="server" MaxLength="150" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="font-semibold text-sm text-[#255C8C] mb-3 pb-2 border-b border-gray-100 mt-5"><i class="fa-solid fa-location-dot mr-1"></i> ঠিকানা</div>
                    <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3">
                        <div class="flex flex-col gap-1 sm:col-span-2">
                            <label class="text-sm font-medium">Address</label>
                            <asp:TextBox ID="txtAddress" runat="server" MaxLength="500" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-1">
                            <label class="text-sm font-medium">City</label>
                            <asp:TextBox ID="txtCity" runat="server" MaxLength="100" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-1">
                            <label class="text-sm font-medium">Country</label>
                            <asp:TextBox ID="txtCountry" runat="server" MaxLength="100" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="font-semibold text-sm text-[#255C8C] mb-3 pb-2 border-b border-gray-100 mt-5"><i class="fa-solid fa-file-contract mr-1"></i> ব্যবসায়িক তথ্য ও শর্ত</div>
                    <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3">
                        <div class="flex flex-col gap-1">
                            <label class="text-sm font-medium">Trade License No</label>
                            <asp:TextBox ID="txtTradeLicense" runat="server" MaxLength="50" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-1">
                            <label class="text-sm font-medium">BIN / VAT No</label>
                            <asp:TextBox ID="txtBin" runat="server" MaxLength="50" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-1">
                            <label class="text-sm font-medium">TIN No</label>
                            <asp:TextBox ID="txtTin" runat="server" MaxLength="50" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-1">
                            <label class="text-sm font-medium">Payment Terms</label>
                            <asp:TextBox ID="txtPaymentTerms" runat="server" MaxLength="200" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-1">
                            <label class="text-sm font-medium">Credit Days</label>
                            <asp:TextBox ID="txtCreditDays" runat="server" TextMode="Number" min="0" Text="0" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-1">
                            <label class="text-sm font-medium">Currency</label>
                            <asp:DropDownList ID="ddlCurrency" runat="server" CssClass="searchable w-full"></asp:DropDownList>
                        </div>
                    </div>
                    <div class="font-semibold text-sm text-[#255C8C] mb-3 pb-2 border-b border-gray-100 mt-5"><i class="fa-solid fa-building-columns mr-1"></i> ব্যাংক তথ্য</div>
                    <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3">
                        <div class="flex flex-col gap-1">
                            <label class="text-sm font-medium">Bank Name</label>
                            <asp:TextBox ID="txtBankName" runat="server" MaxLength="150" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-1">
                            <label class="text-sm font-medium">Branch Name</label>
                            <asp:TextBox ID="txtBankBranch" runat="server" MaxLength="150" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-1">
                            <label class="text-sm font-medium">Account Name</label>
                            <asp:TextBox ID="txtAccountName" runat="server" MaxLength="150" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-1">
                            <label class="text-sm font-medium">Account No</label>
                            <asp:TextBox ID="txtAccountNo" runat="server" MaxLength="50" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-1">
                            <label class="text-sm font-medium">Routing No</label>
                            <asp:TextBox ID="txtRouting" runat="server" MaxLength="30" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-1">
                            <label class="text-sm font-medium">SWIFT Code</label>
                            <asp:TextBox ID="txtSwift" runat="server" MaxLength="30" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                        </div>
                    </div>
                    <div class="font-semibold text-sm text-[#255C8C] mb-3 pb-2 border-b border-gray-100 mt-5"><i class="fa-solid fa-note-sticky mr-1"></i> অন্যান্য</div>
                    <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3">
                        <div class="flex flex-col gap-1 sm:col-span-2 lg:col-span-3">
                            <label class="text-sm font-medium">Remarks</label>
                            <asp:TextBox ID="txtRemarks" runat="server" MaxLength="500" CssClass="w-full h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C] focus:ring-2 focus:ring-[#255C8C]/20 shadow-sm"></asp:TextBox>
                        </div>
                        <div class="flex items-end pb-2">
                            <asp:CheckBox ID="chkActive" runat="server" Checked="true" Text=" Active" CssClass="text-sm font-medium" />
                        </div>
                    </div>
                    <div class="flex justify-end gap-3 mt-4 pt-3 border-t border-gray-100">
                        <asp:LinkButton ID="btnClear" runat="server" OnClick="btnClear_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded-md border border-gray-300 bg-white text-gray-700 px-4 py-2 hover:bg-gray-100 font-medium text-sm no-underline">
                            <i class="fa-solid fa-rotate-left"></i><span>Clear</span>
                        </asp:LinkButton>
                        <asp:LinkButton ID="btnSave" runat="server" OnClick="btnSave_Click" CssClass="flex items-center gap-1.5 rounded-md bg-[#16A34A] text-white px-6 py-2 hover:bg-[#15803D] font-medium text-sm no-underline">
                            <i class="fa-solid fa-floppy-disk"></i><span id="saveText">Save</span>
                        </asp:LinkButton>
                    </div>
            </asp:Panel>

            <asp:Panel ID="pnlList" runat="server" DefaultButton="btnSearch" CssClass="bg-white rounded-lg shadow border border-gray-200 p-4">
                <div class="flex flex-wrap items-center justify-between gap-2 mb-3">
                    <div class="font-semibold text-[#255C8C]"><i class="fa-solid fa-list mr-1"></i> Supplier List</div>
                    <div class="flex gap-2">
                        <asp:TextBox ID="txtSearch" runat="server" MaxLength="100" placeholder="Name / Code / Mobile" CssClass="w-64 h-[38px] text-sm border rounded-md outline-none border-gray-300 px-3 focus:border-[#255C8C]"></asp:TextBox>
                        <asp:LinkButton ID="btnSearch" runat="server" OnClick="btnSearch_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded-md bg-[#4F46E5] text-white px-4 hover:bg-[#4338CA] font-medium text-sm no-underline">
                            <i class="fa-solid fa-magnifying-glass text-xs"></i><span>Search</span>
                        </asp:LinkButton>
                    </div>
                </div>
                <div class="border border-gray-200 rounded-md overflow-x-auto">
                    <asp:ListView ID="ListView1" runat="server" OnItemCommand="ListView1_ItemCommand">
                        <LayoutTemplate>
                            <table class="w-full text-sm whitespace-nowrap">
                                <thead class="bg-slate-100 text-gray-600 uppercase text-xs">
                                    <tr>
                                        <th class="px-3 py-2 text-left">Code</th>
                                        <th class="px-3 py-2 text-left">Supplier</th>
                                        <th class="px-3 py-2 text-left">Contact</th>
                                        <th class="px-3 py-2 text-left">Email</th>
                                        <th class="px-3 py-2 text-left">City</th>
                                        <th class="px-3 py-2 text-left">BIN / VAT</th>
                                        <th class="px-3 py-2 text-left">Status</th>
                                        <th class="px-3 py-2 text-left">Action</th>
                                    </tr>
                                </thead>
                                <tbody><asp:PlaceHolder ID="itemPlaceholder" runat="server" /></tbody>
                            </table>
                        </LayoutTemplate>
                        <ItemTemplate>
                            <tr class="border-t border-gray-100 hover:bg-blue-50">
                                <td class="px-3 py-2"><%#: Eval("SupplierCode") %></td>
                                <td class="px-3 py-2 font-medium"><%#: Eval("SupplierName") %></td>
                                <td class="px-3 py-2"><%#: Eval("ContactPerson") %><div class="text-xs text-gray-500"><%#: Eval("Mobile") %></div></td>
                                <td class="px-3 py-2"><%#: Eval("Email") %></td>
                                <td class="px-3 py-2"><%#: Eval("City") %></td>
                                <td class="px-3 py-2"><%#: Eval("BinNo") %></td>
                                <td class="px-3 py-2"><span class='px-2 py-0.5 rounded-full text-xs font-medium <%# Convert.ToBoolean(Eval("IsActive")) ? "bg-green-100 text-green-700" : "bg-red-100 text-red-700" %>'><%#: Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %></span></td>
                                <td class="px-3 py-2">
                                    <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditS" CommandArgument='<%# Eval("SupplierId") %>' CausesValidation="false" ToolTip="Edit" CssClass="inline-flex w-8 h-8 items-center justify-center rounded-md text-[#255C8C] hover:bg-blue-100 no-underline"><i class="fa-solid fa-pen-to-square"></i></asp:LinkButton>
                                    <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DelS" CommandArgument='<%# Eval("SupplierId") %>' CausesValidation="false" ToolTip="Delete" OnClientClick="return confirm('Delete this supplier?');" CssClass="ml-3 text-red-600 hover:text-red-800 no-underline"><i class="fa-solid fa-trash"></i></asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                        <EmptyDataTemplate><div class="text-center text-gray-500 py-6 text-sm">No supplier found.</div></EmptyDataTemplate>
                    </asp:ListView>
                </div>
            </asp:Panel>
        </div>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/tom-select@2.3.1/dist/js/tom-select.complete.min.js"></script>
    <script>
        document.querySelectorAll('select.searchable').forEach(function (el) {
            new TomSelect(el, { create: false, allowEmptyOption: true, maxOptions: null, sortField: null });
        });
if (document.getElementById('<%= hfSupplierId.ClientID %>').value) {
    document.getElementById('saveText').textContent = 'Update';
}
</script>
</body>
</html>


