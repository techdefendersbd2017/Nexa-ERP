<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PaymentSubmit.aspx.cs" Inherits="Nexa_ERP.ERPConfiguration.BillingSystem.PaymentSubmit" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>পেমেন্ট জানান - NexaERP</title>
    <link href="Billing.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">
    <h3>পেমেন্ট জানান</h3>
    <div class="row">
        <div class="card">
            <div class="head">পেমেন্টের তথ্য</div>
            <div class="body">
                <div class="info" style="white-space:pre-line"><asp:Literal ID="litPayInfo" runat="server" Mode="Encode" /></div>
                <div class="info"><asp:Label ID="lblClient" runat="server" /></div>
                <asp:Panel ID="pnlForm" runat="server">
                    <div class="fields">
                        <div><label>মাধ্যম</label><asp:DropDownList ID="ddlMethod" runat="server"><asp:ListItem>bKash</asp:ListItem><asp:ListItem>Nagad</asp:ListItem><asp:ListItem>Rocket</asp:ListItem><asp:ListItem>Bank</asp:ListItem><asp:ListItem>Cash</asp:ListItem></asp:DropDownList></div>
                        <div><label>পেমেন্টের তারিখ</label><asp:TextBox ID="txtDate" runat="server" TextMode="Date" /></div>
                        <div><label>টাকার পরিমাণ</label><asp:TextBox ID="txtAmount" runat="server" /></div>
                        <div><label>TrxID / Reference (Cash ছাড়া বাধ্যতামূলক)</label><asp:TextBox ID="txtRef" runat="server" MaxLength="100" /></div>
                        <div class="full"><label>Remarks</label><asp:TextBox ID="txtRemarks" runat="server" MaxLength="300" /></div>
                    </div>
                    <div class="actions"><asp:Button ID="btnSubmit" runat="server" Text="জমা দিন" CssClass="btn" OnClick="btnSubmit_Click" /></div>
                </asp:Panel>
                <p><a href="<%= ResolveUrl("~/Deahboard.aspx") %>">ড্যাশবোর্ডে ফিরে যান</a></p>
            </div>
        </div>
        <div class="card wide">
            <div class="head green">আমার জমা দেওয়া পেমেন্ট</div>
            <div class="body"><div class="scroll">
                <asp:GridView ID="gvMine" runat="server" CssClass="grid" AutoGenerateColumns="False" GridLines="None" EmptyDataText="কোনো তথ্য নেই।">
                    <Columns>
                        <asp:BoundField DataField="Payment_Date" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:BoundField DataField="Amount" HeaderText="Amount" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="Payment_Method" HeaderText="Method" />
                        <asp:BoundField DataField="Reference_No" HeaderText="TrxID" />
                        <asp:BoundField DataField="Status_Name" HeaderText="Status" />
                        <asp:BoundField DataField="Verify_Note" HeaderText="Note" />
                    </Columns>
                </asp:GridView>
            </div></div>
        </div>
    </div>
</form>
</body>
</html>
