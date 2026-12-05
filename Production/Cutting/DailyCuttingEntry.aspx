<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DailyCuttingEntry.aspx.cs" Inherits="Nexa_ERP.Production.Cutting.DailyCuttingEntry" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Daily Lay Cutting Entry</title>
    <meta charset="utf-8" />
    <!-- tailwind css link -->
    <script src="https://cdn.tailwindcss.com"></script>
    <!-- icon link -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/7.3.1/css/all.min.css" />
    <!-- Tom Select (Searchable Dropdown) -->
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
        .warn { color:#b45309; font-weight:600; }

        /* ---- Searchable dropdown কে অন্য input এর মতো দেখানোর জন্য ---- */
        .ts-wrapper.single .ts-control {
            padding: 4px 8px;
            border: 1px solid #d1d5db;
            border-radius: 0.25rem;
            box-shadow: 0 1px 2px 0 rgb(0 0 0 / 0.05);
            background-image: none;
            min-height: 34px;
        }
        .ts-wrapper.focus .ts-control { border-color: #255C8C; }
        .ts-dropdown { border-radius: 0.25rem; z-index: 50; }
        .ts-dropdown .active { background-color: #255C8C; color: #fff; }

        /* readonly ফিল্ড */
        input[readonly] { background-color: #f3f4f6; cursor: not-allowed; }
    </style>
</head>
<body>
    <form id="form1" runat="server" class="min-h-screen p-2 mt-2" novalidate="novalidate">

        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePartialRendering="true"></asp:ScriptManager>
        <asp:UpdatePanel ID="upMain" runat="server" UpdateMode="Always">
        <ContentTemplate>

        <%-- ========================= SEARCH / SAVED ENTRIES (LIST PAGE) ============================ --%>
        <div class="max-w-[1320px] w-full m-auto rounded-lg border" id="Entry-list">

            <div class="bg-[#255C8C] flex justify-between items-center rounded-t-lg px-4 py-2">
                <div class="text-white">
                    <p class="text-xl mb-1 font-medium">Search / Saved Entries</p>
                </div>
                <!-- Green Add New Button -->
                <asp:LinkButton ID="lnkAddNew" runat="server" CssClass="flex gap-1.5 items-center bg-[#16A34A] hover:bg-[#15803D] text-white transition-all duration-200 px-3 py-2 rounded cursor-pointer shadow-md font-medium text-sm no-underline justify-center">
                    <i class="fa-solid fa-plus text-xs"></i>
                    <span>Add New</span>
                </asp:LinkButton>
            </div>

            <div class="bg-[#ffffff] shadow-xl rounded-b-lg p-4">

                <fieldset class="border border-gray-400 rounded p-2">
                    <div class="grid grid-cols-7 gap-x-3 gap-y-2">
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">From</label><asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">To</label><asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Buyer</label><asp:DropDownList ID="ddlSBuyer" runat="server" CssClass="searchable w-full"></asp:DropDownList></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Floor</label><asp:DropDownList ID="ddlSFloor" runat="server" CssClass="searchable w-full"></asp:DropDownList></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">PO No</label><asp:TextBox ID="txtSPo" runat="server" placeholder="e.g PO No" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Style No</label><asp:TextBox ID="txtSStyle" runat="server" placeholder="e.g Style No" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox></div>
                        <!-- Search Button -->
                        <div class="flex items-end">
                            <asp:LinkButton ID="btnSearch" runat="server" OnClick="btnSearch_Click" OnClientClick="sessionStorage.setItem('DCE_Page','List');" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#4F46E5] text-white px-4 py-1.5 shadow-sm hover:bg-[#4338CA] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                                <i class="fa-solid fa-magnifying-glass text-xs"></i>
                                <span>Search</span>
                            </asp:LinkButton>
                        </div>
                    </div>
                </fieldset>

                <fieldset class="border border-gray-400 rounded p-2 mt-6">
                    <div class="border border-gray-400 bg-gray-300 rounded w-full overflow-auto pt-6" style="max-height:480px;">
                        <asp:GridView ID="gvSaved" runat="server" AutoGenerateColumns="false" CssClass="tbl w-full bg-white" GridLines="None"
                            DataKeyNames="EntryId" OnRowCommand="gvSaved_RowCommand" EmptyDataText="কোনো Entry পাওয়া যায়নি">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditEntry" CommandArgument='<%# Eval("EntryId") %>' CausesValidation="false"
                                            OnClientClick="sessionStorage.setItem('DCE_Page','Form');" CssClass="text-blue-700 underline">Select</asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Cutting No" DataField="CuttingNo" />
                                <asp:BoundField HeaderText="Date" DataField="CuttingDate" DataFormatString="{0:dd-MMM-yyyy hh:mm tt}" />
                                <asp:BoundField HeaderText="Buyer" DataField="BuyerName" />
                                <asp:BoundField HeaderText="Style" DataField="StyleNo" />
                                <asp:BoundField HeaderText="PO" DataField="PONo" />
                                <asp:BoundField HeaderText="Floor" DataField="FloorName" />
                                <asp:BoundField HeaderText="Line" DataField="LineName" />
                                <asp:BoundField HeaderText="Lay" DataField="TotalLay" ItemStyle-CssClass="num" />
                                <asp:BoundField HeaderText="Ratio" DataField="MarkerQty" ItemStyle-CssClass="num" />
                                <asp:BoundField HeaderText="Cut Qty" DataField="CutQty" ItemStyle-CssClass="num" />
                                <asp:BoundField HeaderText="Fabric (Y)" DataField="FabricUse" DataFormatString="{0:0.00}" ItemStyle-CssClass="num" />
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <a target="_blank" class="text-blue-700 underline" href='CuttingBundlePrint.aspx?id=<%# Eval("EntryId") %>&type=chart'>Chart</a>
                                        &nbsp;|&nbsp;
                                        <a target="_blank" class="text-blue-700 underline" href='CuttingBundlePrint.aspx?id=<%# Eval("EntryId") %>&type=card'>Card</a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </fieldset>
            </div>
        </div>
        <%-- ========================= LIST PAGE CLOSE ============================ --%>


        <%-- ========================= ENTRY FORM PAGE ============================ --%>
        <div class="max-w-[1320px] w-full m-auto rounded-lg border" id="Entry">

            <div class="bg-[#255C8C] flex justify-between items-center rounded-t-lg px-4 py-2">
                <div class="text-white">
                    <p class="text-xl mb-0.5 font-medium">Layer Cutting Entry</p>
                    <p class="text-sm"><asp:Label ID="lblMode" runat="server" Text="New Entry"></asp:Label></p>
                </div>
                <asp:LinkButton ID="lnkBackToList" runat="server" CssClass="flex gap-2 items-center bg-[#f0f0f0] hover:bg-[#cbd5e1] text-gray-700 transition-all duration-200 px-3 py-2 rounded cursor-pointer no-underline font-medium text-sm">
                    <i class="fa-solid fa-arrow-left text-gray-500"></i>
                    <span>Back To List</span>
                </asp:LinkButton>
            </div>

            <div class="bg-[#ffffff] shadow-xl rounded-b-lg p-4">
                <asp:HiddenField ID="hfUserId" runat="server" />
                <asp:HiddenField ID="hfEntryId" runat="server" Value="0" />

                <!-- ================= 1) MASTER INFO (উপরে, full width) ================= -->
                <fieldset class="border border-gray-400 rounded w-full p-2">
                    <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Master Info</legend>

                    <div class="grid grid-cols-6 gap-x-3 gap-y-2 w-full">
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Cutting (Floor)</label><asp:DropDownList ID="ddlFloor" runat="server" CssClass="searchable w-full" AutoPostBack="true" OnSelectedIndexChanged="ddlFloor_SelectedIndexChanged"></asp:DropDownList></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Cutting No (Auto)</label><asp:TextBox ID="txtCuttingNo" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" ReadOnly="true"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Line</label><asp:DropDownList ID="ddlLine" runat="server" CssClass="searchable w-full"></asp:DropDownList></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Buyer</label><asp:DropDownList ID="ddlBuyer" runat="server" CssClass="searchable w-full" AutoPostBack="true" OnSelectedIndexChanged="ddlBuyer_SelectedIndexChanged"></asp:DropDownList></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Style (Target আছে)</label><asp:DropDownList ID="ddlStyle" runat="server" CssClass="searchable w-full" AutoPostBack="true" OnSelectedIndexChanged="ddlStyle_SelectedIndexChanged"></asp:DropDownList></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">PO (Target আছে)</label><asp:DropDownList ID="ddlPO" runat="server" CssClass="searchable w-full" AutoPostBack="true" OnSelectedIndexChanged="ddlPO_SelectedIndexChanged"></asp:DropDownList></div>

                        <div class="flex flex-col gap-0.5 w-full col-span-3"><label class="text-sm font-medium">Style Description</label><asp:TextBox ID="txtStyleDesc" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" ReadOnly="true"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Order Qty</label><asp:TextBox ID="txtOrderQty" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" ReadOnly="true"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Previous Cut Qty</label><asp:TextBox ID="txtPrevCut" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" ReadOnly="true"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Cut Balance</label><asp:TextBox ID="txtCutBalance" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" ReadOnly="true"></asp:TextBox></div>

                        <div class="flex gap-x-1 items-end">
                            <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Marker Length</label><asp:TextBox ID="txtMarkerLength" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm" TextMode="Number" step="any" AutoPostBack="true" OnTextChanged="Recalc_Changed"></asp:TextBox></div>
                            <asp:DropDownList ID="ddlMarkerLenUnit" runat="server" CssClass="w-24 border rounded outline-none border-gray-300 px-1 py-1 h-[34px] focus:border-[#255C8C] shadow-sm" AutoPostBack="true" OnSelectedIndexChanged="Recalc_Changed"></asp:DropDownList>
                        </div>
                        <div class="flex gap-x-1 items-end">
                            <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Marker Width</label><asp:TextBox ID="txtMarkerWidth" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm" TextMode="Number" step="any"></asp:TextBox></div>
                            <asp:DropDownList ID="ddlMarkerWidUnit" runat="server" CssClass="w-24 border rounded outline-none border-gray-300 px-1 py-1 h-[34px] focus:border-[#255C8C] shadow-sm"></asp:DropDownList>
                        </div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Type</label><asp:DropDownList ID="ddlType" runat="server" CssClass="searchable w-full"></asp:DropDownList></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Allowance Length</label><asp:TextBox ID="txtAllowLength" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm" TextMode="Number" step="any" AutoPostBack="true" OnTextChanged="Recalc_Changed"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Allowance Width</label><asp:TextBox ID="txtAllowWidth" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm" TextMode="Number" step="any"></asp:TextBox></div>
                        <div class="flex items-end pb-1.5"><asp:CheckBox ID="chkIsTube" runat="server" Text=" Is Tube" CssClass="text-sm font-medium" /></div>

                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Bundle Qty</label><asp:TextBox ID="txtBundleQty" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm" TextMode="Number"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Min Bundle Qty</label><asp:TextBox ID="txtMinBundleQty" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm" TextMode="Number" step="any"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">B.N.S (Bundle No Start)</label><asp:TextBox ID="txtBNS" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm" TextMode="Number"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">S.N.S (Sticker Serial Start)</label><asp:TextBox ID="txtSNS" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm" TextMode="Number"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full col-span-2">
                            <label class="text-sm font-medium">Cutting Date / Time</label>
                            <div class="flex gap-1">
                                <asp:TextBox ID="txtCuttingDate" runat="server" TextMode="Date" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox>
                                <asp:TextBox ID="txtCuttingTime" runat="server" TextMode="Time" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox>
                            </div>
                        </div>

                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Employee ID</label><asp:TextBox ID="txtEmployeeId" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox></div>
                        <div class="flex items-end pb-1.5"><asp:CheckBox ID="chkContractCutting" runat="server" Text=" Contract Cutting" Checked="true" CssClass="text-sm font-medium" /></div>
                        <div class="flex flex-col gap-0.5 w-full col-span-2"><label class="text-sm font-medium">Remarks (max 20)</label><asp:TextBox ID="txtRemarks" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm" MaxLength="20"></asp:TextBox></div>
                    </div>

                    <div class="grid grid-cols-6 gap-x-3 gap-y-2 w-full mt-3 pt-3 border-t border-gray-300">
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Marker Qty (Total Ratio)</label><asp:TextBox ID="txtMarkerQty" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" ReadOnly="true"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Total Lay Qty</label><asp:TextBox ID="txtTotalLay" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" ReadOnly="true"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Cutting Qty</label><asp:TextBox ID="txtCuttingQty" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" ReadOnly="true"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Fabrics Use (Yard)</label><asp:TextBox ID="txtFabricUse" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" ReadOnly="true"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Cons./Pcs.</label><asp:TextBox ID="txtConsPcs" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" ReadOnly="true"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Cons./Dzn.</label><asp:TextBox ID="txtConsDzn" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" ReadOnly="true"></asp:TextBox></div>
                    </div>
                    <asp:Label ID="lblWarn" runat="server" CssClass="warn block mt-1 text-sm"></asp:Label>
                </fieldset>

                <!-- ================= 2) DETAILS INFO (বামে) + SIZE / RATIO (ডানে) ================= -->
                <div class="grid grid-cols-12 gap-x-3 mt-4">

                    <div class="col-span-6">
                        <fieldset class="border border-gray-400 rounded w-full p-2 h-full">
                            <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Details Info (Roll)</legend>
                            <div class="grid grid-cols-3 gap-x-3 gap-y-2 w-full">
                                <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">PO No</label><asp:TextBox ID="txtPoNo" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" ReadOnly="true"></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Color</label><asp:DropDownList ID="ddlColor" runat="server" CssClass="searchable w-full"></asp:DropDownList></div>
                                <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Lot/Batch</label><asp:TextBox ID="txtLot" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Roll No</label><asp:TextBox ID="txtRollNo" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Shrinkage</label><asp:DropDownList ID="ddlShrink" runat="server" CssClass="searchable w-full"></asp:DropDownList></div>
                                <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">GSM</label><asp:TextBox ID="txtGSM" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm" TextMode="Number" step="any"></asp:TextBox></div>
                                <div class="flex gap-x-1 items-end">
                                    <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Length</label><asp:TextBox ID="txtLength" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm" TextMode="Number" step="any"></asp:TextBox></div>
                                    <asp:DropDownList ID="ddlLenUom" runat="server" CssClass="w-24 border rounded outline-none border-gray-300 px-1 py-1 h-[34px] focus:border-[#255C8C] shadow-sm"></asp:DropDownList>
                                </div>
                                <div class="flex gap-x-1 items-end">
                                    <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Weight (Kg)</label><asp:TextBox ID="txtWeight" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm" TextMode="Number" step="any"></asp:TextBox></div>
                                    <asp:DropDownList ID="ddlShade" runat="server" CssClass="w-20 border rounded outline-none border-gray-300 px-1 py-1 h-[34px] focus:border-[#255C8C] shadow-sm"></asp:DropDownList>
                                </div>
                                <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Lay Qty (Pcs)</label><asp:TextBox ID="txtLayQty" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm" TextMode="Number"></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Order Place</label><asp:TextBox ID="txtOrderPlace" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Delivery</label><asp:TextBox ID="txtDelivery" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm" TextMode="Date"></asp:TextBox></div>
                                <div class="flex items-end justify-end col-span-3">
                                    <asp:LinkButton ID="btnAdd" runat="server" OnClick="btnAdd_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#16A34A] text-white px-4 py-1.5 shadow-sm hover:bg-[#15803D] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                                        <i class="fa-solid fa-plus text-xs"></i>
                                        <span>Add</span>
                                    </asp:LinkButton>
                                </div>
                            </div>
                        </fieldset>
                    </div>

                    <div class="col-span-6">
                        <fieldset class="border border-gray-400 rounded w-full p-2 h-full">
                            <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Size &amp; Cutting Ratio (হাতে দিন)</legend>
                            <div class="flex gap-2 mb-2 items-center">
                                <asp:LinkButton ID="btnRefreshRatio" runat="server" OnClick="btnRefreshRatio_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-gray-600 text-white px-3 py-1.5 shadow-sm hover:bg-gray-700 cursor-pointer font-medium text-sm no-underline">
                                    <i class="fa-solid fa-rotate text-xs"></i>
                                    <span>Refresh Cut. Ratio</span>
                                </asp:LinkButton>
                                <asp:TextBox ID="txtNewSize" runat="server" placeholder="নতুন Size" CssClass="w-28 border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox>
                                <asp:LinkButton ID="btnAddSize" runat="server" OnClick="btnAddSize_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-gray-600 text-white px-3 py-1.5 shadow-sm hover:bg-gray-700 cursor-pointer font-medium text-sm no-underline">
                                    <i class="fa-solid fa-plus text-xs"></i>
                                    <span>Size</span>
                                </asp:LinkButton>
                            </div>
                            <div class="overflow-auto" style="max-height:260px;">
                                <table class="tbl w-full">
                                    <thead><tr><th>Size</th><th>PO Order Qty</th><th>Ratio</th><th>Max Ratio</th><th></th></tr></thead>
                                    <tbody>
                                    <asp:Repeater ID="rptSizes" runat="server" OnItemCommand="rptSizes_ItemCommand">
                                        <ItemTemplate>
                                            <tr>
                                                <td><asp:TextBox ID="txtSizeName" runat="server" Text='<%# Eval("Name") %>' CssClass="border rounded px-1 w-20"></asp:TextBox></td>
                                                <td class="num"><%# Eval("OrderQty") %></td>
                                                <td><asp:TextBox ID="txtRatio" runat="server" Text='<%# Eval("Ratio") %>' TextMode="Number" CssClass="border rounded px-1 w-16 bg-yellow-50"></asp:TextBox></td>
                                                <td><asp:TextBox ID="txtMaxRatio" runat="server" Text='<%# Eval("MaxRatio") %>' TextMode="Number" CssClass="border rounded px-1 w-16"></asp:TextBox></td>
                                                <td><asp:LinkButton ID="lnkDelSize" runat="server" CommandName="DelSize" CommandArgument='<%# Container.ItemIndex %>' CausesValidation="false" CssClass="text-red-600 hover:text-red-800 no-underline"><i class="fa-solid fa-xmark"></i></asp:LinkButton></td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                    </tbody>
                                </table>
                            </div>
                        </fieldset>
                    </div>
                </div>

                <!-- ================= 3) REPORT SETTINGS (মাঝখানে) ================= -->
                <fieldset class="border border-gray-400 rounded w-full p-2 mt-4">
                    <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Report Settings (Company, Parts, Sticker ...)</legend>
                    <div class="grid grid-cols-6 gap-x-3 gap-y-2">
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Company</label><asp:TextBox ID="txtCompany" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Parts (comma separated)</label><asp:TextBox ID="txtParts" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Size suffix</label><asp:TextBox ID="txtSizeSuffix" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Short code (sticker)</label><asp:TextBox ID="txtShortCode" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Page wise slot (0 = off)</label><asp:TextBox ID="txtSlot" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm" TextMode="Number"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full"><label class="text-sm font-medium">Stickers per page</label><asp:TextBox ID="txtPerPage" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm" TextMode="Number"></asp:TextBox></div>
                    </div>
                </fieldset>

                <!-- ================= 4) ROLL GRID ================= -->
                <fieldset class="border border-gray-400 rounded p-2 mt-4">
                    <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Roll Information</legend>
                    <div class="border border-gray-400 bg-gray-300 rounded w-full overflow-auto pt-6" style="max-height:330px;">
                        <asp:GridView ID="gvRolls" runat="server" AutoGenerateColumns="false" CssClass="tbl w-full bg-white" GridLines="None"
                            OnRowCommand="gvRolls_RowCommand" EmptyDataText="কোনো Roll যুক্ত নেই">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkDel" runat="server" CommandName="DelRow" CommandArgument='<%# Container.DataItemIndex %>' CausesValidation="false" CssClass="text-red-600 hover:text-red-800 no-underline"><i class="fa-solid fa-trash"></i></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="SL#" DataField="SlNo" />
                                <asp:BoundField HeaderText="PO No" DataField="PoNo" />
                                <asp:BoundField HeaderText="Color Name" DataField="ColorName" />
                                <asp:BoundField HeaderText="Lot No" DataField="Lot" />
                                <asp:BoundField HeaderText="Roll No" DataField="RollNo" />
                                <asp:BoundField HeaderText="Shade" DataField="Shade" />
                                <asp:BoundField HeaderText="Lay Qty" DataField="Lay" ItemStyle-CssClass="num" />
                                <asp:BoundField HeaderText="GSM" DataField="GSM" DataFormatString="{0:0.00}" ItemStyle-CssClass="num" />
                                <asp:BoundField HeaderText="Length" DataField="Length" DataFormatString="{0:0.00}" ItemStyle-CssClass="num" />
                                <asp:BoundField HeaderText="UOM" DataField="Uom" />
                                <asp:BoundField HeaderText="Weight (Kg)" DataField="Weight" DataFormatString="{0:0.00}" ItemStyle-CssClass="num" />
                                <asp:BoundField HeaderText="Utilized(Y)" DataField="Util" DataFormatString="{0:0.00}" ItemStyle-CssClass="num" />
                                <asp:BoundField HeaderText="Th Bal(Y)" DataField="ThBal" DataFormatString="{0:0.00}" ItemStyle-CssClass="num" />
                                <asp:TemplateField HeaderText="Actl Bal(Y)">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtActl" runat="server" Text='<%# Eval("ActualBal") %>' TextMode="Number" step="any" CssClass="border rounded px-1 w-20 text-right bg-yellow-50"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField HeaderText="Wastage" DataField="Waste" DataFormatString="{0:0.00}" ItemStyle-CssClass="num" />
                                <asp:BoundField HeaderText="Shrinkage Group" DataField="Shrink" />
                                <asp:BoundField HeaderText="Delivery Date" DataField="DeliveryText" />
                                <asp:BoundField HeaderText="Order Place" DataField="OrderPlace" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </fieldset>

                <!-- ================= ACTION BAR ================= -->
                <div class="space-x-4 flex justify-between items-center mt-6">
                    <div class="flex gap-4 items-center">
                        <asp:LinkButton ID="btnBundleChart" runat="server" OnClick="btnBundleChart_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#255C8C] text-white px-4 py-1.5 shadow-sm hover:bg-[#1d4970] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                            <i class="fa-solid fa-table-list"></i>
                            <span>Bundle Chart</span>
                        </asp:LinkButton>
                        <asp:LinkButton ID="btnBundleCard" runat="server" OnClick="btnBundleCard_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#255C8C] text-white px-4 py-1.5 shadow-sm hover:bg-[#1d4970] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                            <i class="fa-solid fa-print"></i>
                            <span>Bundle Card (Sticker)</span>
                        </asp:LinkButton>
                    </div>
                    <div class="flex gap-4 items-center">
                        <asp:LinkButton ID="btnClear" runat="server" OnClick="btnClear_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-gray-500 text-white px-4 py-1.5 shadow-sm hover:bg-gray-600 cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                            <i class="fa-solid fa-rotate-right text-xs"></i>
                            <span>Clear</span>
                        </asp:LinkButton>
                        <asp:LinkButton ID="btnDelete" runat="server" OnClick="btnDelete_Click" OnClientClick="return confirm('এই Entry মুছে ফেলবেন?');" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#DC2626] text-white px-4 py-1.5 shadow-sm hover:bg-[#B91C1C] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                            <i class="fa-solid fa-trash"></i>
                            <span>Delete</span>
                        </asp:LinkButton>
                        <asp:LinkButton ID="btnSave" runat="server" OnClick="btnSave_Click" CssClass="flex items-center gap-1.5 rounded bg-[#2EB85C] text-white px-4 py-1.5 shadow-sm hover:bg-[#1E7E34] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                            <i class="fa-solid fa-save"></i>
                            <span>Save</span>
                        </asp:LinkButton>
                    </div>
                </div>

            </div>
        </div>
        <%-- ========================= ENTRY FORM PAGE CLOSE ============================ --%>

        </ContentTemplate>
        </asp:UpdatePanel>
    </form>

    <!-- Tom Select (Searchable Dropdown) -->
    <script src="https://cdn.jsdelivr.net/npm/tom-select@2.3.1/dist/js/tom-select.complete.min.js"></script>

    <script>
        var IDS = {
            addNew:  '<%= lnkAddNew.ClientID %>',
            back:    '<%= lnkBackToList.ClientID %>',
            entryId: '<%= hfEntryId.ClientID %>',
    clear: '<%= btnClear.UniqueID %>'
};

