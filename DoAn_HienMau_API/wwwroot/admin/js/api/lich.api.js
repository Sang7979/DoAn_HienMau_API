// wwwroot/admin/js/api/lich.api.js
import { http, apiFetch } from "./http.js";

// ===== helpers =====
function yyyy_mm_dd(d) {
    const dt = new Date(d);
    const y = dt.getFullYear();
    const m = String(dt.getMonth() + 1).padStart(2, "0");
    const day = String(dt.getDate()).padStart(2, "0");
    return `${y}-${m}-${day}`;
}

function iso(d) {
    const dt = new Date(d);
    return dt.toISOString();
}

// Monday as start
function weekRange(date = new Date()) {
    const d = new Date(date);
    const day = d.getDay(); // 0=CN..6=T7
    const diffToMon = day === 0 ? -6 : 1 - day;

    const start = new Date(d);
    start.setDate(d.getDate() + diffToMon);
    start.setHours(0, 0, 0, 0);

    const end = new Date(start);
    end.setDate(start.getDate() + 6);
    end.setHours(23, 59, 59, 999);

    return { start, end };
}

function is404(err) {
    const msg = String(err?.message || err || "");
    return msg.includes("API 404") || msg.includes("404 (Not Found)") || msg.includes("404");
}

async function tryGet(paths = []) {
    let lastErr = null;
    for (const p of paths) {
        try {
            return await http.get(p);
        } catch (e) {
            lastErr = e;
            if (!is404(e)) throw e; // lỗi khác 404 thì ném luôn
        }
    }
    console.warn("All endpoints 404. Tried:", paths);
    return null;
}

// map ThuTrongTuan từ ngày yyyy-mm-dd
function thuTrongTuanFromDate(dateStr) {
    // dateStr: "2025-12-25"
    const dt = new Date(dateStr);
    if (Number.isNaN(dt.getTime())) return "";
    const map = ["Chủ nhật", "Thứ 2", "Thứ 3", "Thứ 4", "Thứ 5", "Thứ 6", "Thứ 7"];
    return map[dt.getDay()] || "";
}

// ====== API methods ======
export const lichApi = {
    // ===================== GET LIST =====================
    danhSach() {
        return http.get("/api/LichHienMau");
    },

    theoNgay(date = new Date()) {
        const s = yyyy_mm_dd(date);
        return http.get(`/api/LichHienMau/ngay/${encodeURIComponent(s)}`);
    },

    theoTuan(a = new Date(), b = null) {
        let start, end;

        if (b) {
            start = new Date(a);
            end = new Date(b);
        } else {
            const r = weekRange(a);
            start = r.start;
            end = r.end;
        }

        const qs = `start=${encodeURIComponent(iso(start))}&end=${encodeURIComponent(iso(end))}`;
        return http.get(`/api/LichHienMau/tuan?${qs}`);
    },

    theoThang(month, year) {
        return http.get(`/api/LichHienMau/thang/${encodeURIComponent(month)}/${encodeURIComponent(year)}`);
    },

    // ===================== CRUD =====================
    xoa(id) {
        return http.del(`/api/LichHienMau/${encodeURIComponent(id)}`);
    },

    tao(payload) {
        // payload là object => http.js tự JSON stringify
        return http.post("/api/LichHienMau", payload);
    },

    // cập nhật lịch (PUT)
    capNhat(id, payload) {
        // đảm bảo có thuTrongTuan nếu backend require
        const p = { ...(payload || {}) };

        // backend bạn báo lỗi ThuTrongTuan required -> luôn set
        if (!p.thuTrongTuan) {
            // ưu tiên lấy từ ngayHien (yyyy-mm-dd)
            const dateStr = p.ngayHien || p.NgayHien;
            p.thuTrongTuan = dateStr ? thuTrongTuanFromDate(dateStr) : "";
        }

        return http.put(`/api/LichHienMau/${encodeURIComponent(id)}`, p);
    },

    // ===================== DETAIL =====================
    chiTiet(id) {
        return http.get(`/api/LichHienMau/${encodeURIComponent(id)}`);
    },

    // ✅ danh sách nhân viên (để chọn ở trang edit)
    // đổi route nếu backend bạn khác
    dsNhanVien() {
        return http.get("/api/NhanVien");
    },

    // ✅ lưu nhân viên phụ trách theo lịch (cần backend có endpoint)
    // body: [1,2,3]
    capNhatNhanVien(id, staffIds = []) {
        // thử vài route hay dùng; cái nào tồn tại thì chạy
        return apiFetch(`/api/LichHienMau/${encodeURIComponent(id)}/nhanvien`, {
            method: "PUT",
            body: staffIds,
        }).catch(async (e) => {
            // nếu route này không có, thử route khác
            if (!is404(e)) throw e;
            return apiFetch(`/api/LichHienMau/${encodeURIComponent(id)}/nhan-vien`, {
                method: "PUT",
                body: staffIds,
            });
        });
    },

    // ✅ nhân viên theo lịch: thử nhiều route (detail dùng để hiển thị)
    async nhanVien(id) {
        const x = await tryGet([
            `/api/LichHienMau/${id}/nhanvien`,
            `/api/LichHienMau/${id}/nhan-vien`,
            `/api/LichHienMau/${id}/nhan-vien-phu-trach`,
            `/api/NhanVien/lich/${id}`,
            `/api/NhanVien/theo-lich/${id}`,
        ]);
        return x ?? [];
    },

    // ✅ đăng ký theo lịch: thử nhiều route (detail dùng để hiển thị)
    async dangKy(id) {
        const x = await tryGet([
            `/api/LichHienMau/${id}/dangky`,
            `/api/LichHienMau/${id}/dang-ky`,
            `/api/DangKyHienMau/lich/${id}`,
            `/api/DangKyHienMau/theo-lich/${id}`,
            `/api/DangKyHienMau/by-lich/${id}`,
        ]);
        return x ?? [];
    },
};
