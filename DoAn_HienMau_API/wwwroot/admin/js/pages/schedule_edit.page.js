// wwwroot/admin/js/pages/schedule_edit.page.js
import { lichApi } from "../api/lich.api.js";
import { toast } from "../ui/toast.js";

const $ = (s, root = document) => root.querySelector(s);

function safe(x, fb = "") {
    return x === null || x === undefined ? fb : String(x);
}

function toInputDate(d) {
    const dt = new Date(d);
    if (Number.isNaN(dt.getTime())) return "";
    const y = dt.getFullYear();
    const m = String(dt.getMonth() + 1).padStart(2, "0");
    const dd = String(dt.getDate()).padStart(2, "0");
    return `${y}-${m}-${dd}`;
}

function toInputTime(t) {
    const s = safe(t, "").trim();
    if (!s) return "";
    const m = s.match(/^(\d{1,2}):(\d{2})/);
    if (!m) return s;
    return `${m[1].padStart(2, "0")}:${m[2]}`;
}

function normalizeArr(raw) {
    if (Array.isArray(raw)) return raw;
    return raw?.items || raw?.data || raw?.result || raw?.value || [];
}

// ===== BaseUrl + fetch fallback =====
function getBaseUrl() {
    const cfg = window.MANAGER_CFG || {};
    return cfg.baseUrl || location.origin;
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

// ===== Pick đúng shape dữ liệu =====
function pickSchedule(detail) {
    return detail?.lich || detail?.schedule || detail?.data || detail?.result || detail;
}
function pickStaff(detail) {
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

// ===== staff helpers =====
function staffId(x) {
    return x?.maNhanVien ?? x?.id ?? x?.Id ?? x?.userId ?? x?.ma ?? x?.Ma;
}
function staffName(x) {
    return safe(x?.hoTen || x?.ten || x?.fullName || x?.name, "Nhân viên");
}
function staffPhone(x) {
    return safe(x?.soDienThoai || x?.sdt || x?.phone, "");
}

function thuTrongTuanVN(ymd) {
    const d = new Date(ymd);
    const map = ["Chủ nhật", "Thứ 2", "Thứ 3", "Thứ 4", "Thứ 5", "Thứ 6", "Thứ 7"];
    return map[d.getDay()] || "Chủ nhật";
}

// ===== local cache fallback (FE only) =====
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
        const all = await loadAllStaff();
        const arr = normalizeArr(all);
        const set = new Set(ids.map((x) => String(x)));
        return arr.filter((s) => set.has(String(staffId(s))));
    } catch {
        return [];
    }
}

// ===== Robust loaders =====
async function loadDetail(id) {
    try {
        if (typeof lichApi.chiTiet === "function") return await lichApi.chiTiet(id);
    } catch { }

    // fallback thường dùng
    try {
        return await apiFetchJson(`/api/LichHienMau/chitiet/${id}`);
    } catch { }

    // fallback cuối
    return await apiFetchJson(`/api/LichHienMau/${id}`);
}

async function loadAllStaff() {
    // ưu tiên lichApi
    try {
        if (typeof lichApi.dsNhanVien === "function") return await lichApi.dsNhanVien();
    } catch { }

    // thử vài endpoint hay gặp
    const tryPaths = [
        `/api/NhanVien`,
        `/api/NhanVien/danhsach`,
        `/api/NhanVien/list`,
        `/api/LichHienMau/nhanvien`,
        `/api/Staff`,
    ];

    for (const p of tryPaths) {
        try {
            const r = await apiFetchJson(p);
            const arr = normalizeArr(r);
            if (arr.length) return r;
        } catch { }
    }

    return [];
}

async function loadAssignedStaff(id, detail) {
    // 1) api riêng nếu có
    try {
        if (typeof lichApi.nhanVien === "function") {
            const r = await lichApi.nhanVien(id);
            if (normalizeArr(r).length) return r;
        }
    } catch { }

    // 2) fetch trực tiếp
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

    // 3) fallback từ detail
    const fb = pickStaff(detail);
    if (normalizeArr(fb).length) return fb;

    // 4) cache FE
    return await buildCachedStaffObjects(id);
}

