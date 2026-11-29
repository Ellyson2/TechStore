# TechStore | ADO.NET vs. Entity Framework Core

Práctica académica de inventario y ventas. C# / .NET 8 / SQL Server. El código es una base de trabajo que debes revisar, ejecutar y poder explicar. Las cifras experimentales se obtienen en tu equipo; no se proporcionan datos inventados.

## 1. Requisitos

- Windows, .NET SDK 8 (o superior con runtime .NET 8), SQL Server Express / Developer o LocalDB, SSMS opcional, Git y VS Code. Internet para restaurar NuGet.
- Permisos para crear bases de datos locales. Usa un servidor exclusivamente de pruebas; las cargas eliminan filas de las tablas de prueba. No uses una base real.

## 2. Preparación desde PowerShell en VS Code

Abre la carpeta `TechStore` (donde está este README). Comprueba `dotnet --list-sdks` y `dotnet --list-runtimes`. La configuración predeterminada usa LocalDB. Si tienes SQL Server Express, por ejemplo, usa:

```powershell
$env:TECHSTORE_CONNECTION = 'Server=localhost\SQLEXPRESS;Integrated Security=True;TrustServerCertificate=True'
```

Para una instancia predeterminada de SQL Server, usa `Server=localhost`. No publiques contraseñas. Después:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\preparar.ps1
```

El script restaura paquetes y la herramienta `dotnet-ef` 8.0.11, crea TechStoreDB con el esquema T-SQL, carga 50,000 productos, 5 categorías, 100 clientes, 1,000 ventas y 1,000 detalles, genera la migración `Inicial` desde el modelo (Code First), crea TechStoreDB_EF, carga los mismos datos y genera las clases Database First desde TechStoreDB. Por último compila y ejecuta la consulta Database First. Conserva las carpetas `Migrations` y `Models` generadas, y súbelas al repositorio.

El script vuelve a cargar TechStoreDB_EF si se ejecuta de nuevo. No lo repitas después de añadir ventas sin respaldo. Si prefieres SSMS, ejecuta `TechStoreDB.sql` una sola vez en una base nueva; el script se detiene si Producto ya existe. La preparación detecta la base SQL ya creada y no vuelve a sembrarla.

### Comandos equivalentes manuales

```powershell
dotnet tool restore
dotnet run --project TechStore.Consola -c Release -- --init-ado
dotnet ef migrations add Inicial --project TechStore.Consola --startup-project TechStore.Consola --output-dir Migrations
dotnet ef database update --project TechStore.Consola --startup-project TechStore.Consola
dotnet run --project TechStore.Consola -c Release -- --seed-ef
```

Database First mediante CLI (`Scaffold-DbContext` es el equivalente en la consola NuGet de Visual Studio):

```powershell
$b = New-Object System.Data.SqlClient.SqlConnectionStringBuilder $env:TECHSTORE_CONNECTION
$b.InitialCatalog = 'TechStoreDB'
dotnet ef dbcontext scaffold $b.ConnectionString Microsoft.EntityFrameworkCore.SqlServer --project TechStore.DatabaseFirst --startup-project TechStore.DatabaseFirst --output-dir Models --context TechStoreDbContext --namespace TechStore.DatabaseFirst.Models --context-namespace TechStore.DatabaseFirst.Models --no-onconfiguring --use-database-names --no-pluralize --force
dotnet run --project TechStore.DatabaseFirst -c Release
```

Si ejecutas los comandos manuales, establece TECHSTORE_CONNECTION antes del scaffold, incluso si usas LocalDB.

## 3. Ejecutar y demostrar

```powershell
dotnet run --project TechStore.Consola -c Release
```

Usa la opción 12 para alternar tecnologías. Opción 2: ID 1; opción 3: texto `Producto 1`, categoría 1. Opción 6: ID 1, debe impedir eliminarlo por tener ventas. Opción 9: cliente 1, tres productos IDs 1, 2 y 3, cantidad 1 cada uno. Opción 10: fuerza el fallo del segundo producto y comprueba el rollback de la cabecera, los detalles y los stocks. Repite en ambos modos. Opción 8: rango 2025-01-01 a 2026-01-01. Opción 13: SQL real generado por EF.

## 4. Pruebas de rendimiento

```powershell
dotnet run --project TechStore.Consola -c Release -- --benchmark
```

También desde el menú (opción 11). Usa la misma base física `TechStoreDB_Bench` para ambos repositorios, creada con el mismo esquema y datos de TechStoreDB. Así no altera los datos de demostración. La carga se hace fuera del cronómetro; lectura con 1,000/10,000/50,000 filas reales, demás escenarios con 50,000; cinco repeticiones, se excluye R1; IDs reproducibles (semilla 2026); los escenarios de escritura restauran todos los datos antes de cada repetición. Cada método abre una conexión/contexto por operación; esta decisión incluye su costo en ambos casos. No se limpian las cachés de SQL Server; el orden de ejecución es fijo. Las mediciones son secuenciales, no una prueba de concurrencia. Ejecutar sin depurador y sin aplicaciones pesadas. Puede tardar por las reinicializaciones y las escrituras.

Resultados: `evidencias/rendimiento.csv` (incluye cinco tiempos y promedio), `grafico-rendimiento.svg`, `sql-reporte-ef.txt`, `entorno.txt`. Si se interrumpe una prueba, el CSV puede estar incompleto; deben existir 22 filas de resultados (sin encabezado). Conserva la captura de la tabla completa. El gráfico usa escala común; las consultas cortas pueden verse pequeñas. Complementa con tablas de tiempos.

## 5. Métricas de desarrollo y Marca

Ejecuta `powershell -NoProfile -ExecutionPolicy Bypass -File .\metricas.ps1` para obtener líneas físicas no vacías de repositorios, sin comentarios de línea completa. Registra tiempo real de revisión, adaptación, implementación y pruebas; no atribuyas a ti el tiempo de generación automática. Registra errores que tú observes, no supuestos. Completa `evidencias/metricas-desarrollo.csv`. Sigue `cambio-marca/README.md` después de obtener los datos base. El parche agrega Marca a la entidad compartida, mapeo y SQL ADO, menú y esquema inicial; EF la detecta y genera una migración. Cuenta código común por separado.

## 6. Evidencias y publicación

Capturas reales: SSMS (conteos y restricciones), menú y CRUD en ambos modos, rollback en ambos, migraciones, scaffolding y consulta, tabla de rendimiento y prueba Marca. Guarda PNG en `evidencias/`. Completa el informe editable con CSV, gráfico, SQL generado, equipo y conclusión propia; exporta a PDF (5–10 páginas).

```powershell
git init
git add .
git commit -m "Implementacion inicial TechStore"
```

Crea un repositorio público vacío en GitHub (sin README). Luego reemplaza USUARIO y ejecuta:

```powershell
git branch -M main
git remote add origin https://github.com/USUARIO/TechStore.git
git push -u origin main
```

Haz commits adicionales tras pruebas, cambio de esquema y cierre del informe. No subas secretos, bin/obj ni contraseñas. Entrega la URL real de GitHub, el SQL, el informe PDF y las capturas.

## 7. Fuentes y alcance

- Material docente adjunto: *TechStore: ADO.NET vs. EF Core*, partes A–H; *ADO.NET vs. Entity Framework*, guía conceptual.
- Microsoft Learn: https://learn.microsoft.com/dotnet/framework/data/adonet/ ; https://learn.microsoft.com/ef/core/ ; https://learn.microsoft.com/ef/core/managing-schemas/migrations/ ; https://learn.microsoft.com/ef/core/managing-schemas/scaffolding/ ; https://learn.microsoft.com/ef/core/saving/execute-insert-update-delete
- Model First es opcional (+5); se explica en el informe, no se implementa EF6/EDMX. No se incluye inserción en bloque (extra). El código requiere validación en SQL Server y .NET; no fue ejecutado en un servidor real durante su preparación.
