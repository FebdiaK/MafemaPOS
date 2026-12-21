
#define MyAppName "MafemaPOS"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "MafemaPOS"
#define MyAppExeName "MafemaPOS.WPF.exe"

[Setup]
AppId={{A6F2C3B1-8D45-4E91-A725-6C1B9D3F8042}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}

DefaultDirName={localappdata}\Programs\MafemaPOS
DefaultGroupName=MafemaPOS
DisableProgramGroupPage=yes

PrivilegesRequired=lowest
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64

OutputDir=..\artifacts\installer
OutputBaseFilename=MafemaPOS-Setup-1.0.0

SetupIconFile=..\src\MafemaPOS.WPF\Assets\mafemapos-icon.ico
UninstallDisplayIcon={app}\{#MyAppExeName}

WizardStyle=modern
Compression=lzma2
SolidCompression=yes

CloseApplications=yes
RestartApplications=no

Uninstallable=yes

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"

[Tasks]
Name: "desktopicon"; Description: "Crear un acceso directo en el escritorio"; GroupDescription: "Accesos directos adicionales:"; Flags: unchecked

[Files]
Source: "..\artifacts\publish\win-x64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\MafemaPOS"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\MafemaPOS"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Iniciar MafemaPOS"; Flags: postinstall nowait skipifsilent