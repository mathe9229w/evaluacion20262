using Microsoft.AspNetCore.Mvc;

namespace TecnoGasHogar.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
