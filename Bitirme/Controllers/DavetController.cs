using HaliSahaApi.Data;
using HaliSahaApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace HaliSahaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DavetController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DavetController(AppDbContext context)
        {
            _context = context;
        }

        // 1. DAVET GÖNDER
        [HttpPost("gonder")]
        public async Task<IActionResult> DavetGonder([FromBody] DavetGonderDto model)
        {
            var alici = await _context.Kullanıcılar.FirstOrDefaultAsync(u => u.email == model.AliciEmail);
            if (alici == null) return NotFound("Kullanıcı bulunamadı.");

            if (alici.kullanıcı_id == model.GonderenId) return BadRequest("Kendinize davet gönderemezsiniz.");

            // Zaten kadroda mı?
            bool zatenKadroda = await _context.MacOyunculari.AnyAsync(m => m.RezervasyonId == model.RezervasyonId && m.KullaniciId == alici.kullanıcı_id);
            if (zatenKadroda) return BadRequest("Bu oyuncu zaten kadroda.");

            // Zaten davet edilmiş mi?
            bool davetVar = await _context.Davetler.AnyAsync(d =>
                d.RezervasyonId == model.RezervasyonId &&
                d.AliciId == alici.kullanıcı_id &&
                d.Durum == "Bekliyor");

            if (davetVar) return BadRequest("Bu kullanıcıya zaten bekleyen bir davetiniz var.");

            var yeniDavet = new Davet
            {
                RezervasyonId = model.RezervasyonId,
                GonderenId = model.GonderenId,
                AliciId = alici.kullanıcı_id,
                Durum = "Bekliyor",
                GonderimTarihi = DateTime.Now
            };

            _context.Davetler.Add(yeniDavet);
            await _context.SaveChangesAsync();

            return Ok("Davet gönderildi.");
        }

        // 2. GELEN DAVETLER (GÜNCELLENDİ: İptal edilen maçlar gizlendi)
        [HttpGet("gelen/{userId}")]
        public async Task<IActionResult> GetGelenDavetler(int userId)
        {
            var davetler = await _context.Davetler
                .Include(d => d.Gonderen)
                .Include(d => d.Rezervasyon).ThenInclude(r => r.Saha)
                .Where(d => d.AliciId == userId
                            && d.Durum == "Bekliyor"
                            && d.Rezervasyon.durum != "iptal") // *** FİLTRE BURADA ***
                .OrderByDescending(d => d.GonderimTarihi)
                .Select(d => new DavetListesiDto
                {
                    DavetId = d.Id,
                    GonderenAdSoyad = d.Gonderen.ad_soyad,
                    SahaAdi = d.Rezervasyon.Saha.saha_adi,
                    Tarih = d.Rezervasyon.tarih.ToString("dd.MM.yyyy"),
                    Saat = d.Rezervasyon.baslangic_saat.ToString(@"hh\:mm"),
                    Durum = d.Durum
                })
                .ToListAsync();

            return Ok(davetler);
        }

        // 3. BEKLEYEN DAVETLER (Maç Sahibi İçin)
        [HttpGet("bekleyen/{rezervasyonId}")]
        public async Task<IActionResult> GetBekleyenDavetler(int rezervasyonId)
        {
            var davetler = await _context.Davetler
                .Include(d => d.Alici)
                .Where(d => d.RezervasyonId == rezervasyonId && d.Durum == "Bekliyor")
                .Select(d => new
                {
                    DavetId = d.Id,
                    AliciAdSoyad = d.Alici.ad_soyad,
                    AliciEmail = d.Alici.email,
                    GonderimTarihi = d.GonderimTarihi.ToString("dd.MM.yyyy HH:mm")
                })
                .ToListAsync();

            return Ok(davetler);
        }

        // *** 4. YENİ: BEKLEYEN DAVET SAYISI (Bildirim Badge İçin) ***
        [HttpGet("sayi/{userId}")]
        public async Task<IActionResult> GetBekleyenSayisi(int userId)
        {
            var sayi = await _context.Davetler
                .Include(d => d.Rezervasyon)
                .CountAsync(d => d.AliciId == userId
                                 && d.Durum == "Bekliyor"
                                 && d.Rezervasyon.durum != "iptal");

            return Ok(sayi);
        }

        // 5. DAVET CEVAPLA
        [HttpPost("cevapla")]
        public async Task<IActionResult> DavetCevapla([FromBody] DavetCevapDto model)
        {
            var davet = await _context.Davetler.FindAsync(model.DavetId);
            if (davet == null) return NotFound("Davet bulunamadı.");

            if (davet.Durum != "Bekliyor") return BadRequest("Daha önce cevaplanmış.");

            davet.Durum = model.Cevap;

            if (model.Cevap == "Kabul")
            {
                var yeniOyuncu = new MacOyuncusu
                {
                    RezervasyonId = davet.RezervasyonId,
                    KullaniciId = davet.AliciId,
                    Takim = "H" // Havuza ekle
                };
                _context.MacOyunculari.Add(yeniOyuncu);
            }

            await _context.SaveChangesAsync();
            return Ok($"Davet {model.Cevap.ToLower()} edildi.");
        }
    }
}