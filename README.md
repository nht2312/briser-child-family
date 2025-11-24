# Briser Child Family - Windows Monitoring System - By [nht2312](https://github.com/nht2312)

<details>
<summary><strong>🇻🇳 Vietnamese (Tiếng Việt)</strong></summary>

Hệ thống giám sát và quản lý thời gian sử dụng máy tính trên Windows, tích hợp Telegram Bot để báo cáo và điều khiển từ xa.

## 🚀 Tính năng chính

- **Quản lý thời gian**:
  - Giới hạn thời gian sử dụng mỗi ngày.
  - Popup hỏi lý do và thời gian dự kiến khi mở máy.
  - Tự động khóa màn hình khi hết giờ.
  - Mở khóa bằng mật khẩu Admin hoặc lý do hợp lý.

- **Giám sát & Báo cáo**:
  - Gửi thông báo Telegram khi mở máy, khóa máy.
  - Chụp màn hình tự động mỗi 30 giây (hoặc cấu hình tùy chỉnh) và gửi về Telegram.
  - Báo cáo lý do sử dụng.

- **Bảo mật & An toàn**:
  - **Windows Service**: Chạy ngầm với quyền hệ thống (SYSTEM), khó bị tắt bởi user thường.
  - **Watchdog**: Tự động bật lại Service/UI nếu bị kill.
  - **Mã hóa Config**: File cấu hình được mã hóa AES-256 và bind theo Machine ID, chống copy sang máy khác hoặc sửa tay.
  - **Chống tắt**: Chặn Alt+F4, luôn hiện trên cùng (Topmost) khi khóa.

- **Tự động cập nhật**:
  - Kiểm tra GitHub Releases mỗi khi khởi động.
  - Tự động tải và cập nhật phiên bản mới (Silent Update).

## 🚀 Quick Start (Dành cho Tester/User)

1.  **Tải về**: Lấy file `BriserMonitor_Setup.zip` (được tạo từ bước Build).
2.  **Giải nén**: Extract file ZIP ra một thư mục.
3.  **Cài đặt**:
    *   Chuột phải vào file `install.bat`.
    *   Chọn **Run as Administrator**.
    *   Script sẽ tự động copy file, cài Service và thiết lập tự khởi động.

## 🛠 Build & Đóng gói

### 1. Build trên Windows
Chạy file `build_release.bat`. Nó sẽ tạo thư mục `publish` chứa các file EXE.

### 2. Build trên macOS (Cross-Compile)
Nếu bạn phát triển trên Mac, hãy chạy script sau để tạo bản build cho Windows:
```bash
./build_release.sh
```
Script này sẽ:
*   Build toàn bộ project sang dạng `.exe` (Windows x64).
*   Tạo file `BriserMonitor_Setup.zip` sẵn sàng để gửi đi.

### 3. Tạo bộ cài MSI (Nâng cao)
Yêu cầu: Cài đặt [WiX Toolset v3](https://wixtoolset.org/) trên Windows.
```cmd
candle.exe installer.wxs
light.exe -ext WixUIExtension -ext WixUtilExtension installer.wixobj -o BriserSetup.msi
```

## ⚙️ Cấu trúc Project

- **Briser.Service**: Windows Service chạy ngầm, quản lý logic chính, timer, và telegram.
- **Briser.UI**: Giao diện người dùng (WPF), hiển thị Popup, Lock Screen và chụp màn hình.
- **Briser.Watchdog**: Process giám sát, đảm bảo Service và UI luôn chạy.
- **Briser.Common**: Thư viện dùng chung (Mã hóa, Config, IPC).

## ⚠️ Lưu ý
Dự án này được thiết kế cho mục đích quản lý cá nhân hoặc gia đình. Việc sử dụng để giám sát người khác mà không có sự đồng ý có thể vi phạm quyền riêng tư.

</details>
<hr>
<details open>
<summary><strong>🇺🇸 English</strong></summary>

Windows computer usage monitoring and management system, integrated with Telegram Bot for reporting and remote control.

## 🚀 Key Features

- **Time Management**:
  - Daily usage time limit.
  - Startup popup asking for reason and estimated duration.
  - Auto-lock screen when time expires.
  - Unlock with Admin password or valid reason.

- **Monitoring & Reporting**:
  - Telegram notifications on startup and lock.
  - Auto-screenshot every 30 seconds (configurable) sent to Telegram.
  - Usage reason reporting.

- **Security & Safety**:
  - **Windows Service**: Runs in background with SYSTEM privileges, hard to kill by normal users.
  - **Watchdog**: Automatically restarts Service/UI if killed.
  - **Encrypted Config**: Configuration file encrypted with AES-256 and bound to Machine ID, preventing copying or manual editing.
  - **Anti-Close**: Blocks Alt+F4, Topmost window when locked.

- **Auto Update**:
  - Checks GitHub Releases on startup.
  - Silent download and update.

## 🚀 Quick Start (For Tester/User)

1.  **Download**: Get `BriserMonitor_Setup.zip` (created from Build step).
2.  **Extract**: Unzip to a folder.
3.  **Install**:
    *   Right-click `install.bat`.
    *   Select **Run as Administrator**.
    *   Script will auto-copy files, install Service, and set up auto-start.

## 🛠 Build & Packaging

### 1. Build on Windows
Run `build_release.bat`. It creates `publish` folder with EXEs.

### 2. Build on macOS (Cross-Compile)
If developing on Mac, run this script to build for Windows:
```bash
./build_release.sh
```
This script will:
*   Build entire project as `.exe` (Windows x64).
*   Create `BriserMonitor_Setup.zip` ready to send.

### 3. Create MSI Installer (Advanced)
Requires [WiX Toolset v3](https://wixtoolset.org/) on Windows.
```cmd
candle.exe installer.wxs
light.exe -ext WixUIExtension -ext WixUtilExtension installer.wixobj -o BriserSetup.msi
```

## ⚙️ Project Structure

- **Briser.Service**: Background Windows Service, handles main logic, timer, and telegram.
- **Briser.UI**: User Interface (WPF), shows Popup, Lock Screen, captures screenshots.
- **Briser.Watchdog**: Monitoring process, ensures Service and UI are always running.
- **Briser.Common**: Shared library (Encryption, Config, IPC).

## ⚠️ Disclaimer
This project is designed for personal or family management purposes. Using it to monitor others without consent may violate privacy rights.

</details>
