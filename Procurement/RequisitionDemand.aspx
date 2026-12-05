<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RequisitionDemand.aspx.cs" Inherits="Nexa_ERP.Procurement.RequisitionDemand" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Requisition Demand (Item-wise)</title>
    <script src="https://cdn.tailwindcss.com"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/7.3.1/css/all.min.css" />
</head>
<body class="bg-gray-100 text-sm text-gray-800">
    <form id="form1" runat="server">
        <asp:HiddenField ID="hfItemId" runat="server" />
        <asp:HiddenField ID="hfScopeKey" runat="server" />
        <asp:HiddenField ID="hfItemName" runat="server" />

        <div class="max-w-7xl mx-auto p-4">
            <div class="mb-3 flex items-center justify-between">
                <div>
                    <h1 class="text-lg font-semibold"><i class="fa-solid fa-layer-group text-[#4F46E5]"></i> Requisition Demand (Item-wise)</h1>
                    <p class="text-gray-500 text-xs mt-1">
                        একই আইটেম কোন কোন ব্রাঞ্চ/বিভাগ কতগুলো Requisition-এ চেয়েছে, কত অনুমোদিত, কত কেনা হয়েছে আর কত বাকি তা দেখুন।
                    </p>
                </div>
                <a href="ProcurementConsolidation.aspx" class="rounded bg-[#4F46E5] text-white px-3 py-1.5 no-underline">
                    <i class="fa-solid fa-boxes-stacked"></i> Procurement Groups
                </a>
            </div>

            <%-- ফিল্টার --%>
            <div class="bg-white rounded shadow p-4 mb-4">
                <div class="grid grid-cols-1 md:grid-cols-4 gap-3">
                    <div>
                        <label class="block text-xs font-medium mb-1">Branch</label>
                        <asp:DropDownList ID="ddlBranch" runat="server" CssClass="w-full border rounded px-2 py-1.5"></asp:DropDownList>
                    </div>
                    <div>
                        <label class="block text-xs font-medium mb-1">Department</label>
                        <asp:DropDownList ID="ddlDepartment" runat="server" CssClass="w-full border rounded px-2 py-1.5"></asp:DropDownList>
                    </div>
                    <div>
                        <label class="block text-xs font-medium mb-1">Item</label>
                        <asp:DropDownList ID="ddlItem" runat="server" CssClass="w-full border rounded px-2 py-1.5"></asp:DropDownList>
                    </div>
                    <div class="flex gap-2">
                        <div class="flex-1">
                            <label class="block text-xs font-medium mb-1">From</label>
                            <asp:TextBox ID="txtFrom" runat="server" TextMode="Date" CssClass="w-full border rounded px-2 py-1.5"></asp:TextBox>
                        </div>
                        <div class="flex-1">
                            <label class="block text-xs font-medium mb-1">To</label>
                            <asp:TextBox ID="txtTo" runat="server" TextMode="Date" CssClass="w-full border rounded px-2 py-1.5"></asp:TextBox>
                        </div>
                    </div>
                </div>

                <div class="mt-3 flex flex-wrap items-center gap-4">
                    <div>
                        <span class="text-xs font-medium mr-2">View:</span>
                        <asp:RadioButtonList ID="rblView" runat="server" RepeatDirection="Horizontal" RepeatLayout="Flow">
                            <asp:ListItem Value="A" Selected="True">As per setting</asp:ListItem>
                            <asp:ListItem Value="C">Combined (all branches together)</asp:ListItem>
                            <asp:ListItem Value="B">Branch-wise</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                    <label class="flex items-center gap-1"><asp:CheckBox ID="chkOpenOnly" runat="server" Checked="true" /> Open balance only</label>
                    <label class="flex items-center gap-1"><asp:CheckBox ID="chkPending" runat="server" /> Include Draft/Submitted</label>
                    <asp:LinkButton ID="btnSearch" runat="server" OnClick="btnSearch_Click" CausesValidation="false"
                        CssClass="rounded bg-[#4F46E5] text-white px-4 py-1.5 no-underline"><i class="fa-solid fa-magnifying-glass"></i> Search</asp:LinkButton>
                </div>
            </div>

            <%-- আইটেম-ভিত্তিক সারাংশ --%>
            <div class="bg-white rounded shadow mb-4 overflow-x-auto">
                <div class="px-4 py-2 border-b flex items-center justify-between">
                    <span class="font-medium">Item-wise Demand</span>
                    <asp:Label ID="lblSummaryInfo" runat="server" CssClass="text-xs text-gray-500"></asp:Label>
                </div>
                <asp:GridView ID="gvSummary" runat="server" AutoGenerateColumns="false" GridLines="None" CssClass="w-full text-left"
                    HeaderStyle-CssClass="bg-gray-50 text-xs uppercase text-gray-600" RowStyle-CssClass="border-t"
                    OnRowCommand="gvSummary_RowCommand" EmptyDataText="No requisition demand found for the selected filters.">
                    <Columns>
                        <asp:TemplateField HeaderText="Item">
                            <ItemTemplate>
                                <asp:Label ID="lblItem" runat="server" Text='<%#: Eval("ItemName") %>'></asp:Label>
                                <span class="text-gray-400 text-xs"><%#: Eval("UnitName") %></span>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Procurement Scope">
                            <ItemTemplate>
                                <%# Convert.ToInt32(Eval("ScopeKey")) == 0
                                        ? "<span class='px-2 py-0.5 rounded-full text-xs bg-indigo-100 text-indigo-700'>Combined / Central (" + Eval("BranchCount") + " branch)</span>"
                                        : "<span class='px-2 py-0.5 rounded-full text-xs bg-amber-100 text-amber-700'>" + Server.HtmlEncode(Convert.ToString(Eval("ScopeName"))) + "</span>" %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="RequisitionCount" HeaderText="Requisitions" ItemStyle-CssClass="px-3 py-2 text-center" HeaderStyle-CssClass="px-3 py-2 text-center" />
                        <asp:BoundField DataField="BranchCount" HeaderText="Branches" ItemStyle-CssClass="px-3 py-2 text-center" HeaderStyle-CssClass="px-3 py-2 text-center" />
                        <asp:BoundField DataField="DepartmentCount" HeaderText="Depts" ItemStyle-CssClass="px-3 py-2 text-center" HeaderStyle-CssClass="px-3 py-2 text-center" />
                        <asp:BoundField DataField="ApprovedQty" HeaderText="Approved" DataFormatString="{0:N2}" ItemStyle-CssClass="px-3 py-2 text-right" HeaderStyle-CssClass="px-3 py-2 text-right" />
                        <asp:BoundField DataField="ProcuredQty" HeaderText="PO Raised" DataFormatString="{0:N2}" ItemStyle-CssClass="px-3 py-2 text-right" HeaderStyle-CssClass="px-3 py-2 text-right" />
                        <asp:BoundField DataField="ReservedQty" HeaderText="In Groups" DataFormatString="{0:N2}" ItemStyle-CssClass="px-3 py-2 text-right" HeaderStyle-CssClass="px-3 py-2 text-right" />
                        <asp:BoundField DataField="AvailableQty" HeaderText="Available" DataFormatString="{0:N2}" ItemStyle-CssClass="px-3 py-2 text-right font-semibold text-green-700" HeaderStyle-CssClass="px-3 py-2 text-right" />
                        <asp:BoundField DataField="StockQty" HeaderText="Stock (at request)" DataFormatString="{0:N2}" ItemStyle-CssClass="px-3 py-2 text-right" HeaderStyle-CssClass="px-3 py-2 text-right" />
                        <asp:TemplateField HeaderText="">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkDetail" runat="server" CommandName="Detail"
                                    CommandArgument='<%# Eval("ItemId") + "|" + Eval("ScopeKey") %>'
                                    CausesValidation="false" CssClass="text-[#255C8C] no-underline"><i class="fa-solid fa-list"></i> Details</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

            <%-- নির্বাচিত আইটেমের Requisition লাইন + Group তৈরি --%>
            <asp:Panel ID="pnlDetail" runat="server" Visible="false" CssClass="bg-white rounded shadow mb-4 overflow-x-auto">
                <div class="px-4 py-2 border-b font-medium">
                    <asp:Label ID="lblDetailTitle" runat="server"></asp:Label>
                </div>
                <asp:GridView ID="gvDetail" runat="server" AutoGenerateColumns="false" GridLines="None" CssClass="w-full text-left"
                    HeaderStyle-CssClass="bg-gray-50 text-xs uppercase text-gray-600" RowStyle-CssClass="border-t"
                    OnRowDataBound="gvDetail_RowDataBound" EmptyDataText="No requisition line.">
                    <Columns>
                        <asp:TemplateField HeaderText="Select">
                            <ItemTemplate>
                                <asp:CheckBox ID="chkSel" runat="server" />
                                <asp:HiddenField ID="hfReqId" runat="server" Value='<%# Eval("RequisitionId") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="BranchName" HeaderText="Branch" />
                        <asp:BoundField DataField="DepartmentName" HeaderText="Department" />
                        <asp:TemplateField HeaderText="Requisition">
                            <ItemTemplate>
                                <a href='Reports/purchaseRequisitionReport.aspx?id=<%# Eval("RequisitionId") %>' target="_blank" class="text-[#255C8C] no-underline">
                                    <%#: Eval("RequisitionNo") %></a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="RequisitionDate" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:BoundField DataField="PriorityType" HeaderText="Priority" />
                        <asp:BoundField DataField="StatusName" HeaderText="Status" />
                        <asp:TemplateField HeaderText="Mode">
                            <ItemTemplate><%# Convert.ToString(Eval("ProcurementMode")) == "C" ? "Centralized" : "Branch-wise" %></ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="ApprovedQty" HeaderText="Approved" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                        <asp:BoundField DataField="ProcuredQty" HeaderText="PO Raised" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                        <asp:BoundField DataField="ReservedQty" HeaderText="In Groups" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                        <asp:BoundField DataField="AvailQty" HeaderText="Available" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right font-semibold text-green-700" />
                        <asp:TemplateField HeaderText="Group Qty">
                            <ItemTemplate>
                                <asp:TextBox ID="txtQty" runat="server" CssClass="w-24 border rounded px-2 py-1 text-right"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>

                <div class="p-4 border-t flex flex-wrap items-end gap-3">
                    <div class="flex-1 min-w-[220px]">
                        <label class="block text-xs font-medium mb-1">Remarks (optional)</label>
                        <asp:TextBox ID="txtGroupRemarks" runat="server" MaxLength="500" CssClass="w-full border rounded px-2 py-1.5"></asp:TextBox>
                    </div>
                    <asp:LinkButton ID="btnSaveGroup" runat="server" OnClick="btnSaveGroup_Click" CausesValidation="false"
                        OnClientClick="return confirm('Create a procurement group from the ticked lines?');"
                        CssClass="rounded bg-[#2EB85C] text-white px-4 py-1.5 no-underline"><i class="fa-solid fa-boxes-packing"></i> Create Procurement Group</asp:LinkButton>
                </div>
                <div class="px-4 pb-3 text-xs text-gray-500">
                    Centralized ব্রাঞ্চের লাইন একাধিক ব্রাঞ্চ মিলিয়ে একটি Group-এ নেওয়া যায় (শুধু Purchase Manager)।
                    Branch-wise ব্রাঞ্চের লাইন কেবল ওই ব্রাঞ্চের Group-এই যায়। এক আইটেমের লাইনগুলোই এখানে একসাথে দেখানো হয়;
                    অন্য আইটেম যোগ করতে ওই আইটেমের Details খুলে আলাদা Group করুন।
                </div>
            </asp:Panel>

            <asp:Label ID="lblResult" runat="server" CssClass="block text-sm"></asp:Label>
        </div>
    </form>
</body>
</html>
