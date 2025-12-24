using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn_HienMau_API.Models
{
    [Table("PhieuXuatKho")]
    public class PhieuXuatKho
    {
        [Key]
        public int MaPhieuXuat { get; set; }

        public DateTime NgayXuat { get; set; } = DateTime.Now;

        // NoiBo | BenhVienKhac
        [MaxLength(50)]
        public string MucDichXuat { get; set; } = "NoiBo";

        public int TongSoTui { get; set; }
        public int TongSoML { get; set; }

        public int MaNhanVien { get; set; }

        // ✅ Navigation: 1 phiếu có nhiều chi tiết
        public virtual ICollection<ChiTietXuatKho>? ChiTietXuatKhos { get; set; }
    }
}
