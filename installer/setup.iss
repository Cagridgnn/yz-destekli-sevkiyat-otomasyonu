; YZ Destekli Sevkiyat Otomasyonu - Inno Setup kurulum betiği
#ifndef AppVersion
  #define AppVersion "1.0.0"
#endif

[Setup]
AppId={{8F3C2A51-6B7D-4E1A-9C55-2D7E4B9A1F30}
AppName=YZ Destekli Sevkiyat Otomasyonu
AppVersion={#AppVersion}
AppPublisher=Çağrı Doğan
DefaultDirName={autopf}\YZ Sevkiyat Otomasyonu
DefaultGroupName=YZ Sevkiyat Otomasyonu
; Kullanıcı klasörüne kurulur, böylece .env dosyası yönetici izni olmadan düzenlenebilir
PrivilegesRequired=lowest
OutputDir=..\dist
OutputBaseFilename=YZSevkiyatOtomasyonu_Setup_{#AppVersion}
SetupIconFile=..\Lojistik.WPF\app_icon.ico
UninstallDisplayIcon={app}\Lojistik.WPF.exe
Compression=lzma2/max
SolidCompression=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
WizardStyle=modern

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: recursesubdirs ignoreversion
Source: "..\Lojistik.WPF\.env.example"; DestDir: "{app}"; DestName: ".env"; Flags: onlyifdoesntexist uninsneveruninstall

[InstallDelete]
; 1.0.x sürümlerinde Seeder uygulama klasörüne kuruluyordu; kalan dosyalar çakışma yaratmasın
Type: files; Name: "{app}\Lojistik.Seeder.*"

[Icons]
Name: "{group}\YZ Sevkiyat Otomasyonu"; Filename: "{app}\Lojistik.WPF.exe"
Name: "{group}\Veritabanını Hazırla"; Filename: "{app}\veritabani\Lojistik.Seeder.exe"; WorkingDir: "{app}\veritabani"
Name: "{group}\Ayarlar (.env)"; Filename: "notepad.exe"; Parameters: """{app}\.env"""
Name: "{group}\{cm:UninstallProgram,YZ Sevkiyat Otomasyonu}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\YZ Sevkiyat Otomasyonu"; Filename: "{app}\Lojistik.WPF.exe"; Tasks: desktopicon

[Run]
Filename: "notepad.exe"; Parameters: """{app}\.env"""; Description: "Ayar dosyasını (.env) düzenle"; Flags: postinstall nowait skipifsilent unchecked
Filename: "{app}\Lojistik.WPF.exe"; Description: "{cm:LaunchProgram,YZ Sevkiyat Otomasyonu}"; Flags: postinstall nowait skipifsilent
