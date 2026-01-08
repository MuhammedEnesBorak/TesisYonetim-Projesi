using HaliSahaMVC.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using System.Net; // Hata kodlarını yakalamak için eklendi

namespace HaliSahaMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AccountController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // --- YENİ EKLENEN KAYIT FORMU (GET) ---
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // --- YENİ EKLENEN KAYIT FORMU (POST) ---
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Formda doğrulama hatası varsa (örn: şifreler eşleşmiyor)
                // formu hatalarla birlikte tekrar göster
                return View(model);
            }

            // API'nin beklediği 'RegisterApiModel' formatında bir nesne oluştur
            // Not: 'rol' GÖNDERMİYORUZ. API rolü 'musteri' olarak atayacak.
            var apiRequest = new
            {
                AdSoyad = model.AdSoyad,
                Email = model.Email,
                Sifre = model.Sifre,
                Telefon = model.Telefon
            };

            var client = _httpClientFactory.CreateClient("HaliSahaApi");

            // API'mizdeki yeni güvenli endpoint'i (register) çağır
            var response = await client.PostAsJsonAsync("/api/Kullanıcılar/register", apiRequest);

            if (response.IsSuccessStatusCode)
            {
                // Kayıt başarılı
                TempData["BasariMesaji"] = "Kaydınız başarıyla oluşturuldu. Lütfen giriş yapın.";
                return RedirectToAction("Login");
            }
            else
            {
                // API'den bir hata döndü
                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    // API'den gelen hatayı (örn: "Bu e-posta adresi zaten kullanılıyor.")
                    // okuyup kullanıcıya göster
                    var hataMesaji = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError(string.Empty, hataMesaji);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, $"Kayıt sırasında bir hata oluştu. Hata Kodu: {(int)response.StatusCode}");
                }

                return View(model);
            }
        }


        // --- MEVCUT GİRİŞ METOTLARI ---
        [HttpGet]
        public IActionResult Login(string returnUrl = "/")
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = "/")
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var response = await client.PostAsJsonAsync("/api/Kullanıcılar/login", model);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var kullanici = JsonSerializer.Deserialize<Kullanıcı>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, kullanici.ad_soyad),
                    new Claim(ClaimTypes.Email, kullanici.email),
                    new Claim("UserId", kullanici.kullanıcı_id.ToString()),
                    new Claim(ClaimTypes.Role, kullanici.rol)
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties { IsPersistent = true };

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

                switch (kullanici.rol.ToLower())
                {
                    case "saha sahibi":
                        return RedirectToAction("Index", "SahaSahibi");
                }
                if (Url.IsLocalUrl(returnUrl)) { return Redirect(returnUrl); }
                return RedirectToAction("Index", "Sahalar");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Giriş başarısız. Lütfen email ve şifrenizi kontrol edin.");
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["BasariMesaji"] = "Başarıyla çıkış yapıldı.";
            return RedirectToAction("Index", "Sahalar");
        }

        [Authorize]
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = User.FindFirstValue("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var apiRequest = new
            {
                KullaniciId = int.Parse(userId),
                model.EskiSifre,
                model.YeniSifre
            };

            var client = _httpClientFactory.CreateClient("HaliSahaApi");
            var response = await client.PostAsJsonAsync("/api/Kullanıcılar/change-password", apiRequest);

            if (response.IsSuccessStatusCode)
            {
                TempData["BasariMesaji"] = "Şifreniz başarıyla güncellendi! Lütfen yeni şifrenizle tekrar giriş yapın.";
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return RedirectToAction("Login");
            }
            else
            {
                var hataMesaji = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError(string.Empty, $"Güncelleme başarısız: {hataMesaji}");
                return View(model);
            }
        }
    }
}