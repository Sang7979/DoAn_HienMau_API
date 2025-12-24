using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn_HienMau_API.Models
{
    [Table("NhanVien")]
    public class NhanVien
    {
        [Key]
        public int MaNhanVien { get; set; }

        // ================== THÔNG TIN CƠ BẢN ==================
        [Required, MaxLength(100)]
        public string HoTen { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? CCCD { get; set; }

        [Required, MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        // ================== TÀI KHOẢN ==================
        [Required, MaxLength(50)]
        public string TenDangNhap { get; set; } = string.Empty;

        // ⚠️ KHÔNG ĐỂ [Required] – để tránh lỗi khi Update
        [MaxLength(100)]
        public string? MatKhau { get; set; } = string.Empty;

        // ================== LIÊN HỆ ==================
        [MaxLength(20)]
        public string SoDienThoai { get; set; } = string.Empty;

        // ================== CÔNG TÁC ==================
        [MaxLength(100)]
        public string ViTriCongTac { get; set; } = string.Empty;
    }
}
