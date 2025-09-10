using Microsoft.AspNetCore.Mvc;

namespace Stock.Controllers
{
    public class OperadorController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
