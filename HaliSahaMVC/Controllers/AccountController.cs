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
using System.Net; 

namespace HaliSahaMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AccountController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // KAYIT FORMU (GET)
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // KAYIT FORMU (POST)
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
    
                return View(model);
            }

            var apiRequest = new
            {
                AdSoyad = model.AdSoyad,
                Email = model.Email,
                Sifre = model.Sifre,
                Telefon = model.Telefon
            };

            var client = _httpClientFactory.CreateClient("HaliSahaApi");

            var response = await client.PostAsJsonAsync("/api/Kullanıcılar/register", apiRequest);

            if (response.IsSuccessStatusCode)
            {
                TempData["BasariMesaji"] = "Kaydınız başarıyla oluşturuldu. Lütfen giriş yapın.";
                return RedirectToAction("Login");
            }
            else
            {
              
                if (response.StatusCode == HttpStatusCode.BadRequest)
                {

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

        // MEVCUT GİRİŞ METOTLARI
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