#if SCAFFOLDED
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using TechStore.DatabaseFirst.Models;
var cadena=new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("TECHSTORE_CONNECTION")??@"Server=(localdb)\MSSQLLocalDB;Integrated Security=True;TrustServerCertificate=True"){InitialCatalog="TechStoreDB"}.ConnectionString;
var options=new DbContextOptionsBuilder<TechStoreDbContext>().UseSqlServer(cadena).Options;
using var db=new TechStoreDbContext(options);
var productos=db.Set<Producto>().AsNoTracking();
Console.WriteLine($"Database First: {productos.Count()} productos");
foreach(var p in productos.OrderBy(x=>x.IdProducto).Take(5)) Console.WriteLine($"{p.IdProducto} | {p.Nombre} | {p.Precio:N2}");
#else
Console.WriteLine("Ejecuta primero preparar.ps1 para generar Models mediante scaffolding.");
#endif
