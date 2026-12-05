<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DailyCuttingEntry.aspx.cs" Inherits="Nexa_ERP.Production.Cutting.DailyCuttingEntry" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Daily Lay Cutting Entry</title>
    <meta charset="utf-8" />
    <!-- tailwind css link -->
    <script src="https://cdn.tailwindcss.com"></script>
    <style>
        .tbl th { background:#f3f4f6; border:1px solid #d1d5db; padding:3px 6px; font-weight:500; font-size:12px; white-space:nowrap; }
        .tbl td { border:1px solid #e5e7eb; padding:2px 6px; font-size:12px; white-space:nowrap; }
        .tbl tr:nth-child(even) td { background:#eefbfb; }
        .num { text-align:right; }
        .warn { color:#b45309; font-weight:600; }
    </style>
</head>
<body>
    <form id="form1" runat="server" class="min-h-screen p-2 mt-2" novalidate="novalidate">
        <div class="max-w-[1320px] w-full m-auto rounded-lg border">

            <div class="bg-[#0d6efd] text-white rounded-t-lg px-4 py-2">
                <p class="text-2xl mb-1">Layer Cutting Entry</p>
                <p><asp:Label ID="lblMode" runat="server" Text="New Entry"></asp:Label></p>
            </div>

            <div class="bg-[#f0f0f0] shadow-xl rounded-b-lg px-4 py-4">
                <asp:HiddenField ID="hfUserId" runat="server" />
                <asp:HiddenField ID="hfEntryId" runat="server" Value="0" />

                <div class="grid grid-cols-12 gap-x-3">

                    <!-- ================= MASTER INFO ================= -->
                    <div class="col-span-5">
                        <fieldset class="border border-gray-400 rounded w-full p-2">
                            <legend class="italic text-sm px-2 font-medium">Master Info</legend>
                            <div class="grid grid-cols-3 gap-x-2 gap-y-1 w-full">
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Cutting (Floor)</label><asp:DropDownList ID="ddlFloor" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlFloor_SelectedIndexChanged"></asp:DropDownList></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Cutting No (Auto)</label><asp:TextBox ID="txtCuttingNo" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm bg-gray-100" ReadOnly="true" ></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Line</label><asp:DropDownList ID="ddlLine" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" ></asp:DropDownList></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Buyer</label><asp:DropDownList ID="ddlBuyer" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlBuyer_SelectedIndexChanged"></asp:DropDownList></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Style (Target আছে)</label><asp:DropDownList ID="ddlStyle" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlStyle_SelectedIndexChanged"></asp:DropDownList></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">PO (Target আছে)</label><asp:DropDownList ID="ddlPO" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlPO_SelectedIndexChanged"></asp:DropDownList></div>
                                <div class="flex flex-col gap-0.5 w-full col-span-3"><label class="whitespace-nowrap text-sm">Style Description</label><asp:TextBox ID="txtStyleDesc" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm bg-gray-100" ReadOnly="true" ></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Order Qty</label><asp:TextBox ID="txtOrderQty" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm bg-gray-100" ReadOnly="true" ></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Previous Cut Qty</label><asp:TextBox ID="txtPrevCut" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm bg-gray-100" ReadOnly="true" ></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Cut Balance</label><asp:TextBox ID="txtCutBalance" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm bg-gray-100" ReadOnly="true" ></asp:TextBox></div>
                                <div class="flex gap-x-0.5 items-end">
                                    <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Marker Length</label><asp:TextBox ID="txtMarkerLength" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" TextMode="Number" step="any" AutoPostBack="true" OnTextChanged="Recalc_Changed"></asp:TextBox></div>
                                    <asp:DropDownList ID="ddlMarkerLenUnit" runat="server" CssClass="w-20 w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" AutoPostBack="true" OnSelectedIndexChanged="Recalc_Changed"></asp:DropDownList>
                                </div>
                                <div class="flex gap-x-0.5 items-end">
                                    <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Marker Width</label><asp:TextBox ID="txtMarkerWidth" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" TextMode="Number" step="any"></asp:TextBox></div>
                                    <asp:DropDownList ID="ddlMarkerWidUnit" runat="server" CssClass="w-20 w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm"></asp:DropDownList>
                                </div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Type</label><asp:DropDownList ID="ddlType" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" ></asp:DropDownList></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Allowance Length</label><asp:TextBox ID="txtAllowLength" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" TextMode="Number" step="any" AutoPostBack="true" OnTextChanged="Recalc_Changed"></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Allowance Width</label><asp:TextBox ID="txtAllowWidth" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" TextMode="Number" step="any"></asp:TextBox></div>
                                <div class="flex items-end pb-1"><asp:CheckBox ID="chkIsTube" runat="server" Text=" Is Tube" /></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Bundle Qty</label><asp:TextBox ID="txtBundleQty" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" TextMode="Number"></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Min Bundle Qty</label><asp:TextBox ID="txtMinBundleQty" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" TextMode="Number" step="any"></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">B.N.S (Bundle No Start)</label><asp:TextBox ID="txtBNS" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" TextMode="Number"></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">S.N.S (Sticker Serial Start)</label><asp:TextBox ID="txtSNS" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" TextMode="Number"></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full col-span-2">
                                    <label class="text-sm">Cutting Date / Time</label>
                                    <div class="flex gap-1">
                                        <asp:TextBox ID="txtCuttingDate" runat="server" TextMode="Date" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm"></asp:TextBox>
                                        <asp:TextBox ID="txtCuttingTime" runat="server" TextMode="Time" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Employee ID</label><asp:TextBox ID="txtEmployeeId" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" ></asp:TextBox></div>
                                <div class="flex items-end pb-1"><asp:CheckBox ID="chkContractCutting" runat="server" Text=" Contract Cutting" Checked="true" /></div>
                                <div class="flex flex-col gap-0.5 w-full col-span-2"><label class="whitespace-nowrap text-sm">Remarks (max 20)</label><asp:TextBox ID="txtRemarks" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" MaxLength="20"></asp:TextBox></div>
                            </div>
                            <div class="grid grid-cols-3 gap-x-2 gap-y-1 w-full mt-2 pt-2 border-t border-gray-300">
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Marker Qty (Total Ratio)</label><asp:TextBox ID="txtMarkerQty" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm bg-gray-100" ReadOnly="true" ></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Total Lay Qty</label><asp:TextBox ID="txtTotalLay" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm bg-gray-100" ReadOnly="true" ></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Cutting Qty</label><asp:TextBox ID="txtCuttingQty" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm bg-gray-100" ReadOnly="true" ></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Fabrics Use (Yard)</label><asp:TextBox ID="txtFabricUse" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm bg-gray-100" ReadOnly="true" ></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Cons./Pcs.</label><asp:TextBox ID="txtConsPcs" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm bg-gray-100" ReadOnly="true" ></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Cons./Dzn.</label><asp:TextBox ID="txtConsDzn" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm bg-gray-100" ReadOnly="true" ></asp:TextBox></div>
                            </div>
                            <asp:Label ID="lblWarn" runat="server" CssClass="warn block mt-1 text-sm"></asp:Label>
                        </fieldset>
                    </div>

                    <!-- ================= DETAILS INFO ================= -->
                    <div class="col-span-3">
                        <fieldset class="border border-gray-400 rounded w-full p-2">
                            <legend class="italic text-sm px-2 font-medium">Details Info (Roll)</legend>
                            <div class="grid grid-cols-2 gap-x-2 gap-y-1 w-full">
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">PO No</label><asp:TextBox ID="txtPoNo" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm bg-gray-100" ReadOnly="true" ></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Color</label><asp:DropDownList ID="ddlColor" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" ></asp:DropDownList></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Lot/Batch</label><asp:TextBox ID="txtLot" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" ></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Roll No</label><asp:TextBox ID="txtRollNo" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" ></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Shrinkage</label><asp:DropDownList ID="ddlShrink" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" ></asp:DropDownList></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">GSM</label><asp:TextBox ID="txtGSM" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" TextMode="Number" step="any"></asp:TextBox></div>
                                <div class="flex gap-x-0.5 items-end">
                                    <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Length</label><asp:TextBox ID="txtLength" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" TextMode="Number" step="any"></asp:TextBox></div>
                                    <asp:DropDownList ID="ddlLenUom" runat="server" CssClass="w-20 w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm"></asp:DropDownList>
                                </div>
                                <div class="flex gap-x-0.5 items-end">
                                    <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Weight (Kg)</label><asp:TextBox ID="txtWeight" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" TextMode="Number" step="any"></asp:TextBox></div>
                                    <asp:DropDownList ID="ddlShade" runat="server" CssClass="w-16 w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm"></asp:DropDownList>
                                </div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Lay Qty (Pcs)</label><asp:TextBox ID="txtLayQty" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" TextMode="Number"></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Order Place</label><asp:TextBox ID="txtOrderPlace" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" ></asp:TextBox></div>
                                <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Delivery</label><asp:TextBox ID="txtDelivery" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" TextMode="Date"></asp:TextBox></div>
                                <div class="flex items-end justify-end">
                                    <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="px-3 h-7 rounded text-white bg-blue-600 hover:bg-blue-700 cursor-pointer" OnClick="btnAdd_Click" />
                                </div>
                            </div>
                        </fieldset>
                    </div>

                    <!-- ================= SIZE / RATIO ================= -->
                    <div class="col-span-4">
                        <fieldset class="border border-gray-400 rounded w-full p-2">
                            <legend class="italic text-sm px-2 font-medium">Size &amp; Cutting Ratio (হাতে দিন)</legend>
                            <div class="flex gap-2 mb-2">
                                <asp:Button ID="btnRefreshRatio" runat="server" Text="Refresh Cut. Ratio" CssClass="px-3 h-7 rounded text-white bg-gray-600 hover:bg-gray-700 cursor-pointer" OnClick="btnRefreshRatio_Click" CausesValidation="false" />
                                <asp:TextBox ID="txtNewSize" runat="server" placeholder="নতুন Size" CssClass="w-24 w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm"></asp:TextBox>
                                <asp:Button ID="btnAddSize" runat="server" Text="+ Size" CssClass="px-3 h-7 rounded text-white bg-gray-600 hover:bg-gray-700 cursor-pointer" OnClick="btnAddSize_Click" CausesValidation="false" />
                            </div>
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
                                            <td><asp:LinkButton ID="lnkDelSize" runat="server" CommandName="DelSize" CommandArgument='<%# Container.ItemIndex %>' CausesValidation="false" CssClass="text-red-600">&#10005;</asp:LinkButton></td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                                </tbody>
                            </table>
                        </fieldset>
                    </div>
                </div>

                <!-- ================= ROLL GRID ================= -->
                <div class="mt-3 border border-gray-400 bg-white overflow-auto" style="max-height:330px;">
                    <asp:GridView ID="gvRolls" runat="server" AutoGenerateColumns="false" CssClass="tbl w-full" GridLines="None"
                        OnRowCommand="gvRolls_RowCommand" EmptyDataText="কোনো Roll যুক্ত নেই">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDel" runat="server" CommandName="DelRow" CommandArgument='<%# Container.DataItemIndex %>' CausesValidation="false" CssClass="text-red-600">&#10005;</asp:LinkButton>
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

                <!-- ================= REPORT SETTINGS ================= -->
                <details class="mt-2">
                    <summary class="cursor-pointer text-sm">Report Settings (Company, Parts, Sticker ...)</summary>
                    <div class="grid grid-cols-4 gap-x-3 gap-y-1 py-2">
                        <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Company</label><asp:TextBox ID="txtCompany" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" ></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Parts (comma separated)</label><asp:TextBox ID="txtParts" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" ></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Size suffix</label><asp:TextBox ID="txtSizeSuffix" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" ></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Short code (sticker)</label><asp:TextBox ID="txtShortCode" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" ></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Page wise slot (0 = off)</label><asp:TextBox ID="txtSlot" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" TextMode="Number"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Stickers per page</label><asp:TextBox ID="txtPerPage" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" TextMode="Number"></asp:TextBox></div>
                    </div>
                </details>

                <!-- ================= ACTION BAR ================= -->
                <div class="flex flex-wrap gap-2 mt-2 items-center">
                    <asp:Button ID="btnBundleChart" runat="server" Text="Bundle Chart" CssClass="px-3 h-7 rounded text-white bg-blue-600 hover:bg-blue-700 cursor-pointer" OnClick="btnBundleChart_Click" CausesValidation="false" />
                    <asp:Button ID="btnBundleCard" runat="server" Text="Bundle Card (Sticker)" CssClass="px-3 h-7 rounded text-white bg-blue-600 hover:bg-blue-700 cursor-pointer" OnClick="btnBundleCard_Click" CausesValidation="false" />
                    <span class="flex-1"></span>
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="px-3 h-7 rounded text-white bg-green-600 hover:bg-green-700 cursor-pointer" OnClick="btnSave_Click" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="px-3 h-7 rounded text-white bg-red-600 hover:bg-red-700 cursor-pointer" OnClick="btnDelete_Click" OnClientClick="return confirm('এই Entry মুছে ফেলবেন?');" CausesValidation="false" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="px-3 h-7 rounded text-white bg-gray-500 hover:bg-gray-600 cursor-pointer" OnClick="btnClear_Click" CausesValidation="false" />
                </div>

                <!-- ================= SAVED LIST ================= -->
                <fieldset class="border border-gray-400 rounded w-full p-2 mt-3">
                    <legend class="italic text-sm px-2 font-medium">Search / Saved Entries</legend>
                    <div class="grid grid-cols-7 gap-x-2 gap-y-1 mb-2">
                        <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">From</label><asp:TextBox ID="txtFromDate" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" TextMode="Date"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">To</label><asp:TextBox ID="txtToDate" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" TextMode="Date"></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Buyer</label><asp:DropDownList ID="ddlSBuyer" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" ></asp:DropDownList></div>
                        <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Floor</label><asp:DropDownList ID="ddlSFloor" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" ></asp:DropDownList></div>
                        <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">PO No</label><asp:TextBox ID="txtSPo" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" ></asp:TextBox></div>
                        <div class="flex flex-col gap-0.5 w-full "><label class="whitespace-nowrap text-sm">Style No</label><asp:TextBox ID="txtSStyle" runat="server" CssClass="w-full border rounded outline-none border-gray-300 px-2 h-7 focus:border-blue-500 shadow-sm" ></asp:TextBox></div>
                        <div class="flex items-end"><asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="px-3 h-7 rounded text-white bg-blue-600 hover:bg-blue-700 cursor-pointer" OnClick="btnSearch_Click" CausesValidation="false" /></div>
                    </div>
                    <div class="overflow-auto" style="max-height:260px;">
                        <asp:GridView ID="gvSaved" runat="server" AutoGenerateColumns="false" CssClass="tbl w-full" GridLines="None"
                            DataKeyNames="EntryId" OnRowCommand="gvSaved_RowCommand" EmptyDataText="কোনো Entry পাওয়া যায়নি">
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkEdit" runat="server" CommandName="EditEntry" CommandArgument='<%# Eval("EntryId") %>' CausesValidation="false" CssClass="text-blue-700 underline">Select</asp:LinkButton>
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
    </form>
</body>
</html>
