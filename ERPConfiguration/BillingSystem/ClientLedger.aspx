<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ClientLedger.aspx.cs" Inherits="Nexa_ERP.ERPConfiguration.BillingSystem.ClientLedger" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Client Ledger - NexaERP</title>
    <link href="Billing.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">
    <h3>Client Ledger</h3>
        <div class="card ">
            <div class="head ">ফিল্টার</div>
            <div class="body">
                <div class="fields">
                <div><label>Client</label><asp:DropDownList ID="ddlClient" runat="server" ></asp:DropDownList></div>
                <div><label>From</label><asp:TextBox ID="txtFrom" runat="server" TextMode="Date" /></div>
                <div><label>To</label><asp:TextBox ID="txtTo" runat="server" TextMode="Date" /></div>
                </div>
                <div class="actions"><asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn " OnClick="btnShow_Click" /><button type="button" class="btn gray" onclick="window.print()">Print</button></div>
            </div>
        </div>
        <br />
        <div class="card wide">
            <div class="head green">লেজার</div>
            <div class="body">
                <div class="scroll">
                <asp:GridView ID="gvLedger" runat="server" CssClass="grid" AutoGenerateColumns="False" GridLines="None" EmptyDataText="কোনো তথ্য নেই।" >
                    <Columns>
                        <asp:BoundField DataField="Entry_Date" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:BoundField DataField="Particulars" HeaderText="বিবরণ" />
                        <asp:BoundField DataField="Debit" HeaderText="বিল (Debit)" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="Credit" HeaderText="পরিশোধ (Credit)" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="Balance" HeaderText="বকেয়া" DataFormatString="{0:N2}" />
                    </Columns>
                </asp:GridView>
                </div>
            </div>
        </div>
</form>
</body>
</html>
