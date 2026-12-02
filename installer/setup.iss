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
PrivilegesRequired=admin

OutputDir=out
OutputBaseFilename=VeFMU-{#AppArch}-installer
Compression=lzma2/max
SolidCompression=yes

[Files]
Source: "..\src\VeFMU\bin\Release\net11.0-windows\{#AppArch}\publish\VeFMU.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\VeFMU"; Filename: "{app}\VeFMU.exe"

[Run]
Filename: "{app}\VeFMU.exe"; Description: "Launch VeFMU now"; Flags: nowait postinstall skipifsilent shellexec

[UninstallRun]
Filename: "schtasks.exe"; Parameters: "/Delete /F /TN ""VeFMU"""; Flags: runhidden; RunOnceId: "DeleteVeFMUTask"

[UninstallDelete]
Type: filesandordirs; Name: "{commonappdata}\VeFMU"
