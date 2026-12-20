#define MyAppName "NOVAX PC LAB"
#define MyAppVersion "0.1.0"
#define MyAppPublisher "NOVAX"
#define MyAppExeName "NOVAX.PCLab.exe"

[Setup]
AppId={{6D7EAB3E-3BA2-4F7D-8B6B-470E86B80291}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\NOVAX PC LAB
DefaultGroupName=NOVAX SPACE
OutputDir=..\artifacts
OutputBaseFilename=NOVAX-PC-LAB-Setup-0.1.0
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
SetupLogging=yes
UninstallDisplayIcon={app}\{#MyAppExeName}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional icons:"; Flags: unchecked

[Files]
Source: "..\src\NOVAX.Space\bin\Release\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\NOVAX SPACE"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\NOVAX SPACE"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch NOVAX SPACE"; Flags: postinstall nowait skipifsilent