// 1) Searchable Dropdown (UpdatePanel এর পর নতুন <select> এ আবার চালু হবে)
function initSelects() {
    document.querySelectorAll('select.searchable').forEach(function (el) {
        if (el.tomselect) return;
        new TomSelect(el, { create: false, allowEmptyOption: true, maxOptions: null, sortField: null });
    });
}

// 2) List <-> Form পেজ টগল
function applyPage() {
    var entry = document.getElementById('Entry');
    var list = document.getElementById('Entry-list');
    var isForm = sessionStorage.getItem('DCE_Page') === 'Form';
    entry.classList.toggle('active', isForm);
    list.classList.toggle('active', isForm);
}
function setPage(name) {
    sessionStorage.setItem('DCE_Page', name);
    applyPage();
}

// Event delegation: UpdatePanel এ HTML বদলে গেলেও বাটন কাজ করবে
document.addEventListener('click', function (e) {
    if (e.target.closest('#' + IDS.addNew)) {
        e.preventDefault();
        var hf = document.getElementById(IDS.entryId);
        if (hf && hf.value && hf.value !== '0') {
            sessionStorage.setItem('DCE_Page', 'Form');
            __doPostBack(IDS.clear, '');      // আগের Entry থাকলে ফর্ম খালি হবে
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

// প্রতিটি partial postback শেষে আবার সেট করা
Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function () {
    initSelects();
    applyPage();
});
</script>
</body>
</html>
