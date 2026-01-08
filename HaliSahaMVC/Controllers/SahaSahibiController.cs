using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using HaliSahaMVC.Models;
using System.Collections.Generic;
using System.Text.Json;
using System;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using System.Web;
using System.Net;

namespace HaliSahaMVC.Controllers
{
    [Authorize(Roles = "saha sahibi")]
    public class SahaSahibiController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly JsonSerializerOptions _jsonOptions;

        public SahaSahibiController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        // DASHBOARD
        public async Task<IActionResult> Index()
        {
            var sahaSahibiId = User.FindFirstValue("UserId");
            if (string.IsNullOrEmpty(sahaSahibiId)) return Unauthorized("Saha sahibi ID'si bulunamadı.");
            var dashboardModel = new SahaSahibiDashboardViewModel();
            var client = _httpClientFactory.CreateClient("HaliSahaApi");

            try {
                var responseStats = await client.GetAsync($"api/Rezervasyonlar/sahasahibi/{sahaSahibiId}/bugun/istatistikler");
                if (responseStats.IsSuccessStatusCode) { 
                    dashboardModel.Istatistikler = await responseStats.Content.ReadFromJsonAsync<DashboardIstatistikViewModel>(_jsonOptions); } }
            catch (Exception) { 
            }
            try {
                var responseRez = await client.GetAsync($"api/Rezervasyonlar/sahasahibi/{sahaSahibiId}/bugun"); 
                if (responseRez.IsSuccessStatusCode) {
                    dashboardModel.BugunkuRezervasyonlar = await responseRez.Content.ReadFromJsonAsync<List<Rezervasyon>>(_jsonOptions); 
                } 
            }
            catch (Exception) {
            }
            return View(dashboardModel);
        }

