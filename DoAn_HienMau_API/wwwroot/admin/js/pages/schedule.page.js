// wwwroot/admin/js/pages/schedule.page.js
import { lichApi } from "../api/lich.api.js";
import { toast } from "../ui/toast.js";

const $ = (s) => document.querySelector(s);

// ✅ MIN ngày dữ liệu (đổi tuỳ bạn)
const MIN_DATE = new Date(2025, 9, 23); // 23/10/2025
MIN_DATE.setHours(0, 0, 0, 0);

// ✅ CHO PHÉP xem lịch tương lai: hôm nay + 365 ngày
const MAX_DATE = (() => {
    const t = new Date();
    t.setDate(t.getDate() + 365);
    t.setHours(23, 59, 59, 999);
    return t;
})();

function clampDate(d) {
    if (d < MIN_DATE) return new Date(MIN_DATE);
    if (d > MAX_DATE) return new Date(MAX_DATE);
    return d;
}

const state = {
    list: [],
    view: "day", // day | week | month
    q: "",
    loaded: false,
    focusDate: clampDate(new Date()),
    __wired: false,
};

function safe(x, fallback = "") {
    return x === null || x === undefined ? fallback : String(x);
}

function normalizeList(list) {
    if (Array.isArray(list)) return list;
    return list?.items || list?.data || list?.result || [];
}

function fmtDDMMYYYY(d) {
    if (!d) return "";
    const dt = new Date(d);
    if (Number.isNaN(dt.getTime())) return String(d);
    const dd = String(dt.getDate()).padStart(2, "0");
    const mm = String(dt.getMonth() + 1).padStart(2, "0");
    const yy = dt.getFullYear();
    return `${dd}/${mm}/${yy}`;
}

function fmtMonthYear(d) {
    const dt = new Date(d);
    const mm = String(dt.getMonth() + 1).padStart(2, "0");
    const yy = dt.getFullYear();
    return `${mm}/${yy}`;
}

// tuần: Thứ 2 -> CN
function weekRange(d) {
    const dt = new Date(d);
    const day = dt.getDay(); // 0 CN .. 6 T7
    const diffToMon = (day + 6) % 7;
    const start = new Date(dt);
    start.setDate(dt.getDate() - diffToMon);
    start.setHours(0, 0, 0, 0);

    const end = new Date(start);
    end.setDate(start.getDate() + 6);
    end.setHours(23, 59, 59, 999);

    return { start, end };
}

function isOutOfRangeForView() {
    if (state.view === "day") {
        const d = new Date(state.focusDate);
        d.setHours(12, 0, 0, 0);
        return d < MIN_DATE || d > MAX_DATE;
    }

    if (state.view === "week") {
        const { start, end } = weekRange(state.focusDate);
        return end < MIN_DATE || start > MAX_DATE;
    }

    const dt = new Date(state.focusDate);
    const start = new Date(dt.getFullYear(), dt.getMonth(), 1, 0, 0, 0, 0);
    const end = new Date(dt.getFullYear(), dt.getMonth() + 1, 0, 23, 59, 59, 999);
    return end < MIN_DATE || start > MAX_DATE;
}

function updateDateNavText() {
    const el = $("#dateNavText");
    if (!el) return;

    if (state.view === "month") {
        el.textContent = fmtMonthYear(state.focusDate);
        return;
    }

    if (state.view === "week") {
        const { start, end } = weekRange(state.focusDate);
        el.textContent = `${fmtDDMMYYYY(start)} - ${fmtDDMMYYYY(end)}`;
        return;
    }

    el.textContent = fmtDDMMYYYY(state.focusDate);
}

function shiftFocus(delta) {
    const d = new Date(state.focusDate);

    if (state.view === "day") d.setDate(d.getDate() + delta);
    else if (state.view === "week") d.setDate(d.getDate() + delta * 7);
    else d.setMonth(d.getMonth() + delta);

    state.focusDate = clampDate(d);
    updateDateNavText();

    load()
        .then(() => toast("Đã cập nhật lịch"))
        .catch((e) => alert(e.message || String(e)));
}

function tagClassFrom(tag) {
    const t = String(tag || "").toUpperCase();
    if (t.includes("BỆNH")) return "tag red";
    if (t.includes("TRƯỜNG")) return "tag blue";
    if (t.includes("CỘNG")) return "tag green";
    return "tag orange";
}

function scheduleCard(x) {
    const tag = safe(x.vaiTro || x.vaiTroToChuc || x.loaiSuKien || x.loaiHienMau || "SỰ KIỆN").toUpperCase();
    const id = safe(x.maLich || x.id);
    const title = safe(x.tieuDe, "Lịch hiến máu");
    const place = safe(x.diaDiem, "-");
    const hosp = safe(x.benhVien, "");
    const date = fmtDDMMYYYY(x.ngayHien);

    const timeFrom = safe(x.thoiGianBatDau, "");
    const timeTo = safe(x.thoiGianKetThuc, "");
    const time = (timeFrom || timeTo) ? `${timeFrom} - ${timeTo}` : "";

    const soLuong = Number(x.soLuongToiDa ?? 0);
    const daDangKy = Number(x.soLuongDaDangKy ?? 0);
    const percent = soLuong > 0 ? Math.min(100, Math.round((daDangKy / soLuong) * 100)) : 0;

    return `
  <div class="scheduleCard">
    <div class="scheduleCard__head">
      <div class="${tagClassFrom(tag)}">${tag}</div>
    </div>

    <div class="scheduleCard__title">${title}</div>

    <div class="scheduleMeta">
      ${hosp ? `<div class="scheduleMeta__row"><span class="dot"></span><span>${hosp}</span></div>` : ""}
      <div class="scheduleMeta__row"><span class="dot"></span><span>${place}</span></div>
      ${time ? `<div class="scheduleMeta__row"><span class="dot"></span><span>${time}</span></div>` : ""}
      ${date ? `<div class="scheduleMeta__row"><span class="dot"></span><span>${date}</span></div>` : ""}
    </div>

    <div class="scheduleProgress">
      <div class="scheduleProgress__label">Đã đăng ký: <b>${daDangKy}/${soLuong || "-"}</b></div>
      <div class="bar"><div class="bar__fill" style="width:${percent}%"></div></div>
    </div>

    <div class="scheduleActions">
      <button class="btnGhost" data-act="delete" data-id="${id}" type="button">Xóa</button>
      <button class="btnDark" data-act="detail" data-id="${id}" type="button">Xem chi tiết</button>
    </div>
  </div>`;
}

