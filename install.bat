@echo off
echo ==========================================
echo Briser Monitor - Installer
echo ==========================================

:: Check for Admin Privileges
net session >nul 2>&1
if %errorLevel% == 0 (
    echo Admin privileges confirmed.
) else (
    echo Failure: Current permissions are inadequate.
    echo Please right-click this script and select "Run as Administrator".
    pause
    exit /b
)

set "TARGET_DIR=C:\BriserMonitor"

echo.
echo [1/4] Creating Directory: %TARGET_DIR%
if not exist "%TARGET_DIR%" mkdir "%TARGET_DIR%"

echo.
echo [2/4] Copying Files...
:: Copy contents from subfolders to single target dir
xcopy /E /I /Y "%~dp0Service\*" "%TARGET_DIR%\"
xcopy /E /I /Y "%~dp0UI\*" "%TARGET_DIR%\"
xcopy /E /I /Y "%~dp0Watchdog\*" "%TARGET_DIR%\"

echo.
echo [3/4] Installing Windows Service...
sc stop "BriserService" >nul 2>&1
sc delete "BriserService" >nul 2>&1
sc create "BriserService" binpath= "%TARGET_DIR%\Briser.Service.exe" start= auto
sc failure "BriserService" reset= 0 actions= restart/60000
sc start "BriserService"

echo.
echo [4/4] Adding Watchdog to Startup...
set "VBS_SCRIPT=%temp%\CreateShortcut.vbs"
echo Set oWS = WScript.CreateObject("WScript.Shell") > "%VBS_SCRIPT%"
echo sLinkFile = oWS.ExpandEnvironmentStrings("%APPDATA%\Microsoft\Windows\Start Menu\Programs\Startup\BriserWatchdog.lnk") >> "%VBS_SCRIPT%"
echo Set oLink = oWS.CreateShortcut(sLinkFile) >> "%VBS_SCRIPT%"
echo oLink.TargetPath = "%TARGET_DIR%\Briser.Watchdog.exe" >> "%VBS_SCRIPT%"
echo oLink.WorkingDirectory = "%TARGET_DIR%" >> "%VBS_SCRIPT%"
echo oLink.Save >> "%VBS_SCRIPT%"
cscript /nologo "%VBS_SCRIPT%"
del "%VBS_SCRIPT%"

echo.
echo ==========================================
echo Installation Complete!
echo Files located at: %TARGET_DIR%
echo Service 'BriserService' started.
echo Watchdog added to Startup.
echo ==========================================
pause
