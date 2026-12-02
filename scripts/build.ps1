
# ============================================================
# NumeralSystems - Build Script
# Version: 1.1.1
# ============================================================
# Run with: .\scripts\build.ps1


$ErrorActionPreference = "Stop"

$SolutionRoot = Split-Path -Parent $PSScriptRoot
$Project = Join-Path $SolutionRoot "NumeralSystems\NumeralSystems.csproj"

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
