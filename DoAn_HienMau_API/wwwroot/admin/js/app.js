// wwwroot/admin/js/app.js
import { mountInventory, refreshInventory } from "./pages/inventory.page.js";
import { mountSchedule, refreshSchedule } from "./pages/schedule.page.js";
import { mountScheduleAdd } from "./pages/schedule_add.page.js";
import { mountScheduleDetail } from "./pages/schedule_detail.page.js";
import { mountScheduleEdit } from "./pages/schedule_edit.page.js";

// ✅ NEW
import { mountStatistics, refreshStatistics } from "./pages/statistics.page.js";

const $ = (s) => document.querySelector(s);
const $$ = (s) => Array.from(document.querySelectorAll(s));

let currentPage = "inventory";
let currentParams = {};

const pages = {
    inventory: { mount: mountInventory, refresh: refreshInventory },
    schedule: { mount: mountSchedule, refresh: refreshSchedule },
    "schedule-add": { mount: mountScheduleAdd, refresh: null },
    "schedule-detail": { mount: mountScheduleDetail, refresh: null },
    "schedule-edit": { mount: mountScheduleEdit, refresh: null },

    // ✅ NEW
    statistics: { mount: mountStatistics, refresh: refreshStatistics },
};

const titleMap = {
    inventory: { title: "Kho Quản Lý Máu", crumb: "Trang chủ / Kho quản lý máu" },
    schedule: { title: "Quản lý Lịch Hiến Máu", crumb: "Trang chủ / Quản lý lịch" },
    "schedule-add": { title: "Thêm Lịch Hiến Máu Mới", crumb: "Trang chủ / Quản lý lịch / Thêm mới" },
    "schedule-detail": { title: "Chi Tiết Lịch Hiến Máu", crumb: "Trang chủ / Quản lý lịch / Chi tiết" },
    "schedule-edit": { title: "Cập Nhật Lịch Hiến Máu", crumb: "Trang chủ / Quản lý lịch / Sửa" },

    // ✅ NEW
    statistics: { title: "Thống Kê Kho Máu", crumb: "Trang chủ / Thống kê" },
};

function setHeader(page) {
    const meta = titleMap[page] || { title: "Admin Panel", crumb: "" };
    const t = $("#pageTitle");
    const c = $("#breadcrumb");
    if (t) t.textContent = meta.title;
    if (c) c.textContent = meta.crumb;
}

function showPage(page, params = {}) {
    if (!pages[page]) page = "inventory";

    // hide all
    Object.keys(pages).forEach((p) => {
        const el = $(`#page-${p}`);
        if (!el) return;
        el.classList.add("hidden");
        el.hidden = true;
    });

    // show target
    const target = $(`#page-${page}`);
    if (target) {
        target.classList.remove("hidden");
        target.hidden = false;
    }

    currentPage = page;
    currentParams = params;

    setHeader(page);

    // mount page (dynamic pages should re-render each time)
    pages[page].mount?.(target, params);

    // sidebar active state
    $$(".nav__item[data-page]").forEach((a) => {
        a.classList.toggle("active", a.getAttribute("data-page") === page);
    });
}

// expose nav for other pages
window.__adminNav = {
    show: (page, params = {}) => showPage(page, params),
    refresh: () => pages[currentPage]?.refresh?.($(`#page-${currentPage}`), currentParams),
};

// sidebar click
$$(".nav__item[data-page]").forEach((a) => {
    a.addEventListener("click", (e) => {
        e.preventDefault();
        const page = a.getAttribute("data-page");
        showPage(page, {});
    });
});

// listen custom event
document.addEventListener("admin:navigate", (e) => {
    const page = e.detail?.page;
    const params = e.detail?.params || {};
    if (page) showPage(page, params);
});

// top refresh
$("#btnRefresh")?.addEventListener("click", () => window.__adminNav.refresh());

// init
showPage("inventory", {});
