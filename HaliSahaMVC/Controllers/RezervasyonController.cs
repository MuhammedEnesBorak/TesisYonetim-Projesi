using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Net.Http;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using HaliSahaMVC.Models;
using System;
using System.Linq;
using System.Net.Http.Json;
using System.Globalization;
using Microsoft.Extensions.Configuration;

namespace HaliSahaMVC.Controllers
{
    [Authorize]
    public class RezervasyonController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly JsonSerializerOptions _jsonOptions;

        public RezervasyonController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        // 1. INDEX (LİSTELEME)
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue("UserId");
            if (string.IsNullOrEmpty(userId)) return RedirectToAction("Login", "Account");

            ViewBag.CurrentUserId = int.Parse(userId);

            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";

            var url = $"{apiBaseUrl}/api/Rezervasyonlar/kullanici/{userId}";
            var response = await client.GetAsync(url);

            List<Rezervasyon> rezervasyonlar = new List<Rezervasyon>();
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                rezervasyonlar = JsonSerializer.Deserialize<List<Rezervasyon>>(json, _jsonOptions);
            }

            return View(rezervasyonlar);
        }

        // 2. YENİ REZERVASYON
        [HttpGet]
        public async Task<IActionResult> Yeni(int sahaId, string? tarihStr)
        {
            DateTime secilenTarih = (!string.IsNullOrEmpty(tarihStr) && DateTime.TryParseExact(tarihStr, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate)) ? parsedDate : DateTime.Today;

            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";

            var sahaResponse = await client.GetAsync($"{apiBaseUrl}/api/Sahalar/{sahaId}");
            if (!sahaResponse.IsSuccessStatusCode) return NotFound("Saha bulunamadı.");
            var saha = JsonSerializer.Deserialize<Saha>(await sahaResponse.Content.ReadAsStringAsync(), _jsonOptions);

            var rezResponse = await client.GetAsync($"{apiBaseUrl}/api/Rezervasyonlar/saha/{sahaId}/tarih/{secilenTarih:yyyy-MM-dd}");
            var doluSaatler = new List<TimeSpan>();

            if (rezResponse.IsSuccessStatusCode)
            {
                var rezJson = await rezResponse.Content.ReadAsStringAsync();
                var rezervasyonlar = JsonSerializer.Deserialize<List<Rezervasyon>>(rezJson, _jsonOptions);
                doluSaatler = rezervasyonlar.Select(r => r.baslangic_saat).ToList();
            }

            var saatDilimleri = new List<SaatDilimi>();
            for (int i = 9; i < 24; i++)
            {
                var t = new TimeSpan(i, 0, 0);
                saatDilimleri.Add(new SaatDilimi { Baslangic = t, DoluMu = doluSaatler.Contains(t) });
            }

            return View(new RezervasyonYapViewModel { Saha = saha, SecilenTarih = secilenTarih, SaatDilimleri = saatDilimleri });
        }

        // 3. KAYDET
        [HttpPost]
        public async Task<IActionResult> Kaydet(int sahaId, DateTime tarih, TimeSpan saat)
        {
            var userId = User.FindFirstValue("UserId");
            if (string.IsNullOrEmpty(userId)) return RedirectToAction("Login", "Account");

            TimeSpan bitisSaati = (saat.Hours == 23) ? new TimeSpan(23, 59, 59) : saat.Add(TimeSpan.FromHours(1));

            var yeniRezervasyon = new
            {
                kullanıcı_id = int.Parse(userId),
                saha_id = sahaId,
                tarih = tarih.Date,
                baslangic_saat = saat,
                bitis_saat = bitisSaati,
                durum = "beklemede"
            };

            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";
            var response = await client.PostAsJsonAsync($"{apiBaseUrl}/api/Rezervasyonlar", yeniRezervasyon);

            if (response.IsSuccessStatusCode)
            {
                TempData["BasariMesaji"] = "Rezervasyon talebiniz alındı. Onay bekleniyor.";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["HataMesaji"] = $"Hata: {await response.Content.ReadAsStringAsync()}";
                return RedirectToAction("Yeni", new { sahaId = sahaId, tarihStr = tarih.ToString("yyyy-MM-dd") });
            }
        }

        // 4. İPTAL ET
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IptalEt(int rezId)
        {
            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";
            var response = await client.PostAsJsonAsync($"{apiBaseUrl}/api/Rezervasyonlar/{rezId}/durum", new { YeniDurum = "iptal" });

            if (response.IsSuccessStatusCode) TempData["BasariMesaji"] = "Rezervasyon iptal edildi.";
            else TempData["HataMesaji"] = "İptal işlemi başarısız.";

            return RedirectToAction("Index");
        }

        // 5. MAÇ KADROSU (GET)
        [HttpGet]
        public async Task<IActionResult> MacKadrosu(int id)
        {
            var userId = User.FindFirstValue("UserId");
            if (string.IsNullOrEmpty(userId)) return RedirectToAction("Login", "Account");

            int currentUserId = int.Parse(userId);
            ViewBag.CurrentUserId = currentUserId;

            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";

            // A. Rezervasyon Detayı
            var rezResponse = await client.GetAsync($"{apiBaseUrl}/api/Rezervasyonlar/{id}");
            if (!rezResponse.IsSuccessStatusCode) return NotFound("Rezervasyon bulunamadı.");
            var rezervasyon = JsonSerializer.Deserialize<Rezervasyon>(await rezResponse.Content.ReadAsStringAsync(), _jsonOptions);

            // B. Mevcut Kadro
            var kadroResponse = await client.GetAsync($"{apiBaseUrl}/api/MacOyunculari/liste/{id}");
            var mevcutOyuncular = new List<KadroOyuncusu>();
            if (kadroResponse.IsSuccessStatusCode)
                mevcutOyuncular = JsonSerializer.Deserialize<List<KadroOyuncusu>>(await kadroResponse.Content.ReadAsStringAsync(), _jsonOptions);

            // C. Bekleyen Davetler
            var davetResponse = await client.GetAsync($"{apiBaseUrl}/api/Davet/bekleyen/{id}");
            var bekleyenDavetler = new List<BekleyenDavetViewModel>();
            if (davetResponse.IsSuccessStatusCode)
                bekleyenDavetler = JsonSerializer.Deserialize<List<BekleyenDavetViewModel>>(await davetResponse.Content.ReadAsStringAsync(), _jsonOptions);

            // D. Dropdown İçin Kullanıcılar (DÜZELTİLDİ: Sadece 'musteriler' değil, TÜM KULLANICILAR çekiliyor)
            // Eğer '/api/Kullanıcılar' endpoint'iniz varsa onu kullanın, yoksa '/api/Kullanıcılar/musteriler' kalsın ama
            // veritabanındaki rol isimlerini kontrol edin.

            // Biz burada garanti olsun diye TÜM kullanıcıları çekiyoruz:
            var usersResponse = await client.GetAsync($"{apiBaseUrl}/api/Kullanıcılar");
            var tumKullanicilar = new List<Kullanıcı>();
            if (usersResponse.IsSuccessStatusCode)
                tumKullanicilar = JsonSerializer.Deserialize<List<Kullanıcı>>(await usersResponse.Content.ReadAsStringAsync(), _jsonOptions);

            var eklenebilecekler = tumKullanicilar
                .Where(u => u.kullanıcı_id != currentUserId) // Kendimizi listeden çıkarıyoruz (Opsiyonel)
                .Where(u => !mevcutOyuncular.Any(o => o.KullaniciId == u.kullanıcı_id)) // Zaten kadroda olanları çıkar
                .Where(u => !bekleyenDavetler.Any(d => d.AliciEmail == u.email))        // Zaten davet edilenleri çıkar
                .OrderBy(u => u.ad_soyad).ToList();

            var model = new MacKadrosuViewModel
            {
                RezervasyonId = id,
                RezervasyonBilgisi = rezervasyon,
                Oyuncular = mevcutOyuncular,
                BekleyenDavetler = bekleyenDavetler,
                TumKullanicilar = eklenebilecekler
            };

            return View(model);
        }

        // DAVET GÖNDER
        [HttpPost]
        public async Task<IActionResult> DavetGonder(MacKadrosuViewModel model)
        {
            var userIdStr = User.FindFirstValue("UserId");
            int currentUserId = int.Parse(userIdStr);
            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";

            var rezResponse = await client.GetAsync($"{apiBaseUrl}/api/Rezervasyonlar/{model.RezervasyonId}");
            if (rezResponse.IsSuccessStatusCode)
            {
                var rez = JsonSerializer.Deserialize<Rezervasyon>(await rezResponse.Content.ReadAsStringAsync(), _jsonOptions);
                if (rez.kullanıcı_id != currentUserId) { TempData["HataMesaji"] = "Yetkisiz işlem."; return RedirectToAction("MacKadrosu", new { id = model.RezervasyonId }); }
            }

            var davetDto = new { RezervasyonId = model.RezervasyonId, GonderenId = currentUserId, AliciEmail = model.EklenecekEmail };
            var response = await client.PostAsJsonAsync($"{apiBaseUrl}/api/Davet/gonder", davetDto);

            if (response.IsSuccessStatusCode) TempData["BasariMesaji"] = "Davet gönderildi.";
            else TempData["HataMesaji"] = "Hata: " + await response.Content.ReadAsStringAsync();

            return RedirectToAction("MacKadrosu", new { id = model.RezervasyonId });
        }

        // *** OTOMATİK TAKIM KURMA (YAPAY ZEKA) ***
        [HttpPost]
        public async Task<IActionResult> OtomatikTakimKur(int rezervasyonId)
        {
            var userIdStr = User.FindFirstValue("UserId");
            int currentUserId = int.Parse(userIdStr);

            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";

            // Yetki Kontrolü
            var rezResponse = await client.GetAsync($"{apiBaseUrl}/api/Rezervasyonlar/{rezervasyonId}");
            if (rezResponse.IsSuccessStatusCode)
            {
                var rez = JsonSerializer.Deserialize<Rezervasyon>(await rezResponse.Content.ReadAsStringAsync(), _jsonOptions);
                if (rez.kullanıcı_id != currentUserId)
                {
                    TempData["HataMesaji"] = "Sadece maç sahibi takım kurabilir.";
                    return RedirectToAction("MacKadrosu", new { id = rezervasyonId });
                }
            }

            // API'yi Çağır
            var response = await client.PostAsync($"{apiBaseUrl}/api/MacOyunculari/dengele/{rezervasyonId}", null);

            if (response.IsSuccessStatusCode)
                TempData["BasariMesaji"] = "Takımlar otomatik dengelendi!";
            else
                TempData["HataMesaji"] = "Takım kurulamadı. Yeterli oyuncu olmayabilir.";

            return RedirectToAction("MacKadrosu", new { id = rezervasyonId });
        }

        // OYUNCU ÇIKAR
        [HttpPost]
        public async Task<IActionResult> OyuncuCikar(int rezervasyonId, int kullaniciId)
        {
            var userIdStr = User.FindFirstValue("UserId");
            int currentUserId = int.Parse(userIdStr);
            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";

            var rezResponse = await client.GetAsync($"{apiBaseUrl}/api/Rezervasyonlar/{rezervasyonId}");
            if (rezResponse.IsSuccessStatusCode)
            {
                var rez = JsonSerializer.Deserialize<Rezervasyon>(await rezResponse.Content.ReadAsStringAsync(), _jsonOptions);
                if (rez.kullanıcı_id != currentUserId) { TempData["HataMesaji"] = "Yetkisiz işlem."; return RedirectToAction("MacKadrosu", new { id = rezervasyonId }); }
            }

            var response = await client.DeleteAsync($"{apiBaseUrl}/api/MacOyunculari/cikar?rezervasyonId={rezervasyonId}&kullaniciId={kullaniciId}");
            if (response.IsSuccessStatusCode) TempData["BasariMesaji"] = "Oyuncu çıkarıldı.";
            else TempData["HataMesaji"] = "Hata oluştu.";

            return RedirectToAction("MacKadrosu", new { id = rezervasyonId });
        }

        // 6. PUANLAMA (GET)
        [HttpGet]
        public async Task<IActionResult> Puanla(int id)
        {
            var userIdStr = User.FindFirstValue("UserId");
            if (string.IsNullOrEmpty(userIdStr)) return RedirectToAction("Login", "Account");
            int currentUserId = int.Parse(userIdStr);

            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";

            var kadroResponse = await client.GetAsync($"{apiBaseUrl}/api/MacOyunculari/liste/{id}");
            if (!kadroResponse.IsSuccessStatusCode) { TempData["HataMesaji"] = "Liste alınamadı."; return RedirectToAction("Index"); }
            var kadroOyuncusuListesi = JsonSerializer.Deserialize<List<KadroOyuncusu>>(await kadroResponse.Content.ReadAsStringAsync(), _jsonOptions);

            var puanResponse = await client.GetAsync($"{apiBaseUrl}/api/Puanlama/kontrol/rezervasyon/{id}/oyveren/{currentUserId}");
            var eskiPuanlar = new List<EskiPuanDto>();
            if (puanResponse.IsSuccessStatusCode)
                eskiPuanlar = JsonSerializer.Deserialize<List<EskiPuanDto>>(await puanResponse.Content.ReadAsStringAsync(), _jsonOptions);

            var benimKaydim = kadroOyuncusuListesi.FirstOrDefault(k => k.KullaniciId == currentUserId);
            string benimTakimim = benimKaydim?.Takim ?? "A";

            var puanlanacaklarListesi = kadroOyuncusuListesi
                .Where(u => u.KullaniciId != currentUserId)
                .Where(u => u.Takim == benimTakimim || u.Takim == "A" && benimTakimim == "A")
                .Select(u => new PuanlanacakOyuncu
                {
                    KullaniciId = u.KullaniciId,
                    AdSoyad = u.AdSoyad,
                    Mevki = u.Mevki,
                    MevcutPuan = eskiPuanlar.FirstOrDefault(p => p.OyAlanId == u.KullaniciId)?.Puan
                })
                .ToList();

            if (!puanlanacaklarListesi.Any())
            {
                TempData["HataMesaji"] = "Puanlayabileceğiniz oyuncu bulunamadı.";
                return RedirectToAction("Index");
            }

            return View(new PuanlamaViewModel { RezervasyonId = id, Oyuncular = puanlanacaklarListesi });
        }

        // 7. PUANLAMA (POST)
        [HttpPost]
        public async Task<IActionResult> Puanla(PuanlamaViewModel model)
        {
            var userIdStr = User.FindFirstValue("UserId");
            int currentUserId = int.Parse(userIdStr);
            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";

            int basarili = 0;
            string sonHata = "";

            foreach (var item in model.VerilenPuanlar)
            {
                if (item.Puan < 1) continue;
                var puanDto = new { RezervasyonId = model.RezervasyonId, OyVerenId = currentUserId, OyAlanId = item.OyAlanId, Puan = item.Puan };
                var response = await client.PostAsJsonAsync($"{apiBaseUrl}/api/Puanlama", puanDto);
                if (response.IsSuccessStatusCode) basarili++;
                else sonHata = await response.Content.ReadAsStringAsync();
            }

            if (basarili > 0) TempData["BasariMesaji"] = $"{basarili} kişiye puan verildi.";
            else TempData["HataMesaji"] = !string.IsNullOrEmpty(sonHata) ? $"Hata: {sonHata}" : "Puanlama yapılamadı.";

            return RedirectToAction("Index");
        }

        // 8. SOHBET SİSTEMİ
        [HttpGet]
        public async Task<JsonResult> SohbetGetir(int rezervasyonId)
        {
            var userIdStr = User.FindFirstValue("UserId");
            if (string.IsNullOrEmpty(userIdStr)) return Json(new List<object>());

            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";

            var response = await client.GetAsync($"{apiBaseUrl}/api/Sohbet/liste/{rezervasyonId}?userId={userIdStr}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var mesajlar = JsonSerializer.Deserialize<List<MesajListeViewModel>>(json, _jsonOptions);
                return Json(mesajlar);
            }
            return Json(new List<object>());
        }

        [HttpPost]
        public async Task<JsonResult> SohbetGonder(int rezervasyonId, string mesaj)
        {
            var userIdStr = User.FindFirstValue("UserId");
            if (string.IsNullOrEmpty(userIdStr)) return Json(new { basarili = false, hata = "Oturum yok" });

            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var apiBaseUrl = _configuration.GetValue<string>("ApiBaseUrl") ?? "https://localhost:7271";

            var model = new MesajGonderViewModel
            {
                RezervasyonId = rezervasyonId,
                GonderenId = int.Parse(userIdStr),
                Mesaj = mesaj
            };

            var response = await client.PostAsJsonAsync($"{apiBaseUrl}/api/Sohbet/gonder", model);

            if (response.IsSuccessStatusCode)
            {
                return Json(new { basarili = true });
            }
            else
            {
                return Json(new { basarili = false, hata = "Gönderilemedi" });
            }
        }
    }
}