using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HaliSahaApi.Data;
using HaliSahaApi.Models; // Model: Kullanıcılar

namespace HaliSahaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KullanıcılarController : ControllerBase
    {
        private readonly AppDbContext _context;

        public KullanıcılarController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Kullanıcılar
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Kullanıcılar>>> GetKullanıcılar()
        {
            return await _context.Kullanıcılar.ToListAsync();
        }

        // GET: api/Kullanıcılar/musteriler
        [HttpGet("musteriler")]
        public async Task<ActionResult<IEnumerable<Kullanıcılar>>> GetMusteriler()
        {
            return await _context.Kullanıcılar.Where(k => k.rol == "musteri" || k.rol == "müşteri").ToListAsync();
        }

        // GET: api/Kullanıcılar/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Kullanıcılar>> GetKullanıcı(int id)
        {
            var kullanıcı = await _context.Kullanıcılar.FindAsync(id);

            if (kullanıcı == null) return NotFound();

            return kullanıcı;
        }

        // PUT: api/Kullanıcılar/5 (PROFİL GÜNCELLEME)
        [HttpPut("{id}")]
        public async Task<IActionResult> PutKullanıcı(int id, [FromBody] Kullanıcılar kullanıcı)
        {
            var existingUser = await _context.Kullanıcılar.FindAsync(id);
            if (existingUser == null) return NotFound("Kullanıcı bulunamadı.");

            existingUser.ad_soyad = kullanıcı.ad_soyad;
            existingUser.telefon = kullanıcı.telefon;
            existingUser.mevki = kullanıcı.mevki;

            if (!string.IsNullOrEmpty(kullanıcı.yan_mevki)) existingUser.yan_mevki = kullanıcı.yan_mevki;
            if (!string.IsNullOrEmpty(kullanıcı.sifre)) existingUser.sifre = kullanıcı.sifre;
            if (!string.IsNullOrEmpty(kullanıcı.profil_resmi)) existingUser.profil_resmi = kullanıcı.profil_resmi;

            // İstatistikler null gelirse bozma, dolu gelirse güncelle
            if (kullanıcı.OrtalamaPuan.HasValue) existingUser.OrtalamaPuan = kullanıcı.OrtalamaPuan;
            if (kullanıcı.OySayisi.HasValue) existingUser.OySayisi = kullanıcı.OySayisi;
            if (kullanıcı.yetenek_puani.HasValue) existingUser.yetenek_puani = kullanıcı.yetenek_puani;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Kullanıcılar.Any(e => e.kullanıcı_id == id)) return NotFound();
                else throw;
            }

            return Ok(existingUser);
        }

        // POST: api/Kullanıcılar (MANUEL EKLEME)
        [HttpPost]
        public async Task<ActionResult<Kullanıcılar>> PostKullanıcı(Kullanıcılar kullanıcı)
        {
            _context.Kullanıcılar.Add(kullanıcı);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetKullanıcı", new { id = kullanıcı.kullanıcı_id }, kullanıcı);
        }

        // *** EKSİK OLAN LOGIN METODU ***
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var user = await _context.Kullanıcılar
                .FirstOrDefaultAsync(u => u.email == loginDto.Email && u.sifre == loginDto.Sifre);

            if (user == null)
            {
                return BadRequest("Email veya şifre hatalı.");
            }

            return Ok(user);
        }

        // *** EKSİK OLAN REGISTER METODU ***
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            if (await _context.Kullanıcılar.AnyAsync(u => u.email == registerDto.Email))
            {
                return BadRequest("Bu e-posta adresi zaten kullanılıyor.");
            }

            var yeniKullanici = new Kullanıcılar
            {
                ad_soyad = registerDto.AdSoyad,
                email = registerDto.Email,
                sifre = registerDto.Sifre,
                telefon = registerDto.Telefon,
                rol = "musteri", // Varsayılan rol
                yetenek_puani = 50, // Başlangıç puanı
                OrtalamaPuan = 0,
                OySayisi = 0
            };

            _context.Kullanıcılar.Add(yeniKullanici);
            await _context.SaveChangesAsync();

            return Ok(yeniKullanici);
        }

        // MAÇ SAYISI
        [HttpGet("mac-sayisi/{id}")]
        public IActionResult GetMacSayisi(int id)
        {
            var macSayisi = _context.MacOyunculari.Count(x => x.KullaniciId == id);
            return Ok(macSayisi);
        }
    }

    // --- DTO SINIFLARI (Dosyanın sonuna ekleyin) ---
    public class LoginDto
    {
        public string Email { get; set; }
        public string Sifre { get; set; }
    }

    public class RegisterDto
    {
        public string AdSoyad { get; set; }
        public string Email { get; set; }
        public string Sifre { get; set; }
        public string Telefon { get; set; }
    }
}