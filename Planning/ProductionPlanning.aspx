<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ProductionPlanning.aspx.cs" Inherits="Nexa_ERP.Planning.ProductionPlanning" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Sewing Planning Board</title>
    <!-- Bootstrap 5 CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <!-- Select2 CSS -->
    <link href="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/css/select2.min.css" rel="stylesheet" />
    <!-- Select2 Bootstrap 5 Theme -->
    <link href="https://cdn.jsdelivr.net/npm/select2-bootstrap-5-theme@1.3.0/dist/select2-bootstrap-5-theme.min.css" rel="stylesheet" />
    <!-- jQuery (must load before Select2 JS) -->
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.6.0/jquery.min.js"></script>
    <!-- Select2 JS -->
    <script src="https://cdn.jsdelivr.net/npm/select2@4.1.0-rc.0/dist/js/select2.min.js"></script>
    <style>
        body {
            background-color: #f4f6f9;
            font-size: 14px;
        }
        /* ================= CARD / HEADER ================= */
        .card-header-custom 
        {
            background: linear-gradient(135deg, #1f4e78 0%, #2c6ca3 100%);
            color: #fff;
            font-weight: bold;
            letter-spacing: 0.3px;
        }
        .card 
        {
            border: none;
            border-radius: 10px;
            overflow: hidden;
        }
        .card-body 
        {
            background-color: #ffffff;
        }
        /* ================= TABLE / GRID ================= */
        .table-dark-custom 
        {
            background-color: #1f4e78;
            color: white;
        }
        .grid 
        {
            width: 100%;
            background: white;
            border: 1px solid #dee2e6;
            border-radius: 6px;
            overflow: hidden;
        }
        .grid th 
        {
            background-color: #1f4e78;
            color: white;
            padding: 10px;
        }
        .grid td 
        {
            padding: 8px;
            border-bottom: 1px solid #eef0f2;
            vertical-align: middle;
        }

        /* ================= PANEL SWITCH ================= */
        .panel { display: none; }
        .panel.active { display: block; }

        /* ================= LIST TOOLBAR ================= */
        .list-toolbar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 18px;
        }
        .list-title {
            font-size: 1.3rem;
            font-weight: 700;
            color: #1f4e78;
        }

        /* ================= FIELDSET / SECTION CARDS ================= */
        fieldset.section-box {
            background-color: #fbfcfe;
            border: 1px solid #e1e6ec !important;
            border-radius: 10px !important;
            padding: 18px 20px !important;
            margin-bottom: 22px !important;
            box-shadow: 0 1px 3px rgba(0, 0, 0, 0.04);
        }
        fieldset.section-box legend {
            background-color: #eaf2fa;
            padding: 4px 14px !important;
            border-radius: 20px;
            color: #1f4e78 !important;
            font-size: 0.95rem !important;
            width: auto;
        }

        .form-label.small.fw-bold {
            font-size: 0.78rem;
            text-transform: uppercase;
            letter-spacing: 0.3px;
            color: #495057;
        }

        /* ================= ENTRY ROW (process / material tables) ================= */
        .entry-row {
            background: linear-gradient(180deg, #f7fafd 0%, #eef3f9 100%);
            border: 1px solid #dbe6f2;
            border-radius: 10px;
            padding: 16px 14px 12px 14px;
            margin-bottom: 14px;
            box-shadow: 0 1px 3px rgba(31, 78, 120, 0.06);
        }

        /* ================= SUMMARY BOX ================= */
        .summary-box .input-group-text {
            background-color: #eef2f7;
            color: #1f4e78;
        }
        .summary-box .input-group-text.grand-total {
            background-color: #1f4e78 !important;
            color: #fff !important;
        }
        .summary-box .form-control {
            font-weight: 600;
        }

        /* Select2 -> rounded modern textbox look */
        .select2-container--bootstrap-5 .select2-selection {
            border-radius: 0.375rem !important;
            min-height: calc(1.5em + 0.5rem + 2px);
            padding: 0.25rem 0.5rem;
            font-size: 0.875rem;
            border: 1px solid #ced4da;
            background-image: none !important;
        }
        .select2-container--bootstrap-5 .select2-dropdown {
            border-radius: 0.5rem !important;
            box-shadow: 0 0.5rem 1rem rgba(0, 0, 0, 0.15);
            border: 1px solid #86b7fe;
            padding: 6px;
        }

        /* ================= ACTION BUTTONS FOOTER ================= */
        .form-footer-actions {
            border-top: 1px solid #e9ecef;
            padding-top: 16px;
            margin-top: 8px;
        }

        /* ================= VALIDATION ================= */
        .field-error {
            border-color: #dc3545 !important;
            background-color: #fff5f5 !important;
        }
        .field-error + .select2-container .select2-selection {
            border-color: #dc3545 !important;
        }
        .error-message {
            color: #dc3545;
            font-size: 12px;
            margin-top: 4px;
            display: none;
        }
        .error-message.show { display: block; }

        .required-mark { color: #dc3545; margin-left: 3px; }

        .badge-success { background-color: #16a34a; }
        .badge-warning { background-color: #eab308; color: #000; }
        .badge-partial { background-color: #0ea5e9; }

        .empty-state {
            text-align: center;
            padding: 30px;
            color: #6c757d;
        }

        /* ================= GANTT CHART ================= */
        .gantt-wrap {
            overflow: auto;
            border: 1px solid #cfd8e3;
            border-radius: 8px;
            background: #fff;
            max-height: 72vh;
        }
        .g-head, .g-row { display: flex; }
        .g-head { position: sticky; top: 0; z-index: 6; background: #1f4e78; color: #fff; }
        .g-corner, .g-label {
            width: 150px; min-width: 150px;
            position: sticky; left: 0; z-index: 5;
            border-right: 2px solid #1f4e78;
            padding: 0 8px;
            display: flex; flex-direction: column; justify-content: center;
            font-weight: 600; font-size: 12px;
            background: #fff;
        }
        .g-corner { background: #1f4e78; color: #fff; align-items: center; font-size: 13px; }
        .g-label small { font-weight: 400; color: #6c757d; font-size: 10px; }
        .g-months { display: flex; height: 22px; border-bottom: 1px solid rgba(255,255,255,.25); }
        .g-month { text-align: left; padding-left: 6px; font-size: 12px; font-weight: 600; border-left: 1px solid rgba(255,255,255,.35); overflow: hidden; white-space: nowrap; }
        .g-days { display: flex; height: 36px; }
        .g-day { width: 28px; min-width: 28px; text-align: center; font-size: 10px; line-height: 1.15; padding-top: 3px; border-left: 1px solid rgba(255,255,255,.18); }
        .g-day.fri { background: #e6dca0; color: #000; }
        .g-day.today { background: #16a34a; color: #fff; font-weight: 700; }
        .g-row { height: 34px; border-bottom: 1px solid #e5e9ef; }
        .g-track { position: relative; height: 34px; }
        .g-fri { position: absolute; top: 0; bottom: 0; background: #fbf6dc; }
        .g-todayline { position: absolute; top: 0; bottom: 0; width: 2px; background: #16a34a; opacity: .7; z-index: 1; }
        .g-bar {
            position: absolute; top: 4px; height: 26px; z-index: 2;
            border-radius: 4px; border: 1px solid rgba(0,0,0,.45);
            font-size: 11px; line-height: 24px; padding: 0 6px;
            white-space: nowrap; overflow: hidden; text-overflow: ellipsis;
            cursor: pointer; color: #000;
        }
        .g-bar:hover { filter: brightness(.93); box-shadow: 0 2px 6px rgba(0,0,0,.25); }
        .g-bar.risk-ok    { background: #90ee90; }
        .g-bar.risk-tight { background: #ffa500; }
        .g-bar.risk-late  { background: #ff0000; color: #fff; }
        .g-bar.st-1 { border-style: dashed; border-width: 2px; }
        .g-bar.st-4 { box-shadow: inset 0 0 0 2px #1f4e78; }
        .legend-dot { display: inline-block; width: 14px; height: 14px; border-radius: 3px; border: 1px solid rgba(0,0,0,.4); vertical-align: middle; margin-right: 4px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container-fluid my-4 px-4">

            <!-- ================= 1. LIST PANEL ================= -->
            <div id="pnlList" class="panel active">
                <div class="list-toolbar">
                    <div class="list-title">Sewing Plan &ndash; Order List</div>
                    <div class="d-flex align-items-center gap-2">
                        <label class="form-label mb-0 small fw-bold">Filter Status:</label>
                        <select id="statusFilter" class="form-select form-select-sm" style="width: 160px;" onchange="filterOrders()">
                            <option value="all">All Orders</option>
                            <option value="not-planned">Not Planned</option>
                            <option value="partial">Partially Planned</option>
                            <option value="planned">Planned</option>
                        </select>
                        <a href="ProductionCalendar.aspx" class="btn btn-outline-secondary btn-sm">Production Calendar</a>
                        <button type="button" class="btn btn-outline-primary btn-sm" onclick="showPanel('pnlGantt')">Sewing Line Gantt</button>
                        <button type="button" class="btn btn-success btn-sm" onclick="addNewPlan()">+ Add New Plan</button>
                    </div>
                </div>

                <div id="listAlert" class="alert d-none" role="alert"></div>

                <div class="table-responsive">
                    <table class="grid table table-bordered table-sm mb-0 text-center align-middle">
                        <thead>
                            <tr>
                                <th>Sales Order</th>
                                <th>Buyer</th>
                                <th>Product</th>
                                <th>Order Qty</th>
                                <th>Planned Qty</th>
                                <th>Delivery Date</th>
                                <th>Plan Status</th>
                                <th>Action</th>
                            </tr>
                        </thead>
                        <tbody id="orderTableBody">
                            <tr><td colspan="8" class="empty-state">Loading...</td></tr>
                        </tbody>
                    </table>
                </div>
            </div>

            <!-- ================= 1B. GANTT PANEL ================= -->
            <div id="pnlGantt" class="panel">
                <div class="list-toolbar flex-wrap gap-2">
                    <div class="list-title">Line-wise Sewing Plan (Gantt)</div>
                    <button type="button" class="btn btn-light border btn-sm fw-bold" onclick="showPanel('pnlList')">&larr; Back to List</button>
                </div>

                <div class="card shadow-sm mb-3">
                    <div class="card-body py-3">
                        <div class="row g-2 align-items-end">
                            <div class="col-md-2">
                                <label class="form-label small fw-bold mb-1">From Date</label>
                                <input type="date" id="ganttFrom" class="form-control form-control-sm" onchange="loadGantt()" />
                            </div>
                            <div class="col-md-2">
                                <label class="form-label small fw-bold mb-1">Range</label>
                                <select id="ganttDays" class="form-select form-select-sm" onchange="loadGantt()">
                                    <option value="30">30 days</option>
                                    <option value="45">45 days</option>
                                    <option value="60" selected>60 days</option>
                                    <option value="90">90 days</option>
                                </select>
                            </div>
                            <div class="col-md-3">
                                <label class="form-label small fw-bold mb-1">Buyer</label>
                                <select id="ganttBuyer" class="form-select form-select-sm searchable-dropdown" onchange="loadGantt()"></select>
                            </div>
                            <div class="col-md-3">
                                <label class="form-label small fw-bold mb-1">Floor / Unit</label>
                                <select id="ganttFloor" class="form-select form-select-sm searchable-dropdown" onchange="loadGantt()"></select>
                            </div>
                            <div class="col-md-2 d-flex gap-1">
                                <button type="button" class="btn btn-outline-secondary btn-sm" onclick="shiftGantt(-15)">&laquo; 15d</button>
                                <button type="button" class="btn btn-outline-secondary btn-sm" onclick="shiftGantt(0)">Today</button>
                                <button type="button" class="btn btn-outline-secondary btn-sm" onclick="shiftGantt(15)">15d &raquo;</button>
                            </div>
                        </div>
                        <div class="small mt-3 text-muted">
                            <span class="legend-dot" style="background:#90ee90"></span>On time (4+ days before delivery)
                            &nbsp;&nbsp;<span class="legend-dot" style="background:#ffa500"></span>Tight (within 3 days of delivery)
                            &nbsp;&nbsp;<span class="legend-dot" style="background:#ff0000"></span>Late (ends after delivery date)
                            &nbsp;&nbsp;<span class="legend-dot" style="background:#fff;border:2px dashed #555"></span>Draft
                            &nbsp;&nbsp;<span class="legend-dot" style="background:#fbf6dc"></span>Friday (off day)
                            &nbsp;&nbsp;|&nbsp; Click any bar to open the plan.
                        </div>
                    </div>
                </div>

                <div id="ganttAlert" class="alert d-none" role="alert"></div>
                <div id="ganttSummary" class="small text-muted mb-1"></div>
                <div class="gantt-wrap" id="ganttWrap"></div>
            </div>

            <!-- ================= 2. FORM PANEL ================= -->
            <div id="pnlForm" class="panel">
                <div class="container" style="max-width: 1140px;">
                <div class="card shadow-sm">
                    <div class="card-header card-header-custom text-center py-2 d-flex justify-content-between align-items-center">
                        <span>Sewing Plan Form &nbsp;<span id="planStatusBadge" class="badge bg-secondary">New</span></span>
                        <button type="button" class="btn btn-light btn-sm text-dark fw-bold" onclick="backFromForm()">&larr; Back</button>
                    </div>
                    <div class="card-body p-4">

                        <div id="formAlert" class="alert d-none" role="alert"></div>

                        <input type="hidden" id="formPoId" value="0" />
                        <input type="hidden" id="formPlanId" value="0" />

                        <!-- Existing plans of this order -->
                        <div id="orderPlansBar" class="mb-3 d-flex flex-wrap gap-2 align-items-center"></div>

                        <!-- ============ SECTION 1: HEADER INFO ============ -->
                        <fieldset class="section-box">
                            <legend>Plan Header Info</legend>
                            <div class="row g-3">
                                <div class="col-md-3">
                                    <label class="form-label fw-bold">Plan No.</label>
                                    <input type="text" id="formPlanNo" class="form-control form-control-sm" placeholder="Auto Generated" readonly style="background:#f8fafc;">
                                </div>
                                <div class="col-md-3">
                                    <label class="form-label fw-bold">Plan Date <span class="required-mark">*</span></label>
                                    <input type="date" id="currentDate" class="form-control form-control-sm" data-required="true">
                                    <span class="error-message">Plan Date is required.</span>
                                </div>
                                <div class="col-md-3">
                                    <label class="form-label fw-bold">Sales Order</label>
                                    <input type="text" id="formSO" class="form-control form-control-sm" placeholder="SO Number" readonly style="background:#f8fafc;">
                                </div>
                                <div class="col-md-3">
                                    <label class="form-label fw-bold">Priority</label>
                                    <select id="formPriority" class="form-select form-select-sm searchable-dropdown">
                                        <option value="normal">Normal</option>
                                        <option value="high">High</option>
                                        <option value="urgent">Urgent</option>
                                    </select>
                                </div>

                                <div class="col-md-3">
                                    <label class="form-label fw-bold">Buyer <span class="required-mark">*</span></label>
                                    <input type="text" id="formBuyer" class="form-control form-control-sm" placeholder="From order" readonly style="background:#f8fafc;" data-required="true">
                                    <span class="error-message">Buyer is required.</span>
                                </div>
                                <div class="col-md-3">
                                    <label class="form-label fw-bold">Product <span class="required-mark">*</span></label>
                                    <input type="text" id="formProduct" class="form-control form-control-sm" placeholder="From order" readonly style="background:#f8fafc;" data-required="true">
                                    <span class="error-message">Product is required.</span>
                                </div>
                                <div class="col-md-3">
                                    <label class="form-label fw-bold">Delivery Date <span class="required-mark">*</span></label>
                                    <input type="date" id="formDeliveryDate" class="form-control form-control-sm" readonly style="background:#f8fafc;" data-required="true">
                                    <span class="error-message">Delivery Date is required.</span>
                                </div>
                                <div class="col-md-3">
                                    <label class="form-label fw-bold">Sewing Line <span class="required-mark">*</span></label>
                                    <select id="formLine" class="form-select form-select-sm searchable-dropdown" data-required="true"></select>
                                    <span class="error-message">Sewing Line is required.</span>
                                </div>

                                <div class="col-md-3">
                                    <label class="form-label fw-bold">Order Qty <span class="required-mark">*</span></label>
                                    <input type="number" id="formOrderQty" class="form-control form-control-sm" placeholder="0" min="1" readonly style="background:#f8fafc;" data-required="true">
                                    <span class="error-message">Order Qty must be greater than 0.</span>
                                </div>
                                <div class="col-md-3">
                                    <label class="form-label fw-bold">Planned Qty <span class="required-mark">*</span> <span id="remainInfo" class="text-muted fw-normal small"></span></label>
                                    <input type="number" id="formPlannedQty" class="form-control form-control-sm" placeholder="0" min="1" data-required="true">
                                    <span class="error-message" id="plannedQtyErr">Planned Qty must be greater than 0.</span>
                                </div>
                                <div class="col-md-3">
                                    <label class="form-label fw-bold">Sewing Start Date <span class="required-mark">*</span></label>
                                    <input type="date" id="formStartDate" class="form-control form-control-sm" data-required="true">
                                    <span class="error-message">Start Date is required.</span>
                                </div>
                                <div class="col-md-3">
                                    <label class="form-label fw-bold">Sewing End Date <span class="small fw-normal text-muted">(auto)</span></label>
                                    <input type="date" id="formEndDate" class="form-control form-control-sm" readonly style="background:#f8fafc;" data-required="true">
                                    <span class="error-message">End Date is calculated from SMV, OP/HP, hours and efficiency. Fill those fields.</span>
                                </div>

                                <!-- ===== SMV / Manpower / Learning Curve ===== -->
                                <div class="col-md-2">
                                    <label class="form-label fw-bold">SMV <span class="required-mark">*</span></label>
                                    <input type="number" id="formSMV" class="form-control form-control-sm calc-in" step="0.01" min="0" placeholder="0.00" data-required="true">
                                    <span class="error-message">SMV is required.</span>
                                </div>
                                <div class="col-md-2">
                                    <label class="form-label fw-bold">OP <span class="required-mark">*</span></label>
                                    <input type="number" id="formOP" class="form-control form-control-sm calc-in" min="0" placeholder="Operator" data-required="true">
                                    <span class="error-message">OP is required.</span>
                                </div>
                                <div class="col-md-2">
                                    <label class="form-label fw-bold">HP</label>
                                    <input type="number" id="formHP" class="form-control form-control-sm calc-in" min="0" placeholder="Helper">
                                </div>
                                <div class="col-md-2">
                                    <label class="form-label fw-bold">Start Eff %</label>
                                    <input type="number" id="formStartEff" class="form-control form-control-sm calc-in" value="40" step="0.5" min="1">
                                </div>
                                <div class="col-md-2">
                                    <label class="form-label fw-bold">Daily Increase %</label>
                                    <input type="number" id="formEffStep" class="form-control form-control-sm calc-in" value="5" step="0.5" min="0">
                                </div>
                                <div class="col-md-2">
                                    <label class="form-label fw-bold">Target Eff %</label>
                                    <input type="number" id="formTargetEff" class="form-control form-control-sm calc-in" value="65" step="0.5" min="1">
                                </div>

                                <div class="col-12">
                                    <div id="schedHint" class="small text-muted"></div>
                                </div>
                            </div>
                        </fieldset>

                        <!-- ============ SECTION 1B: DAY-WISE PLAN (LEARNING CURVE) ============ -->
                        <fieldset class="section-box">
                            <legend>Day-wise Sewing Plan (Learning Curve)</legend>
                            <div class="small text-muted mb-2">
                                Efficiency প্রতিদিন Start Eff থেকে বাড়তে বাড়তে Target Eff এ পৌঁছায়। ক্যালেন্ডারের ছুটির দিন বাদ যায়।
                                কোনো দিনের Hour / OP / HP বদলালে তা <b>শুধু এই Plan</b> এ কাজ করবে এবং বাকি দিনগুলো নিজে থেকে নতুন করে হিসাব হবে (হলুদ সারি = হাতে বদলানো)।
                            </div>
                            <div class="table-responsive">
                                <table class="table table-bordered table-sm text-center align-middle mb-0">
                                    <thead class="table-dark-custom">
                                        <tr><th>#</th><th>Date</th><th>Hour</th><th>OP</th><th>HP</th><th>Eff %</th><th>Capacity</th><th>Plan Qty</th></tr>
                                    </thead>
                                    <tbody id="dayBody">
                                        <tr><td colspan="8" class="text-muted py-3">Line, Qty, SMV, OP/HP ও Start Date দিন।</td></tr>
                                    </tbody>
                                </table>
                            </div>
                        </fieldset>

                        <!-- ============ SECTION 2: CUTTING & FINISHING (AUTO PLAN) ============ -->
                        <fieldset class="section-box">
                            <legend>Cutting &amp; Finishing (Auto Plan)</legend>
                            <div class="small text-muted mb-2">
                                এই পেজে শুধু <b>Sewing</b> প্ল্যান করা হয়। Cutting ও Finishing Sewing প্ল্যানের তারিখ ও পরিমাণ থেকে
                                স্বয়ংক্রিয়ভাবে হিসাব হয়; এখানে হাতে কিছু লিখতে হয় না। Sewing-এর তারিখ বদলালে নিচের হিসাব নিজে থেকে বদলে যায়।
                            </div>
                            <div class="table-responsive">
                                <table class="table table-bordered table-sm text-center align-middle mb-0">
                                    <thead class="table-dark-custom">
                                        <tr><th>Stage</th><th>Start</th><th>End</th><th>Qty</th><th>How it is calculated</th></tr>
                                    </thead>
                                    <tbody id="autoBody">
                                        <tr><td colspan="5" class="text-muted py-3">Select Line, Planned Qty, Start and End date to see the automatic Cutting and Finishing plan.</td></tr>
                                    </tbody>
                                </table>
                            </div>
                        </fieldset>

                        <!-- ============ SECTION 3: MATERIAL STATUS ============ -->
                        <fieldset class="section-box">
                            <legend>Material Status</legend>
                            <div class="table-responsive">
                                <table class="table table-bordered table-sm text-center align-middle mb-0">
                                    <thead class="table-dark-custom">
                                        <tr><th>Required Qty</th><th>Available</th><th>Shortage</th><th>Status</th></tr>
                                    </thead>
                                    <tbody>
                                        <tr>
                                            <td><input type="number" id="matRequired" class="form-control form-control-sm text-center" placeholder="0" oninput="calcShortage()"></td>
                                            <td><input type="number" id="matAvailable" class="form-control form-control-sm text-center" placeholder="0" oninput="calcShortage()"></td>
                                            <td><input type="number" id="matShortage" class="form-control form-control-sm text-center" placeholder="0" readonly style="color:#dc3545;"></td>
                                            <td>
                                                <select id="matStatus" class="form-select form-select-sm">
                                                    <option>Pending</option>
                                                    <option>Partial</option>
                                                    <option>Available</option>
                                                </select>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>

                            <div class="row justify-content-end mt-3">
                                <div class="col-md-6">
                                    <label class="form-label fw-bold">Remarks</label>
                                    <textarea id="formRemarks" class="form-control form-control-sm" rows="3" placeholder="Enter any additional notes..."></textarea>
                                </div>
                            </div>
                        </fieldset>

                        <!-- Bottom Action Buttons -->
                        <div class="d-flex gap-2 form-footer-actions flex-wrap">
                            <button type="button" id="btnSave" class="btn btn-secondary px-4" onclick="handleAction('save')">Save</button>
                            <button type="button" id="btnSubmit" class="btn btn-primary px-4" onclick="handleAction('submit')">Submit</button>
                            <button type="button" id="btnApprove" class="btn btn-success px-4" onclick="handleAction('approve')">Approve</button>
                            <button type="button" id="btnCreate" class="btn btn-dark px-4" onclick="handleAction('create')">Create Production</button>
                            <button type="button" id="btnCancel" class="btn btn-outline-danger px-4 ms-auto" onclick="handleAction('cancel')">Cancel Plan</button>
                        </div>

                    </div>
                </div>
                </div>
            </div>

        </div>
    </form>

    <script type="text/javascript">
// =====================================================================
// GLOBAL STATE
// =====================================================================
var DAYW = 28;                                   // Gantt: এক দিনের প্রস্থ (px)
var LK = { buyers: [], floors: [], lines: [] };  // ডাটাবেস থেকে আসা Lookup
var ordersCache = [];
var currentOrder = null;
var currentPlans = [];
var currentPlan = { planId: 0, statusId: 0 };
var lastPanel = 'pnlList';
var loadingForm = false;
var dayRows = [];        // সার্ভার থেকে আসা দিন-ভিত্তিক হিসাব (Learning Curve)
var manual = {};         // { 'yyyy-mm-dd': {h, o, p} } শুধু এই Plan এর হাতে বদলানো দিন
var pvTimer = null;
var STATUS_TEXT = { 0: 'New', 1: 'Draft', 2: 'Submitted', 3: 'Approved', 4: 'In Production', 5: 'Cancelled' };
var STATUS_CLS = { 0: 'bg-secondary', 1: 'bg-secondary', 2: 'bg-warning text-dark', 3: 'bg-success', 4: 'bg-primary', 5: 'bg-danger' };

// =====================================================================
// AUTO PLAN সেটিং: Cutting ও Finishing কীভাবে Sewing প্ল্যান থেকে হিসাব হবে।
// সংখ্যাগুলো কর্মদিবসে (শুক্রবার বন্ধ ধরে)। কারখানার নিয়ম অনুযায়ী শুধু এই সংখ্যাগুলো বদলান।
// =====================================================================
var AUTO = {
    CUT_LEAD_DAYS: 3,          // Cutting শুরু হয় Sewing শুরুর এত কর্মদিন আগে
    CUT_END_BEFORE_SEW_END: 2, // Cutting শেষ হয় Sewing শেষের এত কর্মদিন আগে
    FIN_START_LAG_DAYS: 1,     // Finishing শুরু হয় Sewing শুরুর এত কর্মদিন পরে
    FIN_END_LAG_DAYS: 2,       // Finishing শেষ হয় Sewing শেষের এত কর্মদিন পরে
    CUT_EXTRA_PCT: 0           // Cutting Qty = Planned Qty এর চেয়ে এত % বেশি (অতিরিক্ত/অপচয় ধরতে)
};

// =====================================================================
// SMALL HELPERS
// =====================================================================
function esc(s) {
    return String(s === null || s === undefined ? '' : s)
        .replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;').replace(/'/g, '&#39;');
}
function pad(n) { return (n < 10 ? '0' : '') + n; }
function num(n) { return Number(n || 0).toLocaleString(); }
function dayNum(s) { var p = s.split('-'); return Date.UTC(+p[0], +p[1] - 1, +p[2]) / 86400000; }
function dayStr(d) {
    var dt = new Date(d * 86400000);
    return dt.getUTCFullYear() + '-' + pad(dt.getUTCMonth() + 1) + '-' + pad(dt.getUTCDate());
}
function todayStr() {
    var t = new Date();
    return t.getFullYear() + '-' + pad(t.getMonth() + 1) + '-' + pad(t.getDate());
}
var MON = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
var DOW = ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'];
function fmtDate(s) {
    if (!s) return '';
    var p = s.split('-');
    return p[2] + ' ' + MON[+p[1] - 1] + ' ' + p[0];
}

// Page Method কল (ASP.NET static [WebMethod])
function pm(method, data, ok, fail) {
    $.ajax({
        type: 'POST',
        url: 'ProductionPlanning.aspx/' + method,
        data: JSON.stringify(data || {}),
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) { ok(r.d); },
        error: function (x) {
            var m = 'Server error. Please try again.';
            try { m = JSON.parse(x.responseText).Message || m; } catch (e) { }
            if (fail) { fail(m); } else { alert(m); }
        }
    });
}

// =====================================================================
// PANEL (List / Gantt / Form) SWITCHING
// =====================================================================
function showPanel(panelId) {
    var cur = document.querySelector('.panel.active');
    if (panelId === 'pnlForm' && cur && cur.id !== 'pnlForm') { lastPanel = cur.id; }

    document.querySelectorAll('.panel').forEach(function (p) {
        p.classList.remove('active');
    });
    var el = document.getElementById(panelId);
    if (el) { el.classList.add('active'); }
    window.scrollTo(0, 0);

    if (panelId === 'pnlList') { loadOrders(); }
    if (panelId === 'pnlGantt') { loadGantt(); }
}

function backFromForm() { showPanel(lastPanel || 'pnlList'); }

$(document).ready(function () {
    $('.searchable-dropdown').select2({
        theme: 'bootstrap-5',
        width: '100%'
    });
    document.getElementById('currentDate').valueAsDate = new Date();

    // Gantt শুরু হবে আজ থেকে ৩ দিন আগে
    $('#ganttFrom').val(dayStr(dayNum(todayStr()) - 3));

    $('#formLine').on('change', onLineChange);
    // Qty, Start Date, SMV, OP, HP, Efficiency বদলালে দিন-ভিত্তিক হিসাব নতুন করে হবে
    $('#formPlannedQty, #formStartDate, .calc-in').on('input change', function () {
        if (loadingForm) return;
        clearTimeout(pvTimer);
        pvTimer = setTimeout(previewDays, 350);
    });
    // দিন-ভিত্তিক টেবিলে Hour / OP / HP হাতে বদলালে (শুধু এই Plan এর জন্য)
    $(document).on('change', '.d-in', function () {
        var tr = $(this).closest('tr'), d = tr.attr('data-d');
        manual[d] = {
            h: parseFloat(tr.find('.d-h').val()) || 0,
            o: parseInt(tr.find('.d-o').val(), 10) || 0,
            p: parseInt(tr.find('.d-p').val(), 10) || 0
        };
        previewDays();
    });
    $(document).on('click', '.g-bar', function () {
        openPlanForm(parseInt($(this).attr('data-po'), 10), parseInt($(this).attr('data-plan'), 10));
    });
    $(document).on('click', '.btn-cancel-plan', function () {
        cancelOrderPlans(parseInt($(this).attr('data-po'), 10), $(this).attr('data-so'));
    });

    loadLookups(true);
    loadOrders();
});

// =====================================================================
// LOOKUPS (Buyer / Floor / Line  -> Database)
// =====================================================================
function fillSelect(sel, items, valKey, txtFn, firstVal, firstText) {
    var h = '<option value="' + firstVal + '">' + esc(firstText) + '</option>';
    items.forEach(function (it) { h += '<option value="' + esc(it[valKey]) + '">' + esc(txtFn(it)) + '</option>'; });
    $(sel).html(h);
}

function loadLookups(first) {
    pm('GetLookups', {}, function (r) {
        LK = r;
        if (first) {
            fillSelect('#ganttBuyer', LK.buyers, 'BuyerID', function (b) { return b.BuyerName; }, 0, 'All Buyers');
            fillSelect('#ganttFloor', LK.floors, 'FloorId', function (f) { return f.FloorName; }, 0, 'All Floors');
        }
        var keep = $('#formLine').val();
        fillSelect('#formLine', LK.lines, 'LineId',
            function (l) { return l.LineName + (l.FloorName ? ' (' + l.FloorName + ')' : ''); }, '', '-- Select Line --');
        $('#formLine').val(keep || '').trigger('change.select2');
    }, function (m) { showAlert('listAlert', m, 'danger'); });
}

function lineById(id) {
    for (var i = 0; i < LK.lines.length; i++) { if (String(LK.lines[i].LineId) === String(id)) return LK.lines[i]; }
    return null;
}

// =====================================================================
// ORDER LIST
// =====================================================================
function loadOrders() {
    pm('GetOrders', {}, function (rows) {
        ordersCache = rows || [];
        renderOrders();
    }, function (m) { showAlert('listAlert', m, 'danger'); });
}

function renderOrders() {
    var h = '';
    if (!ordersCache.length) {
        h = '<tr><td colspan="8" class="empty-state">No orders available.</td></tr>';
    }
    ordersCache.forEach(function (o) {
        var rem = o.POQty - o.PlannedQty;
        var badge = o.PlanStatus === 'planned' ? '<span class="badge badge-success">Planned</span>'
            : o.PlanStatus === 'partial' ? '<span class="badge badge-partial">Partially Planned</span>'
                : '<span class="badge badge-warning">Not Planned</span>';
        var btns = '';
        if (rem > 0) {
            btns += '<button type="button" class="btn btn-primary btn-sm me-1" onclick="openPlanForm(' + o.POID + ', 0)">Add Plan</button>';
        }
        if (o.PlanCount > 0) {
            btns += '<button type="button" class="btn btn-info btn-sm text-white me-1" onclick="openPlanForm(' + o.POID + ', ' + o.FirstPlanId + ')">View Plan' +
                (o.PlanCount > 1 ? 's (' + o.PlanCount + ')' : '') + '</button>';
            btns += '<button type="button" class="btn btn-danger btn-sm btn-cancel-plan" data-po="' + o.POID + '" data-so="' + esc(o.PONo) + '">Cancel Plan</button>';
        }
        h += '<tr class="order-row ' + o.PlanStatus + '">' +
            '<td>' + esc(o.PONo) + '</td>' +
            '<td>' + esc(o.BuyerName) + '</td>' +
            '<td>' + esc(o.Product) + '</td>' +
            '<td>' + num(o.POQty) + '</td>' +
            '<td>' + num(o.PlannedQty) + '</td>' +
            '<td>' + fmtDate(o.DeliveryDate) + '</td>' +
            '<td>' + badge + '</td>' +
            '<td>' + btns + '</td></tr>';
    });
    document.getElementById('orderTableBody').innerHTML = h;
    filterOrders();
}

// Filter Orders
function filterOrders() {
    var filterValue = document.getElementById('statusFilter').value;
    var rows = document.querySelectorAll('.order-row');

    rows.forEach(function (row) {
        if (filterValue === 'all' || row.classList.contains(filterValue)) {
            row.style.display = 'table-row';
        } else {
            row.style.display = 'none';
        }
    });
}

function addNewPlan() {
    document.getElementById('statusFilter').value = 'not-planned';
    filterOrders();
    showAlert('listAlert', "Select an order from the list and click 'Add Plan'.", 'success');
}

// Order এর সব Plan Cancel (confirmation সহ)
function cancelOrderPlans(poId, soNumber) {
    if (!confirm('Cancel all plans of order ' + soNumber + '?')) return;
    pm('CancelOrderPlans', { poId: poId }, function (r) {
        showAlert('listAlert', r.message, r.code === 0 ? 'success' : 'danger');
        loadOrders();
        loadLookups(false);
    }, function (m) { showAlert('listAlert', m, 'danger'); });
}

// =====================================================================
// PLAN FORM  (open / fill / reset)
// =====================================================================
function othersQty() {
    var s = 0;
    currentPlans.forEach(function (p) {
        if (p.StatusId !== 5 && p.PlanId !== currentPlan.planId) { s += p.PlannedQty; }
    });
    return s;
}
function remainingQty() { return currentOrder ? (currentOrder.POQty - othersQty()) : 0; }

function openPlanForm(poId, planId, msg) {
    showPanel('pnlForm');
    clearAllErrors();
    hideAlert('formAlert');
    loadingForm = true;

    pm('GetOrder', { poId: poId }, function (r) {
        currentOrder = r.order;
        currentPlans = r.plans || [];
        if (!currentOrder) { loadingForm = false; showAlert('formAlert', 'Order not found.', 'danger'); return; }

        $('#formPoId').val(currentOrder.POID);
        $('#formSO').val(currentOrder.PONo);
        $('#formBuyer').val(currentOrder.BuyerName);
        $('#formProduct').val(currentOrder.Product);
        $('#formDeliveryDate').val(currentOrder.DeliveryDate || '');
        $('#formOrderQty').val(currentOrder.POQty);

        if (planId > 0) {
            pm('GetPlan', { planId: planId }, function (p) {
                fillPlan(p);
                loadingForm = false;
                renderPlansBar();
                updateHint();
                if (msg) showAlert('formAlert', msg, 'success');
            }, function (m) { loadingForm = false; showAlert('formAlert', m, 'danger'); });
        } else {
            resetNewPlan();
            loadingForm = false;
            renderPlansBar();
            updateHint();
            if (msg) showAlert('formAlert', msg, 'success');
        }
    }, function (m) { loadingForm = false; showAlert('formAlert', m, 'danger'); });
}

function resetNewPlan() {
    currentPlan = { planId: 0, statusId: 0 };
    manual = {};
    dayRows = [];
    $('#formPlanId').val(0);
    $('#formPlanNo').val('');
    document.getElementById('currentDate').value = todayStr();
    $('#formPriority').val('normal').trigger('change.select2');
    $('#formLine').val('').trigger('change.select2');
    $('#formStartDate').val('');
    $('#formEndDate').val('');
    var rem = remainingQty();
    $('#formPlannedQty').val(rem > 0 ? rem : '');
    $('#formSMV, #formOP, #formHP').val('');
    $('#formStartEff').val(40);
    $('#formEffStep').val(5);
    $('#formTargetEff').val(65);
    $('#matRequired, #matAvailable, #matShortage, #formRemarks').val('');
    $('#matStatus').val('Pending');
    applyStatus();
}

function fillPlan(p) {
    var m = p.plan;
    currentPlan = { planId: m.PlanId, statusId: m.StatusId };
    $('#formPlanId').val(m.PlanId);
    $('#formPlanNo').val(m.PlanNo);
    document.getElementById('currentDate').value = m.PlanDate;
    $('#formPriority').val(m.Priority).trigger('change.select2');
    $('#formLine').val(String(m.LineId)).trigger('change.select2');
    $('#formPlannedQty').val(m.PlannedQty);
    $('#formStartDate').val(m.StartDate);
    $('#formEndDate').val(m.EndDate);
    $('#formSMV').val(m.SMV);
    $('#formOP').val(m.OP);
    $('#formHP').val(m.HP);
    $('#formStartEff').val(m.StartEff);
    $('#formEffStep').val(m.EffStep);
    $('#formTargetEff').val(m.TargetEff);
    $('#matRequired').val(m.MatRequired === null ? '' : m.MatRequired);
    $('#matAvailable').val(m.MatAvailable === null ? '' : m.MatAvailable);
    $('#matStatus').val(m.MatStatus || 'Pending');
    $('#formRemarks').val(m.Remarks || '');
    calcShortage(true);

    // সংরক্ষিত দিন-ভিত্তিক হিসাব ও হাতে বদলানো দিনগুলো
    manual = {};
    dayRows = p.days || [];
    dayRows.forEach(function (r) {
        if (r.IsManual) { manual[r.WorkDate] = { h: r.WorkHour, o: r.OP, p: r.HP }; }
    });
    // Cutting / Finishing সংরক্ষিত ডেটা থেকে নয়, Sewing প্ল্যান থেকে প্রতিবার নতুন করে হিসাব হয় (renderAutoPlan)
    applyStatus();
}

// এই অর্ডারের অন্য Plan গুলোর বাটন
function renderPlansBar() {
    var h = '';
    if (currentPlans.length) { h += '<span class="small fw-bold text-muted">Plans of this order:</span>'; }
    currentPlans.forEach(function (p) {
        var active = p.PlanId === currentPlan.planId;
        h += '<button type="button" class="btn btn-sm ' + (active ? 'btn-primary' : 'btn-outline-primary') + '" onclick="openPlanForm(' +
            currentOrder.POID + ', ' + p.PlanId + ')">' + esc(p.PlanNo) + ' &middot; ' + esc(p.LineName) + ' &middot; ' + num(p.PlannedQty) +
            ' (' + STATUS_TEXT[p.StatusId] + ')</button>';
    });
    var rem = currentOrder ? (currentOrder.POQty - currentPlans.reduce(function (a, p) { return a + (p.StatusId !== 5 ? p.PlannedQty : 0); }, 0)) : 0;
    if (rem > 0 && currentOrder) {
        h += '<button type="button" class="btn btn-sm btn-success" onclick="openPlanForm(' + currentOrder.POID + ', 0)">+ New Plan (' + num(rem) + ' pcs left)</button>';
    }
    document.getElementById('orderPlansBar').innerHTML = h;
    $('#remainInfo').text(currentOrder ? '(max ' + num(remainingQty()) + ')' : '');
}

// Status অনুযায়ী বাটন ও ফর্ম লক
function applyStatus() {
    var st = currentPlan.statusId;
    $('#planStatusBadge').attr('class', 'badge ' + STATUS_CLS[st]).text(STATUS_TEXT[st]);

    var editable = (st === 0 || st === 1);
    $('#pnlForm input[type!="hidden"], #pnlForm select, #pnlForm textarea').prop('disabled', !editable);
    $('#formPlanNo, #formSO, #formBuyer, #formProduct, #formDeliveryDate, #formOrderQty, #formEndDate, #matShortage').prop('disabled', false);

    $('#btnSave').prop('disabled', !editable);
    $('#btnSubmit').prop('disabled', !editable);
    $('#btnApprove').prop('disabled', st !== 2);
    $('#btnCreate').prop('disabled', st !== 3);
    $('#btnCancel').prop('disabled', !(st >= 1 && st <= 3));

    renderDays();   // Draft না হলে দিনের ঘরগুলোও লক হবে
}

// =====================================================================
// SCHEDULE (SMV + OP/HP + Learning Curve + Calendar -> সার্ভার হিসাব করে)
// =====================================================================
// তারিখ থেকে n কর্মদিন সামনে (n > 0) বা পিছনে (n < 0) যাওয়া; শুক্রবার গোনা হয় না (শুধু Cutting/Finishing প্রিভিউর জন্য)
function shiftWorkDays(s, n) {
    var d = dayNum(s), step = n < 0 ? -1 : 1, left = Math.abs(n);
    while (left > 0) {
        d += step;
        if (new Date(d * 86400000).getUTCDay() !== 5) { left--; }
    }
    return dayStr(d);
}

function onLineChange() {
    if (loadingForm) return;
    var ln = lineById($('#formLine').val());
    manual = {};                                   // লাইন বদলালে হাতে বদলানো দিন বাতিল
    if (ln) {
        if (currentPlan.planId === 0) { $('#formStartDate').val(ln.NextFree); }
        if (!$('#formOP').val()) { $('#formOP').val(ln.DefaultOP || ''); }
        if (!$('#formHP').val()) { $('#formHP').val(ln.DefaultHP || ''); }
    }
    previewDays();
}

function recalcSchedule() { previewDays(); }

// হাতে বদলানো দিনের তালিকা (সার্ভারে পাঠানোর ফরম্যাট)
function manualList() {
    return Object.keys(manual).map(function (d) {
        return { Date: d, Hour: manual[d].h, OP: manual[d].o, HP: manual[d].p, Manual: true };
    });
}

// সার্ভার থেকে দিন-ভিত্তিক হিসাব আনে (সেভ ছাড়াই)
function previewDays() {
    if (loadingForm) return;
    if (currentPlan.statusId > 1) return;          // Draft ছাড়া Plan এ হিসাব বদলায় না

    var ln = parseInt($('#formLine').val(), 10) || 0, s = $('#formStartDate').val();
    var q = parseInt($('#formPlannedQty').val(), 10) || 0, smv = parseFloat($('#formSMV').val()) || 0;
    var op = parseInt($('#formOP').val(), 10) || 0, hp = parseInt($('#formHP').val(), 10) || 0;

    if (!ln || !s || q <= 0 || smv <= 0 || op + hp <= 0) {
        dayRows = [];
        renderDays();
        $('#formEndDate').val('');
        updateHint();
        return;
    }

    pm('PreviewDays', {
        lineId: ln, startDate: s, qty: q, smv: smv, op: op, hp: hp,
        startEff: parseFloat($('#formStartEff').val()) || 0,
        effStep: parseFloat($('#formEffStep').val()) || 0,
        targetEff: parseFloat($('#formTargetEff').val()) || 0,
        days: manualList()
    }, function (rows) {
        dayRows = rows || [];
        if (dayRows.length) {
            $('#formStartDate').val(dayRows[0].WorkDate);                       // শুরুর দিন ছুটি হলে পরের কর্মদিবসে সরে যায়
            $('#formEndDate').val(dayRows[dayRows.length - 1].WorkDate);
            clearFieldError(document.getElementById('formEndDate'));
        } else {
            $('#formEndDate').val('');
        }
        renderDays();
        updateHint();
    }, function (m) { showAlert('formAlert', m, 'danger'); });
}

// দিন-ভিত্তিক টেবিল আঁকে
function renderDays() {
    var tb = document.getElementById('dayBody');
    if (!tb) return;
    if (!dayRows.length) {
        tb.innerHTML = '<tr><td colspan="8" class="text-muted py-3">Line, Qty, SMV, OP/HP ও Start Date দিন।</td></tr>';
        return;
    }
    var editable = (currentPlan.statusId === 0 || currentPlan.statusId === 1);
    var dis = editable ? '' : ' disabled';
    var h = '', tot = 0;
    dayRows.forEach(function (r) {
        tot += r.PlanQty;
        h += '<tr data-d="' + r.WorkDate + '"' + (r.IsManual ? ' class="table-warning"' : '') + '>' +
            '<td>' + r.SeqNo + '</td><td>' + fmtDate(r.WorkDate) + '</td>' +
            '<td><input type="number" step="0.5" class="form-control form-control-sm text-center d-in d-h" value="' + r.WorkHour + '"' + dis + '></td>' +
            '<td><input type="number" class="form-control form-control-sm text-center d-in d-o" value="' + r.OP + '"' + dis + '></td>' +
            '<td><input type="number" class="form-control form-control-sm text-center d-in d-p" value="' + r.HP + '"' + dis + '></td>' +
            '<td>' + r.Eff + '</td><td>' + num(r.Capacity) + '</td><td class="fw-bold">' + num(r.PlanQty) + '</td></tr>';
    });
    h += '<tr class="table-light fw-bold"><td colspan="7" class="text-end">Total</td><td>' + num(tot) + '</td></tr>';
    tb.innerHTML = h;
}

function updateHint() {
    var ln = lineById($('#formLine').val());
    var e = $('#formEndDate').val();
    var del = currentOrder ? currentOrder.DeliveryDate : '';
    var parts = [], cls = 'text-muted';

    if (ln) { parts.push('Line: ' + ln.LineName); }
    if (dayRows.length) { parts.push(dayRows.length + ' working day(s), holidays excluded'); }
    if (e && del) {
        var diff = dayNum(del) - dayNum(e);
        if (diff < 0) { parts.push('ends ' + (-diff) + ' day(s) AFTER the delivery date'); cls = 'text-danger fw-bold'; }
        else if (diff <= 3) { parts.push('only ' + diff + ' day(s) buffer before delivery'); cls = 'text-warning fw-bold'; }
        else { parts.push(diff + ' days buffer before delivery'); cls = 'text-success'; }
    }
    $('#schedHint').attr('class', 'small ' + cls).text(parts.join('  \u2022  '));

    renderAutoPlan();
}

// =====================================================================
// AUTO PLAN: Sewing প্ল্যান থেকে Cutting ও Finishing স্বয়ংক্রিয় হিসাব
// =====================================================================
function autoPlan() {
    var s = $('#formStartDate').val(), e = $('#formEndDate').val();
    var q = parseInt($('#formPlannedQty').val(), 10) || 0;
    if (!s || !e || q <= 0) return null;

    var cs = shiftWorkDays(s, -AUTO.CUT_LEAD_DAYS);
    var ce = shiftWorkDays(e, -AUTO.CUT_END_BEFORE_SEW_END);
    if (dayNum(ce) < dayNum(cs)) { ce = cs; }

    var fs = shiftWorkDays(s, AUTO.FIN_START_LAG_DAYS);
    var fe = shiftWorkDays(e, AUTO.FIN_END_LAG_DAYS);
    if (dayNum(fe) < dayNum(fs)) { fe = fs; }

    return {
        sew: { start: s, end: e, qty: q },
        cut: { start: cs, end: ce, qty: Math.ceil(q * (1 + AUTO.CUT_EXTRA_PCT / 100)) },
        fin: { start: fs, end: fe, qty: q }
    };
}

// ফর্মের "Cutting & Finishing (Auto Plan)" টেবিল আঁকে (শুধু দেখার জন্য, কিছু লিখতে হয় না)
function renderAutoPlan() {
    var tb = document.getElementById('autoBody');
    if (!tb) return;
    var a = autoPlan();
    if (!a) {
        tb.innerHTML = '<tr><td colspan="5" class="text-muted py-3">Select Line, Planned Qty, Start and End date to see the automatic Cutting and Finishing plan.</td></tr>';
        return;
    }
    var ln = lineById($('#formLine').val());
    var del = currentOrder ? currentOrder.DeliveryDate : '';
    var finLate = del && dayNum(a.fin.end) > dayNum(del);

    var h = '<tr class="table-light fw-bold"><td>Sewing' + (ln ? ' <small class="fw-normal text-muted">(' + esc(ln.LineName) + ')</small>' : '') + '</td>' +
        '<td>' + fmtDate(a.sew.start) + '</td><td>' + fmtDate(a.sew.end) + '</td><td>' + num(a.sew.qty) + '</td>' +
        '<td class="text-start small text-muted fw-normal">This plan (entered above)</td></tr>';

    h += '<tr><td>Cutting</td><td>' + fmtDate(a.cut.start) + '</td><td>' + fmtDate(a.cut.end) + '</td><td>' + num(a.cut.qty) + '</td>' +
        '<td class="text-start small text-muted">Starts ' + AUTO.CUT_LEAD_DAYS + ' working day(s) before sewing starts; ends ' +
        AUTO.CUT_END_BEFORE_SEW_END + ' working day(s) before sewing ends' +
        (AUTO.CUT_EXTRA_PCT ? '; qty +' + AUTO.CUT_EXTRA_PCT + '%' : '') + '</td></tr>';

    h += '<tr' + (finLate ? ' class="table-danger"' : '') + '><td>Finishing</td><td>' + fmtDate(a.fin.start) + '</td><td>' + fmtDate(a.fin.end) +
        '</td><td>' + num(a.fin.qty) + '</td><td class="text-start small ' + (finLate ? 'text-danger fw-bold' : 'text-muted') + '">' +
        (finLate ? 'Finishing ends AFTER the delivery date (' + fmtDate(del) + ') - move sewing earlier or use a faster line. '
            : '') +
        'Starts ' + AUTO.FIN_START_LAG_DAYS + ' working day(s) after sewing starts; ends ' + AUTO.FIN_END_LAG_DAYS +
        ' working day(s) after sewing ends</td></tr>';

    tb.innerHTML = h;
}

// =====================================================================
// VALIDATION
// =====================================================================
function clearAllErrors() {
    document.querySelectorAll('.field-error').forEach(function (el) { el.classList.remove('field-error'); });
    document.querySelectorAll('.error-message').forEach(function (el) { el.classList.remove('show'); });
}

function showFieldError(fieldEl) {
    fieldEl.classList.add('field-error');
    var errMsg = fieldEl.parentElement.querySelector('.error-message');
    if (errMsg) errMsg.classList.add('show');
}

function clearFieldError(fieldEl) {
    fieldEl.classList.remove('field-error');
    var errMsg = fieldEl.parentElement.querySelector('.error-message');
    if (errMsg) errMsg.classList.remove('show');
}

function showAlert(elId, message, type) {
    var el = document.getElementById(elId);
    el.textContent = message;
    el.className = 'alert alert-' + (type === 'success' ? 'success' : 'danger');
    el.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
}

function hideAlert(elId) {
    var el = document.getElementById(elId);
    el.className = 'alert d-none';
    el.textContent = '';
}

function validateForm() {
    clearAllErrors();
    var isValid = true;
    var firstInvalidField = null;

    var requiredFields = document.querySelectorAll('#pnlForm [data-required="true"]');
    requiredFields.forEach(function (field) {
        var value = String(field.value || '').trim();
        var invalid = false;

        if (field.type === 'number') {
            if (value === '' || parseFloat(value) <= 0) invalid = true;
        } else {
            if (value === '') invalid = true;
        }

        if (invalid) {
            showFieldError(field);
            isValid = false;
            if (!firstInvalidField) firstInvalidField = field;
        }
    });

    // OP + HP মিলিয়ে অন্তত ১ জন লাগবে
    if ((parseInt($('#formOP').val(), 10) || 0) + (parseInt($('#formHP').val(), 10) || 0) <= 0) {
        showFieldError(document.getElementById('formOP'));
        isValid = false;
        if (!firstInvalidField) firstInvalidField = document.getElementById('formOP');
    }

    var startDateEl = document.getElementById('formStartDate');
    var endDateEl = document.getElementById('formEndDate');
    if (startDateEl.value && endDateEl.value && new Date(startDateEl.value) > new Date(endDateEl.value)) {
        showFieldError(endDateEl);
        isValid = false;
        if (!firstInvalidField) firstInvalidField = endDateEl;
    }

    // Planned Qty এই অর্ডারের বাকি (remaining) Qty এর বেশি হতে পারবে না
    var plannedQtyEl = document.getElementById('formPlannedQty');
    var rem = remainingQty();
    if (plannedQtyEl.value && parseFloat(plannedQtyEl.value) > rem) {
        document.getElementById('plannedQtyErr').textContent = 'Planned Qty cannot exceed the remaining order qty (' + num(rem) + ').';
        showFieldError(plannedQtyEl);
        isValid = false;
        if (!firstInvalidField) firstInvalidField = plannedQtyEl;
    } else {
        document.getElementById('plannedQtyErr').textContent = 'Planned Qty must be greater than 0.';
    }

    if (!isValid) {
        showAlert('formAlert', 'Please correct the highlighted fields before proceeding.', 'danger');
        if (firstInvalidField && firstInvalidField.focus) firstInvalidField.focus();
    } else {
        hideAlert('formAlert');
    }

    return isValid;
}

$(document).on('input change', '#pnlForm [data-required="true"]', function () {
    clearFieldError(this);
});

function calcShortage(silent) {
    var required = parseFloat(document.getElementById('matRequired').value) || 0;
    var available = parseFloat(document.getElementById('matAvailable').value) || 0;
    var shortage = required - available;
    document.getElementById('matShortage').value = shortage > 0 ? shortage : 0;

    if (!silent) {
        // Status অটো ঠিক করা (পরে হাতেও বদলানো যাবে)
        var st = 'Pending';
        if (required > 0 && shortage <= 0) st = 'Available';
        else if (available > 0) st = 'Partial';
        document.getElementById('matStatus').value = st;
    }
}

// =====================================================================
// SAVE / SUBMIT / APPROVE / CREATE / CANCEL
// =====================================================================
function buildPayload() {
    // Cutting ও Finishing এর সারি স্বয়ংক্রিয় হিসাব থেকে যায় (হাতে লেখা নেই); আগের মতোই Processes আকারে সংরক্ষিত হয়
    var a = autoPlan();
    var procs = [];
    if (a) {
        procs.push({ Name: 'Cutting', Machine: '', Capacity: '', Qty: a.cut.qty });
        procs.push({ Name: 'Finishing', Machine: '', Capacity: '', Qty: a.fin.qty });
    }
    return {
        dto: {
            PlanId: currentPlan.planId,
            PoId: parseInt($('#formPoId').val(), 10) || 0,
            PlanDate: document.getElementById('currentDate').value,
            LineId: parseInt($('#formLine').val(), 10) || 0,
            Priority: $('#formPriority').val(),
            PlannedQty: parseInt($('#formPlannedQty').val(), 10) || 0,
            StartDate: $('#formStartDate').val(),
            SMV: parseFloat($('#formSMV').val()) || 0,
            OP: parseInt($('#formOP').val(), 10) || 0,
            HP: parseInt($('#formHP').val(), 10) || 0,
            StartEff: parseFloat($('#formStartEff').val()) || 0,
            EffStep: parseFloat($('#formEffStep').val()) || 0,
            TargetEff: parseFloat($('#formTargetEff').val()) || 0,
            MatRequired: parseFloat($('#matRequired').val()) || 0,
            MatAvailable: parseFloat($('#matAvailable').val()) || 0,
            MatStatus: $('#matStatus').val(),
            Remarks: $('#formRemarks').val(),
            Processes: procs,
            Days: manualList()
        }
    };
}

// shift = true হলে পরের Plan গুলো পিছিয়ে দিয়ে সেভ হয়।
// সার্ভার code = 3 ফেরত দিলে (পরের Plan এর সাথে ওভারল্যাপ) Yes/No জিজ্ঞাসা করা হয়; ওভারল্যাপ না হলে কোনো প্রশ্ন আসে না।
function savePlan(done, shift) {
    var p = buildPayload();
    p.shift = (shift === true) ? true : null;
    pm('SavePlan', p, function (r) {
        if (r.code === 3) {
            if (confirm(r.message + '\n\nআপনি কি প্ল্যানিং আপডেট করতে চান?\nOK = Yes (পরের প্ল্যান পিছিয়ে যাবে)   Cancel = No (কিছু সেভ হবে না)')) {
                savePlan(done, true);
            }
            return;
        }
        if (r.code !== 0) { showAlert('formAlert', r.message, 'danger'); return; }
        currentPlan.planId = r.planId;
        currentPlan.statusId = 1;
        done(r);
    }, function (m) { showAlert('formAlert', m, 'danger'); });
}

function changeStatus(action, okMsgPrefix) {
    pm('ChangeStatus', { planId: currentPlan.planId, action: action }, function (r) {
        if (r.code !== 0) { showAlert('formAlert', r.message, 'danger'); return; }
        loadLookups(false);
        openPlanForm(parseInt($('#formPoId').val(), 10), currentPlan.planId, (okMsgPrefix ? okMsgPrefix + ' ' : '') + r.message);
    }, function (m) { showAlert('formAlert', m, 'danger'); });
}

function handleAction(action) {
    var st = currentPlan.statusId;

    // শুধু Cancel / Approve / Create এর জন্য ফর্ম ভ্যালিডেশন দরকার নেই
    if (action === 'cancel') {
        if (!confirm('Cancel this plan?')) return;
        changeStatus('cancel');
        return;
    }
    if (action === 'approve') { changeStatus('approve'); return; }
    if (action === 'create') {
        if (!confirm('Create production from this plan?')) return;
        changeStatus('create');
        return;
    }

    // Save / Submit : আগে Validation, তারপর Save
    if (!validateForm()) return;

    if (action === 'save') {
        savePlan(function (r) {
            loadLookups(false);
            openPlanForm(parseInt($('#formPoId').val(), 10), r.planId, r.message);
        });
    } else if (action === 'submit') {
        savePlan(function (r) {
            changeStatus('submit', r.message + ' ');
        });
    }
}

// =====================================================================
// GANTT CHART
// =====================================================================
function shiftGantt(daysToShift) {
    if (daysToShift === 0) { $('#ganttFrom').val(dayStr(dayNum(todayStr()) - 3)); }
    else { $('#ganttFrom').val(dayStr(dayNum($('#ganttFrom').val() || todayStr()) + daysToShift)); }
    loadGantt();
}

function loadGantt() {
    var from = $('#ganttFrom').val() || dayStr(dayNum(todayStr()) - 3);
    var days = parseInt($('#ganttDays').val(), 10) || 60;
    var to = dayStr(dayNum(from) + days - 1);
    hideAlert('ganttAlert');

    pm('GetGantt', {
        fromDate: from, toDate: to,
        buyerId: parseInt($('#ganttBuyer').val(), 10) || 0,
        floorId: parseInt($('#ganttFloor').val(), 10) || 0
    }, function (r) {
        renderGantt(r, from, days);
    }, function (m) { showAlert('ganttAlert', m, 'danger'); });
}

function renderGantt(data, from, days) {
    var fromD = dayNum(from), toD = fromD + days - 1, todayD = dayNum(todayStr());
    var width = days * DAYW;
    var lines = data.lines || [], plans = data.plans || [];

    if (!lines.length) {
        document.getElementById('ganttWrap').innerHTML =
            '<div class="empty-state">No production lines found. Please add lines in the ProdLine table.</div>';
        document.getElementById('ganttSummary').textContent = '';
        return;
    }

    // ---- header : month + day ----
    var monthsHtml = '', daysHtml = '', segLabel = '', segCount = 0, segKey = -1;
    for (var i = 0; i < days; i++) {
        var d = fromD + i, dt = new Date(d * 86400000);
        var key = dt.getUTCFullYear() * 100 + dt.getUTCMonth();
        if (key !== segKey) {
            if (segCount > 0) { monthsHtml += '<div class="g-month" style="width:' + (segCount * DAYW) + 'px">' + segLabel + '</div>'; }
            segKey = key; segCount = 0;
            segLabel = MON[dt.getUTCMonth()] + '-' + dt.getUTCFullYear();
        }
        segCount++;
        var cls = 'g-day' + (dt.getUTCDay() === 5 ? ' fri' : '') + (d === todayD ? ' today' : '');
        daysHtml += '<div class="' + cls + '">' + DOW[dt.getUTCDay()] + '<br>' + dt.getUTCDate() + '</div>';
    }
    monthsHtml += '<div class="g-month" style="width:' + (segCount * DAYW) + 'px">' + segLabel + '</div>';

    var html = '<div style="width:' + (150 + width) + 'px">';
    html += '<div class="g-head"><div class="g-corner">Line</div>' +
        '<div style="width:' + width + 'px"><div class="g-months">' + monthsHtml + '</div><div class="g-days">' + daysHtml + '</div></div></div>';

    // ---- Friday background + today line (প্রতিটি track এ একই) ----
    var bg = '';
    for (var k = 0; k < days; k++) {
        if (new Date((fromD + k) * 86400000).getUTCDay() === 5) {
            bg += '<div class="g-fri" style="left:' + (k * DAYW) + 'px;width:' + DAYW + 'px"></div>';
        }
    }
    if (todayD >= fromD && todayD <= toD) {
        bg += '<div class="g-todayline" style="left:' + ((todayD - fromD) * DAYW + Math.floor(DAYW / 2)) + 'px"></div>';
    }

    // ---- Line ভিত্তিক Plan ----
    var byLine = {};
    plans.forEach(function (p) { (byLine[p.LineId] = byLine[p.LineId] || []).push(p); });

    var planCount = 0;
    lines.forEach(function (ln) {
        var bars = '';
        (byLine[ln.LineId] || []).forEach(function (p) {
            var s = Math.max(dayNum(p.StartDate), fromD), e = Math.min(dayNum(p.EndDate), toD);
            if (e < s) return;
            planCount++;
            var left = (s - fromD) * DAYW, w = (e - s + 1) * DAYW - 2;
            var tip = p.PlanNo + '\nSO: ' + p.PONo + '\nBuyer: ' + p.BuyerName + '\nStyle: ' + p.StyleNo +
                '\nQty: ' + num(p.PlannedQty) + '\n' + fmtDate(p.StartDate) + ' - ' + fmtDate(p.EndDate) +
                '\nDelivery: ' + fmtDate(p.DeliveryDate) + '\nStatus: ' + STATUS_TEXT[p.StatusId] + '  |  Priority: ' + p.Priority;
            var label = (p.StatusId === 4 ? '\u25B6 ' : '') + p.PONo + ' / ' + p.StyleNo + ' / ' + p.BuyerName;
            bars += '<div class="g-bar risk-' + p.RiskClass + ' st-' + p.StatusId + '" style="left:' + left + 'px;width:' + w + 'px" ' +
                'title="' + esc(tip) + '" data-po="' + p.POID + '" data-plan="' + p.PlanId + '">' + esc(label) + '</div>';
        });
        html += '<div class="g-row"><div class="g-label">' + esc(ln.LineName) +
            '<small>' + (ln.DailyCapacity > 0 ? num(ln.DailyCapacity) + '/day' : 'capacity not set') + '</small></div>' +
            '<div class="g-track" style="width:' + width + 'px;background-image:linear-gradient(to right,#e9edf2 1px,transparent 1px);background-size:' + DAYW + 'px 100%">' +
            bg + bars + '</div></div>';
    });
    html += '</div>';

    document.getElementById('ganttWrap').innerHTML = html;
    document.getElementById('ganttSummary').textContent = planCount + ' plan(s) on ' + lines.length + ' line(s) in the selected range.';
}
</script>
</body>
</html>
