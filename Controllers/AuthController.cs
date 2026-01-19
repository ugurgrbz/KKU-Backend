using KampusApi;
using KampusApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace KampusApi.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // 🔐 LOGIN
        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            if (dto == null)
                return BadRequest("Geçersiz istek");

            var ogrenci = _context.Ogrenciler.FirstOrDefault(o =>
                o.OgrenciNo == dto.OgrenciNo &&
                o.Sifre == dto.Sifre);

            if (ogrenci == null)
                return Unauthorized("Öğrenci no veya şifre hatalı");

            return Ok(new
            {
                
                ogrenci.OgrenciNo,
                ogrenci.Ad,
                ogrenci.Soyad
                // ❌ TelefonNo bilerek dönmüyor
            });
        }

        // 📝 REGISTER
        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            if (dto == null)
                return BadRequest("Geçersiz istek");

            var varMi = _context.Ogrenciler
                .Any(o => o.OgrenciNo == dto.OgrenciNo);

            if (varMi)
                return BadRequest("Bu öğrenci numarası zaten kayıtlı");

            var ogrenci = new Ogrenci
            {
                OgrenciNo = dto.OgrenciNo,
                Sifre = dto.Sifre,        // ⚠️ Şimdilik düz, sonra hash
                Ad = dto.Ad,
                Soyad = dto.Soyad,
                TelefonNo = dto.TelefonNo
            };

            _context.Ogrenciler.Add(ogrenci);
            _context.SaveChanges();

            return Ok("Kayıt başarılı");
        }
    }
}
