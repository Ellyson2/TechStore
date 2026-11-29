using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Data.SqlClient;
namespace TechStore;
public static class Config
{
    public static string Cadena(string db) => new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("TECHSTORE_CONNECTION") ?? @"Server=(localdb)\MSSQLLocalDB;Integrated Security=True;TrustServerCertificate=True") { InitialCatalog=db }.ConnectionString;
}
public class TechStoreContext(string cadena) : DbContext
{
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<DetalleVenta> Detalles => Set<DetalleVenta>();
    protected override void OnConfiguring(DbContextOptionsBuilder options) => options.UseSqlServer(cadena);
    protected override void OnModelCreating(ModelBuilder m)
    {
        var c=m.Entity<Categoria>(); c.ToTable("Categoria"); c.HasKey(x=>x.IdCategoria); c.Property(x=>x.Nombre).HasMaxLength(100); c.HasIndex(x=>x.Nombre).IsUnique();
        var p=m.Entity<Producto>(); p.ToTable("Producto", t=> { t.HasCheckConstraint("CK_Producto_Precio","Precio > 0"); t.HasCheckConstraint("CK_Producto_Stock","Stock >= 0"); }); p.HasKey(x=>x.IdProducto); p.Property(x=>x.Codigo).HasMaxLength(30); p.Property(x=>x.Nombre).HasMaxLength(150); p.Property(x=>x.Precio).HasPrecision(18,2); p.HasIndex(x=>x.Codigo).IsUnique(); p.HasOne<Categoria>().WithMany().HasForeignKey(x=>x.IdCategoria).OnDelete(DeleteBehavior.NoAction);
        var cl=m.Entity<Cliente>(); cl.ToTable("Cliente"); cl.HasKey(x=>x.IdCliente); cl.Property(x=>x.Cedula).HasMaxLength(20); cl.Property(x=>x.Nombre).HasMaxLength(150); cl.Property(x=>x.Email).HasMaxLength(150); cl.HasIndex(x=>x.Cedula).IsUnique(); cl.HasIndex(x=>x.Email).IsUnique();
        var v=m.Entity<Venta>(); v.ToTable("Venta",t=>t.HasCheckConstraint("CK_Venta_Total","Total >= 0")); v.HasKey(x=>x.IdVenta); v.Property(x=>x.Fecha).HasDefaultValueSql("GETDATE()"); v.Property(x=>x.Total).HasPrecision(18,2); v.HasOne<Cliente>().WithMany().HasForeignKey(x=>x.IdCliente).OnDelete(DeleteBehavior.NoAction);
        var d=m.Entity<DetalleVenta>(); d.ToTable("DetalleVenta",t=> { t.HasCheckConstraint("CK_Detalle_Cantidad","Cantidad > 0"); t.HasCheckConstraint("CK_Detalle_Precio","PrecioUnitario > 0"); }); d.HasKey(x=>x.IdDetalle); d.Property(x=>x.PrecioUnitario).HasPrecision(18,2); d.HasOne<Venta>().WithMany().HasForeignKey(x=>x.IdVenta).OnDelete(DeleteBehavior.NoAction); d.HasOne<Producto>().WithMany().HasForeignKey(x=>x.IdProducto).OnDelete(DeleteBehavior.NoAction);
    }
}
public class ContextFactory : IDesignTimeDbContextFactory<TechStoreContext>
{ public TechStoreContext CreateDbContext(string[] args) => new(Config.Cadena("TechStoreDB_EF")); }
