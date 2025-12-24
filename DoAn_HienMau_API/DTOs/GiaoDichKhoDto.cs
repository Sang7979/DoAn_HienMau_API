namespace DoAn_HienMau_API.DTOs
{
    public class GiaoDichKhoDto
    {
        public string Loai { get; set; } = "";     // "Nhap" | "Xuat" | "TieuHuy"
        public string NhomMau { get; set; } = "";
        public int TheTich { get; set; }
        public DateTime ThoiGian { get; set; }
        public string? GhiChu { get; set; }
    }
}
