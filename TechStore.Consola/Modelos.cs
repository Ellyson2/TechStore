namespace TechStore;
public class Categoria { public int IdCategoria { get; set; } public string Nombre { get; set; } = ""; }
public class Producto
{
    public int IdProducto { get; set; }
    public string Codigo { get; set; } = "";
    [System.ComponentModel.DataAnnotations.MaxLength(100)]
    public string? Marca { get; set; }
    public string Nombre { get; set; } = "";
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public int IdCategoria { get; set; }
}
public class Cliente { public int IdCliente { get; set; } public string Cedula { get; set; } = ""; public string Nombre { get; set; } = ""; public string Email { get; set; } = ""; }
public class Venta { public int IdVenta { get; set; } public int IdCliente { get; set; } public DateTime Fecha { get; set; } public decimal Total { get; set; } }
public class DetalleVenta { public int IdDetalle { get; set; } public int IdVenta { get; set; } public int IdProducto { get; set; } public int Cantidad { get; set; } public decimal PrecioUnitario { get; set; } }
public class ReporteCategoria { public string Categoria { get; set; } = ""; public int UnidadesVendidas { get; set; } public decimal TotalVendido { get; set; } }
public interface IProductoRepositorio
{
    List<Producto> ObtenerTodos();
    Producto? ObtenerPorId(int id);
    List<Producto> Buscar(string texto, int? idCategoria);
    int Agregar(Producto producto);
    bool Actualizar(Producto producto);
    bool Eliminar(int id);
    int AjustarPrecios(int idCategoria, decimal porcentaje);
    List<ReporteCategoria> ReporteVentasPorCategoria(DateTime desde, DateTime hasta);
}
public interface IVentaRepositorio { int RegistrarVenta(int idCliente, List<(int IdProducto, int Cantidad)> items); }
public static class Reglas
{
    public static List<(int IdProducto,int Cantidad)> Validar(List<(int IdProducto,int Cantidad)> items)
    {
        if (items.Count == 0 || items.Any(x => x.IdProducto <= 0 || x.Cantidad <= 0)) throw new ArgumentException("Venta sin productos o cantidad invalida.");
        return items.GroupBy(x=>x.IdProducto).Select(g=>(g.Key,g.Sum(x=>x.Cantidad))).OrderBy(x=>x.Key).ToList();
    }
}
