<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DailyHourlyProduction.aspx.cs" Inherits="Nexa_ERP.Production.SewingProduction.DailyHourlyProduction" %>
<!DOCTYPE html>
<html>
<head runat="server">
<meta name="viewport" content="width=device-width, initial-scale=1" />
<title>Daily Hourly Production Entry</title>
<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
<link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.11.1/font/bootstrap-icons.css" rel="stylesheet" />
<style>
body{background:#eef2f6;font-size:13px}
.box{background:#fff;border:1px solid #d5dde6;border-radius:10px;padding:14px;margin-bottom:12px}
.head{background:#173f5f;color:#fff;border-radius:10px;padding:10px 16px;margin-bottom:12px}
.form-label{font-weight:600;margin-bottom:3px}
.form-control,.form-select{font-size:13px}
.kpi b{display:block;font-size:24px;color:#173f5f}
.hr{width:32px;height:32px;border-radius:50%;border:1px solid #adb9c6;background:#fff;font-weight:600;margin:0 3px 3px 0}
.hr.done{background:#198754;border-color:#198754;color:#fff}
.hr.cur{outline:3px solid #f0a500}
.grid th{background:#173f5f;color:#fff;white-space:nowrap;text-align:center}
.grid td{vertical-align:middle;text-align:center;white-space:nowrap}
.qty{width:85px;text-align:center;margin:auto}
</style>
</head>
<body>
<form runat="server" class="container-fluid py-2">
<asp:ScriptManager runat="server" />
<asp:UpdatePanel runat="server"><ContentTemplate>

<div class="head d-flex flex-wrap justify-content-between align-items-center gap-2">
  <h5 class="m-0"><i class="bi bi-speedometer2"></i> Sewing Hourly Production</h5>
  <div class="d-flex gap-2">
    <button type="button" class="btn btn-sm btn-light" onclick="history.back()"><i class="bi bi-arrow-left"></i> Back</button>
    <asp:LinkButton ID="btnClear" runat="server" CssClass="btn btn-sm btn-secondary" OnClick="btnClear_Click">Clear</asp:LinkButton>
    <asp:Button ID="btnSaveNew" runat="server" CssClass="btn btn-sm btn-success" OnClick="btnSaveNew_Click" Text="Save &amp; New" />
    <asp:Button ID="btnSave" runat="server" CssClass="btn btn-sm btn-primary" OnClick="btnSave_Click" Text="Save" />
  </div>
</div>

<div class="box row g-2 mx-0">
  <div class="col-6 col-md-2"><label class="form-label">Date</label>
    <asp:TextBox ID="txtDate" runat="server" TextMode="Date" CssClass="form-control" AutoPostBack="true" OnTextChanged="Date_Changed" /></div>
  <div class="col-6 col-md-2"><label class="form-label">Floor</label>
    <asp:DropDownList ID="ddlFloor" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Cascade_Changed" /></div>
  <div class="col-6 col-md-2"><label class="form-label">Line</label>
    <asp:DropDownList ID="ddlLine" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Cascade_Changed" /></div>
  <div class="col-6 col-md-1"><label class="form-label">Hour</label>
    <asp:TextBox ID="txtHour" runat="server" TextMode="Number" Text="1" CssClass="form-control" AutoPostBack="true" OnTextChanged="Filter_Changed" /></div>
  <div class="col-md-4"><label class="form-label">Remarks</label>
    <asp:TextBox ID="txtRemarks" runat="server" MaxLength="300" CssClass="form-control" /></div>
  <div class="col-md-1 d-flex align-items-end"><asp:CheckBox ID="chkContract" runat="server" Text="&nbsp;Contract" /></div>
</div>

<div class="box d-flex flex-wrap justify-content-between gap-3 kpi">
  <div>Target Hours<b><asp:Literal ID="litHours" runat="server" /></b></div>
  <div>Daily Target<b><asp:Literal ID="litTarget" runat="server" /></b></div>
  <div>Manpower<b><asp:Literal ID="litMP" runat="server" /></b></div>
  <div>Today Output<b><asp:Literal ID="litOutput" runat="server" /></b></div>
  <div>This Hour<b id="thisHour">0</b></div>
  <div>Saved hours<br />
    <asp:Repeater ID="rptHours" runat="server" OnItemCommand="rptHours_ItemCommand">
      <ItemTemplate><asp:Button runat="server" Text='<%# Eval("No") %>' CommandArgument='<%# Eval("No") %>' CssClass='<%# Eval("Css") %>' /></ItemTemplate>
    </asp:Repeater>
  </div>
</div>

<div class="box">
  <div class="row g-2 mb-2">
    <div class="col-6 col-md"><label class="form-label">Buyer</label><asp:DropDownList ID="ddlBuyer" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Cascade_Changed" /></div>
    <div class="col-6 col-md"><label class="form-label">Style</label><asp:DropDownList ID="ddlStyle" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Cascade_Changed" /></div>
    <div class="col-6 col-md"><label class="form-label">PO No.</label><asp:DropDownList ID="ddlPO" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Cascade_Changed" /></div>
    <div class="col-6 col-md"><label class="form-label">Color</label><asp:DropDownList ID="ddlColor" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Cascade_Changed" /></div>
    <div class="col-6 col-md"><label class="form-label">Size</label><asp:DropDownList ID="ddlSize" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" /></div>
  </div>
  <div class="table-responsive">
    <asp:GridView ID="gv" runat="server" AutoGenerateColumns="false" DataKeyNames="PoId,ColorCode,SizeName" CssClass="table table-bordered table-hover grid mb-0" ShowHeaderWhenEmpty="true" EmptyDataText="কোনো ডাটা নেই। এই তারিখ ও Line-এর Approved Target আছে কিনা দেখুন।">
      <Columns>
        <asp:BoundField DataField="BuyerName" HeaderText="Buyer" />
        <asp:BoundField DataField="StyleNo" HeaderText="Style" />
        <asp:BoundField DataField="PONo" HeaderText="PO No." />
        <asp:BoundField DataField="ColorCode" HeaderText="Color" />
        <asp:BoundField DataField="SizeName" HeaderText="Size" />
        <asp:BoundField DataField="InputQty" HeaderText="Input" />
        <asp:BoundField DataField="Done" HeaderText="Prev. Output" />
        <asp:BoundField DataField="TotalHold" HeaderText="Total Hold" />
        <asp:BoundField DataField="TotalReject" HeaderText="Total Reject" />
        <asp:BoundField DataField="WIP" HeaderText="WIP" />
        <asp:TemplateField HeaderText="Output"><ItemTemplate><asp:TextBox ID="txtOut" runat="server" TextMode="Number" min="0" Text='<%# Eval("OutputQty") %>' CssClass="form-control form-control-sm qty out" /></ItemTemplate></asp:TemplateField>
        <asp:TemplateField HeaderText="Hold"><ItemTemplate><asp:TextBox ID="txtHold" runat="server" TextMode="Number" min="0" Text='<%# Eval("HoldQty") %>' CssClass="form-control form-control-sm qty" /></ItemTemplate></asp:TemplateField>
        <asp:TemplateField HeaderText="Reject"><ItemTemplate><asp:TextBox ID="txtRej" runat="server" TextMode="Number" min="0" Text='<%# Eval("RejectQty") %>' CssClass="form-control form-control-sm qty" /></ItemTemplate></asp:TemplateField>
        <asp:TemplateField HeaderText="Remarks"><ItemTemplate><asp:TextBox ID="txtRem" runat="server" MaxLength="300" Text='<%# Eval("Remarks") %>' CssClass="form-control form-control-sm" /></ItemTemplate></asp:TemplateField>
      </Columns>
    </asp:GridView>
  </div>
</div>
</ContentTemplate></asp:UpdatePanel>
</form>
<script>
function sum() { var t = 0; document.querySelectorAll('input.out').forEach(function (x) { t += +x.value || 0; }); document.getElementById('thisHour').textContent = t; }
document.addEventListener('input', sum);
Sys.WebForms.PageRequestManager.getInstance().add_endRequest(sum);
sum();
</script>
</body>
</html>
