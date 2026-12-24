using MenuMvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace MenuMvc.Controllers;

public class MenuController : Controller
{
    private readonly ProductoStore _productos;

    public MenuController(ProductoStore productos)
    {
        _productos = productos;
    }

    public IActionResult Index()
    {
        return View(_productos.ObtenerActivos());
    }
}
