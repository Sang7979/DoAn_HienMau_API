// wwwroot/admin/js/api/http.js
import { getBaseUrl, getToken } from "../config.js";

/**
 * apiFetch: fetch wrapper (hỗ trợ JWT hoặc Cookie)
 * - Có token => gửi Authorization Bearer
 * - Luôn credentials: "include" để cookie auth cũng chạy
 */
export async function apiFetch(path, opts = {}) {
    const baseUrl = getBaseUrl();
    const url = `${baseUrl}${path}`;

    const headers = { Accept: "application/json", ...(opts.headers || {}) };

    const token = getToken();
    if (token) headers["Authorization"] = `Bearer ${token}`;

    // Nếu body là object và chưa set Content-Type thì set JSON
    let body = opts.body;
    const isBodyObject =
        body !== undefined &&
        body !== null &&
        typeof body === "object" &&
        !(body instanceof FormData) &&
        !(body instanceof Blob);

    if (isBodyObject && !headers["Content-Type"]) {
        headers["Content-Type"] = "application/json";
        body = JSON.stringify(body);
    }

    const res = await fetch(url, {
        method: opts.method || "GET",
        headers,
        body,
        credentials: "include",
    });

    if (!res.ok) {
        const text = await res.text().catch(() => "");
        throw new Error(`API ${res.status}: ${text || res.statusText}`);
    }

    const ct = res.headers.get("content-type") || "";
    if (ct.includes("application/json")) return res.json();
    return res.text();
}

/**
 * http helper: dùng giống axios-lite
 */
export const http = {
    get: (p) => apiFetch(p, { method: "GET" }),
    post: (p, b) => apiFetch(p, { method: "POST", body: b }),
    put: (p, b) => apiFetch(p, { method: "PUT", body: b }),
    del: (p) => apiFetch(p, { method: "DELETE" }),
};
