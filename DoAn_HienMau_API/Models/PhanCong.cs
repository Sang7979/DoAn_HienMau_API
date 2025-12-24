using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn_HienMau_API.Models
{
    public class PhanCong
    {
        public int Id { get; set; }
        public int MaLich { get; set; }
        public int MaNhanVien { get; set; }
        public string VaiTro { get; set; }

        [ForeignKey("MaLich")]
        public LichHienMau LichHienMau { get; set; }

        [ForeignKey("MaNhanVien")]
        public NhanVien NhanVien { get; set; }
    }
}
