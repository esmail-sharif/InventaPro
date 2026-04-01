[Setup]
AppName=InventaPro
AppVersion=1.0
DefaultDirName={code:GetDefaultDir}
DefaultGroupName=InventaPro
OutputDir=Output
OutputBaseFilename=InventaPro_Setup
Compression=lzma
SolidCompression=yes
WizardStyle=modern
SetupIconFile=icon.ico
UninstallDisplayIcon={app}\App\InventaPro.exe

[Languages]
Name: "arabic"; MessagesFile: "compiler:Languages\Arabic.isl"

[Tasks]
Name: "desktopicon"; Description: "إنشاء اختصار على سطح المكتب"; Flags: unchecked

[Dirs]
Name: "{app}\App"
Name: "{app}\Data"
Name: "{app}\Backup"
Name: "{app}\Update"
Name: "{app}\Logs"

[Files]
; ملفات البرنامج (يتم تحديثها)
Source: "App\*"; DestDir: "{app}\App"; Flags: recursesubdirs ignoreversion

; قاعدة البيانات (لا تستبدل عند التحديث)
;Source: "Data\INVENTAPRO.FDB"; DestDir: "{app}\Data"; Flags: onlyifdoesntexist

[Icons]
Name: "{group}\InventaPro"; Filename: "{app}\App\InventaPro.exe"
Name: "{commondesktop}\InventaPro"; Filename: "{app}\App\InventaPro.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\App\InventaPro.exe"; Description: "تشغيل البرنامج"; Flags: nowait postinstall skipifsilent

[Code]
function GetDefaultDir(Param: string): string;
begin
  if DirExists('D:\') then
    Result := 'D:\InventaPro'
  else
  if DirExists('F:\') then
    Result := 'F:\InventaPro'
  else
    Result := 'C:\InventaPro';
end;