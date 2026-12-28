using Aplicacion;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace Web.Controllers;

[Authorize]
[AutoValidateAntiforgeryToken]
public class PedidosController(IPedidoService servicio) : Controller
{
    [AllowAnonymous, HttpGet]
    public IActionResult Entrar() => View();

    [AllowAnonymous, HttpPost]
    public async Task<IActionResult> Entrar(string carne, string clave)
    {
        if ((carne != "202400044" || clave != "pan15") &&
            (carne != "202400045" || clave != "cafe6"))
        {
            ModelState.AddModelError("", "Revisa tu carné y tu clave.");
            return View();
        }
        var esquema = CookieAuthenticationDefaults.AuthenticationScheme;
        var identidad = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, carne) }, esquema);
        await HttpContext.SignInAsync(esquema, new ClaimsPrincipal(identidad));
        return RedirectToAction(nameof(Armar));
    }

    [HttpPost]
    public async Task<IActionResult> Salir()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Entrar));
    }

    [HttpGet]
    public async Task<IActionResult> Armar() => View(await servicio.MenuAsync());

    [HttpPost]
    public async Task<IActionResult> Armar(Dictionary<int,int> cantidades)
    {
        if (!ModelState.IsValid || !await servicio.CrearAsync(User.Identity!.Name!, cantidades))
        {
            ModelState.AddModelError("", "Elige al menos un producto. Usa cantidades enteras de 0 a 20.");
            return View(await servicio.MenuAsync());
        }
        return RedirectToAction(nameof(MisPedidos));
    }

    [HttpGet]
    public async Task<IActionResult> MisPedidos() =>
        View(await servicio.DelDiaAsync(User.Identity!.Name!));
}
