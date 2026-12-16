; PainelPizza Print Agent - instalador por usuário (sem UAC)
; Compile com o Inno Setup 6:
;   iscc PainelPizzaPrintAgent.iss

#define MyAppName "PainelPizza Print Agent"
#define MyAppVersion "1.2.0"
#define MyAppPublisher "PainelPizza"
#define MyAppExeName "PainelPizzaPrintAgent.exe"

[Setup]
AppId={{5A3E6C2E-7A5D-4B5A-9E37-6F6C2A9B1D11}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
SetupIconFile=..\Assets\painelpizza.ico
AppPublisher={#MyAppPublisher}
DefaultDirName={localappdata}\Programs\PainelPizzaPrintAgent
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=..\dist
OutputBaseFilename=Setup_PainelPizzaPrintAgent
Compression=lzma
SolidCompression=yes
WizardStyle=modern
CloseApplications=yes
RestartApplications=no
UninstallDisplayIcon={app}\{#MyAppExeName}
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0

[Languages]
Name: "brazilianportuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"

[Tasks]
Name: "desktopicon"; Description: "Criar atalho na área de trabalho"; GroupDescription: "Atalhos adicionais:"; Flags: unchecked

[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Iniciar o PainelPizza Print Agent"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: filesandordirs; Name: "{localappdata}\PainelPizzaPrintAgent"

[Code]
function InitializeUninstall(): Boolean;
begin
  Result := True;
end;
