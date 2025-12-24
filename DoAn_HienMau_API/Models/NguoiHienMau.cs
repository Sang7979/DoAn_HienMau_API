using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn_HienMau_API.Models
{
    [Table("NguoiHienMau")]
    public class NguoiHienMau
    {
        [Key]
        public int MaNguoiHienMau { get; set; }

        [Required, MaxLength(100)]
        public string HoTen { get; set; } = string.Empty;

        // CCCD có thể null (người dùng chưa cập nhật)
        [MaxLength(20)]
        public string? CCCD { get; set; }

        [Required, MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string MatKhau { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? SoDienThoai { get; set; }

        // Nhóm máu mặc định
        [MaxLength(5)]
        public string NhomMau { get; set; } = "--";

        public int SoLanHien { get; set; } = 0;

        // ============================================
        // 🔥 Navigation: 1 người hiến máu -> nhiều đăng ký
        // ============================================
        public virtual ICollection<DangKyHienMau>? DangKyHienMaus { get; set; }
    }
}
