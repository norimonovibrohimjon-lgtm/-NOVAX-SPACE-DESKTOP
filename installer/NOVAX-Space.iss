#define MyAppName "NOVAX STUDY HUB"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "NOVAX"
#define MyAppExeName "NOVAX.StudyHub.exe"

[Setup]
AppId={{0A2E6F1D-5F57-4E77-9007-6953B9A3A0F8}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={localappdata}\Programs\NOVAX STUDY HUB
DefaultGroupName=NOVAX STUDY HUB
OutputDir=..\artifacts
OutputBaseFilename=NOVAX-STUDY-HUB-Setup-1.0.0
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
SetupLogging=yes
UninstallDisplayIcon={app}\{#MyAppExeName}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional icons:"; Flags: unchecked

[Files]
Source: "..\src\NOVAX.StudyHub\bin\Release\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\NOVAX STUDY HUB"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\NOVAX STUDY HUB"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch NOVAX STUDY HUB"; Flags: postinstall nowait skipifsilent
