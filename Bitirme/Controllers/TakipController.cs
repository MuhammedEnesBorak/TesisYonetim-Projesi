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
    public class TakipController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TakipController(AppDbContext context)
        {
            _context = context;
        }

        // 1. TAKİP ET
        [HttpPost("et")]
        public async Task<IActionResult> TakipEt([FromBody] TakipIslemDto model)
        {
            var mevcut = await _context.Takipler
                .FirstOrDefaultAsync(t => t.TakipEdenId == model.TakipEdenId && t.TakipEdilenId == model.TakipEdilenId);

            if (mevcut != null) return Ok(new { mesaj = "Zaten takip ediliyor." });

            var yeniTakip = new Takip
            {
                TakipEdenId = model.TakipEdenId,
                TakipEdilenId = model.TakipEdilenId,
                Tarih = DateTime.Now
            };

            _context.Takipler.Add(yeniTakip);
            await _context.SaveChangesAsync();

            return Ok(new { mesaj = "Takip edildi." });
        }

        // 2. TAKİBİ BIRAK
        [HttpPost("birak")]
        public async Task<IActionResult> TakibiBirak([FromBody] TakipIslemDto model)
        {
            var takip = await _context.Takipler
                .FirstOrDefaultAsync(t => t.TakipEdenId == model.TakipEdenId && t.TakipEdilenId == model.TakipEdilenId);

            if (takip == null) return NotFound("Takip bulunamadı.");

            _context.Takipler.Remove(takip);
            await _context.SaveChangesAsync();

            return Ok(new { mesaj = "Takip bırakıldı." });
        }

        // 3. DURUM KONTROL
        [HttpGet("durum/{edenId}/{edilenId}")]
        public async Task<IActionResult> TakipDurumu(int edenId, int edilenId)
        {
            var takipEdiyorMu = await _context.Takipler
                .AnyAsync(t => t.TakipEdenId == edenId && t.TakipEdilenId == edilenId);

            return Ok(new { takipEdiyor = takipEdiyorMu });
        }

        // 4. TAKİPÇİ LİSTESİ
        [HttpGet("takipciler/{userId}")]
        public async Task<IActionResult> GetTakipciler(int userId)
        {
            var takipciler = await _context.Takipler
                .Include(t => t.TakipEden)
                .Where(t => t.TakipEdilenId == userId)
                .Select(t => new TakipciListesiDto
                {
                    KullaniciId = t.TakipEden.kullanıcı_id,
                    AdSoyad = t.TakipEden.ad_soyad,
                    Mevki = t.TakipEden.mevki
                })
                .ToListAsync();

            return Ok(takipciler);
        }

        // 5. TAKİP ETTİKLERİM
        [HttpGet("takip-ettiklerim/{userId}")]
        public async Task<IActionResult> GetTakipEttiklerim(int userId)
        {
            var ettiklerim = await _context.Takipler
                .Include(t => t.TakipEdilen)
                .Where(t => t.TakipEdenId == userId)
                .Select(t => new TakipciListesiDto
                {
                    KullaniciId = t.TakipEdilen.kullanıcı_id,
                    AdSoyad = t.TakipEdilen.ad_soyad,
                    Mevki = t.TakipEdilen.mevki
                })
                .ToListAsync();

            return Ok(ettiklerim);
        }

        // 6. TAKİPÇİ SAYISI (YENİ EKLENEN)
        [HttpGet("sayi/{userId}")]
        public async Task<IActionResult> GetTakipciSayisi(int userId)
        {
            var sayi = await _context.Takipler.CountAsync(t => t.TakipEdilenId == userId);
            return Ok(sayi);
        }
    }
}