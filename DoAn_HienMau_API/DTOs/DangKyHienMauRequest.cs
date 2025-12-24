using System;
using System.ComponentModel.DataAnnotations;

namespace DoAn_HienMau_API.DTOs
{
    public class DangKyHienMauRequest
    {
        [Required]
        public int MaNguoiDung { get; set; }

        [Required]
        public int MaLichHienMau { get; set; }

        public string? DiaChi { get; set; }
        public string? NgheNghiep { get; set; }
        public string? CongTy { get; set; }

        // Khảo sát sức khỏe
        public bool DaTungHienMau { get; set; }
        public DateTime? NgayHienGanNhat { get; set; }

        public bool MacBenh { get; set; }
        public bool NghienRuou { get; set; }
        public bool PhauThuat { get; set; }
        public bool ChichNguaDai { get; set; }

        public bool SutCan { get; set; }
        public bool XamMinh { get; set; }
        public bool QuanHeNguyCo { get; set; }

        public bool SotPhatBan { get; set; }
        public bool ChichNguaGanB { get; set; }

        public bool CamLanh { get; set; }
        public bool DungThuoc { get; set; }
        public bool ChichNguaUonVan { get; set; }

        public bool TanTat { get; set; }
    }
}
