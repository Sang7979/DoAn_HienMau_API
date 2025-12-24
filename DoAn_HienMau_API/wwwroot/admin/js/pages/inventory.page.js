// wwwroot/admin/js/pages/inventory.page.js
import { khoApi } from "../api/kho.api.js";
import { toast } from "../ui/toast.js";

const $ = (s, root = document) => root.querySelector(s);

function toInt(x) {
    const n = parseInt(String(x ?? "0"), 10);
    return Number.isFinite(n) ? n : 0;
}

function normalizeData(raw) {
    return raw?.data ?? raw?.items ?? raw ?? {};
}

function renderInventory(raw, root = document) {
    const data = normalizeData(raw);

    const total = toInt(data?.tongSoTui);
    const unit = data?.donVi || "1 túi ~ 250-450ml";

    const totalEl = $("#totalBags", root);
    const unitEl = $("#unitTextValue", root);
    const grid = $("#bloodGrid", root);

    if (totalEl) totalEl.textContent = `${total} túi máu`;
    if (unitEl) unitEl.textContent = `Đơn vị: ${unit}`;
    if (!grid) return;

    const ton = data?.tonKhoTheoNhom || {};
    const groups = ["A+", "A-", "B+", "B-", "O+", "O-", "AB+", "AB-"];

    grid.innerHTML = "";
    groups.forEach((g) => {
        const c = toInt(ton[g]);
        const card = document.createElement("div");
        card.className = "bloodCard";
        card.innerHTML = `
      <div class="bloodCard__type">${g}</div>
      <div class="bloodCard__count">${c} túi</div>
    `;
        grid.appendChild(card);
    });
}

function wireActionCards(root = document) {
    // tránh gắn listener lại nhiều lần khi refresh
    root.querySelectorAll(".actionCard[data-action]").forEach((card) => {
        if (card.dataset.wired === "1") return;
        card.dataset.wired = "1";

        card.addEventListener("click", () => {
            const act = card.getAttribute("data-action");

            // ✅ bấm "Thống kê" trong Kho quản lý máu => qua form thống kê kho máu
            if (act === "thongke") {
                if (window.__adminNav?.show) {
                    window.__adminNav.show("statistics");
                } else {
                    document.dispatchEvent(
                        new CustomEvent("admin:navigate", { detail: { page: "statistics" } })
                    );
                }
                return;
            }

            // (Tuỳ bạn) các nút khác
            if (act === "nhap") {
                toast("Nhập máu: bạn tự nối page/flow");
                return;
            }
            if (act === "xuat") {
                toast("Xuất máu: bạn tự nối page/flow");
                return;
            }
            if (act === "canhbao") {
                toast("Cảnh báo: bạn tự nối page/flow");
                return;
            }
        });
    });
}

async function loadInventory(root = document) {
    const totalEl = $("#totalBags", root);
    const grid = $("#bloodGrid", root);

    if (totalEl) totalEl.textContent = "Đang tải...";
    if (grid) grid.innerHTML = `<div class="loadingBox">Đang tải tồn kho...</div>`;

    try {
        const data = await khoApi.tongHop();
        renderInventory(data, root);
    } catch (e) {
        console.error(e);
        if (totalEl) totalEl.textContent = "-- túi máu";
        if (grid) {
            grid.innerHTML = `
        <div class="emptyState">
          <div class="emptyState__title">Không tải được dữ liệu kho</div>
          <div class="emptyState__sub">${e?.message || e}</div>
        </div>
      `;
        }
        toast("Lỗi tải kho: " + (e?.message || e));
    }
}

// ✅ app.js của bạn gọi mount/refresh từ pages map
export async function mountInventory(root, params = {}) {
    // root thường là div page-inventory, nhưng nếu bạn truyền document cũng ok
    const scope = root || document;
    wireActionCards(scope);
    await loadInventory(scope);
}

export async function refreshInventory(root, params = {}) {
    const scope = root || document;
    await loadInventory(scope);
}
