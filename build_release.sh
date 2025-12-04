#!/bin/bash
echo "=========================================="
echo "Building Briser System (Single File EXE) for Windows"
echo "=========================================="

# Define Output Directory
OUT_DIR="./publish"

# Add dotnet to PATH (common macOS location)
export PATH=$PATH:/usr/local/share/dotnet

# Clean previous build
if [ -d "$OUT_DIR" ]; then
    rm -rf "$OUT_DIR"
fi
mkdir "$OUT_DIR"

echo ""
echo "[1/4] Building Briser.Service..."
dotnet publish "src/Briser.Service/Briser.Service.csproj" -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "$OUT_DIR/Service"

echo ""
echo "[2/4] Building Briser.UI..."
dotnet publish "src/Briser.UI/Briser.UI.csproj" -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "$OUT_DIR/UI"

echo ""
echo "[3/4] Building Briser.Watchdog..."
dotnet publish "src/Briser.Watchdog/Briser.Watchdog.csproj" -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "$OUT_DIR/Watchdog"

echo ""
echo "[4/4] Creating ZIP Package..."
zip -r "BriserMonitor_Portable.zip" "$OUT_DIR"

echo ""
echo "=========================================="
echo "Build Complete!"
echo ""
echo "Portable Package: BriserMonitor_Portable.zip"
echo "Output Directory: $OUT_DIR"
echo ""
echo "=========================================="
echo "TO CREATE INSTALLER (on Windows):"
echo "1. Install Inno Setup: https://jrsoftware.org/isdl.php"
echo "2. Open 'installer.iss' with Inno Setup Compiler"
echo "3. Press Ctrl+F9 to compile"
echo "4. Output: installer_output/BriserSetup.exe"
echo "=========================================="
