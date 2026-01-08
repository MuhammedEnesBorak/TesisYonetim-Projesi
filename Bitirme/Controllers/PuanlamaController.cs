using HaliSahaApi.Data;
using HaliSahaApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace HaliSahaApi.Controllers
{
    public class PuanlamaDto
    {
        public int RezervasyonId { get; set; }
        public int OyVerenId { get; set; }
        public int OyAlanId { get; set; }
        public int Puan { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class PuanlamaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PuanlamaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> PuanVer([FromBody] PuanlamaDto model)
        {
            // 1. KURAL: Kendine puan veremez
            if (model.OyVerenId == model.OyAlanId) return BadRequest("Kendinize puan veremezsiniz.");

            // 2. KURAL: Puan aralığı
            if (model.Puan < 1 || model.Puan > 10) return BadRequest("Puan 1-10 arasında olmalıdır.");

            // 3. KURAL: TAKIM KONTROLÜ (YENİ)
            // Oy veren ve oy alanın takım bilgilerini çekiyoruz
            var oyVerenKayit = await _context.MacOyunculari
                .FirstOrDefaultAsync(m => m.RezervasyonId == model.RezervasyonId && m.KullaniciId == model.OyVerenId);

            var oyAlanKayit = await _context.MacOyunculari
                .FirstOrDefaultAsync(m => m.RezervasyonId == model.RezervasyonId && m.KullaniciId == model.OyAlanId);

            if (oyVerenKayit == null || oyAlanKayit == null)
            {
                return BadRequest("Oyuncular bu maçta bulunamadı.");
            }

            // *** CAN ALICI NOKTA: TAKIMLAR AYNI MI? ***
            if (oyVerenKayit.Takim != oyAlanKayit.Takim)
            {
                return BadRequest("Sadece kendi takımınızdaki arkadaşlara puan verebilirsiniz.");
            }

            // 4. KURAL: Mükerrer oy
            bool zatenVerdi = await _context.Puanlamalar.AnyAsync(p =>
                p.RezervasyonId == model.RezervasyonId &&
                p.OyVerenId == model.OyVerenId &&
                p.OyAlanId == model.OyAlanId);

            if (zatenVerdi) return BadRequest("Zaten puan verdiniz.");

            // KAYDET
            var yeniPuan = new Puanlama
            {
                RezervasyonId = model.RezervasyonId,
                OyVerenId = model.OyVerenId,
                OyAlanId = model.OyAlanId,
                Puan = model.Puan
            };

            _context.Puanlamalar.Add(yeniPuan);
            await _context.SaveChangesAsync();

            // Ortalamayı güncelle
            await PuanOrtalamasiniGuncelle(model.OyAlanId);

            return Ok("Puan verildi.");
        }

        // Eski puanları getir
        [HttpGet("kontrol/rezervasyon/{rezId}/oyveren/{oyVerenId}")]
        public async Task<IActionResult> GetVerilenPuanlar(int rezId, int oyVerenId)
        {
            var puanlar = await _context.Puanlamalar
                .Where(p => p.RezervasyonId == rezId && p.OyVerenId == oyVerenId)
                .Select(p => new { OyAlanId = p.OyAlanId, Puan = p.Puan })
                .ToListAsync();
            return Ok(puanlar);
        }

        private async Task PuanOrtalamasiniGuncelle(int kullaniciId)
        {
            var kullanici = await _context.Kullanıcılar.FindAsync(kullaniciId);
            if (kullanici != null)
            {
                var puanlar = await _context.Puanlamalar.Where(p => p.OyAlanId == kullaniciId).ToListAsync();
                if (puanlar.Any())
                {
                    double ort = puanlar.Average(p => p.Puan);
                    kullanici.OrtalamaPuan = ort;
                    kullanici.OySayisi = puanlar.Count;
                    kullanici.yetenek_puani = (int)Math.Round(ort);
                }
                _context.Entry(kullanici).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
        }
    }
}