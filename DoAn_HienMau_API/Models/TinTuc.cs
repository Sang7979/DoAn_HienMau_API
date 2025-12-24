using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoAn_HienMau_API.Models
{
    [Table("TinTuc")]
    public class TinTuc
    {
        [Key]
        public int MaTin { get; set; }

        [Required, MaxLength(200)]
        public string TieuDe { get; set; } = string.Empty;

        // LƯU HTML (docx convert) luôn
        [Required]
        [Column(TypeName = "nvarchar(max)")]
        public string NoiDung { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? AnhUrl { get; set; }

        [MaxLength(50)]
        public string? Tag { get; set; }

        public DateTime NgayDang { get; set; } = DateTime.Now;

        public bool TrangThai { get; set; } = true;
    }
}
