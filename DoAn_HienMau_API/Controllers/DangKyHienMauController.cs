using DoAn_HienMau_API.Data;
using DoAn_HienMau_API.DTOs;
using DoAn_HienMau_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn_HienMau_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DangKyHienMauController : ControllerBase
    {
        private readonly AppDbContext _context;

        private const string TrangThaiChoDuyet = "Chờ duyệt";
        private const string TrangThaiDaDuyet = "Đã duyệt";
        private const string TrangThaiDaDiemDanh = "Đã điểm danh";
        private const string TrangThaiDaLayMau = "Đã lấy";   // 🔥 CHỈ DÙNG “Đã lấy”
        private const string TrangThaiKhongDat = "Không đạt";
        private const string TrangThaiDaHien = "Đã hiến";
        private const string TrangThaiHuy = "Hủy";
        private const string TrangThaiBiTuChoi = "Bị từ chối";
        private void TaoThongBao(
        int maNguoi,
        int? maDangKy,
        string tieuDe,
        string noiDung,
        string loai)
            {
                _context.ThongBao.Add(new ThongBao
                {
                    MaNguoiHienMau = maNguoi,
                    MaDangKy = maDangKy,
                    TieuDe = tieuDe,
                    NoiDung = noiDung,
                    Loai = loai,
                    ThoiGian = DateTime.Now
                });
            }



        public DangKyHienMauController(AppDbContext context)
        {
            _context = context;
        }

        // ============================================================
        // 1️⃣ USER: Đăng ký hiến máu
        // ============================================================
        [HttpPost]
        public IActionResult DangKy([FromBody] DangKyHienMauRequest model)
        {
            // =========================
            // 0️⃣ VALIDATE DỮ LIỆU
            // =========================
            if (model == null)
                return BadRequest("Dữ liệu không hợp lệ");

            // =========================
            // 1️⃣ KIỂM TRA LỊCH TỒN TẠI
            // =========================
            var lich = _context.LichHienMau
                .FirstOrDefault(x => x.MaLich == model.MaLichHienMau);

            if (lich == null)
                return NotFound("Không tìm thấy lịch hiến máu");

            // ❌ LỊCH ĐÃ HOÀN THÀNH → CẤM ĐĂNG KÝ
            if (lich.DaHoanThanhCaHien)
                return BadRequest("Lịch hiến máu này đã hoàn thành, không thể đăng ký");

            // ❌ ĐÃ ĐỦ SỐ LƯỢNG
            if (lich.SoLuongDaDangKy >= lich.SoLuongToiDa)
                return BadRequest("Lịch hiến máu này đã đủ số lượng");

            // =========================
            // 2️⃣ CHẶN ĐĂNG KÝ TRÙNG
            // (kể cả đã hiến xong)
            // =========================
            bool daDangKy = _context.DangKyHienMau.Any(x =>
                x.MaNguoiHienMau == model.MaNguoiHienMau &&
                x.MaLichHienMau == model.MaLichHienMau &&
                x.TrangThai != "Hủy"
            );

            if (daDangKy)
                return BadRequest("Bạn đã đăng ký hoặc đã hiến ở lịch này rồi");

            // =========================
            // 3️⃣ TẠO ĐĂNG KÝ MỚI
            // =========================
            var dk = new DangKyHienMau
            {
                MaNguoiHienMau = model.MaNguoiHienMau,
                MaLichHienMau = model.MaLichHienMau,

                // ===== KHẢO SÁT SỨC KHỎE =====
                DaTungHienMau = model.DaTungHienMau,
                NgayHienGanNhat = model.NgayHienGanNhat,
                MacBenh = model.MacBenh,
                NghienRuou = model.NghienRuou,
                PhauThuat = model.PhauThuat,
                ChichNguaDai = model.ChichNguaDai,
                SutCan = model.SutCan,
                XamMinh = model.XamMinh,
                QuanHeNguyCo = model.QuanHeNguyCo,
                SotPhatBan = model.SotPhatBan,
                ChichNguaGanB = model.ChichNguaGanB,
                CamLanh = model.CamLanh,
                DungThuoc = model.DungThuoc,
                ChichNguaUonVan = model.ChichNguaUonVan,
                TanTat = model.TanTat,

                // ===== TRẠNG THÁI BAN ĐẦU =====
                NgayDangKy = DateTime.Now,
                TrangThai = TrangThaiChoDuyet,
                TrangThaiLayMau = "Chưa lấy",
                DatXetNghiem = null,
                LuongMauDaHien = null,
                DaNhapKho = false
            };

            _context.DangKyHienMau.Add(dk);

            // =========================
            // 4️⃣ TĂNG SỐ LƯỢNG ĐĂNG KÝ
            // =========================
            lich.SoLuongDaDangKy += 1;

            _context.SaveChanges();

            return Ok(new
            {
                message = "Đăng ký hiến máu thành công!",
                maDangKy = dk.MaDangKy
            });
        }



        // ============================================================
        // 2️⃣ USER: Lịch sử đăng ký
        // ============================================================
        // 2️⃣ USER: Lịch sử đăng ký (ĐÃ FIX FULL)
        // ============================================================
        // 2️⃣ USER: Lịch sử đăng ký
        // ============================================================
        [HttpGet("lichsu/{maNguoi}")]
        public IActionResult GetLichSuByNguoi(int maNguoi)
        {
            var list = _context.DangKyHienMau
                .Include(d => d.LichHienMau)
                .Include(d => d.NguoiHienMau)
                .Where(d => d.MaNguoiHienMau == maNguoi)
                .OrderByDescending(d => d.NgayDangKy)
                .Select(d => new
                {
                    d.MaDangKy,
                    d.TrangThai,
                    d.TrangThaiLayMau,
                    d.LuongMauDaHien,
                    d.DatXetNghiem,
                    d.GhiChu,

                    // Thời gian cần cho thông báo
                    d.NgayDangKy,
                    d.NgayDuyet,
                    d.NgayTuChoi,
                    d.NgayDiemDanh,
                    d.NgayLayMau,
                    d.UpdatedAt,

                    // Nhóm máu
                    NhomMau = d.NguoiHienMau.NhomMau ?? "-",

                    // Xét nghiệm
                    HIV = d.HIV,
                    HBsAg = d.HBsAg,
                    HCV = d.HCV,
                    GiangMai = d.GiangMai,

                    // Lịch
                    Lich = new
                    {
                        d.LichHienMau.MaLich,
                        d.LichHienMau.TieuDe,
                        d.LichHienMau.BenhVien,
                        d.LichHienMau.DiaDiem,
                        d.LichHienMau.NgayHien,
                        d.LichHienMau.ThoiGianBatDau,
                        d.LichHienMau.ThoiGianKetThuc
                    }
                })
                .ToList();

            return Ok(list);
        }



        // ============================================================
        // 3️⃣ USER: Hủy đăng ký
        // ============================================================
        [HttpPut("huy/{id}")]
        public IActionResult Huy(int id)
        {
            var dk = _context.DangKyHienMau.Find(id);
            if (dk == null) return NotFound();

            dk.TrangThai = TrangThaiHuy;
            _context.SaveChanges();

            return Ok(new { message = "Đã hủy đăng ký!" });
        }

        // ============================================================
        // 4️⃣ NHÂN VIÊN: Danh sách theo lịch
        // ============================================================
        [HttpGet("lich/{maLich}")]
        public IActionResult GetByLich(int maLich)
        {
            var list = _context.DangKyHienMau
                .Include(d => d.NguoiHienMau)
                .Where(d =>
                    d.MaLichHienMau == maLich &&
                    d.TrangThai != TrangThaiHuy &&
                    d.TrangThai != TrangThaiBiTuChoi
                )
                .Select(d => new
                {
                    d.MaDangKy,
                    d.MaNguoiHienMau,
                    d.TrangThai,
                    d.TrangThaiLayMau,
                    d.DatXetNghiem,
                    d.LuongMauDaHien,

                    hoTen = d.NguoiHienMau.HoTen,
                    soDienThoai = d.NguoiHienMau.SoDienThoai,
                    email = d.NguoiHienMau.Email,
                    nhomMau = d.NguoiHienMau.NhomMau,
                    soLanHien = d.NguoiHienMau.SoLanHien
                })
                .ToList();

            return Ok(list);
        }






        // ============================================================
        // 4B️⃣ NHÂN VIÊN: Danh sách CHỜ DUYỆT theo lịch
        // ============================================================
        [HttpGet("choduyet/{maLich}")]
        public IActionResult GetChoDuyet(int maLich)
        {
            var list = _context.DangKyHienMau
                .Include(d => d.NguoiHienMau)
                .Where(d =>
                    d.MaLichHienMau == maLich &&
                    d.TrangThai == TrangThaiChoDuyet       // 🔥 LẤY NGƯỜI CHỜ DUYỆT
                )
                .Select(d => new
                {
                    d.MaDangKy,
                    d.MaNguoiHienMau,
                    d.TrangThai,

                    hoTen = d.NguoiHienMau.HoTen,
                    soDienThoai = d.NguoiHienMau.SoDienThoai,
                    nhomMau = d.NguoiHienMau.NhomMau
                })
                .ToList();

            return Ok(list);
        }

        // ============================================================
        // 🔥 LẤY DANH SÁCH ĐÃ TỪ CHỐI
        // ============================================================
        [HttpGet("tuchoi/{maLich}")]
        public IActionResult GetTuChoi(int maLich)
        {
            var list = _context.DangKyHienMau
                .Include(d => d.NguoiHienMau)
                .Where(d =>
                    d.MaLichHienMau == maLich &&
                    (
                        d.TrangThai == TrangThaiBiTuChoi ||
                        d.TrangThai == TrangThaiHuy
                    )
                )
                .Select(d => new
                {
                    d.MaDangKy,
                    d.TrangThai,
                    hoTen = d.NguoiHienMau.HoTen,
                    soDienThoai = d.NguoiHienMau.SoDienThoai,
                    nhomMau = d.NguoiHienMau.NhomMau
                })
                .ToList();

            return Ok(list);
        }



        [HttpPut("tuchoi/{id}")]
        public IActionResult TuChoi(int id)
        {
            var dk = _context.DangKyHienMau
                .Include(x => x.LichHienMau)
                .FirstOrDefault(x => x.MaDangKy == id);

            if (dk == null) return NotFound();

            dk.TrangThai = TrangThaiBiTuChoi;
            dk.NgayTuChoi = DateTime.Now;

            TaoThongBao(
                dk.MaNguoiHienMau,
                dk.MaDangKy,
                "Đăng ký hiến máu bị từ chối",
                $"Đợt '{dk.LichHienMau.TieuDe}' đã bị bệnh viện từ chối.",
                "reject"
            );

            _context.SaveChanges();
            return Ok();
        }






        // ============================================================
        // 5️⃣ Chi tiết đăng ký
        // ============================================================
        // ============================================================
        // 5️⃣ CHI TIẾT ĐĂNG KÝ (FULL FIELD)
        // ============================================================
        [HttpGet("dangky/{id}")]
        public IActionResult GetChiTiet(int id)
        {
            var d = _context.DangKyHienMau
                .Include(x => x.NguoiHienMau)
                .Include(x => x.LichHienMau)
                .FirstOrDefault(x => x.MaDangKy == id);

            if (d == null) return NotFound();

            return Ok(new
            {
                d.MaDangKy,
                d.TrangThai,
                d.TrangThaiLayMau,
                d.LuongMauDaHien,
                d.DatXetNghiem,

                // ---- Người hiến máu ----
                hoTen = d.NguoiHienMau.HoTen,
                sdt = d.NguoiHienMau.SoDienThoai,
                nhomMau = d.NguoiHienMau.NhomMau,
                soLanHien = d.NguoiHienMau.SoLanHien,

                // ---- Kết quả xét nghiệm ----
                HIV = d.HIV,
                HBsAg = d.HBsAg,
                HCV = d.HCV,
                GiangMai = d.GiangMai,

                // ---- Lịch hiến máu ----
                Lich = new
                {
                    d.LichHienMau.TieuDe,
                    d.LichHienMau.BenhVien,
                    d.LichHienMau.DiaDiem,
                    d.LichHienMau.NgayHien,
                    d.LichHienMau.ThoiGianBatDau,
                    d.LichHienMau.ThoiGianKetThuc
                }
            });
        }



        // ============================================================
        // 6️⃣ DUYỆT ĐĂNG KÝ
        [HttpPut("duyet/{id}")]
        public IActionResult Duyet(int id)
        {
            var dk = _context.DangKyHienMau
              .Include(x => x.NguoiHienMau)
              .Include(x => x.LichHienMau) // 👈 THÊM DÒNG NÀY
              .FirstOrDefault(x => x.MaDangKy == id);


            if (dk == null) return NotFound();

            dk.TrangThai = TrangThaiDaDuyet;
            dk.NgayDuyet = DateTime.Now;

            TaoThongBao(
                dk.MaNguoiHienMau,
                dk.MaDangKy,
                "Đăng ký hiến máu đã được duyệt",
                $"Lịch '{dk.LichHienMau.TieuDe}' đã được bệnh viện xác nhận.",
                "approve"
            );

            _context.SaveChanges();
            return Ok();
        }

        // ============================================================
        // 7️⃣ ĐIỂM DANH
        // ============================================================
        [HttpPut("diemdanh/{id}")]
        public IActionResult DiemDanh(int id, int maLich)
        {
            var dk = _context.DangKyHienMau.FirstOrDefault(x => x.MaDangKy == id);
            if (dk == null) return NotFound();

            if (dk.MaLichHienMau != maLich)
                return BadRequest(new { message = "Mã đăng ký không thuộc lịch này!" });

            if (dk.TrangThai != TrangThaiDaDuyet)
                return BadRequest(new { message = "Người này chưa được duyệt!" });

            dk.TrangThai = TrangThaiDaDiemDanh;
            dk.NgayDiemDanh = DateTime.Now;
            dk.UpdatedAt = DateTime.Now;

            _context.SaveChanges();

            return Ok(new { message = "Điểm danh thành công!" });
        }




        // ============================================================
        // 8️⃣ LẤY MẪU XÉT NGHIỆM
        // ============================================================
        [HttpPut("laymau/{id}")]
        public IActionResult LayMau(int id)
        {
            var dk = _context.DangKyHienMau.Find(id);
            if (dk == null) return NotFound();

            if (dk.TrangThai != TrangThaiDaDiemDanh)
                return BadRequest(new { message = "Chưa điểm danh!" });

            dk.TrangThaiLayMau = TrangThaiDaLayMau;
            dk.NgayLayMau = DateTime.Now;
            dk.UpdatedAt = DateTime.Now;

            _context.SaveChanges();
            return Ok(new { message = "Đã lấy mẫu xét nghiệm!" });
        }


        // ============================================================
        // 9️⃣ CẬP NHẬT KẾT QUẢ HIẾN MÁU
        // ============================================================
        [HttpPut("capnhatkq/{id}")]
        public IActionResult CapNhatKQ(int id, [FromBody] KetQuaRequest req)
        {
            var dk = _context.DangKyHienMau
                .Include(x => x.NguoiHienMau)
                .Include(x => x.LichHienMau) // 👈 THÊM DÒNG NÀY
                .FirstOrDefault(x => x.MaDangKy == id);


            if (dk == null)
                return NotFound(new { message = "Không tìm thấy đăng ký!" });

            // ===== NHÓM MÁU (CHỈ LẦN ĐẦU) =====
            if (!string.IsNullOrEmpty(req.NhomMau) &&
                (dk.NguoiHienMau.NhomMau == "--" || string.IsNullOrEmpty(dk.NguoiHienMau.NhomMau)))
            {
                dk.NguoiHienMau.NhomMau = req.NhomMau;
            }

            // ===== XÉT NGHIỆM =====
            dk.HIV = req.HIV?.ToLower() == "dương tính";
            dk.HBsAg = req.HBsAg?.ToLower() == "dương tính";
            dk.HCV = req.HCV?.ToLower() == "dương tính";
            dk.GiangMai = req.GiangMai?.ToLower() == "dương tính";

            dk.DatXetNghiem = req.DatXetNghiem;

            // ===== TRẠNG THÁI + THÔNG BÁO =====
            if (req.DatXetNghiem == true)
            {
                dk.TrangThai = "Đạt xét nghiệm";
                // ❌ KHÔNG tạo thông báo ở đây
                // thông báo duyệt đã có từ API /duyet
            }
            else
            {
                dk.TrangThai = "Không đạt";

                // ✅ TẠO THÔNG BÁO KHÔNG ĐẠT
                TaoThongBao(
                    dk.MaNguoiHienMau,
                    dk.MaDangKy,
                    "Không đạt điều kiện hiến máu",
                    $"Bạn không đủ điều kiện hiến máu trong đợt '{dk.LichHienMau.TieuDe}'.",
                    "fail"
                );
            }

            dk.UpdatedAt = DateTime.Now;
            _context.SaveChanges();

            return Ok(new
            {
                message = "Cập nhật kết quả xét nghiệm thành công!",
                nhomMau = dk.NguoiHienMau.NhomMau
            });
        }







       [HttpPut("hien/{id}")]
public IActionResult HienMau(int id, [FromBody] HienMauRequest req)
{
    var dk = _context.DangKyHienMau
        .Include(x => x.NguoiHienMau)
        .Include(x => x.LichHienMau)
        .FirstOrDefault(x => x.MaDangKy == id);

    if (dk == null)
        return NotFound(new { message = "Không tìm thấy đăng ký!" });

    // ❌ CHƯA ĐẠT XÉT NGHIỆM
    if (dk.DatXetNghiem != true)
        return BadRequest(new { message = "Chưa đạt xét nghiệm!" });

    // ❌ ĐÃ HIẾN RỒI
    if (dk.TrangThai == "Đã hiến")
        return BadRequest(new { message = "Đăng ký này đã hiến máu!" });

    // ❌ CHƯA NHẬP THỂ TÍCH
    if (req.TheTich == null || req.TheTich <= 0)
        return BadRequest(new { message = "Chưa nhập thể tích hiến!" });

    // ================== CẬP NHẬT ĐĂNG KÝ ==================
    dk.LuongMauDaHien = req.TheTich;              // 250 / 350 / 450
    dk.GhiChu = req.GhiChu;
    dk.ThoiGianLayMau = req.ThoiGianLayMau;
    dk.NgayHienMau = DateTime.Now;
    dk.UpdatedAt = DateTime.Now;

    dk.TrangThai = "Đã hiến";

    // ✅ LƯU NHÓM MÁU VÀO ĐƠN (PHÒNG KHI NHẬP KHO)
    dk.NhomMau = dk.NguoiHienMau.NhomMau;

    // ✅ ĐÁNH DẤU CHƯA NHẬP KHO
    dk.DaNhapKho = false;

    // ================== +1 SỐ LẦN HIẾN ==================
    dk.NguoiHienMau.SoLanHien += 1;

    // ================== THÔNG BÁO ==================
    var tieuDe = dk.LichHienMau?.TieuDe ?? "đợt hiến máu";

    TaoThongBao(
        dk.MaNguoiHienMau,
        dk.MaDangKy,
        "Bạn đã hiến máu thành công!",
        $"Cảm ơn bạn đã hiến máu tại '{tieuDe}'. ❤️",
        "success"
    );

    // ❌❌ KHÔNG ĐƯỢC ADD KHO MÁU Ở ĐÂY ❌❌
    // _context.KhoMau.Add(...);  <-- ĐÃ BỎ

    _context.SaveChanges();

    return Ok(new
    {
        message = "Hiến máu thành công! Đơn vị máu đang chờ nhập kho.",
        soLanHien = dk.NguoiHienMau.SoLanHien
    });
}

        [HttpGet("lich-cho-nhap-kho")]
        public IActionResult LichChoNhapKho()
        {
            var ds = _context.LichHienMau
                .Select(l => new
                {
                    maLich = l.MaLich,
                    tieuDe = l.TieuDe,
                    benhVien = l.BenhVien,
                    diaDiem = l.DiaDiem,
                    ngay = l.NgayHien.ToString("dd/MM/yyyy"),
                    thoiGian = $"{l.ThoiGianBatDau} - {l.ThoiGianKetThuc}",
                    soLuongToiDa = l.SoLuongToiDa,
                    soDonViChoNhap = _context.DangKyHienMau.Count(dk =>
                        dk.MaLichHienMau == l.MaLich &&
                        dk.DatXetNghiem == true &&
                        dk.DaNhapKho == false
                    )
                })
                .Where(x => x.soDonViChoNhap > 0)
                .OrderByDescending(x => x.maLich)
                .ToList();

            return Ok(ds);
        }


        [HttpGet("cho-nhap-kho/{maLich}")]
        public IActionResult ChoNhapKhoTheoLich(int maLich)
        {
            var ds = _context.DangKyHienMau
                .Include(x => x.NguoiHienMau)
                .Where(x =>
                    x.MaLichHienMau == maLich &&
                    x.DatXetNghiem == true &&
                    x.DaNhapKho == false
                )
               .Select(x => new
               {
                   maDangKy = x.MaDangKy,
                   hoTen = x.NguoiHienMau.HoTen,

                   nhomMau = x.NhomMau ?? x.NguoiHienMau.NhomMau,

                   theTichMl = x.LuongMauDaHien,

                   ngayHien = x.NgayHienMau,

                   // ⭐ TÊN CHUẨN – DỄ HIỂU
                   ngayHetHan = x.NgayHienMau.HasValue
        ? x.NgayHienMau.Value.AddDays(42)
        : (DateTime?)null
               })

                .ToList();

            return Ok(ds);
        }







        // ============================================================
        // 🔟 ĐÁNH DẤU KHÔNG ĐẠT
        // ============================================================
        [HttpPut("khongdat/{id}")]
        public IActionResult KhongDat(int id)
        {
            var dk = _context.DangKyHienMau
                .Include(x => x.LichHienMau)
                .FirstOrDefault(x => x.MaDangKy == id);

            if (dk == null) return NotFound();

            dk.TrangThai = TrangThaiKhongDat;
            dk.DatXetNghiem = false;

            TaoThongBao(
                dk.MaNguoiHienMau,
                dk.MaDangKy,
                "Không đạt điều kiện hiến máu",
                $"Bạn không đủ điều kiện trong đợt '{dk.LichHienMau.TieuDe}'.",
                "fail"
            );

            _context.SaveChanges();
            return Ok();
        }
        [HttpGet("daduyet/{maLich}")]
        public IActionResult GetDaDuyet(int maLich)
        {
            var list = _context.DangKyHienMau
                .Include(d => d.NguoiHienMau)
                .Where(d =>
                    d.MaLichHienMau == maLich &&
                    d.TrangThai != TrangThaiChoDuyet &&
                    d.TrangThai != TrangThaiBiTuChoi &&
                    d.TrangThai != TrangThaiHuy
                )
                .Select(d => new
                {
                    d.MaDangKy,
                    d.TrangThai,
                    hoTen = d.NguoiHienMau.HoTen,
                    soDienThoai = d.NguoiHienMau.SoDienThoai,
                    nhomMau = d.NguoiHienMau.NhomMau
                })
                .ToList();

            return Ok(list);
        }






    }





    // DTO ---------------------------------------------------
    public class DangKyHienMauRequest
    {
        public int MaNguoiHienMau { get; set; }
        public int MaLichHienMau { get; set; }

        public bool DaTungHienMau { get; set; }
        public DateTime? NgayHienGanNhat { get; set; }

        public bool MacBenh { get; set; }
        public bool NghienRuou { get; set; }
        public bool PhauThuat { get; set; }
        public bool ChichNguaDai { get; set; }
        public bool SutCan { get; set; }
        public bool XamMinh { get; set; }
        public bool QuanHeNguyCo { get; set; }
        public bool SotPhatBan { get; set; }
        public bool ChichNguaGanB { get; set; }
        public bool CamLanh { get; set; }
        public bool DungThuoc { get; set; }
        public bool ChichNguaUonVan { get; set; }
        public bool TanTat { get; set; }
    }
}
