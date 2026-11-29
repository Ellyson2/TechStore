using Microsoft.Data.SqlClient;
using System.Data;
namespace TechStore;
public static class Preparacion
{
    private static string Script(string nombre)=>File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"sql",nombre));
    public static object Escalar(string cadena,string sql)
    { using var c=new SqlConnection(cadena); c.Open(); using var cmd=new SqlCommand(sql,c); return cmd.ExecuteScalar()!; }
    public static void CrearSql(string nombre)
    {
        if(nombre!="TechStoreDB" && nombre!="TechStoreDB_Bench") throw new ArgumentException("Base no permitida");
        using var c=new SqlConnection(Config.Cadena("master")); c.Open();
        using var existe=new SqlCommand("SELECT DB_ID(@nombre)",c); existe.Parameters.Add("@nombre",SqlDbType.NVarChar,128).Value=nombre;
        if(existe.ExecuteScalar() is DBNull) { using var cmd=new SqlCommand(nombre=="TechStoreDB"?"CREATE DATABASE TechStoreDB":"CREATE DATABASE TechStoreDB_Bench",c); cmd.ExecuteNonQuery(); }
        string cadena=Config.Cadena(nombre);
        if(Escalar(cadena,"SELECT OBJECT_ID('dbo.Producto')") is DBNull)
        { using var local=new SqlConnection(cadena); local.Open(); using var cmd=new SqlCommand(Script("Esquema.sql"),local); cmd.ExecuteNonQuery(); Cargar(cadena,50000); }
    }
    public static void Cargar(string cadena,int volumen)
    {
        if(volumen is <1000 or >100000) throw new ArgumentOutOfRangeException(nameof(volumen));
        var b=new SqlConnectionStringBuilder(cadena); if(b.InitialCatalog is not ("TechStoreDB" or "TechStoreDB_EF" or "TechStoreDB_Bench")) throw new InvalidOperationException("Base no permitida");
        using var c=new SqlConnection(cadena); c.Open(); using var cmd=new SqlCommand(Script("Carga.sql"),c); cmd.CommandTimeout=180; cmd.Parameters.Add("@volumen",SqlDbType.Int).Value=volumen; cmd.ExecuteNonQuery();
    }
}
