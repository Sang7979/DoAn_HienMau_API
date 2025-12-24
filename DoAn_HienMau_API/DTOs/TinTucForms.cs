using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace DoAn_HienMau_API.DTOs
{
    public class UploadDocxForm
    {
        [Required]
        public IFormFile File { get; set; } = default!;
    }

    public class TinTucMultipartForm
    {
        [Required]
        public string TieuDe { get; set; } = string.Empty;

        public string? Tag { get; set; } = null;

        public bool TrangThai { get; set; } = true;

        // chọn ảnh nền (optional)
        public IFormFile? Image { get; set; } = null;

        // file Word .docx (optional)
        public IFormFile? Docx { get; set; } = null;
    }
}
