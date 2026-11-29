using System.Diagnostics;
using System.Globalization;
namespace TechStore;
public static class Benchmark
{
    public static void Ejecutar()
    {
        const string db="TechStoreDB_Bench"; Preparacion.CrearSql(db); string cadena=Config.Cadena(db);
        var ado=new ProductoRepositorioAdo(cadena); var ef=new ProductoRepositorioEf(cadena);
        var va=new VentaRepositorioAdo(cadena); var ve=new VentaRepositorioEf(cadena);
        string carpeta=Path.GetFullPath("evidencias"); Directory.CreateDirectory(carpeta);
        var puntos=new List<(string Etiqueta,double Ms)>();
        var csv=new List<string>{"Escenario,Volumen,Tecnologia,R1_ms,R2_ms,R3_ms,R4_ms,R5_ms,Promedio_ms"};
        string F(double v)=>v.ToString("F4",CultureInfo.InvariantCulture);
        Console.WriteLine($"{"Escenario",-25} {"Volumen",8} {"Tecnologia",-20} {"Promedio ms",14}");
        void Medir(string escenario,int volumen,string tecnologia,Action accion,bool escritura=false)
        {
            var tiempos=new double[5];
            for(int i=0;i<5;i++)
            {
                if(escritura) Preparacion.Cargar(cadena,volumen);
                var reloj=Stopwatch.StartNew(); accion(); reloj.Stop(); tiempos[i]=reloj.Elapsed.TotalMilliseconds;
            }
            double promedio=tiempos.Skip(1).Average();
            puntos.Add(($"{escenario} {volumen} | {tecnologia}",promedio));
            Console.WriteLine($"{escenario,-25} {volumen,8} {tecnologia,-20} {promedio,14:F3}");
            csv.Add(string.Join(",",new[]{escenario,volumen.ToString(),tecnologia}.Concat(tiempos.Select(F)).Append(F(promedio))));
            File.WriteAllLines(Path.Combine(carpeta,"rendimiento.csv"),csv);
        }
        foreach(int n in new[]{1000,10000,50000})
        {
            Preparacion.Cargar(cadena,n);
            Medir("Leer todos",n,"ADO.NET",()=>{if(ado.ObtenerTodos().Count!=n) throw new Exception("Volumen incorrecto");});
            Medir("Leer todos",n,"EF sin tracking",()=>{if(ef.Leer(false).Count!=n) throw new Exception("Volumen incorrecto");});
            Medir("Leer todos",n,"EF con tracking",()=>{if(ef.Leer(true).Count!=n) throw new Exception("Volumen incorrecto");});
        }
        const int N=50000;
        int[] ids=Enumerable.Range(0,1000).Select(_=>0).ToArray(); var random=new Random(2026); for(int i=0;i<ids.Length;i++) ids[i]=random.Next(1,N+1);
        var filtros=Enumerable.Range(0,100).Select(i=>(Texto:$"Producto {i%10+1}",Categoria:i%5+1)).ToArray();
        DateTime desde=new(2025,1,1),hasta=new(2026,1,2);
        foreach(var (nombre,p,v) in new (string,IProductoRepositorio,IVentaRepositorio)[]{("ADO.NET",ado,va),("EF Core",ef,ve)})
        {
            Preparacion.Cargar(cadena,N);
            Medir("Buscar por ID",N,nombre,()=>{foreach(int id in ids) if(p.ObtenerPorId(id)==null) throw new Exception("ID no encontrado");});
            Medir("Filtros",N,nombre,()=>{foreach(var f in filtros) p.Buscar(f.Texto,f.Categoria);});
            Medir("Insertar 1000",N,nombre,()=>{for(int i=1;i<=1000;i++) p.Agregar(new(){Codigo=$"BENCH{i:D6}",Nombre=$"Prueba {i}",Precio=500,Stock=100,IdCategoria=1});},true);
            Medir("Ajustar precios",N,nombre=="EF Core"?"EF ExecuteUpdate":nombre,()=>p.AjustarPrecios(1,5m),true);
            if(p is ProductoRepositorioEf er) Medir("Ajustar precios",N,"EF entidades",()=>er.AjustarConEntidades(1,5m),true);
            Preparacion.Cargar(cadena,N);
            Medir("Reporte",N,nombre,()=>p.ReporteVentasPorCategoria(desde,hasta));
            Medir("100 ventas x 3",N,nombre,()=>{for(int i=0;i<100;i++) v.RegistrarVenta(i+1,new(){(i*3+1,1),(i*3+2,1),(i*3+3,1)});},true);
        }
        Grafico(puntos,Path.Combine(carpeta,"grafico-rendimiento.svg"));
        File.WriteAllText(Path.Combine(carpeta,"sql-reporte-ef.txt"),ef.SqlReporte(desde,hasta));
        File.WriteAllText(Path.Combine(carpeta,"entorno.txt"),$"Fecha: {DateTime.Now:O}\n.NET: {Environment.Version}\nSO: {Environment.OSVersion}\nCPU logicas: {Environment.ProcessorCount}\nCPU: {Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER")}\nSQL Server: {Preparacion.Escalar(cadena,"SELECT @@VERSION")}\nCompletar RAM y modelo exacto del procesador manualmente.\n");
        Preparacion.Cargar(cadena,N);
        Console.WriteLine($"Resultados guardados en {carpeta}");
    }
    private static void Grafico(List<(string Etiqueta,double Ms)> puntos,string ruta)
    {
        var sb=new System.Text.StringBuilder(); int alto=80+30*puntos.Count;
        sb.AppendLine($"<svg xmlns='http://www.w3.org/2000/svg' width='1100' height='{alto}' viewBox='0 0 1100 {alto}'>");
        sb.AppendLine($"<rect width='1100' height='{alto}' fill='white'/><text x='25' y='30' font-family='Arial' font-size='20' font-weight='bold'>TechStore: promedio de cuatro mediciones (ms)</text>");
        double max=Math.Max(1,puntos.Max(x=>x.Ms));
        for(int i=0;i<puntos.Count;i++)
        {
            var p=puntos[i]; int y=55+i*30; string ancho=(p.Ms/max*560).ToString("F2",CultureInfo.InvariantCulture); string valor=p.Ms.ToString("F3",CultureInfo.InvariantCulture); string color=p.Etiqueta.Contains("ADO.NET")?"#2865a0":"#277d58";
            sb.AppendLine($"<text x='20' y='{y+15}' font-family='Arial' font-size='13'>{System.Security.SecurityElement.Escape(p.Etiqueta)}</text><rect x='365' y='{y}' width='{ancho}' height='19' fill='{color}'/><text x='{(365+p.Ms/max*560).ToString("F0",CultureInfo.InvariantCulture)}' y='{y+15}' dx='7' font-family='Arial' font-size='12'>{valor}</text>");
        }
        sb.AppendLine("</svg>"); File.WriteAllText(ruta,sb.ToString());
    }
}
