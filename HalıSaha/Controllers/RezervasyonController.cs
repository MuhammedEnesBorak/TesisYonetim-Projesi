using HaliSaha.Models;
using Microsoft.AspNetCore.Mvc;

namespace HaliSaha.Controllers
{
    public class RezervasyonController : Controller
    {
        private readonly HttpClient _httpClient;

        public RezervasyonController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("HaliSahaApi");
        }

        [HttpGet]
        public IActionResult Yeni(int id)
        {
            var model = new RezervasyonViewModel { saha_id = id, tarih = DateTime.Today };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Yeni(RezervasyonViewModel model)
        {
            model.kullanıcı_id = Convert.ToInt32(TempData["KullanıcıID"]);
            model.durum = "beklemede";

            var response = await _httpClient.PostAsJsonAsync("Rezervasyonlar", model);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index", "Home");

            var hata = await response.Content.ReadAsStringAsync();
            ViewBag.Hata = hata;
            return View(model);
        }
    }
}
