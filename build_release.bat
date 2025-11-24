@echo off
echo ==========================================
echo Building Briser System (Single File EXE)
echo ==========================================

set OUT_DIR=%~dp0publish
if exist "%OUT_DIR%" rmdir /s /q "%OUT_DIR%"
mkdir "%OUT_DIR%"

echo.
echo [1/3] Building Briser.Service...
dotnet publish "src\Briser.Service\Briser.Service.csproj" -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "%OUT_DIR%\Service"

echo.
echo [2/3] Building Briser.UI...
dotnet publish "src\Briser.UI\Briser.UI.csproj" -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "%OUT_DIR%\UI"

echo.
echo [3/3] Building Briser.Watchdog...
dotnet publish "src\Briser.Watchdog\Briser.Watchdog.csproj" -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "%OUT_DIR%\Watchdog"

echo.
echo ==========================================
echo Build Complete!
echo Output: %OUT_DIR%
echo ==========================================
pause
