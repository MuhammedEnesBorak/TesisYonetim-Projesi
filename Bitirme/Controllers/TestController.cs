using Microsoft.AspNetCore.Mvc;

namespace HaliSahaApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get() => Ok("API bağlantısı başarılı ✅");
    }
}
