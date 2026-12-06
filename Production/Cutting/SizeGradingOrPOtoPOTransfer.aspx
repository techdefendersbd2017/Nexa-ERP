<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SizeGradingOrPOtoPOTransfer.aspx.cs" Inherits="Nexa_ERP.Production.Cutting.SizeGradingOrPOtoPOTransfer" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Size Grading / PO To PO Transfer</title>
    <meta charset="utf-8" />
    <script src="https://cdn.tailwindcss.com"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/7.3.1/css/all.min.css" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/tom-select@2.3.1/dist/css/tom-select.default.min.css" />

    <style>
        /* ---- List <-> Form পেজ টগল ---- */
        #Entry { display: none !important; }
        #Entry.active { display: block !important; }
        #Entry-list { display: block !important; }
        #Entry-list.active { display: none !important; }

        /* ---- Table ---- */
        .tbl th { background:#255C8C; color:#fff; border:1px solid #1d4970; padding:3px 6px; font-weight:500; font-size:12px; white-space:nowrap; }
        .tbl td { border:1px solid #e5e7eb; padding:2px 6px; font-size:12px; white-space:nowrap; }
        .tbl tr:nth-child(even) td { background:#eefbfb; }
        .num { text-align:right; }

        /* ---- Searchable dropdown ---- */
        .ts-wrapper.single .ts-control { padding:4px 8px; border:1px solid #d1d5db; border-radius:0.25rem; box-shadow:0 1px 2px 0 rgb(0 0 0 / 0.05); background-image:none; min-height:34px; }
        .ts-wrapper.focus .ts-control { border-color:#255C8C; }
        .ts-dropdown { border-radius:0.25rem; z-index:50; }
        .ts-dropdown .active { background-color:#255C8C; color:#fff; }

        input[readonly] { background-color:#f3f4f6; cursor:not-allowed; }
    </style>
</head>
<body>
    <form id="form1" runat="server" class="min-h-screen p-2 mt-2" novalidate="novalidate">

        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true"></asp:ScriptManager>
        <asp:UpdatePanel ID="upMain" runat="server" UpdateMode="Always">
        <ContentTemplate>

        <%-- ========================= SEARCH / SAVED TRANSFERS (LIST PAGE) ============================ --%>
        <div class="max-w-[1320px] w-full m-auto rounded-lg border" id="Entry-list">

            <div class="bg-[#255C8C] flex justify-between items-center rounded-t-lg px-4 py-2">
                <div class="text-white"><p class="text-xl mb-1 font-medium">Size Grading — Search / Saved Transfers</p></div>
                <asp:LinkButton ID="lnkAddNew" runat="server" CssClass="flex gap-1.5 items-center bg-[#16A34A] hover:bg-[#15803D] text-white transition-all duration-200 px-3 py-2 rounded cursor-pointer shadow-md font-medium text-sm no-underline justify-center">
                    <i class="fa-solid fa-plus text-xs"></i><span>Add New</span>
                </asp:LinkButton>
            </div>

            <div class="bg-[#ffffff] shadow-xl rounded-b-lg p-4">
                <fieldset class="border border-gray-400 rounded p-2">
                    <div class="grid grid-cols-7 gap-x-3 gap-y-2">
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">From</label><asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">To</label><asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Buyer</label><asp:DropDownList ID="ddlSBuyer" runat="server" CssClass="searchable w-full"></asp:DropDownList></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Transfer No</label><asp:TextBox ID="txtSTransfer" runat="server" placeholder="e.g TRANSFER1002115" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">PO No</label><asp:TextBox ID="txtSPo" runat="server" placeholder="e.g PO No" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Style No</label><asp:TextBox ID="txtSStyle" runat="server" placeholder="e.g Style No" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox></div>
                        <div class="flex items-end">
                            <asp:LinkButton ID="btnSearch" runat="server" OnClick="btnSearch_Click" OnClientClick="sessionStorage.setItem('SGT_Page','List');" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#4F46E5] text-white px-4 py-1.5 shadow-sm hover:bg-[#4338CA] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                                <i class="fa-solid fa-magnifying-glass text-xs"></i><span>Search</span>
                            </asp:LinkButton>
                        </div>
                    </div>
                </fieldset>

                <fieldset class="border border-gray-400 rounded p-2 mt-6">
                    <div class="border border-gray-400 bg-gray-300 rounded w-full overflow-auto pt-6" style="max-height:480px;">
                        <asp:GridView ID="gvSaved" runat="server" AutoGenerateColumns="false" CssClass="tbl w-full bg-white" GridLines="None"
                            DataKeyNames="TransferId" OnRowCommand="gvSaved_RowCommand" EmptyDataText="কোনো Transfer পাওয়া যায়নি">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditTransfer" CommandArgument='<%# Eval("TransferId") %>' CausesValidation="false"
                                            OnClientClick="sessionStorage.setItem('SGT_Page','Form');" CssClass="text-blue-700 underline">Select</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Transfer No" DataField="TransferNo" />
                                <asp:BoundField HeaderText="Date" DataField="TransferDate" DataFormatString="{0:dd-MMM-yyyy}" />
                                <asp:BoundField HeaderText="Buyer" DataField="BuyerName" />
                                <asp:BoundField HeaderText="Style" DataField="StyleNo" />
                                <asp:BoundField HeaderText="PO" DataField="PONo" />
                                <asp:BoundField HeaderText="Cutting No" DataField="CuttingNo" />
                                <asp:BoundField HeaderText="Floor" DataField="FloorName" />
                                <asp:BoundField HeaderText="Transfer Qty" DataField="TotalQty" ItemStyle-CssClass="num" />
                                <asp:CheckBoxField HeaderText="Active" DataField="IsActive" />
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <a target="_blank" class="text-blue-700 underline" href='CuttingBundlePrint.aspx?id=<%# Eval("EntryId") %>&type=chart&transferId=<%# Eval("TransferId") %>'>Chart</a>
                                        &nbsp;|&nbsp;
                                        <a target="_blank" class="text-blue-700 underline" href='CuttingBundlePrint.aspx?id=<%# Eval("EntryId") %>&type=card&transferId=<%# Eval("TransferId") %>'>Card</a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </fieldset>
            </div>
        </div>
        <%-- ========================= LIST PAGE CLOSE ============================ --%>


        <%-- ========================= FORM PAGE ============================ --%>
        <div class="max-w-[1320px] w-full m-auto rounded-lg border" id="Entry">

            <div class="bg-[#255C8C] flex justify-between items-center rounded-t-lg px-4 py-2">
                <div class="text-white">
                    <p class="text-xl mb-0.5 font-medium">PO To PO Transfer (Size Grading)</p>
                    <p class="text-sm"><asp:Label ID="lblMode" runat="server" Text="New Transfer"></asp:Label></p>
                </div>
                <asp:LinkButton ID="lnkBackToList" runat="server" CssClass="flex gap-2 items-center bg-[#f0f0f0] hover:bg-[#cbd5e1] text-gray-700 transition-all duration-200 px-3 py-2 rounded cursor-pointer no-underline font-medium text-sm">
                    <i class="fa-solid fa-arrow-left text-gray-500"></i><span>Back To List</span>
                </asp:LinkButton>
            </div>

            <div class="bg-[#ffffff] shadow-xl rounded-b-lg p-4">
                <asp:HiddenField ID="hfUserId" runat="server" />
                <asp:HiddenField ID="hfTransferId" runat="server" Value="0" />
                <asp:HiddenField ID="hfEntryId" runat="server" Value="0" />
                <asp:HiddenField ID="hfPoId" runat="server" Value="0" />

                <!-- ================= 1) MASTER ================= -->
                <fieldset class="border border-gray-400 rounded w-full p-2">
                    <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Master Info</legend>
                    <div class="grid grid-cols-6 gap-x-3 gap-y-2 w-full">
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Transfer No (Auto)</label><asp:TextBox ID="txtTransferNo" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" ReadOnly="true"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Date</label><asp:TextBox ID="txtTransferDate" runat="server" TextMode="Date" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Section</label><asp:TextBox ID="txtSection" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" ReadOnly="true"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Cutting Floor</label><asp:DropDownList ID="ddlFloor" runat="server" CssClass="searchable w-full" AutoPostBack="true" OnSelectedIndexChanged="ddlFloor_SelectedIndexChanged"></asp:DropDownList></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Line</label><asp:DropDownList ID="ddlLine" runat="server" CssClass="searchable w-full"></asp:DropDownList></div>
                        <div class="flex items-end pb-1.5"><asp:CheckBox ID="chkIsActive" runat="server" Text=" Is Active?" Checked="true" CssClass="text-sm font-medium" /></div>
                    </div>
                </fieldset>

                <!-- ================= 2) FROM / TO ================= -->
                <div class="grid grid-cols-12 gap-x-3 mt-4">
                    <div class="col-span-6">
                        <fieldset class="border border-gray-400 rounded w-full p-2 h-full">
                            <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Transfer From (Send)</legend>
                            <div class="grid grid-cols-3 gap-x-3 gap-y-2 w-full">
                                <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Buyer</label><asp:DropDownList ID="ddlBuyer" runat="server" CssClass="searchable w-full" AutoPostBack="true" OnSelectedIndexChanged="ddlBuyer_SelectedIndexChanged"></asp:DropDownList></div>
                                <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Style</label><asp:DropDownList ID="ddlStyle" runat="server" CssClass="searchable w-full" AutoPostBack="true" OnSelectedIndexChanged="ddlStyle_SelectedIndexChanged"></asp:DropDownList></div>
                                <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Cutting Number</label><asp:DropDownList ID="ddlEntry" runat="server" CssClass="searchable w-full" AutoPostBack="true" OnSelectedIndexChanged="ddlEntry_SelectedIndexChanged"></asp:DropDownList></div>
                            </div>
                        </fieldset>
                    </div>
                    <div class="col-span-6">
                        <fieldset class="border border-gray-400 rounded w-full p-2 h-full">
                            <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Transfer To (Receive) — Same PO</legend>
                            <div class="grid grid-cols-3 gap-x-3 gap-y-2 w-full">
                                <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Buyer</label><asp:TextBox ID="txtToBuyer" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" ReadOnly="true"></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Style</label><asp:TextBox ID="txtToStyle" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" ReadOnly="true"></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">PO</label><asp:TextBox ID="txtToPo" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" ReadOnly="true"></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Delivery Date</label><asp:TextBox ID="txtDeliveryDate" runat="server" TextMode="Date" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Production Month</label><asp:TextBox ID="txtProdMonth" runat="server" TextMode="Month" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Cutting No</label><asp:TextBox ID="txtCuttingNo" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" ReadOnly="true"></asp:TextBox></div>
                            </div>
                        </fieldset>
                    </div>
                </div>

                <!-- ================= 3) ADD ROW ================= -->
                <fieldset class="border border-gray-400 rounded w-full p-2 mt-4">
                    <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Size Transfer (Roll → From Size → To Size)</legend>
                    <div class="grid grid-cols-6 gap-x-3 gap-y-2 w-full">
                        <div class="flex flex-col gap-0.5 w-full col-span-2"><label class="text-sm font-medium">Roll</label><asp:DropDownList ID="ddlRoll" runat="server" CssClass="searchable w-full" AutoPostBack="true" OnSelectedIndexChanged="ddlRoll_SelectedIndexChanged"></asp:DropDownList></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">From Size (Balance)</label><asp:DropDownList ID="ddlFromSize" runat="server" CssClass="searchable w-full" AutoPostBack="true" OnSelectedIndexChanged="ddlFromSize_SelectedIndexChanged"></asp:DropDownList></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Balance Cut Qty</label><asp:TextBox ID="txtBalance" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" ReadOnly="true"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">To Size</label><asp:DropDownList ID="ddlToSize" runat="server" CssClass="searchable w-full"></asp:DropDownList></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Transfer Qty</label><asp:TextBox ID="txtTransferQty" runat="server" TextMode="Number" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm bg-yellow-50"></asp:TextBox></div>
                        <div class="flex items-end justify-end col-span-6">
                            <asp:LinkButton ID="btnAdd" runat="server" OnClick="btnAdd_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#16A34A] text-white px-4 py-1.5 shadow-sm hover:bg-[#15803D] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                                <i class="fa-solid fa-plus text-xs"></i><span>Add</span>
                            </asp:LinkButton>
                        </div>
                    </div>
                </fieldset>

                <!-- ================= 4) GRID ================= -->
                <fieldset class="border border-gray-400 rounded p-2 mt-4">
                    <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Transfer Details</legend>
                    <div class="border border-gray-400 bg-gray-300 rounded w-full overflow-auto pt-6" style="max-height:360px;">
                        <asp:GridView ID="gvLines" runat="server" AutoGenerateColumns="false" CssClass="tbl w-full bg-white" GridLines="None"
                            OnRowCommand="gvLines_RowCommand" EmptyDataText="কোনো সারি যুক্ত নেই">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkDel" runat="server" CommandName="DelRow" CommandArgument='<%# Container.DataItemIndex %>' CausesValidation="false" CssClass="text-red-600 hover:text-red-800 no-underline"><i class="fa-solid fa-trash"></i></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="SL#" DataField="SlNo" />
                                <asp:BoundField HeaderText="From PO" DataField="PoNo" />
                                <asp:BoundField HeaderText="From Style" DataField="StyleNo" />
                                <asp:BoundField HeaderText="From Color" DataField="ColorName" />
                                <asp:BoundField HeaderText="From Size" DataField="FromSize" />
                                <asp:BoundField HeaderText="From PO Qty" DataField="FromPoQty" ItemStyle-CssClass="num" />
                                <asp:BoundField HeaderText="Delivery Date" DataField="DeliveryText" />
                                <asp:BoundField HeaderText="From Roll No" DataField="RollNo" />
                                <asp:BoundField HeaderText="Shade" DataField="Shade" />
                                <asp:BoundField HeaderText="Balance Cut Qty" DataField="Balance" ItemStyle-CssClass="num" />
                                <asp:TemplateField HeaderText="Transfer Qty">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtQty" runat="server" Text='<%# Eval("Qty") %>' TextMode="Number" CssClass="border rounded px-1 w-20 text-right bg-yellow-50"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="To Color" DataField="ToColorName" />
                                <asp:BoundField HeaderText="To Size" DataField="ToSize" />
                                <asp:BoundField HeaderText="To PO Qty" DataField="ToPoQty" ItemStyle-CssClass="num" />
                                <asp:BoundField HeaderText="To Buyer" DataField="BuyerName" />
                                <asp:BoundField HeaderText="To PO" DataField="PoNo" />
                                <asp:BoundField HeaderText="To Style" DataField="StyleNo" />
                            </Columns>
                        </asp:GridView>
                    </div>
                    <p class="text-sm mt-1 font-medium">Total Transfer Qty: <asp:Label ID="lblTotal" runat="server" Text="0"></asp:Label></p>
                </fieldset>

                <!-- ================= ACTION BAR ================= -->
                <div class="space-x-4 flex justify-between items-center mt-6">
                    <div class="flex gap-4 items-center">
                        <asp:LinkButton ID="btnBundleChart" runat="server" OnClick="btnBundleChart_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#255C8C] text-white px-4 py-1.5 shadow-sm hover:bg-[#1d4970] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                            <i class="fa-solid fa-table-list"></i><span>Bundle Chart</span>
                        </asp:LinkButton>
                        <asp:LinkButton ID="btnBundleCard" runat="server" OnClick="btnBundleCard_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#255C8C] text-white px-4 py-1.5 shadow-sm hover:bg-[#1d4970] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                            <i class="fa-solid fa-print"></i><span>Bundle Card (Sticker)</span>
                        </asp:LinkButton>
                    </div>
                    <div class="flex gap-4 items-center">
                        <asp:LinkButton ID="btnClear" runat="server" OnClick="btnClear_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-gray-500 text-white px-4 py-1.5 shadow-sm hover:bg-gray-600 cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                            <i class="fa-solid fa-rotate-right text-xs"></i><span>Clear</span>
                        </asp:LinkButton>
                        <asp:LinkButton ID="btnDelete" runat="server" OnClick="btnDelete_Click" OnClientClick="return confirm('এই Transfer মুছে ফেলবেন?');" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#DC2626] text-white px-4 py-1.5 shadow-sm hover:bg-[#B91C1C] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                            <i class="fa-solid fa-trash"></i><span>Delete</span>
                        </asp:LinkButton>
                        <asp:LinkButton ID="btnSave" runat="server" OnClick="btnSave_Click" CssClass="flex items-center gap-1.5 rounded bg-[#2EB85C] text-white px-4 py-1.5 shadow-sm hover:bg-[#1E7E34] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                            <i class="fa-solid fa-save"></i><span>Save</span>
                        </asp:LinkButton>
                    </div>
                </div>

            </div>
        </div>
        <%-- ========================= FORM PAGE CLOSE ============================ --%>

        </ContentTemplate>
        </asp:UpdatePanel>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/tom-select@2.3.1/dist/js/tom-select.complete.min.js"></script>

    <script>
        var IDS = {
            addNew: '<%= lnkAddNew.ClientID %>',
            back:    '<%= lnkBackToList.ClientID %>',
            transferId: '<%= hfTransferId.ClientID %>',
            clear:   '<%= btnClear.UniqueID %>'
        };

        function initSelects() {
            document.querySelectorAll('select.searchable').forEach(function (el) {
                if (el.tomselect) return;
                new TomSelect(el, { create: false, allowEmptyOption: true, maxOptions: null, sortField: null });
            });
        }

        function applyPage() {
            var entry = document.getElementById('Entry');
            var list = document.getElementById('Entry-list');
            var isForm = sessionStorage.getItem('SGT_Page') === 'Form';
            entry.classList.toggle('active', isForm);
            list.classList.toggle('active', isForm);
        }
        function setPage(name) { sessionStorage.setItem('SGT_Page', name); applyPage(); }

        document.addEventListener('click', function (e) {
            if (e.target.closest('#' + IDS.addNew)) {
                e.preventDefault();
                var hf = document.getElementById(IDS.transferId);
                if (hf && hf.value && hf.value !== '0') {
                    sessionStorage.setItem('SGT_Page', 'Form');
                    __doPostBack(IDS.clear, '');
                } else {
                    setPage('Form');
                }
            } else if (e.target.closest('#' + IDS.back)) {
                e.preventDefault();
                setPage('List');
            }
        });

        initSelects();
        applyPage();

        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
            initSelects();
            applyPage();
        });
    </script>
</body>
</html>
