using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KampusApi.Models;

namespace KampusApi.Controllers
{
    [ApiController]
    [Route("api/esya")]
    public class EsyaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EsyaController(AppDbContext context)
        {
            _context = context;
        }

        // 🔓 HERKESE AÇIK AKTİF İLAN LİSTESİ
        // ❌ Kapalı eşyalar + gizli alanlar DÖNMEZ
        [HttpGet]
        public async Task<IActionResult> GetEsyalar()
        {
            var esyalar = await _context.Esyalar
                .Where(e => !e.Kapandi) // ✅ KAPALI EŞYA GİZLENDİ
                .Select(e => new
                {
                    e.Id,
                    e.OgrenciNo,
                    e.EsyaAdi,
                    e.Aciklama,
                    e.Konum,
                    e.Tarih
                })
                .ToListAsync();

            return Ok(esyalar);
        }

        // ➕ İLAN EKLEME
        [HttpPost]
        public IActionResult EsyaEkle([FromBody] Esya esya)
        {
            esya.Tarih = DateTime.Now;
            esya.Kapandi = false;

            _context.Esyalar.Add(esya);
            _context.SaveChanges();

            // 🔍 Öğrenciyi bul
            var ogrenci = _context.Ogrenciler
                .FirstOrDefault(o => o.OgrenciNo == esya.OgrenciNo);

            // 🔔 Duyuru oluştur
            var duyuru = new Duyuru
            {
                Baslik = "Yeni Eşya Eklendi",
                Aciklama = ogrenci != null
                    ? $"{ogrenci.Ad} adlı kullanıcı yeni bir eşya ekledi."
                    : "Bir kullanıcı yeni bir eşya ekledi.",
                Tarih = DateTime.Now
            };

            _context.Duyurular.Add(duyuru);
            _context.SaveChanges();

            return Ok();
        }



        // 🔐 İLAN DETAY
        // 👉 Sahibi değilse gizli alanlar yok
        [HttpGet("detay/{id}/{ogrenciNo}")]
        public IActionResult EsyaDetay(int id, string ogrenciNo)
        {
            var esya = _context.Esyalar.FirstOrDefault(e => e.Id == id);

            if (esya == null)
                return NotFound();

            // ❌ Kapalı eşya → başkası göremez
            if (esya.Kapandi && esya.OgrenciNo != ogrenciNo)
                return BadRequest("Bu ilan kapatılmıştır");

            // 👤 Sahibi değilse
            if (esya.OgrenciNo != ogrenciNo)
            {
                return Ok(new
                {
                    esya.Id,
                    esya.OgrenciNo,
                    esya.EsyaAdi,
                    esya.Aciklama,
                    esya.Konum,
                    esya.Tarih
                });
            }

            // 👑 Sahibi → tüm alanlar
            return Ok(esya);
        }

        // ❌ İLAN SİL (SADECE SAHİBİ)
        [HttpDelete("{id}/{ogrenciNo}")]
        public async Task<IActionResult> Sil(int id, string ogrenciNo)
        {
            var esya = await _context.Esyalar.FindAsync(id);
            if (esya == null)
                return NotFound();

            if (esya.OgrenciNo != ogrenciNo)
                return Forbid();

            _context.Esyalar.Remove(esya);
            await _context.SaveChangesAsync();

            return Ok("İlan silindi");
        }

        // ✏️ İLAN GÜNCELLE (SADECE SAHİBİ + AÇIK İLAN)
        [HttpPut("{id}/{ogrenciNo}")]
        public async Task<IActionResult> Guncelle(
            int id,
            string ogrenciNo,
            [FromBody] Esya esya)
        {
            if (id != esya.Id)
                return BadRequest();

            var mevcut = await _context.Esyalar.FindAsync(id);
            if (mevcut == null)
                return NotFound();

            if (mevcut.OgrenciNo != ogrenciNo)
                return Forbid();

            if (mevcut.Kapandi)
                return BadRequest("Kapanmış ilan güncellenemez");

            mevcut.EsyaAdi = esya.EsyaAdi;
            mevcut.Aciklama = esya.Aciklama;
            mevcut.Konum = esya.Konum;

            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
