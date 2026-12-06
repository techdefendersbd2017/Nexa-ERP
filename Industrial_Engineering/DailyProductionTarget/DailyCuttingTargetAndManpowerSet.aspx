<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DailyCuttingTargetAndManpowerSet.aspx.cs" Inherits="Nexa_ERP.Production.Cutting.DailyCuttingTargetAndManpowerSet" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Daily Cutting Target</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <!-- tailwind css link -->
    <script src="https://cdn.tailwindcss.com"></script>
    <!-- icon link -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/7.3.1/css/all.min.css" />
    <!-- Tom Select (Searchable Dropdown) -->
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/tom-select@2.3.1/dist/css/tom-select.default.min.css" />

    <style>
        /* ---- List <-> Form টগল ---- */
        #CuttingTarget {
            display: none !important;
        }

            #CuttingTarget.active {
                display: block !important;
            }

        #CuttingTarget-list {
            display: block !important;
        }

            #CuttingTarget-list.active {
                display: none !important;
            }

        /* ---- Searchable dropdown কে অন্য input এর মতো দেখানোর জন্য ---- */
        .ts-wrapper.single .ts-control {
            padding: 4px 8px;
            border: 1px solid #d1d5db;
            border-radius: 0.25rem;
            box-shadow: 0 1px 2px 0 rgb(0 0 0 / 0.05);
            background-image: none;
            min-height: 34px;
        }

        .ts-wrapper.focus .ts-control {
            border-color: #255C8C;
            box-shadow: 0 1px 2px 0 rgb(0 0 0 / 0.05);
        }

        .ts-dropdown {
            border-radius: 0.25rem;
            z-index: 50;
        }

            .ts-dropdown .active {
                background-color: #255C8C;
                color: #fff;
            }

        .tgt-row { user-select: none; }

        /* readonly ফিল্ড */
        input[readonly] {
            background-color: #f3f4f6;
            cursor: not-allowed;
        }

        /* ---- GridView2 (Tailwind table এর মতো দেখানোর জন্য) ---- */
        .grid-tbl { width: 100%; font-size: 0.875rem; background: #fff; border-collapse: collapse; white-space: nowrap; }
            .grid-tbl th { background: #255C8C; color: #fff; padding: 6px 8px; text-align: left; font-weight: 600; }
            .grid-tbl td { padding: 4px 8px; border-bottom: 1px solid #e5e7eb; }
            .grid-tbl tr:hover td { background: #f9fafb; }
            .grid-tbl td.center, .grid-tbl th.center { text-align: center; }
    </style>
</head>
<body>
    <form id="form1" runat="server" class="min-h-screen p-2 mt-2">

        <%-- ========================= cutting target list (Search / Saved Entries) open ============================ --%>
        <div class="max-w-[1320px] w-full m-auto rounded-lg border" id="CuttingTarget-list">

            <div class="bg-[#255C8C] flex justify-between items-center rounded-t-lg px-4 py-2">
                <div class="text-white">
                    <p class="text-xl mb-1 font-medium">Daily Cutting Target - Search / Saved Entries</p>
                </div>
                <!-- Green Add New Button -->
                <asp:LinkButton ID="lnkAddNew" runat="server" CssClass="flex gap-1.5 items-center bg-[#16A34A] hover:bg-[#15803D] text-white transition-all duration-200 px-3 py-2 rounded cursor-pointer shadow-md font-medium text-sm no-underline justify-center ">
                    <i class="fa-solid fa-plus text-xs"></i>
                    <span>Add New</span>
                </asp:LinkButton>
            </div>

            <div class="bg-[#ffffff] shadow-xl rounded-b-lg p-4">

                <%-- ========== Search ============ --%>
                <div class="bg-[#FBFCFE] w-full">
                    <fieldset class="grid grid-cols-12 gap-x-3 gap-y-2 border border-gray-400 rounded p-2">
                        <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Search</legend>

                        <div class="col-span-12 flex flex-col">
                            <div class="grid grid-cols-4 gap-x-3 gap-y-2 w-full">

                                <div class="flex flex-col gap-0.5 w-full">
                                    <label class="text-sm font-medium">From</label>
                                    <asp:TextBox ID="txtFromDate" runat="server" TextMode="Date" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out"></asp:TextBox>
                                </div>
                                <div class="flex flex-col gap-0.5 w-full">
                                    <label class="text-sm font-medium">To</label>
                                    <asp:TextBox ID="txtToDate" runat="server" TextMode="Date" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out"></asp:TextBox>
                                </div>
                                <div class="flex flex-col gap-0.5 w-full">
                                    <label class="text-sm font-medium">Floor</label>
                                    <asp:DropDownList ID="ddlSearchFloor" runat="server" CssClass="searchable w-full">
                                        <asp:ListItem Value="" Selected="True">--Select Floor--</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <!-- Search Button -->
                                <div class="flex items-end">
                                    <asp:LinkButton ID="btnSearch" runat="server" OnClick="btnSearch_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#4F46E5] text-white px-4 py-1.5 shadow-sm hover:bg-[#4338CA] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                                        <i class="fa-solid fa-magnifying-glass text-xs"></i>
                                        <span>Search</span>
                                    </asp:LinkButton>
                                </div>
                            </div>
                        </div>
                    </fieldset>
                </div>

                <%-- ========== Saved Entries ============ --%>
                <fieldset class="border border-gray-400 rounded p-2 mt-6">
                    <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Saved Entries</legend>
                    <div class="">
                        <div class="border border-gray-400 bg-gray-300 rounded w-full h-full overflow-y-auto overflow-x-auto pt-6">

                            <asp:ListView ID="ListView1" runat="server">
                                <LayoutTemplate>
                                    <table class="w-full text-sm bg-white">
                                        <thead class="bg-[#255C8C] text-white">
                                            <tr>
                                                <th class="px-2 py-1.5 text-left">#</th>
                                                <th class="px-2 py-1.5 text-left">Date</th>
                                                <th class="px-2 py-1.5 text-left">Floor</th>
                                                <th class="px-2 py-1.5 text-left">Table</th>
                                                <th class="px-2 py-1.5 text-right">Tgt Hour</th>
                                                <th class="px-2 py-1.5 text-right">Tgt Effi %</th>
                                                <th class="px-2 py-1.5 text-right">Cutting Man</th>
                                                <th class="px-2 py-1.5 text-right">Assistant</th>
                                                <th class="px-2 py-1.5 text-right">Total Day Target</th>
                                                <th class="px-2 py-1.5 text-center">Active</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <asp:PlaceHolder ID="itemPlaceholder" runat="server" />
                                        </tbody>
                                    </table>
                                </LayoutTemplate>

                                <ItemTemplate>
                                    <%-- ডবল ক্লিক করলে এই রো Edit mode এ ফর্মে খুলবে --%>
                                    <tr class="tgt-row border-b border-gray-200 hover:bg-blue-50 cursor-pointer" data-id='<%# Eval("TargetId") %>' title="Double click to edit">
                                        <td class="px-2 py-1"><%# Container.DataItemIndex + 1 %></td>
                                        <td class="px-2 py-1"><%# Eval("TargetDate", "{0:dd-MMM-yyyy}") %></td>
                                        <td class="px-2 py-1"><%# Eval("FloorName") %></td>
                                        <td class="px-2 py-1"><%# Eval("TableName") %></td>
                                        <td class="px-2 py-1 text-right"><%# Eval("TargetHour") %></td>
                                        <td class="px-2 py-1 text-right"><%# Eval("TargetEfficiency") %></td>
                                        <td class="px-2 py-1 text-right"><%# Eval("CuttingMan") %></td>
                                        <td class="px-2 py-1 text-right"><%# Eval("CuttingAssistant") %></td>
                                        <td class="px-2 py-1 text-right"><%# Eval("TotalDayTarget") %></td>
                                        <td class="px-2 py-1 text-center">
                                            <%# Convert.ToBoolean(Eval("IsActive")) ? "<i class='fa-solid fa-circle-check text-green-600'></i>" : "<i class='fa-solid fa-circle-xmark text-red-500'></i>" %>
                                        </td>
                                    </tr>
                                </ItemTemplate>

                                <EmptyDataTemplate>
                                    <div class="bg-white text-center text-gray-500 py-4 text-sm">No saved entry found.</div>
                                </EmptyDataTemplate>
                            </asp:ListView>

                        </div>
                    </div>
                </fieldset>
            </div>
        </div>
        <%-- ========================= cutting target list close ============================ --%>


        <%-- ========================= cutting target entry form ============================ --%>
        <div class="max-w-[1320px] w-full m-auto rounded-lg border" id="CuttingTarget">

            <div class="bg-[#255C8C] flex justify-between items-center rounded-t-lg px-4 py-2">
                <div class="text-white">
                    <p class="text-xl mb-1 font-medium">Daily Cutting Target &amp; Manpower</p>
                </div>
                <asp:LinkButton ID="lnkBackToList" runat="server" CssClass="flex gap-2 items-center bg-[#f0f0f0] hover:bg-[#cbd5e1] text-gray-700 transition-all duration-200 px-3 py-2 rounded cursor-pointer no-underline font-medium text-sm">
                    <i class="fa-solid fa-arrow-left text-gray-500"></i>
                    <span>Back To List</span>
                </asp:LinkButton>
            </div>

            <div class="bg-[#ffffff] shadow-xl rounded-b-lg p-4">
                <asp:HiddenField ID="hfUserId" runat="server" />
                <%-- Edit mode এ থাকলে এখানে TargetId থাকবে (খালি মানে নতুন) --%>
                <asp:HiddenField ID="hfTargetId" runat="server" />
                <%-- ডবল ক্লিক করা রো এর Id --%>
                <asp:HiddenField ID="hfEditId" runat="server" />
                <asp:LinkButton ID="btnLoadEdit" runat="server" OnClick="btnLoadEdit_Click" CausesValidation="false" Style="display: none"></asp:LinkButton>

                <%-- ========== Master Information ============ --%>
                <div class="bg-[#FBFCFE] w-full">
                    <fieldset class="grid grid-cols-12 gap-x-3 gap-y-2 border border-gray-400 rounded p-2">
                        <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Master Information</legend>

                        <div class="col-span-12 flex flex-col">
                            <div class="grid grid-cols-4 gap-x-3 gap-y-2 w-full">

                                <div class="flex flex-col gap-0.5 w-full">
                                    <label class="text-sm font-medium">Date</label>
                                    <div class="flex gap-2">
                                        <asp:TextBox ID="txtDate" runat="server" TextMode="Date" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out" />
                                        <asp:Button ID="btnCopy" runat="server" Text="Copy" OnClick="btnCopy_Click" CausesValidation="false" CssClass="rounded bg-[#f0f0f0] hover:bg-[#cbd5e1] text-gray-700 px-3 py-1 shadow-sm cursor-pointer text-sm font-medium border border-gray-300" />
                                    </div>
                                </div>

                                <div class="flex flex-col gap-0.5 w-full">
                                    <label class="text-sm font-medium">Floor</label>
                                    <asp:DropDownList ID="ddlFloor" runat="server" CssClass="searchable w-full"
                                        AutoPostBack="true" OnSelectedIndexChanged="ddlFloor_SelectedIndexChanged"></asp:DropDownList>
                                </div>

                                <div class="flex flex-col gap-0.5 w-full">
                                    <label class="text-sm font-medium">Table</label>
                                    <asp:DropDownList ID="ddlTable" runat="server" CssClass="searchable w-full"
                                        AutoPostBack="true" OnSelectedIndexChanged="ddlTable_SelectedIndexChanged"></asp:DropDownList>
                                </div>

                                <div class="flex flex-col gap-0.5 w-full">
                                    <label class="text-sm font-medium">Remarks</label>
                                    <asp:TextBox ID="txtRemarks" runat="server" placeholder="e.g Remarks" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out" />
                                </div>

                            </div>
                        </div>
                    </fieldset>
                </div>

                <%-- ========== Target & Manpower ============ --%>
                <fieldset class="border border-gray-400 rounded p-2 mt-6">
                    <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Target &amp; Manpower</legend>

                    <div class="grid grid-cols-5 gap-x-3 gap-y-2">
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Tgt Hour</label>
                            <asp:TextBox ID="txtTargetHour" runat="server" placeholder="0" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out"
                                AutoPostBack="true" OnTextChanged="txtTargetHour_TextChanged" />
                        </div>
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Calc. Hour</label>
                            <asp:TextBox ID="txtCalculativeHour" runat="server" ReadOnly="true" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" />
                        </div>
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Tgt Effi %</label>
                            <asp:TextBox ID="txtTargetEfficiency" runat="server" ReadOnly="true" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" />
                        </div>
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Cutting Man</label>
                            <asp:TextBox ID="txtCuttingMan" runat="server" placeholder="0" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out" />
                        </div>
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Cutting Assistant</label>
                            <asp:TextBox ID="txtCuttingAssistant" runat="server" placeholder="0" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out" />
                        </div>
                    </div>
                </fieldset>

                <%-- ========== Balance Information ============ --%>
                <fieldset class="border border-gray-400 rounded p-2 mt-6">
                    <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Balance Information</legend>

                    <div class="grid grid-cols-6 gap-x-3 gap-y-2">
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Order Qty</label>
                            <asp:TextBox ID="txtOrderQty" runat="server" Text="0" ReadOnly="true" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" />
                        </div>
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Plan Cut Qty</label>
                            <asp:TextBox ID="txtPlanCutQty" runat="server" Text="0" ReadOnly="true" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" />
                        </div>
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Cut Qty</label>
                            <asp:TextBox ID="txtCutQty" runat="server" Text="0" ReadOnly="true" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" />
                        </div>
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Cut Balance</label>
                            <asp:TextBox ID="txtCutBalance" runat="server" Text="0" ReadOnly="true" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm font-semibold text-green-700" />
                        </div>
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Upper Limit</label>
                            <asp:TextBox ID="txtUpperLimit" runat="server" Text="0" ReadOnly="true" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm font-semibold text-amber-700" />
                        </div>
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Cut. SMV</label>
                            <asp:TextBox ID="txtCutSMV" runat="server" Text="0.00" ReadOnly="true" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" />
                        </div>
                    </div>
                </fieldset>

                <%-- ========== Order & Table Entry ============ --%>
                <fieldset class="border border-gray-400 rounded p-2 mt-6">
                    <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Order &amp; Table Entry</legend>

                    <div class="grid grid-cols-4 gap-x-3 gap-y-2">

                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Buyer</label>
                            <asp:DropDownList ID="ddlBuyer" runat="server" CssClass="searchable w-full"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlBuyer_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Style No</label>
                            <asp:DropDownList ID="ddlStyleNo" runat="server" CssClass="searchable w-full"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlStyleNo_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">PO No</label>
                            <asp:DropDownList ID="ddlPoNo" runat="server" CssClass="searchable w-full"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlPoNo_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Color</label>
                            <asp:DropDownList ID="ddlColor" runat="server" CssClass="searchable w-full"
                                AutoPostBack="true" OnSelectedIndexChanged="ddlColor_SelectedIndexChanged"></asp:DropDownList>
                        </div>

                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Day Target</label>
                            <asp:TextBox ID="txtDayTarget" runat="server" Text="0" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out" />
                        </div>
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Marker Pcs <span class="text-red-600">*</span></label>
                            <asp:TextBox ID="txtMarkerPcs" runat="server" Text="0" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out" />
                        </div>
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Lay Qty <span class="text-red-600">*</span></label>
                            <asp:TextBox ID="txtLayQty" runat="server" Text="0" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out" />
                        </div>
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Req. Min <span class="text-red-600">*</span></label>
                            <asp:TextBox ID="txtReqMin" runat="server" Text="0" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out" />
                        </div>

                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Hour</label>
                            <asp:TextBox ID="txtHour" runat="server" Text="0" ReadOnly="true" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 shadow-sm" />
                        </div>
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Plan Start Time</label>
                            <asp:TextBox ID="txtPlanStartTime" runat="server" TextMode="Time" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out" />
                        </div>
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Plan End Time</label>
                            <asp:TextBox ID="txtPlanEndTime" runat="server" TextMode="Time" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out" />
                        </div>
                        <div class="flex flex-col gap-0.5 w-full">
                            <label class="text-sm font-medium">Remarks</label>
                            <asp:TextBox ID="txtRemark" runat="server" placeholder="e.g Remarks" CssClass="w-full border rounded outline-none border-gray-300 px-2 py-1 focus:border-[#255C8C] shadow-sm transition duration-200 ease-in-out" />
                        </div>

                        <div class="flex gap-3 items-end col-span-4">
                            <!-- Add Button : চাপলে নিচের গ্রিডে নামবে -->
                            <asp:LinkButton ID="btnAdd" runat="server" OnClick="btnAdd_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#16A34A] text-white px-4 py-1.5 shadow-sm hover:bg-[#15803D] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                                <i class="fa-solid fa-plus text-xs"></i>
                                <span>Add</span>
                            </asp:LinkButton>

                            <!-- Clear Row Button -->
                            <asp:LinkButton ID="btnClearRow" runat="server" OnClick="btnClearRow_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#DC2626] text-white px-4 py-1.5 shadow-sm hover:bg-[#B91C1C] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                                <i class="fa-solid fa-rotate-right text-xs"></i>
                                <span>Clear</span>
                            </asp:LinkButton>
                        </div>
                    </div>
                </fieldset>

                <%-- ========== Cutting Target & Manpower List ============ --%>
                <fieldset class="border border-gray-400 rounded p-2 mt-6">
                    <legend class="text-sm font-medium px-2 text-[#255C8C] italic">Cutting Target &amp; Manpower List</legend>

                    <div class="">
                        <div class="border border-gray-400 bg-gray-300 rounded w-full h-full overflow-y-auto overflow-x-auto pt-6">

                            <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="false" CssClass="grid-tbl"
                                GridLines="None" ShowHeaderWhenEmpty="true" EmptyDataText="No data added yet."
                                OnRowCommand="GridView2_RowCommand">
                                <Columns>
                                    <asp:TemplateField HeaderText="SL"><ItemTemplate><%# Container.DataItemIndex + 1 %></ItemTemplate></asp:TemplateField>
                                    <asp:BoundField DataField="Buyer" HeaderText="Buyer" />
                                    <asp:BoundField DataField="StyleNo" HeaderText="Style No" />
                                    <asp:BoundField DataField="PoNo" HeaderText="PO No" />
                                    <asp:BoundField DataField="Color" HeaderText="Color" />
                                    <asp:BoundField DataField="SMV" HeaderText="SMV" />
                                    <asp:BoundField DataField="OrderQty" HeaderText="Order Qty" />
                                    <asp:BoundField DataField="CutQty" HeaderText="Cut Qty" />
                                    <asp:BoundField DataField="CutBalance" HeaderText="Cut Balance" />
                                    <asp:BoundField DataField="DayTarget" HeaderText="Day Target" />
                                    <asp:BoundField DataField="MarkerPcs" HeaderText="Marker Pcs" />
                                    <asp:BoundField DataField="LayQty" HeaderText="Lay Qty" />
                                    <asp:BoundField DataField="ReqMin" HeaderText="Req. Min" />
                                    <asp:BoundField DataField="Hour" HeaderText="Hour" />
                                    <asp:BoundField DataField="StartTime" HeaderText="Start Time" />
                                    <asp:BoundField DataField="EndTime" HeaderText="End Time" />
                                    <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
                                    <asp:TemplateField HeaderText="Action" HeaderStyle-CssClass="center" ItemStyle-CssClass="center">
                                        <ItemTemplate>
                                            <asp:LinkButton runat="server" CommandName="EditRow" CommandArgument='<%# Container.DataItemIndex %>' CausesValidation="false" ToolTip="Edit" CssClass="text-[#255C8C] hover:text-[#1d4970] no-underline"><i class="fa-solid fa-pen-to-square"></i></asp:LinkButton>
                                            <asp:LinkButton runat="server" CommandName="DeleteRow" CommandArgument='<%# Container.DataItemIndex %>' CausesValidation="false" ToolTip="Delete" CssClass="ml-3 text-red-600 hover:text-red-800 no-underline" OnClientClick="return confirm('Delete this row?');"><i class="fa-solid fa-trash"></i></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>

                        </div>

                        <div class="flex justify-end mt-2">
                            <span class="bg-blue-50 text-[#255C8C] font-semibold text-sm px-4 py-1.5 rounded-full border border-blue-200">Total Day Target:
                                <asp:Label ID="lblTotalDayTarget" runat="server" Text="0"></asp:Label></span>
                        </div>
                    </div>
                </fieldset>

                <!-- below btn -->
                <div class="space-x-4 flex justify-between items-center mt-6">

                    <div class="flex gap-4 items-center">
                        <!-- Create New (Clear) Button -->
                        <asp:LinkButton ID="btnClear" runat="server" OnClick="btnClear_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#16A34A] text-white px-4 py-1.5 shadow-sm hover:bg-[#15803D] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                            <i class="fa-solid fa-plus"></i>
                            <span>Create New</span>
                        </asp:LinkButton>

                        <!-- Refresh Button -->
                        <asp:LinkButton ID="btnRefresh" runat="server" OnClick="btnRefresh_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#f0f0f0] text-gray-700 px-4 py-1.5 shadow-sm hover:bg-[#cbd5e1] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center border border-gray-300">
                            <i class="fa-solid fa-arrows-rotate"></i>
                            <span>Refresh</span>
                        </asp:LinkButton>

                        <!-- Cutting Target Sheet (Print) Button -->
                        <asp:LinkButton ID="btnCutingTargetSheet" runat="server" OnClick="btnCutingTargetSheet_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#255C8C] text-white px-4 py-1.5 shadow-sm hover:bg-[#1d4970] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                            <i class="fa-solid fa-print"></i>
                            <span>Cutting Target Sheet</span>
                        </asp:LinkButton>

                        <!-- Is Active -->
                        <asp:CheckBox ID="chkIsActive" runat="server" Checked="true" Text=" Is Active?" CssClass="inline-flex items-center gap-1 text-sm font-medium" />
                    </div>

                    <div class="flex gap-4 items-center">
                        <!-- Show Button -->
                        <asp:LinkButton ID="btnShow" runat="server" OnClick="btnShow_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#4F46E5] text-white px-4 py-1.5 shadow-sm hover:bg-[#4338CA] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                            <i class="fa-solid fa-eye"></i>
                            <span>Show</span>
                        </asp:LinkButton>

                        <!-- Save Button -->
                        <asp:LinkButton ID="btnSave" runat="server" OnClick="btnSave_Click" CausesValidation="false" CssClass="flex items-center gap-1.5 rounded bg-[#2EB85C] text-white px-4 py-1.5 shadow-sm hover:bg-[#1E7E34] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                            <i class="fa-solid fa-save"></i>
                            <span>Save</span>
                        </asp:LinkButton>

                        <!-- Delete Button -->
                        <asp:LinkButton ID="btnDelete" runat="server" OnClick="btnDelete_Click" CausesValidation="false" OnClientClick="return confirm('Delete this entry? This cannot be undone.');" CssClass="flex items-center gap-1.5 rounded bg-[#DC2626] text-white px-4 py-1.5 shadow-sm hover:bg-[#B91C1C] cursor-pointer transition duration-200 ease-in-out font-medium text-sm no-underline justify-center">
                            <i class="fa-solid fa-trash"></i>
                            <span>Delete</span>
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
        </div>
    </form>

    <!-- Tom Select (Searchable Dropdown) -->
    <script src="https://cdn.jsdelivr.net/npm/tom-select@2.3.1/dist/js/tom-select.complete.min.js"></script>

    <script>
        // =========================================================
        //  1) Searchable Dropdown — class="searchable" থাকা সব <select>
        // =========================================================
        document.querySelectorAll('select.searchable').forEach(function (el) {
            new TomSelect(el, {
                create: false,
                allowEmptyOption: true,
                maxOptions: null,
                sortField: null
            });
        });

        // =========================================================
        //  2) List <-> Form পেজ টগল
        // =========================================================
        const targetPage = document.getElementById('CuttingTarget');
        const targetListPage = document.getElementById('CuttingTarget-list');
        const addNewBtn = document.getElementById('lnkAddNew');
        const backToListBtn = document.getElementById('lnkBackToList');

        addNewBtn.addEventListener('click', function (e) {
            e.preventDefault();
            targetPage.classList.add('active');
            targetListPage.classList.add('active');
            sessionStorage.setItem('CT_Page', 'Form');
        });

        backToListBtn.addEventListener('click', function (e) {
            e.preventDefault();
            targetPage.classList.remove('active');
            targetListPage.classList.remove('active');
            sessionStorage.setItem('CT_Page', 'List');
        });

        // =========================================================
        //  3) List এর রো তে ডবল ক্লিক => Edit mode
        // =========================================================
        var hfEditId = document.getElementById('<%= hfEditId.ClientID %>');
        var hfTargetId = document.getElementById('<%= hfTargetId.ClientID %>');

        document.querySelectorAll('tr.tgt-row').forEach(function (tr) {
            tr.addEventListener('dblclick', function () {
                hfEditId.value = tr.getAttribute('data-id');
                sessionStorage.setItem('CT_Page', 'Form');
                __doPostBack('<%= btnLoadEdit.UniqueID %>', '');
            });
        });

        // Edit করার পর "Add New" চাপলে ফর্ম খালি করে নতুন মুডে যাবে
        addNewBtn.addEventListener('click', function () {
            if (hfTargetId.value) {
                sessionStorage.setItem('CT_Page', 'Form');
                __doPostBack('<%= btnClear.UniqueID %>', '');
            }
        });

// পেজ লোড/পোস্টব্যাকের পর শেষ অবস্থা ফিরিয়ে আনা
if (sessionStorage.getItem('CT_Page') === 'Form') {
    targetPage.classList.add('active');
    targetListPage.classList.add('active');
} else {
    targetPage.classList.remove('active');
    targetListPage.classList.remove('active');
}
</script>
</body>
</html>
