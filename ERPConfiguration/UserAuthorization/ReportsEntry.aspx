<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReportsEntry.aspx.cs" Inherits="Nexa_ERP.ERPConfiguration.UserAuthorization.ReportsEntry" MaintainScrollPositionOnPostback="true" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Report Configuration - NexaERP</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <script src="https://cdn.tailwindcss.com"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap" rel="stylesheet" />

    <style>
        * { font-family: 'Inter', 'Segoe UI', Roboto, Arial, sans-serif; }

        .lbl { display:block; font-weight:600; font-size:.85rem; color:#374151; margin-bottom:.375rem; }
        .fld { width:100%; background:#fff; border:1px solid #d7dce3; border-radius:.5rem; padding:.5rem .75rem;
               font-size:.92rem; outline:none; box-shadow:0 1px 2px rgba(0,0,0,.04); transition:all .15s; }
        .fld:focus { border-color:#0d6efd; box-shadow:0 0 0 3px #dbeafe; }
        .fld[readonly] { background:#f3f4f6; color:#6b7280; cursor:not-allowed; }
        select.fld { appearance:none; padding-right:2.5rem; background-repeat:no-repeat; background-position:right 12px center; background-size:12px 12px;
            background-image:url("data:image/svg+xml;charset=US-ASCII,%3Csvg xmlns='http://www.w3.org/2000/svg' width='292.4' height='292.4'%3E%3Cpath fill='%236b7280' d='M287 69.4a17.6 17.6 0 0 0-13-5.4H18.4c-5 0-9.3 1.8-12.9 5.4A17.6 17.6 0 0 0 0 82.2c0 5 1.8 9.3 5.4 12.9l128 127.9c3.6 3.6 7.8 5.4 12.8 5.4s9.2-1.8 12.8-5.4L287 95c3.5-3.5 5.4-7.8 5.4-12.8 0-5-1.9-9.2-5.5-12.8z'/%3E%3C/svg%3E"); }

        .btn { font-weight:600; font-size:.9rem; padding:.625rem 1.25rem; border-radius:.5rem; color:#fff; border:none; cursor:pointer; transition:all .15s; }
        .btn:active { transform:scale(.95); }
        .btn-gray  { background:linear-gradient(to right,#6c757d,#5c636a); }
        .btn-green { background:linear-gradient(to right,#198754,#157347); }
        .btn-red   { background:linear-gradient(to right,#dc3545,#bb2d3b); }
        .btn-blue  { background:linear-gradient(to right,#0d6efd,#0b5ed7); }

        /* GridView */
        .grid-wrapper th { position:sticky; top:0; background:linear-gradient(135deg,#198754,#146c43) !important; color:#fff !important; z-index:10;
            font-weight:600; font-size:.8rem; text-transform:uppercase; letter-spacing:.4px; padding:11px 12px; border:none; text-align:left; }
        .grid-wrapper td { padding:9px 12px; vertical-align:middle; color:#374151; border-bottom:1px solid #e6e9ef; }
        .grid-wrapper tr:hover { background:#f0f7f4; }
        .grid-wrapper.blue th { background:linear-gradient(135deg,#0d6efd,#0b5ed7) !important; }
        .grid-wrapper.blue tr:hover { background:#eff6ff; }
        .badge-default { background:#dcfce7; color:#15803d; padding:2px 10px; border-radius:999px; font-size:.75rem; font-weight:600; }
        .badge-no { color:#9ca3af; font-size:.75rem; }
    </style>
</head>
<body class="bg-[#f2f4f8] text-[#1f2937] m-0 p-0 antialiased">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <div class="container-fluid min-h-screen p-4 lg:p-6">

            <!-- Page Heading -->
            <div class="flex items-center gap-3 mb-5">
                <div class="w-10 h-10 rounded-lg bg-blue-50 flex items-center justify-center shadow-sm">
                    <i class="fa-solid fa-chart-column text-lg text-[#0d6efd]"></i>
                </div>
                <div>
                    <h3 class="m-0 font-bold text-[#111827] text-xl tracking-tight">Report Configuration</h3>
                    <small class="block text-[#6b7280] font-normal text-xs mt-0.5">ERP Configuration &rsaquo; Core Setting &rsaquo; Reports Entry</small>
                </div>
            </div>

            <asp:UpdatePanel ID="UPReportEntry" runat="server">
                <ContentTemplate>
                    <asp:HiddenField ID="hfReportID" runat="server" Value="0" />

                    <div class="grid grid-cols-1 lg:grid-cols-12 gap-5 items-start">

                        <!-- ================= LEFT : FORMS ================= -->
                        <div class="col-span-1 lg:col-span-7 flex flex-col gap-5">

                            <!-- Card 1 : Report Information -->
                            <div class="bg-white border border-[#e6e9ef] rounded-xl overflow-hidden shadow-sm">
                                <div class="bg-gradient-to-r from-[#0d6efd] to-[#0b5ed7] text-white px-5 py-4 flex items-center justify-between">
                                    <div class="flex items-center gap-2.5">
                                        <i class="fa-solid fa-file-lines text-base"></i>
                                        <h4 class="mb-0 text-[1rem] font-semibold tracking-wide">1. Report Information</h4>
                                    </div>
                                    <asp:Label ID="Label1" runat="server" CssClass="text-xs bg-white/20 px-2 py-1 rounded" Text="Label"></asp:Label>
                                </div>

                                <div class="p-5">
                                    <div class="grid grid-cols-1 md:grid-cols-2 gap-x-4 gap-y-4">

                                        <div>
                                            <label class="lbl">Report ID</label>
                                            <asp:TextBox ID="txtReportID" runat="server" Text="0" ReadOnly="True" CssClass="fld" />
                                        </div>

                                        <div>
                                            <label class="lbl">Sorting No</label>
                                            <asp:TextBox ID="txtSortingNo" runat="server" CssClass="fld" />
                                        </div>

                                        <div>
                                            <label class="lbl">Module Name</label>
                                            <asp:DropDownList ID="ddlmodule" AutoPostBack="true" runat="server"
                                                OnSelectedIndexChanged="ddlmodule_SelectedIndexChanged" CssClass="fld" />
                                        </div>

                                        <div>
                                            <label class="lbl">Menu Name</label>
                                            <asp:DropDownList ID="ddlMenu" AutoPostBack="true" runat="server"
                                                OnSelectedIndexChanged="ddlMenu_SelectedIndexChanged" CssClass="fld" />
                                        </div>

                                        <div class="md:col-span-2">
                                            <label class="lbl">Form Name</label>
                                            <asp:DropDownList ID="ddlForm" AutoPostBack="true" runat="server"
                                                OnSelectedIndexChanged="ddlForm_SelectedIndexChanged" CssClass="fld" />
                                        </div>

                                        <div class="md:col-span-2">
                                            <label class="lbl">Report Name</label>
                                            <asp:TextBox ID="txtReportName" runat="server" CssClass="fld" placeholder="e.g. Daily Sales Report" />
                                        </div>

                                        <div class="md:col-span-2">
                                            <label class="lbl">Description</label>
                                            <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="2" CssClass="fld" />
                                        </div>

                                        <div class="md:col-span-2 flex items-center gap-2 pt-1">
                                            <asp:CheckBox ID="chkIsActive" runat="server" Checked="true" CssClass="accent-[#198754] cursor-pointer" />
                                            <asp:Label runat="server" AssociatedControlID="chkIsActive" Text="Is Active?" CssClass="font-semibold text-[0.85rem] text-[#374151] cursor-pointer select-none" />
                                        </div>
                                    </div>

                                    <div class="border-t border-[#e6e9ef] mt-5 pt-4 flex justify-end gap-3">
                                        <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click" CssClass="btn btn-gray" />
                                        <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" CssClass="btn btn-red"
                                            OnClientClick="return confirm('Delete this report and ALL its designs?');" />
                                        <asp:Button ID="btnSave" runat="server" Text="Save Report" OnClick="btnSave_Click" CssClass="btn btn-green" />
                                    </div>
                                </div>
                            </div>

                            <!-- Card 2 : Report Design -->
                            <div class="bg-white border border-[#e6e9ef] rounded-xl overflow-hidden shadow-sm">
                                <div class="bg-gradient-to-r from-[#7c3aed] to-[#6d28d9] text-white px-5 py-4 flex items-center justify-between">
                                    <div class="flex items-center gap-2.5">
                                        <i class="fa-solid fa-palette text-base"></i>
                                        <h4 class="mb-0 text-[1rem] font-semibold tracking-wide">2. Report Design</h4>
                                    </div>
                                    <asp:Label ID="lblSelectedReport" runat="server" CssClass="text-xs bg-white/20 px-2 py-1 rounded" Text="No report selected"></asp:Label>
                                </div>

                                <div class="p-5">
                                    <asp:Panel ID="pnlNoReport" runat="server" CssClass="mb-4 text-sm bg-amber-50 border border-amber-200 text-amber-800 rounded-lg px-4 py-3">
                                        <i class="fa-solid fa-circle-info mr-1"></i>
                                        Design যোগ করতে আগে ডান পাশের <b>Report List</b> থেকে একটি Report <b>Select</b> করুন (অথবা নতুন Report Save করুন)।
                                    </asp:Panel>

                                    <div class="grid grid-cols-1 md:grid-cols-2 gap-x-4 gap-y-4">
                                        <div>
                                            <label class="lbl">Design ID</label>
                                            <asp:TextBox ID="txtDesignID" runat="server" Text="0" ReadOnly="True" CssClass="fld" />
                                        </div>

                                        <div>
                                            <label class="lbl">Design Name</label>
                                            <asp:TextBox ID="txtDesignName" runat="server" CssClass="fld" placeholder="e.g. Summary View / Detailed View" />
                                        </div>

                                        <div class="md:col-span-2">
                                            <label class="lbl">Original Report File / URL</label>
                                            <asp:TextBox ID="txtDesignUrl" runat="server" CssClass="fld" MaxLength="500" placeholder="~/Reports/Sales/DailySales_Original.aspx" />
                                        </div>

                                        <div class="md:col-span-2">
                                            <label class="lbl">Compliance Report File / URL</label>
                                            <asp:TextBox ID="txtComplianceUrl" runat="server" CssClass="fld" MaxLength="500" placeholder="~/Reports/Sales/DailySales_Compliance.aspx" />
                                        </div>

                                        <div class="md:col-span-2 flex flex-wrap items-center gap-6 pt-1">
                                            <div class="flex items-center gap-2">
                                                <asp:CheckBox ID="chkIsDefault" runat="server" CssClass="accent-[#7c3aed] cursor-pointer" />
                                                <asp:Label runat="server" AssociatedControlID="chkIsDefault" Text="Set as Default Design" CssClass="font-semibold text-[0.85rem] text-[#374151] cursor-pointer select-none" />
                                            </div>
                                            <div class="flex items-center gap-2">
                                                <asp:CheckBox ID="chkDesignActive" runat="server" Checked="true" CssClass="accent-[#198754] cursor-pointer" />
                                                <asp:Label runat="server" AssociatedControlID="chkDesignActive" Text="Is Active?" CssClass="font-semibold text-[0.85rem] text-[#374151] cursor-pointer select-none" />
                                            </div>
                                        </div>
                                    </div>

                                    <div class="border-t border-[#e6e9ef] mt-5 pt-4 flex justify-end gap-3">
                                        <asp:Button ID="btnClearDesign" runat="server" Text="Clear" OnClick="btnClearDesign_Click" CssClass="btn btn-gray" />
                                        <asp:Button ID="btnDeleteDesign" runat="server" Text="Delete" OnClick="btnDeleteDesign_Click" CssClass="btn btn-red"
                                            OnClientClick="return confirm('Delete this design?');" />
                                        <asp:Button ID="btnSaveDesign" runat="server" Text="Save Design" OnClick="btnSaveDesign_Click" CssClass="btn btn-blue" />
                                    </div>
                                </div>
                            </div>
                        </div>

                        <!-- ================= RIGHT : GRIDS ================= -->
                        <div class="col-span-1 lg:col-span-5 flex flex-col gap-5">

                            <!-- Report List -->
                            <div class="bg-white border border-[#e6e9ef] rounded-xl overflow-hidden shadow-sm">
                                <div class="bg-gradient-to-r from-[#198754] to-[#157347] text-white px-5 py-4 flex items-center gap-2.5">
                                    <i class="fa-solid fa-list-check text-base"></i>
                                    <h4 class="mb-0 text-[1rem] font-semibold tracking-wide">Report List</h4>
                                </div>
                                <div class="grid-wrapper overflow-auto max-h-[340px] min-h-[150px]">
                                    <asp:GridView ID="gvReport" runat="server" CssClass="w-full border-collapse text-[0.88rem]"
                                        AutoGenerateColumns="False" DataKeyNames="Report_ID" Width="100%"
                                        OnSelectedIndexChanged="gvReport_SelectedIndexChanged"
                                        OnRowDeleting="gvReport_RowDeleting">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Action">
                                                <ItemStyle Width="90px" Wrap="false" />
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkSelect" runat="server" CommandName="Select" Text="Select"
                                                        CssClass="text-blue-600 font-medium hover:underline mr-3" />
                                                    <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" CssClass="text-red-600 hover:text-red-800" ToolTip="Delete"
                                                        OnClientClick="return confirm('Delete this report and ALL its designs?');">
                                                        <i class="fa-solid fa-trash"></i>
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Report_ID" HeaderText="ID" />
                                            <asp:BoundField DataField="Report_Name" HeaderText="Report Name" />
                                            <asp:BoundField DataField="DesignCount" HeaderText="Designs" />
                                            <asp:CheckBoxField DataField="is_active" HeaderText="Status" />
                                        </Columns>
                                        <EmptyDataTemplate>
                                            <div class="p-6 text-center text-gray-400 text-sm">কোনো Report পাওয়া যায়নি</div>
                                        </EmptyDataTemplate>
                                    </asp:GridView>
                                </div>
                            </div>

                            <!-- Design List -->
                            <div class="bg-white border border-[#e6e9ef] rounded-xl overflow-hidden shadow-sm">
                                <div class="bg-gradient-to-r from-[#7c3aed] to-[#6d28d9] text-white px-5 py-4 flex items-center gap-2.5">
                                    <i class="fa-solid fa-layer-group text-base"></i>
                                    <h4 class="mb-0 text-[1rem] font-semibold tracking-wide">Design List (Selected Report)</h4>
                                </div>
                                <div class="grid-wrapper overflow-auto max-h-[340px] min-h-[130px]">
                                    <asp:GridView ID="gvDesign" runat="server" CssClass="w-full border-collapse text-[0.88rem]"
                                        AutoGenerateColumns="False" DataKeyNames="Design_ID" Width="100%"
                                        OnSelectedIndexChanged="gvDesign_SelectedIndexChanged"
                                        OnRowCommand="gvDesign_RowCommand"
                                        OnRowDeleting="gvDesign_RowDeleting">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Action">
                                                <ItemStyle Width="110px" Wrap="false" />
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkEdit" runat="server" CommandName="Select" Text="Edit"
                                                        CssClass="text-blue-600 font-medium hover:underline mr-2" />
                                                    <asp:LinkButton ID="lnkDefault" runat="server" CommandName="SetDefault" CommandArgument='<%# Eval("Design_ID") %>'
                                                        CssClass="text-amber-500 hover:text-amber-600 mr-2" ToolTip="Make Default"
                                                        Visible='<%# !Convert.ToBoolean(Eval("Is_Default")) %>'>
                                                        <i class="fa-regular fa-star"></i>
                                                    </asp:LinkButton>
                                                    <asp:LinkButton ID="lnkDelDesign" runat="server" CommandName="Delete" CssClass="text-red-600 hover:text-red-800" ToolTip="Delete"
                                                        OnClientClick="return confirm('Delete this design?');">
                                                        <i class="fa-solid fa-trash"></i>
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="Design_Name" HeaderText="Design" />
                                            <asp:TemplateField HeaderText="Links">
                                                <ItemTemplate>
                                                    <asp:HyperLink runat="server" Text="Original" Target="_blank" CssClass="text-blue-600 hover:underline mr-2"
                                                        NavigateUrl='<%# Eval("Design_Url").ToString() %>'
                                                        Visible='<%# Eval("Design_Url").ToString() != "" %>' />
                                                    <asp:HyperLink runat="server" Text="Compliance" Target="_blank" CssClass="text-purple-600 hover:underline"
                                                        NavigateUrl='<%# Eval("Compliance_Url").ToString() %>'
                                                        Visible='<%# Eval("Compliance_Url").ToString() != "" %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Default">
                                                <ItemTemplate>
                                                    <%# Convert.ToBoolean(Eval("Is_Default"))
                                                        ? "<span class='badge-default'><i class='fa-solid fa-star'></i> Default</span>"
                                                        : "<span class='badge-no'>—</span>" %>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:CheckBoxField DataField="is_active" HeaderText="Active" />
                                        </Columns>
                                        <EmptyDataTemplate>
                                            <div class="p-6 text-center text-gray-400 text-sm">এই Report-এর কোনো Design নেই</div>
                                        </EmptyDataTemplate>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>

                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </form>
</body>
</html>
