@echo off
MSBuild.exe "%~dp0BimNinja.SheetExporter.sln" /p:Configuration=Release /p:Platform="x64" /restore
if errorlevel 1 (
    dotnet build "%~dp0BimNinja.SheetExporter.sln" -c Release
)
pause
