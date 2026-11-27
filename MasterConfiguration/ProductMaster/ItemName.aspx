<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ItemName.aspx.cs" Inherits="Nexa_ERP.TrimsAccessories.MsterSetup.ItemName" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Item Name Setup</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body { background-color: #f8f9fa; font-size: 14px; }
        .card-header-custom { background-color: #1f4e78; color: white; font-weight: bold; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container-fluid my-4 px-4">
            <div class="card shadow-sm">
                <div class="card-header card-header-custom py-2">
                    <h5 class="mb-0">Item Name Setup</h5>
                </div>
                <div class="card-body">
                    <div class="row">

                        <!-- Left Side: Input Form -->
                        <div class="col-md-5 border-end pe-md-4">
                            <h6 class="text-primary fw-bold mb-3">Add / Update Item Name</h6>

                            <div class="mb-3">
                                <label class="form-label fw-bold">Item ID</label>
                                <asp:TextBox ID="txtItemID" runat="server" CssClass="form-control"
                                    placeholder="Item ID Auto Generated" ReadOnly="true"></asp:TextBox>
                            </div>
                            <div class="mb-3">
                                <label class="form-label fw-bold">Item Group</label>
                                <asp:DropDownList ID="ddlItemGroup" runat="server" AutoPostBack="true"
                                    CssClass="form-select form-select-sm"
                                    OnSelectedIndexChanged="ddlItemGroup_SelectedIndexChanged"></asp:DropDownList>
                            </div>
                            <div class="mb-3">
                                <label class="form-label fw-bold">Sub Group</label>
                                <asp:DropDownList ID="ddlSubGroup" runat="server" AutoPostBack="true"
                                    CssClass="form-select form-select-sm"
                                    OnSelectedIndexChanged="ddlSubGroup_SelectedIndexChanged">
                                    <asp:ListItem Text="--Select Sub Group--" Value="0" Selected="True"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="mb-3">
                                <label class="form-label fw-bold">Item Name</label>
                                <asp:TextBox ID="txtItemName" runat="server" CssClass="form-control"
                                    placeholder="Enter Item Name"></asp:TextBox>
                            </div>
                            <div class="mb-3">
                                <label class="form-label fw-bold">Item Types</label>
                                <asp:DropDownList ID="ddlItemsType" runat="server" CssClass="form-select">
                                    <asp:ListItem Text="--Select Item Types--" Value="0" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Finished" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Semi-Finished" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="Raw Material" Value="3"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="mb-3">
                                <label class="form-label fw-bold">Unit</label>
                                <asp:DropDownList ID="ddlUnit" runat="server" CssClass="form-select"></asp:DropDownList>
                            </div>
                            <div class="mb-3">
                                <label class="form-label fw-bold">Status</label>
                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                                    <asp:ListItem Text="Active" Value="Active" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="d-flex gap-2">
                                <asp:Button ID="btnSave" runat="server" CssClass="btn btn-success px-4"
                                    Text="Save" OnClick="btnSave_Click" />
                                <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-secondary px-4"
                                    Text="Cancel" OnClick="btnRefresh_Click" />
                            </div>
                        </div>

                        <!-- Right Side: Grid View -->
                        <div class="col-md-7 ps-md-4 mt-4 mt-md-0">
                            <div class="d-flex justify-content-between align-items-center mb-3">
                                <h6 class="text-primary fw-bold mb-0">Item List</h6>
                                <div class="input-group" style="width: 280px; margin-left: 40px;">
                                    <asp:TextBox ID="txtSearch" runat="server" AutoPostBack="true"
                                        CssClass="form-control form-control-sm"
                                        placeholder="Search by Item Name..."
                                        OnTextChanged="txtSearch_TextChanged"></asp:TextBox>
                                </div>
                            </div>

                            <div class="table-responsive">
                                <asp:GridView ID="gvItemName" runat="server"
                                    CssClass="table table-bordered table-striped table-hover align-middle"
                                    AutoGenerateColumns="False" EmptyDataText="No items found."
                                    DataKeyNames="ItemId,GroupId,SubGroupId,UnitId,ItemType,ItemName,Status"
                                    OnSelectedIndexChanged="gvItemName_SelectedIndexChanged"
                                    OnRowCommand="gvItemName_RowCommand">
                                    <Columns>
                                        <asp:BoundField DataField="ItemId" HeaderText="ID" />
                                        <asp:BoundField DataField="GroupName" HeaderText="Group" />
                                        <asp:BoundField DataField="SubGroupName" HeaderText="Sub Group" />
                                        <asp:BoundField DataField="ItemName" HeaderText="Item Name" />
                                        <asp:BoundField DataField="ItemTypeName" HeaderText="Type" />
                                        <asp:BoundField DataField="Unit" HeaderText="Unit" />
                                        <asp:BoundField DataField="Status" HeaderText="Status" />
                                        <asp:TemplateField HeaderText="Action">
                                            <ItemTemplate>
                                                <asp:Button ID="btnEdit" runat="server"
                                                    CssClass="btn btn-sm btn-primary"
                                                    Text="Edit" CommandName="Select" />
                                                <asp:Button ID="btnDelete" runat="server"
                                                    CssClass="btn btn-sm btn-danger"
                                                    Text="Delete" CommandName="DeleteRow"
                                                    CommandArgument='<%# Eval("ItemId") %>'
                                                    OnClientClick="return confirm('Are you sure you want to delete this item?');" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>

                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>