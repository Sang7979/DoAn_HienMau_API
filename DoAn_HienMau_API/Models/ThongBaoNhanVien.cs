using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn_HienMau_API.Models
{
    [Table("ThongBaoNhanVien")]
    public class ThongBaoNhanVien
    {
        [Key]
        public int MaThongBaoNV { get; set; }

        public int MaNhanVien { get; set; }

        public int? MaLich { get; set; }  // có thể null nếu là thông báo chung

        [MaxLength(200)]
        public string TieuDe { get; set; } = "";

        public string NoiDung { get; set; } = "";

        [MaxLength(50)]
        public string Loai { get; set; } = "info"; // assign | remove | info

        public DateTime ThoiGian { get; set; } = DateTime.Now;

        public bool DaDoc { get; set; } = false;
    }
}
