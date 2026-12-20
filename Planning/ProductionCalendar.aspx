<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ProductionCalendar.aspx.cs" Inherits="Nexa_ERP.Planning.ProductionCalendar" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Production Calendar</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.6.0/jquery.min.js"></script>
    <style>
        body { background:#f4f6f9; font-size:14px; }
        .card-header-custom { background:linear-gradient(135deg,#1f4e78,#2c6ca3); color:#fff; font-weight:bold; }
        .hol { background:#fff1f1; }
        .hol-weekly { background:#fbf6dc; }
        .tbl th { background:#1f4e78; color:#fff; position:sticky; top:0; }
        .scroll { max-height:60vh; overflow:auto; }
    </style>
</head>
<body>
<form id="form1" runat="server">
<div class="container-fluid my-4 px-4">
    <div id="alertBox" class="alert d-none"></div>

    <!-- ===== 1. Yearly Calendar ===== -->
    <div class="card shadow-sm mb-4">
        <div class="card-header card-header-custom">Yearly Calendar &ndash; ছুটি ও General Working Hour</div>
        <div class="card-body">
            <div class="row g-2 align-items-end mb-3">
                <div class="col-md-2"><label class="small fw-bold">Year</label>
                    <input type="number" id="year" class="form-control form-control-sm" /></div>
                <div class="col-md-2"><label class="small fw-bold">Month</label>
                    <select id="month" class="form-select form-select-sm" onchange="renderDays()"></select></div>
                <div class="col-md-2"><label class="small fw-bold">General Hour/Day</label>
                    <input type="number" id="genHour" class="form-control form-control-sm" value="8" step="0.5" /></div>
                <div class="col-md-2"><label class="small fw-bold">সাপ্তাহিক ছুটি</label>
                    <select id="weekOff" class="form-select form-select-sm">
                        <option value="4">Friday</option><option value="5">Saturday</option><option value="6">Sunday</option>
                        <option value="0">Monday</option><option value="1">Tuesday</option><option value="2">Wednesday</option><option value="3">Thursday</option>
                    </select></div>
                <div class="col-md-4 d-flex gap-2">
                    <button type="button" class="btn btn-outline-primary btn-sm" onclick="loadYear(true)">Load / Create Year</button>
                    <button type="button" class="btn btn-success btn-sm" onclick="saveYear()">Save Calendar</button>
                </div>
            </div>
            <div class="small text-muted mb-2">
                ছুটির টিক দিলে ঐ দিন কোনো প্রোডাকশন হবে না, Plan এর দিন গণনা সেই দিন বাদ দিয়ে এগোবে। সরকারি ছুটির জন্য
                টিক দিয়ে Type = Govt দিন ও নাম লিখুন। কর্মদিবসে Hour বদলে দিতে পারবেন।
            </div>
            <div class="scroll">
                <table class="table table-sm table-bordered align-middle mb-0 tbl">
                    <thead><tr><th>Date</th><th>Day</th><th>Holiday</th><th>Type</th><th>Remarks</th><th>Working Hour</th></tr></thead>
                    <tbody id="dayBody"></tbody>
                </table>
            </div>
        </div>
    </div>

    <!-- ===== 2. Line wise Hour / OP / HP ===== -->
    <div class="card shadow-sm">
        <div class="card-header card-header-custom">Line Manpower &amp; Hour (তারিখ পরিসরে)</div>
        <div class="card-body">
            <div class="row g-2 align-items-end">
                <div class="col-md-2"><label class="small fw-bold">Line</label><select id="lnLine" class="form-select form-select-sm"></select></div>
                <div class="col-md-2"><label class="small fw-bold">From</label><input type="date" id="lnFrom" class="form-control form-control-sm" /></div>
                <div class="col-md-2"><label class="small fw-bold">To</label><input type="date" id="lnTo" class="form-control form-control-sm" /></div>
                <div class="col-md-1"><label class="small fw-bold">Hour</label><input type="number" id="lnHour" class="form-control form-control-sm" step="0.5" placeholder="General" /></div>
                <div class="col-md-1"><label class="small fw-bold">OP</label><input type="number" id="lnOP" class="form-control form-control-sm" value="0" /></div>
                <div class="col-md-1"><label class="small fw-bold">HP</label><input type="number" id="lnHP" class="form-control form-control-sm" value="0" /></div>
                <div class="col-md-2 form-check ms-2"><input type="checkbox" id="lnDef" class="form-check-input" checked /><label class="form-check-label small">Line এর Default করুন</label></div>
                <div class="col-md-1"><button type="button" class="btn btn-primary btn-sm" onclick="applyLine()">Apply</button></div>
            </div>
            <div class="small text-muted mt-2">ছুটির দিন বাদ দিয়ে পরিসরের সব কর্মদিবসে বসবে। কোনো একটি Plan এর জন্য আলাদা বদলাতে চাইলে Planning ফর্মের দিন-ভিত্তিক টেবিলে বদলান; সেটি শুধু ঐ Plan এ কাজ করবে।</div>
        </div>
    </div>
</div>
</form>

<script>
var DAYS = [];
var MON = ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'];
var DOW = ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'];
function esc(s) { return String(s == null ? '' : s).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;'); }
function pm(m, d, ok) {
    $.ajax({
        type: 'POST', url: 'ProductionCalendar.aspx/' + m, data: JSON.stringify(d || {}), contentType: 'application/json; charset=utf-8', dataType: 'json',
        success: function (r) { ok(r.d); },
        error: function (x) { var t = 'Server error.'; try { t = JSON.parse(x.responseText).Message || t; } catch (e) { } msg(t, false); }
    });
}
function msg(t, ok) { $('#alertBox').attr('class', 'alert alert-' + (ok ? 'success' : 'danger')).text(t); window.scrollTo(0, 0); }

$(function () {
    var h = ''; MON.forEach(function (m, i) { h += '<option value="' + i + '">' + m + '</option>'; });
    $('#month').html(h).val(new Date().getMonth());
    $('#year').val(new Date().getFullYear());
    loadYear(false);
    pm('GetLines', {}, function (r) { var o = ''; r.forEach(function (l) { o += '<option value="' + l.LineId + '">' + esc(l.LineName) + '</option>'; }); $('#lnLine').html(o); });
});

function loadYear(create) {
    var y = parseInt($('#year').val(), 10);
    pm('GetYear', { year: y, generate: !!create, hour: parseFloat($('#genHour').val()) || 8, weekOff: parseInt($('#weekOff').val(), 10) }, function (r) {
        DAYS = r; renderDays();
        if (!r.length) msg('এই বছরের ক্যালেন্ডার তৈরি নেই। "Load / Create Year" চাপুন।', false);
    });
}
function renderDays() {
    var m = parseInt($('#month').val(), 10), h = '';
    DAYS.forEach(function (d, i) {
        var p = d.CalDate.split('-'); if (+p[1] - 1 !== m) return;
        var dt = new Date(Date.UTC(+p[0], +p[1] - 1, +p[2])), dw = dt.getUTCDay();
        var cls = d.IsHoliday ? (d.HolidayType === 'Weekly' ? 'hol-weekly' : 'hol') : '';
        h += '<tr class="' + cls + '" data-i="' + i + '"><td>' + d.CalDate + '</td><td>' + DOW[dw] + '</td>' +
            '<td class="text-center"><input type="checkbox" class="c-hol" ' + (d.IsHoliday ? 'checked' : '') + ' /></td>' +
            '<td><select class="form-select form-select-sm c-type"><option value=""></option>' +
            ['Weekly', 'Govt', 'Other'].map(function (t) { return '<option ' + (d.HolidayType === t ? 'selected' : '') + '>' + t + '</option>'; }).join('') + '</select></td>' +
            '<td><input type="text" class="form-control form-control-sm c-rem" value="' + esc(d.Remarks) + '" /></td>' +
            '<td><input type="number" step="0.5" class="form-control form-control-sm c-hr" value="' + d.WorkHour + '" ' + (d.IsHoliday ? 'disabled' : '') + ' /></td></tr>';
    });
    $('#dayBody').html(h);
}
$(document).on('change input', '#dayBody tr', function () {
    var tr = $(this), d = DAYS[+tr.attr('data-i')];
    d.IsHoliday = tr.find('.c-hol').prop('checked'); d.HolidayType = tr.find('.c-type').val();
    d.Remarks = tr.find('.c-rem').val(); d.WorkHour = parseFloat(tr.find('.c-hr').val()) || 0;
    if (d.IsHoliday && !d.HolidayType) { d.HolidayType = 'Govt'; tr.find('.c-type').val('Govt'); }
    tr.find('.c-hr').prop('disabled', d.IsHoliday);
    tr.attr('class', d.IsHoliday ? (d.HolidayType === 'Weekly' ? 'hol-weekly' : 'hol') : '');
});
function saveYear() {
    if (!DAYS.length) { msg('আগে বছর Load/Create করুন।', false); return; }
    pm('SaveYear', { days: DAYS }, function (r) { msg(r, true); });
}
function applyLine() {
    pm('ApplyLine', {
        lineId: parseInt($('#lnLine').val(), 10) || 0, from: $('#lnFrom').val(), to: $('#lnTo').val(),
        hour: $('#lnHour').val() === '' ? null : parseFloat($('#lnHour').val()), op: parseInt($('#lnOP').val(), 10) || 0, hp: parseInt($('#lnHP').val(), 10) || 0,
        setDefault: $('#lnDef').prop('checked')
    }, function (r) { msg(r, true); });
}
</script>
</body>
</html>
