using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Net.Http;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Linq;

namespace HaliSahaMVC.Controllers
{
    [Authorize]
    public class MesajController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly JsonSerializerOptions _jsonOptions;

        public MesajController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        // 1. MESAJ SAYFASI (VIEW)
        public IActionResult Index(int? aliciId)
        {
            var userId = User.FindFirstValue("UserId");
            if (string.IsNullOrEmpty(userId)) return RedirectToAction("GirisYap", "Hesap");

            ViewBag.CurrentUserId = int.Parse(userId);

            if (aliciId.HasValue)
            {
                ViewBag.HedefAliciId = aliciId.Value;
            }

            return View();
        }

        // 2. SOL MENÜ: KONUŞULAN KİŞİLER
        [HttpGet]
        public async Task<JsonResult> GetKisiler()
        {
            var userId = User.FindFirstValue("UserId");
            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";

            var response = await client.GetAsync($"{apiBaseUrl}/api/OzelMesaj/kutusu/{userId}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return Json(JsonSerializer.Deserialize<List<object>>(json, _jsonOptions));
            }
            return Json(new List<object>());
        }

        // 3. SAĞ TARAF: SOHBET GEÇMİŞİ
        [HttpGet]
        public async Task<JsonResult> GetSohbet(int digerUserId)
        {
            var userId = User.FindFirstValue("UserId");
            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";

            var response = await client.GetAsync($"{apiBaseUrl}/api/OzelMesaj/gecmis/{userId}/{digerUserId}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return Json(JsonSerializer.Deserialize<List<object>>(json, _jsonOptions));
            }
            return Json(new List<object>());
        }

        // 4. MESAJ GÖNDER
        [HttpPost]
        public async Task<JsonResult> Gonder(int aliciId, string mesaj)
        {
            var userId = int.Parse(User.FindFirstValue("UserId"));
            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";

            var model = new
            {
                GonderenId = userId,
                AliciId = aliciId,
                Icerik = mesaj
            };

            var response = await client.PostAsJsonAsync($"{apiBaseUrl}/api/OzelMesaj/gonder", model);
            return Json(new { basarili = response.IsSuccessStatusCode });
        }

        // 5. KULLANICI ARAMA (DÜZELTİLDİ: YENİ API'YE BAĞLANDI)
        [HttpGet]
        public async Task<JsonResult> KullaniciAra(string term)
        {
            if (string.IsNullOrWhiteSpace(term)) return Json(new List<object>());

            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";

            // ESKİ HATALI KOD: api/Kullanıcılar/musteriler (Sadece Oyuncuları getiriyordu)
            // YENİ DOĞRU KOD: api/OzelMesaj/ara (Herkesi getiriyor)
            var response = await client.GetAsync($"{apiBaseUrl}/api/OzelMesaj/ara?term={term}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var bulunanlar = JsonSerializer.Deserialize<List<object>>(json, _jsonOptions);
                return Json(bulunanlar);
            }

            return Json(new List<object>());
        }
    }
}