using Dominio;

namespace Aplicacion;

public interface IAlmacen
{
    Task<List<Producto>> ActivosAsync();
    Task GuardarAsync(Pedido pedido);
    Task<List<Pedido>> ConsultarAsync(string carne, DateTime inicio, DateTime fin);
}

public interface IPedidoService
{
    Task<List<Producto>> MenuAsync();
    Task<bool> CrearAsync(string carne, Dictionary<int,int> cantidades);
    Task<List<Pedido>> DelDiaAsync(string carne);
}

public class PedidoService(IAlmacen almacen) : IPedidoService
{
    private static DateTime Ahora => DateTime.UtcNow.AddHours(-6);

    public Task<List<Producto>> MenuAsync() => almacen.ActivosAsync();

    public Task<List<Pedido>> DelDiaAsync(string carne)
    {
        var hoy = Ahora.Date;
        return almacen.ConsultarAsync(carne, hoy, hoy.AddDays(1));
    }

    public async Task<bool> CrearAsync(string carne, Dictionary<int,int> cantidades)
    {
        var menu = (await MenuAsync()).ToDictionary(p => p.Id);
        var pedido = new Pedido { Carne = carne, Fecha = Ahora };
        foreach (var (id, cantidad) in cantidades)
        {
            if (!menu.TryGetValue(id, out var producto) || cantidad < 0 || cantidad > 20)
                return false;
            if (cantidad == 0) continue;
            pedido.Detalles.Add(new Detalle {
                ProductoId = id, Cantidad = cantidad, Precio = producto.Precio
            });
        }
        if (pedido.Detalles.Count == 0) return false;
        await almacen.GuardarAsync(pedido);
        return true;
    }
}
