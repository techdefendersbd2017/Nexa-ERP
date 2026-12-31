<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PaymentVerify.aspx.cs" Inherits="Nexa_ERP.ERPConfiguration.BillingSystem.PaymentVerify" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>পেমেন্ট যাচাই - NexaERP</title>
    <link href="Billing.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">
    <h3>পেমেন্ট যাচাই</h3>
    <div class="row">
        <div class="card wide">
            <div class="head green">যাচাইয়ের অপেক্ষায়</div>
            <div class="body">
                <label>Note (Reject করার কারণ)</label><asp:TextBox ID="txtNote" runat="server" MaxLength="300" />
                <div class="scroll">
                <asp:GridView ID="gvPending" runat="server" CssClass="grid" AutoGenerateColumns="False" GridLines="None" EmptyDataText="কোনো pending পেমেন্ট নেই।" DataKeyNames="Request_ID" OnRowCommand="gvPending_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="Client_Name" HeaderText="Client" />
                        <asp:BoundField DataField="Payment_Date" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="Payment_Method" HeaderText="Method" />
                        <asp:BoundField DataField="Reference_No" HeaderText="TrxID" />
                        <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
                        <asp:TemplateField><ItemTemplate>
                            <asp:LinkButton runat="server" CommandName="Approve" CommandArgument="<%# Container.DataItemIndex %>" Text="Approve" OnClientClick="return confirm('টাকা পেয়েছেন? Approve করবেন?');" />
                            &nbsp;
                            <asp:LinkButton runat="server" CommandName="RejectRow" CommandArgument="<%# Container.DataItemIndex %>" Text="Reject" OnClientClick="return confirm('Reject করবেন?');" />
                        </ItemTemplate></asp:TemplateField>
                    </Columns>
                </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</form>
</body>
</html>
