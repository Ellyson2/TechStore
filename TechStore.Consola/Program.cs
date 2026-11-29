using TechStore;
using System.Globalization;
using Microsoft.Data.SqlClient;
using System.Text;
Console.OutputEncoding=Encoding.UTF8;
if(args.Contains("--init-ado")){Preparacion.CrearSql("TechStoreDB"); Console.WriteLine("TechStoreDB preparada."); return;}
if(args.Contains("--seed-ef")){Preparacion.Cargar(Config.Cadena("TechStoreDB_EF"),50000); Console.WriteLine("TechStoreDB_EF: 50000 productos cargados."); return;}
if(args.Contains("--benchmark")){Benchmark.Ejecutar(); return;}
string modo="ADO.NET";
string baseDatos="TechStoreDB";
IProductoRepositorio p=new ProductoRepositorioAdo(Config.Cadena(baseDatos)); IVentaRepositorio v=new VentaRepositorioAdo(Config.Cadena(baseDatos));
while(true)
{
    Console.WriteLine($"\n========== TECHSTORE | {modo} | {baseDatos} ==========");
    Console.WriteLine("1. Listar productos (vista de 20)\n2. Buscar por ID\n3. Buscar texto y categoria\n4. Agregar producto\n5. Actualizar producto\n6. Eliminar producto\n7. Ajustar precios\n8. Reporte ventas por categoria\n9. Registrar venta\n10. Demostrar rollback\n11. Pruebas de rendimiento\n12. Cambiar tecnologia\n13. SQL generado por EF\n0. Salir");
    Console.Write("Opcion: "); var opcion=Console.ReadLine(); if(opcion is null or "0") break;
    try
    {
        switch(opcion)
        {
            case "1": var todos=p.ObtenerTodos(); Mostrar(todos.Take(20)); Console.WriteLine($"Total: {todos.Count}"); break;
            case "2": var uno=p.ObtenerPorId(Entero("ID: ")); if(uno==null) Console.WriteLine("No encontrado"); else Mostrar(new[]{uno}); break;
            case "3": string texto=Texto("Texto: "); int cat=Entero("Categoria (0=todas): "); var encontrados=p.Buscar(texto,cat==0?null:cat); Mostrar(encontrados.Take(20)); Console.WriteLine($"Coincidencias: {encontrados.Count}"); break;
            case "4": Console.WriteLine($"ID nuevo: {p.Agregar(Datos())}"); break;
            case "5": int id=Entero("ID: "); var nuevo=Datos(); nuevo.IdProducto=id; Console.WriteLine(p.Actualizar(nuevo)?"Actualizado":"No encontrado"); break;
            case "6": Console.WriteLine(p.Eliminar(Entero("ID: "))?"Eliminado":"No eliminado: no existe o tiene ventas asociadas."); break;
            case "7": Console.WriteLine($"Filas: {p.AjustarPrecios(Entero("Categoria: "),Numero("Porcentaje: "))}"); break;
            case "8": DateTime d=Fecha("Desde (yyyy-MM-dd): "),h=Fecha("Hasta inclusive (yyyy-MM-dd): ").AddDays(1); foreach(var r in p.ReporteVentasPorCategoria(d,h)) Console.WriteLine($"{r.Categoria,-20} {r.UnidadesVendidas,8} {r.TotalVendido,12:N2}"); break;
            case "9": int cliente=Entero("Cliente: "); int n=Entero("Numero de productos: "); var items=new List<(int,int)>(); for(int i=0;i<n;i++) items.Add((Entero("ID producto: "),Entero("Cantidad: "))); Console.WriteLine($"Venta registrada: {v.RegistrarVenta(cliente,items)}"); break;
            case "10":
                string cadena=Config.Cadena(baseDatos); var antes=p.ObtenerPorId(1)??throw new Exception("Falta producto 1"); var segundo=p.ObtenerPorId(2)??throw new Exception("Falta producto 2"); if(antes.Stock<1) throw new Exception("Producto 1 sin stock; use datos iniciales");
                var ventas=Preparacion.Escalar(cadena,"SELECT COUNT(*) FROM Venta"); var detalles=Preparacion.Escalar(cadena,"SELECT COUNT(*) FROM DetalleVenta");
                try { v.RegistrarVenta(1,new(){(1,1),(2,checked(segundo.Stock+1))}); throw new Exception("ERROR: la venta se confirmo indebidamente"); } catch(InvalidOperationException e){Console.WriteLine("Rollback: "+e.Message);}
                var despues=p.ObtenerPorId(1)!; var despues2=p.ObtenerPorId(2)!; var ventas2=Preparacion.Escalar(cadena,"SELECT COUNT(*) FROM Venta"); var detalles2=Preparacion.Escalar(cadena,"SELECT COUNT(*) FROM DetalleVenta");
                Console.WriteLine($"Stock 1: {antes.Stock} -> {despues.Stock}; Stock 2: {segundo.Stock} -> {despues2.Stock}\nVentas: {ventas} -> {ventas2}; Detalles: {detalles} -> {detalles2}");
                Console.WriteLine(antes.Stock==despues.Stock && segundo.Stock==despues2.Stock && Equals(ventas,ventas2) && Equals(detalles,detalles2)?"ROLLBACK VERIFICADO":"ERROR DE INTEGRIDAD"); break;
            case "11": Benchmark.Ejecutar(); break;
            case "12": modo=modo=="ADO.NET"?"EF Core":"ADO.NET"; baseDatos=modo=="ADO.NET"?"TechStoreDB":"TechStoreDB_EF"; string cs=Config.Cadena(baseDatos); p=modo=="ADO.NET"?new ProductoRepositorioAdo(cs):new ProductoRepositorioEf(cs); v=modo=="ADO.NET"?new VentaRepositorioAdo(cs):new VentaRepositorioEf(cs); break;
            case "13": Console.WriteLine(new ProductoRepositorioEf(Config.Cadena("TechStoreDB_EF")).SqlReporte(new(2025,1,1),new(2026,1,2))); break;
            default: Console.WriteLine("Opcion invalida"); break;
        }
    }
    catch(Exception e){Console.WriteLine("Error: "+e.GetBaseException().Message);}
}
static string Texto(string mensaje){Console.Write(mensaje);return Console.ReadLine()??"";}
static int Entero(string mensaje)=>int.Parse(Texto(mensaje),CultureInfo.InvariantCulture);
static decimal Numero(string mensaje)=>decimal.Parse(Texto(mensaje),CultureInfo.InvariantCulture);
static DateTime Fecha(string mensaje)=>DateTime.ParseExact(Texto(mensaje),"yyyy-MM-dd",CultureInfo.InvariantCulture);
static Producto Datos()=>new(){Codigo=Texto("Codigo: "),Nombre=Texto("Nombre: "),Marca=Texto("Marca: "),Precio=Numero("Precio (punto decimal): "),Stock=Entero("Stock: "),IdCategoria=Entero("Categoria (1-5): ")};
static void Mostrar(IEnumerable<Producto> lista){foreach(var x in lista) Console.WriteLine($"{x.IdProducto,7} {x.Codigo,-12} {x.Nombre,-25} {x.Precio,10:N2} Stock {x.Stock,5} Cat {x.IdCategoria} | Marca {x.Marca}");}
