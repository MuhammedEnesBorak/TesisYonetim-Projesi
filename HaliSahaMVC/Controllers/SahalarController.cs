using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using HaliSahaMVC.Models;
using System;
using System.Text;
using System.Linq;
using Microsoft.Extensions.Configuration; // IConfiguration için

namespace HaliSahaMVC.Controllers
{
    public class SahalarController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        // API adresini okumak için eklendi
        private readonly IConfiguration _configuration;

        public SahalarController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<IActionResult> Index(string? konum, string? siralama, string? arama)
        {
            // appsettings.json'dan API adresini al
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl");

            // Eğer config'de yoksa varsayılan bir değer kullan (Güvenlik ağı)
            if (string.IsNullOrEmpty(apiBaseUrl)) apiBaseUrl = "https://localhost:7271";

            var client = _httpClientFactory.CreateClient(); // İsimsiz client

            var urlBuilder = new StringBuilder($"{apiBaseUrl}/api/Sahalar");
            var queryParams = new List<string>();

            if (!string.IsNullOrEmpty(konum)) queryParams.Add($"konum={Uri.EscapeDataString(konum)}");
            if (!string.IsNullOrEmpty(siralama)) queryParams.Add($"siralama={Uri.EscapeDataString(siralama)}");
            if (!string.IsNullOrEmpty(arama)) queryParams.Add($"arama={Uri.EscapeDataString(arama)}");

            if (queryParams.Any()) urlBuilder.Append("?").Append(string.Join("&", queryParams));

            var requestUri = urlBuilder.ToString();

            try
            {
                var response = await client.GetAsync(requestUri);
                List<Saha> sahalar = new List<Saha>();

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    sahalar = JsonSerializer.Deserialize<List<Saha>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                ViewBag.Konumlar = GetTurkiyeSehirleri();
                ViewBag.SeciliKonum = konum;
                ViewBag.SeciliSiralama = siralama;
                ViewBag.SeciliArama = arama;

                return View(sahalar);
            }
            catch
            {
                // API kapalıysa veya hata varsa boş liste ve hata mesajı göster
                TempData["HataMesaji"] = "Sunucuya bağlanılamadı. Lütfen API projesinin çalıştığından emin olun.";
                return View(new List<Saha>());
            }
        }

        private List<string> GetTurkiyeSehirleri()
        {
            return new List<string> { "Adana", "Adıyaman", "Afyonkarahisar", "Ağrı", "Aksaray", "Amasya",
                "Ankara", "Antalya", "Ardahan", "Artvin", "Aydın", "Balıkesir", "Bartın", "Batman",
                "Bayburt", "Bilecik", "Bingöl", "Bitlis", "Bolu", "Burdur", "Bursa", "Çanakkale",
                "Çankırı", "Çorum", "Denizli", "Diyarbakır", "Düzce", "Edirne", "Elazığ", "Erzincan",
                "Erzurum", "Eskişehir", "Gaziantep", "Giresun", "Gümüşhane", "Hakkâri", "Hatay", "Iğdır",
                "Isparta", "İstanbul", "İzmir", "Kahramanmaraş", "Karabük", "Karaman", "Kars",
                "Kastamonu", "Kayseri", "Kilis", "Kırıkkale", "Kırklareli", "Kırşehir", "Kocaeli",
                "Konya", "Kütahya", "Malatya", "Manisa", "Mardin", "Mersin", "Muğla", "Muş", "Nevşehir",
                "Niğde", "Ordu", "Osmaniye", "Rize", "Sakarya", "Samsun", "Siirt", "Sinop", "Sivas",
                "Şanlıurfa", "Şırnak", "Tekirdağ", "Tokat", "Trabzon", "Tunceli", "Uşak", "Van",
                "Yalova", "Yozgat", "Zonguldak" };
        }
    }
}