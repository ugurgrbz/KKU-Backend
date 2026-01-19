using Microsoft.AspNetCore.Mvc;
using KampusApi.Models;

namespace KampusApi.Controllers
{
    [ApiController]
    [Route("api/duyurular")]
    public class DuyuruController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DuyuruController(AppDbContext context)
        {
            _context = context;
        }

        // 📢 TÜM DUYURULARI GETİR
        [HttpGet]
        public IActionResult GetDuyurular()
        {
            var duyurular = _context.Duyurular
                .OrderByDescending(d => d.Tarih)
                .ToList();

            return Ok(duyurular);
        }


        // 🗑️ TÜM DUYURULARI TEMİZLE
        [HttpDelete("temizle")]
        public IActionResult TumunuTemizle()
        {
            var tumDuyurular = _context.Duyurular.ToList();

            if (!tumDuyurular.Any())
                return Ok("Zaten duyuru yok");

            _context.Duyurular.RemoveRange(tumDuyurular);
            _context.SaveChanges();

            return Ok("Tüm duyurular silindi");
        }

    }
}
