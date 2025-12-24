using DoAn_HienMau_API.Data;
using DoAn_HienMau_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn_HienMau_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LichHienMauController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LichHienMauController(AppDbContext context)
        {
            _context = context;
        }

        // ==================================================
        // DTO TẠO / CẬP NHẬT LỊCH
        // ==================================================
        public class LichHienMauRequest
        {
            public string TieuDe { get; set; }
            public string BenhVien { get; set; }
            public string DiaDiem { get; set; }
            public DateTime NgayHien { get; set; }
            public string ThuTrongTuan { get; set; }
            public string ThoiGianBatDau { get; set; }
            public string ThoiGianKetThuc { get; set; }
            public int SoLuongToiDa { get; set; }
            public string LoaiHienMau { get; set; }
            public string VaiTro { get; set; }     // ⭐ QUAN TRỌNG!
            public List<int> NhanVienPhuTrach { get; set; } = new();
        }

        public class PhanCongRequest
        {
            public int MaNhanVien { get; set; }
            public string VaiTro { get; set; }
        }
        // ==================================================
        // API: Cập nhật phân công nhân viên
        // ==================================================
        [HttpPut("{id}/phancong")]
        public IActionResult CapNhatPhanCong(int id, [FromBody] List<PhanCongRequest> ds)
        {
            var lich = _context.LichHienMau
                .Include(x => x.PhanCongs)
                .FirstOrDefault(x => x.MaLich == id);

            if (lich == null)
                return NotFound(new { message = "Không tìm thấy lịch!" });

            // XÓA PHÂN CÔNG CŨ
            _context.PhanCongs.RemoveRange(lich.PhanCongs);

            // THÊM PHÂN CÔNG MỚI
            foreach (var item in ds)
            {
                _context.PhanCongs.Add(new PhanCong
                {
                    MaLich = id,
                    MaNhanVien = item.MaNhanVien,
                    VaiTro = item.VaiTro ?? "Phân công"
                });
            }

            _context.SaveChanges();

            return Ok(new { message = "Cập nhật phân công thành công!" });
        }

     



        // ==================================================
        // GET ALL (CÓ VAI TRÒ)
        // ==================================================
        [HttpGet]
        public IActionResult GetAll()
        {
            var lich = _context.LichHienMau
                .Include(x => x.DangKyHienMaus)
                .Where(x => x.DaHoanThanhCaHien == false) // ⭐ LOẠI LỊCH ĐÃ HOÀN THÀNH
                .OrderBy(x => x.NgayHien)
                .Select(x => new
                {
                    x.MaLich,
                    x.TieuDe,
                    x.BenhVien,
                    x.DiaDiem,
                    x.NgayHien,
                    x.ThoiGianBatDau,
                    x.ThoiGianKetThuc,
                    x.SoLuongToiDa,
                    x.ThuTrongTuan,
                    x.LoaiHienMau,
                    x.VaiTro,                           // ⭐ THÊM DÒNG NÀY
                    SoLuongDaDangKy = x.DangKyHienMaus.Count(d =>
                    d.TrangThai != "Hủy" &&
                    d.TrangThai != "Bị từ chối" &&
                    d.TrangThai != "Không đạt"
                    )

                })
                .ToList();

            return Ok(lich);
        }

        // ==================================================
        // GET BY ID
        // ==================================================
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var lich = _context.LichHienMau
                .Include(x => x.DangKyHienMaus)
                .FirstOrDefault(x => x.MaLich == id);

            if (lich == null)
                return NotFound(new { message = "Không tìm thấy lịch hiến máu!" });

            return Ok(new
            {
                lich.MaLich,
                lich.TieuDe,
                lich.BenhVien,
                lich.DiaDiem,
                lich.NgayHien,
                lich.ThoiGianBatDau,
                lich.ThoiGianKetThuc,
                lich.SoLuongToiDa,
                lich.ThuTrongTuan,
                lich.LoaiHienMau,
                lich.VaiTro,
                lich.DaHoanThanhCaHien,
                lich.NgayHoanThanhCaHien,
                SoLuongDaDangKy = lich.DangKyHienMaus.Count(d =>
                d.TrangThai != "Hủy" &&
                d.TrangThai != "Bị từ chối" &&
                d.TrangThai != "Không đạt"
                )

            });
        }

        // ==================================================
        // CREATE LỊCH
        // ==================================================
        [HttpPost]
        public IActionResult Create([FromBody] LichHienMauRequest model)
        {
            if (model == null)
                return BadRequest(new { message = "Dữ liệu không hợp lệ!" });

            var lich = new LichHienMau
            {
                TieuDe = model.TieuDe,
                BenhVien = model.BenhVien,
                DiaDiem = model.DiaDiem,
                NgayHien = model.NgayHien,
                ThuTrongTuan = model.ThuTrongTuan,
                ThoiGianBatDau = model.ThoiGianBatDau,
                ThoiGianKetThuc = model.ThoiGianKetThuc,
                SoLuongToiDa = model.SoLuongToiDa,
                LoaiHienMau = model.LoaiHienMau,
                VaiTro = model.VaiTro    // ⭐ QUAN TRỌNG
            };

            _context.LichHienMau.Add(lich);
            _context.SaveChanges();

            if (model.NhanVienPhuTrach.Any())
            {
                foreach (var nv in model.NhanVienPhuTrach.Distinct())
                {
                    _context.PhanCongs.Add(new PhanCong
                    {
                        MaLich = lich.MaLich,
                        MaNhanVien = nv,
                        VaiTro = "Phân công"
                    });
                }
                _context.SaveChanges();
            }

            return Ok(new
            {
                message = "Tạo lịch hiến máu thành công!",
                maLich = lich.MaLich
            });
        }

        // ==================================================
        // UPDATE LỊCH
        // ==================================================
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] LichHienMauRequest model)
        {
            var lich = _context.LichHienMau.Find(id);
            if (lich == null)
                return NotFound(new { message = "Không tìm thấy lịch hiến máu!" });

            lich.TieuDe = model.TieuDe;
            lich.BenhVien = model.BenhVien;
            lich.DiaDiem = model.DiaDiem;
            lich.NgayHien = model.NgayHien;
            lich.ThoiGianBatDau = model.ThoiGianBatDau;
            lich.ThoiGianKetThuc = model.ThoiGianKetThuc;
            lich.SoLuongToiDa = model.SoLuongToiDa;
            lich.LoaiHienMau = model.LoaiHienMau;
            lich.ThuTrongTuan = model.ThuTrongTuan;
            lich.VaiTro = model.VaiTro;      // ⭐

            _context.SaveChanges();

            return Ok(new { message = "Cập nhật thành công!" });
        }

        // ==================================================
        // DELETE
        // ==================================================
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var lich = _context.LichHienMau
                .Include(x => x.PhanCongs)
                .Include(x => x.DangKyHienMaus)
                .FirstOrDefault(x => x.MaLich == id);

            if (lich == null)
                return NotFound(new { message = "Không tìm thấy lịch!" });

            _context.PhanCongs.RemoveRange(lich.PhanCongs);
            _context.DangKyHienMau.RemoveRange(lich.DangKyHienMaus);
            _context.LichHienMau.Remove(lich);
            _context.SaveChanges();

            return Ok(new { message = "Xóa lịch hiến máu thành công!" });
        }

        // ==================================================
        // API FILTER NGÀY / TUẦN / THÁNG
        // ==================================================
        [HttpGet("ngay/{date}")]
        public IActionResult GetByDay(DateTime date)
        {
            var list = _context.LichHienMau
                .Where(x => x.NgayHien.Date == date.Date)
                .Include(x => x.DangKyHienMaus)
                .Select(x => new
                {
                    x.MaLich,
                    x.TieuDe,
                    x.BenhVien,
                    x.DiaDiem,
                    x.NgayHien,
                    x.ThoiGianBatDau,
                    x.ThoiGianKetThuc,
                    x.SoLuongToiDa,
                    x.VaiTro,        // ⭐
                    SoLuongDaDangKy = x.DangKyHienMaus.Count(d =>
                    d.TrangThai != "Hủy" &&
                    d.TrangThai != "Bị từ chối" &&
                    d.TrangThai != "Không đạt"
                    )

                })
                .OrderBy(x => x.ThoiGianBatDau)
                .ToList();

            return Ok(list);
        }


        [HttpGet("tuan")]
        public IActionResult GetByWeek(DateTime start, DateTime end)
        {
            var list = _context.LichHienMau
                .Where(x => x.NgayHien.Date >= start.Date && x.NgayHien.Date <= end.Date)
                .Include(x => x.DangKyHienMaus)
                .Select(x => new
                {
                    x.MaLich,
                    x.TieuDe,
                    x.BenhVien,
                    x.DiaDiem,
                    x.NgayHien,
                    x.ThoiGianBatDau,
                    x.ThoiGianKetThuc,
                    x.SoLuongToiDa,
                    x.VaiTro,     // ⭐
                    SoLuongDaDangKy = x.DangKyHienMaus.Count(d =>
                    d.TrangThai != "Hủy" &&
                    d.TrangThai != "Bị từ chối" &&
                    d.TrangThai != "Không đạt"
                    )

                })
                .OrderBy(x => x.NgayHien)
                .ToList();

            return Ok(list);
        }


        [HttpGet("thang/{month}/{year}")]
        public IActionResult GetByMonth(int month, int year)
        {
            var list = _context.LichHienMau
                .Where(x => x.NgayHien.Month == month && x.NgayHien.Year == year)
                .Include(x => x.DangKyHienMaus)
                .Select(x => new
                {
                    x.MaLich,
                    x.TieuDe,
                    x.BenhVien,
                    x.DiaDiem,
                    x.NgayHien,
                    x.ThoiGianBatDau,
                    x.ThoiGianKetThuc,
                    x.SoLuongToiDa,
                    x.VaiTro,     // ⭐
                    SoLuongDaDangKy = x.DangKyHienMaus.Count(d =>
                    d.TrangThai != "Hủy" &&
                    d.TrangThai != "Bị từ chối" &&
                    d.TrangThai != "Không đạt"
                    )

                })
                .OrderBy(x => x.NgayHien)
                .ToList();

            return Ok(list);
        }
        [HttpGet("chitiet/{id}")]
        public IActionResult ChiTiet(int id)
        {
            var lich = _context.LichHienMau
                .Include(x => x.DangKyHienMaus)
                    .ThenInclude(d => d.NguoiHienMau)
                .Include(x => x.PhanCongs)
                    .ThenInclude(p => p.NhanVien)
                .FirstOrDefault(x => x.MaLich == id);

            if (lich == null)
                return NotFound(new { message = "Không tìm thấy lịch!" });

            // ===================== NGƯỜI ĐĂNG KÝ =====================
            var nguoiDangKy = lich.DangKyHienMaus
                .Where(d => d.TrangThai != "Hủy")
                .Select(d => new
                {
                    d.MaDangKy,
                    HoTen = d.NguoiHienMau.HoTen,
                    SoDienThoai = d.NguoiHienMau.SoDienThoai,
                    GioDangKy = d.NgayDangKy
                })
                .ToList();

            // ===================== NHÂN VIÊN PHÂN CÔNG =====================
            var nhanVien = lich.PhanCongs
                .Select(p => new
                {
                    p.MaNhanVien,
                    HoTen = p.NhanVien.HoTen,
                    p.VaiTro
                })
                .ToList();

            // ===================== TRẢ VỀ FULL DATA =====================
            return Ok(new
            {
                lich.MaLich,
                lich.TieuDe,
                lich.BenhVien,
                lich.DiaDiem,
                lich.NgayHien,
                lich.ThoiGianBatDau,
                lich.ThoiGianKetThuc,
                lich.SoLuongToiDa,
                lich.ThuTrongTuan,
                lich.LoaiHienMau,
                lich.VaiTro,

                SoLuongDaDangKy = nguoiDangKy.Count,
                nguoiDangKy,
                nhanVienPhanCong = nhanVien
            });
        }
        [HttpGet("nhanvien/{maNV}")]
        public IActionResult GetLichTheoNhanVien(int maNV)
        {
            try
            {
                // B1: Lấy danh sách MaLich mà nhân viên được phân công
                var lichIds = _context.PhanCongs
                    .Where(p => p.MaNhanVien == maNV)
                    .Select(p => p.MaLich)
                    .Distinct()
                    .ToList();

                if (!lichIds.Any())
                    return Ok(new List<object>());

                // B2: Truy vấn lịch + số lượng người đăng ký
                var lich = _context.LichHienMau
                    .Where(x => lichIds.Contains(x.MaLich))
                    .Select(x => new
                    {
                        x.MaLich,
                        x.TieuDe,
                        x.BenhVien,
                        x.DiaDiem,
                        x.NgayHien,
                        x.ThuTrongTuan,
                        x.ThoiGianBatDau,
                        x.ThoiGianKetThuc,
                        x.SoLuongToiDa,
                        daHoanThanhCaHien = x.DaHoanThanhCaHien,

                        // ⭐ SỬA ĐÚNG TÊN CỘT KHÓA NGOẠI
                        SoLuongDaDangKy = _context.DangKyHienMau
                        .Count(d =>
                            d.MaLichHienMau == x.MaLich &&
                            d.TrangThai != "Hủy" &&
                            d.TrangThai != "Bị từ chối" &&
                            d.TrangThai != "Không đạt"
                        ),


                        x.LoaiHienMau,
                        x.VaiTro
                    })
                    .OrderBy(x => x.NgayHien)
                    .ToList();

                return Ok(lich);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi server: {ex.Message}");
            }
        }
        [HttpPut("hoan-thanh-ca/{maLich}")]
        public IActionResult HoanThanhCa(int maLich)
        {
            var lich = _context.LichHienMau
                .Include(x => x.DangKyHienMaus)
                .FirstOrDefault(x => x.MaLich == maLich);

            if (lich == null)
                return NotFound("Không tìm thấy lịch");

            // ❌ Chưa có ai hiến
            bool coNguoiDaHien = lich.DangKyHienMaus.Any(x =>
                x.TrangThai == "Đã hiến"
            );

            if (!coNguoiDaHien)
                return BadRequest("Chưa có ca hiến nào được ghi nhận");

            lich.DaHoanThanhCaHien = true;
            lich.NgayHoanThanhCaHien = DateTime.Now;

            _context.SaveChanges();

            return Ok(new
            {
                message = "Đã hoàn thành ca hiến",
                ngay = lich.NgayHoanThanhCaHien
            });
        }
        [HttpGet("cho-nhap-kho")]
        public IActionResult DanhSachLichChoNhapKho()
        {
            var ds = _context.LichHienMau
                .Include(l => l.DangKyHienMaus)
                .Where(l =>
                    l.DaHoanThanhCaHien == true // ⭐ BẮT BUỘC ĐÃ HOÀN THÀNH CA
                )
                .Select(l => new
                {
                    maLich = l.MaLich,
                    tieuDe = l.TieuDe,
                    benhVien = l.BenhVien,
                    diaDiem = l.DiaDiem,

                    ngay = l.NgayHien.ToString("dd/MM/yyyy"),
                    thoiGian = $"{l.ThoiGianBatDau} - {l.ThoiGianKetThuc}",

                    soLuongToiDa = l.SoLuongToiDa,

                    // 🔥 ĐƠN VỊ MÁU ĐANG CHỜ NHẬP KHO
                    soDonViChoNhap = l.DangKyHienMaus.Count(dk =>
                        dk.TrangThai == "Đã hiến" &&
                        dk.DatXetNghiem == true &&
                        dk.DaNhapKho == false
                    )
                })
                // ❌ LOẠI NHỮNG LỊCH KHÔNG CÒN ĐƠN VỊ NÀO
                .Where(x => x.soDonViChoNhap > 0)
                .OrderByDescending(x => x.maLich)
                .ToList();

            return Ok(ds);
        }








    }
}
