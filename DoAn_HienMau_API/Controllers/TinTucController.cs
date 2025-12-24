using DoAn_HienMau_API.Data;
using DoAn_HienMau_API.DTOs;
using DoAn_HienMau_API.Models;
using DoAn_HienMau_API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn_HienMau_API.Controllers
{
    [ApiController]
    [Route("api/tintuc")]
    public class TinTucController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public TinTucController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // ========================= PUBLIC =========================
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] int take = 10)
        {
            take = Math.Clamp(take, 1, 50);

            var items = await _db.TinTucs.AsNoTracking()
                .Where(x => x.TrangThai)
                .OrderByDescending(x => x.NgayDang)
                .Take(take)
                .Select(x => new { x.MaTin, x.TieuDe, x.AnhUrl, x.Tag, x.NgayDang })
                .ToListAsync();

            return Ok(items);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetDetail(int id)
        {
            var tin = await _db.TinTucs.AsNoTracking()
                .Where(x => x.TrangThai && x.MaTin == id)
                .Select(x => new { x.MaTin, x.TieuDe, x.NoiDung, x.AnhUrl, x.Tag, x.NgayDang })
                .FirstOrDefaultAsync();

            return tin == null ? NotFound() : Ok(tin);
        }

        // ========================= ADMIN LIST =========================
        [HttpGet("admin/list")]
        public async Task<IActionResult> AdminList(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50,
            [FromQuery] string q = "",
            [FromQuery] string status = "all")
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);
            q = (q ?? "").Trim();

            var query = _db.TinTucs.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(x => x.TieuDe.Contains(q) || (x.Tag != null && x.Tag.Contains(q)));

            if (status == "on") query = query.Where(x => x.TrangThai);
            if (status == "off") query = query.Where(x => !x.TrangThai);

            var total = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.NgayDang)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new { x.MaTin, x.TieuDe, x.AnhUrl, x.Tag, x.NgayDang, x.TrangThai })
                .ToListAsync();

            return Ok(new { total, items });
        }

        // ========================= JSON CRUD =========================
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TinTucCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.TieuDe)) return BadRequest("Thiếu tiêu đề");
            if (string.IsNullOrWhiteSpace(dto.NoiDung)) return BadRequest("Thiếu nội dung");

            var tin = new TinTuc
            {
                TieuDe = dto.TieuDe.Trim(),
                NoiDung = dto.NoiDung,
                AnhUrl = dto.AnhUrl,
                Tag = dto.Tag,
                TrangThai = dto.TrangThai,
                NgayDang = DateTime.Now
            };

            _db.TinTucs.Add(tin);
            await _db.SaveChangesAsync();
            return Ok(new { tin.MaTin });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] TinTucUpdateDto dto)
        {
            var tin = await _db.TinTucs.FirstOrDefaultAsync(x => x.MaTin == id);
            if (tin == null) return NotFound();

            if (string.IsNullOrWhiteSpace(dto.TieuDe)) return BadRequest("Thiếu tiêu đề");
            if (string.IsNullOrWhiteSpace(dto.NoiDung)) return BadRequest("Thiếu nội dung");

            tin.TieuDe = dto.TieuDe.Trim();
            tin.NoiDung = dto.NoiDung;
            tin.AnhUrl = dto.AnhUrl;
            tin.Tag = dto.Tag;
            tin.TrangThai = dto.TrangThai;

            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var tin = await _db.TinTucs.FirstOrDefaultAsync(x => x.MaTin == id);
            if (tin == null) return NotFound();

            _db.TinTucs.Remove(tin);
            await _db.SaveChangesAsync();
            return Ok();
        }

        // ========================= FORM MODELS =========================
        public class UploadDocxForm
        {
            public IFormFile File { get; set; } = default!;
        }

        public class TinTucMultipartForm
        {
            public string TieuDe { get; set; } = "";
            public string? Tag { get; set; }
            public bool TrangThai { get; set; } = true;

            public IFormFile? Image { get; set; }
            public IFormFile? Docx { get; set; }
        }

        // ========================= UPLOAD DOCX =========================
        [HttpPost("upload-docx")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(20_000_000)]
        public async Task<IActionResult> UploadDocx([FromForm] UploadDocxForm form)
        {
            var file = form.File;
            if (file == null || file.Length == 0) return BadRequest("File rỗng");

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (ext != ".docx") return BadRequest("Chỉ nhận .docx");

            var (savePath, publicUrl) = await SaveToUploadsAsync(file, "tintuc", ".docx");
            var bytes = await System.IO.File.ReadAllBytesAsync(savePath);
            var html = DocxToHtml.Convert(bytes);

            return Ok(new { docUrl = publicUrl, html });
        }

        // ========================= MULTIPART CREATE/UPDATE =========================
        [HttpPost("multipart")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(50_000_000)]
        public async Task<IActionResult> CreateMultipart([FromForm] TinTucMultipartForm form)
        {
            if (string.IsNullOrWhiteSpace(form.TieuDe)) return BadRequest("Thiếu tiêu đề");

            string? anhUrl = null;
            if (form.Image != null && form.Image.Length > 0)
            {
                var imgExt = Path.GetExtension(form.Image.FileName).ToLowerInvariant();
                var ok = new[] { ".jpg", ".jpeg", ".png", ".webp" }.Contains(imgExt);
                if (!ok) return BadRequest("Ảnh chỉ nhận jpg/jpeg/png/webp");

                var (_, url) = await SaveToUploadsAsync(form.Image, "tintuc", imgExt);
                anhUrl = url;
            }

            var noiDungHtml = "<p><i>Nội dung đang cập nhật.</i></p>";
            if (form.Docx != null && form.Docx.Length > 0)
            {
                var docExt = Path.GetExtension(form.Docx.FileName).ToLowerInvariant();
                if (docExt != ".docx") return BadRequest("Word chỉ nhận .docx");

                using var ms = new MemoryStream();
                await form.Docx.CopyToAsync(ms);
                noiDungHtml = DocxToHtml.Convert(ms.ToArray());
            }

            var tin = new TinTuc
            {
                TieuDe = form.TieuDe.Trim(),
                Tag = string.IsNullOrWhiteSpace(form.Tag) ? null : form.Tag.Trim(),
                AnhUrl = anhUrl,
                NoiDung = noiDungHtml,
                TrangThai = form.TrangThai,
                NgayDang = DateTime.Now
            };

            _db.TinTucs.Add(tin);
            await _db.SaveChangesAsync();
            return Ok(new { tin.MaTin, tin.AnhUrl });
        }

        [HttpPut("{id:int}/multipart")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(50_000_000)]
        public async Task<IActionResult> UpdateMultipart(int id, [FromForm] TinTucMultipartForm form)
        {
            var tin = await _db.TinTucs.FirstOrDefaultAsync(x => x.MaTin == id);
            if (tin == null) return NotFound();

            if (string.IsNullOrWhiteSpace(form.TieuDe)) return BadRequest("Thiếu tiêu đề");

            tin.TieuDe = form.TieuDe.Trim();
            tin.Tag = string.IsNullOrWhiteSpace(form.Tag) ? null : form.Tag.Trim();
            tin.TrangThai = form.TrangThai;

            if (form.Image != null && form.Image.Length > 0)
            {
                var imgExt = Path.GetExtension(form.Image.FileName).ToLowerInvariant();
                var ok = new[] { ".jpg", ".jpeg", ".png", ".webp" }.Contains(imgExt);
                if (!ok) return BadRequest("Ảnh chỉ nhận jpg/jpeg/png/webp");

                var (_, url) = await SaveToUploadsAsync(form.Image, "tintuc", imgExt);
                tin.AnhUrl = url;
            }

            if (form.Docx != null && form.Docx.Length > 0)
            {
                var docExt = Path.GetExtension(form.Docx.FileName).ToLowerInvariant();
                if (docExt != ".docx") return BadRequest("Word chỉ nhận .docx");

                using var ms = new MemoryStream();
                await form.Docx.CopyToAsync(ms);
                tin.NoiDung = DocxToHtml.Convert(ms.ToArray());
            }

            await _db.SaveChangesAsync();
            return Ok(new { tin.MaTin, tin.AnhUrl });
        }

        // ========================= SAVE FILE HELPER =========================
        private async Task<(string physicalPath, string publicUrl)> SaveToUploadsAsync(
            IFormFile file, string subFolder, string forceExt)
        {
            var webRoot = _env.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRoot))
                webRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            var folder = Path.Combine(webRoot, "uploads", subFolder);
            Directory.CreateDirectory(folder);

            var safeName = $"{Guid.NewGuid():N}{forceExt}";
            var savePath = Path.Combine(folder, safeName);

            await using (var fs = System.IO.File.Create(savePath))
            {
                await file.CopyToAsync(fs);
            }

            var publicUrl = $"{Request.Scheme}://{Request.Host}/uploads/{subFolder}/{safeName}";
            return (savePath, publicUrl);
        }
    }
}
