using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn_HienMau_API.Models
{
    [Table("DangKyHienMau")]
    public class DangKyHienMau
    {
        [Key]
        public int MaDangKy { get; set; }

        // ================================
        // 🔗 KHOÁ NGOẠI
        // ================================
        [ForeignKey(nameof(NguoiHienMau))]
        public int MaNguoiHienMau { get; set; }

        [ForeignKey(nameof(LichHienMau))]
        public int MaLichHienMau { get; set; }

        // ================================
        // 🕒 THÔNG TIN ĐĂNG KÝ
        // ================================
        public DateTime NgayDangKy { get; set; } = DateTime.Now;

        [MaxLength(200)]
        public string? DiaChi { get; set; }

        [MaxLength(100)]
        public string? NgheNghiep { get; set; }

        [MaxLength(100)]
        public string? CongTy { get; set; }

        [MaxLength(50)]
        public string TrangThai { get; set; } = "Chờ duyệt";

        public string? GhiChu { get; set; }
        public DateTime? ThoiGianLayMau { get; set; }

        // ================================
        // 💉 KHẢO SÁT SỨC KHỎE
        // ================================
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


        // ================================
        // 🔬 TRẠNG THÁI XÉT NGHIỆM & HIẾN MÁU
        // ================================
        public string TrangThaiLayMau { get; set; } = "Chưa lấy";

        public int? LuongMauDaHien { get; set; }

        public bool? DatXetNghiem { get; set; }

        // ======== 🔥 DỮ LIỆU XÉT NGHIỆM ========
        public string? NhomMau { get; set; }  // ⭐ BỊ THIẾU — ĐÃ THÊM!
        public bool? HIV { get; set; }
        public bool? HBsAg { get; set; }
        public bool? HCV { get; set; }
        public bool? GiangMai { get; set; }
        public DateTime? NgayDuyet { get; set; }
        public DateTime? NgayTuChoi { get; set; }
        public DateTime? NgayHuy { get; set; }
        public DateTime? NgayDiemDanh { get; set; }
        public DateTime? NgayLayMau { get; set; }
        public DateTime? NgayHienMau { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.Now;


        // ================================
        // 🔗 NAVIGATION
        // ================================
        public NguoiHienMau? NguoiHienMau { get; set; }
        public LichHienMau? LichHienMau { get; set; }
        public bool DaNhapKho { get; set; } = false;

    }
}
