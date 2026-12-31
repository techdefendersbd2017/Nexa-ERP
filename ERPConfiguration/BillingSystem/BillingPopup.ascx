<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="BillingPopup.ascx.cs" Inherits="Nexa_ERP.ERPConfiguration.BillingSystem.BillingPopup" %>
<asp:Panel ID="pnlBill" runat="server" Visible="false">
    <div id="billOverlay" role="dialog" aria-modal="true" aria-labelledby="billTitle"
         style="position:fixed;inset:0;z-index:2147483000;background:rgba(15,23,42,.65);display:flex;align-items:center;justify-content:center;padding:16px;">
        <div style="background:#fff;border-radius:14px;max-width:460px;width:100%;overflow:hidden;box-shadow:0 20px 60px rgba(0,0,0,.35);">
            <div id="billTitle" style='color:#fff;padding:14px 20px;font-weight:600;font-size:18px;background:<%= IsLocked ? "#b91c1c" : "#b45309" %>;'>
                <%= IsLocked ? "&#2476;&#2495;&#2482; &#2476;&#2453;&#2503;&#2479;&#2492;&#2494; &#2438;&#2459;&#2503;" : "&#2476;&#2495;&#2482; &#2474;&#2480;&#2495;&#2486;&#2507;&#2471;&#2503;&#2480; &#2437;&#2472;&#2497;&#2480;&#2507;&#2471;" %>
            </div>
            <div style="padding:20px;color:#1f2937;">
                <p><asp:Literal ID="litMessage" runat="server" Mode="Encode" /></p>
                <p style="margin:0;">&#2453;&#2509;&#2482;&#2494;&#2479;&#2492;&#2503;&#2472;&#2509;&#2463;: <strong><asp:Literal ID="litClient" runat="server" Mode="Encode" /></strong><br />
                   &#2476;&#2453;&#2503;&#2479;&#2492;&#2494;: <strong><asp:Literal ID="litAmount" runat="server" Mode="Encode" /> &#2463;&#2494;&#2453;&#2494;</strong><br />
                   &#2474;&#2480;&#2495;&#2486;&#2507;&#2471;&#2503;&#2480; &#2486;&#2503;&#2487; &#2468;&#2494;&#2480;&#2495;&#2454;: <strong><asp:Literal ID="litDue" runat="server" Mode="Encode" /></strong></p>
                <div style="display:flex;gap:10px;flex-wrap:wrap;margin-top:18px;">
                    <asp:HyperLink ID="lnkBill" runat="server" Text="&#2476;&#2495;&#2482; &#2465;&#2494;&#2441;&#2472;&#2482;&#2507;&#2465; (PDF)"
                        style="background:#0d6efd;color:#fff;padding:8px 16px;border-radius:8px;text-decoration:none;" />
                    <a href='<%= ResolveUrl("~/ERPConfiguration/BillingSystem/PaymentSubmit.aspx") %>'
                        style="background:#15803d;color:#fff;padding:8px 16px;border-radius:8px;text-decoration:none;">পেমেন্ট জানান</a>
                    <% if (!IsLocked) { %>
                    <button type="button" onclick="closeBillPopup()" style="border:1px solid #cbd5e1;background:#fff;padding:8px 16px;border-radius:8px;">&#2476;&#2472;&#2509;&#2471; &#2453;&#2480;&#2497;&#2472;</button>
                    <% } else { %>
                    <a href='<%= ResolveUrl("~/SelectBranch.aspx") %>' style="padding:8px 6px;">&#2476;&#2509;&#2480;&#2494;&#2462;&#2509;&#2458; &#2474;&#2480;&#2495;&#2476;&#2480;&#2509;&#2468;&#2472;</a>
                    <asp:LinkButton ID="lnkLogout" runat="server" Text="Logout" CausesValidation="false" OnClick="lnkLogout_Click" style="padding:8px 6px;" />
                    <% } %>
                </div>
            </div>
        </div>
    </div>
    <script>
(function () {
    var overlay = document.getElementById('billOverlay');
    // &#2474;&#2503;&#2459;&#2472;&#2503;&#2480; &#2437;&#2434;&#2486;&#2503; &#2453;&#2495;&#2476;&#2507;&#2480;&#2509;&#2465;/&#2478;&#2494;&#2441;&#2488; &#2470;&#2495;&#2479;&#2492;&#2503; &#2453;&#2494;&#2460; &#2453;&#2480;&#2494; &#2479;&#2494;&#2476;&#2503; &#2472;&#2494;
    var others = [];
    Array.prototype.forEach.call(document.forms[0].children, function (el) {
        if (!el.contains(overlay) && el.tagName !== 'SCRIPT') { el.inert = true; others.push(el); }
    });
    window.closeBillPopup = function () {
        others.forEach(function (el) { el.inert = false; });
        overlay.style.display = 'none';
    };
})();
</script>
</asp:Panel>
