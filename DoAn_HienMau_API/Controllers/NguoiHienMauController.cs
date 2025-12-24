using DoAn_HienMau_API.Data;
using DoAn_HienMau_API.Models;
using Microsoft.AspNetCore.Mvc;

namespace DoAn_HienMau_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NguoiHienMauController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NguoiHienMauController(AppDbContext context)
        {
            _context = context;
        }

        // ============================================================
        // 1) LẤY TẤT CẢ NGƯỜI HIẾN MÁU
        // ============================================================
        [HttpGet]
        public IActionResult GetAll()
        {
            var list = _context.NguoiHienMau
                .Select(x => new
                {
                    x.MaNguoiHienMau,
                    x.HoTen,
                    x.CCCD,
                    x.Email,
                    x.TenDangNhap,
                    x.SoDienThoai,
                    x.NhomMau,
                    x.SoLanHien
                })
                .ToList();

            return Ok(list);
        }

        // ============================================================
        // 2) LẤY THEO ID — dùng cho Trang chủ + Cập nhật + Fill form
        // ============================================================
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var nd = _context.NguoiHienMau
                .Where(x => x.MaNguoiHienMau == id)
                .Select(x => new
                {
                    maNguoiHienMau = x.MaNguoiHienMau,
                    hoTen = x.HoTen ?? "",
                    cccd = x.CCCD ?? "",
                    soDienThoai = x.SoDienThoai ?? "",
                    email = x.Email ?? "",
                    nhomMau = x.NhomMau ?? "",
                    soLanHien = x.SoLanHien
                })
                .FirstOrDefault();

            if (nd == null)
                return NotFound(new { message = "Không tìm thấy người hiến máu." });

            return Ok(nd);
        }

        // ============================================================
        // 3) ĐĂNG KÝ NGƯỜI HIẾN MÁU
        // ============================================================
        [HttpPost("dangky")]
        public IActionResult DangKy([FromBody] NguoiHienMau model)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = "Thông tin không hợp lệ!" });

            if (_context.NguoiHienMau.Any(x => x.Email == model.Email))
                return BadRequest(new { message = "Email đã tồn tại!" });

            if (_context.NguoiHienMau.Any(x => x.TenDangNhap == model.TenDangNhap))
                return BadRequest(new { message = "Tên đăng nhập đã được sử dụng!" });

            _context.NguoiHienMau.Add(model);
            _context.SaveChanges();

            return Ok(new
            {
                message = "Đăng ký thành công!",
                user = new
                {
                    id = model.MaNguoiHienMau,
                    hoTen = model.HoTen,
                    tenDangNhap = model.TenDangNhap
                }
            });
        }

        // ============================================================
        // 4) CẬP NHẬT 3 TRƯỜNG
        // ============================================================
        public class UpdateRequest
        {
            public string? HoTen { get; set; }
            public string? CCCD { get; set; }
            public string? SoDienThoai { get; set; }
        }

        [HttpPut("capnhat/{id}")]
        public IActionResult CapNhat(int id, [FromBody] UpdateRequest model)
        {
            var hm = _context.NguoiHienMau.Find(id);
            if (hm == null)
                return NotFound(new { message = "Không tìm thấy người hiến máu." });

            hm.HoTen = model.HoTen ?? hm.HoTen;
            hm.CCCD = model.CCCD ?? hm.CCCD;
            hm.SoDienThoai = model.SoDienThoai ?? hm.SoDienThoai;

            _context.SaveChanges();
            return Ok(new { message = "Cập nhật thông tin thành công!" });
        }

        // ============================================================
        // 5) XÓA NGƯỜI HIẾN MÁU
        // ============================================================
        [HttpDelete("{id}")]
        public IActionResult Xoa(int id)
        {
            var hm = _context.NguoiHienMau.Find(id);
            if (hm == null)
                return NotFound(new { message = "Không tìm thấy người hiến máu." });

            _context.NguoiHienMau.Remove(hm);
            _context.SaveChanges();

            return Ok(new { message = "Xoá thành công!" });
        }
    }
}
