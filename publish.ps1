
# ============================================================
# NumeralSystems - Publish Script
# Version: 1.1.0
# Target: Windows x64
# ============================================================

$ErrorActionPreference = "Stop"

$Version = "1.1.0"
$Runtime = "win-x64"

$Project = Join-Path $PSScriptRoot "NumeralSystems\NumeralSystems.csproj"
$PublishDir = Join-Path $PSScriptRoot "publish\v$Version\$Runtime"
$ZipFile = Join-Path $PSScriptRoot "publish\NumeralSystems-v$Version-$Runtime.zip"

Write-Host ""
Write-Host "NumeralSystems - Release Publishing"
Write-Host "========================================"

# Ensure the output directory exists
New-Item -ItemType Directory -Force -Path $PublishDir | Out-Null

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
    -DestinationPath $ZipFile

Write-Host ""
Write-Host "Publication completed successfully."
Write-Host "Output directory: $PublishDir"
Write-Host "Distribution ZIP: $ZipFile"
