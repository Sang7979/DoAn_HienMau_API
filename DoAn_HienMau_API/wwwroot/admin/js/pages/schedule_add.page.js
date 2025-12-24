// wwwroot/admin/js/pages/schedule_add.page.js
import { lichApi } from "../api/lich.api.js";
import { nhanVienApi } from "../api/nhanvien.api.js";
import { toast } from "../ui/toast.js";

const $ = (s, root = document) => root.querySelector(s);

let wired = false;

// ✅ Giới hạn phạm vi MIN (dữ liệu đồ án), nhưng cho phép chọn tương lai
const MIN_DATE = new Date(2025, 9, 23); // 23/10/2025
MIN_DATE.setHours(0, 0, 0, 0);

// ✅ cho phép tạo lịch tương lai tối đa N ngày
const MAX_FUTURE_DAYS = 365;

function addDays(d, days) {
    const x = new Date(d);
    x.setDate(x.getDate() + days);
    return x;
}

function pad2(n) {
    return String(n).padStart(2, "0");
}
function yyyyMMdd(d) {
    return `${d.getFullYear()}-${pad2(d.getMonth() + 1)}-${pad2(d.getDate())}`;
}

function vnThuFromDate(dateStr) {
    const d = new Date(dateStr);
    if (Number.isNaN(d.getTime())) return "";
    const w = d.getDay();
    if (w === 0) return "Chủ nhật";
    return `Thứ ${w + 1}`;
}

function esc(s) {
    return String(s ?? "")
        .replaceAll("&", "&amp;")
        .replaceAll("<", "&lt;")
        .replaceAll(">", "&gt;")
        .replaceAll('"', "&quot;")
        .replaceAll("'", "&#039;");
}

function normalizeStaff(x) {
    return {
        id: x.id ?? x.Id ?? x.maNhanVien ?? x.MaNhanVien ?? x.maNV ?? x.MaNV,
        ten:
            x.ten ??
            x.Ten ??
            x.hoTen ??
            x.HoTen ??
            x.fullName ??
            x.FullName ??
            "Nhân viên",
        vaiTro: x.vaiTro ?? x.VaiTro ?? x.chucVu ?? x.ChucVu ?? "",
    };
}

function getSelectedStaffIds(root) {
    const ids = [];
    root.querySelectorAll(".staffChip.isSelected[data-id]").forEach((el) => {
        const id = Number(el.getAttribute("data-id"));
        if (!Number.isNaN(id)) ids.push(id);
    });
    return ids;
}

function updateStaffCount(root) {
    const c = getSelectedStaffIds(root).length;
    const el = $("#staffCount", root);
    if (el) el.textContent = `${c} đã chọn`;
}

