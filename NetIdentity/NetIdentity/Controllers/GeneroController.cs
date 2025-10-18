using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace NetIdentity.Controllers
{
    public class GeneroController : Controller
    {
        // Acción disponible solo para género Masculino
        [Authorize(Policy = "SoloMasculino")]
        public IActionResult AreaMasculina()
        {
            return View();
        }

        // Acción disponible solo para género Femenino
        [Authorize(Policy = "SoloFemenino")]
        public IActionResult AreaFemenina()
        {
            return View();
        }

        // Acción disponible para Masculino y Femenino
        [Authorize(Policy = "MasculinoOFemenino")]
        public IActionResult AreaBinaria()
        {
            return View();
        }

        // Acción disponible para todos los géneros
        [Authorize(Policy = "TodosLosGeneros")]
        public IActionResult AreaGeneral()
        {
            return View();
        }
    }
}
