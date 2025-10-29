using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NetIdentity.Models;
using NetIdentity.Services;

namespace NetIdentity.Controllers
{
    /// <summary>
    /// Controlador ejemplo que demuestra el uso de políticas y autorización
    /// </summary>
    public class PoliciesController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserAuthorizationService _authorizationService;
        private readonly ILogger<PoliciesController> _logger;

        public PoliciesController(
            UserManager<ApplicationUser> userManager,
            IUserAuthorizationService authorizationService,
            ILogger<PoliciesController> logger)
        {
            _userManager = userManager;
            _authorizationService = authorizationService;
            _logger = logger;
        }

        /// <summary>
        /// Solo accesible para administradores
        /// </summary>
        [Authorize(Policy = "SoloAdmin")]
        public async Task<IActionResult> AdminOnly()
        {
            var user = await _userManager.GetUserAsync(User);
            _logger.LogInformation($"Usuario Admin accedió: {user?.Email}");
            return View();
        }

        /// <summary>
        /// Accesible para menores de edad
        /// </summary>
        [Authorize(Policy = "menoresEdad")]
        public async Task<IActionResult> ContentForMinors()
        {
            var user = await _userManager.GetUserAsync(User);
            var age = _authorizationService.GetUserAge(user);
            ViewBag.Message = $"Contenido para menores. Tu edad: {age} años";
            return View();
        }

        /// <summary>
        /// Solo para usuarios masculinos
        /// </summary>
        [Authorize(Policy = "SoloMasculino")]
        public async Task<IActionResult> ContentForMasculino()
        {
            var user = await _userManager.GetUserAsync(User);
            _logger.LogInformation($"Usuario masculino accedió: {user?.Email}");
            return View();
        }

        /// <summary>
        /// Solo para usuarios femeninos
        /// </summary>
        [Authorize(Policy = "SoloFemenino")]
        public async Task<IActionResult> ContentForFemenino()
        {
            var user = await _userManager.GetUserAsync(User);
            _logger.LogInformation($"Usuario femenino accedió: {user?.Email}");
            return View();
        }

        /// <summary>
        /// Accesible para Admin o Usuario
        /// </summary>
        [Authorize(Policy = "AdminOUsuario")]
        public async Task<IActionResult> UserDashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            var permissions = await _authorizationService.GetUserPermissionsAsync(user);
            ViewBag.User = user;
            ViewBag.Permissions = permissions;
            return View();
        }

        /// <summary>
        /// Accesible solo para usuarios autenticados
        /// </summary>
        [Authorize]
        public async Task<IActionResult> MyProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            var roles = await _userManager.GetRolesAsync(user);
            ViewBag.Roles = roles;
            return View(user);
        }

        /// <summary>
        /// Vista pública de información del usuario
        /// </summary>
        [AllowAnonymous]
        public IActionResult PublicInfo()
        {
            return View();
        }
    }
}
