param([string]$OutputDir = "libs")
New-Item -ItemType Directory -Force -Path $OutputDir | Out-Null
$paths = @("C:\Program Files\Autodesk\Revit 2024","C:\Program Files\Autodesk\Revit 2023","C:\Program Files\Autodesk\Revit 2022")
foreach ($p in $paths) {
  if (Test-Path $p) {
    Copy-Item "$p\RevitAPI.dll" "$OutputDir\RevitAPI.dll" -Force -ErrorAction SilentlyContinue
    Copy-Item "$p\RevitAPIUI.dll" "$OutputDir\RevitAPIUI.dll" -Force -ErrorAction SilentlyContinue
    break
  }
}
if (-not (Test-Path "$OutputDir\RevitAPI.dll")) {
  Write-Host "ERROR: RevitAPI.dll not found." -ForegroundColor Red
  exit 1
}
