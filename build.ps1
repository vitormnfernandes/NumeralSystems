
# ============================================================
# NumeralSystems - Build Script
# Version: 1.1.0
# ============================================================

$ErrorActionPreference = "Stop"

$Project = Join-Path $PSScriptRoot "NumeralSystems\NumeralSystems.csproj"

Write-Host ""
Write-Host "NumeralSystems - Release Build"
Write-Host "========================================"

dotnet build $Project -c Release

if ($LASTEXITCODE -ne 0) {
    Write-Error "Build failed."
    exit 1
}

Write-Host ""
Write-Host "Build completed successfully."
