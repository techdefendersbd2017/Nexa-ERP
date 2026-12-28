<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SewingLineToLineTransfer.aspx.cs" Inherits="Nexa_ERP.Production.SewingProduction.SewingLineToLineTransfer" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server"><title>Line to Line Transfer</title><meta charset="utf-8" />
<script src="https://cdn.tailwindcss.com"></script>
<link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/tom-select@2.3.1/dist/css/tom-select.default.min.css" />
<style>
.tbl th{background:#255C8C;color:#fff;border:1px solid #1d4970;padding:3px 6px;font-weight:500;font-size:12px}
.tbl td{border:1px solid #e5e7eb;padding:2px 6px;font-size:12px}
.tbl tr:nth-child(even) td{background:#eefbfb}
.in{width:100%;border:1px solid #d1d5db;border-radius:4px;padding:4px 8px}
</style></head>
<body><form id="form1" runat="server" class="p-2">
<asp:ScriptManager runat="server" />
<asp:UpdatePanel runat="server"><ContentTemplate>
<div class="max-w-[1320px] m-auto rounded-lg border text-sm">
<div class="bg-[#255C8C] text-white rounded-t-lg px-4 py-2 text-xl font-medium">Sewing Line to Line Transfer</div>
<div class="p-4">
<fieldset class="border border-gray-400 rounded p-2"><legend class="px-2 text-[#255C8C] italic">Transfer From</legend>
<div class="grid grid-cols-1 md:grid-cols-4 gap-3">
<div><label>Transfer Date</label><asp:TextBox ID="txtDate" runat="server" CssClass="in" TextMode="Date" AutoPostBack="true" OnTextChanged="Date_Changed"/></div>
<div><label>Floor - Line</label><asp:DropDownList ID="ddlFrom" runat="server" CssClass="searchable" AutoPostBack="true" OnSelectedIndexChanged="From_Changed"/></div>
<div><label>PO | Style | Buyer</label><asp:DropDownList ID="ddlPO" runat="server" CssClass="searchable" AutoPostBack="true" OnSelectedIndexChanged="PO_Changed"/></div>
<div><label>Color</label><asp:DropDownList ID="ddlColor" runat="server" CssClass="searchable" AutoPostBack="true" OnSelectedIndexChanged="Color_Changed"/></div>
</div></fieldset>
<fieldset class="border border-gray-400 rounded p-2 mt-3"><legend class="px-2 text-[#255C8C] italic">Transfer To (Target থাকা Line)</legend>
<div class="grid grid-cols-1 md:grid-cols-4 gap-3">
<div><label>Floor</label><asp:DropDownList ID="ddlFloor" runat="server" CssClass="searchable" AutoPostBack="true" OnSelectedIndexChanged="Floor_Changed"/></div>
<div><label>Line</label><asp:DropDownList ID="ddlTo" runat="server" CssClass="searchable" AutoPostBack="true" OnSelectedIndexChanged="To_Changed"/></div>
<div><label>Line Target (এই PO ও Color)</label><asp:TextBox ID="txtTarget" runat="server" CssClass="in bg-gray-50" ReadOnly="true"/></div>
<div><label>Reason</label><asp:TextBox ID="txtReason" runat="server" CssClass="in" MaxLength="250"/></div>
</div>
<asp:Label ID="lblNoTarget" runat="server" CssClass="text-red-600" Visible="false" Text="এই তারিখে অন্য কোনো Line-এ এই PO ও Color-এর Approved Target নেই, তাই Transfer করা যাবে না।"/></fieldset>
<div class="overflow-auto mt-3"><asp:GridView ID="gv" runat="server" AutoGenerateColumns="false" CssClass="tbl w-full" DataKeyNames="SizeCode" EmptyDataText="Line, PO ও Color সিলেক্ট করুন"><Columns>
<asp:BoundField HeaderText="Size" DataField="SizeCode"/><asp:BoundField HeaderText="Line Input" DataField="InputQty"/><asp:BoundField HeaderText="Output + Reject" DataField="Done"/><asp:BoundField HeaderText="Available Balance" DataField="Balance"/>
<asp:TemplateField HeaderText="Transfer Qty"><ItemTemplate><asp:TextBox ID="txtQty" runat="server" Text='<%# Eval("InputText") %>' AutoPostBack="true" OnTextChanged="Qty_Changed" CssClass="qty w-24 border rounded px-1 text-right bg-yellow-50" autocomplete="off" inputmode="numeric"/></ItemTemplate></asp:TemplateField>
<asp:BoundField HeaderText="After Transfer" DataField="AfterQty"/>
</Columns></asp:GridView></div>
<div class="flex gap-6 mt-2 font-medium"><span>Available Balance: <asp:Label ID="lblBalance" runat="server"/></span><span>Transfer: <asp:Label ID="lblQty" runat="server"/></span><span>After: <asp:Label ID="lblAfter" runat="server"/></span></div>
<asp:Label ID="lblOver" runat="server" CssClass="block text-red-600 font-medium mt-2" Visible="false" Text="লাল চিহ্নিত Size-এ Qty সঠিক নয় বা Available Balance-এর বেশি। ঠিক না করলে Transfer হবে না।"/>
<div class="flex justify-end gap-3 mt-3">
<asp:LinkButton runat="server" OnClick="All_Click" CssClass="rounded bg-[#4F46E5] text-white px-4 py-1.5">সব Balance দিন</asp:LinkButton>
<asp:LinkButton runat="server" OnClick="Clear_Click" CssClass="rounded bg-gray-500 text-white px-4 py-1.5">Clear</asp:LinkButton>
<asp:LinkButton ID="btnSave" runat="server" OnClick="Save_Click" CssClass="rounded bg-[#2EB85C] text-white px-4 py-1.5" OnClientClick="return confirm(&#39;Transfer করবেন?&#39;);">Transfer</asp:LinkButton></div>
<p class="font-medium mt-4 mb-1">সর্বশেষ Transfer</p>
<div class="overflow-auto" style="max-height:320px"><asp:GridView ID="gvHistory" runat="server" AutoGenerateColumns="false" CssClass="tbl w-full" DataKeyNames="TransferId" OnRowCommand="History_RowCommand" EmptyDataText="কোনো Transfer নেই"><Columns>
<asp:BoundField HeaderText="No" DataField="TransferNo"/><asp:BoundField HeaderText="Date" DataField="TransferDate" DataFormatString="{0:dd-MMM-yyyy}"/><asp:BoundField HeaderText="From" DataField="FromLine"/><asp:BoundField HeaderText="To" DataField="ToLine"/><asp:BoundField HeaderText="PO" DataField="PONo"/><asp:BoundField HeaderText="Color" DataField="ColorCode"/><asp:BoundField HeaderText="Qty" DataField="Qty"/><asp:BoundField HeaderText="Reason" DataField="Reason"/>
<asp:TemplateField><ItemTemplate><asp:LinkButton runat="server" CommandName="CancelTransfer" CommandArgument='<%# Eval("TransferId") %>' CssClass="text-red-600 underline" OnClientClick="return confirm(&#39;Transfer টি Cancel করবেন?&#39;);">Cancel</asp:LinkButton></ItemTemplate></asp:TemplateField>
</Columns></asp:GridView></div>
</div></div>
</ContentTemplate></asp:UpdatePanel></form>
<script src="https://cdn.jsdelivr.net/npm/tom-select@2.3.1/dist/js/tom-select.complete.min.js"></script>
<script>
function init() { document.querySelectorAll('select.searchable').forEach(function (el) { if (!el.tomselect) new TomSelect(el, { allowEmptyOption: true, maxOptions: null, sortField: null }); }); }
var keep = null, prm = Sys.WebForms.PageRequestManager.getInstance();
prm.add_pageLoading(function () {
    var a = document.activeElement;
    keep = a && a.classList.contains('qty') ? { id: a.id, value: a.value, typed: a.value !== a.defaultValue } : null;
});
prm.add_endRequest(function () {
    init();
    var el = keep && document.getElementById(keep.id);
    if (!el) return;
    if (keep.typed) el.value = keep.value;
    el.focus();
});
init();
</script></body></html>
