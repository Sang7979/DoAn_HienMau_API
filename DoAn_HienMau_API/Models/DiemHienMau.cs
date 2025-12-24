using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn_HienMau_API.Models
{
    [Table("DiemHienMau")]
    public class DiemHienMau
    {
        [Key]
        public int MaDiem { get; set; }

        [Required, MaxLength(150)]
        public string TenDiem { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string DiaChi { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Tinh { get; set; }

        [MaxLength(100)]
        public string? Huyen { get; set; }

        [MaxLength(255)]
        public string? GhiChu { get; set; }

        // ============================================================
        // 🔥 Navigation: Một điểm hiến máu có thể có nhiều lịch hiến máu
        // ============================================================
        public virtual ICollection<LichHienMau>? LichHienMaus { get; set; }
    }
}
