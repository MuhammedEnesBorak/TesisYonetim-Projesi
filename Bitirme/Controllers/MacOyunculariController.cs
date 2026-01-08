using HaliSahaApi.Data;
using HaliSahaApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace HaliSahaApi.Controllers
{
    // DTO Modelleri
    public class OyuncuEkleDto
    {
        public int RezervasyonId { get; set; }
        public string OyuncuEmail { get; set; }
        public string Takim { get; set; } = "H"; // Varsayılan Havuz
    }

    public class KadroListesiDto
    {
        public int KullaniciId { get; set; }
        public string AdSoyad { get; set; }
        public string Mevki { get; set; }
        public string Email { get; set; }
        public string Takim { get; set; }
        public int? YetenekPuani { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class MacOyunculariController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MacOyunculariController(AppDbContext context)
        {
            _context = context;
        }

        // 1. OYUNCU EKLE (Manuel Ekleme Durumu İçin)
        [HttpPost("ekle")]
        public async Task<IActionResult> OyuncuEkle([FromBody] OyuncuEkleDto model)
        {
            var rezervasyon = await _context.Rezervasyonlar.FindAsync(model.RezervasyonId);
            if (rezervasyon == null) return NotFound("Maç bulunamadı.");

            var kullanici = await _context.Kullanıcılar.FirstOrDefaultAsync(k => k.email == model.OyuncuEmail);
            if (kullanici == null) return NotFound("Kullanıcı bulunamadı.");

            bool zatenEkli = await _context.MacOyunculari.AnyAsync(m => m.RezervasyonId == model.RezervasyonId && m.KullaniciId == kullanici.kullanıcı_id);
            if (zatenEkli) return BadRequest("Bu oyuncu zaten kadroda.");

            var yeniOyuncu = new MacOyuncusu
            {
                RezervasyonId = model.RezervasyonId,
                KullaniciId = kullanici.kullanıcı_id,
                Takim = model.Takim
            };

            _context.MacOyunculari.Add(yeniOyuncu);
            await _context.SaveChangesAsync();

            return Ok(new { mesaj = "Oyuncu eklendi." });
        }

        // 2. KADRO LİSTESİ GETİR
        [HttpGet("liste/{rezervasyonId}")]
        public async Task<IActionResult> GetMacKadrosu(int rezervasyonId)
        {
            var kadro = await _context.MacOyunculari
                .Where(m => m.RezervasyonId == rezervasyonId)
                .Include(m => m.Kullanici)
                .Select(m => new KadroListesiDto
                {
                    KullaniciId = m.Kullanici.kullanıcı_id,
                    AdSoyad = m.Kullanici.ad_soyad,
                    Email = m.Kullanici.email,
                    Mevki = m.Kullanici.mevki,
                    YetenekPuani = m.Kullanici.yetenek_puani,
                    Takim = m.Takim
                })
                .ToListAsync();

            return Ok(kadro);
        }

        // 3. OYUNCU ÇIKAR
        [HttpDelete("cikar")]
        public async Task<IActionResult> OyuncuCikar(int rezervasyonId, int kullaniciId)
        {
            var kayit = await _context.MacOyunculari
                .FirstOrDefaultAsync(m => m.RezervasyonId == rezervasyonId && m.KullaniciId == kullaniciId);

            if (kayit == null) return NotFound("Oyuncu bulunamadı.");

            _context.MacOyunculari.Remove(kayit);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // *** 4. YENİ: OTOMATİK TAKIM DENGELEME (ALGORİTMA) ***
        [HttpPost("dengele/{rezervasyonId}")]
        public async Task<IActionResult> TakimlariDengele(int rezervasyonId)
        {
            // A. Tüm oyuncuları çek
            var oyuncular = await _context.MacOyunculari
                .Include(m => m.Kullanici)
                .Where(m => m.RezervasyonId == rezervasyonId)
                .ToListAsync();

            if (oyuncular.Count < 2) return BadRequest("Takım kurmak için en az 2 oyuncu gerekli.");

            // Listeleri sıfırla (Herkesi önce havuzdaymış gibi düşünelim)
            var aTakimi = new List<MacOyuncusu>();
            var bTakimi = new List<MacOyuncusu>();

            // B. KALECİLERİ AYIR (Ana Mevkisi veya Yan Mevkisi Kaleci Olanlar)
            var kaleciler = oyuncular
                .Where(o => o.Kullanici.mevki == "Kaleci" || o.Kullanici.yan_mevki == "Kaleci")
                .OrderByDescending(o => o.Kullanici.yetenek_puani ?? 0)
                .ToList();

            // Kalecileri ana listeden çıkar
            var sahaOyunculari = oyuncular.Except(kaleciler).ToList();

            // Kalecileri sırayla dağıt (Bir sana bir bana)
            for (int i = 0; i < kaleciler.Count; i++)
            {
                if (i % 2 == 0) aTakimi.Add(kaleciler[i]);
                else bTakimi.Add(kaleciler[i]);
            }

            // C. KALANLARI PUANA GÖRE DAĞIT (Greedy Balance - Dengeleme)
            var siraliOyuncular = sahaOyunculari
                .OrderByDescending(o => o.Kullanici.yetenek_puani ?? 0)
                .ToList();

            // Mevcut puan durumlarını hesapla
            int aPuani = aTakimi.Sum(o => o.Kullanici.yetenek_puani ?? 0);
            int bPuani = bTakimi.Sum(o => o.Kullanici.yetenek_puani ?? 0);

            foreach (var oyuncu in siraliOyuncular)
            {
                // Hangi takımın puanı daha düşükse oyuncuyu oraya ver
                if (aPuani <= bPuani)
                {
                    aTakimi.Add(oyuncu);
                    aPuani += (oyuncu.Kullanici.yetenek_puani ?? 0);
                }
                else
                {
                    bTakimi.Add(oyuncu);
                    bPuani += (oyuncu.Kullanici.yetenek_puani ?? 0);
                }
            }

            // D. VERİTABANINI GÜNCELLE
            foreach (var o in aTakimi)
            {
                o.Takim = "A";
                _context.Entry(o).State = EntityState.Modified;
            }
            foreach (var o in bTakimi)
            {
                o.Takim = "B";
                _context.Entry(o).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
            return Ok(new { mesaj = "Takımlar yetenek puanlarına göre otomatik dengelendi." });
        }
    }
}