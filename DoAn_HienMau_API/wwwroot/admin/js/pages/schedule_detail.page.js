// wwwroot/admin/js/pages/schedule_detail.page.js
import { lichApi } from "../api/lich.api.js";
import { toast } from "../ui/toast.js";

const $ = (s, root = document) => root.querySelector(s);

function safe(x, fb = "") {
    return x === null || x === undefined ? fb : String(x);
}

function fmtDate(d) {
    const dt = new Date(d);
    if (Number.isNaN(dt.getTime())) return safe(d);
    const dd = String(dt.getDate()).padStart(2, "0");
    const mm = String(dt.getMonth() + 1).padStart(2, "0");
    const yy = dt.getFullYear();
    return `${dd}/${mm}/${yy}`;
}

function normalizeArr(raw) {
    if (Array.isArray(raw)) return raw;
    return raw?.items || raw?.data || raw?.result || raw?.value || [];
}

function pct(a, b) {
    const x = Number(a || 0);
    const y = Number(b || 0);
    if (y <= 0) return 0;
    return Math.max(0, Math.min(100, Math.round((x / y) * 100)));
}

/** =========================
 *  BaseUrl + fetch fallback
 *  ========================= */
function getBaseUrl() {
    const cfg = window.MANAGER_CFG || {};
    return cfg.baseUrl || location.origin; // thường là http://localhost:5081
}

function getToken() {
    return localStorage.getItem("token") || "";
}

async function apiFetchJson(path, opts = {}) {
    const baseUrl = getBaseUrl();
    const token = getToken();
    const headers = { ...(opts.headers || {}) };
    if (token) headers["Authorization"] = `Bearer ${token}`;
    if (!headers["Content-Type"] && opts.body) headers["Content-Type"] = "application/json";

    const res = await fetch(`${baseUrl}${path}`, {
        ...opts,
        headers,
        credentials: "include",
    });

    if (!res.ok) {
        const txt = await res.text().catch(() => "");
        const msg = txt || `${res.status} ${res.statusText}`;
        const err = new Error(msg);
        err.status = res.status;
        throw err;
    }
    return res.json();
}

/** =========================
 *  Pick đúng shape dữ liệu
 *  ========================= */
function pickSchedule(detail) {
    // các shape hay gặp:
    // 1) detail là lịch luôn
    // 2) { lich: {...}, nhanVienPhanCong: [...] }
    // 3) { data: {...} } hoặc { result: {...} }
    return (
        detail?.lich ||
        detail?.schedule ||
        detail?.data ||
        detail?.result ||
        detail
    );
}

function pickStaff(detail) {
    // ưu tiên key đúng của bạn: nhanVienPhanCong
    return (
        detail?.nhanVienPhanCong ||
        detail?.dsNhanVien ||
        detail?.nhanViens ||
        detail?.nhanVienPhuTrach ||
        detail?.staffs ||
        detail?.staff ||
        []
    );
}

function pickRegs(detail) {
    return (
        detail?.dsDangKy ||
        detail?.dangKy ||
        detail?.registrations ||
        detail?.dsNguoiDangKy ||
        detail?.nguoiDangKy ||
        detail?.itemsDangKy ||
        []
    );
}

/** =========================
 *  FE local cache fallback
 *  ========================= */
const staffCacheKey = (id) => `schedule_staff_${id}`;

function cacheStaffIds(id, ids = []) {
    try {
        localStorage.setItem(staffCacheKey(id), JSON.stringify(ids || []));
    } catch { }
}

function readCachedStaffIds(id) {
    try {
        return JSON.parse(localStorage.getItem(staffCacheKey(id)) || "[]") || [];
    } catch {
        return [];
    }
}

async function buildCachedStaffObjects(id) {
    const ids = readCachedStaffIds(id);
    if (!ids.length) return [];
    try {
        // API danh sách nhân viên toàn hệ thống
        const all = await lichApi.dsNhanVien?.();
        const arr = normalizeArr(all);
        const set = new Set(ids.map((x) => String(x)));
        return arr.filter((s) =>
            set.has(String(s?.maNhanVien ?? s?.id ?? s?.Id ?? s?.ma ?? s?.Ma))
        );
    } catch {
        return [];
    }
}

/** =========================
 *  UI
 *  ========================= */
