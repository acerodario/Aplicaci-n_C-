using Microsoft.AspNetCore.Mvc;

namespace Stock.Controllers
{
    public class HistorialController : Controller
    {
        public IActionResult Historial()
        {
            return View("Historial");
        }
    }
}
