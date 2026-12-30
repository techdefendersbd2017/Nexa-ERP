<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="BillingPopup.ascx.cs" Inherits="Nexa_ERP.ERPConfiguration.BillingSystem.BillingPopup" %>
<asp:Panel ID="pnlBill" runat="server" Visible="false">
    <div id="billOverlay" role="dialog" aria-modal="true" aria-labelledby="billTitle"
         style="position:fixed;inset:0;z-index:2147483000;background:rgba(15,23,42,.65);display:flex;align-items:center;justify-content:center;padding:16px;">
        <div style="background:#fff;border-radius:14px;max-width:460px;width:100%;overflow:hidden;box-shadow:0 20px 60px rgba(0,0,0,.35);">
            <div id="billTitle" style='color:#fff;padding:14px 20px;font-weight:600;font-size:18px;background:<%= IsLocked ? "#b91c1c" : "#b45309" %>;'>
                <%= IsLocked ? "বিল বকেয়া আছে" : "বিল পরিশোধের অনুরোধ" %>
            </div>
            <div style="padding:20px;color:#1f2937;">
                <p><asp:Literal ID="litMessage" runat="server" Mode="Encode" /></p>
                <p style="margin:0;">ক্লায়েন্ট: <strong><asp:Literal ID="litClient" runat="server" Mode="Encode" /></strong><br />
                   বকেয়া: <strong><asp:Literal ID="litAmount" runat="server" Mode="Encode" /> টাকা</strong><br />
                   পরিশোধের শেষ তারিখ: <strong><asp:Literal ID="litDue" runat="server" Mode="Encode" /></strong></p>
                <div style="display:flex;gap:10px;flex-wrap:wrap;margin-top:18px;">
                    <asp:HyperLink ID="lnkBill" runat="server" Text="বিল ডাউনলোড (PDF)" Target="_blank"
                        style="background:#0d6efd;color:#fff;padding:8px 16px;border-radius:8px;text-decoration:none;" />
                    <% if (!IsLocked) { %>
                    <button type="button" onclick="closeBillPopup()" style="border:1px solid #cbd5e1;background:#fff;padding:8px 16px;border-radius:8px;">বন্ধ করুন</button>
                    <% } else { %>
                    <a href='<%= ResolveUrl("~/SelectBranch.aspx") %>' style="padding:8px 6px;">ব্রাঞ্চ পরিবর্তন</a>
                    <asp:LinkButton ID="lnkLogout" runat="server" Text="Logout" CausesValidation="false" OnClick="lnkLogout_Click" style="padding:8px 6px;" />
                    <% } %>
                </div>
            </div>
        </div>
    </div>
    <script>
        (function () {
            var overlay = document.getElementById('billOverlay');
            // পেছনের অংশে কিবোর্ড/মাউস দিয়ে কাজ করা যাবে না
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
