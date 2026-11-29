# TechStore | ADO.NET vs. Entity Framework Core

Práctica académica de inventario y ventas. C# / .NET 8 / SQL Server. El código es una base de trabajo que debes revisar, ejecutar y poder explicar. Las cifras experimentales se obtienen en tu equipo; no se proporcionan datos inventados.

## 1. Requisitos

- Windows, .NET SDK 8 (o superior con runtime .NET 8), SQL Server Express / Developer o LocalDB, SSMS opcional, Git y VS Code. Internet para restaurar NuGet.
- Permisos para crear bases de datos locales. Usa un servidor exclusivamente de pruebas; las cargas eliminan filas de las tablas de prueba. No uses una base real.

## 2. Preparación desde PowerShell en VS Code

Abre la raíz del repositorio. Esta versión final incluye las migraciones `Inicial` y `AgregarMarca`, los modelos Database First y la columna opcional `Marca` (nvarchar(100)). Los comandos siguientes se destinan a una instalación nueva en un servidor local de pruebas, no a reinicializar las bases usadas en la demostración.

```powershell
$env:TECHSTORE_CONNECTION = 'Server=localhost\SQLEXPRESS;Integrated Security=True;TrustServerCertificate=True'
dotnet restore
dotnet tool restore
dotnet build -c Release
```

Si el manifiesto de herramientas está bloqueado por Windows, revisa `.config/dotnet-tools.json` y, si confías en su procedencia y contiene únicamente la herramienta prevista (`dotnet-ef` 8.0.11), ejecuta `Unblock-File -Path .\.config\dotnet-tools.json` y repite `dotnet tool restore`.

### Crear y cargar las bases de prueba (instalación nueva)

```powershell
dotnet run --project TechStore.Consola -c Release -- --init-ado
dotnet ef database update --project TechStore.Consola --startup-project TechStore.Consola --connection "Server=localhost\SQLEXPRESS;Database=TechStoreDB_EF;Integrated Security=True;TrustServerCertificate=True"
dotnet run --project TechStore.Consola -c Release -- --seed-ef
```

También puedes crear TechStoreDB ejecutando `TechStoreDB.sql` en SSMS en una instalación nueva, en lugar de usar `--init-ado`. No vuelvas a crear las migraciones: ya están incluidas. No ejecutes `--seed-ef` sobre datos que quieras conservar, porque reemplaza los registros de prueba de TechStoreDB_EF. Si reutilizas una base ADO.NET anterior al cambio de esquema, comprueba primero que la columna Marca exista; si falta, aplica `cambio-marca/Marca.sql` previa copia de seguridad.

Comprueba el modelo Database First incluido:

```powershell
dotnet run --project TechStore.DatabaseFirst -c Release
```

Debe mostrar el total de productos y los primeros cinco registros. En una instalación nueva, el total esperado es 50,000.

Para regenerar el modelo (opcional; sobrescribe archivos generados):

```powershell
dotnet ef dbcontext scaffold "Server=localhost\SQLEXPRESS;Database=TechStoreDB;Integrated Security=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer --project TechStore.DatabaseFirst --startup-project TechStore.DatabaseFirst --output-dir Models --context TechStoreDbContext --namespace TechStore.DatabaseFirst.Models --context-namespace TechStore.DatabaseFirst.Models --no-onconfiguring --use-database-names --no-pluralize --force
```

No publiques contraseñas; la conexión de ejemplo usa autenticación integrada de Windows y confianza en el certificado solo para el entorno local.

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

## 5. Métricas de desarrollo y cambio de esquema

Las mediciones originales se realizaron antes de añadir Marca. El script `metricas.ps1` cuenta líneas físicas no vacías de los cuatro repositorios, excluyendo comentarios de línea completa. Los resultados base fueron 68 líneas para ADO.NET y 47 para EF Core (21 líneas menos en EF Core). No se incluye el contexto, modelos ni migraciones en ese conteo.

El cambio de esquema quedó validado mediante inserción, actualización y consulta de un producto con Marca en ambas tecnologías. En el commit inicial `ea10551` se conserva la versión anterior. El parche produjo 11 inserciones y 9 eliminaciones en cinco archivos; las migraciones y el scaffolding agregaron 266 líneas generadas automáticamente. En total: 10 archivos, 277 inserciones y 9 eliminaciones. El repositorio de productos EF no necesitó cambios manuales; el ADO sí (5 inserciones y 5 eliminaciones). No se midieron de forma sistemática los tiempos de desarrollo por tecnología; no deben confundirse con los tiempos de ejecución del benchmark.

Se observaron dos incidencias de configuración de EF Core, ambas resueltas: bloqueo del manifiesto local de herramientas y conexión a LocalDB (error 52). El archivo `cambio-marca/README.md` documenta el procedimiento histórico: no vuelvas a aplicar el parche a esta versión final.

## 6. Resultados y evidencias

Las pruebas funcionales realizadas en SQL Server Express confirmaron las operaciones CRUD, el reporte, el ajuste masivo de precios y el registro y rollback de ventas en ambos modos. Se verificaron las migraciones, Database First y el cambio de esquema. Los resultados del benchmark corresponden a la versión anterior a Marca: para reproducir exactamente esa versión, utiliza el commit inicial en un entorno de pruebas independiente. El benchmark crea y recarga su propia base `TechStoreDB_Bench`.

Los archivos de evidencia e informe documentan las ejecuciones realizadas. Los datos de tiempo del benchmark corresponden al equipo de prueba y no constituyen una garantía de rendimiento en otros entornos.

## 7. Fuentes y alcance

- Material docente adjunto: *TechStore: ADO.NET vs. EF Core*, partes A–H; *ADO.NET vs. Entity Framework*, guía conceptual.
- Microsoft Learn: https://learn.microsoft.com/dotnet/framework/data/adonet/ ; https://learn.microsoft.com/ef/core/ ; https://learn.microsoft.com/ef/core/managing-schemas/migrations/ ; https://learn.microsoft.com/ef/core/managing-schemas/scaffolding/ ; https://learn.microsoft.com/ef/core/saving/execute-insert-update-delete
- Model First es opcional (+5); se explica en el informe, no se implementa EF6/EDMX. No se incluye inserción en bloque (extra). Las capturas de la práctica documentan la validación en SQL Server Express y .NET 8 realizada por el estudiante.

## 8. Entrega académica

- Informe definitivo de 9 páginas: `informe/Informe_TechStore_Final.pdf` y versión editable `.docx`.
- Índice de capturas: `evidencias/INDICE.md`. Las capturas originales pueden contener rutas y nombres de usuario locales; revisar antes de publicar.
- Métricas finales: `evidencias/metricas-desarrollo.csv` (tiempos de desarrollo no medidos). El historial del repositorio original contiene los commits `ea10551` y `fa91b5b`.