async function saveAssignedStaff(id, staffIds) {
    // ưu tiên lichApi.capNhatNhanVien
    try {
        if (typeof lichApi.capNhatNhanVien === "function") {
            await lichApi.capNhatNhanVien(id, staffIds);
            return true;
        }
    } catch (e) {
        console.warn("lichApi.capNhatNhanVien fail:", e);
    }

    // fallback endpoint hay gặp
    const payload = JSON.stringify(staffIds || []);
    const tryReqs = [
        { method: "PUT", path: `/api/LichHienMau/${id}/nhanvien` },
        { method: "PUT", path: `/api/LichHienMau/${id}/phancong` },
        { method: "POST", path: `/api/LichHienMau/${id}/nhanvien` },
        { method: "POST", path: `/api/LichHienMau/${id}/phancong` },
    ];

    for (const r of tryReqs) {
        try {
            await apiFetchJson(r.path, { method: r.method, body: payload });
            return true;
        } catch (e) {
            // thử tiếp
        }
    }

    return false;
}

// ===== UI =====
function buildUI() {
    return `
  <style>
    .editGrid{display:grid;grid-template-columns:1.35fr 0.65fr;gap:14px;align-items:start;}
    @media (max-width: 1100px){.editGrid{grid-template-columns:1fr;}}
    .cardTitle{font-weight:900;margin:0;}
    .subtle{font-size:12px}
    .hr{border-top:1px solid #eee;margin:14px 0;}
    .form2{display:grid;grid-template-columns:1fr 1fr;gap:12px;}
    .field label{display:block;margin:0 0 6px;font-size:12px}
    .field input,.field select{width:100%;}
    .actionsTop{margin-left:auto;display:flex;gap:10px;align-items:center;}
    .muted2{color:#6b7280;}
    .list{display:flex;flex-direction:column;gap:8px;margin-top:10px;}
    .listItem{display:flex;align-items:center;justify-content:space-between;gap:10px;padding:10px;border:1px solid #eee;border-radius:14px;background:#fff;}
    .listItem .meta{min-width:0;}
    .listItem .meta .name{font-weight:900;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;}
    .listItem .meta .sub{font-size:12px}
    .miniBtn{padding:8px 10px;border-radius:10px;border:1px solid #eee;background:#fff;cursor:pointer;}
    .miniBtn[disabled]{opacity:.6;cursor:not-allowed;}
    .miniBtnPrimary{padding:8px 10px;border-radius:10px;border:1px solid transparent;background:#e53935;color:#fff;cursor:pointer;}
    .chipRow{display:flex;flex-wrap:wrap;gap:8px;}
    .chip{display:inline-flex;align-items:center;gap:8px;padding:7px 10px;border:1px solid #eee;border-radius:999px;background:#fff;}
    .chip b{font-weight:900;max-width:190px;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;}
    .chip .x{border:none;background:transparent;cursor:pointer;font-weight:900;line-height:1;}
    .stickyActions{position:sticky;bottom:0;background:linear-gradient(transparent, rgba(255,255,255,.95) 35%);padding-top:10px;}
    .twoButtons{display:flex;gap:10px;justify-content:flex-end;}
    .pillTiny{display:inline-flex;align-items:center;gap:8px;padding:6px 10px;border-radius:999px;background:#f3f4f6;font-weight:800;}
    .pillDot{width:8px;height:8px;border-radius:50%;background:#ef4444;display:inline-block;}
  </style>

  <div class="row" style="align-items:center;gap:10px;">
    <button class="iconbtn" id="btnBack" title="Quay lại" aria-label="Back" type="button">
      <svg viewBox="0 0 24 24" fill="none" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
        <path d="M15 18l-6-6 6-6"></path>
      </svg>
    </button>

    <div class="hgroup">
      <h2 style="margin:0;">Cập Nhật Lịch Hiến Máu</h2>
      <p class="muted" style="margin:4px 0 0;">Trang chủ / Quản lý lịch / Sửa lịch hiến máu</p>
    </div>

    <div class="actionsTop">
      <button class="btnGhost" id="btnCancel" type="button">Hủy bỏ</button>
      <button class="btnPrimary" id="btnSave" type="button">Lưu thay đổi</button>
    </div>
  </div>

  <div class="editGrid" style="margin-top:14px;">
    <div class="bloodCard" style="padding:14px;">
      <div>
        <h3 class="cardTitle">Thông tin sự kiện</h3>
        <div class="muted subtle">Sửa thông tin cơ bản của lịch</div>
      </div>

      <div class="hr"></div>

      <div class="form2">
        <div class="field" style="grid-column:1 / span 2;">
          <label class="muted2">Tiêu đề sự kiện</label>
          <input id="fTitle" placeholder="VD: Hiến máu vì cộng đồng..." />
        </div>

        <div class="field">
          <label class="muted2">Vai trò tổ chức</label>
          <select id="fVaiTro">
            <option value="Bệnh viện">Bệnh viện</option>
            <option value="Sự kiện">Sự kiện</option>
            <option value="Tổ chức">Tổ chức</option>
          </select>
        </div>

        <div class="field">
          <label class="muted2">Đơn vị tổ chức / Bệnh viện</label>
          <input id="fBenhVien" placeholder="VD: Bệnh viện Thống Nhất" />
        </div>

        <div class="field">
          <label class="muted2">Ngày diễn ra</label>
          <input id="fNgay" type="date" />
        </div>

        <div class="field">
          <label class="muted2">Loại hiến máu</label>
          <select id="fLoai">
            <option value="">-- Chọn --</option>
            <option value="Hiến máu toàn phần">Hiến máu toàn phần</option>
            <option value="Toàn phần 350ml">Toàn phần 350ml</option>
            <option value="Toàn phần 450ml">Toàn phần 450ml</option>
          </select>
        </div>

        <div class="field">
          <label class="muted2">Giờ bắt đầu</label>
          <input id="fStart" type="time" step="60" />
        </div>

        <div class="field">
          <label class="muted2">Giờ kết thúc</label>
          <input id="fEnd" type="time" step="60" />
        </div>

        <div class="field" style="grid-column:1 / span 2;">
          <label class="muted2">Địa điểm tổ chức</label>
          <input id="fDiaDiem" placeholder="VD: 1 Lý Thường Kiệt, Tân Bình" />
        </div>
      </div>

      <div class="hr"></div>

      <h3 class="cardTitle">Thiết lập số lượng</h3>
      <div class="muted subtle">Số lượng đăng ký và giới hạn</div>

      <div class="form2" style="margin-top:10px;">
        <div class="field">
          <label class="muted2">Số lượng đã đăng ký</label>
          <input id="fDaDangKy" disabled />
        </div>
        <div class="field">
          <label class="muted2">Số lượng tối đa</label>
          <input id="fSoLuong" type="number" min="0" />
        </div>
      </div>

      <div id="editLoading" class="loadingBox" style="margin-top:12px;">Đang tải dữ liệu...</div>
      <div id="editErr" class="muted" style="margin-top:10px;display:none;"></div>
    </div>

    <div class="bloodCard" style="padding:14px;">
      <div class="row" style="justify-content:space-between;align-items:center;">
        <div>
          <h3 class="cardTitle">Nhân viên phụ trách</h3>
          <div class="muted subtle">Chọn nhân viên tham gia hỗ trợ lịch</div>
        </div>
        <span class="pillTiny"><span class="pillDot"></span><span id="staffCount">0</span></span>
      </div>

      <div class="hr"></div>

      <div class="field">
        <label class="muted2">Tìm nhân viên (Tên, SĐT...)</label>
        <input id="staffSearch" placeholder="Gõ để tìm..." />
      </div>

      <div id="staffResults" class="list muted">Đang tải danh sách nhân viên...</div>

      <div class="hr"></div>

      <div class="muted subtle" style="margin-bottom:8px;">Đã chọn</div>
      <div id="staffSelected" class="chipRow muted">Chưa chọn nhân viên.</div>

      <div class="stickyActions">
        <div class="twoButtons">
          <button class="btnGhost" id="btnCancel2" type="button">Hủy bỏ</button>
          <button class="btnPrimary" id="btnSave2" type="button">Lưu thay đổi</button>
        </div>
      </div>
    </div>
  </div>
  `;
}

