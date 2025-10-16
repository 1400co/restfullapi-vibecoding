# Script para compilar y ejecutar la solución DummyApiRest

Write-Host "======================================" -ForegroundColor Cyan
Write-Host " DummyApiRest - Build & Run" -ForegroundColor Cyan
Write-Host "======================================" -ForegroundColor Cyan
Write-Host ""

# Compilar la solución
Write-Host "Compilando la solución..." -ForegroundColor Yellow
dotnet build
if ($LASTEXITCODE -ne 0) {
    Write-Host "Error al compilar la solución" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "Compilación exitosa!" -ForegroundColor Green
Write-Host ""

# Preguntar si desea ejecutar la API
$response = Read-Host "¿Desea ejecutar la API? (S/N)"
if ($response -eq 'S' -or $response -eq 's') {
    Write-Host ""
    Write-Host "Iniciando la API..." -ForegroundColor Yellow
    Set-Location Api
    dotnet run
}

