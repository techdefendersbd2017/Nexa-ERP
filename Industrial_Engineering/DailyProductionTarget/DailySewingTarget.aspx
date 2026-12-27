<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DailySewingTarget.aspx.cs" Inherits="Nexa_ERP.Production.SewingProduction.DailySewingTarget" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Daily Sewing Target</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <!-- tailwind css link -->
    <script src="https://cdn.tailwindcss.com"></script>
    <!-- icon link -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/7.3.1/css/all.min.css" />

    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/tom-select@2.3.1/dist/css/tom-select.default.min.css" />
    <style>@media print{.noprint,#List{display:none!important}}</style>
    <style type="text/tailwindcss">
        .nx-label { @apply text-sm font-medium text-gray-700; }
        .nx-input { @apply w-full border rounded outline-none border-gray-300 px-2 py-1 bg-white focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out text-sm; }
        .nx-ro { @apply bg-gray-200 font-semibold text-center; }
        .nx-btn { @apply flex items-center gap-1.5 rounded text-white px-4 py-1.5 shadow-sm cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline; }
        .nx-card { @apply bg-[#FBFCFE] p-3 rounded border border-gray-400; }
        .nx-title { @apply text-sm font-semibold text-[#255C8C] mb-2 flex items-center gap-2; }
        .nx-grid th { @apply bg-[#255C8C] text-white text-xs font-semibold px-2 py-1.5 text-left whitespace-nowrap; }
        .nx-grid td { @apply text-sm px-2 py-1 border-t border-gray-200; }
        .nx-grid tr:nth-child(even) td { @apply bg-gray-50; }
    </style>
</head>
<body class="bg-gray-100">
    <form id="form1" runat="server" class="min-h-screen p-2 mt-2">
        <asp:ScriptManager runat="server" />
        <asp:UpdatePanel runat="server"><ContentTemplate>
        <div id="List" class="max-w-[1320px] w-full m-auto rounded-lg border bg-white">
            <div class="bg-[#255C8C] text-white flex justify-between items-center rounded-t-lg px-4 py-2">
                <p class="text-xl font-medium">Saved Sewing Targets</p>
                <asp:LinkButton ID="lnkNew" runat="server" OnClick="btnClear_Click" OnClientClick="sessionStorage.setItem('DST_Page','Form');" CssClass="rounded bg-[#16A34A] px-3 py-2 text-sm font-medium">+ Add New</asp:LinkButton>
            </div>
            <div class="p-4">
                <%-- existing targets --%>
                <div class="nx-card">
                    <p class="nx-title"><i class="fa-solid fa-list"></i>Existing Targets</p>
                    <div class="flex flex-wrap items-end gap-2 mb-2">
                        <div class="flex flex-col gap-0.5"><label class="nx-label">From</label><asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="nx-input"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5"><label class="nx-label">To</label><asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="nx-input"></asp:TextBox></div>
                        <asp:LinkButton ID="btnSearch" runat="server" OnClick="btnSearch_Click" CssClass="nx-btn bg-[#255C8C] hover:bg-[#1c4669]"><i class="fa-solid fa-magnifying-glass"></i><span>Search</span></asp:LinkButton>
                    </div>
                    <div class="border border-gray-300 bg-white rounded overflow-auto max-h-[480px]">
                        <asp:GridView ID="gvList" runat="server" AutoGenerateColumns="false" DataKeyNames="TargetId" CssClass="nx-grid w-full" GridLines="None" ShowHeaderWhenEmpty="true" EmptyDataText="No targets found." OnSelectedIndexChanged="gvList_SelectedIndexChanged">
                            <Columns>
                                <asp:BoundField DataField="TargetDate" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
                                <asp:BoundField DataField="FloorName" HeaderText="Floor" />
                                <asp:BoundField DataField="LineName" HeaderText="Line" />
                                <asp:BoundField DataField="TotalTarget" HeaderText="Target" />
                                <asp:BoundField DataField="Status" HeaderText="Status" />
                                <asp:BoundField DataField="RevisionNo" HeaderText="Rev" />
                                <asp:CommandField ShowSelectButton="true" SelectText="Open" ControlStyle-CssClass="text-[#255C8C] font-medium" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>

            </div>
        </div>

        <div id="Entry" class="max-w-[1320px] w-full m-auto rounded-lg border">

            <%-- header --%>
            <div class="bg-[#255C8C] flex flex-wrap justify-between items-center rounded-t-lg px-4 py-2 gap-2">
                <p class="text-white text-xl font-medium"><i class="fa-solid fa-bullseye mr-2"></i>Daily Sewing Target</p>
                <div class="flex items-center gap-2 text-xs">
                    <button type="button" onclick="setPage('List')" class="noprint rounded bg-gray-100 text-gray-700 px-3 py-1.5 font-medium">Back To List</button>
                    <span class="text-white/80">Status:</span>
                    <asp:Label ID="lblStatus" runat="server" Text="Draft" CssClass="px-3 py-0.5 rounded-full bg-gray-200 text-gray-700 font-semibold"></asp:Label>
                    <asp:Label ID="lblRevNo" runat="server" Text="Rev: 0" CssClass="px-3 py-0.5 rounded-full bg-white/20 text-white font-semibold"></asp:Label>
                </div>
            </div>

            <div class="bg-white shadow-xl rounded-b-lg p-4 space-y-3">
                <asp:HiddenField ID="hfUserId" runat="server" />
                <asp:HiddenField ID="hfTargetId" runat="server" />
                <asp:HiddenField ID="hfDetailId" runat="server" />

                <%-- workflow stepper --%>
                <div class="flex flex-wrap items-center gap-2 text-xs font-medium">
                    <span class="px-3 py-1 rounded-full bg-[#255C8C] text-white">1. Draft</span><i class="fa-solid fa-chevron-right text-gray-400"></i>
                    <span class="px-3 py-1 rounded-full bg-gray-200 text-gray-600">2. Submitted</span><i class="fa-solid fa-chevron-right text-gray-400"></i>
                    <span class="px-3 py-1 rounded-full bg-gray-200 text-gray-600">3. Approved</span>
                    <span class="px-3 py-1 rounded-full bg-red-100 text-red-600 ml-2">Rejected</span>
                    <span class="px-3 py-1 rounded-full bg-amber-100 text-amber-700">Revised</span>
                </div>

                <%-- summary cards --%>
                <div class="grid grid-cols-2 md:grid-cols-4 gap-3">
                    <div class="rounded border-l-4 border-[#255C8C] bg-white shadow-sm p-3"><p class="text-xs text-gray-500">Line Total Target</p><asp:Label ID="lblLineTarget" runat="server" Text="0" CssClass="text-2xl font-bold text-[#255C8C]"></asp:Label><span class="text-xs text-gray-500"> Pcs</span></div>
                    <div class="rounded border-l-4 border-[#2EB85C] bg-white shadow-sm p-3"><p class="text-xs text-gray-500">Total Manpower</p><asp:Label ID="lblTotalMP" runat="server" Text="0" CssClass="text-2xl font-bold text-[#2EB85C]"></asp:Label></div>
                    <div class="rounded border-l-4 border-[#E0A800] bg-white shadow-sm p-3"><p class="text-xs text-gray-500">Hourly Distributed</p><span id="lblHourSum" class="text-2xl font-bold text-[#E0A800]">0</span><span class="text-xs text-gray-500"> Pcs</span></div>
                    <div class="rounded border-l-4 border-red-500 bg-white shadow-sm p-3"><p class="text-xs text-gray-500">Remaining to Distribute</p><span id="lblHourDiff" class="text-2xl font-bold text-red-500">0</span><span class="text-xs text-gray-500"> Pcs</span></div>
                </div>

                <%-- entry fields --%>
                <div class="nx-card">
                    <p class="nx-title"><i class="fa-solid fa-pen-to-square"></i>Target Entry</p>
                    <div class="grid grid-cols-2 md:grid-cols-4 xl:grid-cols-6 gap-x-2 gap-y-2">
                        <div class="flex flex-col gap-0.5">
                            <label class="nx-label">Target Date</label>
                            <asp:TextBox ID="txtTargetDate" runat="server" ClientIDMode="Static" placeholder="dd-MMM-yyyy" CssClass="nx-input" TextMode="Date"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-0.5">
                            <label class="nx-label">Floor</label>
                            <asp:DropDownList ID="ddlFloor" runat="server" ClientIDMode="Static" CssClass="searchable w-full" AutoPostBack="true" OnSelectedIndexChanged="Cascade_Changed"><asp:ListItem Value="">-- Select Floor --</asp:ListItem></asp:DropDownList>
                        </div>
                        <div class="flex flex-col gap-0.5">
                            <label class="nx-label">Sewing Line</label>
                            <asp:DropDownList ID="ddlLine" runat="server" ClientIDMode="Static" CssClass="searchable w-full" AutoPostBack="true" OnSelectedIndexChanged="Cascade_Changed"><asp:ListItem Value="">-- Select Line --</asp:ListItem></asp:DropDownList>
                        </div>
                        <div class="flex flex-col gap-0.5">
                            <label class="nx-label">Buyer</label>
                            <asp:DropDownList ID="ddlBuyer" runat="server" ClientIDMode="Static" CssClass="searchable w-full" AutoPostBack="true" OnSelectedIndexChanged="Cascade_Changed"><asp:ListItem Value="">-- Select Buyer --</asp:ListItem></asp:DropDownList>
                        </div>
                        <div class="flex flex-col gap-0.5">
                            <label class="nx-label">Style</label>
                            <asp:DropDownList ID="ddlStyle" runat="server" ClientIDMode="Static" CssClass="searchable w-full" AutoPostBack="true" OnSelectedIndexChanged="Cascade_Changed"><asp:ListItem Value="">-- Select Style --</asp:ListItem></asp:DropDownList>
                        </div>
                        <div class="flex flex-col gap-0.5">
                            <label class="nx-label">Order No</label>
                            <asp:DropDownList ID="ddlOrder" runat="server" ClientIDMode="Static" CssClass="searchable w-full" AutoPostBack="true" OnSelectedIndexChanged="Cascade_Changed"><asp:ListItem Value="">-- Select Order --</asp:ListItem></asp:DropDownList>
                        </div>
                        <div class="flex flex-col gap-0.5">
                            <label class="nx-label">Color</label>
                            <asp:DropDownList ID="ddlColor" runat="server" ClientIDMode="Static" CssClass="searchable w-full"><asp:ListItem Value="">-- Select Color --</asp:ListItem></asp:DropDownList>
                        </div>
                        <div class="flex flex-col gap-0.5">
                            <label class="nx-label">SMV</label>
                            <asp:TextBox ID="txtSMV" runat="server" ClientIDMode="Static" placeholder="Auto" CssClass="nx-input nx-ro" ReadOnly="true" ></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-0.5">
                            <label class="nx-label">Total Manpower</label>
                            <asp:TextBox ID="txtManpower" runat="server" ClientIDMode="Static" placeholder="0" CssClass="nx-input" onfocus="this.select()"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-0.5">
                            <label class="nx-label">Working Hours</label>
                            <asp:TextBox ID="txtWorkHours" runat="server" ClientIDMode="Static" placeholder="8" CssClass="nx-input" onfocus="this.select()"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-0.5">
                            <label class="nx-label">Efficiency (%)</label>
                            <asp:TextBox ID="txtEfficiency" runat="server" ClientIDMode="Static" placeholder="0" CssClass="nx-input" onfocus="this.select()"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-0.5">
                            <label class="nx-label">Calculated Target (Pcs)</label>
                            <asp:TextBox ID="txtCalcTarget" runat="server" ClientIDMode="Static" placeholder="0" CssClass="nx-input nx-ro" ReadOnly="true" ></asp:TextBox>
                        </div>

                        <div class="flex flex-col gap-0.5">
                            <label class="nx-label flex items-center gap-2">Manual Target <asp:CheckBox ID="chkManual" runat="server" ClientIDMode="Static" Text="Override" CssClass="text-xs font-normal" /></label>
                            <asp:TextBox ID="txtManualTarget" runat="server" ClientIDMode="Static" Text="0" Enabled="false" CssClass="nx-input" onfocus="this.select()"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-0.5">
                            <label class="nx-label">Final Daily Target (Pcs)</label>
                            <asp:TextBox ID="txtDailyTarget" runat="server" ClientIDMode="Static" Text="0" ReadOnly="true" CssClass="nx-input nx-ro text-[#255C8C]"></asp:TextBox>
                        </div>
                        <div class="flex flex-col gap-0.5 col-span-2 md:col-span-2 xl:col-span-3">
                            <label class="nx-label">Remarks</label>
                            <asp:TextBox ID="txtRemarks" runat="server" placeholder="Remarks" CssClass="nx-input"></asp:TextBox>
                        </div>
                        <div class="flex items-end justify-end gap-2 col-span-2 xl:col-span-1">
                            <asp:LinkButton ID="btnAdd" runat="server" OnClick="btnAdd_Click" CssClass="nx-btn bg-[#2EB85C] hover:bg-[#1E7E34]"><i class="fa-solid fa-plus"></i><span>Add</span></asp:LinkButton>
                            <asp:LinkButton ID="btnClearRow" runat="server" OnClick="btnClearRow_Click" CssClass="nx-btn bg-gray-500 hover:bg-gray-600"><i class="fa-solid fa-eraser"></i><span>Clear</span></asp:LinkButton>
                        </div>
                    </div>
                    <p class="text-xs text-gray-500 mt-2"><i class="fa-solid fa-circle-info mr-1"></i>Target = (Manpower × Working Minutes × Efficiency %) ÷ SMV &nbsp;|&nbsp; <span id="lblFormula" class="font-semibold text-[#255C8C]">—</span></p>
                </div>

                <%-- allocation grid + hourly --%>
                <div class="grid grid-cols-1 xl:grid-cols-3 gap-3">

                    <div class="xl:col-span-2 nx-card">
                        <p class="nx-title"><i class="fa-solid fa-layer-group"></i>Line Allocation (Style / Order / Color)</p>
                        <div class="border border-gray-300 bg-white rounded overflow-auto h-72">
                            <asp:GridView ID="gvDetails" runat="server" AutoGenerateColumns="false" CssClass="nx-grid w-full" GridLines="None" ShowHeaderWhenEmpty="true" OnRowCommand="gvDetails_RowCommand" EmptyDataText="No allocation added yet." EmptyDataRowStyle-CssClass="text-center text-gray-400 p-4">
                                <Columns>
                                    <asp:BoundField DataField="BuyerName" HeaderText="Buyer" />
                                    <asp:BoundField DataField="StyleNo" HeaderText="Style" />
                                    <asp:BoundField DataField="PONo" HeaderText="Order" />
                                    <asp:BoundField DataField="ColorCode" HeaderText="Color" />
                                    <asp:BoundField DataField="SMV" HeaderText="SMV" DataFormatString="{0:N2}" />
                                    <asp:BoundField DataField="Manpower" HeaderText="MP" />
                                    <asp:BoundField DataField="WorkHours" HeaderText="Hrs" />
                                    <asp:BoundField DataField="Efficiency" HeaderText="Eff %" DataFormatString="{0:N1}" />
                                    <asp:BoundField DataField="DailyTarget" HeaderText="Target" ItemStyle-CssClass="font-semibold text-[#255C8C]" />
                                    <asp:BoundField DataField="ActualQty" HeaderText="Actual" />
                                    <asp:BoundField DataField="Achievement" HeaderText="Ach %" DataFormatString="{0:N1}" />
                                    <asp:TemplateField HeaderText="Action">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditRow" CommandArgument='<%# Container.DataItemIndex %>' CssClass="text-[#255C8C] hover:text-blue-800 mr-2"><i class="fa-solid fa-pen"></i></asp:LinkButton>
                                            <asp:LinkButton ID="lnkDelete" runat="server" CommandName="DeleteRow" CommandArgument='<%# Container.DataItemIndex %>' CssClass="text-red-500 hover:text-red-700" OnClientClick="return confirm('Remove this allocation?');"><i class="fa-solid fa-trash"></i></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>

                    <div class="nx-card">
                        <div class="flex justify-between items-center">
                            <p class="nx-title"><i class="fa-regular fa-clock"></i>Hourly Target</p>
                            <button type="button" id="btnAutoDist" class="nx-btn bg-[#255C8C] hover:bg-[#1c4669] !py-1 text-xs"><i class="fa-solid fa-wand-magic-sparkles"></i><span>Auto Distribute</span></button>
                        </div>
                        <div class="border border-gray-300 bg-white rounded overflow-auto">
                            <table class="nx-grid w-full text-sm">
                                <thead><tr><th>Time</th><th class="text-center">Work</th><th>Target</th><th class="text-center">Cum.</th><th class="text-center">%</th></tr></thead>
                                <tbody>
                                <tr class="hr-row border-t">
                                    <td class="px-2 py-1 font-medium whitespace-nowrap">08:00 – 09:00</td>
                                    <td class="px-2 py-1 text-center"><asp:CheckBox ID="chkH1" runat="server" Checked="true" ClientIDMode="Static" CssClass="hr-chk" /></td>
                                    <td class="px-2 py-1"><asp:TextBox ID="txtH1" runat="server" Text="0" ClientIDMode="Static" CssClass="nx-input hr-val text-center" onfocus="this.select()"></asp:TextBox></td>
                                    <td class="px-2 py-1 text-center text-gray-500"><span class="hr-cum">0</span></td>
                                    <td class="px-2 py-1 text-center text-gray-500"><span class="hr-pct">0%</span></td>
                                </tr>
                                <tr class="hr-row border-t">
                                    <td class="px-2 py-1 font-medium whitespace-nowrap">09:00 – 10:00</td>
                                    <td class="px-2 py-1 text-center"><asp:CheckBox ID="chkH2" runat="server" Checked="true" ClientIDMode="Static" CssClass="hr-chk" /></td>
                                    <td class="px-2 py-1"><asp:TextBox ID="txtH2" runat="server" Text="0" ClientIDMode="Static" CssClass="nx-input hr-val text-center" onfocus="this.select()"></asp:TextBox></td>
                                    <td class="px-2 py-1 text-center text-gray-500"><span class="hr-cum">0</span></td>
                                    <td class="px-2 py-1 text-center text-gray-500"><span class="hr-pct">0%</span></td>
                                </tr>
                                <tr class="hr-row border-t">
                                    <td class="px-2 py-1 font-medium whitespace-nowrap">10:00 – 11:00</td>
                                    <td class="px-2 py-1 text-center"><asp:CheckBox ID="chkH3" runat="server" Checked="true" ClientIDMode="Static" CssClass="hr-chk" /></td>
                                    <td class="px-2 py-1"><asp:TextBox ID="txtH3" runat="server" Text="0" ClientIDMode="Static" CssClass="nx-input hr-val text-center" onfocus="this.select()"></asp:TextBox></td>
                                    <td class="px-2 py-1 text-center text-gray-500"><span class="hr-cum">0</span></td>
                                    <td class="px-2 py-1 text-center text-gray-500"><span class="hr-pct">0%</span></td>
                                </tr>
                                <tr class="hr-row border-t">
                                    <td class="px-2 py-1 font-medium whitespace-nowrap">11:00 – 12:00</td>
                                    <td class="px-2 py-1 text-center"><asp:CheckBox ID="chkH4" runat="server" Checked="true" ClientIDMode="Static" CssClass="hr-chk" /></td>
                                    <td class="px-2 py-1"><asp:TextBox ID="txtH4" runat="server" Text="0" ClientIDMode="Static" CssClass="nx-input hr-val text-center" onfocus="this.select()"></asp:TextBox></td>
                                    <td class="px-2 py-1 text-center text-gray-500"><span class="hr-cum">0</span></td>
                                    <td class="px-2 py-1 text-center text-gray-500"><span class="hr-pct">0%</span></td>
                                </tr>
                                <tr class="hr-row border-t">
                                    <td class="px-2 py-1 font-medium whitespace-nowrap">12:00 – 01:00</td>
                                    <td class="px-2 py-1 text-center"><asp:CheckBox ID="chkH5" runat="server" Checked="true" ClientIDMode="Static" CssClass="hr-chk" /></td>
                                    <td class="px-2 py-1"><asp:TextBox ID="txtH5" runat="server" Text="0" ClientIDMode="Static" CssClass="nx-input hr-val text-center" onfocus="this.select()"></asp:TextBox></td>
                                    <td class="px-2 py-1 text-center text-gray-500"><span class="hr-cum">0</span></td>
                                    <td class="px-2 py-1 text-center text-gray-500"><span class="hr-pct">0%</span></td>
                                </tr>
                                <tr class="bg-amber-50 text-amber-700"><td class="px-2 py-1 font-medium">01:00 – 02:00</td><td class="px-2 py-1 text-center" colspan="4"><i class="fa-solid fa-utensils mr-1"></i>Lunch Break</td></tr>
                                <tr class="hr-row border-t">
                                    <td class="px-2 py-1 font-medium whitespace-nowrap">02:00 – 03:00</td>
                                    <td class="px-2 py-1 text-center"><asp:CheckBox ID="chkH6" runat="server" Checked="true" ClientIDMode="Static" CssClass="hr-chk" /></td>
                                    <td class="px-2 py-1"><asp:TextBox ID="txtH6" runat="server" Text="0" ClientIDMode="Static" CssClass="nx-input hr-val text-center" onfocus="this.select()"></asp:TextBox></td>
                                    <td class="px-2 py-1 text-center text-gray-500"><span class="hr-cum">0</span></td>
                                    <td class="px-2 py-1 text-center text-gray-500"><span class="hr-pct">0%</span></td>
                                </tr>
                                <tr class="hr-row border-t">
                                    <td class="px-2 py-1 font-medium whitespace-nowrap">03:00 – 04:00</td>
                                    <td class="px-2 py-1 text-center"><asp:CheckBox ID="chkH7" runat="server" Checked="true" ClientIDMode="Static" CssClass="hr-chk" /></td>
                                    <td class="px-2 py-1"><asp:TextBox ID="txtH7" runat="server" Text="0" ClientIDMode="Static" CssClass="nx-input hr-val text-center" onfocus="this.select()"></asp:TextBox></td>
                                    <td class="px-2 py-1 text-center text-gray-500"><span class="hr-cum">0</span></td>
                                    <td class="px-2 py-1 text-center text-gray-500"><span class="hr-pct">0%</span></td>
                                </tr>
                                <tr class="hr-row border-t">
                                    <td class="px-2 py-1 font-medium whitespace-nowrap">04:00 – 05:00</td>
                                    <td class="px-2 py-1 text-center"><asp:CheckBox ID="chkH8" runat="server" Checked="true" ClientIDMode="Static" CssClass="hr-chk" /></td>
                                    <td class="px-2 py-1"><asp:TextBox ID="txtH8" runat="server" Text="0" ClientIDMode="Static" CssClass="nx-input hr-val text-center" onfocus="this.select()"></asp:TextBox></td>
                                    <td class="px-2 py-1 text-center text-gray-500"><span class="hr-cum">0</span></td>
                                    <td class="px-2 py-1 text-center text-gray-500"><span class="hr-pct">0%</span></td>
                                </tr>
                                </tbody>
                                <tfoot><tr class="border-t-2 font-semibold"><td class="px-2 py-1" colspan="2">Total</td><td class="px-2 py-1 text-center" id="tdHourTotal">0</td><td class="px-2 py-1 text-center" colspan="2"><span id="badgeHour" class="px-2 py-0.5 rounded-full text-xs bg-gray-200">—</span></td></tr></tfoot>
                            </table>
                        </div>
                        <p class="text-xs text-gray-500 mt-1">Hourly targets are optional and cannot exceed the daily target.</p>
                    </div>
                </div>

                <%-- approval / revision --%>
                <div class="grid grid-cols-1 xl:grid-cols-3 gap-3">
                    <div class="nx-card">
                        <p class="nx-title"><i class="fa-solid fa-stamp"></i>Approval / Revision</p>
                        <label class="nx-label">Reason (required for Reject / Revise)</label>
                        <asp:TextBox ID="txtRevisionReason" runat="server" TextMode="MultiLine" Rows="3" placeholder="Modification / rejection reason" CssClass="nx-input"></asp:TextBox>
                        <asp:CheckBox ID="chkCapOverride" runat="server" Text="Allow capacity override (authorised users)" CssClass="text-xs mt-2 block" />
                    </div>
                    <div class="xl:col-span-2 nx-card">
                        <p class="nx-title"><i class="fa-solid fa-clock-rotate-left"></i>Revision History</p>
                        <div class="border border-gray-300 bg-white rounded overflow-auto h-32">
                            <asp:GridView ID="gvHistory" runat="server" AutoGenerateColumns="false" CssClass="nx-grid w-full" GridLines="None" ShowHeaderWhenEmpty="true" EmptyDataText="No revision history.">
                                <Columns>
                                    <asp:BoundField DataField="RevisionNo" HeaderText="Rev" />
                                    <asp:BoundField DataField="PreviousTarget" HeaderText="Previous" />
                                    <asp:BoundField DataField="RevisedTarget" HeaderText="Revised" />
                                    <asp:BoundField DataField="ModifiedBy" HeaderText="Modified By" />
                                    <asp:BoundField DataField="ModifiedDate" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy HH:mm}" />
                                    <asp:BoundField DataField="Reason" HeaderText="Reason" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>


                <%-- action buttons --%>
                <div class="flex flex-wrap justify-between items-center gap-2 pt-1">
                    <div class="flex flex-wrap gap-2">
                        <asp:LinkButton ID="btnSave" runat="server" OnClick="btnSave_Click" CssClass="nx-btn bg-[#2EB85C] hover:bg-[#1E7E34]"><i class="fa-solid fa-save"></i><span>Save Draft</span></asp:LinkButton>
                        <asp:LinkButton ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" CssClass="nx-btn bg-[#255C8C] hover:bg-[#1c4669]"><i class="fa-solid fa-paper-plane"></i><span>Submit</span></asp:LinkButton>
                        <asp:LinkButton ID="btnApprove" runat="server" OnClick="btnApprove_Click" CssClass="nx-btn bg-emerald-600 hover:bg-emerald-700"><i class="fa-solid fa-circle-check"></i><span>Approve</span></asp:LinkButton>
                        <asp:LinkButton ID="btnReject" runat="server" OnClick="btnReject_Click" CssClass="nx-btn bg-red-500 hover:bg-red-600"><i class="fa-solid fa-circle-xmark"></i><span>Reject</span></asp:LinkButton>
                        <asp:LinkButton ID="btnRevise" runat="server" OnClick="btnRevise_Click" CssClass="nx-btn bg-[#E0A800] hover:bg-[#c69500]"><i class="fa-solid fa-rotate"></i><span>Revise</span></asp:LinkButton>
                        <asp:LinkButton ID="btnClear" runat="server" OnClick="btnClear_Click" CssClass="nx-btn bg-gray-500 hover:bg-gray-600"><i class="fa-solid fa-eraser"></i><span>Clear</span></asp:LinkButton>
                        <asp:LinkButton ID="btnPrint" runat="server" OnClientClick="window.print();return false;" CssClass="nx-btn bg-slate-600 hover:bg-slate-700"><i class="fa-solid fa-print"></i><span>Print</span></asp:LinkButton>
                    </div>
                    <div class="flex items-center gap-2">
                        <label class="text-sm font-semibold">Total Line Target</label>
                        <asp:TextBox ID="txtTotalTarget" runat="server" ReadOnly="true" Text="0" CssClass="w-24 border rounded border-gray-300 bg-gray-200 px-2 py-1 text-center font-semibold shadow-sm"></asp:TextBox>
                    </div>
                </div>
            </div>
        </div>
        </ContentTemplate></asp:UpdatePanel>
    </form>

<script src="https://cdn.jsdelivr.net/npm/tom-select@2.3.1/dist/js/tom-select.complete.min.js"></script>
<script>
function applyPage() { var f = sessionStorage.getItem('DST_Page') === 'Form'; document.getElementById('Entry').style.display = f ? '' : 'none'; document.getElementById('List').style.display = f ? 'none' : ''; }
function setPage(p) { sessionStorage.setItem('DST_Page', p); applyPage(); }
(function () {
    var $ = function (id) { return document.getElementById(id); };
    var toInt = function (v) { var n = parseInt(v, 10); return isNaN(n) ? 0 : n; };
    var toNum = function (v) { var n = parseFloat(v); return isNaN(n) ? 0 : n; };
    function rows() { return Array.prototype.slice.call(document.querySelectorAll('.hr-row')); }

    function post(m, data) {
        return fetch(location.pathname + '/' + m, {
            method: 'POST', credentials: 'same-origin',
            headers: { 'Content-Type': 'application/json; charset=utf-8' }, body: JSON.stringify(data || {})
        }).then(function (r) { if (!r.ok) throw new Error('Request failed: ' + m); return r.json(); })
            .then(function (j) { return j.d; });
    }
    function call(m, data) { return post(m, data).catch(function (e) { alert(e.message); return []; }); }

    /* ---------- calculation = server (stored procedure) ---------- */
    var seq = 0, timer = null;
    function payload(auto, fromHours) {
        var rs = rows();
        return {
            lineId: toInt($('ddlLine').value), buyerId: toInt($('ddlBuyer').value), styleId: toInt($('ddlStyle').value), poId: toInt($('ddlOrder').value),
            colorCode: $('ddlColor').value || '',
            manpower: toInt($('txtManpower').value), workHours: toNum($('txtWorkHours').value), efficiency: toNum($('txtEfficiency').value),
            isManual: $('chkManual').checked, manualTarget: toInt($('txtManualTarget').value),
            hourly: rs.map(function (r) { return toInt(r.querySelector('.hr-val').value); }),
            work: rs.map(function (r) { return r.querySelector('.hr-chk input').checked; }),
            autoDist: !!auto, fromHours: !!fromHours
        };
    }
    var badgeCls = {
        none: 'px-2 py-0.5 rounded-full text-xs bg-gray-200',
        ok: 'px-2 py-0.5 rounded-full text-xs bg-green-100 text-green-700',
        over: 'px-2 py-0.5 rounded-full text-xs bg-red-100 text-red-600',
        short: 'px-2 py-0.5 rounded-full text-xs bg-amber-100 text-amber-700'
    };
    function paint(r, auto, fromHours) {
        $('txtSMV').value = r.SMV > 0 ? r.SMV : '';
        $('txtCalcTarget').value = r.CalcTarget;
        $('txtDailyTarget').value = r.DailyTarget;
        $('lblFormula').textContent = r.Formula || '—';
        rows().forEach(function (row, i) {
            var box = row.querySelector('.hr-val'), chk = row.querySelector('.hr-chk input');
            if (fromHours) { chk.checked = r.Work[i]; }               // ticks follow Working Hours
            if (auto) box.value = r.Hourly[i];
            box.readOnly = !chk.checked; box.classList.toggle('bg-gray-200', !chk.checked);
            row.querySelector('.hr-cum').textContent = r.Cum[i];
            row.querySelector('.hr-pct').textContent = r.Pct[i] + '%';
        });
        $('tdHourTotal').textContent = r.HourTotal;
        $('lblHourSum').textContent = r.HourTotal;
        $('lblHourDiff').textContent = r.Remaining;
        $('lblHourDiff').className = 'text-2xl font-bold ' + (r.Remaining === 0 && r.DailyTarget > 0 ? 'text-green-600' : 'text-red-500');
        var b = $('badgeHour'); b.textContent = r.Badge; b.className = badgeCls[r.BadgeKey] || badgeCls.none;
    }
    function recalc(auto, fromHours) {
        var my = ++seq;
        post('CalcRow', payload(auto, fromHours)).then(function (r) { if (my === seq) paint(r, auto, fromHours); }).catch(function () { });
    }
    function schedule() { clearTimeout(timer); timer = setTimeout(function () { recalc(false); }, 200); }
    // প্রতি postback এর পর control গুলো নতুন হয়, তাই event আবার বাঁধতে হয়
    function init() {

        ['txtManpower', 'txtEfficiency', 'txtManualTarget'].forEach(function (id) { $(id).addEventListener('input', schedule); });
        // Working Hours changed -> working slots + hourly targets are recalculated by the procedure
        $('txtWorkHours').addEventListener('input', function () { clearTimeout(timer); timer = setTimeout(function () { recalc(true, true); }, 200); });
        $('chkManual').addEventListener('change', function () { $('txtManualTarget').disabled = !this.checked; schedule(); });
        $('btnAutoDist').addEventListener('click', function () { recalc(true); });
        rows().forEach(function (r) {
            r.querySelector('.hr-val').addEventListener('input', schedule);
            r.querySelector('.hr-chk input').addEventListener('change', function () { recalc(true); });
        });
        $('txtManualTarget').disabled = !$('chkManual').checked;
        $('ddlColor').addEventListener('change', schedule);
        document.querySelectorAll('select.searchable').forEach(function (el) { if (!el.tomselect) new TomSelect(el, { allowEmptyOption: true, maxOptions: null, sortField: null }); });
        applyPage();
        schedule();
    }
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(init);
    init();
})();
</script>
</body>
</html>
