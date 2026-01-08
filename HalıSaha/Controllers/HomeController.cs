using HaliSaha.Models;
using Microsoft.AspNetCore.Mvc;

namespace HaliSaha.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient _httpClient;

        public HomeController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("HaliSahaApi");
        }

        public async Task<IActionResult> Index()
        {
            var sahalar = await _httpClient.GetFromJsonAsync<List<SahaViewModel>>("Sahalar");
            return View(sahalar);
        }
    }
}
