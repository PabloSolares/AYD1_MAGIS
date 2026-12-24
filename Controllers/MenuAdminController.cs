using MenuMvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace MenuMvc.Controllers;

public class MenuAdminController : Controller
{
    private readonly ProductoStore _productos;

    public MenuAdminController(ProductoStore productos)
    {
        _productos = productos;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(_productos.ObtenerTodos());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CambiarEstado(int id)
    {
        if (!_productos.CambiarEstado(id))
            return NotFound();

        return RedirectToAction(nameof(Index));
    }
}
