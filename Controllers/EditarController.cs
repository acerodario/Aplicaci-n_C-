using Microsoft.AspNetCore.Mvc;

[Route("[controller]/[action]")]  // ← Agregar esta línea
public class EditarController : Controller
{
    [HttpGet]  // También es buena práctica especificar el verbo HTTP
    public IActionResult Editar()
    {
        return View();
    }


}