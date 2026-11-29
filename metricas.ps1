Set-Location $PSScriptRoot
$archivos = Get-ChildItem TechStore.Consola -Filter '*Repositorio*.cs'
$filas = foreach ($f in $archivos) {
    [pscustomobject]@{Archivo=$f.Name; Lineas=(@(Get-Content $f.FullName | Where-Object { $_.Trim() -ne '' -and -not $_.Trim().StartsWith('//') })).Count}
}
$filas | Format-Table -AutoSize
$filas | Export-Csv evidencias/lineas-codigo.csv -NoTypeInformation -Encoding UTF8
