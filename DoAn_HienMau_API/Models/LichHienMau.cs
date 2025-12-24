using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn_HienMau_API.Models
{
    [Table("LichHienMau")]
    public class LichHienMau
    {
        [Key]
     
        public int MaLich { get; set; }

        // ========================== THÔNG TIN CHÍNH ==========================
        [Required, MaxLength(200)]
        public string TieuDe { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? BenhVien { get; set; }

        [MaxLength(200)]
        public string? DiaDiem { get; set; }

        public DateTime NgayHien { get; set; }

        [MaxLength(20)]
        public string? ThuTrongTuan { get; set; }

        [MaxLength(10)]
        public string? ThoiGianBatDau { get; set; }

        [MaxLength(10)]
        public string? ThoiGianKetThuc { get; set; }

        public int SoLuongToiDa { get; set; } = 50;

        public int SoLuongDaDangKy { get; set; } = 0;

        [MaxLength(50)]
        public string? LoaiHienMau { get; set; }

        // ⭐ FIELD bị thiếu (Flutter đang gửi lên API)
        [MaxLength(50)]
        public string? VaiTro { get; set; }


        // ========================== NAVIGATION ==========================

        // Danh sách người đăng ký hiến máu
        public virtual ICollection<DangKyHienMau>? DangKyHienMaus { get; set; }

        // Danh sách nhân viên được phân công
        public virtual ICollection<PhanCong>? PhanCongs { get; set; }
        public bool DaHoanThanhCaHien { get; set; } = false;
        public DateTime? NgayHoanThanhCaHien { get; set; }

    }
}
