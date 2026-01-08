using HaliSahaApi.Data;
using HaliSahaApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace HaliSahaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SahalarController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SahalarController(AppDbContext context)
        {
            _context = context;
        }

        // TÜM SAHALARI LİSTELE (Admin ve Müşteri İçin)
        [HttpGet]
        public async Task<IActionResult> GetSahalar(string? konum, string? siralama, string? arama)
        {
            // *** DÜZELTME: .Include(s => s.Kullanıcı) EKLENDİ ***
            // Bu sayede Admin panelinde "Sahibi: Ahmet Yılmaz" şeklinde görebileceğiz.
            var query = _context.Sahalar.Include(s => s.Kullanıcı).AsQueryable();

            if (!string.IsNullOrEmpty(konum)) { query = query.Where(s => s.konum == konum); }
            if (!string.IsNullOrEmpty(arama)) { query = query.Where(s => s.saha_adi.ToLower().Contains(arama.ToLower())); }

            switch (siralama)
            {
                case "fiyat_asc": query = query.OrderBy(s => s.fiyat).ThenBy(s => s.saha_id); break;
                case "fiyat_desc": query = query.OrderByDescending(s => s.fiyat).ThenBy(s => s.saha_id); break;
                default: query = query.OrderBy(s => s.saha_id); break;
            }

            var sahalar = await query.ToListAsync();
            return Ok(sahalar);
        }

        // TEK SAHA GETİR
        [HttpGet("{id}")]
        public async Task<ActionResult<Sahalar>> GetSaha(int id)
        {
            var saha = await _context.Sahalar.FirstOrDefaultAsync(s => s.saha_id == id);
            if (saha == null) { return NotFound(); }
            return saha;
        }

        // SAHA SAHİBİNİN KENDİ SAHALARINI LİSTELE
        [HttpGet("sahasahibi/{sahaSahibiId}")]
        public async Task<IActionResult> GetSahalarBySahip(int sahaSahibiId)
        {
            var sahalar = await _context.Sahalar
                .Where(s => s.kullanıcı_id == sahaSahibiId)
                .OrderBy(s => s.saha_adi)
                .ToListAsync();
            return Ok(sahalar);
        }

        // YENİ SAHA EKLE
        [HttpPost]
        public async Task<ActionResult<Sahalar>> PostSaha(Sahalar saha)
        {
            if (!ModelState.IsValid) { return BadRequest(ModelState); }
            _context.Sahalar.Add(saha);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetSaha), new { id = saha.saha_id }, saha);
        }

        // SAHA GÜNCELLE
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSaha(int id, SahaUpdateDto dto)
        {
            if (!ModelState.IsValid) { return BadRequest(ModelState); }
            var existingSaha = await _context.Sahalar.FindAsync(id);
            if (existingSaha == null) { return NotFound("Güncellenecek saha bulunamadı."); }

            existingSaha.saha_adi = dto.saha_adi; existingSaha.konum = dto.konum; existingSaha.adres = dto.adres;
            existingSaha.fiyat = dto.fiyat; existingSaha.kapasite = dto.kapasite; existingSaha.aciklama = dto.aciklama;

            _context.Entry(existingSaha).State = EntityState.Modified;
            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateException ex) { return BadRequest($"Veritabanı hatası: {ex.InnerException?.Message ?? ex.Message}"); }
            return NoContent();
        }

        // *** GÜNCELLENEN METOT: SAHA SİLME (OTOMATİK ROL DÜŞÜRME EKLENDİ) ***
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSaha(int id)
        {
            // 1. Sahayı bul
            var saha = await _context.Sahalar.FindAsync(id);
            if (saha == null)
            {
                return NotFound("Silinecek saha bulunamadı.");
            }

            // Sahibin ID'sini sakla (Silmeden önce almalıyız)
            int sahaSahibiId = saha.kullanıcı_id;

            // 2. Önce ilişkili rezervasyonları sil
            var rezervasyonlar = _context.Rezervasyonlar.Where(r => r.saha_id == id);
            _context.Rezervasyonlar.RemoveRange(rezervasyonlar);

            // 3. Sahayı sil
            _context.Sahalar.Remove(saha);
            await _context.SaveChangesAsync(); // Silme işlemini onayla

            // 4. *** YENİ: OTOMATİK ROL KONTROLÜ ***
            // Kullanıcının veritabanında kalan başka sahası var mı?
            bool baskaSahasiVarMi = await _context.Sahalar.AnyAsync(s => s.kullanıcı_id == sahaSahibiId);

            // Eğer hiç sahası kalmadıysa...
            if (!baskaSahasiVarMi)
            {
                // Kullanıcıyı bul
                var kullanici = await _context.Kullanıcılar.FindAsync(sahaSahibiId);

                // Eğer kullanıcı varsa ve şu an "saha sahibi" ise rolünü düşür
                if (kullanici != null && kullanici.rol == "saha sahibi")
                {
                    kullanici.rol = "musteri";
                    _context.Entry(kullanici).State = EntityState.Modified;
                    await _context.SaveChangesAsync(); // Rol değişikliğini kaydet
                }
            }

            return NoContent();
        }

        private bool SahaExists(int id)
        {
            return _context.Sahalar.Any(e => e.saha_id == id);
        }
    }
}