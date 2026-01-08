using HaliSaha.Models;
using Microsoft.AspNetCore.Mvc;

namespace HaliSaha.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient _httpClient;

        public AccountController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("HaliSahaApi");
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            // API'den KullanıcıDto listesi al
            var users = await _httpClient.GetFromJsonAsync<List<KullanıcıDto>>("Kullanıcılar");

            // Kullanıcı doğrulaması
            var user = users?.FirstOrDefault(u =>
                u.email == model.Email && u.sifre == model.Sifre);

            if (user != null)
            {
                TempData["KullanıcıAdı"] = user.ad_soyad;
                TempData["KullanıcıID"] = user.kullanıcı_id;
                TempData["Rol"] = user.rol; // rol bilgisi de alınabilir
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Hata = "E-posta veya şifre hatalı.";
            return View();
        }

        [HttpGet]
        public IActionResult Logout()
        {
            TempData.Clear();
            return RedirectToAction("Login");
        }
    }
}
