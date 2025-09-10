using Microsoft.AspNetCore.Mvc;

namespace Stock.Controllers
{
    public class EntradasController : Controller
    {
        public IActionResult Entradas()
        {
            return View("Entradas");
        }
    }
}
