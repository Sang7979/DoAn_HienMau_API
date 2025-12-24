// wwwroot/admin/js/pages/statistics.page.js
import { khoApi } from "../api/kho.api.js";
import { toast } from "../ui/toast.js";

const $ = (s, root = document) => root.querySelector(s);

const MODE = ["day", "week", "month", "year"];

function safe(x, fb = "") {
    return x === null || x === undefined ? fb : String(x);
}
function num(x) {
    const n = Number(x);
    return Number.isFinite(n) ? n : 0;
}
function fmtInt(x) {
    return Math.round(num(x)).toLocaleString("vi-VN");
}
function ymd(d) {
    const dt = new Date(d);
    if (Number.isNaN(dt.getTime())) return "";
    const y = dt.getFullYear();
    const m = String(dt.getMonth() + 1).padStart(2, "0");
    const dd = String(dt.getDate()).padStart(2, "0");
    return `${y}-${m}-${dd}`;
}
function monthValue(d) {
    const dt = new Date(d);
    const y = dt.getFullYear();
    const m = String(dt.getMonth() + 1).padStart(2, "0");
    return `${y}-${m}`;
}
function weekRangeText(d) {
    const dt = new Date(d);
    const wd = dt.getDay(); // 0 CN
    const diffToMon = wd === 0 ? 6 : wd - 1;
    const start = new Date(dt);
    start.setDate(dt.getDate() - diffToMon);
    const end = new Date(start);
    end.setDate(start.getDate() + 6);
    const dd1 = String(start.getDate()).padStart(2, "0");
    const mm1 = String(start.getMonth() + 1).padStart(2, "0");
    const dd2 = String(end.getDate()).padStart(2, "0");
    const mm2 = String(end.getMonth() + 1).padStart(2, "0");
    return `${dd1}/${mm1} - ${dd2}/${mm2}`;
}

function normalizeArr(raw) {
    if (Array.isArray(raw)) return raw;
    return raw?.items || raw?.data || raw?.result || [];
}

