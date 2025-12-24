using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn_HienMau_API.Models
{
    [Table("Admin")]
    public class Admin
    {
        [Key]
        public int MaAdmin { get; set; }

        [Required, MaxLength(100)]
        public string HoTen { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string MatKhau { get; set; } = string.Empty;

        [MaxLength(20)]
        public string SoDienThoai { get; set; } = string.Empty;
    }
}
