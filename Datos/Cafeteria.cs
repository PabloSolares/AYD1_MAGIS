using Aplicacion;
using Dominio;
using Microsoft.EntityFrameworkCore;

namespace Datos;

public class Cafeteria(DbContextOptions<Cafeteria> options) : DbContext(options), IAlmacen
{
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();

    public Task<List<Producto>> ActivosAsync() =>
        Productos.AsNoTracking().Where(p => p.Activo).OrderBy(p => p.Id).ToListAsync();

    public async Task GuardarAsync(Pedido pedido)
    {
        Pedidos.Add(pedido);
        await SaveChangesAsync();
    }

    public Task<List<Pedido>> ConsultarAsync(string carne, DateTime inicio, DateTime fin) =>
        Pedidos.AsNoTracking().Include(p => p.Detalles).ThenInclude(d => d.Producto)
            .Where(p => p.Carne == carne && p.Fecha >= inicio && p.Fecha < fin)
            .OrderByDescending(p => p.Fecha).ThenByDescending(p => p.Id).ToListAsync();
}
