# PainelPizza Print Agent

Agente local de impressÃ£o para Windows, feito para consultar a fila de impressÃ£o do PainelPizza com um token de dispositivo e enviar cupons em **RAW ESC/POS** para impressoras tÃ©rmicas.

Este repositÃ³rio contÃ©m somente o agente de impressÃ£o. O backend, o painel web, o banco de dados e as regras comerciais do PainelPizza continuam proprietÃ¡rios e nÃ£o fazem parte deste projeto.

## Download

[Ãšltima release pÃºblica](https://github.com/Cezarj59/painelpizza-print-agent/releases/latest)

As versÃµes atuais sÃ£o assinadas pelo SignPath Foundation quando o fluxo de assinatura estÃ¡ habilitado. O instalador tambÃ©m pode ser baixado pela pÃ¡gina **Agente de impressÃ£o** do PainelPizza.

![Configuração do agente](docs/agent-config.png)

## Recursos

- execuÃ§Ã£o em segundo plano na bandeja do Windows;
- configuraÃ§Ã£o de URL da API, token e impressora;
- token protegido com DPAPI no usuÃ¡rio do Windows;
- impressÃ£o RAW ESC/POS via `winspool.Drv`;
- modo `SimulaÃ§Ã£o (gravar arquivo)` para testar sem impressora;
- reconexÃ£o automÃ¡tica;
- inÃ­cio com o Windows opcional;
- um token por computador, revogÃ¡vel no painel;
- logs locais.

## Requisitos

- Windows 10/11 x64;
- impressora tÃ©rmica compatÃ­vel com ESC/POS, quando nÃ£o estiver em modo simulaÃ§Ã£o;
- token gerado no painel do PainelPizza em **Admin â†’ Agente de impressÃ£o**.

A versÃ£o publicada Ã© self-contained e nÃ£o exige instalar o .NET 8 na pizzaria.

## InstalaÃ§Ã£o

1. Gere um token no painel do PainelPizza.
2. Baixe `Setup_PainelPizzaPrintAgent.exe`.
3. Execute o instalador.
4. Na primeira execuÃ§Ã£o, informe:
   - URL da API: `https://painelpizza.com.br/api`;
   - token do agente;
   - impressora instalada no Windows ou **SimulaÃ§Ã£o (gravar arquivo)**;
   - largura do papel: 80 mm ou 58 mm.
5. Use **Imprimir teste**.
6. Salve.

O agente usa a opÃ§Ã£o **Iniciar com o Windows** da prÃ³pria configuraÃ§Ã£o. O instalador nÃ£o forÃ§a a inicializaÃ§Ã£o automÃ¡tica.

## Token

O token Ã© persistente. NÃ£o Ã© necessÃ¡rio gerar um novo a cada inicializaÃ§Ã£o.

Gere outro somente se:

- o token anterior for revogado no painel;
- o arquivo de configuraÃ§Ã£o for perdido;
- o computador for reinstalado.

Cada computador pode ter seu prÃ³prio token. O token Ã© isolado por pizzaria no servidor do PainelPizza.

## SimulaÃ§Ã£o

Sem impressora, escolha:

```text
SimulaÃ§Ã£o (gravar arquivo)
```

Cada cupom Ã© anexado em:

```text
%LocalAppData%\PainelPizzaPrintAgent\print-output.txt
```

## Build

```powershell
dotnet restore
dotnet build -c Release
dotnet publish -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=false `
  -p:PublishTrimmed=false `
  -p:DebugType=None `
  -p:DebugSymbols=false `
  -o .\publish
```

Instalador:

```powershell
iscc .\installer\PainelPizzaPrintAgent.iss
```

## Assinatura de cÃ³digo

As releases pÃºblicas sÃ£o assinadas pelo fluxo do **SignPath Foundation** para projetos open source. O certificado Ã© emitido em nome da SignPath Foundation, nÃ£o em nome da PainelPizza.

Veja [CODE_SIGNING_POLICY.md](CODE_SIGNING_POLICY.md) e [docs/SIGNPATH_APPLICATION.md](docs/SIGNPATH_APPLICATION.md).

## LicenÃ§a

MIT. Veja [LICENSE](LICENSE).

## SeguranÃ§a

Veja [SECURITY.md](SECURITY.md) e [PRIVACY.md](PRIVACY.md).
