// wwwroot/admin/js/api/kho.api.js
import { http } from "./http.js";

export const khoApi = {
    // tên mới (đẹp)
    tongHop() {
        return http.get("/api/KhoMau/tonghop");
    },
    canhBao(days = 7) {
        return http.get(`/api/KhoMau/canhbao?days=${encodeURIComponent(days)}`);
    },
    tieuHuy(dsMaKho = [], lyDo = "") {
        return http.post("/api/KhoMau/tieu-huy", { dsMaKho, lyDo });
    },

    // alias tên cũ cho tương thích
    tonghop() {
        return this.tongHop();
    },
    canhbao(days = 7) {
        return this.canhBao(days);
    },
    tieuhuy(dsMaKho = [], lyDo = "") {
        return this.tieuHuy(dsMaKho, lyDo);
    },
};

// Nếu code cũ import { KhoApi } thì vẫn chạy:
export const KhoApi = khoApi;
