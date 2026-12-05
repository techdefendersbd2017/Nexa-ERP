<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ProcurementConsolidation.aspx.cs" Inherits="Nexa_ERP.Procurement.ProcurementConsolidation" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Procurement Groups</title>
    <script src="https://cdn.tailwindcss.com"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/7.3.1/css/all.min.css" />
</head>
<body class="bg-gray-100 text-sm text-gray-800">
    <form id="form1" runat="server">
        <div class="max-w-7xl mx-auto p-4">
            <div class="mb-3 flex items-center justify-between">
                <div>
                    <h1 class="text-lg font-semibold"><i class="fa-solid fa-boxes-stacked text-[#4F46E5]"></i> Procurement Groups</h1>
                    <p class="text-gray-500 text-xs mt-1">
                        একাধিক Requisition লাইন একসাথে কেনার Group। Draft -> Confirmed -> PO Raised। PO কাটার পর "PO Raised" করুন,
                        তাহলে Reserve করা পরিমাণ PO-এর হিসাবে চলে যায়।
                    </p>
                </div>
                <a href="RequisitionDemand.aspx" class="rounded bg-[#4F46E5] text-white px-3 py-1.5 no-underline">
                    <i class="fa-solid fa-layer-group"></i> Requisition Demand
                </a>
            </div>

            <div class="bg-white rounded shadow p-4 mb-4">
                <div class="grid grid-cols-1 md:grid-cols-4 gap-3 items-end">
                    <div>
                        <label class="block text-xs font-medium mb-1">Status</label>
                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="w-full border rounded px-2 py-1.5">
                            <asp:ListItem Value="">-- All --</asp:ListItem>
                            <asp:ListItem Value="1">Draft</asp:ListItem>
                            <asp:ListItem Value="2">Confirmed</asp:ListItem>
                            <asp:ListItem Value="3">PO Raised</asp:ListItem>
                            <asp:ListItem Value="4">Cancelled</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div>
                        <label class="block text-xs font-medium mb-1">Branch</label>
                        <asp:DropDownList ID="ddlBranch" runat="server" CssClass="w-full border rounded px-2 py-1.5"></asp:DropDownList>
                    </div>
                    <div>
                        <label class="block text-xs font-medium mb-1">Reason / Remarks (Cancel এর জন্য আবশ্যক)</label>
                        <asp:TextBox ID="txtReason" runat="server" MaxLength="500" CssClass="w-full border rounded px-2 py-1.5"></asp:TextBox>
                    </div>
                    <div>
                        <asp:LinkButton ID="btnSearch" runat="server" OnClick="btnSearch_Click" CausesValidation="false"
                            CssClass="rounded bg-[#4F46E5] text-white px-4 py-1.5 no-underline"><i class="fa-solid fa-magnifying-glass"></i> Search</asp:LinkButton>
                    </div>
                </div>
            </div>

            <div class="bg-white rounded shadow mb-4 overflow-x-auto">
                <asp:GridView ID="gvList" runat="server" AutoGenerateColumns="false" GridLines="None" CssClass="w-full text-left"
                    HeaderStyle-CssClass="bg-gray-50 text-xs uppercase text-gray-600" RowStyle-CssClass="border-t"
                    OnRowCommand="gvList_RowCommand" EmptyDataText="No procurement group found.">
                    <Columns>
                        <asp:BoundField DataField="ConsolidationNo" HeaderText="Group No" />
                        <asp:BoundField DataField="ConsolidationDate" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:BoundField DataField="ModeText" HeaderText="Mode" />
                        <asp:BoundField DataField="ProcurementBranchName" HeaderText="Buying Branch" />
                        <asp:BoundField DataField="StatusText" HeaderText="Status" />
                        <asp:BoundField DataField="BranchCount" HeaderText="Branches" ItemStyle-CssClass="text-center" />
                        <asp:BoundField DataField="RequisitionCount" HeaderText="Requisitions" ItemStyle-CssClass="text-center" />
                        <asp:BoundField DataField="ItemCount" HeaderText="Items" ItemStyle-CssClass="text-center" />
                        <asp:BoundField DataField="TotalQty" HeaderText="Total Qty" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                        <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
                        <asp:BoundField DataField="CreatedBy" HeaderText="Created By" />
                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkView" runat="server" CommandName="ViewG" CommandArgument='<%# Eval("ConsolidationId") %>'
                                    CausesValidation="false" ToolTip="View lines" CssClass="text-[#255C8C] no-underline"><i class="fa-solid fa-eye"></i></asp:LinkButton>
                                <asp:LinkButton ID="lnkConfirm" runat="server" CommandName="Confirm" CommandArgument='<%# Eval("ConsolidationId") %>'
                                    CausesValidation="false" ToolTip="Confirm" Visible='<%# Convert.ToInt32(Eval("StatusId")) == 1 %>'
                                    OnClientClick="return confirm('Confirm this group?');" CssClass="ml-3 text-green-700 no-underline"><i class="fa-solid fa-check"></i></asp:LinkButton>
                                <asp:LinkButton ID="lnkPoRaised" runat="server" CommandName="PoRaised" CommandArgument='<%# Eval("ConsolidationId") %>'
                                    CausesValidation="false" ToolTip="Mark PO raised" Visible='<%# Convert.ToInt32(Eval("StatusId")) == 2 %>'
                                    OnClientClick="return confirm('Have the purchase orders been created for this group?');" CssClass="ml-3 text-indigo-700 no-underline"><i class="fa-solid fa-file-invoice"></i></asp:LinkButton>
                                <asp:LinkButton ID="lnkCancel" runat="server" CommandName="CancelG" CommandArgument='<%# Eval("ConsolidationId") %>'
                                    CausesValidation="false" ToolTip="Cancel (enter reason above)" Visible='<%# Convert.ToInt32(Eval("StatusId")) == 1 || Convert.ToInt32(Eval("StatusId")) == 2 %>'
                                    OnClientClick="return confirm('Cancel this group? Enter the reason in the Reason box first.');" CssClass="ml-3 text-amber-600 no-underline"><i class="fa-solid fa-ban"></i></asp:LinkButton>
                                <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteG" CommandArgument='<%# Eval("ConsolidationId") %>'
                                    CausesValidation="false" ToolTip="Delete" Visible='<%# Convert.ToInt32(Eval("StatusId")) == 1 || Convert.ToInt32(Eval("StatusId")) == 4 %>'
                                    OnClientClick="return confirm('Delete this group?');" CssClass="ml-3 text-red-600 no-underline"><i class="fa-solid fa-trash"></i></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>

            <asp:Panel ID="pnlLines" runat="server" Visible="false">
                <div class="bg-white rounded shadow mb-4 overflow-x-auto">
                    <div class="px-4 py-2 border-b font-medium">
                        <asp:Label ID="lblLinesTitle" runat="server"></asp:Label>
                    </div>

                    <div class="px-4 pt-3 font-medium text-xs uppercase text-gray-600">Item totals (কেনার মোট পরিমাণ ও ব্রাঞ্চ-ভিত্তিক ভাগ)</div>
                    <asp:GridView ID="gvItems" runat="server" AutoGenerateColumns="false" GridLines="None" CssClass="w-full text-left"
                        HeaderStyle-CssClass="bg-gray-50 text-xs uppercase text-gray-600" RowStyle-CssClass="border-t">
                        <Columns>
                            <asp:BoundField DataField="ItemName" HeaderText="Item" />
                            <asp:BoundField DataField="UnitName" HeaderText="Unit" />
                            <asp:BoundField DataField="TotalQty" HeaderText="Total Qty" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right font-semibold" />
                            <asp:BoundField DataField="RequisitionCount" HeaderText="Requisitions" ItemStyle-CssClass="text-center" />
                            <asp:BoundField DataField="BranchCount" HeaderText="Branches" ItemStyle-CssClass="text-center" />
                            <asp:BoundField DataField="BranchSplit" HeaderText="Branch-wise split" />
                        </Columns>
                    </asp:GridView>

                    <div class="px-4 pt-4 font-medium text-xs uppercase text-gray-600">Requisition lines</div>
                    <asp:GridView ID="gvLines" runat="server" AutoGenerateColumns="false" GridLines="None" CssClass="w-full text-left"
                        HeaderStyle-CssClass="bg-gray-50 text-xs uppercase text-gray-600" RowStyle-CssClass="border-t">
                        <Columns>
                            <asp:BoundField DataField="ItemName" HeaderText="Item" />
                            <asp:BoundField DataField="BranchName" HeaderText="Branch" />
                            <asp:BoundField DataField="DepartmentName" HeaderText="Department" />
                            <asp:BoundField DataField="RequisitionNo" HeaderText="Requisition" />
                            <asp:BoundField DataField="RequisitionDate" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
                            <asp:BoundField DataField="ApprovedQty" HeaderText="Approved" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right" />
                            <asp:BoundField DataField="ConsolidatedQty" HeaderText="In Group" DataFormatString="{0:N2}" ItemStyle-CssClass="text-right font-semibold" />
                        </Columns>
                    </asp:GridView>
                </div>
            </asp:Panel>
        </div>
    </form>
</body>
</html>
