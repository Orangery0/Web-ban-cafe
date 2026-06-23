using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using THLTW_B2.Models;

namespace THLTW_B2.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var port = HttpContext.Request.Host.Port ?? 80;
            if (port == 5153)
            {
                return RedirectToAction("Index", "Product");
            }
            if (port == 5154)
            {
                return RedirectToAction("Index", "OrderManager");
            }
            if (port == 5155 || port == 5156)
            {
                return RedirectToPage("/Account/Register", new { area = "Identity" });
            }
            return View();
        }

        public IActionResult about()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
