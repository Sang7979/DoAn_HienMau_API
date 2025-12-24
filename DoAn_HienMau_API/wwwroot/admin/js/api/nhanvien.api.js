// wwwroot/admin/js/api/nhanvien.api.js
import { http } from "./http.js";

export const nhanVienApi = {
    // chỉnh endpoint nếu controller khác
    ds: () => http.get("/api/NhanVien"),
};
