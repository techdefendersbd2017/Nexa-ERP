<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SewingInput.aspx.cs" Inherits="Nexa_ERP.Production.Cutting.SewingInput" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server"><title>Sewing Input</title><meta charset="utf-8" />
<script src="https://cdn.tailwindcss.com"></script>
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.2/css/all.min.css" />
<link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/tom-select@2.3.1/dist/css/tom-select.default.min.css" />
<style>
.tbl th{background:#255C8C;color:#fff;border:1px solid #1d4970;padding:3px 6px;font-weight:500;font-size:12px;white-space:nowrap}
.tbl td{border:1px solid #e5e7eb;padding:2px 6px;font-size:12px;white-space:nowrap}
.tbl tr:nth-child(even) td{background:#eefbfb}
@media print{.noprint,#List{display:none!important}}
</style></head>
<body><form id="form1" runat="server" class="p-2">
<asp:ScriptManager runat="server" />
<asp:UpdatePanel runat="server"><ContentTemplate>
<div id="List" class="max-w-[1320px] m-auto rounded-lg border">
<div class="bg-[#255C8C] text-white flex justify-between items-center rounded-t-lg px-4 py-2"><p class="text-xl font-medium">Saved Sewing Inputs</p><asp:LinkButton ID="lnkNew" runat="server" OnClick="btnClear_Click" OnClientClick="sessionStorage.setItem('SI_Page','Form');" CssClass="rounded bg-[#16A34A] px-3 py-2 text-sm font-medium">+ Add New</asp:LinkButton></div>
<div class="p-4"><div class="grid grid-cols-4 gap-3 items-end">
<div><label class="block text-sm font-medium">From</label><asp:TextBox ID="txtFrom" runat="server" CssClass="w-full border rounded border-gray-300 px-2 py-1 shadow-sm outline-none focus:border-[#255C8C]" TextMode="Date"/></div>
<div><label class="block text-sm font-medium">To</label><asp:TextBox ID="txtTo" runat="server" CssClass="w-full border rounded border-gray-300 px-2 py-1 shadow-sm outline-none focus:border-[#255C8C]" TextMode="Date"/></div>
<div><label class="block text-sm font-medium">Input / PO / Style No</label><asp:TextBox ID="txtSearch" runat="server" CssClass="w-full border rounded border-gray-300 px-2 py-1 shadow-sm outline-none focus:border-[#255C8C]" /></div>
<div><asp:LinkButton ID="btnSearch" runat="server" OnClick="btnSearch_Click" CssClass="rounded bg-[#4F46E5] text-white px-4 py-1.5 text-sm font-medium shadow-sm">Search</asp:LinkButton></div></div>
<div class="overflow-auto mt-4" style="max-height:480px"><asp:GridView ID="gvSaved" runat="server" AutoGenerateColumns="false" CssClass="tbl w-full" DataKeyNames="InputId" OnRowCommand="gvSaved_RowCommand" EmptyDataText="কোনো Entry পাওয়া যায়নি"><Columns>
<asp:ButtonField ButtonType="Link" CommandName="Pick" Text="Select" ControlStyle-CssClass="text-blue-700 underline" />
<asp:BoundField HeaderText="Input No" DataField="InputNo" /><asp:BoundField HeaderText="Date" DataField="InputDate" DataFormatString="{0:dd-MMM-yyyy}"/><asp:BoundField HeaderText="Buyer" DataField="BuyerName" /><asp:BoundField HeaderText="Style" DataField="StyleNo" /><asp:BoundField HeaderText="PO" DataField="PONo" /><asp:BoundField HeaderText="Line" DataField="LineName" /><asp:BoundField HeaderText="Input" DataField="InputQty" ItemStyle-CssClass="text-right"/>
</Columns></asp:GridView></div></div></div>

<div id="Entry" class="max-w-[1320px] m-auto rounded-lg border">
<div class="bg-[#255C8C] text-white flex justify-between items-center rounded-t-lg px-4 py-2"><p class="text-xl font-medium">Sewing Input (Cutting to Sewing)</p><span class="noprint"><button type="button" onclick="setPage('List')" class="rounded bg-gray-100 text-gray-700 px-3 py-2 text-sm font-medium">Back To List</button></span></div>
<div class="p-4"><asp:HiddenField ID="hfId" runat="server" Value="0" />
<fieldset class="border border-gray-400 rounded p-2"><legend class="text-sm px-2 text-[#255C8C] italic">Input From (Cutting)</legend>
<div class="grid grid-cols-4 gap-3">
<div><label class="block text-sm font-medium">Buyer</label><asp:DropDownList ID="ddlBuyer" runat="server" CssClass="searchable w-full" AutoPostBack="true" OnSelectedIndexChanged="ddlBuyer_Changed"/></div>
<div><label class="block text-sm font-medium">Style No</label><asp:DropDownList ID="ddlStyle" runat="server" CssClass="searchable w-full" AutoPostBack="true" OnSelectedIndexChanged="ddlStyle_Changed"/></div>
<div><label class="block text-sm font-medium">PO No</label><asp:DropDownList ID="ddlPO" runat="server" CssClass="searchable w-full" AutoPostBack="true" OnSelectedIndexChanged="ddlPO_Changed"/></div>
<div><label class="block text-sm font-medium">Color</label><asp:DropDownList ID="ddlColor" runat="server" CssClass="searchable w-full" AutoPostBack="true" OnSelectedIndexChanged="ddlColor_Changed"/></div>
<div><label class="block text-sm font-medium">Cutting No</label><asp:TextBox ID="txtCutNo" runat="server" CssClass="w-full border rounded border-gray-300 px-2 py-1 shadow-sm outline-none bg-gray-50" ReadOnly="true"/></div>
<div><label class="block text-sm font-medium">Cutting Floor</label><asp:TextBox ID="txtCutFloor" runat="server" CssClass="w-full border rounded border-gray-300 px-2 py-1 shadow-sm outline-none bg-gray-50" ReadOnly="true"/></div>
<div><label class="block text-sm font-medium">Ship Date</label><asp:TextBox ID="txtShip" runat="server" CssClass="w-full border rounded border-gray-300 px-2 py-1 shadow-sm outline-none bg-gray-50" ReadOnly="true"/></div>
<div class="self-end"><asp:CheckBox ID="chkSizeSet" runat="server" Text=" Size Set OK" CssClass="text-sm" /></div></div></fieldset>
<fieldset class="border border-gray-400 rounded p-2 mt-3"><legend class="text-sm px-2 text-[#255C8C] italic">Input To (Sewing)</legend>
<div class="grid grid-cols-6 gap-3">
<div><label class="block text-sm font-medium">Input No (Auto)</label><asp:TextBox ID="txtInputNo" runat="server" CssClass="w-full border rounded border-gray-300 px-2 py-1 shadow-sm outline-none focus:border-[#255C8C]" ReadOnly="true"/></div>
<div><label class="block text-sm font-medium">Input Date</label><asp:TextBox ID="txtDate" runat="server" CssClass="w-full border rounded border-gray-300 px-2 py-1 shadow-sm outline-none focus:border-[#255C8C]" TextMode="Date"/></div>
<div><label class="block text-sm font-medium">Shift</label><asp:DropDownList ID="ddlShift" runat="server" CssClass="w-full border rounded border-gray-300 px-2 py-1 shadow-sm outline-none focus:border-[#255C8C]"><asp:ListItem Text="Day (A)" Value="A"/><asp:ListItem Text="Evening (B)" Value="B"/><asp:ListItem Text="Night (C)" Value="C"/></asp:DropDownList></div>
<div><label class="block text-sm font-medium">Sewing Floor</label><asp:DropDownList ID="ddlFloor" runat="server" CssClass="searchable w-full" AutoPostBack="true" OnSelectedIndexChanged="ddlFloor_Changed"/></div>
<div><label class="block text-sm font-medium">Sewing Line</label><asp:DropDownList ID="ddlLine" runat="server" CssClass="searchable w-full" /></div>
<div><label class="block text-sm font-medium">Received By</label><asp:TextBox ID="txtReceived" runat="server" CssClass="w-full border rounded border-gray-300 px-2 py-1 shadow-sm outline-none focus:border-[#255C8C]" MaxLength="100"/></div>
<div class="col-span-6"><label class="block text-sm font-medium">Remarks</label><asp:TextBox ID="txtRemarks" runat="server" CssClass="w-full border rounded border-gray-300 px-2 py-1 shadow-sm outline-none focus:border-[#255C8C]" MaxLength="250"/></div>
</div></fieldset>
<input type="text" id="find" placeholder="Color / Size দিয়ে খুঁজুন" onkeyup="filterRows()" class="noprint border rounded px-2 py-1 mt-3 text-sm" />
<div class="overflow-auto mt-2"><asp:GridView ID="gv" runat="server" AutoGenerateColumns="false" CssClass="tbl w-full" DataKeyNames="ColorCode,SizeCode" EmptyDataText="Buyer, Style, PO ও Color সিলেক্ট করুন"><Columns>
<asp:BoundField HeaderText="Color" DataField="ColorName" /><asp:BoundField HeaderText="Size" DataField="SizeCode" /><asp:BoundField HeaderText="Order Qty" DataField="OrderQty" ItemStyle-CssClass="text-right"/><asp:BoundField HeaderText="Cut Qty" DataField="CutQty" ItemStyle-CssClass="text-right"/><asp:BoundField HeaderText="Prev. Used" DataField="PrevQty" ItemStyle-CssClass="text-right"/>
<asp:TemplateField HeaderText="Current Input"><ItemTemplate><asp:TextBox ID="txtQty" runat="server" Text='<%# Eval("InputText") %>' AutoPostBack="true" OnTextChanged="Qty_Changed" CssClass="qty w-24 border rounded px-1 text-right bg-yellow-50" autocomplete="off" inputmode="numeric"/></ItemTemplate></asp:TemplateField>
<asp:BoundField HeaderText="Balance Cut" DataField="BalanceQty" ItemStyle-CssClass="text-right"/>
</Columns></asp:GridView></div>
<div class="flex gap-6 mt-2 text-sm font-medium"><span>Total Cut: <asp:Label ID="lblCut" runat="server" /></span><span>Prev. Used: <asp:Label ID="lblPrev" runat="server" /></span><span>Current Input: <asp:Label ID="lblInput" runat="server" /></span><span>Balance: <asp:Label ID="lblBalance" runat="server" /></span></div>
<div class="noprint flex justify-end gap-3 mt-4"><asp:LinkButton ID="btnClear" runat="server" OnClick="btnClear_Click" CssClass="rounded bg-gray-500 text-white px-4 py-1.5 text-sm font-medium shadow-sm">Clear</asp:LinkButton>
<asp:LinkButton ID="btnDelete" runat="server" OnClick="btnDelete_Click" CssClass="rounded bg-[#DC2626] text-white px-4 py-1.5 text-sm font-medium shadow-sm" OnClientClick="return confirm(&#39;এই Entry মুছে ফেলবেন?&#39;);">Delete</asp:LinkButton>
<asp:LinkButton ID="btnPrint" runat="server" OnClick="btnPrint_Click" CssClass="rounded bg-[#255C8C] text-white px-4 py-1.5 text-sm font-medium shadow-sm">Save &amp; Print</asp:LinkButton>
<asp:LinkButton ID="btnSave" runat="server" OnClick="btnSave_Click" CssClass="rounded bg-[#2EB85C] text-white px-4 py-1.5 text-sm font-medium shadow-sm">Save</asp:LinkButton></div>
</div></div>
</ContentTemplate></asp:UpdatePanel></form>
<script src="https://cdn.jsdelivr.net/npm/tom-select@2.3.1/dist/js/tom-select.complete.min.js"></script>
<script>
function applyPage() { var f = sessionStorage.getItem('SI_Page') === 'Form'; document.getElementById('Entry').style.display = f ? '' : 'none'; document.getElementById('List').style.display = f ? 'none' : ''; }
function setPage(p) { sessionStorage.setItem('SI_Page', p); applyPage(); }
function filterRows() {
    var q = document.getElementById('find').value.toLowerCase();
    document.querySelectorAll('#<%= gv.ClientID %> tr').forEach(function (r) {
        if (r.cells.length < 2 || r.cells[0].tagName !== 'TD') return; // header ও empty row বাদ
        r.style.display = (r.cells[0].innerText + ' ' + r.cells[1].innerText).toLowerCase().indexOf(q) < 0 ? 'none' : '';
    });
}
function init() { document.querySelectorAll('select.searchable').forEach(function (el) { if (!el.tomselect) new TomSelect(el, { allowEmptyOption: true, maxOptions: null, sortField: null }); }); applyPage(); }

// Postback এর পর Qty box এর focus ও Find এর লেখা ধরে রাখে
var keepBox = null, keepFind = '';
var prm = Sys.WebForms.PageRequestManager.getInstance();
prm.add_pageLoading(function () {
    var a = document.activeElement;
    keepBox = a && a.classList.contains('qty') ? { id: a.id, value: a.value, typed: a.value !== a.defaultValue } : null;
    keepFind = document.getElementById('find').value;
});
prm.add_endRequest(function () {
    init();
    document.getElementById('find').value = keepFind;
    filterRows();
    var el = keepBox && document.getElementById(keepBox.id);
    if (!el) return;
    if (keepBox.typed) el.value = keepBox.value;
    el.focus();
    if (!keepBox.typed) el.select();
});
init();
</script></body></html>
