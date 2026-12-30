<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BillGenerate.aspx.cs" Inherits="Nexa_ERP.ERPConfiguration.BillingSystem.BillGenerate" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Bill Generate - NexaERP</title>
    <link href="Billing.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">
    <h3>Bill Generate</h3>
    <div class="row">
        <div class="card ">
            <div class="head ">বিলের তথ্য</div>
            <div class="body">
                <div class="fields">
                <div><label>Client</label><asp:DropDownList ID="ddlClient" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlClient_Changed"></asp:DropDownList></div>
                <div><label>বিল Period (যেমন: January 2027)</label><asp:TextBox ID="txtPeriod" runat="server" MaxLength="60" /></div>
                <div><label>বিলের তারিখ</label><asp:TextBox ID="txtBillDate" runat="server" TextMode="Date" /></div>
                <div><label>পরিশোধের শেষ তারিখ</label><asp:TextBox ID="txtDueDate" runat="server" TextMode="Date" /></div>
                <div class="full"><label>Remarks</label><asp:TextBox ID="txtRemarks" runat="server" MaxLength="300" /></div>
                </div>
                <div class="info"><asp:Label ID="lblBalance" runat="server" /></div>
            </div>
        </div>
        <div class="card wide">
            <div class="head green">বিল আইটেম</div>
            <div class="body">
                <div class="fields">
                <div><label>বিল টাইপ</label><asp:DropDownList ID="ddlBillType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlBillType_Changed"></asp:DropDownList></div>
                <div><label>Description</label><asp:TextBox ID="txtDesc" runat="server" MaxLength="300" /></div>
                <div><label>Qty</label><asp:TextBox ID="txtQty" runat="server" Text="1" /></div>
                <div><label>Rate</label><asp:TextBox ID="txtRate" runat="server" /></div>
                </div>
                <div class="actions"><asp:Button ID="btnAddItem" runat="server" Text="আইটেম যোগ" CssClass="btn gray" OnClick="btnAddItem_Click" /></div>
                <div class="scroll">
                <asp:GridView ID="gvItems" runat="server" CssClass="grid" AutoGenerateColumns="False" GridLines="None" EmptyDataText="কোনো তথ্য নেই।" OnRowCommand="gvItems_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="Type_Name" HeaderText="Item" />
                        <asp:BoundField DataField="Description" HeaderText="Description" />
                        <asp:BoundField DataField="Qty" HeaderText="Qty" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="Rate" HeaderText="Rate" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:N2}" />
                        <asp:TemplateField><ItemTemplate><asp:LinkButton runat="server" CommandName="RemoveRow" CommandArgument="<%# Container.DataItemIndex %>" Text="Remove" /></ItemTemplate></asp:TemplateField>
                    </Columns>
                </asp:GridView>
                </div>
                <div class="info"><asp:Label ID="lblTotal" runat="server" /></div>
                <div class="actions"><asp:CheckBox ID="chkEmail" runat="server" Text=" Email পাঠাও" Checked="true" /> <asp:CheckBox ID="chkSms" runat="server" Text=" SMS পাঠাও" Checked="true" /><asp:Button ID="btnSaveBill" runat="server" Text="বিল জেনারেট করুন" CssClass="btn" OnClick="btnSaveBill_Click" OnClientClick="return confirm('বিল জেনারেট করবেন?');" /></div>
            </div>
        </div>
    </div>
</form>
</body>
</html>