function buildUI() {
    return `
  <div class="row">
    <div class="hgroup">
      <h2>Thêm Lịch Hiến Máu Mới</h2>
      <p class="muted">Trang chủ / Quản lý lịch / Thêm mới</p>
    </div>
    <button class="btnGhost" id="btnCancelAdd" type="button">Hủy bỏ</button>
  </div>

  <div class="bloodCard addForm">
    <div class="addForm__head">
      <div class="addForm__icon" aria-hidden="true">🩸</div>
      <div>
        <div class="addForm__title">Thông tin chi tiết</div>
        <div class="muted">Vui lòng điền đầy đủ thông tin để tạo lịch hiến máu mới.</div>
      </div>
    </div>

    <div class="addForm__grid addForm__grid--likeMock">
      <!-- row 1 -->
      <div class="field span3">
        <label>Tiêu đề sự kiện <span class="req">*</span></label>
        <input id="fTieuDe" placeholder="Ví dụ: Ngày hội hiến máu nhân đạo - ĐH Bách Khoa" />
      </div>
      <div class="field">
        <label>Vai trò tổ chức</label>
        <select id="fVaiTro">
          <option value="Bệnh viện">Bệnh viện</option>
          <option value="Sự kiện">Sự kiện</option>
        </select>
      </div>

      <!-- row 2 -->
      <div class="field span2">
        <label>Bệnh viện tiếp nhận <span class="req">*</span></label>
        <input id="fBenhVien" placeholder="Ví dụ: BV Truyền máu Huyết học" />
      </div>
      <div class="field span2">
        <label>Địa điểm tổ chức <span class="req">*</span></label>
        <input id="fDiaDiem" placeholder="Nhập địa chỉ cụ thể" />
      </div>

      <!-- row 3 -->
      <div class="field">
        <label>Ngày hiến <span class="req">*</span></label>
        <input id="fNgay" type="date" />
      </div>
      <div class="field">
        <label>Thứ</label>
        <input id="fThu" disabled />
      </div>
      <div class="field">
        <label>Giờ bắt đầu</label>
        <input id="fBatDau" type="time" value="07:00" />
      </div>
      <div class="field">
        <label>Giờ kết thúc</label>
        <input id="fKetThuc" type="time" value="11:30" />
      </div>

      <!-- row 4 -->
      <div class="field span2">
        <label>Số lượng đăng ký tối đa</label>
        <input id="fSoLuong" type="number" min="1" step="1" value="150" placeholder="VD: 200" />
        <div class="muted small">Để trống nếu không giới hạn.</div>
      </div>
      <div class="field span2">
        <label>Loại hiến máu</label>
        <select id="fLoaiHien">
          <option value="Máu toàn phần">Máu toàn phần</option>
          <option value="Tiểu cầu">Tiểu cầu</option>
          <option value="Hồng cầu">Hồng cầu</option>
          <option value="Huyết tương">Huyết tương</option>
        </select>
      </div>
    </div>

    <hr class="sep"/>

    <div class="addForm__staffHead">
      <div>
        <div class="addForm__title">Nhân viên phụ trách</div>
        <div class="muted">Chọn nhân viên tham gia hỗ trợ lịch hiến máu.</div>
      </div>
      <div class="muted small" id="staffCount">0 đã chọn</div>
    </div>

    <div id="staffGrid" class="staffGrid">
      <div class="muted">Đang tải nhân viên...</div>
    </div>

    <div class="addForm__actions">
      <button class="btnGhost" id="btnCancelAdd2" type="button">Hủy bỏ</button>
      <button class="btnPrimary" id="btnSubmitAdd" type="button">Tạo lịch</button>
    </div>
  </div>
  `;
}

function renderStaff(root, staffArr) {
    const grid = $("#staffGrid", root);
    if (!grid) return;

    if (!staffArr.length) {
        grid.innerHTML = `<div class="muted">Không có nhân viên để chọn.</div>`;
        return;
    }

    grid.innerHTML = staffArr
        .map((s) => {
            const initials = (s.ten || "NV")
                .trim()
                .split(/\s+/)
                .slice(-2)
                .map((x) => x[0]?.toUpperCase() || "")
                .join("");

            return `
      <div class="staffChip" data-id="${esc(s.id)}" role="button" tabindex="0" title="${esc(
                s.ten
            )}">
        <div class="staffChip__avatar">${esc(initials || "NV")}</div>
        <div class="staffChip__info">
          <div class="staffChip__name">${esc(s.ten)}</div>
          <div class="staffChip__role muted">${esc(s.vaiTro || "")}</div>
        </div>
        <div class="staffChip__tick">✓</div>
      </div>
    `;
        })
        .join("");

    const toggle = (el) => {
        el.classList.toggle("isSelected");
        updateStaffCount(root);
    };

    grid.querySelectorAll(".staffChip").forEach((chip) => {
        chip.addEventListener("click", () => toggle(chip));
        chip.addEventListener("keydown", (e) => {
            if (e.key === "Enter" || e.key === " ") {
                e.preventDefault();
                toggle(chip);
            }
        });
    });

    updateStaffCount(root);
}

function bindDate(root) {
    const fNgay = $("#fNgay", root);
    const fThu = $("#fThu", root);
    if (!fNgay || !fThu) return;

    const today = new Date();
    today.setHours(0, 0, 0, 0);

    const max = addDays(new Date(today), MAX_FUTURE_DAYS);

    // ✅ min/max cho date picker
    fNgay.min = yyyyMMdd(MIN_DATE);
    fNgay.max = yyyyMMdd(max);

    // default: hôm nay (nếu < MIN_DATE thì MIN_DATE)
    const d0 = today < MIN_DATE ? new Date(MIN_DATE) : today;
    fNgay.value = yyyyMMdd(d0);
    fThu.value = vnThuFromDate(fNgay.value);

    fNgay.addEventListener("change", () => {
        const chosen = new Date(fNgay.value);
        if (!Number.isNaN(chosen.getTime())) {
            if (chosen < MIN_DATE) fNgay.value = yyyyMMdd(MIN_DATE);
            if (chosen > max) fNgay.value = yyyyMMdd(max);
        }
        fThu.value = vnThuFromDate(fNgay.value);
    });
}

