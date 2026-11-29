using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
namespace TechStore;
public class ProductoRepositorioEf(string cadena) : IProductoRepositorio
{
    private TechStoreContext Db()=>new(cadena);
    public List<Producto> ObtenerTodos()=>Leer(false);
    public List<Producto> Leer(bool tracking)
    { using var db=Db(); IQueryable<Producto> q=db.Productos; if(!tracking) q=q.AsNoTracking(); return q.OrderBy(x=>x.IdProducto).ToList(); }
    public Producto? ObtenerPorId(int id) { using var db=Db(); return db.Productos.AsNoTracking().SingleOrDefault(x=>x.IdProducto==id); }
    public List<Producto> Buscar(string texto,int? idCategoria)
    { using var db=Db(); var q=db.Productos.AsNoTracking(); if(!string.IsNullOrEmpty(texto)) q=q.Where(x=>x.Nombre.Contains(texto)); if(idCategoria.HasValue) q=q.Where(x=>x.IdCategoria==idCategoria.Value); return q.OrderBy(x=>x.IdProducto).ToList(); }
    public int Agregar(Producto p) { using var db=Db(); db.Productos.Add(p); db.SaveChanges(); return p.IdProducto; }
    public bool Actualizar(Producto p) { using var db=Db(); if(!db.Productos.Any(x=>x.IdProducto==p.IdProducto)) return false; db.Productos.Update(p); try { db.SaveChanges(); return true; } catch(DbUpdateConcurrencyException){ return false; } }
    public bool Eliminar(int id)
    { using var db=Db(); if(db.Detalles.Any(x=>x.IdProducto==id)) return false; try { return db.Productos.Where(x=>x.IdProducto==id).ExecuteDelete()>0; } catch(SqlException e) when(e.Number==547){return false;} }
    public int AjustarPrecios(int idCategoria,decimal porcentaje)=>AjustarEnBloque(idCategoria,porcentaje);
    public int AjustarEnBloque(int id,decimal pct) { using var db=Db(); return db.Productos.Where(x=>x.IdCategoria==id).ExecuteUpdate(s=>s.SetProperty(x=>x.Precio,x=>Math.Round(x.Precio*(1+pct/100m),2))); }
    public int AjustarConEntidades(int id,decimal pct) { using var db=Db(); var l=db.Productos.Where(x=>x.IdCategoria==id).ToList(); foreach(var p in l) p.Precio=Math.Round(p.Precio*(1+pct/100m),2,MidpointRounding.AwayFromZero); db.SaveChanges(); return l.Count; }
    private static IQueryable<ReporteCategoria> Consulta(TechStoreContext db,DateTime desde,DateTime hasta)=>
        from d in db.Detalles join v in db.Ventas on d.IdVenta equals v.IdVenta join p in db.Productos on d.IdProducto equals p.IdProducto join c in db.Categorias on p.IdCategoria equals c.IdCategoria where v.Fecha>=desde && v.Fecha<hasta group d by c.Nombre into g orderby g.Key select new ReporteCategoria{Categoria=g.Key,UnidadesVendidas=g.Sum(x=>x.Cantidad),TotalVendido=g.Sum(x=>x.Cantidad*x.PrecioUnitario)};
    public List<ReporteCategoria> ReporteVentasPorCategoria(DateTime desde,DateTime hasta) { using var db=Db(); return Consulta(db,desde,hasta).ToList(); }
    public string SqlReporte(DateTime desde,DateTime hasta) { using var db=Db(); return Consulta(db,desde,hasta).ToQueryString(); }
}
