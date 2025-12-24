using DoAn_HienMau_API.Data;
using DoAn_HienMau_API.DTOs;
using DoAn_HienMau_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn_HienMau_API.Controllers
{
    [ApiController]
    [Route("api/admin/tintuc")]
    public class AdminTinTucController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AdminTinTucController(AppDbContext db) => _db = db;

        // GET: api/admin/tintuc?page=1&pageSize=20&q=...&status=all|on|off
        [HttpGet]
        public async Task<IActionResult> AdminList(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? q = null,
            [FromQuery] string status = "all")
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 5, 50);

            var query = _db.TinTucs.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(x => x.TieuDe.Contains(q) || x.NoiDung.Contains(q));

            status = status.ToLower().Trim();
            if (status == "on") query = query.Where(x => x.TrangThai);
            if (status == "off") query = query.Where(x => !x.TrangThai);

            var total = await query.CountAsync();
            var items = await query
                .OrderByDescending(x => x.NgayDang)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new {
                    x.MaTin,
                    x.TieuDe,
                    x.Tag,
                    x.AnhUrl,
                    x.NgayDang,
                    x.TrangThai
                })
                .ToListAsync();

            return Ok(new { page, pageSize, total, items });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TinTucCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.TieuDe) || string.IsNullOrWhiteSpace(dto.NoiDung))
                return BadRequest("Thiếu tiêu đề hoặc nội dung.");

            var tin = new TinTuc
            {
                TieuDe = dto.TieuDe.Trim(),
                NoiDung = dto.NoiDung.Trim(),
                AnhUrl = string.IsNullOrWhiteSpace(dto.AnhUrl) ? null : dto.AnhUrl.Trim(),
                Tag = string.IsNullOrWhiteSpace(dto.Tag) ? null : dto.Tag.Trim(),
                TrangThai = dto.TrangThai,
                NgayDang = DateTime.Now
            };

            _db.TinTucs.Add(tin);
            await _db.SaveChangesAsync();
            return Ok(tin.MaTin);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] TinTucUpdateDto dto)
        {
            var tin = await _db.TinTucs.FirstOrDefaultAsync(x => x.MaTin == id);
            if (tin == null) return NotFound();

            tin.TieuDe = dto.TieuDe.Trim();
            tin.NoiDung = dto.NoiDung.Trim();
            tin.AnhUrl = string.IsNullOrWhiteSpace(dto.AnhUrl) ? null : dto.AnhUrl.Trim();
            tin.Tag = string.IsNullOrWhiteSpace(dto.Tag) ? null : dto.Tag.Trim();
            tin.TrangThai = dto.TrangThai;

            await _db.SaveChangesAsync();
            return Ok(true);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var tin = await _db.TinTucs.FirstOrDefaultAsync(x => x.MaTin == id);
            if (tin == null) return NotFound();

            _db.TinTucs.Remove(tin);
            await _db.SaveChangesAsync();
            return Ok(true);
        }
    }
}
