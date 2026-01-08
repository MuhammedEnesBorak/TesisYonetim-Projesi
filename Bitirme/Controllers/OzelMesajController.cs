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
    [Route("api/[controller]")]
    [ApiController]
    public class OzelMesajController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OzelMesajController(AppDbContext context)
        {
            _context = context;
        }

        // 1. MESAJ GÖNDER
        [HttpPost("gonder")]
        public async Task<IActionResult> Gonder([FromBody] OzelMesajGonderDto model)
        {
            if (string.IsNullOrWhiteSpace(model.Icerik)) return BadRequest("Mesaj boş olamaz.");

            var mesaj = new Mesaj
            {
                GonderenId = model.GonderenId,
                AliciId = model.AliciId,
                Icerik = model.Icerik,
                Tarih = DateTime.Now
            };

            _context.Mesajlar.Add(mesaj);
            await _context.SaveChangesAsync();
            return Ok(new { durum = "İletildi" });
        }

        // 2. GEÇMİŞİ GETİR
        [HttpGet("gecmis/{userId1}/{userId2}")]
        public async Task<IActionResult> GetSohbetGecmisi(int userId1, int userId2)
        {
            var mesajlar = await _context.Mesajlar
                .Include(m => m.Gonderen)
                .Where(m => (m.GonderenId == userId1 && m.AliciId == userId2) ||
                            (m.GonderenId == userId2 && m.AliciId == userId1))
                .OrderBy(m => m.Tarih)
                .Select(m => new OzelMesajListeDto
                {
                    Id = m.Id,
                    GonderenAd = m.Gonderen.ad_soyad,
                    Icerik = m.Icerik,
                    TarihSaat = m.Tarih.HasValue ? m.Tarih.Value.ToString("dd.MM HH:mm") : "",
                    BenimMesajimMi = (m.GonderenId == userId1)
                })
                .ToListAsync();

            return Ok(mesajlar);
        }

        // 3. MESAJ KUTUSU (SOL MENÜ) - GÜNCELLENDİ
        [HttpGet("kutusu/{userId}")]
        public async Task<IActionResult> GetMesajKutusu(int userId)
        {
            var gonderilenler = await _context.Mesajlar.Where(m => m.GonderenId == userId).Select(m => m.AliciId).ToListAsync();
            var alinanlar = await _context.Mesajlar.Where(m => m.AliciId == userId).Select(m => m.GonderenId).ToListAsync();

            var konusulanIdler = gonderilenler.Concat(alinanlar).Distinct().ToList();

            var kisiler = await _context.Kullanıcılar
                .Where(k => konusulanIdler.Contains(k.kullanıcı_id))
                .Select(k => new SohbetKisiDto
                {
                    KullaniciId = k.kullanıcı_id,
                    AdSoyad = k.ad_soyad,
                    Rol = k.rol,
                    // RESMİ BURADA EŞLEŞTİRİYORUZ:
                    ProfilResmi = k.profil_resmi
                })
                .ToListAsync();

            return Ok(kisiler);
        }

        // 4. KULLANICI ARA (Admin HARİÇ Herkesi Getirir)
        [HttpGet("ara")]
        public async Task<IActionResult> KullaniciAra(string term)
        {
            if (string.IsNullOrEmpty(term)) return Ok(new List<object>());

            var kullanicilar = await _context.Kullanıcılar
                // İsim veya E-posta içinde arama yapar VE Rolü Admin olmayanları getirir
                .Where(x => (x.ad_soyad.Contains(term) || x.email.Contains(term)) && x.rol != "Admin")
                .Select(x => new
                {
                    KullaniciId = x.kullanıcı_id,
                    AdSoyad = x.ad_soyad,
                    Rol = x.rol,
                    ProfilResmi = x.profil_resmi
                })
                .Take(10)
                .ToListAsync();

            return Ok(kullanicilar);
        }
    }
}