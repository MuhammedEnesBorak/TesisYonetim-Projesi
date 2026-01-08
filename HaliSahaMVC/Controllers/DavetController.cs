using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using HaliSahaMVC.Models;
using System.Linq;
using Microsoft.Extensions.Configuration;

namespace HaliSahaMVC.Controllers
{
    [Authorize]
    public class DavetController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly JsonSerializerOptions _jsonOptions;

        public DavetController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        // 1. GELEN KUTUSU (INDEX)
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue("UserId");
            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";

            var response = await client.GetAsync($"{apiBaseUrl}/api/Davet/gelen/{userId}");
            var davetler = new List<DavetListesiViewModel>();

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                davetler = JsonSerializer.Deserialize<List<DavetListesiViewModel>>(json, _jsonOptions);
            }

            return View(davetler);
        }

        // 2. CEVAP VER
        [HttpPost]
        public async Task<IActionResult> Cevapla(int davetId, string cevap)
        {
            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";

            var model = new { DavetId = davetId, Cevap = cevap };
            var response = await client.PostAsJsonAsync($"{apiBaseUrl}/api/Davet/cevapla", model);

            if (response.IsSuccessStatusCode)
            {
                TempData["BasariMesaji"] = $"Davet {cevap.ToLower()} edildi.";
            }
            else
            {
                TempData["HataMesaji"] = "İşlem sırasında hata oluştu.";
            }

            return RedirectToAction("Index");
        }

        // *** YENİ: AJAX İLE BİLDİRİM SAYISINI GETİR ***
        [HttpGet]
        public async Task<JsonResult> GetBekleyenSayisi()
        {
            var userIdStr = User.FindFirstValue("UserId");
            if (string.IsNullOrEmpty(userIdStr)) return Json(0);

            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";

            var response = await client.GetAsync($"{apiBaseUrl}/api/Davet/sayi/{userIdStr}");
            if (response.IsSuccessStatusCode)
            {
                var sayi = await response.Content.ReadAsStringAsync();
                return Json(int.Parse(sayi));
            }
            return Json(0);
        }
    }
}