function goBackToDetail(id) {
    if (window.__adminNav?.show) return window.__adminNav.show("schedule-detail", { id });
    document.dispatchEvent(new CustomEvent("admin:navigate", { detail: { page: "schedule-detail", params: { id } } }));
}

export async function mountScheduleEdit(root, params = {}) {
    root.innerHTML = buildUI();

    const id = params?.id ?? params?.maLich ?? params?.MaLich;
    if (!id) {
        $("#editLoading", root).textContent = "Thiếu params.id";
        return;
    }

    const state = {
        allStaff: [],
        selected: [],
        saving: false,
    };

    const setCount = () => {
        $("#staffCount", root).textContent = String(state.selected.length);
    };

    const renderSelected = () => {
        const box = $("#staffSelected", root);

        if (!state.selected.length) {
            box.classList.add("muted");
            box.innerHTML = "Chưa chọn nhân viên.";
            setCount();
            return;
        }

        box.classList.remove("muted");
        box.innerHTML = state.selected
            .map((x) => {
                const idv = staffId(x);
                const name = staffName(x);
                const phone = staffPhone(x);
                return `
          <span class="chip" title="${name}">
            <b>${name}</b>
            <span class="muted subtle">${phone ? "• " + phone : ""}</span>
            <button class="x" type="button" data-remove="${safe(idv)}" title="Bỏ chọn">✕</button>
          </span>
        `;
            })
            .join("");

        box.querySelectorAll("button[data-remove]").forEach((btn) => {
            btn.addEventListener("click", () => {
                const rid = btn.getAttribute("data-remove");
                state.selected = state.selected.filter((s) => safe(staffId(s)) !== safe(rid));
                renderSelected();
                renderResults($("#staffSearch", root).value || "");
            });
        });

        setCount();
    };

    const renderResults = (query) => {
        const box = $("#staffResults", root);
        const q = (query || "").trim().toLowerCase();

        if (!state.allStaff.length) {
            box.classList.add("muted");
            box.innerHTML = "Không tải được danh sách nhân viên.";
            return;
        }

        const selectedIds = new Set(state.selected.map((x) => safe(staffId(x))));

        const list = !q
            ? state.allStaff.slice(0, 10)
            : state.allStaff
                .filter((x) => {
                    const t = `${staffName(x)} ${staffPhone(x)}`.toLowerCase();
                    return t.includes(q);
                })
                .slice(0, 30);

        if (!list.length) {
            box.classList.add("muted");
            box.innerHTML = "Không có kết quả.";
            return;
        }

        box.classList.remove("muted");
        box.innerHTML = list
            .map((x) => {
                const idv = staffId(x);
                const name = staffName(x);
                const phone = staffPhone(x);
                const disabled = selectedIds.has(safe(idv));
                return `
          <div class="listItem">
            <div class="meta">
              <div class="name">${name}</div>
              <div class="muted sub">${phone || ""}</div>
            </div>
            <button class="${disabled ? "miniBtn" : "miniBtnPrimary"}"
              type="button"
              data-add="${safe(idv)}"
              ${disabled ? "disabled" : ""}>
              ${disabled ? "Đã chọn" : "Thêm"}
            </button>
          </div>
        `;
            })
            .join("");

        box.querySelectorAll("button[data-add]").forEach((btn) => {
            btn.addEventListener("click", () => {
                const aid = btn.getAttribute("data-add");
                const found = state.allStaff.find((s) => safe(staffId(s)) === safe(aid));
                if (!found) return;
                if (state.selected.some((s) => safe(staffId(s)) === safe(aid))) return;
                state.selected.push(found);
                renderSelected();
                renderResults($("#staffSearch", root).value || "");
            });
        });
    };

    const wireButtons = () => {
        $("#btnBack", root)?.addEventListener("click", () => goBackToDetail(id));
        $("#btnCancel", root)?.addEventListener("click", () => goBackToDetail(id));
        $("#btnCancel2", root)?.addEventListener("click", () => goBackToDetail(id));

        const setSavingUI = (isSaving) => {
            const b1 = $("#btnSave", root);
            const b2 = $("#btnSave2", root);
            if (b1) b1.disabled = isSaving;
            if (b2) b2.disabled = isSaving;
            if (b1) b1.textContent = isSaving ? "Đang lưu..." : "Lưu thay đổi";
            if (b2) b2.textContent = isSaving ? "Đang lưu..." : "Lưu thay đổi";
        };

        const save = async () => {
            if (state.saving) return;
            state.saving = true;
            setSavingUI(true);

            try {
                const ngay = $("#fNgay", root).value; // yyyy-mm-dd
                const vaitro = ($("#fVaiTro", root).value || "").trim();
                const thutrongtuan = ngay ? thuTrongTuanVN(ngay) : "";

                // ✅ gửi song song camelCase + PascalCase để backend kiểu nào cũng nhận
                const payload = {
                    // camelCase
                    tieuDe: $("#fTitle", root).value?.trim(),
                    vaiTro: vaitro,
                    benhVien: $("#fBenhVien", root).value?.trim(),
                    diaDiem: $("#fDiaDiem", root).value?.trim(),
                    ngayHien: ngay,
                    thoiGianBatDau: $("#fStart", root).value?.trim(),
                    thoiGianKetThuc: $("#fEnd", root).value?.trim(),
                    soLuongToiDa: Number($("#fSoLuong", root).value || 0),
                    loaiHienMau: $("#fLoai", root).value?.trim(),
                    thuTrongTuan: thutrongtuan,
                    vaiTroToChuc: vaitro,

                    // PascalCase (fallback)
                    TieuDe: $("#fTitle", root).value?.trim(),
                    VaiTro: vaitro,
                    BenhVien: $("#fBenhVien", root).value?.trim(),
                    DiaDiem: $("#fDiaDiem", root).value?.trim(),
                    NgayHien: ngay,
                    ThoiGianBatDau: $("#fStart", root).value?.trim(),
                    ThoiGianKetThuc: $("#fEnd", root).value?.trim(),
                    SoLuongToiDa: Number($("#fSoLuong", root).value || 0),
                    LoaiHienMau: $("#fLoai", root).value?.trim(),
                    ThuTrongTuan: thutrongtuan,
                    VaiTroToChuc: vaitro,
                };

                if (!payload.tieuDe && !payload.TieuDe) throw new Error("Thiếu tiêu đề");
                if (!ngay) throw new Error("Thiếu ngày hiến");
                if (!vaitro) throw new Error("Thiếu vai trò tổ chức");
                if (!thutrongtuan) throw new Error("Thiếu thứ trong tuần");

                const staffIds = state.selected
                    .map((x) => Number(staffId(x)))
                    .filter((x) => Number.isFinite(x));

                // ✅ cache FE để detail render ngay (kể cả backend chưa trả staff)
                cacheStaffIds(id, staffIds);

                // cập nhật lịch
                if (typeof lichApi.capNhat === "function") {
                    await lichApi.capNhat(id, payload);
                } else {
                    // fallback endpoint hay gặp
                    await apiFetchJson(`/api/LichHienMau/${id}`, {
                        method: "PUT",
                        body: JSON.stringify(payload),
                    });
                }

                // cập nhật staff (nếu có endpoint)
                const okStaff = await saveAssignedStaff(id, staffIds);
                if (!okStaff) {
                    console.warn("Không cập nhật được nhân viên phân công (thiếu endpoint).");
                }

                toast("Đã lưu thay đổi");
                goBackToDetail(id);
            } catch (e) {
                alert(e?.message || String(e));
            } finally {
                state.saving = false;
                setSavingUI(false);
            }
        };

        $("#btnSave", root)?.addEventListener("click", save);
        $("#btnSave2", root)?.addEventListener("click", save);

        const inp = $("#staffSearch", root);
        inp?.addEventListener("input", () => renderResults(inp.value || ""));
    };

    wireButtons();

    // ===== Load data =====
    try {
        const detailRaw = await loadDetail(id);
        const detail = pickSchedule(detailRaw);

        // fill form
        $("#fTitle", root).value = safe(detail?.tieuDe, "");
        $("#fVaiTro", root).value = safe(detail?.vaiTro || detail?.vaiTroToChuc, "Bệnh viện");
        $("#fBenhVien", root).value = safe(detail?.benhVien, "");
        $("#fDiaDiem", root).value = safe(detail?.diaDiem, "");
        $("#fNgay", root).value = toInputDate(detail?.ngayHien);
        $("#fStart", root).value = toInputTime(detail?.thoiGianBatDau);
        $("#fEnd", root).value = toInputTime(detail?.thoiGianKetThuc);
        $("#fSoLuong", root).value = safe(detail?.soLuongToiDa ?? detail?.soLuong ?? "", "");
        $("#fLoai", root).value = safe(detail?.loaiHienMau ?? "", "");
        $("#fDaDangKy", root).value = safe(detail?.soLuongDaDangKy ?? detail?.daDangKy ?? 0, "0");

        $("#editLoading", root).style.display = "none";

        // load all staff
        const allStaffRaw = await loadAllStaff();
        state.allStaff = normalizeArr(allStaffRaw);

        // load assigned staff (đúng key + fallback cache)
        const assignedRaw = await loadAssignedStaff(id, detailRaw);
        const assigned = normalizeArr(assignedRaw).filter((x) => staffId(x) !== undefined && staffId(x) !== null);

        // nếu assigned rỗng mà cache có id => dùng cached objects
        state.selected = assigned.length ? assigned : (await buildCachedStaffObjects(id));

        renderSelected();
        renderResults("");
    } catch (e) {
        $("#editLoading", root).style.display = "none";
        const err = $("#editErr", root);
        err.style.display = "block";
        err.textContent = e?.message || String(e);
    }
}
