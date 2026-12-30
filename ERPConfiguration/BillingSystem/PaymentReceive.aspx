<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PaymentReceive.aspx.cs" Inherits="Nexa_ERP.ERPConfiguration.BillingSystem.PaymentReceive" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Payment Receive - NexaERP</title>
    <link href="Billing.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">
    <h3>Payment Receive</h3>
    <div class="row">
        <div class="card ">
            <div class="head ">পেমেন্ট গ্রহণ</div>
            <div class="body">
                <div class="fields">
                <div class="full"><label>Client</label><asp:DropDownList ID="ddlClient" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlClient_Changed"></asp:DropDownList></div>
                <div><label>তারিখ</label><asp:TextBox ID="txtDate" runat="server" TextMode="Date" /></div>
                <div><label>টাকার পরিমাণ</label><asp:TextBox ID="txtAmount" runat="server" /></div>
                <div><label>মাধ্যম</label><asp:DropDownList ID="ddlMethod" runat="server" ><asp:ListItem>Cash</asp:ListItem><asp:ListItem>Bank</asp:ListItem><asp:ListItem>bKash</asp:ListItem><asp:ListItem>Nagad</asp:ListItem><asp:ListItem>Cheque</asp:ListItem></asp:DropDownList></div>
                <div><label>Reference / TrxID</label><asp:TextBox ID="txtRef" runat="server" MaxLength="100" /></div>
                <div class="full"><label>Remarks</label><asp:TextBox ID="txtRemarks" runat="server" MaxLength="300" /></div>
                </div>
                <div class="info"><asp:Label ID="lblBalance" runat="server" /></div>
                <div class="actions"><asp:Button ID="btnSave" runat="server" Text="পেমেন্ট সেভ" CssClass="btn " OnClick="btnSave_Click" /></div>
            </div>
        </div>
        <div class="card wide">
            <div class="head green">সাম্প্রতিক পেমেন্ট (১০০টি)</div>
            <div class="body">
                <div class="scroll">
                <asp:GridView ID="gvPayments" runat="server" CssClass="grid" AutoGenerateColumns="False" GridLines="None" EmptyDataText="কোনো তথ্য নেই।" DataKeyNames="Payment_ID" OnRowCommand="gvPayments_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="Client_Name" HeaderText="Client" />
                        <asp:BoundField DataField="Payment_Date" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="Payment_Method" HeaderText="Method" />
                        <asp:BoundField DataField="Reference_No" HeaderText="Reference" />
                        <asp:TemplateField><ItemTemplate><asp:LinkButton runat="server" CommandName="CancelRow" CommandArgument="<%# Container.DataItemIndex %>" Text="Cancel" OnClientClick="return confirm('এই পেমেন্ট বাতিল করবেন?');" /></ItemTemplate></asp:TemplateField>
                    </Columns>
                </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</form>
</body>
</html>