function buildUI() {
    return `
  <div class="row" style="align-items:center;gap:10px;">
    <button class="iconbtn" id="btnBack" title="Quay lại" aria-label="Back" type="button">
      <svg viewBox="0 0 24 24" fill="none" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
        <path d="M15 18l-6-6 6-6"></path>
      </svg>
    </button>

    <div class="hgroup">
      <h2 style="margin:0;">Chi Tiết Lịch Hiến Máu</h2>
      <p class="muted" style="margin:4px 0 0;">Trang chủ / Quản lý lịch / Chi tiết</p>
    </div>

    <div style="margin-left:auto;display:flex;gap:10px;">
      <button class="btnGhost" id="btnExport" type="button">Xuất báo cáo</button>
      <button class="btnPrimary" id="btnEdit" type="button">Sửa lịch</button>
    </div>
  </div>

  <div class="bloodCard" id="detailCard" style="margin-top:12px;padding:14px;">
    <div class="loadingBox">Đang tải chi tiết...</div>
  </div>

  <div style="margin-top:14px;display:grid;grid-template-columns:1fr 1fr;gap:14px;align-items:start;">
    <div class="bloodCard" style="padding:14px;">
      <div class="row" style="justify-content:space-between;align-items:center;">
        <div>
          <div style="font-weight:900;">Nhân viên phân công</div>
          <div class="muted small">Danh sách nhân viên phụ trách lịch này</div>
        </div>
        <span class="pill" id="staffCountPill"><span class="pill__dot"></span><span>0</span></span>
      </div>
      <div id="staffBox" style="margin-top:10px;" class="muted">Đang tải...</div>
    </div>

    <div class="bloodCard" style="padding:14px;">
      <div class="row" style="justify-content:space-between;align-items:center;gap:10px;">
        <div>
          <div style="font-weight:900;">Danh sách người đăng ký</div>
          <div class="muted small">Người dùng đã đăng ký theo lịch</div>
        </div>
        <input id="regSearch" placeholder="Tìm tên, SĐT..." style="max-width:260px;" />
      </div>

      <div id="regBox" style="margin-top:10px;" class="muted">Đang tải...</div>
    </div>
  </div>
  `;
}

function renderDetail(root, detail, id) {
    const d = pickSchedule(detail);

    const soLuong = Number(d?.soLuongToiDa ?? d?.soLuong ?? d?.soLuongMax ?? 0);
    const daDangKy = Number(d?.soLuongDaDangKy ?? d?.daDangKy ?? d?.soLuongDangKy ?? 0);
    const p = pct(daDangKy, soLuong || 0);

    const html = `
    <div style="text-align:center;font-size:22px;font-weight:900;">
      ${safe(d?.tieuDe, "Lịch hiến máu")}
      <div class="muted" style="font-size:13px;font-weight:600;margin-top:4px;">
        • ${safe(d?.vaiTro || d?.vaiTroToChuc || d?.loaiToChuc, "-")}
      </div>
    </div>

    <div style="margin-top:14px;display:grid;grid-template-columns:repeat(4,1fr);gap:12px;">
      <div class="bloodCard" style="padding:12px;">
        <div class="muted small">ĐƠN VỊ TỔ CHỨC</div>
        <div style="font-weight:900;">${safe(d?.benhVien, "-")}</div>
      </div>

      <div class="bloodCard" style="padding:12px;">
        <div class="muted small">THỜI GIAN</div>
        <div style="font-weight:900;">${fmtDate(d?.ngayHien)}</div>
        <div class="muted">${safe(d?.thoiGianBatDau, "")} - ${safe(d?.thoiGianKetThuc, "")}</div>
        <div class="muted small" style="margin-top:4px;">${safe(d?.thuTrongTuan, "")}</div>
      </div>

      <div class="bloodCard" style="padding:12px;">
        <div class="muted small">ĐỊA ĐIỂM</div>
        <div style="font-weight:900;">${safe(d?.diaDiem, "-")}</div>
      </div>

      <div class="bloodCard" style="padding:12px;">
        <div class="row" style="justify-content:space-between;align-items:center;">
          <div>
            <div class="muted small">MÃ SỰ KIỆN</div>
            <div style="font-weight:900;">#${safe(id)}</div>
          </div>
          <div style="text-align:right;">
            <div class="muted small">ĐÃ ĐĂNG KÝ</div>
            <div style="font-weight:900;">${daDangKy}/${soLuong || "-"}</div>
          </div>
        </div>

        <div class="bar" style="margin-top:8px;">
          <div class="bar__fill" style="width:${p}%"></div>
        </div>
        <div class="muted small" style="margin-top:8px;">
          ${soLuong ? `Còn ${Math.max(0, soLuong - daDangKy)} lượt đăng ký khả dụng` : "Không giới hạn"}
        </div>
      </div>
    </div>
  `;

    $("#detailCard", root).innerHTML = html;
}

