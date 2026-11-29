# Parte F: cambio de esquema Marca

1. Antes de cambiar nada, ejecuta las pruebas base y guarda resultados. Haz commit del estado inicial, incluidas las migraciones y el scaffolding generados: `git add .` y `git commit -m "Version inicial TechStore"`.
2. Inicia cronómetro y revisa `Marca.patch`. Desde la raíz: `git apply --check cambio-marca/Marca.patch` y `git apply cambio-marca/Marca.patch`.
3. Ejecuta `cambio-marca/Marca.sql` en SSMS sobre el mismo servidor. No ejecutar sobre `TechStoreDB_EF`: esta se actualiza con migraciones.
4. En PowerShell: `dotnet ef migrations add AgregarMarca --project TechStore.Consola --startup-project TechStore.Consola --output-dir Migrations` y `dotnet ef database update --project TechStore.Consola --startup-project TechStore.Consola`.
5. Ejecuta el menú en Release y agrega/actualiza/busca un producto con marca en ambos modos. Registra tiempo y errores reales. `git diff --stat` y `git diff --numstat` muestran líneas agregadas y eliminadas de archivos existentes; `git add -N TechStore.Consola/Migrations` incluye los archivos nuevos de migración en la comparación. Captura salida y anota cambios comunes (modelo, menú), específicos ADO (SQL, repositorio) y específicos EF (migraciones). El repositorio EF no requiere cambios manuales por Marca.
6. Opcional: vuelve a generar el modelo Database First con el comando scaffold del README, sin volver a sembrar la base EF. Haz commit final. No cuentes archivos generados junto con código manual sin distinguirlos.

No aplicar el parche antes de crear la migración Inicial: perderías la evidencia del cambio de esquema. Las mediciones del informe principal son anteriores a Marca; si repites, identifica la versión del esquema.
