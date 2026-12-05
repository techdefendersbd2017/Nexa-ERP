<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ProcurementSetting.aspx.cs" Inherits="Nexa_ERP.Procurement.ProcurementSetting" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Procurement Setting</title>
    <script src="https://cdn.tailwindcss.com"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/7.3.1/css/all.min.css" />
</head>
<body class="bg-gray-100 text-sm text-gray-800">
    <form id="form1" runat="server">
        <asp:HiddenField ID="hfSettingId" runat="server" />

        <div class="max-w-5xl mx-auto p-4">
            <div class="mb-3">
                <h1 class="text-lg font-semibold"><i class="fa-solid fa-sliders text-[#4F46E5]"></i> Procurement Setting</h1>
                <p class="text-gray-500 text-xs mt-1">
                    প্রতিটি ব্রাঞ্চ Centralized (এক জায়গা থেকে কেনা, একাধিক ব্রাঞ্চের Requisition একত্র করা যায়) নাকি
                    Branch-wise (ব্রাঞ্চ নিজে কেনে) তা এখানে ঠিক হয়। ব্রাঞ্চের আলাদা সেটিং না থাকলে "All Branches (Default)" সেটিং প্রযোজ্য।
                </p>
            </div>

            <div class="bg-white rounded shadow p-4 mb-4">
                <div class="grid grid-cols-1 md:grid-cols-2 gap-3">
                    <div>
                        <label class="block text-xs font-medium mb-1">Branch</label>
                        <asp:DropDownList ID="ddlBranch" runat="server" CssClass="w-full border rounded px-2 py-1.5"></asp:DropDownList>
                    </div>
                    <div>
                        <label class="block text-xs font-medium mb-1">Procurement Mode</label>
                        <asp:RadioButtonList ID="rblMode" runat="server" RepeatDirection="Horizontal" CssClass="text-sm"
                            RepeatLayout="Flow">
                            <asp:ListItem Value="B" Selected="True">Branch-wise</asp:ListItem>
                            <asp:ListItem Value="C">Centralized</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                    <div>
                        <label class="block text-xs font-medium mb-1">Buying Branch / Head Office (Centralized এর জন্য)</label>
                        <asp:DropDownList ID="ddlProcBranch" runat="server" CssClass="w-full border rounded px-2 py-1.5"></asp:DropDownList>
                    </div>
                    <div>
                        <label class="block text-xs font-medium mb-1">Remarks</label>
                        <asp:TextBox ID="txtRemarks" runat="server" MaxLength="200" CssClass="w-full border rounded px-2 py-1.5"></asp:TextBox>
                    </div>
                    <div class="flex items-center gap-2">
                        <asp:CheckBox ID="chkActive" runat="server" Checked="true" />
                        <span>Active</span>
                    </div>
                </div>

                <div class="mt-4 flex gap-2">
                    <asp:LinkButton ID="btnSave" runat="server" OnClick="btnSave_Click" CausesValidation="false"
                        CssClass="rounded bg-[#2EB85C] text-white px-4 py-1.5 no-underline"><i class="fa-solid fa-floppy-disk"></i> Save</asp:LinkButton>
                    <asp:LinkButton ID="btnClear" runat="server" OnClick="btnClear_Click" CausesValidation="false"
                        CssClass="rounded bg-gray-500 text-white px-4 py-1.5 no-underline"><i class="fa-solid fa-eraser"></i> Clear</asp:LinkButton>
                </div>
            </div>

            <div class="bg-white rounded shadow overflow-x-auto">
                <asp:ListView ID="lvSettings" runat="server" OnItemCommand="lvSettings_ItemCommand">
                    <LayoutTemplate>
                        <table class="w-full text-left">
                            <thead class="bg-gray-50 text-xs uppercase text-gray-600">
                                <tr>
                                    <th class="px-3 py-2">Branch</th>
                                    <th class="px-3 py-2">Mode</th>
                                    <th class="px-3 py-2">Buying Branch</th>
                                    <th class="px-3 py-2">Remarks</th>
                                    <th class="px-3 py-2 text-center">Status</th>
                                    <th class="px-3 py-2 text-center">Action</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:PlaceHolder ID="itemPlaceholder" runat="server" />
                            </tbody>
                        </table>
                    </LayoutTemplate>
                    <ItemTemplate>
                        <tr class="border-t">
                            <td class="px-3 py-2"><%#: Eval("BranchText") %></td>
                            <td class="px-3 py-2">
                                <span class='px-2 py-0.5 rounded-full text-xs font-medium <%# Convert.ToString(Eval("ProcurementMode")) == "C" ? "bg-indigo-100 text-indigo-700" : "bg-amber-100 text-amber-700" %>'>
                                    <%# Convert.ToString(Eval("ProcurementMode")) == "C" ? "Centralized" : "Branch-wise" %>
                                </span>
                            </td>
                            <td class="px-3 py-2"><%#: Eval("ProcBranchName") %></td>
                            <td class="px-3 py-2"><%#: Eval("Remarks") %></td>
                            <td class="px-3 py-2 text-center"><%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %></td>
                            <td class="px-3 py-2 text-center whitespace-nowrap">
                                <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditS" CommandArgument='<%# Eval("SettingId") %>'
                                    CausesValidation="false" ToolTip="Edit" CssClass="text-[#255C8C] no-underline"><i class="fa-solid fa-pen-to-square"></i></asp:LinkButton>
                                <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DelS" CommandArgument='<%# Eval("SettingId") %>'
                                    CausesValidation="false" ToolTip="Delete" CssClass="ml-3 text-red-600 no-underline"
                                    OnClientClick="return confirm('Delete this setting?');"><i class="fa-solid fa-trash"></i></asp:LinkButton>
                            </td>
                        </tr>
                    </ItemTemplate>
                    <EmptyDataTemplate>
                        <div class="text-center text-gray-500 py-6">No setting found. Run procurement_demand_consolidation.sql first.</div>
                    </EmptyDataTemplate>
                </asp:ListView>
            </div>
        </div>
    </form>
</body>
</html>
