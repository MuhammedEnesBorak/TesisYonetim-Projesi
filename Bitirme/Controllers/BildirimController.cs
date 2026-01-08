using HaliSahaApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace HaliSahaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BildirimController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BildirimController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("ozet/{userId}")]
        public async Task<IActionResult> GetBildirimOzet(int userId)
        {
            // 1. Bekleyen Davet Sayısı
            var davetSayisi = await _context.Davetler
                .CountAsync(d => d.AliciId == userId && d.Durum == "beklemede");

            // 2. Okunmamış Mesaj Sayısı (Basit mantık: Henüz detaylı 'okundu' tablomuz yoksa şimdilik 0 dönebiliriz 
            // veya son gelen mesajları sayabiliriz. Şimdilik sadece Davet odaklı yapalım, sistemi yormayalım)

            // Eğer mesaj okundu bilgisini tutmuyorsan şimdilik 0 dönelim, ileride geliştiririz.
            int mesajSayisi = 0;

            return Ok(new { DavetSayisi = davetSayisi, MesajSayisi = mesajSayisi });
        }
    }
}