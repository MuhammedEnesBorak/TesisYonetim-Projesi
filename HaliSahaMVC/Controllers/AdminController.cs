using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text.Json;
using HaliSahaMVC.Models;

namespace HaliSahaMVC.Controllers
{
    [Authorize(Roles = "admin")]
    public class AdminController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly JsonSerializerOptions _jsonOptions;

        public AdminController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        // 1. DASHBOARD
        public IActionResult Index()
        {
            return View();
        }

        // 2. KULLANICI YÖNETİMİ (LİSTELEME)
        [HttpGet]
        public async Task<IActionResult> Kullanicilar()
        {
            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            List<Kullanıcı> kullanicilar = new List<Kullanıcı>();

            try
            {
                var response = await client.GetAsync("api/Kullanıcılar");
                if (response.IsSuccessStatusCode)
                {
                    kullanicilar = await response.Content.ReadFromJsonAsync<List<Kullanıcı>>(_jsonOptions);
                }
                else
                {
                    TempData["HataMesaji"] = "Kullanıcılar yüklenirken hata oluştu.";
                }
            }
            catch { TempData["HataMesaji"] = "API bağlantı hatası."; }

            return View(kullanicilar);
        }

        // 3. ROL DEĞİŞTİRME
        [HttpPost]
        public async Task<IActionResult> RolDegistir(int kullaniciId, string yeniRol)
        {
            if (kullaniciId <= 0 || string.IsNullOrEmpty(yeniRol))
            {
                TempData["HataMesaji"] = "Geçersiz işlem.";
                return RedirectToAction("Kullanicilar");
            }

            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var requestBody = new { YeniRol = yeniRol };

            try
            {
                var response = await client.PutAsJsonAsync($"api/Kullanıcılar/{kullaniciId}/rol", requestBody);

                if (response.IsSuccessStatusCode)
                {
                    var mesaj = await response.Content.ReadAsStringAsync();
                    TempData["BasariMesaji"] = mesaj.Trim('"');
                }
                else
                {
                    var hata = await response.Content.ReadAsStringAsync();
                    TempData["HataMesaji"] = $"İşlem başarısız: {hata}";
                }
            }
            catch { TempData["HataMesaji"] = "API bağlantı hatası (Rol değiştirme)."; }

            return RedirectToAction("Kullanicilar");
        }

        // 4. *** YENİ: TÜM SAHALARI LİSTELEME ***
        [HttpGet]
        public async Task<IActionResult> Sahalar()
        {
            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            List<Saha> sahalar = new List<Saha>();

            try
            {
                // API'deki GetSahalar metodunu çağır (Filtresiz, hepsi gelir)
                var response = await client.GetAsync("api/Sahalar");
                if (response.IsSuccessStatusCode)
                {
                    sahalar = await response.Content.ReadFromJsonAsync<List<Saha>>(_jsonOptions);
                }
                else
                {
                    TempData["HataMesaji"] = "Sahalar yüklenirken hata oluştu.";
                }
            }
            catch { TempData["HataMesaji"] = "API bağlantı hatası (Sahalar)."; }

            return View(sahalar);
        }

        // 5. *** YENİ: SAHA SİLME (Sistemden Kaldırma) ***
        [HttpPost]
        public async Task<IActionResult> SahaSil(int id)
        {
            if (id <= 0) return BadRequest();

            var client = _httpClientFactory.CreateClient("HaliSahaApi");

            try
            {
                // API'deki DeleteSaha metodunu çağır
                var response = await client.DeleteAsync($"api/Sahalar/{id}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["BasariMesaji"] = "Saha başarıyla silindi.";
                }
                else
                {
                    TempData["HataMesaji"] = "Saha silinirken bir hata oluştu.";
                }
            }
            catch { TempData["HataMesaji"] = "API bağlantı hatası (Silme)."; }

            return RedirectToAction("Sahalar");
        }
    }
}