function buildPayload(root) {
    const tieuDe = ($("#fTieuDe", root)?.value || "").trim();
    const benhVien = ($("#fBenhVien", root)?.value || "").trim();
    const diaDiem = ($("#fDiaDiem", root)?.value || "").trim();

    const ngay = $("#fNgay", root)?.value || "";
    const thu = ($("#fThu", root)?.value || "").trim();

    const batDau = $("#fBatDau", root)?.value || "07:00";
    const ketThuc = $("#fKetThuc", root)?.value || "11:30";

    const soLuongStr = ($("#fSoLuong", root)?.value || "").trim();
    const soLuong = soLuongStr ? Number(soLuongStr) : 0;

    const vaiTroToChuc = $("#fVaiTro", root)?.value || "Bệnh viện";
    const loaiHienMau = $("#fLoaiHien", root)?.value || "Máu toàn phần";

    const nhanVienIds = getSelectedStaffIds(root);

    if (!tieuDe) throw new Error("Vui lòng nhập tiêu đề sự kiện.");
    if (!benhVien) throw new Error("Vui lòng nhập bệnh viện tiếp nhận.");
    if (!diaDiem) throw new Error("Vui lòng nhập địa điểm tổ chức.");
    if (!ngay) throw new Error("Vui lòng chọn ngày hiến.");
    if (soLuongStr && (Number.isNaN(soLuong) || soLuong <= 0)) {
        throw new Error("Số lượng tối đa không hợp lệ.");
    }
    if (String(batDau) >= String(ketThuc)) {
        throw new Error("Giờ kết thúc phải lớn hơn giờ bắt đầu.");
    }

    // ✅ QUAN TRỌNG: backend đang bắt field "VaiTro"
    // -> gửi đúng tên "VaiTro" + giữ thêm vaiTroToChuc cho tương thích
    return {
        tieuDe,
        benhVien,
        diaDiem,
        ngayHien: ngay,
        thuTrongTuan: thu || vnThuFromDate(ngay),
        thoiGianBatDau: batDau,
        thoiGianKetThuc: ketThuc,
        soLuongToiDa: soLuong, // 0 = không giới hạn (tuỳ backend)
        loaiHienMau,
        nhanVienIds,

        // ✅ FIX 400: "VaiTro field is required"
        VaiTro: vaiTroToChuc,
        vaiTroToChuc, // optional (không hại)
    };
}

function goBackToSchedule() {
    if (window.__adminNav?.show) {
        window.__adminNav.show("schedule");
        return;
    }
    document.dispatchEvent(
        new CustomEvent("admin:navigate", { detail: { page: "schedule" } })
    );
}

function wire(root) {
    if (wired) return;
    wired = true;

    $("#btnCancelAdd", root)?.addEventListener("click", goBackToSchedule);
    $("#btnCancelAdd2", root)?.addEventListener("click", goBackToSchedule);

    $("#btnSubmitAdd", root)?.addEventListener("click", async () => {
        const btn = $("#btnSubmitAdd", root);
        try {
            btn.disabled = true;
            btn.textContent = "Đang tạo...";

            const payload = buildPayload(root);
            console.log("POST /api/LichHienMau payload:", payload);

            await lichApi.tao(payload);

            toast("Tạo lịch thành công!");
            goBackToSchedule();
        } catch (e) {
            console.error("Create schedule error:", e);
            alert(e.message || String(e));
        } finally {
            btn.disabled = false;
            btn.textContent = "Tạo lịch";
        }
    });
}

export async function mountScheduleAdd(root) {
    root.innerHTML = buildUI();
    bindDate(root);
    wire(root);

    try {
        const raw = await nhanVienApi.ds();
        const arr = Array.isArray(raw) ? raw : raw.items || raw.data || [];
        const staffArr = arr
            .map(normalizeStaff)
            .filter((x) => x.id !== undefined && x.id !== null);
        renderStaff(root, staffArr);
    } catch (e) {
        $("#staffGrid", root).innerHTML = `<div class="muted">Không tải được nhân viên: ${esc(
            e.message || e
        )}</div>`;
    }
}
