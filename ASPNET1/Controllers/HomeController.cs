using System.Diagnostics;
using ASPNET1.Models;
using ASPNET1.Services;
using Microsoft.AspNetCore.Mvc;

namespace ASPNET1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ILoginRedirectService _redirectService;

        public HomeController(ILogger<HomeController> logger, ILoginRedirectService redirectService)
        {
            _logger = logger;
            _redirectService = redirectService;
        }

        public IActionResult Index()
        {
            // Utilise le service pour rediriger automatiquement selon l’état de connexion
            var redirectUrl = _redirectService.GetRedirectUrl(User.Identity?.IsAuthenticated ?? false);
            return Redirect(redirectUrl);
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
    }
}
