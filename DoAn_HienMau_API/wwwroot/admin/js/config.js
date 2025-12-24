// wwwroot/admin/js/config.js
export function getBaseUrl() {
    const cfg = window.ADMIN_CFG || {};
    // nếu không set baseUrl thì dùng đúng origin hiện tại (vd: http://localhost:5081)
    return cfg.baseUrl || location.origin;
}

export function getToken() {
    return localStorage.getItem("token") || "";
}
