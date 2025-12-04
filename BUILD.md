# Briser Family Monitor - Build & Installation Guide

## 📋 Requirements

### For Building
- **.NET 8 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
- **macOS** or **Windows** or **Linux**

### For Creating Installer
- **Windows** (required for Inno Setup)
- **Inno Setup 6** - [Download](https://jrsoftware.org/isdl.php)

### For End Users
- **Windows 10/11** (64-bit)
- **.NET 8 Desktop Runtime** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0/runtime)

---

## 🔨 Build Instructions

### Option 1: Build on macOS/Linux

```bash
# Clone or navigate to project
cd Briser-Child-Family

# Make script executable (first time only)
chmod +x build_release.sh

# Run build
./build_release.sh
```

### Option 2: Build on Windows

```cmd
:: Navigate to project
cd Briser-Child-Family

:: Run build
build_release.bat
```

### Build Output
```
publish/
├── Service/
│   └── Briser.Service.exe    # Windows Service
├── UI/
│   └── Briser.UI.exe         # Main Application
└── Watchdog/
    └── Briser.Watchdog.exe   # Watchdog Process
```

---

## 📦 Create Installer (Windows Only)

### Step 1: Install Inno Setup
1. Download from: https://jrsoftware.org/isdl.php
2. Run installer and follow the wizard
3. Choose "Install Inno Setup Compiler"

### Step 2: Build the Project
Make sure you have run `build_release.sh` or `build_release.bat` first.

### Step 3: Compile Installer
1. Open `installer.iss` with **Inno Setup Compiler**
2. Press `Ctrl+F9` or go to **Build → Compile**
3. Wait for compilation to complete

### Step 4: Get Your Installer
```
installer_output/
└── BriserSetup.exe    # Ready to distribute!
```

---

## 🚀 Installation (End User)

### Method 1: Using Installer (Recommended)
1. Double-click `BriserSetup.exe`
2. Click **Next** through the wizard
3. Choose installation options:
   - ✅ Create Desktop Shortcut
   - ✅ Start with Windows
4. Click **Install**
5. Click **Finish**

### Method 2: Manual Installation
1. Extract the ZIP package
2. Run `install.bat` as Administrator
3. Follow on-screen instructions

---

## ⚙️ First Run Setup

1. On first launch, **Admin Setup** window appears
2. Create your **Admin Password** (remember this!)
3. Configure settings in **Admin Panel**:
   - Telegram Bot Token
   - Telegram Chat ID
   - Max Daily Usage (minutes)
   - Screenshot Interval (seconds)
4. Click **Save Settings**

---

## 🗑️ Uninstallation

### Via Control Panel
1. Open **Settings → Apps → Installed Apps**
2. Find "Briser Family Monitor"
3. Click **Uninstall**

### Via Start Menu
1. Open **Start Menu**
2. Find "Briser Family Monitor" folder
3. Click **Uninstall Briser Family Monitor**

---

## 🔧 Troubleshooting

### Build Errors

| Error | Solution |
|-------|----------|
| `dotnet not found` | Install .NET 8 SDK |
| `XML parsing error` | Check XAML files for `&` characters (use `&amp;`) |
| `Access denied` | Run terminal as Administrator |

### Installation Errors

| Error | Solution |
|-------|----------|
| `.NET Runtime not found` | Install .NET 8 Desktop Runtime |
| `Service failed to start` | Run installer as Administrator |
| `Permission denied` | Disable antivirus temporarily |

---

## 📁 File Structure

```
Briser-Child-Family/
├── src/
│   ├── Briser.Common/      # Shared utilities
│   ├── Briser.Service/     # Windows Service
│   ├── Briser.UI/          # WPF Application
│   └── Briser.Watchdog/    # Watchdog Process
├── publish/                # Build output
├── installer_output/       # Installer output
├── build_release.sh        # macOS/Linux build script
├── build_release.bat       # Windows build script
├── installer.iss           # Inno Setup script
└── BUILD.md                # This file
```

---

## 📞 Support

For issues or questions, please create an issue on GitHub.
