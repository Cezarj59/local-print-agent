; Local Print Agent - instalador por usuário (sem UAC)
; Compile com o Inno Setup 6:
;   iscc Setup_LocalPrintAgent.iss

#define MyAppName "Local Print Agent"
#define MyAppVersion "1.4.1"
#define MyAppPublisher "Local Print Agent contributors"
#define MyAppExeName "LocalPrintAgent.exe"

[Setup]
AppId={{3F5E6A1C-2D4B-4A8E-9C71-5B2E8F4D7A90}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppComments=Open-source local print agent for receipt printers.
DefaultDirName={localappdata}\Programs\LocalPrintAgent
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=..\dist
OutputBaseFilename=Setup_LocalPrintAgent
SetupIconFile=..\Assets\localprint-agent.ico
Compression=lzma
SolidCompression=yes
WizardStyle=modern
CloseApplications=no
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
Filename: "{app}\{#MyAppExeName}"; Description: "Iniciar o Local Print Agent"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: filesandordirs; Name: "{localappdata}\LocalPrintAgent"

[Code]
// Migra a configuração e o token da versão anterior, sem precisar gerar outro token.
procedure StopAgents();
var
  ResultCode: Integer;
begin
  Exec(ExpandConstant('{sys}\taskkill.exe'), '/IM LocalPrintAgent.exe /F', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  Exec(ExpandConstant('{sys}\taskkill.exe'), '/IM PainelPizzaPrintAgent.exe /F', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
end;

procedure MigrateLegacyConfig();
var
  OldConfig, NewConfig: String;
begin
  OldConfig := ExpandConstant('{localappdata}\PainelPizzaPrintAgent\config.json');
  NewConfig := ExpandConstant('{localappdata}\LocalPrintAgent\config.json');
  if FileExists(OldConfig) and not FileExists(NewConfig) then
  begin
    ForceDirectories(ExtractFileDir(NewConfig));
    CopyFile(OldConfig, NewConfig, False);
  end;
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssInstall then
  begin
    StopAgents();
    MigrateLegacyConfig();
  end;
end;

function InitializeUninstall(): Boolean;
begin
  // Encerra o agente antes que o desinstalador tente apagar o executável.
  StopAgents();
  Result := True;
end;