function render() {
    const grid = $("#scheduleGrid");
    if (!grid) return;

    if (isOutOfRangeForView()) {
        grid.innerHTML = `
      <div class="emptyState">
        <div class="emptyState__title">Ngoài phạm vi dữ liệu</div>
        <div class="emptyState__sub">
          Dữ liệu cho phép từ <b>${fmtDDMMYYYY(MIN_DATE)}</b> đến <b>${fmtDDMMYYYY(MAX_DATE)}</b>.
        </div>
      </div>`;
        return;
    }

    const q = state.q.trim().toLowerCase();
    let rows = state.list;

    if (q) {
        rows = rows.filter((x) => {
            const t = `${safe(x.tieuDe)} ${safe(x.benhVien)} ${safe(x.diaDiem)} ${safe(x.vaiTro)} ${safe(x.vaiTroToChuc)} ${safe(x.loaiHienMau)}`.toLowerCase();
            return t.includes(q);
        });
    }

    if (!rows.length) {
        grid.innerHTML = `
      <div class="emptyState">
        <div class="emptyState__title">Không có lịch theo bộ lọc</div>
        <div class="emptyState__sub">Thử đổi Ngày/Tuần/Tháng hoặc đổi từ khóa tìm kiếm.</div>
      </div>`;
        return;
    }

    grid.innerHTML = rows.map(scheduleCard).join("");

    // ✅ detail
    grid.querySelectorAll("[data-act='detail']").forEach((btn) => {
        btn.addEventListener("click", () => {
            const id = btn.getAttribute("data-id");
            // đi sang trang detail, truyền params
            if (window.__adminNav?.show) window.__adminNav.show("schedule-detail", { id });
            else document.dispatchEvent(new CustomEvent("admin:navigate", { detail: { page: "schedule-detail", params: { id } } }));
        });
    });

    // ✅ delete
    grid.querySelectorAll("[data-act='delete']").forEach((btn) => {
        btn.addEventListener("click", async () => {
            const id = btn.getAttribute("data-id");
            if (!confirm(`Xóa lịch #${id}?`)) return;

            try {
                await lichApi.xoa(id);
                toast("Đã xóa lịch");
                await load();
            } catch (e) {
                alert(e.message || String(e));
            }
        });
    });
}

async function fetchByView() {
    if (isOutOfRangeForView()) return [];

    if (state.view === "day") return lichApi.theoNgay(state.focusDate);

    if (state.view === "week") {
        const { start, end } = weekRange(state.focusDate);
        const s = start < MIN_DATE ? new Date(MIN_DATE) : start;
        const e = end > MAX_DATE ? new Date(MAX_DATE) : end;
        return lichApi.theoTuan(s, e);
    }

    const dt = new Date(state.focusDate);
    return lichApi.theoThang(dt.getMonth() + 1, dt.getFullYear());
}

async function load() {
    const grid = $("#scheduleGrid");
    if (grid) grid.innerHTML = `<div class="loadingBox">Đang tải lịch...</div>`;

    const res = await fetchByView();
    state.list = normalizeList(res);
    state.loaded = true;

    render();
}

function setView(view) {
    state.view = view;

    document.querySelectorAll(".segmented__btn").forEach((x) => {
        x.classList.toggle("active", x.getAttribute("data-view") === view);
    });

    state.focusDate = clampDate(new Date(state.focusDate));
    updateDateNavText();

    load()
        .then(() => toast(`Đã lọc theo ${view === "day" ? "Ngày" : view === "week" ? "Tuần" : "Tháng"}`))
        .catch((e) => {
            console.error(e);
            alert(e.message || String(e));
        });
}

function goAddSchedule() {
    if (window.__adminNav?.show) {
        window.__adminNav.show("schedule-add");
        return;
    }
    document.dispatchEvent(new CustomEvent("admin:navigate", { detail: { page: "schedule-add" } }));
}

function wireOnce() {
    if (state.__wired) return;
    state.__wired = true;

    document.querySelectorAll(".segmented__btn").forEach((b) => {
        b.addEventListener("click", () => {
            const view = b.getAttribute("data-view") || "day";
            setView(view);
        });
    });

    const inp = $("#scheduleSearch");
    if (inp) {
        inp.addEventListener("input", () => {
            state.q = inp.value || "";
            render();
        });
    }

    $("#btnAddSchedule")?.addEventListener("click", goAddSchedule);

    $("#btnPrevDate")?.addEventListener("click", () => shiftFocus(-1));
    $("#btnNextDate")?.addEventListener("click", () => shiftFocus(1));
}

export async function mountSchedule() {
    wireOnce();
    updateDateNavText();

    if (!state.loaded) await load();
    else render();
}

export async function refreshSchedule() {
    await load();
}