function buildUI() {
    return `
  <style>
    .statsHero{
      display:flex;align-items:center;justify-content:space-between;gap:14px;
      padding:18px;border-radius:18px;
      background:linear-gradient(90deg,#d43c2f 0%, #ff5a5a 100%);
      color:#fff;
      box-shadow:0 10px 26px rgba(0,0,0,.08);
    }
    .statsHero__left h2{margin:0;font-weight:900;font-size:22px}
    .statsHero__left p{margin:6px 0 0;opacity:.9;font-weight:600}
    .statsHero__right{display:flex;align-items:center;gap:10px;flex-wrap:wrap;justify-content:flex-end}
    .seg{display:flex;background:rgba(0,0,0,.18);border-radius:12px;padding:4px;gap:4px}
    .seg button{
      border:none;background:transparent;color:#fff;opacity:.85;
      padding:8px 12px;border-radius:10px;font-weight:800;cursor:pointer
    }
    .seg button.active{background:#fff;color:#d43c2f;opacity:1}
    .picker{display:flex;align-items:center;gap:10px}
    .picker .box{
      display:flex;align-items:center;gap:8px;
      background:rgba(255,255,255,.16);
      border:1px solid rgba(255,255,255,.28);
      padding:8px 12px;border-radius:12px;
      font-weight:800;
    }
    .picker input, .picker select{
      border:none;outline:none;background:transparent;color:#fff;
      font-weight:800;
    }
    .picker input::-webkit-calendar-picker-indicator{filter:invert(1)}
    .statsGrid{display:grid;grid-template-columns:1fr 360px;gap:14px;margin-top:14px;align-items:start}
    @media (max-width: 1100px){.statsGrid{grid-template-columns:1fr}}
    .cards2{display:grid;grid-template-columns:1fr 1fr;gap:14px}
    @media (max-width: 700px){.cards2{grid-template-columns:1fr}}
    .kpiCard{padding:14px}
    .kpiTop{display:flex;align-items:center;justify-content:space-between;gap:10px}
    .kpiIcon{
      width:44px;height:44px;border-radius:14px;
      display:flex;align-items:center;justify-content:center;
      background:#f3f4f6;
    }
    .kpiDelta{padding:6px 10px;border-radius:999px;background:#dcfce7;color:#166534;font-weight:900;font-size:12px}
    .kpiLabel{margin-top:10px;color:#6b7280;font-weight:800}
    .kpiValue{font-size:34px;font-weight:1000;letter-spacing:.2px;margin-top:4px}
    .chartCard{padding:14px;margin-top:14px}
    .chartHead{display:flex;align-items:flex-end;justify-content:space-between;gap:10px}
    .chartTitle{font-weight:1000;margin:0;font-size:18px}
    .chartSub{margin:6px 0 0;color:#6b7280;font-weight:700}
    .bigMl{font-size:42px;font-weight:1100}
    .barWrap{height:16px;border-radius:999px;background:#f3f4f6;overflow:hidden;margin-top:12px}
    .barFill{height:100%;display:flex}
    .legend{display:grid;grid-template-columns:1fr 1fr;gap:10px;margin-top:14px}
    .legItem{display:flex;align-items:center;gap:10px}
    .dot{width:10px;height:10px;border-radius:50%}
    .txCard{padding:14px}
    .txHead{display:flex;align-items:center;justify-content:space-between;gap:10px}
    .txTitle{font-weight:1000;margin:0;font-size:18px}
    .txTabs{display:flex;gap:8px;margin-top:10px;flex-wrap:wrap}
    .txTabs button{border:none;background:#f3f4f6;padding:8px 12px;border-radius:12px;font-weight:900;cursor:pointer}
    .txTabs button.active{background:#111827;color:#fff}
    .txList{margin-top:12px;display:flex;flex-direction:column;gap:10px}
    .txItem{display:flex;align-items:center;justify-content:space-between;gap:10px;padding:10px;border:1px solid #eee;border-radius:16px;background:#fff}
    .txLeft{display:flex;align-items:center;gap:10px;min-width:0}
    .txIcon{width:38px;height:38px;border-radius:999px;display:flex;align-items:center;justify-content:center;background:#f3f4f6;font-weight:1000}
    .txMeta{min-width:0}
    .txName{font-weight:1000;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
    .txSub{color:#6b7280;font-weight:700;font-size:12px;white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
    .txRight{text-align:right;white-space:nowrap}
    .txVal{font-weight:1000}
    .txTime{color:#6b7280;font-weight:700;font-size:12px}
  </style>

  <div class="row" style="align-items:center;gap:10px;">
    <div class="hgroup">
      <h2 style="margin:0;">Thống Kê Kho Máu</h2>
      <p class="muted" style="margin:4px 0 0;">Trang chủ / Thống kê</p>
    </div>
  </div>

  <div class="statsHero" style="margin-top:12px;">
    <div class="statsHero__left">
      <h2>Tổng quan kho máu</h2>
      <p>Cập nhật theo thời gian thực</p>
    </div>

    <div class="statsHero__right">
      <div class="seg" id="segMode">
        <button type="button" data-mode="day">Ngày</button>
        <button type="button" data-mode="week">Tuần</button>
        <button type="button" data-mode="month" class="active">Tháng</button>
        <button type="button" data-mode="year">Năm</button>
      </div>

      <div class="picker">
        <div class="box" id="pickDay" style="display:none;">
          <span>📅</span>
          <input id="inpDay" type="date" />
        </div>

        <div class="box" id="pickMonth">
          <span>📅</span>
          <input id="inpMonth" type="month" />
        </div>

        <div class="box" id="pickYear" style="display:none;">
          <span>📅</span>
          <select id="selYear"></select>
        </div>

        <button class="iconbtn" id="btnReload" title="Làm mới" aria-label="Refresh" type="button">
          <svg viewBox="0 0 24 24" fill="none" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <path d="M21 12a9 9 0 1 1-3-6.7"></path>
            <path d="M21 3v6h-6"></path>
          </svg>
        </button>
      </div>
    </div>
  </div>

  <div class="statsGrid">
    <div>
      <div class="cards2">
        <div class="bloodCard kpiCard">
          <div class="kpiTop">
            <div class="kpiIcon">⬇️</div>
            <div class="kpiDelta" id="deltaIn">+0%</div>
          </div>
          <div class="kpiLabel">Tổng Nhập</div>
          <div class="kpiValue"><span id="totalIn">0</span> <span style="font-size:18px;font-weight:900;color:#6b7280">túi</span></div>
        </div>

        <div class="bloodCard kpiCard">
          <div class="kpiTop">
            <div class="kpiIcon">⬆️</div>
            <div class="kpiDelta" id="deltaOut">+0%</div>
          </div>
          <div class="kpiLabel">Tổng Xuất</div>
          <div class="kpiValue"><span id="totalOut">0</span> <span style="font-size:18px;font-weight:900;color:#6b7280">túi</span></div>
        </div>
      </div>

      <div class="bloodCard chartCard">
        <div class="chartHead">
          <div>
            <h3 class="chartTitle">Tổng dung tích</h3>
            <div class="chartSub">Phân bổ theo nhóm máu</div>
          </div>
          <div class="bigMl"><span id="totalMl">0</span> <span style="font-size:18px;font-weight:900;color:#6b7280">ml</span></div>
        </div>

        <div class="barWrap">
          <div class="barFill" id="stackBar"></div>
        </div>

        <div class="legend" id="legend"></div>
      </div>
    </div>

    <div class="bloodCard txCard">
      <div class="txHead">
        <h3 class="txTitle">Lịch sử giao dịch</h3>
        <a href="#" class="muted" id="btnMore" style="font-weight:900;text-decoration:none;">Xem thêm</a>
      </div>

      <div class="txTabs" id="txTabs">
        <button type="button" data-tab="all" class="active">Tất cả</button>
        <button type="button" data-tab="in">Nhập kho</button>
        <button type="button" data-tab="out">Xuất kho</button>
        <button type="button" data-tab="destroy">Tiêu hủy</button>
      </div>

      <div id="txBox" class="txList muted">Đang tải...</div>
    </div>
  </div>
  `;
}

