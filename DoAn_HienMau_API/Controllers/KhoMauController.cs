using DoAn_HienMau_API.Data;
using DoAn_HienMau_API.DTOs;
using DoAn_HienMau_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoAn_HienMau_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KhoMauController : ControllerBase
    {
        private readonly AppDbContext _context;

        public KhoMauController(AppDbContext context)
        {
            _context = context;
        }

        // ======================================================
        // 📊 TỔNG HỢP KHO MÁU
        // 👉 CHỈ ĐẾM MÁU ĐÃ NHẬP KHO (TrangThai = "Con")
        // ======================================================
        [HttpGet("tonghop")]
        public IActionResult TongHop()
        {
            var query = _context.KhoMau
                .AsNoTracking()
                .Where(x => x.TrangThai == "Con");

            var tongSoTui = query.Count();

            var tonKhoTheoNhom = query
                .GroupBy(x => x.NhomMau)
                .ToDictionary(g => g.Key, g => g.Count());

            return Ok(new
            {
                tongSoTui,
                donVi = "1 túi ~ 250–450ml",
                tonKhoTheoNhom
            });
        }

        // ======================================================
        // 📥 NHẬP KHO MÁU
        // ======================================================
        [HttpPost("nhap-kho")]
        public IActionResult NhapKho([FromBody] List<int> dsMaDangKy)
        {
            if (dsMaDangKy == null || dsMaDangKy.Count == 0)
                return BadRequest("Danh sách rỗng");

            var dsDangKy = _context.DangKyHienMau
                .Include(x => x.NguoiHienMau)
                .Where(x =>
                    dsMaDangKy.Contains(x.MaDangKy) &&
                    x.DatXetNghiem == true &&
                    x.DaNhapKho == false &&
                    x.TrangThai == "Đã hiến"
                )
                .ToList();

            if (dsDangKy.Count == 0)
                return NotFound("Không có đơn vị hợp lệ để nhập kho");

            foreach (var dk in dsDangKy)
            {
                var nhomMau = dk.NhomMau ?? dk.NguoiHienMau?.NhomMau;
                if (string.IsNullOrEmpty(nhomMau) || nhomMau == "--")
                    return BadRequest($"Đơn {dk.MaDangKy} chưa có nhóm máu");

                if (dk.LuongMauDaHien == null)
                    return BadRequest($"Đơn {dk.MaDangKy} chưa có lượng máu");

                if (dk.NgayHienMau == null)
                    return BadRequest($"Đơn {dk.MaDangKy} chưa có ngày hiến");

                var kho = new KhoMau
                {
                    MaDangKy = dk.MaDangKy,
                    NhomMau = nhomMau,
                    TheTich = dk.LuongMauDaHien.Value,
                    NgayNhapKho = DateTime.Now,
                    HanSuDung = dk.NgayHienMau.Value.AddDays(35),
                    TrangThai = "Con"
                };

                _context.KhoMau.Add(kho);
                dk.DaNhapKho = true;
            }

            _context.SaveChanges();

            return Ok(new
            {
                soLuong = dsDangKy.Count,
                message = "Nhập kho thành công"
            });
        }

        // ======================================================
        // ✅ LẤY KHO CÒN HẠN (Con + chưa hết hạn)
        // ======================================================
        [HttpGet("con")]
        public IActionResult GetKhoCon()
        {
            var ds = _context.KhoMau
                .AsNoTracking()
                .Where(x => x.TrangThai == "Con" && x.HanSuDung >= DateTime.Now)
                .OrderBy(x => x.HanSuDung)
                .Select(x => new
                {
                    x.MaKho,
                    x.NhomMau,
                    x.TheTich,
                    ngayHetHan = x.HanSuDung,
                    x.MaDangKy
                })
                .ToList();

            return Ok(ds);
        }

        // ======================================================
        // 📤 XUẤT KHO
        // ======================================================
        [HttpPost("xuat-kho")]
        public async Task<IActionResult> XuatKho([FromBody] XuatKhoRequest req)
        {
            if (req.DsMaKho == null || req.DsMaKho.Count == 0)
                return BadRequest("Danh sách túi máu rỗng.");

            var dsKho = await _context.KhoMau
                .Where(k => req.DsMaKho.Contains(k.MaKho) && k.TrangThai == "Con")
                .ToListAsync();

            if (dsKho.Count != req.DsMaKho.Count)
                return BadRequest("Có túi máu không hợp lệ hoặc đã xuất.");

            using var trans = await _context.Database.BeginTransactionAsync();
            try
            {
                var phieu = new PhieuXuatKho
                {
                    NgayXuat = req.NgayXuat,
                    MucDichXuat = req.MucDichXuat,
                    MaNhanVien = req.MaNhanVien,
                    TongSoTui = dsKho.Count,
                    TongSoML = dsKho.Sum(x => x.TheTich),
                };

                _context.PhieuXuatKho.Add(phieu);
                await _context.SaveChangesAsync();

                foreach (var kho in dsKho)
                {
                    var ct = new ChiTietXuatKho
                    {
                        MaPhieuXuat = phieu.MaPhieuXuat,
                        MaKho = kho.MaKho,
                        NhomMau = kho.NhomMau,
                        TheTich = kho.TheTich,
                    };
                    _context.ChiTietXuatKho.Add(ct);

                    kho.TrangThai = "DaXuat";
                }

                await _context.SaveChangesAsync();
                await trans.CommitAsync();

                return Ok(new
                {
                    maPhieuXuat = phieu.MaPhieuXuat,
                    tongSoTui = phieu.TongSoTui,
                    tongSoML = phieu.TongSoML
                });
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync();
                return StatusCode(500, ex.Message);
            }
        }

        // ======================================================
        // 📊 THỐNG KÊ (Ngày/Tuần/Tháng/Năm)
        // ======================================================
        [HttpGet("thongke")]
        public async Task<ActionResult<ThongKeKhoResponse>> ThongKe(
            [FromQuery] string mode = "day",
            [FromQuery] DateTime? date = null)
        {
            var d = date ?? DateTime.Now;
            var (start, endEx) = GetRange(mode, d);
            var (prevStart, prevEndEx) = (start - (endEx - start), start);

            var nhapCur = await _context.KhoMau.CountAsync(x => x.NgayNhapKho >= start && x.NgayNhapKho < endEx);
            var nhapPrev = await _context.KhoMau.CountAsync(x => x.NgayNhapKho >= prevStart && x.NgayNhapKho < prevEndEx);

            var xuatCur = await _context.ChiTietXuatKho
                .Include(x => x.PhieuXuatKho)
                .CountAsync(x => x.PhieuXuatKho!.NgayXuat >= start && x.PhieuXuatKho.NgayXuat < endEx);

            var xuatPrev = await _context.ChiTietXuatKho
                .Include(x => x.PhieuXuatKho)
                .CountAsync(x => x.PhieuXuatKho!.NgayXuat >= prevStart && x.PhieuXuatKho.NgayXuat < prevEndEx);

            var ton = await _context.KhoMau
                .AsNoTracking()
                .Where(x => x.TrangThai == "Con")
                .ToListAsync();

            var tongMLTrongKho = ton.Sum(x => x.TheTich);

            var groups = new[] { "A+", "A-", "B+", "B-", "O+", "O-", "AB+", "AB-" };
            var tiLe = new Dictionary<string, double>();
            foreach (var g in groups)
            {
                var ml = ton.Where(x => x.NhomMau == g).Sum(x => x.TheTich);
                var pct = tongMLTrongKho == 0 ? 0 : (ml * 100.0 / tongMLTrongKho);
                tiLe[g] = Math.Round(pct, 1);
            }

            var gdNhap = await _context.KhoMau.AsNoTracking()
                .OrderByDescending(x => x.NgayNhapKho)
                .Take(50)
                .Select(x => new GiaoDichKhoDto
                {
                    Loai = "Nhap",
                    NhomMau = x.NhomMau,
                    TheTich = x.TheTich,
                    ThoiGian = x.NgayNhapKho,
                    GhiChu = "Từ: Hiến tình nguyện"
                })
                .ToListAsync();

            var gdTieuHuy = await _context.KhoMau.AsNoTracking()
                .Where(x => x.NgayHuy != null)
                .OrderByDescending(x => x.NgayHuy)
                .Take(50)
                .Select(x => new GiaoDichKhoDto
                {
                    Loai = "TieuHuy",
                    NhomMau = x.NhomMau,
                    TheTich = x.TheTich,
                    ThoiGian = x.NgayHuy!.Value,
                    GhiChu = "Tiêu hủy: " + (x.LyDoHuy ?? "Tiêu hủy")
                })
                .ToListAsync();

            var gdXuat = await _context.ChiTietXuatKho.AsNoTracking()
                .Include(x => x.PhieuXuatKho)
                .OrderByDescending(x => x.PhieuXuatKho!.NgayXuat)
                .Take(50)
                .Select(x => new GiaoDichKhoDto
                {
                    Loai = "Xuat",
                    NhomMau = x.NhomMau,
                    TheTich = x.TheTich,
                    ThoiGian = x.PhieuXuatKho!.NgayXuat,
                    GhiChu = x.PhieuXuatKho!.MucDichXuat == "NoiBo"
                        ? "Đến: Nội bộ"
                        : "Đến: Bệnh viện khác"
                })
                .ToListAsync();

            var giaoDich = gdNhap
                .Concat(gdXuat)
                .Concat(gdTieuHuy)
                .OrderByDescending(x => x.ThoiGian)
                .Take(15)
                .ToList();

            return new ThongKeKhoResponse
            {
                TongNhapTui = nhapCur,
                PhanTramNhapSoVoiTruoc = CalcDelta(nhapCur, nhapPrev),
                TongXuatTui = xuatCur,
                PhanTramXuatSoVoiTruoc = CalcDelta(xuatCur, xuatPrev),
                TongMLTrongKho = tongMLTrongKho,
                TiLeTheoNhom = tiLe,
                GiaoDichGanDay = giaoDich
            };
        }

        // ======================================================
        // ✅ XEM TẤT CẢ GIAO DỊCH (Paged)
        // GET: api/KhoMau/giaodich?type=All|Nhap|Xuat|TieuHuy&from=2025-12-01&to=2025-12-21&page=1&pageSize=30&nhomMau=A+
        // ======================================================
        [HttpGet("giaodich")]
        public async Task<IActionResult> GetGiaoDich(
            [FromQuery] string type = "All",
            [FromQuery] string? nhomMau = null,
            [FromQuery] DateTime? from = null,
            [FromQuery] DateTime? to = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 30)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 30;
            if (pageSize > 100) pageSize = 100;

            // mặc định 30 ngày gần nhất
            var fromDt = (from ?? DateTime.Now.AddDays(-30)).Date;

            // inclusive ngày cuối: toEx = to.Date + 1 ngày
            var toEx = ((to ?? DateTime.Now).Date).AddDays(1);

            type = (type ?? "All").Trim();

            // ===== NHẬP =====
            var qNhap = _context.KhoMau.AsNoTracking()
                .Where(x => x.NgayNhapKho >= fromDt && x.NgayNhapKho < toEx)
                .Select(x => new GiaoDichKhoDto
                {
                    Loai = "Nhap",
                    NhomMau = x.NhomMau,
                    TheTich = x.TheTich,
                    ThoiGian = x.NgayNhapKho,
                    GhiChu = "Từ: Hiến tình nguyện"
                });

            // ===== XUẤT =====
            var qXuat = _context.ChiTietXuatKho.AsNoTracking()
                .Include(x => x.PhieuXuatKho)
                .Where(x => x.PhieuXuatKho != null &&
                            x.PhieuXuatKho.NgayXuat >= fromDt &&
                            x.PhieuXuatKho.NgayXuat < toEx)
                .Select(x => new GiaoDichKhoDto
                {
                    Loai = "Xuat",
                    NhomMau = x.NhomMau,
                    TheTich = x.TheTich,
                    ThoiGian = x.PhieuXuatKho!.NgayXuat,
                    GhiChu = x.PhieuXuatKho!.MucDichXuat == "NoiBo"
                        ? "Đến: Nội bộ"
                        : "Đến: Bệnh viện khác"
                });

            // ===== TIÊU HỦY =====
            var qHuy = _context.KhoMau.AsNoTracking()
                .Where(x => x.NgayHuy != null && x.NgayHuy >= fromDt && x.NgayHuy < toEx)
                .Select(x => new GiaoDichKhoDto
                {
                    Loai = "TieuHuy",
                    NhomMau = x.NhomMau,
                    TheTich = x.TheTich,
                    ThoiGian = x.NgayHuy!.Value,
                    GhiChu = "Tiêu hủy: " + (x.LyDoHuy ?? "Tiêu hủy")
                });

            IQueryable<GiaoDichKhoDto> q;

            if (string.Equals(type, "All", StringComparison.OrdinalIgnoreCase))
                q = qNhap.Concat(qXuat).Concat(qHuy);
            else if (string.Equals(type, "Nhap", StringComparison.OrdinalIgnoreCase))
                q = qNhap;
            else if (string.Equals(type, "Xuat", StringComparison.OrdinalIgnoreCase))
                q = qXuat;
            else
                q = qHuy; // TieuHuy

            if (!string.IsNullOrWhiteSpace(nhomMau))
            {
                nhomMau = nhomMau.Trim();
                q = q.Where(x => x.NhomMau == nhomMau);
            }

            q = q.OrderByDescending(x => x.ThoiGian);

            var total = await q.CountAsync();
            var totalPages = (int)Math.Ceiling(total / (double)pageSize);
            var resultItems = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            var hasMore = page < totalPages;

            // TRẢ CAMELCASE cho Flutter dễ parse: items/page/pageSize/total/totalPages/hasMore
            return Ok(new
            {
                page,
                pageSize,
                total,
                totalPages,
                hasMore,
                items = resultItems
            });
        }

        // ======================================================
        // ⚠️ CẢNH BÁO HẾT HẠN
        // ======================================================
        [HttpGet("canhbao")]
        public async Task<ActionResult<CanhBaoKhoResponse>> CanhBao([FromQuery] int days = 7)
        {
            if (days <= 0) days = 7;

            var now = DateTime.Now.Date;
            var end = now.AddDays(days);

            var ds = await _context.KhoMau
                .AsNoTracking()
                .Where(x => x.TrangThai == "Con" && x.HanSuDung.Date <= end)
                .OrderBy(x => x.HanSuDung)
                .Select(x => new
                {
                    x.MaKho,
                    x.NhomMau,
                    x.TheTich,
                    NgayHetHan = x.HanSuDung
                })
                .ToListAsync();

            var items = ds.Select(x =>
            {
                var conLai = (x.NgayHetHan.Date - now).Days;
                var muc = conLai <= 3 ? (conLai < 0 || conLai == 0 ? "HetHan" : "NguyCap") : "SapHetHan";

                return new CanhBaoKhoItemDto
                {
                    MaKho = x.MaKho,
                    MaTui = $"K-{x.MaKho:D5}",
                    NhomMau = x.NhomMau,
                    TheTich = x.TheTich,
                    NgayHetHan = x.NgayHetHan,
                    ConLaiNgay = conLai,
                    MucCanhBao = muc
                };
            }).ToList();

            var canXuLyNgay = items.Where(x => x.ConLaiNgay <= 3).ToList();
            var sapHetHan = items.Where(x => x.ConLaiNgay > 3).ToList();

            return new CanhBaoKhoResponse
            {
                TongSoCanhBao = items.Count,
                NguyCap = canXuLyNgay.Count,
                CanXuLyNgay = canXuLyNgay,
                SapHetHan = sapHetHan
            };
        }

        // ======================================================
        // 🗑️ TIÊU HỦY
        // ======================================================
        [HttpPost("tieu-huy")]
        public async Task<IActionResult> TieuHuy([FromBody] TieuHuyKhoRequest req)
        {
            if (req.DsMaKho == null || req.DsMaKho.Count == 0)
                return BadRequest("Danh sách túi rỗng.");

            var ds = await _context.KhoMau
                .Where(x => req.DsMaKho.Contains(x.MaKho) && x.TrangThai == "Con")
                .ToListAsync();

            if (ds.Count == 0)
                return NotFound("Không có túi hợp lệ để tiêu hủy.");

            var now = DateTime.Now;

            foreach (var x in ds)
            {
                x.TrangThai = "Huy";
                x.NgayHuy = now;
                x.LyDoHuy = string.IsNullOrWhiteSpace(req.LyDo) ? "Tiêu hủy" : req.LyDo;
                x.MaNhanVienHuy = req.MaNhanVien;
            }

            await _context.SaveChangesAsync();
            return Ok(new { soLuong = ds.Count, message = "Tiêu hủy thành công" });
        }

        // ======================================================
        // Helpers
        // ======================================================
        private static double CalcDelta(int cur, int prev)
        {
            if (prev == 0) return cur == 0 ? 0 : 100;
            return Math.Round(((cur - prev) * 100.0 / prev), 1);
        }

        private static (DateTime start, DateTime endEx) GetRange(string mode, DateTime date)
        {
            mode = (mode ?? "day").ToLower();
            date = date.Date;

            if (mode == "week")
            {
                int diff = (int)date.DayOfWeek == 0 ? 6 : ((int)date.DayOfWeek - 1);
                var start = date.AddDays(-diff);
                return (start, start.AddDays(7));
            }

            if (mode == "month")
            {
                var start = new DateTime(date.Year, date.Month, 1);
                return (start, start.AddMonths(1));
            }

            if (mode == "year")
            {
                var start = new DateTime(date.Year, 1, 1);
                return (start, start.AddYears(1));
            }

            return (date, date.AddDays(1));
        }
    }
}
