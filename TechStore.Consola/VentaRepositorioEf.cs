using Microsoft.EntityFrameworkCore;
using System.Data;
namespace TechStore;
public class VentaRepositorioEf(string cadena) : IVentaRepositorio
{
    public int RegistrarVenta(int idCliente,List<(int IdProducto,int Cantidad)> items)
    {
        var lista=Reglas.Validar(items); using var db=new TechStoreContext(cadena); using var tx=db.Database.BeginTransaction(IsolationLevel.ReadCommitted);
        try
        {
            var venta=new Venta{IdCliente=idCliente,Total=0}; db.Ventas.Add(venta); db.SaveChanges();
            foreach(var item in lista)
            {
                int filas=db.Productos.Where(x=>x.IdProducto==item.IdProducto && x.Stock>=item.Cantidad).ExecuteUpdate(s=>s.SetProperty(x=>x.Stock,x=>x.Stock-item.Cantidad));
                if(filas!=1) throw new InvalidOperationException($"Stock insuficiente o producto inexistente: {item.IdProducto}");
                decimal precio=db.Productos.Where(x=>x.IdProducto==item.IdProducto).Select(x=>x.Precio).Single();
                db.Detalles.Add(new(){IdVenta=venta.IdVenta,IdProducto=item.IdProducto,Cantidad=item.Cantidad,PrecioUnitario=precio}); venta.Total+=precio*item.Cantidad;
            }
            db.SaveChanges(); tx.Commit(); return venta.IdVenta;
        }
        catch { tx.Rollback(); throw; }
    }
}
