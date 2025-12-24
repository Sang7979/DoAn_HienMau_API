namespace DoAn_HienMau_API.DTOs
{
    public class KetQuaRequest
    {
        public string? NhomMau { get; set; }

        public string? HIV { get; set; }      // "Âm tính" / "Dương tính"
        public string? HBsAg { get; set; }
        public string? HCV { get; set; }
        public string? GiangMai { get; set; }

        public bool? DatXetNghiem { get; set; }
    }
}
