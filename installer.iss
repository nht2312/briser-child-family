; Briser Family Monitor - Inno Setup Script
; Tạo file installer: BriserSetup.exe
; ----------------------------------------
; Yêu cầu: Cài Inno Setup trên Windows
; Download: https://jrsoftware.org/isdl.php
; ----------------------------------------

#define MyAppName "Briser Family Monitor"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "Briser Team"
#define MyAppURL "https://github.com/briser"
#define MyAppExeName "Briser.UI.exe"

[Setup]
; NOTE: AppId là GUID duy nhất - KHÔNG thay đổi sau khi đã phân phối
AppId={{A1B2C3D4-E5F6-7890-ABCD-EF1234567890}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
; Yêu cầu quyền Admin để cài Service
PrivilegesRequired=admin
; Output
OutputDir=installer_output
OutputBaseFilename=BriserSetup
; Nén cao nhất
Compression=lzma2/ultra64
SolidCompression=yes
; Giao diện đẹp
WizardStyle=modern
; Icon (optional - thay bằng icon của bạn)
; SetupIconFile=assets\icon.ico

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
; Thêm tiếng Việt nếu cần
; Name: "vietnamese"; MessagesFile: "compiler:Languages\Vietnamese.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked
Name: "startupentry"; Description: "Start Briser when Windows starts"; GroupDescription: "Startup Options:"

[Files]
; Copy tất cả file từ thư mục publish
Source: "publish\Service\*"; DestDir: "{app}\Service"; Flags: ignoreversion recursesubdirs
Source: "publish\UI\*"; DestDir: "{app}\UI"; Flags: ignoreversion recursesubdirs
Source: "publish\Watchdog\*"; DestDir: "{app}\Watchdog"; Flags: ignoreversion recursesubdirs

[Icons]
; Shortcut trong Start Menu
Name: "{group}\{#MyAppName}"; Filename: "{app}\UI\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"
; Shortcut trên Desktop (nếu user chọn)
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\UI\{#MyAppExeName}"; Tasks: desktopicon

[Registry]
; Tự động chạy khi khởi động Windows (nếu user chọn)
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "BriserWatchdog"; ValueData: """{app}\Watchdog\Briser.Watchdog.exe"""; Flags: uninsdeletevalue; Tasks: startupentry

[Run]
; Cài đặt Windows Service sau khi install
Filename: "sc.exe"; Parameters: "create BriserService binPath= ""{app}\Service\Briser.Service.exe"" start= auto"; Flags: runhidden waituntilterminated; StatusMsg: "Installing Briser Service..."
Filename: "sc.exe"; Parameters: "start BriserService"; Flags: runhidden waituntilterminated; StatusMsg: "Starting Briser Service..."
; Mở app sau khi cài xong (optional)
Filename: "{app}\UI\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[UninstallRun]
; Dừng và xóa Service khi gỡ cài đặt
Filename: "sc.exe"; Parameters: "stop BriserService"; Flags: runhidden
Filename: "sc.exe"; Parameters: "delete BriserService"; Flags: runhidden

[Code]
// Kiểm tra .NET Runtime trước khi cài
function IsDotNetInstalled(): Boolean;
var
  ResultCode: Integer;
begin
  // Kiểm tra .NET 8 Desktop Runtime
  Result := Exec('dotnet', '--list-runtimes', '', SW_HIDE, ewWaitUntilTerminated, ResultCode) and (ResultCode = 0);
end;

function InitializeSetup(): Boolean;
begin
  Result := True;
  if not IsDotNetInstalled() then
  begin
    if MsgBox('This application requires .NET 8 Desktop Runtime.'#13#13'Would you like to download it now?', mbConfirmation, MB_YESNO) = IDYES then
    begin
      ShellExec('open', 'https://dotnet.microsoft.com/en-us/download/dotnet/8.0', '', '', SW_SHOWNORMAL, ewNoWait, ResultCode);
    end;
    Result := False;
  end;
end;
