using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NetIdentity.Models;
using Microsoft.AspNetCore.Authorization;

namespace NetIdentity.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Solo accesible para usuarios autenticados
        /// </summary>
        [Authorize(Policy = "AdminOUsuario")]
        public IActionResult Privacy()
        {
            _logger.LogInformation($"Usuario {User.Identity?.Name} accedió a Privacy");
            return View();
        }

        /// <summary>
        /// Página de acceso denegado
        /// </summary>
        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
