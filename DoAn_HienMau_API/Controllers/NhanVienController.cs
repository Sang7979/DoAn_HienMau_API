using DoAn_HienMau_API.Data;
using DoAn_HienMau_API.Models;
using Microsoft.AspNetCore.Mvc;

namespace DoAn_HienMau_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NhanVienController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NhanVienController(AppDbContext context)
        {
            _context = context;
        }

        // ============================================================
        // ✅ LẤY TẤT CẢ NHÂN VIÊN
        // ============================================================
        [HttpGet]
        public IActionResult GetAll()
        {
            var ds = _context.NhanVien
                .OrderBy(x => x.ViTriCongTac)
                .Select(x => new
                {
                    x.MaNhanVien,
                    x.HoTen,
                    x.CCCD,
                    x.Email,
                    x.SoDienThoai,
                    x.ViTriCongTac,
                    x.TenDangNhap
                })
                .ToList();

            return Ok(ds);
        }

        // ============================================================
        // ✅ LẤY THEO ID
        // ============================================================
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var nv = _context.NhanVien.FirstOrDefault(x => x.MaNhanVien == id);

            if (nv == null)
                return NotFound(new { message = "Không tìm thấy nhân viên!" });

            return Ok(nv);
        }

        // ============================================================
        // 🔍 TÌM NHÂN VIÊN THEO TÊN
        // ============================================================
        [HttpGet("search")]
        public IActionResult Search(string keyword)
        {
            keyword = keyword.ToLower();

            var ds = _context.NhanVien
                .Where(x => x.HoTen.ToLower().Contains(keyword))
                .Select(x => new
                {
                    x.MaNhanVien,
                    x.HoTen,
                    x.ViTriCongTac,
                    x.SoDienThoai
                })
                .ToList();

            return Ok(ds);
        }

        // ============================================================
        // ➕ THÊM NHÂN VIÊN
        // ============================================================
        [HttpPost]
        public IActionResult Create([FromBody] NhanVien model)
        {
            if (model == null)
                return BadRequest(new { message = "Dữ liệu không hợp lệ!" });

            if (string.IsNullOrWhiteSpace(model.HoTen))
                return BadRequest(new { message = "Họ tên không được trống!" });

            if (string.IsNullOrWhiteSpace(model.TenDangNhap))
                return BadRequest(new { message = "Tên đăng nhập không được trống!" });

            if (string.IsNullOrWhiteSpace(model.MatKhau))
                return BadRequest(new { message = "Mật khẩu không được trống!" });

            if (_context.NhanVien.Any(x => x.TenDangNhap == model.TenDangNhap))
                return BadRequest(new { message = "Tên đăng nhập đã tồn tại!" });

            _context.NhanVien.Add(model);
            _context.SaveChanges();

            return Ok(new
            {
                message = "Thêm nhân viên thành công!",
                data = model
            });
        }

        // ============================================================
        // ✏️ CẬP NHẬT NHÂN VIÊN
        // ============================================================
        [HttpPut("capnhat/{id}")]
        public IActionResult Update(int id, [FromBody] NhanVien model)
        {
            var nv = _context.NhanVien.FirstOrDefault(x => x.MaNhanVien == id);

            if (nv == null)
                return NotFound(new { message = "Không tìm thấy nhân viên!" });

            if (model == null)
                return BadRequest(new { message = "Dữ liệu không hợp lệ!" });

            // Cập nhật có điều kiện
            nv.HoTen = model.HoTen ?? nv.HoTen;
            nv.CCCD = model.CCCD ?? nv.CCCD;
            nv.SoDienThoai = model.SoDienThoai ?? nv.SoDienThoai;
            nv.Email = model.Email ?? nv.Email;
            nv.ViTriCongTac = model.ViTriCongTac ?? nv.ViTriCongTac;
            nv.TenDangNhap = model.TenDangNhap ?? nv.TenDangNhap;

            _context.SaveChanges();

            return Ok(new
            {
                message = "Cập nhật nhân viên thành công!",
                data = nv
            });
        }

        // ============================================================
        // 🔐 ĐỔI MẬT KHẨU (RIÊNG BIỆT)
        // ============================================================
        [HttpPut("doimatkhau/{id}")]
        public IActionResult ChangePassword(int id, [FromBody] DoiMatKhauRequest req)
        {
            var nv = _context.NhanVien.FirstOrDefault(x => x.MaNhanVien == id);

            if (nv == null)
                return NotFound(new { message = "Không tìm thấy nhân viên!" });

            if (nv.MatKhau != req.MatKhauCu)
                return BadRequest(new { message = "Mật khẩu cũ không đúng!" });

            nv.MatKhau = req.MatKhauMoi;

            _context.SaveChanges();

            return Ok(new { message = "Đổi mật khẩu thành công!" });
        }

        // ============================================================
        // ❌ XÓA NHÂN VIÊN
        // ============================================================
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var nv = _context.NhanVien.FirstOrDefault(x => x.MaNhanVien == id);

            if (nv == null)
                return NotFound(new { message = "Không tìm thấy nhân viên!" });

            _context.NhanVien.Remove(nv);
            _context.SaveChanges();

            return Ok(new { message = "Xóa nhân viên thành công!" });
        }
    }
}
