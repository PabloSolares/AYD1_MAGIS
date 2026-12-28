namespace Dominio;

public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public decimal Precio { get; set; }
    public bool Activo { get; set; } = true;
}

public class Pedido
{
    public int Id { get; set; }
    public string Carne { get; set; } = "";
    public DateTime Fecha { get; set; }
    public string Estado { get; set; } = "En preparación";
    public List<Detalle> Detalles { get; set; } = new();
    public decimal Total => Detalles.Sum(d => d.Cantidad * d.Precio);
}

public class Detalle
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;
    public int Cantidad { get; set; }
    public decimal Precio { get; set; }
}
