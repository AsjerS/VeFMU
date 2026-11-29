#ifndef AppArch
  #error "Please provide an app architecture."
#endif
#ifndef AppVersion
  #error "Please provide an app version."
#endif

[Setup]
AppName=VeFMU
AppVersion={#AppVersion}
DefaultDirName={autopf}\VeFMU
DefaultGroupName=VeFMU
SetupIconFile=..\src\VeFMU\app.ico

ArchitecturesInstallIn64BitMode=x64compatible arm64
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog

OutputDir=out
OutputBaseFilename=VeFMU-{#AppArch}-installer
Compression=lzma2/max
SolidCompression=yes

[Files]
Source: "..\src\VeFMU\bin\Release\net11.0-windows\{#AppArch}\publish\VeFMU.exe"; DestDir: "{app}"; Flags: ignoreversion

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueName: "VeFMU"; Flags: dontcreatekey uninsdeletevalue

[Icons]
Name: "{autoprograms}\VeFMU"; Filename: "{app}\VeFMU.exe"

[Run]
Filename: "{app}\VeFMU.exe"; Description: "Launch VeFMU now"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: filesandordirs; Name: "{localappdata}\VeFMU"
Type: filesandordirs; Name: "{userappdata}\VeFMU"
