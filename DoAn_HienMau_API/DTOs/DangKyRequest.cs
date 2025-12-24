namespace DoAn_HienMau_API.DTOs
{
    public class DangKyRequest
    {
        // ==========================
        // Thông tin cơ bản để đăng ký
        // ==========================
        public string HoTen { get; set; } = string.Empty;
        public string TenDangNhap { get; set; } = string.Empty;
        public string MatKhau { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // ==========================
        // Thông tin mở rộng (tùy chọn)
        // ==========================
        public string? CCCD { get; set; }      // Căn cước công dân
        public string? SoDienThoai { get; set; } // Số điện thoại
    }
}
