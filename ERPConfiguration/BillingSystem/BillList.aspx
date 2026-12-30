<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BillList.aspx.cs" Inherits="Nexa_ERP.ERPConfiguration.BillingSystem.BillList" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Bill List - NexaERP</title>
    <link href="Billing.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">
    <h3>Bill List</h3>
        <div class="card ">
            <div class="head ">ফিল্টার</div>
            <div class="body">
                <div class="fields">
                <div><label>Client</label><asp:DropDownList ID="ddlClient" runat="server" ></asp:DropDownList></div>
                <div><label>From</label><asp:TextBox ID="txtFrom" runat="server" TextMode="Date" /></div>
                <div><label>To</label><asp:TextBox ID="txtTo" runat="server" TextMode="Date" /></div>
                </div>
                <div class="actions"><asp:Button ID="btnShow" runat="server" Text="Show" CssClass="btn " OnClick="btnShow_Click" /></div>
            </div>
        </div>
        <br />
        <div class="card wide">
            <div class="head green">বিল সমূহ</div>
            <div class="body">
                <div class="scroll">
                <asp:GridView ID="gvBills" runat="server" CssClass="grid" AutoGenerateColumns="False" GridLines="None" EmptyDataText="কোনো তথ্য নেই।" DataKeyNames="Bill_ID" OnRowCommand="gvBills_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="Bill_No" HeaderText="Bill No" />
                        <asp:BoundField DataField="Client_Name" HeaderText="Client" />
                        <asp:BoundField DataField="Bill_Period" HeaderText="Period" />
                        <asp:BoundField DataField="Bill_Date" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:BoundField DataField="Due_Date" HeaderText="Due" DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:BoundField DataField="Current_Amount" HeaderText="Bill" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="Total" HeaderText="Total Payable" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="Status" HeaderText="Status" />
                        <asp:BoundField DataField="Send_Status" HeaderText="শেষ পাঠানো" />
                        <asp:TemplateField HeaderText="PDF"><ItemTemplate><asp:HyperLink runat="server" Text="Download" Visible='<%# !(bool)Eval("Is_Cancelled") %>' NavigateUrl='<%# "BillDownload.ashx?t=" + ((Guid)Eval("Download_Token")).ToString("N") %>' /></ItemTemplate></asp:TemplateField>
                        <asp:TemplateField><ItemTemplate><asp:LinkButton runat="server" CommandName="Email" CommandArgument="<%# Container.DataItemIndex %>" Text="Email" OnClientClick="return confirm('Email পাঠাবেন?');" /></ItemTemplate></asp:TemplateField>
                        <asp:TemplateField><ItemTemplate><asp:LinkButton runat="server" CommandName="Sms" CommandArgument="<%# Container.DataItemIndex %>" Text="SMS" OnClientClick="return confirm('SMS পাঠাবেন?');" /></ItemTemplate></asp:TemplateField>
                        <asp:TemplateField><ItemTemplate><asp:LinkButton runat="server" CommandName="CancelRow" CommandArgument="<%# Container.DataItemIndex %>" Text="Cancel" OnClientClick="return confirm('এই বিল বাতিল করবেন?');" /></ItemTemplate></asp:TemplateField>
                    </Columns>
                </asp:GridView>
                </div>
            </div>
        </div>
</form>
</body>
</html>
