<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Nexa_ERP.Default" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
<meta charset="utf-8" />
<meta name="viewport" content="width=device-width, initial-scale=1" />
<title>Nexa ERP | Sign in</title>
<script src="Assets/Default.js"></script>
<link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Outfit:wght@300;400;500;600;700&display=swap">
<style>
body{margin:0}
a{color:#8FF0FF;text-decoration:none}a:hover{text-decoration:underline}
input::placeholder{color:#9BA3C7}
input:focus{border-color:#5EEBFF!important;box-shadow:0 0 0 4px rgba(94,235,255,.18)}
button:focus-visible,a:focus-visible{outline:2px solid #5EEBFF;outline-offset:2px}
@keyframes go{to{transform:rotate(360deg)}}
@keyframes back{to{transform:rotate(-360deg)}}
@keyframes hub{from{transform:rotateX(-20deg) rotateY(0deg)}to{transform:rotateX(-20deg) rotateY(360deg)}}
@keyframes orbit{from{transform:rotateX(68deg) rotateZ(0deg)}to{transform:rotateX(68deg) rotateZ(360deg)}}
@keyframes turn{from{transform:rotateX(-25deg) rotateY(0deg) rotateZ(0deg)}to{transform:rotateX(335deg) rotateY(360deg) rotateZ(0deg)}}
@keyframes float{from{transform:translateY(-18px) rotate(0deg)}to{transform:translateY(18px) rotate(90deg)}}
@media (max-width:1080px){.side{display:none!important}}
@media (prefers-reduced-motion:reduce){.anim{animation:none!important}}
.inp{width:100%;box-sizing:border-box;height:52px;border:1px solid rgba(255,255,255,.18);border-radius:14px;background:rgba(5,8,26,.55);color:#fff;font:inherit;outline:none;padding:0 18px}
#txtPass{padding-right:76px}
#lblMessage{color:#FF9DAE;text-align:center;font-size:14px}
#lblMessage:empty{display:none}
@media (max-height:820px) and (min-width:1081px){.side{zoom:.8}}
.btn{height:54px;border:0;border-radius:14px;background:linear-gradient(90deg,#5EEBFF,#B18CFF);color:#0A0D24;font:inherit;font-size:17px;font-weight:700;cursor:pointer;box-shadow:0 14px 34px rgba(120,170,255,.35)}
#fireworks{position:absolute;left:0;top:0;width:100%;height:100%;pointer-events:none}
</style>
</head>
<body>
<form id="form1" runat="server">
<div style="min-height:100vh;position:relative;overflow:hidden;display:flex;flex-direction:column;align-items:center;justify-content:space-between;gap:24px;padding:28px 20px 20px;box-sizing:border-box;color:#fff;font-family:'Outfit',sans-serif;background:radial-gradient(ellipse at 12% 90%,#3B1D73 0%,transparent 48%),radial-gradient(ellipse at 90% 10%,#0B4A6B 0%,transparent 46%),#070A1C">
<canvas id="fireworks" aria-hidden="true"></canvas>
<div aria-hidden="true" style="position:absolute;inset:0;pointer-events:none"><i class="anim" style="position:absolute;left:8%;top:16%;width:26px;height:26px;border:2px solid #FFD166;border-radius:50%;animation:float 5s ease-in-out infinite alternate"></i><i class="anim" style="position:absolute;left:27%;top:80%;width:20px;height:20px;border:2px solid #B18CFF;border-radius:4px;animation:float 6s ease-in-out infinite alternate"></i><i class="anim" style="position:absolute;left:70%;top:12%;width:18px;height:18px;border:2px solid #5EEBFF;border-radius:4px;animation:float 4s ease-in-out infinite alternate"></i><i class="anim" style="position:absolute;left:92%;top:58%;width:30px;height:30px;border:2px solid #FF8FB1;border-radius:50%;animation:float 7s ease-in-out infinite alternate"></i><i class="anim" style="position:absolute;left:12%;top:88%;width:12px;height:12px;border:2px solid #5EEBFF;border-radius:50%;animation:float 3s ease-in-out infinite alternate"></i><i class="anim" style="position:absolute;left:65%;top:88%;width:16px;height:16px;border:2px solid #FFD166;border-radius:50%;animation:float 5s ease-in-out infinite alternate"></i><div class="anim" style="position:absolute;left:50%;top:50%;width:620px;height:620px;margin:-310px 0 0 -310px;border-radius:50%;border:1px solid rgba(255,255,255,.09);animation:orbit 22s linear infinite "><i style="position:absolute;left:50%;top:-6px;width:11px;height:11px;border-radius:50%;background:#5EEBFF;box-shadow:0 0 22px 6px #5EEBFF"></i></div></div>
<header style="position:relative;text-align:center;visibility:hidden">
<div style="font-size:30px;font-weight:600;letter-spacing:.5px"><asp:Label ID="lblCompanyName" runat="server" ClientIDMode="Static" /></div>
<div style="font-size:14px;color:#B4BCE0;margin-top:2px"><asp:Label ID="lblCompanyAddress" runat="server" ClientIDMode="Static" /></div>
</header>
<div style="position:relative;width:100%;display:flex;align-items:center;justify-content:center;gap:90px">
<section class="side" aria-label="ERP modules: HR and payroll, accounts, inventory, sales, purchase, reports, school management system" style="display:flex;flex-direction:column;align-items:center;gap:18px">
<div style="text-align:center"><div style="font-size:30px;font-weight:600">Enterprise Resource Planning</div><div style="font-size:16px;color:#B4BCE0">All your departments in one connected system</div></div>
<div style="position:relative;width:540px;height:540px">
<div class="anim" style="position:absolute;inset:0;animation:go 40s linear infinite"><div style="position:absolute;left:60px;top:60px;width:420px;height:420px;box-sizing:border-box;border:1px dashed rgba(255,255,255,.25);border-radius:50%"></div><i style="position:absolute;left:270px;top:270px;width:210px;height:1px;transform-origin:0 0;transform:rotate(-38.57deg);background:linear-gradient(90deg,transparent,#5EEBFF)"></i><i style="position:absolute;left:270px;top:270px;width:210px;height:1px;transform-origin:0 0;transform:rotate(12.86deg);background:linear-gradient(90deg,transparent,#FFD166)"></i><i style="position:absolute;left:270px;top:270px;width:210px;height:1px;transform-origin:0 0;transform:rotate(64.29deg);background:linear-gradient(90deg,transparent,#B18CFF)"></i><i style="position:absolute;left:270px;top:270px;width:210px;height:1px;transform-origin:0 0;transform:rotate(115.71deg);background:linear-gradient(90deg,transparent,#FF8FB1)"></i><i style="position:absolute;left:270px;top:270px;width:210px;height:1px;transform-origin:0 0;transform:rotate(167.14deg);background:linear-gradient(90deg,transparent,#7CF5B5)"></i><i style="position:absolute;left:270px;top:270px;width:210px;height:1px;transform-origin:0 0;transform:rotate(218.57deg);background:linear-gradient(90deg,transparent,#8FB4FF)"></i><i style="position:absolute;left:270px;top:270px;width:210px;height:1px;transform-origin:0 0;transform:rotate(-90deg);background:linear-gradient(90deg,transparent,#FF9F5A)"></i><div style="position:absolute;left:201px;top:10px;width:138px;height:100px"><div class="anim" style="height:100%;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:5px;border-radius:18px;background:#121838;border:1px solid #FF9F5A;box-shadow:0 0 24px #FF9F5A88;font-size:13px;line-height:1.2;text-align:center;color:#fff;animation:back 40s linear infinite"><span style="display:flex;color:#FF9F5A"><svg width="26" height="26" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M2 9l10-5 10 5-10 5zM6 11v5c3 3 9 3 12 0v-5M22 9v6"/></svg></span>School Management<br>System</div></div><div style="position:absolute;left:378px;top:99px;width:112px;height:80px"><div class="anim" style="height:100%;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:6px;border-radius:18px;background:#121838;border:1px solid #5EEBFF;box-shadow:0 0 24px #5EEBFF55;font-size:14px;color:#fff;animation:back 40s linear infinite"><span style="display:flex;color:#5EEBFF"><svg width="26" height="26" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M9 11a4 4 0 1 0 0-8 4 4 0 0 0 0 8zM2 21a7 7 0 0 1 14 0M17 4a3.5 3.5 0 0 1 0 7M18 15a6 6 0 0 1 4 6"/></svg></span>HR &amp; Payroll</div></div><div style="position:absolute;left:419px;top:277px;width:112px;height:80px"><div class="anim" style="height:100%;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:6px;border-radius:18px;background:#121838;border:1px solid #FFD166;box-shadow:0 0 24px #FFD16655;font-size:14px;color:#fff;animation:back 40s linear infinite"><span style="display:flex;color:#FFD166"><svg width="26" height="26" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M3 7h18v13H3zM3 7l13-4v4M16 14h2"/></svg></span>Accounts</div></div><div style="position:absolute;left:305px;top:419px;width:112px;height:80px"><div class="anim" style="height:100%;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:6px;border-radius:18px;background:#121838;border:1px solid #B18CFF;box-shadow:0 0 24px #B18CFF55;font-size:14px;color:#fff;animation:back 40s linear infinite"><span style="display:flex;color:#B18CFF"><svg width="26" height="26" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M3 7l9-4 9 4v10l-9 4-9-4zM3 7l9 4 9-4M12 11v10"/></svg></span>Inventory</div></div><div style="position:absolute;left:123px;top:419px;width:112px;height:80px"><div class="anim" style="height:100%;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:6px;border-radius:18px;background:#121838;border:1px solid #FF8FB1;box-shadow:0 0 24px #FF8FB155;font-size:14px;color:#fff;animation:back 40s linear infinite"><span style="display:flex;color:#FF8FB1"><svg width="26" height="26" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M3 17l6-6 4 4 8-9M15 6h6v6"/></svg></span>Sales</div></div><div style="position:absolute;left:9px;top:277px;width:112px;height:80px"><div class="anim" style="height:100%;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:6px;border-radius:18px;background:#121838;border:1px solid #7CF5B5;box-shadow:0 0 24px #7CF5B555;font-size:14px;color:#fff;animation:back 40s linear infinite"><span style="display:flex;color:#7CF5B5"><svg width="26" height="26" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M3 4h3l2 12h10l3-8H7M9 20h1M17 20h1"/></svg></span>Purchase</div></div><div style="position:absolute;left:50px;top:99px;width:112px;height:80px"><div class="anim" style="height:100%;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:6px;border-radius:18px;background:#121838;border:1px solid #8FB4FF;box-shadow:0 0 24px #8FB4FF55;font-size:14px;color:#fff;animation:back 40s linear infinite"><span style="display:flex;color:#8FB4FF"><svg width="26" height="26" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="M4 21V11M10 21V4M16 21v-7M22 21H2"/></svg></span>Reports</div></div></div>
<div style="position:absolute;left:270px;top:270px;perspective:700px"><div class="anim" style="position:absolute;transform-style:preserve-3d;transform:rotateX(-20deg) rotateY(30deg);animation:hub 14s linear infinite"><i style="position:absolute;left:-60px;top:-60px;width:120px;height:120px;display:flex;align-items:center;justify-content:center;font-style:normal;font-size:36px;font-weight:700;box-sizing:border-box;border:1.5px solid #5EEBFF;background:rgba(34,52,120,.75);transform:rotateY(0deg) translateZ(60px)">ERP</i><i style="position:absolute;left:-60px;top:-60px;width:120px;height:120px;display:flex;align-items:center;justify-content:center;font-style:normal;font-size:36px;font-weight:700;box-sizing:border-box;border:1.5px solid #5EEBFF;background:rgba(34,52,120,.75);transform:rotateY(90deg) translateZ(60px)">ERP</i><i style="position:absolute;left:-60px;top:-60px;width:120px;height:120px;display:flex;align-items:center;justify-content:center;font-style:normal;font-size:36px;font-weight:700;box-sizing:border-box;border:1.5px solid #5EEBFF;background:rgba(34,52,120,.75);transform:rotateY(180deg) translateZ(60px)">ERP</i><i style="position:absolute;left:-60px;top:-60px;width:120px;height:120px;display:flex;align-items:center;justify-content:center;font-style:normal;font-size:36px;font-weight:700;box-sizing:border-box;border:1.5px solid #5EEBFF;background:rgba(34,52,120,.75);transform:rotateY(270deg) translateZ(60px)">ERP</i><i style="position:absolute;left:-60px;top:-60px;width:120px;height:120px;display:flex;align-items:center;justify-content:center;font-style:normal;font-size:36px;font-weight:700;box-sizing:border-box;border:1.5px solid #5EEBFF;background:rgba(34,52,120,.75);transform:rotateX(90deg) translateZ(60px)">ERP</i><i style="position:absolute;left:-60px;top:-60px;width:120px;height:120px;display:flex;align-items:center;justify-content:center;font-style:normal;font-size:36px;font-weight:700;box-sizing:border-box;border:1.5px solid #5EEBFF;background:rgba(34,52,120,.75);transform:rotateX(-90deg) translateZ(60px)">ERP</i></div></div>
</div></section>
<main id="card" style="transition:transform .15s ease-out;position:relative;width:100%;max-width:420px;box-sizing:border-box;padding:36px 34px 30px;border-radius:30px;background:linear-gradient(160deg,rgba(255,255,255,.13),rgba(255,255,255,.04));border:1px solid rgba(255,255,255,.2);backdrop-filter:blur(22px);box-shadow:0 30px 80px rgba(0,0,0,.5);display:flex;flex-direction:column;gap:18px">
<div style="text-align:center"><h1 style="margin:0;font-size:34px;font-weight:600">ERP Login</h1>
<p style="margin:6px 0 4px;color:#B4BCE0;font-weight:300">Sign in to your ERP account</p></div>
<asp:Label ID="lblMessage" runat="server" ClientIDMode="Static" />
<label for="txtUser" style="display:flex;flex-direction:column;gap:7px;font-size:14px">User name
<asp:TextBox ID="txtUser" runat="server" ClientIDMode="Static" CssClass="inp" placeholder="Enter your user name" autocomplete="username" /></label>
<label style="display:flex;flex-direction:column;gap:7px;font-size:14px">Password
<span style="position:relative;display:block"><asp:TextBox ID="txtPass" runat="server" ClientIDMode="Static" TextMode="Password" CssClass="inp" placeholder="Enter your password" autocomplete="current-password" />
<button type="button" id="eye" onclick="togglePw()" style="position:absolute;right:4px;top:4px;height:44px;min-width:60px;border:0;background:transparent;color:#8FF0FF;font:inherit;cursor:pointer">Show</button></span></label>
<div style="display:flex;justify-content:space-between;align-items:center;gap:12px;font-size:14px;min-height:44px">
<label style="display:flex;align-items:center;gap:8px"><input type="checkbox" id="chkRemember" name="chkRemember" <%= RememberChecked %> style="width:18px;height:18px;accent-color:#5EEBFF">Remember me</label>
<a href="#">Forgot password?</a></div>
<asp:Button ID="btnLogin" runat="server" Text="Sign in" OnClick="btnLogin_Click" CssClass="btn" />
</main>
</div>
<footer style="position:relative;font-size:13px;color:#B4BCE0">Powered by Nexa ERP</footer>
</div>
</form>
<script>
function togglePw() {
    var p = document.getElementById('txtPass'), show = p.type === 'password';
    p.type = show ? 'text' : 'password';
    document.getElementById('eye').textContent = show ? 'Hide' : 'Show';
}
(function () {
    if (window.matchMedia('(prefers-reduced-motion: reduce)').matches) return;
    var card = document.getElementById('card');
    card.style.transition = 'transform .15s ease-out';
    document.addEventListener('mousemove', function (e) {
        var x = e.clientX / window.innerWidth - 0.5, y = e.clientY / window.innerHeight - 0.5;
        card.style.transform = 'perspective(900px) rotateX(' + (-y * 10) + 'deg) rotateY(' + (x * 12) + 'deg)';
    });
})();
</script>
<script>
// আতশবাজি (ব্যাকগ্রাউন্ড)
(function () {
    if (window.matchMedia('(prefers-reduced-motion: reduce)').matches) return;
    var cv = document.getElementById('fireworks'), ctx = cv.getContext('2d');
    var colors = ['#5EEBFF', '#B18CFF', '#FFD166', '#FF8FB1', '#7CF5B5', '#8FB4FF'];
    var rockets = [], sparks = [], w, h, last = 0, wait = 0;

    function resize() {
        w = cv.width = cv.clientWidth;
        h = cv.height = cv.clientHeight;
    }
    window.addEventListener('resize', resize);
    resize();

    function launch() {
        rockets.push({
            x: w * (0.05 + Math.random() * 0.9), y: h,
            top: h * (0.08 + Math.random() * 0.5),
            color: colors[Math.floor(Math.random() * colors.length)]
        });
    }

    function explode(r) {
        var power = Math.min(Math.max(w, h) / 220, 8);
        for (var i = 0; i < 90; i++) {
            var a = Math.random() * Math.PI * 2, v = power * (0.25 + Math.random() * 0.75);
            sparks.push({ x: r.x, y: r.y, vx: Math.cos(a) * v, vy: Math.sin(a) * v, life: 1, color: r.color });
        }
    }

    function line(x1, y1, x2, y2, color, width) {
        ctx.strokeStyle = color;
        ctx.lineWidth = width;
        ctx.beginPath();
        ctx.moveTo(x1, y1);
        ctx.lineTo(x2, y2);
        ctx.stroke();
    }

    function frame(t) {
        var k = Math.min((t - last) / 16.7, 3); // সব মনিটরে একই গতি
        last = t;

        // আগের ফ্রেম ধীরে মুছে লেজ তৈরি
        ctx.globalAlpha = 1;
        ctx.globalCompositeOperation = 'destination-out';
        ctx.fillStyle = 'rgba(0,0,0,' + Math.min(0.18 * k, 1) + ')';
        ctx.fillRect(0, 0, w, h);
        ctx.globalCompositeOperation = 'lighter';
        ctx.lineCap = 'round';

        wait -= k;
        if (wait <= 0) { launch(); wait = 25 + Math.random() * 30; } // ছোট সংখ্যা = বেশি বাজি

        for (var i = rockets.length - 1; i >= 0; i--) {
            var r = rockets[i], y = r.y;
            r.y -= h / 65 * k;
            line(r.x, y, r.x, r.y, r.color, 3);
            if (r.y <= r.top) { explode(r); rockets.splice(i, 1); }
        }

        for (var j = sparks.length - 1; j >= 0; j--) {
            var p = sparks[j], x0 = p.x, y0 = p.y;
            p.vx *= Math.pow(0.975, k);
            p.vy = p.vy * Math.pow(0.975, k) + 0.05 * k;
            p.x += p.vx * k;
            p.y += p.vy * k;
            p.life -= 0.012 * k;
            if (p.life <= 0) { sparks.splice(j, 1); continue; }
            ctx.globalAlpha = p.life;
            line(x0, y0, p.x, p.y, p.color, 2.5);
        }
        requestAnimationFrame(frame);
    }
    launch();
    requestAnimationFrame(function (t) { last = t; frame(t); });
})();
</script>
</body>
</html>
