using Microsoft.Data.SqlClient;
using System.Data;
namespace TechStore;
public class VentaRepositorioAdo(string cadena) : IVentaRepositorio
{
    public int RegistrarVenta(int idCliente,List<(int IdProducto,int Cantidad)> items)
    {
        var lista=Reglas.Validar(items); using var c=new SqlConnection(cadena); c.Open(); using var tx=c.BeginTransaction();
        SqlCommand Cmd(string sql,params (string,object)[] args) { var cmd=new SqlCommand(sql,c,tx); foreach(var (n,v) in args) { var p=cmd.Parameters.Add(n,v is decimal?SqlDbType.Decimal:SqlDbType.Int); if(v is decimal){p.Precision=18;p.Scale=2;} p.Value=v; } return cmd; }
        try
        {
            using var venta=Cmd("INSERT Venta(IdCliente,Total) OUTPUT INSERTED.IdVenta VALUES(@cliente,0)",("@cliente",idCliente)); int id=(int)venta.ExecuteScalar()!; decimal total=0;
            foreach(var item in lista)
            {
                using var descuento=Cmd("UPDATE Producto SET Stock=Stock-@cantidad OUTPUT INSERTED.Precio WHERE IdProducto=@id AND Stock>=@cantidad",("@cantidad",item.Cantidad),("@id",item.IdProducto));
                if(descuento.ExecuteScalar() is not decimal precio) throw new InvalidOperationException($"Stock insuficiente o producto inexistente: {item.IdProducto}");
                using var detalle=Cmd("INSERT DetalleVenta(IdVenta,IdProducto,Cantidad,PrecioUnitario) VALUES(@venta,@producto,@cantidad,@precio)",("@venta",id),("@producto",item.IdProducto),("@cantidad",item.Cantidad),("@precio",precio)); detalle.ExecuteNonQuery(); total+=precio*item.Cantidad;
            }
            using var cierre=Cmd("UPDATE Venta SET Total=@total WHERE IdVenta=@id",("@total",total),("@id",id)); cierre.ExecuteNonQuery(); tx.Commit(); return id;
        }
        catch { tx.Rollback(); throw; }
    }
}
