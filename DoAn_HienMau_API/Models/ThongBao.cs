using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn_HienMau_API.Models
{
    [Table("ThongBao")]
    public class ThongBao
    {
        [Key]
        public int MaThongBao { get; set; }

        public int MaNguoiHienMau { get; set; }
        public int? MaDangKy { get; set; }

        [Required, MaxLength(200)]
        public string TieuDe { get; set; } = "";

        [Required, MaxLength(500)]
        public string NoiDung { get; set; } = "";

        [Required, MaxLength(50)]
        public string Loai { get; set; } = "";

        public DateTime ThoiGian { get; set; } = DateTime.Now;

        public bool DaDoc { get; set; } = false;
    }
}
