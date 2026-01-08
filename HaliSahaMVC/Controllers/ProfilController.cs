using HaliSahaMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Http;
using System.IO;
using System;

namespace HaliSahaMVC.Controllers
{
    [Authorize]
    public class ProfilController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly JsonSerializerOptions _jsonOptions;

        public ProfilController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        // ========================================================
        // 1. PROFİLİM (INDEX) - KENDİ PROFİLİN
        // ========================================================
        public async Task<IActionResult> Index()
        {
            var user = await GetCurrentUserAsync();
            if (user == null) return RedirectToAction("Login", "Account");

            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";

            // A) Takipçi Sayısı (Beni takip edenler)
            var responseSayi = await client.GetAsync($"{apiBaseUrl}/api/Takip/sayi/{user.kullanıcı_id}");
            ViewBag.TakipciSayisi = responseSayi.IsSuccessStatusCode ? await responseSayi.Content.ReadAsStringAsync() : "0";

            // B) Maç Sayısı
            var responseMac = await client.GetAsync($"{apiBaseUrl}/api/Kullanıcılar/mac-sayisi/{user.kullanıcı_id}");
            ViewBag.MacSayisi = responseMac.IsSuccessStatusCode ? await responseMac.Content.ReadAsStringAsync() : "0";

            // C) Takip Edilen Sayısı (Benim takip ettiklerim)
            int takipEdilenSayisi = 0;
            try
            {
                // API'den listeyi çekip sayıyoruz (Kesin çözüm)
                var responseTakipEdilen = await client.GetAsync($"{apiBaseUrl}/api/Takip/takip-ettiklerim/{user.kullanıcı_id}");
                if (responseTakipEdilen.IsSuccessStatusCode)
                {
                    var json = await responseTakipEdilen.Content.ReadAsStringAsync();
                    var liste = JsonSerializer.Deserialize<List<object>>(json); // Sadece sayı lazım olduğu için object listesi yeterli
                    takipEdilenSayisi = liste?.Count ?? 0;
                }
            }
            catch
            {
                takipEdilenSayisi = 0;
            }
            ViewBag.TakipEdilenSayisi = takipEdilenSayisi;

            return View(user);
        }

        // ========================================================
        // 2. PROFİL DÜZENLEME (GET)
        // ========================================================
        [HttpGet]
        public async Task<IActionResult> Duzenle()
        {
            var user = await GetCurrentUserAsync();
            if (user != null) return View(user);
            return RedirectToAction("Index");
        }

        // ========================================================
        // 3. PROFİL DÜZENLEME (POST)
        // ========================================================
        [HttpPost]
        public async Task<IActionResult> Duzenle(Kullanıcı model, IFormFile? resimDosyasi)
        {
            var userId = User.FindFirstValue("UserId");
            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";

            // Resim Yükleme İşlemi
            if (resimDosyasi != null && resimDosyasi.Length > 0)
            {
                var uzanti = Path.GetExtension(resimDosyasi.FileName);
                var dosyaAdi = $"profil_{userId}_{Guid.NewGuid()}{uzanti}";
                var klasorYolu = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/profil");

                if (!Directory.Exists(klasorYolu)) Directory.CreateDirectory(klasorYolu);

                var tamYol = Path.Combine(klasorYolu, dosyaAdi);
                using (var stream = new FileStream(tamYol, FileMode.Create))
                {
                    await resimDosyasi.CopyToAsync(stream);
                }
                // Veritabanına kaydedilecek yol
                model.profil_resmi = "/img/profil/" + dosyaAdi;
            }

            model.kullanıcı_id = int.Parse(userId);
            var response = await client.PutAsJsonAsync($"{apiBaseUrl}/api/Kullanıcılar/{userId}", model);

            if (response.IsSuccessStatusCode)
            {
                TempData["BasariMesaji"] = "Profil güncellendi.";
                return RedirectToAction("Index");
            }

            TempData["HataMesaji"] = "Güncelleme başarısız.";
            return View(model);
        }

