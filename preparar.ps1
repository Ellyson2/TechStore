$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
function Run-Dotnet { & dotnet @args; if ($LASTEXITCODE -ne 0) { throw "dotnet fallo: $args" } }
if (-not $env:TECHSTORE_CONNECTION) { $env:TECHSTORE_CONNECTION = 'Server=(localdb)\MSSQLLocalDB;Integrated Security=True;TrustServerCertificate=True' }
$ado = 'TechStore.Consola/TechStore.Consola.csproj'
$df = 'TechStore.DatabaseFirst/TechStore.DatabaseFirst.csproj'
Run-Dotnet tool restore
Run-Dotnet restore $ado
Run-Dotnet restore $df
Run-Dotnet run --project $ado -c Release -- --init-ado
if (-not (Test-Path 'TechStore.Consola/Migrations/*_Inicial.cs')) { Run-Dotnet ef migrations add Inicial --project $ado --startup-project $ado --output-dir Migrations }
Run-Dotnet ef database update --project $ado --startup-project $ado
# ATENCION: --seed-ef reemplaza los datos de prueba de TechStoreDB_EF.
Run-Dotnet run --project $ado -c Release -- --seed-ef
# Configurar el catalogo sin duplicar Database/Initial Catalog en la cadena.
$b = New-Object System.Data.SqlClient.SqlConnectionStringBuilder $env:TECHSTORE_CONNECTION
$b.InitialCatalog = 'TechStoreDB'
Run-Dotnet ef dbcontext scaffold $b.ConnectionString Microsoft.EntityFrameworkCore.SqlServer --project $df --startup-project $df --output-dir Models --context TechStoreDbContext --namespace TechStore.DatabaseFirst.Models --context-namespace TechStore.DatabaseFirst.Models --no-onconfiguring --use-database-names --no-pluralize --force
Run-Dotnet build $ado -c Release
Run-Dotnet run --project $df -c Release
