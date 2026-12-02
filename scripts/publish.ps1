
# ============================================================
# NumeralSystems - Publish Script
# Version: 1.1.0
# Target: Windows x64
# ============================================================
# Run with: .\scripts\publish.ps1

$ErrorActionPreference = "Stop"

$Version = "1.1.0"
$Runtime = "win-x64"

# Paths
$SolutionRoot = Split-Path -Parent $PSScriptRoot
$Project = Join-Path $SolutionRoot "NumeralSystems\NumeralSystems.csproj"
$PublishDir = Join-Path $SolutionRoot "publish\v$Version\$Runtime"
$ReleaseDir = Join-Path $SolutionRoot "releases\v$Version"
$ZipFile = Join-Path $ReleaseDir "NumeralSystems-v$Version-$Runtime.zip"

Write-Host ""
Write-Host "NumeralSystems - Release Publishing"
Write-Host "========================================"

# Create required directories
New-Item -ItemType Directory -Force -Path $PublishDir | Out-Null
New-Item -ItemType Directory -Force -Path $ReleaseDir | Out-Null

# Publish the application
dotnet publish $Project `
    -c Release `
    -r $Runtime `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:PublishTrimmed=false `
    -p:DebugType=None `
    -o $PublishDir

if ($LASTEXITCODE -ne 0) {
    Write-Error "Publication failed."
    exit 1
}

# Remove any previous ZIP file
if (Test-Path $ZipFile) {
    Remove-Item $ZipFile -Force
}

# Create distribution archive
Compress-Archive -Path "$PublishDir\*" `
    -DestinationPath $ZipFile `
    -CompressionLevel Optimal

Write-Host ""
Write-Host "Publication completed successfully."
Write-Host "Executable: $PublishDir"
Write-Host "Release ZIP: $ZipFile"
