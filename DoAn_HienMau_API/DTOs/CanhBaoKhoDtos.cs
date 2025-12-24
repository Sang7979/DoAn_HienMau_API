namespace DoAn_HienMau_API.Models
{
    public class CanhBaoKhoItemDto
    {
        public int MaKho { get; set; }
        public string MaTui { get; set; } = "";
        public string NhomMau { get; set; } = "";
        public int TheTich { get; set; }
        public DateTime NgayHetHan { get; set; }
        public int ConLaiNgay { get; set; }
        public string MucCanhBao { get; set; } = ""; // HetHan | NguyCap | SapHetHan
    }

    public class CanhBaoKhoResponse
    {
        public int TongSoCanhBao { get; set; }
        public int NguyCap { get; set; } // <= 3 ngày hoặc đã hết hạn
        public List<CanhBaoKhoItemDto> CanXuLyNgay { get; set; } = new();
        public List<CanhBaoKhoItemDto> SapHetHan { get; set; } = new();
    }

    public class TieuHuyKhoRequest
    {
        public List<int> DsMaKho { get; set; } = new();
        public string? LyDo { get; set; }
    }
}
