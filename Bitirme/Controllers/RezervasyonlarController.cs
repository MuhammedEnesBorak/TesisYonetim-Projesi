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
    public class UpdateDurumRequest
    {
        public string YeniDurum { get; set; }
    }

    [Route("api/[controller]")]
    [ApiController]
    public class RezervasyonlarController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RezervasyonlarController(AppDbContext context)
        {
            _context = context;
        }

        // 1. YENİ REZERVASYON (MÜŞTERİ)
        [HttpPost]
        public async Task<ActionResult<Rezervasyonlar>> PostRezervasyon(RezervasyonCreateModel model)
        {
            List<string> aktifDurumlar = new List<string> { "onaylandi", "beklemede" };

            // Çakışma Kontrolü
            bool cakismaVar = await _context.Rezervasyonlar.AnyAsync(r =>
                r.saha_id == model.saha_id &&
                r.tarih.Date == model.tarih.Date &&
                (
                    (model.baslangic_saat >= r.baslangic_saat && model.baslangic_saat < r.bitis_saat) ||
                    (model.bitis_saat > r.baslangic_saat && model.bitis_saat <= r.bitis_saat) ||
                    (model.baslangic_saat <= r.baslangic_saat && model.bitis_saat >= r.bitis_saat)
                ) &&
                aktifDurumlar.Contains(r.durum.ToLower())
            );

            if (cakismaVar)
            {
                return Conflict("Seçtiğiniz saat aralığı dolu. Lütfen başka bir zaman seçiniz.");
            }

            // Rezervasyonu Oluştur
            var yeniRezervasyon = new Rezervasyonlar
            {
                // DÜZELTME: Eğer model.kullanıcı_id null gelebiliyorsa, değerini al veya 0 ata.
                kullanıcı_id = model.kullanıcı_id ?? 0,
                saha_id = model.saha_id,
                tarih = model.tarih,
                baslangic_saat = model.baslangic_saat,
                bitis_saat = model.bitis_saat,
                durum = "beklemede",
                misafir_adı = model.misafir_adı,
                misafir_telefon = model.misafir_telefon
            };

            _context.Rezervasyonlar.Add(yeniRezervasyon);
            await _context.SaveChangesAsync(); // Önce kaydet ki ID oluşsun

            // *** YENİ: REZERVASYON SAHİBİNİ OTOMATİK OLARAK HAVUZA EKLE ***
            // Sadece kullanıcı ID varsa ekle (Misafir girişi değilse)
            if (model.kullanıcı_id != null && model.kullanıcı_id > 0)
            {
                var kurucuOyuncu = new MacOyuncusu
                {
                    RezervasyonId = yeniRezervasyon.rez_id,

                    // *** HATA DÜZELTME: (int) cast işlemi eklendi ***
                    KullaniciId = (int)model.kullanıcı_id,

                    Takim = "H" // Havuz
                };
                _context.MacOyunculari.Add(kurucuOyuncu);
                await _context.SaveChangesAsync();
            }
            // *************************************************************

            return CreatedAtAction(nameof(GetRezervasyon), new { id = yeniRezervasyon.rez_id }, yeniRezervasyon);
        }

        // 2. MANUEL REZERVASYON (SAHA SAHİBİ)
        [HttpPost("manuel")]
        public async Task<ActionResult<Rezervasyonlar>> PostManuelRezervasyon(RezervasyonCreateModel model)
        {
            List<string> aktifDurumlar = new List<string> { "onaylandi", "beklemede" };

            bool cakismaVar = await _context.Rezervasyonlar.AnyAsync(r =>
                r.saha_id == model.saha_id &&
                r.tarih.Date == model.tarih.Date &&
                (
                    (model.baslangic_saat >= r.baslangic_saat && model.baslangic_saat < r.bitis_saat) ||
                    (model.bitis_saat > r.baslangic_saat && model.bitis_saat <= r.bitis_saat) ||
                    (model.baslangic_saat <= r.baslangic_saat && model.bitis_saat >= r.bitis_saat)
                ) &&
                aktifDurumlar.Contains(r.durum.ToLower())
            );

            if (cakismaVar)
            {
                return Conflict("Seçtiğiniz saat aralığı dolu. Lütfen başka bir zaman seçiniz.");
            }

            var yeniRezervasyon = new Rezervasyonlar
            {
                kullanıcı_id = model.kullanıcı_id ?? 0, // Null kontrolü
                saha_id = model.saha_id,
                tarih = model.tarih,
                baslangic_saat = model.baslangic_saat,
                bitis_saat = model.bitis_saat,
                durum = "onaylandi",
                misafir_adı = model.misafir_adı,
                misafir_telefon = model.misafir_telefon
            };

            _context.Rezervasyonlar.Add(yeniRezervasyon);
            await _context.SaveChangesAsync();

            // *** YENİ: EĞER SİSTEME KAYITLI BİRİYSE ONU DA EKLE ***
            if (model.kullanıcı_id != null && model.kullanıcı_id > 0)
            {
                var kurucuOyuncu = new MacOyuncusu
                {
                    RezervasyonId = yeniRezervasyon.rez_id,

                    // *** HATA DÜZELTME: (int) cast işlemi eklendi ***
                    KullaniciId = (int)model.kullanıcı_id,

                    Takim = "H"
                };
                _context.MacOyunculari.Add(kurucuOyuncu);
                await _context.SaveChangesAsync();
            }

            return Ok(yeniRezervasyon);
        }

        // 3. TEK REZERVASYON DETAYI
        [HttpGet("{id}")]
        public async Task<ActionResult<Rezervasyonlar>> GetRezervasyon(int id)
        {
            var rezervasyon = await _context.Rezervasyonlar
                .Include(r => r.Saha)
                .Include(r => r.Kullanıcı)
                .FirstOrDefaultAsync(r => r.rez_id == id);

            if (rezervasyon == null) return NotFound();

            return Ok(rezervasyon);
        }

        // 4. KULLANICININ REZERVASYONLARI
        [HttpGet("kullanici/{kullaniciId}")]
        public async Task<IActionResult> GetKullaniciRezervasyonlari(int kullaniciId)
        {
            // A. Kendi oluşturdukları
            var kendiRezervasyonlari = await _context.Rezervasyonlar
                .Where(r => r.kullanıcı_id == kullaniciId)
                .Include(r => r.Saha)
                .ToListAsync();

            // B. Kadrosunda oldukları (Davet edildikleri)
            var kadrosundaOlduguRezervasyonlar = await _context.MacOyunculari
                .Where(m => m.KullaniciId == kullaniciId)
                .Include(m => m.Rezervasyon)
                .ThenInclude(r => r.Saha)
                .Select(m => m.Rezervasyon)
                .ToListAsync();

            // C. Birleştir
            var tumRezervasyonlar = kendiRezervasyonlari
                .Concat(kadrosundaOlduguRezervasyonlar)
                .GroupBy(r => r.rez_id)
                .Select(g => g.First())
                .OrderByDescending(r => r.tarih)
                .ToList();

            return Ok(tumRezervasyonlar);
        }

        // 5. TARİHE GÖRE DOLU SAATLER
        [HttpGet("saha/{sahaId}/tarih/{tarih}")]
        public async Task<IActionResult> GetSahaRezervasyonlariTariheGore(int sahaId, DateTime tarih)
        {
            List<string> aktifDurumlar = new List<string> { "onaylandi", "beklemede" };
            var rezervasyonlar = await _context.Rezervasyonlar
               .Where(r => r.saha_id == sahaId &&
                           r.tarih.Date == tarih.Date &&
                           aktifDurumlar.Contains(r.durum.ToLower()))
               .ToListAsync();
            return Ok(rezervasyonlar);
        }

        // 6. DASHBOARD (BUGÜN)
        [HttpGet("sahasahibi/{sahaSahibiId}/bugun")]
        public async Task<IActionResult> GetSahaSahibiBugunkuRezervasyonlar(int sahaSahibiId)
        {
            var bugun = DateTime.Today;
            var rezervasyonlar = await _context.Rezervasyonlar
                .Include(r => r.Saha)
                .Include(r => r.Kullanıcı)
                .Where(r => r.tarih.Date == bugun && r.Saha != null && r.Saha.kullanıcı_id == sahaSahibiId)
                .OrderBy(r => r.baslangic_saat)
                .ToListAsync();

            return Ok(rezervasyonlar);
        }

        // 7. DASHBOARD (İSTATİSTİKLER)
        [HttpGet("sahasahibi/{sahaSahibiId}/bugun/istatistikler")]
        public async Task<IActionResult> GetSahaSahibiBugunkuIstatistikler(int sahaSahibiId)
        {
            var bugun = DateTime.Today;
            var bugunkuRezervasyonlar = await _context.Rezervasyonlar
                .Include(r => r.Saha)
                .Where(r => r.tarih.Date == bugun && r.Saha != null && r.Saha.kullanıcı_id == sahaSahibiId)
                .ToListAsync();

            decimal bugunkuToplamKazanc = bugunkuRezervasyonlar
                .Where(r => r.durum.ToLower() == "onaylandi")
                .Sum(r => r.Saha.fiyat);

            var istatistikler = new
            {
                BugunkuToplamKazanc = bugunkuToplamKazanc,
                OnaylananRezervasyonSayisi = bugunkuRezervasyonlar.Count(r => r.durum.ToLower() == "onaylandi"),
                BekleyenRezervasyonSayisi = bugunkuRezervasyonlar.Count(r => r.durum.ToLower() == "beklemede"),
                IptalEdilenRezervasyonSayisi = bugunkuRezervasyonlar.Count(r => r.durum.ToLower() == "iptal"),
                ReddedilenRezervasyonSayisi = bugunkuRezervasyonlar.Count(r => r.durum.ToLower() == "reddedildi")
            };

            return Ok(istatistikler);
        }

        // 8. SAHA SAHİBİ TÜM REZERVASYONLAR
        [HttpGet("sahasahibi/{sahaSahibiId}/tum")]
        public async Task<IActionResult> GetSahaSahibiTumRezervasyonlar(int sahaSahibiId, [FromQuery] string? durum, [FromQuery] int? sahaId, [FromQuery] DateTime? tarih)
        {
            var query = _context.Rezervasyonlar
                .Include(r => r.Saha)
                .Include(r => r.Kullanıcı)
                .Where(r => r.Saha != null && r.Saha.kullanıcı_id == sahaSahibiId);

            if (!string.IsNullOrEmpty(durum) && durum.ToLower() != "tümü") query = query.Where(r => r.durum.ToLower() == durum.ToLower());
            if (sahaId.HasValue && sahaId > 0) query = query.Where(r => r.saha_id == sahaId);
            if (tarih.HasValue) query = query.Where(r => r.tarih.Date == tarih.Value.Date);

            var rezervasyonlar = await query.OrderByDescending(r => r.tarih).ThenByDescending(r => r.baslangic_saat).ToListAsync();
            return Ok(rezervasyonlar);
        }

        // 9. DURUM GÜNCELLEME
        [HttpPost("{id}/durum")]
        public async Task<IActionResult> UpdateRezervasyonDurum(int id, [FromBody] UpdateDurumRequest request)
        {
            var rezervasyon = await _context.Rezervasyonlar.FindAsync(id);
            if (rezervasyon == null) return NotFound("Rezervasyon bulunamadı.");

            rezervasyon.durum = request.YeniDurum;
            _context.Entry(rezervasyon).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok("Durum güncellendi.");
        }

        // 10. REZERVASYON SİLME
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRezervasyon(int id)
        {
            var rezervasyon = await _context.Rezervasyonlar.FindAsync(id);
            if (rezervasyon == null) return NotFound("Silinecek rezervasyon bulunamadı.");

            _context.Rezervasyonlar.Remove(rezervasyon);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}