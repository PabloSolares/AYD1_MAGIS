using Aplicacion;
using Datos;
using Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o => o.LoginPath = "/Pedidos/Entrar");
builder.Services.AddAuthorization();
var archivo = Path.Combine(builder.Environment.ContentRootPath, "menu.db");
builder.Services.AddDbContext<Cafeteria>(o => o.UseSqlite($"Data Source={archivo}"));
builder.Services.AddScoped<IAlmacen>(sp => sp.GetRequiredService<Cafeteria>());
builder.Services.AddScoped<IPedidoService, PedidoService>();
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<Cafeteria>();
    if (await db.Database.EnsureCreatedAsync())
    {
        db.Productos.AddRange(
            new Producto { Nombre = "Pan con pollo", Precio = 15 },
            new Producto { Nombre = "Doblada de queso", Precio = 7 },
            new Producto { Nombre = "Rosa de Jamaica", Precio = 5 },
            new Producto { Nombre = "Café", Precio = 6 });
        await db.SaveChangesAsync();
    }
}
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Pedidos}/{action=Armar}");
app.Run();