        // REZERVASYON YÖNETİMİ
        [HttpGet]
        public async Task<IActionResult> RezervasyonYonetimi(string SeciliDurum = "tümü", int? SeciliSahaId = null, DateTime? SeciliTarih = null)
        {
            var sahaSahibiId = User.FindFirstValue("UserId"); 
            if (string.IsNullOrEmpty(sahaSahibiId)) return Unauthorized();
            var client = _httpClientFactory.CreateClient("HaliSahaApi"); 
            var viewModel = new RezervasyonYonetimiViewModel { SeciliDurum = SeciliDurum, SeciliSahaId = SeciliSahaId, SeciliTarih = SeciliTarih };
            try { 
                var sahalarResponse = await client.GetAsync($"api/Sahalar/sahasahibi/{sahaSahibiId}");
                if (sahalarResponse.IsSuccessStatusCode) { 
                    var sahalar = await sahalarResponse.Content.ReadFromJsonAsync<List<Saha>>(_jsonOptions); viewModel.SahaListesi = sahalar.Select(s => new SelectListItem { Text = s.saha_adi, Value = s.saha_id.ToString(), Selected = (s.saha_id == SeciliSahaId) }).ToList();
                } 
            } 
            catch (Exception ex) {
                TempData["HataMesaji"] = "Saha listesi yüklenirken bir hata oluştu: " + ex.Message; 
            }
            try {
                var queryString = HttpUtility.ParseQueryString(string.Empty); 
                if (!string.IsNullOrEmpty(SeciliDurum) && SeciliDurum.ToLower() != "tümü") { queryString["durum"] = SeciliDurum; 
                } 
                if (SeciliSahaId.HasValue && SeciliSahaId > 0) { 
                    queryString["sahaId"] = SeciliSahaId.Value.ToString(); 
                } 
                if (SeciliTarih.HasValue) { 
                    queryString["tarih"] = SeciliTarih.Value.ToString("yyyy-MM-dd"); 
                } 
                string apiUrl = $"api/Rezervasyonlar/sahasahibi/{sahaSahibiId}/tum"; 
                if (queryString.Count > 0) { 
                    apiUrl += "?" + queryString.ToString(); 
                } 
                var response = await client.GetAsync(apiUrl); 
                if (response.IsSuccessStatusCode) {
                    viewModel.Rezervasyonlar = await response.Content.ReadFromJsonAsync<List<Rezervasyon>>(_jsonOptions); 
                } 
                else if (response.StatusCode == HttpStatusCode.NotFound) {
                    viewModel.Rezervasyonlar = new List<Rezervasyon>(); 
                } 
                else {
                    TempData["HataMesaji"] = $"Rezervasyonlar yüklenirken API hatası oluştu: {(int)response.StatusCode}"; 
                } 
            } 
            catch (Exception ex) { 
                TempData["HataMesaji"] = "Rezervasyonlar yüklenirken bir hata oluştu: " + ex.Message; 
            }
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> DurumGuncelle(int rezId, string yeniDurum)
        {
            if (rezId <= 0 || string.IsNullOrEmpty(yeniDurum)) { 
                TempData["HataMesaji"] = "Geçersiz işlem."; 
                return RedirectToAction("RezervasyonYonetimi"); 
            }
            var client = _httpClientFactory.CreateClient("HaliSahaApi"); 
            var requestBody = new { YeniDurum = yeniDurum }; 
            var response = await client.PostAsJsonAsync($"/api/Rezervasyonlar/{rezId}/durum", requestBody);
           
            if (response.IsSuccessStatusCode) { 
                TempData["BasariMesaji"] = $"Rezervasyon durumu başarıyla '{yeniDurum}' olarak güncellendi."; 
            } 
            else { 
                TempData["HataMesaji"] = "Durum güncellenirken bir hata oluştu."; 
            }
            return RedirectToAction("RezervasyonYonetimi");
        }

        [HttpGet]
        public async Task<IActionResult> ManuelRezervasyonEkle()
        {
            var sahaSahibiId = User.FindFirstValue("UserId"); 
            if (string.IsNullOrEmpty(sahaSahibiId)) return Unauthorized();
            var client = _httpClientFactory.CreateClient("HaliSahaApi"); 
            var viewModel = new ManuelRezervasyonViewModel();
            var sahalarResponse = await client.GetAsync($"api/Sahalar/sahasahibi/{sahaSahibiId}"); 
            if (sahalarResponse.IsSuccessStatusCode) {
                var sahalar = await sahalarResponse.Content.ReadFromJsonAsync<List<Saha>>(_jsonOptions); viewModel.SahalarimListesi = sahalar.Select(s => new SelectListItem { Text = s.saha_adi, Value = s.saha_id.ToString() }).ToList(); 
            }
            var musterilerResponse = await client.GetAsync("api/Kullanıcılar/musteriler"); 
            if (musterilerResponse.IsSuccessStatusCode) { 
                var musteriler = await musterilerResponse.Content.ReadFromJsonAsync<List<Kullanıcı>>(_jsonOptions); viewModel.MusterilerListesi = musteriler.Select(k => new SelectListItem { Text = k.ad_soyad + " (" + k.telefon + ")", Value = k.kullanıcı_id.ToString() }).ToList(); 
            }
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> ManuelRezervasyonEkle(ManuelRezervasyonViewModel model)
        {
            if (model.SecilenSahaId <= 0 || model.SecilenKullaniciId <= 0) { 
                TempData["HataMesaji"] = "Lütfen Saha ve Müşteri seçiniz."; 
                return RedirectToAction("ManuelRezervasyonEkle"); 
            }
            TimeSpan bitisSaati; 
            if (model.SecilenSaat.Hours == 23) { 
                bitisSaati = new TimeSpan(23, 59, 59);
            } 
            else {
                bitisSaati = model.SecilenSaat.Add(TimeSpan.FromHours(1)); 
            }
            var yeniRezervasyon = new { kullanıcı_id = model.SecilenKullaniciId, saha_id = model.SecilenSahaId, tarih = model.SecilenTarih.Date, baslangic_saat = model.SecilenSaat, bitis_saat = bitisSaati, };
            var client = _httpClientFactory.CreateClient("HaliSahaApi"); 
            var response = await client.PostAsJsonAsync("/api/Rezervasyonlar/manuel", yeniRezervasyon);
            if (response.IsSuccessStatusCode) { 
                TempData["BasariMesaji"] = "Manuel rezervasyon başarıyla eklendi.";
                return RedirectToAction("RezervasyonYonetimi"); 
            } 
            else { 
                var hataIcerigi = await response.Content.ReadAsStringAsync(); TempData["HataMesaji"] = $"API Hatası ({(int)response.StatusCode}): {hataIcerigi}"; 
                return RedirectToAction("ManuelRezervasyonEkle"); 
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetDoluSaatlerJson(int sahaId, DateTime tarih)
        {
            var client = _httpClientFactory.CreateClient("HaliSahaApi"); 
            var response = await client.GetAsync($"/api/Rezervasyonlar/saha/{sahaId}/tarih/{tarih:yyyy-MM-dd}");
            if (response.IsSuccessStatusCode) { 
                var rezervasyonlar = await response.Content.ReadFromJsonAsync<List<Rezervasyon>>(_jsonOptions); 
                var doluSaatler = rezervasyonlar.Select(r => r.baslangic_saat).ToList(); return Ok(doluSaatler);
            }
            return Ok(new List<TimeSpan>());
        }

        // TESİS YÖNETİMİ (SAHALARIM) 
        [HttpGet]
        public async Task<IActionResult> Sahalarim()
        {
            var sahaSahibiId = User.FindFirstValue("UserId"); 
            if (string.IsNullOrEmpty(sahaSahibiId)) return Unauthorized();
            var client = _httpClientFactory.CreateClient("HaliSahaApi"); List<Saha> sahalar = new List<Saha>();
            try { var response = await client.GetAsync($"api/Sahalar/sahasahibi/{sahaSahibiId}"); 
                if (response.IsSuccessStatusCode) { 
                    sahalar = await response.Content.ReadFromJsonAsync<List<Saha>>(_jsonOptions); 
                }
                else if (response.StatusCode == HttpStatusCode.NotFound) { 
                    sahalar = new List<Saha>(); 
                } 
                else { 
                    TempData["HataMesaji"] = $"Sahalarınız yüklenirken API hatası oluştu: {(int)response.StatusCode}"; 
                } 
            }
            catch (Exception ex) { 
                TempData["HataMesaji"] = "Sahalarınız yüklenirken bir hata oluştu: " + ex.Message; 
            }
            return View(sahalar);
        }

        [HttpGet]
        public async Task<IActionResult> SahaDuzenle(int id)
        {
            if (id <= 0) return BadRequest(); 
            var client = _httpClientFactory.CreateClient("HaliSahaApi"); Saha saha = null;
            try { 
                var response = await client.GetAsync($"api/Sahalar/{id}"); 
                if (response.IsSuccessStatusCode) {
                    saha = await response.Content.ReadFromJsonAsync<Saha>(_jsonOptions); 
                } 
                else if (response.StatusCode == HttpStatusCode.NotFound) {
                    TempData["HataMesaji"] = "Düzenlenecek saha bulunamadı."; 
                    return RedirectToAction("Sahalarim"); 
                } 
                else {
                    TempData["HataMesaji"] = $"Saha bilgileri yüklenirken API hatası oluştu: {(int)response.StatusCode}"; 
                    return RedirectToAction("Sahalarim"); 
                }
            } 
            catch (Exception ex) { TempData["HataMesaji"] = "Saha bilgileri yüklenirken bir hata oluştu: " + ex.Message; 
                return RedirectToAction("Sahalarim"); }
            var sahaSahibiId = User.FindFirstValue("UserId"); 
            if (saha == null || saha.kullanıcı_id.ToString() != sahaSahibiId) { 
                TempData["HataMesaji"] = "Bu sahayı düzenleme yetkiniz yok.";
                return RedirectToAction("Sahalarim"); 
            }
            return View(saha);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SahaDuzenle(Saha sahaModel)
        {
            if (!ModelState.IsValid) { 
                return View(sahaModel); 
            }
            var sahaSahibiId = User.FindFirstValue("UserId"); 
            if (sahaModel.kullanıcı_id.ToString() != sahaSahibiId) {
                ModelState.AddModelError("", "Yetkisiz işlem girişimi."); 
                return View(sahaModel);
            }
            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            try {
                var response = await client.PutAsJsonAsync($"api/Sahalar/{sahaModel.saha_id}", sahaModel); 
                if (response.IsSuccessStatusCode) { 
                    TempData["BasariMesaji"] = $"{sahaModel.saha_adi} başarıyla güncellendi."; 
                    return RedirectToAction("Sahalarim"); 
                } 
                else { 
                    string errorContent = "Bilinmeyen bir API hatası oluştu."; 
                    if (response.Content != null) { errorContent = await response.Content.ReadAsStringAsync(); } ModelState.AddModelError("", $"API Hatası ({(int)response.StatusCode}): Güncelleme başarısız. Detay: {errorContent}"); 
                    return View(sahaModel);
                } 
            } 
            catch (Exception ex) { 
                ModelState.AddModelError("", "Güncelleme sırasında bir hata oluştu: " + ex.Message); return View(sahaModel);
            }
        }

        // SAHA EKLEME FORMU (GET) 
        [HttpGet]
        public IActionResult YeniSahaEkle()
        {
            var sahaSahibiId = User.FindFirstValue("UserId");
            if (string.IsNullOrEmpty(sahaSahibiId)) return Unauthorized();

            var model = new Saha
            {
                kullanıcı_id = int.Parse(sahaSahibiId)
            };

            return View(model);
        }

        // SAHA EKLEME FORMU (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> YeniSahaEkle(Saha sahaModel)
        {
            if (!ModelState.IsValid)
            {
                return View(sahaModel); 
            }

            var sahaSahibiId = User.FindFirstValue("UserId");
            if (sahaModel.kullanıcı_id.ToString() != sahaSahibiId)
            {
                ModelState.AddModelError("", "Yetkisiz işlem girişimi.");
                return View(sahaModel);
            }

            var client = _httpClientFactory.CreateClient("HaliSahaApi");

            try
            {
                var response = await client.PostAsJsonAsync("api/Sahalar", sahaModel);

                if (response.IsSuccessStatusCode)
                {
                    TempData["BasariMesaji"] = $"{sahaModel.saha_adi} başarıyla eklendi.";
                    return RedirectToAction("Sahalarim"); 
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", $"API Hatası ({(int)response.StatusCode}): Ekleme başarısız. Detay: {errorContent}");
                    return View(sahaModel);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Ekleme sırasında bir hata oluştu: " + ex.Message);
                return View(sahaModel);
            }
        }

    } 
} 