<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BillingSetup.aspx.cs" Inherits="Nexa_ERP.ERPConfiguration.BillingSystem.BillingSetup" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Billing Client Setup - NexaERP</title>
    <link href="Billing.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">
    <h3>Billing Client Setup</h3>
    <div class="row">
        <div class="card ">
            <div class="head ">বিল গ্রহীতা কনফিগার</div>
            <div class="body">
                <asp:HiddenField ID="hfClientId" runat="server" Value="0" />
                <div class="fields">
                <div><label>কার উপর বিল</label><asp:DropDownList ID="ddlType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlType_Changed"><asp:ListItem Value="G">Group</asp:ListItem><asp:ListItem Value="B">Branch</asp:ListItem></asp:DropDownList></div>
                <div><label>Group / Branch</label><asp:DropDownList ID="ddlRef" runat="server" ></asp:DropDownList></div>
                <div><label>Billing Email (খালি রাখলে Group/Branch এর Email)</label><asp:TextBox ID="txtEmail" runat="server" /></div>
                <div><label>Billing Mobile (খালি রাখলে Group/Branch এর Phone)</label><asp:TextBox ID="txtMobile" runat="server" /></div>
                <div><label>শুরুর বকেয়া (অগ্রিম হলে ঋণাত্মক)</label><asp:TextBox ID="txtOpening" runat="server" Text="0" /></div>
                <div><label>শুরুর বকেয়ার তারিখ</label><asp:TextBox ID="txtOpeningDate" runat="server" TextMode="Date" /></div>
                <div><label>বিল পরিশোধের সময় (দিন)</label><asp:TextBox ID="txtDueDays" runat="server" Text="7" /></div>
                <div><label>Grace দিন (এরপর পপআপ কাটা যাবে না)</label><asp:TextBox ID="txtGrace" runat="server" Text="0" /></div>
                <div><label>এই তারিখ পর্যন্ত পপআপ কাটা যাবে (ছাড়)</label><asp:TextBox ID="txtCloseUntil" runat="server" TextMode="Date" /></div>
                <div><label>অপশন</label><asp:CheckBox ID="chkPopup" runat="server" Text=" পপআপ দেখাবে" Checked="true" /> &nbsp; <asp:CheckBox ID="chkActive" runat="server" Text=" Active" Checked="true" /></div>
                </div>
                <div class="actions"><asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn gray" OnClick="btnClear_Click" /><asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn " OnClick="btnSave_Click" /></div>
            </div>
        </div>
        <div class="card wide">
            <div class="head green">বিল গ্রহীতার তালিকা</div>
            <div class="body">
                <div class="scroll">
                <asp:GridView ID="gvClients" runat="server" CssClass="grid" AutoGenerateColumns="False" GridLines="None" EmptyDataText="কোনো তথ্য নেই।" DataKeyNames="Client_ID" OnRowCommand="gvClients_RowCommand">
                    <Columns>
                        <asp:TemplateField><ItemTemplate><asp:LinkButton runat="server" CommandName="Pick" CommandArgument="<%# Container.DataItemIndex %>" Text="Select" /></ItemTemplate></asp:TemplateField>
                        <asp:BoundField DataField="Client_Name" HeaderText="Name" />
                        <asp:BoundField DataField="Type_Name" HeaderText="Type" />
                        <asp:BoundField DataField="Send_Email" HeaderText="Email" />
                        <asp:BoundField DataField="Send_Mobile" HeaderText="Mobile" />
                        <asp:BoundField DataField="Balance" HeaderText="বকেয়া" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="Status" HeaderText="Status" />
                    </Columns>
                </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</form>
</body>
</html>
