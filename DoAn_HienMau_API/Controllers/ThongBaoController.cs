using DoAn_HienMau_API.Data;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ThongBaoController : ControllerBase
{
    private readonly AppDbContext _context;

    public ThongBaoController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("{maNguoi}")]
    public IActionResult GetThongBao(int maNguoi)
    {
        var list = _context.ThongBao
            .Where(x => x.MaNguoiHienMau == maNguoi)
            .OrderByDescending(x => x.ThoiGian)
            .Select(x => new
            {
                x.MaThongBao,   // ✅ ĐÚNG FIELD
                x.TieuDe,
                x.NoiDung,
                x.Loai,
                x.ThoiGian,
                x.MaDangKy
            })
            .ToList();

        return Ok(list);
    }

}
