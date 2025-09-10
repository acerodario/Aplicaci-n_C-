using Microsoft.AspNetCore.Mvc;

[Route("[controller]/[action]")]  // ← Agregar esta línea
public class ProductosController : Controller
{
    [HttpGet]  // También es buena práctica especificar el verbo HTTP
    public IActionResult Agregar()
    {
        return View();
    }

    
}