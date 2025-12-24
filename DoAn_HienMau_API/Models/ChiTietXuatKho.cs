using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn_HienMau_API.Models
{
    [Table("ChiTietXuatKho")]
    public class ChiTietXuatKho
    {
        [Key]
        public int Id { get; set; }

        public int MaPhieuXuat { get; set; }
        public int MaKho { get; set; }

        [MaxLength(5)]
        public string NhomMau { get; set; } = "";

        public int TheTich { get; set; }

        // ✅ FK -> PhieuXuatKho
        [ForeignKey(nameof(MaPhieuXuat))]
        public PhieuXuatKho? PhieuXuatKho { get; set; }

        // ✅ FK -> KhoMau
        [ForeignKey(nameof(MaKho))]
        public KhoMau? KhoMau { get; set; }
    }
}