function renderStaff(root, raw) {
    const box = $("#staffBox", root);
    const pill = $("#staffCountPill span:last-child", root);
    const arr = normalizeArr(raw);

    if (pill) pill.textContent = String(arr.length);

    if (!arr.length) {
        box.innerHTML = `<div class="muted">Chưa có nhân viên phân công.</div>`;
        return;
    }

    box.innerHTML = `
    <div style="display:flex;flex-direction:column;gap:10px;">
      ${arr
            .map((x) => {
                const ten = safe(x?.hoTen || x?.ten || x?.fullName, "Nhân viên");
                const role = safe(x?.vaiTro || x?.chucVu, "");
                const sdt = safe(x?.soDienThoai || x?.sdt, "");
                return `
            <div class="row" style="align-items:center;justify-content:space-between;">
              <div style="min-width:0;">
                <div style="font-weight:900;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;">${ten}</div>
                <div class="muted small" style="white-space:nowrap;overflow:hidden;text-overflow:ellipsis;">
                  ${role ? safe(role) : "Phân công"} ${sdt ? "• " + sdt : ""}
                </div>
              </div>
              <span class="muted">👤</span>
            </div>
          `;
            })
            .join("")}
    </div>
  `;
}

function renderRegs(root, raw) {
    const box = $("#regBox", root);
    const arr = normalizeArr(raw);

    const table = (rows) => `
    <div style="overflow:auto;">
      <table style="width:100%;border-collapse:collapse;table-layout:fixed;">
        <colgroup>
          <col style="width:40%;">
          <col style="width:18%;">
          <col style="width:22%;">
          <col style="width:20%;">
        </colgroup>

        <thead>
          <tr class="muted small" style="text-align:left;">
            <th style="padding:10px 8px;">HỌ VÀ TÊN</th>
            <th style="padding:10px 8px;">SỐ ĐIỆN THOẠI</th>
            <th style="padding:10px 8px;">GIỜ ĐĂNG KÝ</th>
            <th style="padding:10px 8px;text-align:right;">TRẠNG THÁI</th>
          </tr>
        </thead>

        <tbody>
          ${rows
            .map((x) => {
                const ten = safe(x?.hoTen || x?.tenNguoiDung || x?.ten, "-");
                const sdt = safe(x?.soDienThoai || x?.sdt, "-");
                const gio = safe(x?.gioDangKy || x?.thoiGianDangKy || x?.thoiGian || x?.createdAt || "", "");
                const st = safe(x?.trangThai || x?.status, "Chờ duyệt");

                return `
                <tr>
                  <td style="padding:10px 8px;border-top:1px solid #eee;font-weight:800;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;">
                    ${ten}
                  </td>
                  <td style="padding:10px 8px;border-top:1px solid #eee;white-space:nowrap;">
                    ${sdt}
                  </td>
                  <td style="padding:10px 8px;border-top:1px solid #eee;white-space:nowrap;">
                    ${gio}
                  </td>
                  <td style="padding:10px 8px;border-top:1px solid #eee;text-align:right;white-space:nowrap;">
                    <span class="muted" style="font-weight:700;">${st}</span>
                  </td>
                </tr>
              `;
            })
            .join("")}
        </tbody>
      </table>
    </div>
  `;

    if (!arr.length) {
        box.innerHTML = `<div class="muted">Chưa có người đăng ký.</div>`;
    } else {
        box.innerHTML = table(arr);
    }

    const inp = $("#regSearch", root);
    if (inp && !inp.__wired) {
        inp.__wired = true;
        inp.addEventListener("input", () => {
            const q = (inp.value || "").trim().toLowerCase();
            const filtered = !q
                ? arr
                : arr.filter((x) => {
                    const t = `${safe(x?.hoTen || x?.tenNguoiDung || x?.ten)} ${safe(x?.soDienThoai || x?.sdt)}`.toLowerCase();
                    return t.includes(q);
                });

            box.innerHTML = filtered.length ? table(filtered) : `<div class="muted">Không có kết quả.</div>`;
        });
    }
}

function goBackToSchedule() {
    if (window.__adminNav?.show) return window.__adminNav.show("schedule");
    document.dispatchEvent(new CustomEvent("admin:navigate", { detail: { page: "schedule" } }));
}

/** =========================
 *  Data loaders (robust)
 *  ========================= */
