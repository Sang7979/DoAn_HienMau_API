using DoAn_HienMau_API.Data;
using DoAn_HienMau_API.Models;
using Microsoft.AspNetCore.Mvc;

namespace DoAn_HienMau_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll() =>
            Ok(_context.Admin.ToList());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var a = _context.Admin.Find(id);
            return a == null ? NotFound() : Ok(a);
        }
    }
}
