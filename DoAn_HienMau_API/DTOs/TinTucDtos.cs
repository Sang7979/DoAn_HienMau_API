namespace DoAn_HienMau_API.DTOs
{
    public class TinTucCreateDto
    {
        public string TieuDe { get; set; } = string.Empty;
        public string NoiDung { get; set; } = string.Empty;
        public string? AnhUrl { get; set; }
        public string? Tag { get; set; }
        public bool TrangThai { get; set; } = true;
    }

    public class TinTucUpdateDto : TinTucCreateDto { }
}
