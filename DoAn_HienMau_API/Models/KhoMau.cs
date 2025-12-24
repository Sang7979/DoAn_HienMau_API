using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn_HienMau_API.Models
{
    [Table("KhoMau")]
    public class KhoMau
    {
        [Key]
        public int MaKho { get; set; }

        // 🔗 Liên kết nguồn gốc túi máu
        public int MaDangKy { get; set; }

        [ForeignKey(nameof(MaDangKy))]
        public DangKyHienMau DangKyHienMau { get; set; }

        // 🔬 Thông tin túi máu
        [MaxLength(5)]
        public string NhomMau { get; set; }

        public int TheTich { get; set; } // ml

        public DateTime NgayNhapKho { get; set; } = DateTime.Now;

        public DateTime HanSuDung { get; set; }

        // Con | DaXuat | Huy | HetHan
        [MaxLength(20)]
        public string TrangThai { get; set; } = "Con";
        public DateTime? NgayHuy { get; set; }

        [MaxLength(200)]
        public string? LyDoHuy { get; set; }

        public int? MaNhanVienHuy { get; set; }

    }
}