// ===== render helpers =====
function renderStack(tonKhoTheoNhom, root) {
    const groups = ["A+", "A-", "B+", "B-", "O+", "O-", "AB+", "AB-"];
    const colors = ["#ef4444", "#fca5a5", "#3b82f6", "#93c5fd", "#f59e0b", "#fde68a", "#a855f7", "#d8b4fe"];

    // giả định 1 túi ~ 350ml nếu backend không có ml
    const mlByGroup = {};
    let totalMl = 0;

    groups.forEach((g) => {
        const bags = num(tonKhoTheoNhom?.[g] ?? 0);
        const ml = bags * 350;
        mlByGroup[g] = ml;
        totalMl += ml;
    });

    $("#totalMl", root).textContent = fmtInt(totalMl);

    // bar
    const bar = $("#stackBar", root);
    bar.innerHTML = "";
    groups.forEach((g, i) => {
        const v = mlByGroup[g];
        const pct = totalMl > 0 ? (v / totalMl) * 100 : 0;
        const seg = document.createElement("div");
        seg.style.width = `${pct}%`;
        seg.style.background = colors[i];
        bar.appendChild(seg);
    });

    // legend
    const legend = $("#legend", root);
    legend.innerHTML = "";
    groups.forEach((g, i) => {
        const it = document.createElement("div");
        it.className = "legItem";
        it.innerHTML = `
      <span class="dot" style="background:${colors[i]}"></span>
      <div style="min-width:0">
        <div style="font-weight:1000">${g}</div>
        <div class="muted" style="font-weight:800;font-size:12px">${fmtInt(mlByGroup[g])} ml</div>
      </div>
    `;
        legend.appendChild(it);
    });
}

function renderTx(list, tab, root) {
    const box = $("#txBox", root);
    const arr = normalizeArr(list);

    const filtered = tab === "all"
        ? arr
        : arr.filter((x) => safe(x?.type || x?.loai || x?.kind).toLowerCase() === tab);

    if (!filtered.length) {
        box.classList.add("muted");
        box.innerHTML = "Chưa có giao dịch.";
        return;
    }

    box.classList.remove("muted");
    box.innerHTML = filtered.slice(0, 8).map((x) => {
        const type = safe(x?.type || x?.loai, "in"); // in/out/destroy
        const name = safe(x?.ten || x?.tieuDe || x?.noiDung, "Giao dịch");
        const group = safe(x?.nhomMau || x?.group, "");
        const ml = num(x?.ml || x?.dungTich || x?.theTich || 0);
        const time = safe(x?.time || x?.thoiGian || "");
        const sign = type === "in" ? "+" : "-";

        const icon = type === "in" ? "➕" : type === "out" ? "➖" : "🗑️";
        const valColor = type === "in" ? "#16a34a" : "#dc2626";

        return `
      <div class="txItem">
        <div class="txLeft">
          <div class="txIcon">${icon}</div>
          <div class="txMeta">
            <div class="txName">${name}</div>
            <div class="txSub">${group ? `Nhóm ${group}` : ""}${ml ? ` • ${fmtInt(ml)}ml` : ""}</div>
          </div>
        </div>
        <div class="txRight">
          <div class="txVal" style="color:${valColor}">${ml ? `${sign}${fmtInt(ml)}ml` : ""}</div>
          <div class="txTime">${time}</div>
        </div>
      </div>
    `;
    }).join("");
}

