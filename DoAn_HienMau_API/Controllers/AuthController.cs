using DoAn_HienMau_API.Data;
using DoAn_HienMau_API.DTOs;
using DoAn_HienMau_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DoAn_HienMau_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // =========================================================
        // 🟥 ĐĂNG NHẬP
        // =========================================================
        [HttpPost("dangnhap")]
        public IActionResult DangNhap([FromBody] DangNhapRequest model)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = "Thiếu thông tin đăng nhập!" });

            object? user = null;
            string role = "";
            int id = 0;
            string hoTen = "";
            string email = "";
            string chucDanh = "";   // ⭐ Thêm biến chức danh

            // --------------------------------------------------
            // ADMIN
            // --------------------------------------------------
            var admin = _context.Admin.FirstOrDefault(x =>
                (x.Email == model.TenDangNhap || x.TenDangNhap == model.TenDangNhap) &&
                 x.MatKhau == model.MatKhau);

            if (admin != null)
            {
                user = admin;
                role = "Admin";
                id = admin.MaAdmin;
                hoTen = admin.HoTen;
                email = admin.Email;
            }

            // --------------------------------------------------
            // NHÂN VIÊN
            // --------------------------------------------------
            if (user == null)
            {
                var nv = _context.NhanVien.FirstOrDefault(x =>
                    (x.Email == model.TenDangNhap || x.TenDangNhap == model.TenDangNhap) &&
                     x.MatKhau == model.MatKhau);

                if (nv != null)
                {
                    user = nv;
                    role = "NhanVien";
                    id = nv.MaNhanVien;
                    hoTen = nv.HoTen;
                    email = nv.Email;
                    chucDanh = nv.ViTriCongTac;   // ⭐ Trả chức danh
                }
            }

            // --------------------------------------------------
            // NGƯỜI HIẾN MÁU
            // --------------------------------------------------
            if (user == null)
            {
                var nd = _context.NguoiHienMau.FirstOrDefault(x =>
                    (x.Email == model.TenDangNhap || x.TenDangNhap == model.TenDangNhap) &&
                     x.MatKhau == model.MatKhau);

                if (nd != null)
                {
                    user = nd;
                    role = "NguoiDung";
                    id = nd.MaNguoiHienMau;
                    hoTen = nd.HoTen;
                    email = nd.Email;
                }
            }

            // ❌ Không tìm thấy user
            if (user == null)
            {
                return Unauthorized(new { message = "Sai tên đăng nhập hoặc mật khẩu!" });
            }

            // =========================================================
            // 🔐 TẠO JWT TOKEN
            // =========================================================
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, id.ToString()),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, role)
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(12),
                signingCredentials: creds
            );

            string jwt = new JwtSecurityTokenHandler().WriteToken(token);

            // =========================================================
            // 🔁 TRẢ DATA VỀ CHO APP
            // =========================================================
            return Ok(new
            {
                message = "Đăng nhập thành công!",
                token = jwt,
                user = new
                {
                    id,
                    hoTen,
                    email,
                    vaiTro = role,
                    chucDanh = chucDanh   // ⭐ NHÂN VIÊN → trả chức danh. Người khác để rỗng.
                }
            });
        }

        // =========================================================
        // TEST QUYỀN
        // =========================================================
        [Authorize(Roles = "Admin")]
        [HttpGet("test-admin")]
        public IActionResult TestAdmin() => Ok("ADMIN OK");

        [Authorize(Roles = "NhanVien")]
        [HttpGet("test-nhanvien")]
        public IActionResult TestNhanVien() => Ok("NHÂN VIÊN OK");

        [Authorize(Roles = "NguoiDung,Admin,NhanVien")]
        [HttpGet("test-user")]
        public IActionResult TestUser() => Ok("USER OK");
    }
}
