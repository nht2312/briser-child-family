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
echo "[1/3] Building Briser.Service..."
dotnet publish "src/Briser.Service/Briser.Service.csproj" -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "$OUT_DIR/Service"

echo ""
echo "[2/3] Building Briser.UI..."
dotnet publish "src/Briser.UI/Briser.UI.csproj" -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "$OUT_DIR/UI"

echo ""
echo "[3/3] Building Briser.Watchdog..."
dotnet publish "src/Briser.Watchdog/Briser.Watchdog.csproj" -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "$OUT_DIR/Watchdog"

echo ""
echo "[4/4] Copying Installer Script..."
cp install.bat "$OUT_DIR/"

echo ""
echo "[5/5] Creating ZIP Package..."
zip -r "BriserMonitor_Setup.zip" "$OUT_DIR"

echo ""
echo "=========================================="
echo "Build Complete!"
echo "Package: BriserMonitor_Setup.zip"
echo "Output: $OUT_DIR"
echo "=========================================="
