using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KampusApi.Models;

namespace KampusApi.Controllers
{
    [ApiController]
    [Route("api/talep")]
    public class TalepController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TalepController(AppDbContext context)
        {
            _context = context;
        }

        // ➕ TALEP OLUŞTUR
        [HttpPost]
        public IActionResult TalepOlustur([FromBody] Talep talep)
        {
            var esya = _context.Esyalar.FirstOrDefault(e => e.Id == talep.EsyaId);
            if (esya == null)
                return NotFound("Eşya bulunamadı");

            if (esya.Kapandi)
                return BadRequest("Bu eşya için talep süreci kapanmıştır");

            if (esya.OgrenciNo == talep.TalepEdenOgrenciNo)
                return BadRequest("Kendi eşyana talep atamazsın");

            talep.Durum = TalepDurumu.Beklemede;
            talep.Tarih = DateTime.Now;

            _context.Talepler.Add(talep);
            _context.SaveChanges();

            return Ok();
        }

        // 📥 GELEN TALEPLER (EŞYA SAHİBİ)
        [HttpGet("gelen/{ogrenciNo}")]
        public IActionResult GelenTalepler(string ogrenciNo)
        {
            var talepler = _context.Talepler
                .Include(t => t.Esya)
                .Where(t => t.Esya != null && t.Esya.OgrenciNo == ogrenciNo)
                .Select(t => new
                {
                    id = t.Id,
                    esyaId = t.EsyaId,
                    esyaAdi = t.Esya!.EsyaAdi,
                    talepEdenOgrenciNo = t.TalepEdenOgrenciNo,
                    talepAciklama = t.TalepAciklama,
                    talepFotoUrl = t.TalepFotoUrl, // 📸 EKLENDİ
                    durum = t.Durum.ToString(),
                    tarih = t.Tarih
                })
                .ToList();

            return Ok(talepler);
        }

        // 📤 GİDEN TALEPLER (TALEP EDEN)
        [HttpGet("giden/{ogrenciNo}")]
        public IActionResult GidenTalepler(string ogrenciNo)
        {
            var talepler = _context.Talepler
                .Include(t => t.Esya)
                .Where(t => t.TalepEdenOgrenciNo == ogrenciNo)
                .Select(t => new
                {
                    id = t.Id,
                    esyaId = t.EsyaId,
                    esyaAdi = t.Esya != null ? t.Esya.EsyaAdi : null,
                    talepAciklama = t.TalepAciklama,
                    talepFotoUrl = t.TalepFotoUrl, // 📸 EKLENDİ
                    durum = t.Durum.ToString(),
                    tarih = t.Tarih
                })
                .ToList();

            return Ok(talepler);
        }

        // ✅ TALEP KABUL → EŞYA KAPANIR
        [HttpPut("kabul/{id}")]
        public IActionResult Kabul(int id)
        {
            var talep = _context.Talepler
                .Include(t => t.Esya)
                .FirstOrDefault(t => t.Id == id);

            if (talep == null)
                return NotFound("Talep bulunamadı");

            talep.Durum = TalepDurumu.Kabul;

            if (talep.Esya != null)
                talep.Esya.Kapandi = true;

            var digerTalepler = _context.Talepler
                .Where(t => t.EsyaId == talep.EsyaId &&
                            t.Id != id &&
                            t.Durum == TalepDurumu.Beklemede)
                .ToList();

            foreach (var t in digerTalepler)
                t.Durum = TalepDurumu.Reddedildi;

            _context.SaveChanges();
            return Ok();
        }

        // ❌ TALEP RED
        [HttpPut("red/{id}")]
        public IActionResult Red(int id)
        {
            var talep = _context.Talepler.Find(id);
            if (talep == null)
                return NotFound();

            talep.Durum = TalepDurumu.Reddedildi;
            _context.SaveChanges();

            return Ok();
        }

        // 🗑️ TALEP SİL
        [HttpDelete("{id}/{ogrenciNo}")]
        public IActionResult TalepSil(int id, string ogrenciNo)
        {
            var talep = _context.Talepler
                .Include(t => t.Esya)
                .FirstOrDefault(t => t.Id == id);

            if (talep == null)
                return NotFound("Talep bulunamadı");

            bool talepEdenMi = talep.TalepEdenOgrenciNo == ogrenciNo;
            bool esyaSahibiMi = talep.Esya != null && talep.Esya.OgrenciNo == ogrenciNo;

            if (!talepEdenMi && !esyaSahibiMi)
                return Forbid();

            if (talepEdenMi && talep.Durum == TalepDurumu.Kabul)
                return BadRequest("Kabul edilen talep silinemez");

            if (esyaSahibiMi && talep.Durum != TalepDurumu.Reddedildi)
                return BadRequest("Sadece reddedilen talepler silinebilir");

            _context.Talepler.Remove(talep);
            _context.SaveChanges();

            return Ok("Talep silindi");
        }

        // 📞 İLETİŞİM BİLGİSİ
        [HttpGet("{id}/{ogrenciNo}/iletisim")]
        public IActionResult IletisimBilgisi(int id, string ogrenciNo)
        {
            var talep = _context.Talepler
                .Include(t => t.Esya)
                .FirstOrDefault(t => t.Id == id);

            if (talep == null)
                return NotFound("Talep bulunamadı");

            if (talep.Durum != TalepDurumu.Kabul)
                return BadRequest("Talep kabul edilmemiş");

            bool talepEdenMi = talep.TalepEdenOgrenciNo == ogrenciNo;
            bool esyaSahibiMi = talep.Esya != null && talep.Esya.OgrenciNo == ogrenciNo;

            if (!talepEdenMi && !esyaSahibiMi)
                return Forbid();

            var talepEden = _context.Ogrenciler
                .FirstOrDefault(o => o.OgrenciNo == talep.TalepEdenOgrenciNo);

            var esyaSahibi = _context.Ogrenciler
                .FirstOrDefault(o => o.OgrenciNo == talep.Esya!.OgrenciNo);

            return Ok(new
            {
                talepEdenTelefon = talepEden?.TelefonNo,
                esyaSahibiTelefon = esyaSahibi?.TelefonNo
            });
        }
    }
}
