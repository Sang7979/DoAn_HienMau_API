using System.ComponentModel.DataAnnotations;

namespace DoAn_HienMau_API.Models
{
    public class CapNhatThongTinRequest
    {
        [MaxLength(100)]
        public string? HoTen { get; set; }

        [MaxLength(100)]
        public string? Email { get; set; }

        [MaxLength(20)]
        public string? CCCD { get; set; }

        [MaxLength(20)]
        public string? SoDienThoai { get; set; }

        [MaxLength(200)]
        public string? DiaChi { get; set; }

        [MaxLength(100)]
        public string? NgheNghiep { get; set; }

        [MaxLength(100)]
        public string? CongTy { get; set; }

        [MaxLength(100)]
        public string? Tinh { get; set; }

        [MaxLength(100)]
        public string? Huyen { get; set; }

        [MaxLength(100)]
        public string? Phuong { get; set; }
    }
}
