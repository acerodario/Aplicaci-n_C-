using Microsoft.AspNetCore.Mvc;

namespace Stock.Controllers
{
    public class SalidasController : Controller
    {
        public IActionResult Salidas()
        {
            return View("Salidas");
        }
    }
}