async function fetchStats(state) {
    // Nếu backend bạn có API thống kê riêng thì ưu tiên gọi ở đây:
    // ví dụ: khoApi.thongKe({ mode: state.mode, date: ... })
    // Còn chưa có thì tạm dùng tongHop() + demo giao dịch.

    const tongHop = await khoApi.tongHop();

    // cố gắng map mềm
    const data = tongHop?.data ?? tongHop ?? {};
    const ton = data?.tonKhoTheoNhom || {};

    // demo số nhập/xuất (nếu backend chưa có)
    const totalBags = num(data?.tongSoTui ?? 0);

    return {
        totalIn: num(data?.tongNhap ?? Math.max(0, Math.round(totalBags * 1.2))),
        totalOut: num(data?.tongXuat ?? Math.max(0, Math.round(totalBags * 0.8))),
        deltaIn: num(data?.deltaNhap ?? 12.5),
        deltaOut: num(data?.deltaXuat ?? 5.2),
        tonKhoTheoNhom: ton,
        transactions: data?.giaoDich || data?.transactions || [
            { type: "in", ten: "Nhập kho BV ...", nhomMau: "A+", ml: 350, time: "10:30" },
            { type: "out", ten: "Xuất BV Quân Y", nhomMau: "O-", ml: 250, time: "09:15" },
            { type: "in", ten: "Hiến máu tình nguyện", nhomMau: "B+", ml: 450, time: "08:45" },
            { type: "destroy", ten: "Tiêu hủy máu", nhomMau: "AB-", ml: 250, time: "Hôm qua" },
        ],
    };
}

export async function mountStatistics(root) {
    root.innerHTML = buildUI();

    const state = {
        mode: "month",
        tab: "all",
        date: new Date(),
        loading: false,
    };

    // init inputs
    $("#inpDay", root).value = ymd(state.date);
    $("#inpMonth", root).value = monthValue(state.date);

    // year select
    const selYear = $("#selYear", root);
    const yNow = new Date().getFullYear();
    for (let y = yNow - 3; y <= yNow + 1; y++) {
        const opt = document.createElement("option");
        opt.value = String(y);
        opt.textContent = `Năm ${y}`;
        if (y === yNow) opt.selected = true;
        selYear.appendChild(opt);
    }

    const syncPickerVisibility = () => {
        $("#pickDay", root).style.display = state.mode === "day" || state.mode === "week" ? "" : "none";
        $("#pickMonth", root).style.display = state.mode === "month" ? "" : "none";
        $("#pickYear", root).style.display = state.mode === "year" ? "" : "none";
    };

    const setModeUI = () => {
        $("#segMode", root).querySelectorAll("button[data-mode]").forEach((b) => {
            b.classList.toggle("active", b.getAttribute("data-mode") === state.mode);
        });
        syncPickerVisibility();
    };

    const setTabUI = () => {
        $("#txTabs", root).querySelectorAll("button[data-tab]").forEach((b) => {
            b.classList.toggle("active", b.getAttribute("data-tab") === state.tab);
        });
    };

    const load = async () => {
        if (state.loading) return;
        state.loading = true;
        $("#txBox", root).classList.add("muted");
        $("#txBox", root).innerHTML = "Đang tải...";

        try {
            const s = await fetchStats(state);

            $("#totalIn", root).textContent = fmtInt(s.totalIn);
            $("#totalOut", root).textContent = fmtInt(s.totalOut);

            $("#deltaIn", root).textContent = `+${num(s.deltaIn).toFixed(1)}%`;
            $("#deltaOut", root).textContent = `+${num(s.deltaOut).toFixed(1)}%`;

            renderStack(s.tonKhoTheoNhom, root);
            renderTx(s.transactions, state.tab, root);
        } catch (e) {
            console.error(e);
            $("#txBox", root).classList.add("muted");
            $("#txBox", root).innerHTML = `Lỗi tải thống kê: ${safe(e?.message || e)}`;
            toast("Lỗi tải thống kê: " + safe(e?.message || e));
        } finally {
            state.loading = false;
        }
    };

    // mode change
    $("#segMode", root).addEventListener("click", (e) => {
        const btn = e.target.closest("button[data-mode]");
        if (!btn) return;
        state.mode = btn.getAttribute("data-mode");
        setModeUI();
        load();
    });

    // tab change
    $("#txTabs", root).addEventListener("click", (e) => {
        const btn = e.target.closest("button[data-tab]");
        if (!btn) return;
        state.tab = btn.getAttribute("data-tab");
        setTabUI();
        load();
    });

    // picker change
    $("#inpDay", root).addEventListener("change", () => {
        state.date = new Date($("#inpDay", root).value || Date.now());
        load();
    });
    $("#inpMonth", root).addEventListener("change", () => {
        // lấy ngày 1 trong tháng
        const v = $("#inpMonth", root).value; // yyyy-mm
        state.date = v ? new Date(`${v}-01`) : new Date();
        load();
    });
    $("#selYear", root).addEventListener("change", () => {
        const y = Number($("#selYear", root).value || yNow);
        state.date = new Date(y, 0, 1);
        load();
    });

    $("#btnReload", root).addEventListener("click", load);

    // init
    setModeUI();
    setTabUI();
    await load();
}

export async function refreshStatistics(root) {
    // refresh = mount lại cho sạch UI + reload
    return mountStatistics(root);
}
