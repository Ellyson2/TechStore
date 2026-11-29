using Microsoft.Data.SqlClient;
using System.Data;
namespace TechStore;
public class ProductoRepositorioAdo(string cadena) : IProductoRepositorio
{
    private const string Campos="IdProducto,Codigo,Nombre,Precio,Stock,IdCategoria,Marca";
    private SqlConnection Abrir() { var c=new SqlConnection(cadena); c.Open(); return c; }
    private static void Param(SqlCommand c,string n,SqlDbType t,object v,int size=0)
    {
        var p=size==0?c.Parameters.Add(n,t):c.Parameters.Add(n,t,size);
        if(t==SqlDbType.Decimal) { p.Precision=18; p.Scale=2; }
        p.Value=v;
    }
    private static Producto Mapear(SqlDataReader r)=>new(){IdProducto=r.GetInt32(0),Codigo=r.GetString(1),Nombre=r.GetString(2),Precio=r.GetDecimal(3),Stock=r.GetInt32(4),IdCategoria=r.GetInt32(5),Marca=r.IsDBNull(6)?null:r.GetString(6)};
    private List<Producto> Leer(string sql,Action<SqlCommand>? configurar=null)
    {
        using var c=Abrir(); using var cmd=new SqlCommand(sql,c); configurar?.Invoke(cmd); using var r=cmd.ExecuteReader(); var lista=new List<Producto>(); while(r.Read()) lista.Add(Mapear(r)); return lista;
    }
    public List<Producto> ObtenerTodos()=>Leer("SELECT "+Campos+" FROM Producto ORDER BY IdProducto");
    public Producto? ObtenerPorId(int id)=>Leer("SELECT "+Campos+" FROM Producto WHERE IdProducto=@id",c=>Param(c,"@id",SqlDbType.Int,id)).SingleOrDefault();
    public List<Producto> Buscar(string texto,int? idCategoria)
    {
        string sql="SELECT "+Campos+" FROM Producto WHERE 1=1";
        if(!string.IsNullOrEmpty(texto)) sql+=" AND CHARINDEX(@texto,Nombre)>0";
        if(idCategoria.HasValue) sql+=" AND IdCategoria=@categoria";
        return Leer(sql+" ORDER BY IdProducto",c=> { if(!string.IsNullOrEmpty(texto)) Param(c,"@texto",SqlDbType.NVarChar,texto,-1); if(idCategoria.HasValue) Param(c,"@categoria",SqlDbType.Int,idCategoria.Value); });
    }
    private static void Datos(SqlCommand c,Producto p)
    { Param(c,"@codigo",SqlDbType.NVarChar,p.Codigo,30); Param(c,"@nombre",SqlDbType.NVarChar,p.Nombre,150); Param(c,"@precio",SqlDbType.Decimal,p.Precio); Param(c,"@stock",SqlDbType.Int,p.Stock); Param(c,"@categoria",SqlDbType.Int,p.IdCategoria); Param(c,"@marca",SqlDbType.NVarChar,(object?)p.Marca??DBNull.Value,100); }
    public int Agregar(Producto p)
    { using var c=Abrir(); using var cmd=new SqlCommand("INSERT Producto(Codigo,Nombre,Precio,Stock,IdCategoria,Marca) OUTPUT INSERTED.IdProducto VALUES(@codigo,@nombre,@precio,@stock,@categoria,@marca)",c); Datos(cmd,p); return (int)cmd.ExecuteScalar()!; }
    public bool Actualizar(Producto p)
    { using var c=Abrir(); using var cmd=new SqlCommand("UPDATE Producto SET Codigo=@codigo,Nombre=@nombre,Precio=@precio,Stock=@stock,IdCategoria=@categoria,Marca=@marca WHERE IdProducto=@id",c); Datos(cmd,p); Param(cmd,"@id",SqlDbType.Int,p.IdProducto); return cmd.ExecuteNonQuery()>0; }
    public bool Eliminar(int id)
    {
        using var c=Abrir(); using var cmd=new SqlCommand("DELETE FROM Producto WHERE IdProducto=@id AND NOT EXISTS (SELECT 1 FROM DetalleVenta WHERE IdProducto=@id)",c); Param(cmd,"@id",SqlDbType.Int,id);
        try { return cmd.ExecuteNonQuery()>0; } catch(SqlException e) when(e.Number==547) { return false; }
    }
    public int AjustarPrecios(int idCategoria,decimal porcentaje)
    { using var c=Abrir(); using var cmd=new SqlCommand("UPDATE Producto SET Precio=ROUND(Precio*(1+@pct/100.0),2) WHERE IdCategoria=@id",c); Param(cmd,"@pct",SqlDbType.Decimal,porcentaje); Param(cmd,"@id",SqlDbType.Int,idCategoria); return cmd.ExecuteNonQuery(); }
    public List<ReporteCategoria> ReporteVentasPorCategoria(DateTime desde,DateTime hasta)
    {
        using var c=Abrir(); using var cmd=new SqlCommand("SELECT c.Nombre,SUM(d.Cantidad),SUM(d.Cantidad*d.PrecioUnitario) FROM DetalleVenta d JOIN Venta v ON d.IdVenta=v.IdVenta JOIN Producto p ON d.IdProducto=p.IdProducto JOIN Categoria c ON p.IdCategoria=c.IdCategoria WHERE v.Fecha>=@desde AND v.Fecha<@hasta GROUP BY c.Nombre ORDER BY c.Nombre",c); Param(cmd,"@desde",SqlDbType.DateTime2,desde); Param(cmd,"@hasta",SqlDbType.DateTime2,hasta); using var r=cmd.ExecuteReader(); var l=new List<ReporteCategoria>(); while(r.Read()) l.Add(new(){Categoria=r.GetString(0),UnidadesVendidas=r.GetInt32(1),TotalVendido=r.GetDecimal(2)}); return l;
    }
}
