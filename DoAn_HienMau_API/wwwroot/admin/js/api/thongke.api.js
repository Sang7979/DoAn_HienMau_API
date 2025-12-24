// wwwroot/admin/js/api/thongke.api.js
const cfg = window.MANAGER_CFG || {};
const baseUrl = cfg.baseUrl || location.origin;

function getToken() {
    return localStorage.getItem("token") || "";
}

async function apiFetch(url, opts = {}) {
    const token = getToken();
    const headers = { ...(opts.headers || {}) };
    if (token) headers["Authorization"] = `Bearer ${token}`;

    const res = await fetch(url, {
        ...opts,
        headers,
        credentials: "include",
    });

    // cố gắng parse json nếu có
    const ct = res.headers.get("content-type") || "";
    const isJson = ct.includes("application/json");
    const data = isJson ? await res.json().catch(() => null) : await res.text().catch(() => null);

    if (!res.ok) {
        const msg = (data && (data.message || data.error)) || res.statusText || "Request failed";
        throw new Error(msg);
    }
    return data;
}

function qs(obj = {}) {
    const p = new URLSearchParams();
    Object.entries(obj).forEach(([k, v]) => {
        if (v === null || v === undefined || v === "") return;
        p.set(k, String(v));
    });
    const s = p.toString();
    return s ? `?${s}` : "";
}

/**
 * ✅ Bạn sửa endpoint ở đây cho khớp backend của bạn
 * Gợi ý chuẩn:
 *  - GET /api/ThongKeKhoMau/summary?mode=month&date=2025-12
 *  - GET /api/ThongKeKhoMau/transactions?mode=month&date=2025-12&type=all
 */
export const thongKeApi = {
    async summary({ mode, date }) {
        return apiFetch(`${baseUrl}/api/ThongKeKhoMau/summary${qs({ mode, date })}`);
    },
    async transactions({ mode, date, type }) {
        return apiFetch(`${baseUrl}/api/ThongKeKhoMau/transactions${qs({ mode, date, type })}`);
    },
};
