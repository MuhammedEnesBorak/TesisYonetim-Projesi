using HaliSahaApi.Data;
using HaliSahaApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace HaliSahaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SohbetController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SohbetController(AppDbContext context)
        {
            _context = context;
        }

        // 1. MESAJ GÖNDER
        [HttpPost("gonder")]
        public async Task<IActionResult> MesajGonder([FromBody] MesajGonderDto model)
        {
            var yeniMesaj = new MacMesaji
            {
                RezervasyonId = model.RezervasyonId,
                GonderenId = model.GonderenId,
                Mesaj = model.Mesaj,
                Tarih = DateTime.Now
            };

            _context.MacMesajlari.Add(yeniMesaj);
            await _context.SaveChangesAsync();

            return Ok(new { mesaj = "Gönderildi" });
        }

        // 2. MESAJLARI GETİR
        [HttpGet("liste/{rezervasyonId}")]
        public async Task<IActionResult> GetSohbet(int rezervasyonId, int userId)
        {
            var mesajlar = await _context.MacMesajlari
                .Where(m => m.RezervasyonId == rezervasyonId)
                .Include(m => m.Gonderen)
                .OrderBy(m => m.Tarih)
                .Select(m => new MesajListeDto
                {
                    Id = m.Id,
                    GonderenAd = m.Gonderen.ad_soyad,
                    Mesaj = m.Mesaj,
                    TarihSaat = m.Tarih.ToString("HH:mm"),
                    BenimMesajimMi = (m.GonderenId == userId),

                    // ÖNEMLİ: Profil resmini buradan çekiyoruz
                    ProfilResmi = m.Gonderen.profil_resmi
                })
                .ToListAsync();

            return Ok(mesajlar);
        }
    }
}