async function loadDetail(id) {
    // ưu tiên lichApi.chiTiet (nếu nó đã đúng endpoint)
    try {
        if (typeof lichApi.chiTiet === "function") return await lichApi.chiTiet(id);
    } catch { }

    // fallback: endpoint giống Flutter bạn đang dùng
    try {
        return await apiFetchJson(`/api/LichHienMau/chitiet/${id}`);
    } catch { }

    // fallback cuối
    return await apiFetchJson(`/api/LichHienMau/${id}`);
}

async function loadStaff(id, detail) {
    // 1) thử api riêng (nếu lichApi có)
    try {
        if (typeof lichApi.nhanVien === "function") {
            const r = await lichApi.nhanVien(id);
            if (normalizeArr(r).length) return r;
        }
    } catch { }

    // 2) thử fetch trực tiếp vài endpoint hay gặp
    const tryPaths = [
        `/api/LichHienMau/${id}/nhanvien`,
        `/api/LichHienMau/${id}/phancong`,
        `/api/LichHienMau/${id}/staff`,
    ];

    for (const p of tryPaths) {
        try {
            const r = await apiFetchJson(p);
            if (normalizeArr(r).length) return r;
        } catch { }
    }

    // 3) fallback từ chi tiết
    const fb = pickStaff(detail);
    if (normalizeArr(fb).length) return fb;

    // 4) fallback cache FE
    const cachedObjs = await buildCachedStaffObjects(id);
    return cachedObjs;
}

async function loadRegs(id, detail) {
    // 1) thử lichApi.dangKy (nếu có)
    try {
        if (typeof lichApi.dangKy === "function") {
            const r = await lichApi.dangKy(id);
            if (normalizeArr(r).length) return r;
        }
    } catch { }

    // 2) thử fetch trực tiếp vài endpoint hay gặp
    const tryPaths = [
        `/api/LichHienMau/${id}/dangky`,
        `/api/LichHienMau/${id}/dsdangky`,
        `/api/DangKyHienMau/theolich/${id}`,
        `/api/DangKyHienMau/lich/${id}`,
    ];

    for (const p of tryPaths) {
        try {
            const r = await apiFetchJson(p);
            if (normalizeArr(r).length) return r;
        } catch { }
    }

    // 3) fallback từ chi tiết
    const fb = pickRegs(detail);
    return fb;
}

export async function mountScheduleDetail(root, params = {}) {
    root.innerHTML = buildUI();
    $("#btnBack", root)?.addEventListener("click", goBackToSchedule);

    const id = params?.id ?? params?.maLich ?? params?.MaLich;
    if (!id) {
        $("#detailCard", root).innerHTML =
            `<div class="emptyState"><div class="emptyState__title">Thiếu mã lịch</div><div class="emptyState__sub">Không nhận được params.id</div></div>`;
        $("#staffBox", root).innerHTML = `<div class="muted">--</div>`;
        $("#regBox", root).innerHTML = `<div class="muted">--</div>`;
        return;
    }

    $("#btnEdit", root)?.addEventListener("click", () => {
        if (window.__adminNav?.show) window.__adminNav.show("schedule-edit", { id });
        else document.dispatchEvent(new CustomEvent("admin:navigate", { detail: { page: "schedule-edit", params: { id } } }));
    });

    $("#btnExport", root)?.addEventListener("click", () => toast("Xuất báo cáo (demo)"));

    try {
        const detail = await loadDetail(id);
        renderDetail(root, detail, id);

        const staffRaw = await loadStaff(id, detail);
        renderStaff(root, staffRaw);

        // cache staff ids để fallback FE lần sau
        try {
            const staffArr = normalizeArr(staffRaw);
            const ids = staffArr
                .map((x) => x?.maNhanVien ?? x?.id ?? x?.Id ?? x?.ma ?? x?.Ma)
                .filter((x) => x !== null && x !== undefined)
                .map((x) => Number(x))
                .filter((x) => Number.isFinite(x));
            if (ids.length) cacheStaffIds(id, ids);
        } catch { }

        const regRaw = await loadRegs(id, detail);
        renderRegs(root, regRaw);

        toast(`Đã tải chi tiết lịch #${id}`);
    } catch (e) {
        console.error(e);
        $("#detailCard", root).innerHTML = `
      <div class="emptyState">
        <div class="emptyState__title">Không tải được chi tiết</div>
        <div class="emptyState__sub">${safe(e?.message || e)}</div>
      </div>`;
        $("#staffBox", root).innerHTML = `<div class="muted">--</div>`;
        $("#regBox", root).innerHTML = `<div class="muted">--</div>`;
    }
}