        // ========================================================
        // 4. BAŞKASININ PROFİLİ (DETAY)
        // ========================================================
        [HttpGet]
        public async Task<IActionResult> Detay(int id)
        {
            var currentUserId = int.Parse(User.FindFirstValue("UserId"));

            // Eğer kendi profilime tıkladıysam Index'e git
            if (id == currentUserId) return RedirectToAction("Index");

            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";

            // Hedef Kullanıcı Bilgilerini Çek
            Kullanıcı hedefKullanici = null;
            var responseUser = await client.GetAsync($"{apiBaseUrl}/api/Kullanıcılar/{id}");
            if (responseUser.IsSuccessStatusCode)
            {
                var json = await responseUser.Content.ReadAsStringAsync();
                hedefKullanici = JsonSerializer.Deserialize<Kullanıcı>(json, _jsonOptions);
            }

            if (hedefKullanici == null) return NotFound("Kullanıcı bulunamadı.");

            // Ben bu kişiyi takip ediyor muyum?
            bool takipEdiyorMuyum = false;
            var responseTakip = await client.GetAsync($"{apiBaseUrl}/api/Takip/durum/{currentUserId}/{id}");
            if (responseTakip.IsSuccessStatusCode)
            {
                var jsonTakip = await responseTakip.Content.ReadAsStringAsync();
                using (var doc = JsonDocument.Parse(jsonTakip))
                {
                    if (doc.RootElement.TryGetProperty("takipEdiyor", out var prop))
                        takipEdiyorMuyum = prop.GetBoolean();
                }
            }

            // --- Hedef Kullanıcının İstatistikleri ---

            // A) Takipçi Sayısı
            var responseSayi = await client.GetAsync($"{apiBaseUrl}/api/Takip/sayi/{id}");
            ViewBag.HedefTakipciSayisi = responseSayi.IsSuccessStatusCode ? await responseSayi.Content.ReadAsStringAsync() : "0";

            // B) Maç Sayısı
            var responseMac = await client.GetAsync($"{apiBaseUrl}/api/Kullanıcılar/mac-sayisi/{id}");
            ViewBag.HedefMacSayisi = responseMac.IsSuccessStatusCode ? await responseMac.Content.ReadAsStringAsync() : "0";

            // C) Takip Edilen Sayısı
            int hedefTakipEdilenSayisi = 0;
            try
            {
                var responseTakipEdilen = await client.GetAsync($"{apiBaseUrl}/api/Takip/takip-ettiklerim/{id}");
                if (responseTakipEdilen.IsSuccessStatusCode)
                {
                    var json = await responseTakipEdilen.Content.ReadAsStringAsync();
                    var liste = JsonSerializer.Deserialize<List<object>>(json);
                    hedefTakipEdilenSayisi = liste?.Count ?? 0;
                }
            }
            catch { hedefTakipEdilenSayisi = 0; }
            ViewBag.HedefTakipEdilenSayisi = hedefTakipEdilenSayisi;

            ViewBag.TakipEdiyor = takipEdiyorMuyum;
            ViewBag.CurrentUserId = currentUserId;

            return View(hedefKullanici);
        }

        // ========================================================
        // 5. LİSTE METOTLARI (MODAL İÇİN AJAX)
        // ========================================================

        // Takipçileri Getir
        [HttpGet]
        public async Task<IActionResult> TakipciListesiGetir(int userId)
        {
            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";
            var response = await client.GetAsync($"{apiBaseUrl}/api/Takip/takipciler/{userId}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var liste = JsonSerializer.Deserialize<List<TakipciListesiDto>>(json, _jsonOptions);
                // PartialView olarak dönüyoruz ki Modal içine basılsın
                return PartialView("_KullaniciListesiPartial", liste);
            }
            return Content("<div class='text-center p-3 text-muted'>Liste alınamadı.</div>");
        }

        // Takip Edilenleri Getir
        [HttpGet]
        public async Task<IActionResult> TakipEttiklerimListesiGetir(int userId)
        {
            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";
            var response = await client.GetAsync($"{apiBaseUrl}/api/Takip/takip-ettiklerim/{userId}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var liste = JsonSerializer.Deserialize<List<TakipciListesiDto>>(json, _jsonOptions);
                return PartialView("_KullaniciListesiPartial", liste);
            }
            return Content("<div class='text-center p-3 text-muted'>Liste alınamadı.</div>");
        }

        // ========================================================
        // 6. TAKİP ET / BIRAK İŞLEMİ (AJAX)
        // ========================================================
        [HttpPost]
        public async Task<JsonResult> TakipIslemi(int hedefId, bool takipEt)
        {
            var userIdStr = User.FindFirstValue("UserId");
            if (string.IsNullOrEmpty(userIdStr)) return Json(new { basarili = false, mesaj = "Oturum kapalı." });

            var userId = int.Parse(userIdStr);
            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";

            var model = new { TakipEdenId = userId, TakipEdilenId = hedefId };
            string endpoint = takipEt ? "et" : "birak"; // API tarafındaki endpoint isimleri

            var response = await client.PostAsJsonAsync($"{apiBaseUrl}/api/Takip/{endpoint}", model);

            return Json(new { basarili = response.IsSuccessStatusCode });
        }

        // Yardımcı Metot: Şu anki kullanıcıyı getir
        private async Task<Kullanıcı> GetCurrentUserAsync()
        {
            var userId = User.FindFirstValue("UserId");
            if (string.IsNullOrEmpty(userId)) return null;

            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";

            var response = await client.GetAsync($"{apiBaseUrl}/api/Kullanıcılar/{userId}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Kullanıcı>(json, _jsonOptions);
            }
            return null;
        }
    }
}