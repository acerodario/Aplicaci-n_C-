using Microsoft.AspNetCore.Mvc;

namespace Stock.Controllers
{
    public class AprobarController : Controller
    {
        public IActionResult Aprobar()
        {
            return View("Aprobar");
        }
    }
}
