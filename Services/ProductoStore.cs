using MenuMvc.Models;

namespace MenuMvc.Services;

public class ProductoStore
{
    private readonly List<Producto> _productos =
    [
        new() { Id = 1, Nombre = "Hamburguesa", Precio = 28.00m, Activo = true },
        new() { Id = 2, Nombre = "Papas fritas", Precio = 12.00m, Activo = false },
        new() { Id = 3, Nombre = "Jugo natural", Precio = 10.00m, Activo = true }
    ];

    public IReadOnlyList<Producto> ObtenerTodos()
    {
        return _productos;
    }

    public IReadOnlyList<Producto> ObtenerActivos()
    {
        return _productos.Where(p => p.Activo).ToList();
    }

    public bool CambiarEstado(int id)
    {
        var producto = _productos.FirstOrDefault(p => p.Id == id);
        if (producto is null)
            return false;

        producto.Activo = !producto.Activo;
        return true;
    }
}
