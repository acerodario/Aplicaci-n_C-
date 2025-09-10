using Microsoft.AspNetCore.Mvc;

namespace TuProyecto.Controllers
{
    [Route("[controller]/[action]")]
    public class AdminController : Controller
    {
        [HttpGet]
        public IActionResult Admin()
        {
            ViewData["Title"] = "Panel de Administrador";
            return View("Admin");
        }

        [HttpGet]
        public IActionResult Agregar()
        {
            ViewData["Title"] = "Agregar Producto";
            return View("Agregar");
        }
        [HttpGet]
        public IActionResult Editar()
        {
            ViewData["Title"] = "Editar Producto";
            return View("Editar");
        }
        [HttpGet]
        public IActionResult Eliminar()
        {
            ViewData["Title"] = "Eliminar Producto";
            return View("Eliminar");
        }
        [HttpGet]
        public IActionResult Entradas()
        {
            ViewData["Title"] = "Entradas Registro";
            return View("Entradas");
        }
        [HttpGet]
        public IActionResult Salidas()
        {
            ViewData["Title"] = "Salidas Registro";
            return View("Salidas");
        }
        [HttpGet]
        public IActionResult Historial()
        {
            ViewData["Title"] = "Historial de Movimientos";
            return View("Historial");
        }
        
        [HttpGet]
        public IActionResult Aprobar()
        {
            ViewData["Title"] = "Aprobar ajustes";
            return View("Aprobar");
        }
    }

}

