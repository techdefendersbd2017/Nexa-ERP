<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BillType.aspx.cs" Inherits="Nexa_ERP.ERPConfiguration.BillingSystem.BillType" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Bill Type - NexaERP</title>
    <link href="Billing.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">
    <h3>Bill Type</h3>
    <div class="row">
        <div class="card ">
            <div class="head ">বিল টাইপ (যেমন: Monthly Service Charge)</div>
            <div class="body">
                <asp:HiddenField ID="hfTypeId" runat="server" Value="0" />
                <div class="fields">
                <div class="full"><label>বিল টাইপের নাম</label><asp:TextBox ID="txtName" runat="server" MaxLength="150" /></div>
                <div><label>Default Rate</label><asp:TextBox ID="txtRate" runat="server" Text="0" /></div>
                <div><label>অপশন</label><asp:CheckBox ID="chkActive" runat="server" Text=" Active" Checked="true" /></div>
                </div>
                <div class="actions"><asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn gray" OnClick="btnClear_Click" /><asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn " OnClick="btnSave_Click" /></div>
            </div>
        </div>
        <div class="card wide">
            <div class="head green">তালিকা</div>
            <div class="body">
                <div class="scroll">
                <asp:GridView ID="gvTypes" runat="server" CssClass="grid" AutoGenerateColumns="False" GridLines="None" EmptyDataText="কোনো তথ্য নেই।" DataKeyNames="BillType_ID" OnRowCommand="gvTypes_RowCommand">
                    <Columns>
                        <asp:TemplateField><ItemTemplate><asp:LinkButton runat="server" CommandName="Pick" CommandArgument="<%# Container.DataItemIndex %>" Text="Select" /></ItemTemplate></asp:TemplateField>
                        <asp:BoundField DataField="Type_Name" HeaderText="Name" />
                        <asp:BoundField DataField="Default_Rate" HeaderText="Rate" DataFormatString="{0:N2}" />
                        <asp:CheckBoxField DataField="Is_Active" HeaderText="Active" />
                    </Columns>
                </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</form>
</body>
</html>
