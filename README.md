# PainelPizza Print Agent

Agente local de impressão para Windows, feito para consultar a fila de impressão do PainelPizza com um token de dispositivo e enviar cupons em **RAW ESC/POS** para impressoras térmicas.

Este repositório contém somente o agente de impressão. O backend, o painel web, o banco de dados e as regras comerciais do PainelPizza continuam proprietários e não fazem parte deste projeto.

## Download

[Última release pública](https://github.com/Cezarj59/painelpizza-print-agent/releases/latest)

As versões atuais são assinadas pelo SignPath Foundation quando o fluxo de assinatura está habilitado. O instalador também pode ser baixado pela página **Agente de impressão** do PainelPizza.

## Recursos

- execução em segundo plano na bandeja do Windows;
- configuração de URL da API, token e impressora;
- token protegido com DPAPI no usuário do Windows;
- impressão RAW ESC/POS via `winspool.Drv`;
- modo `Simulação (gravar arquivo)` para testar sem impressora;
- reconexão automática;
- início com o Windows opcional;
- um token por computador, revogável no painel;
- logs locais.

## Requisitos

- Windows 10/11 x64;
- impressora térmica compatível com ESC/POS, quando não estiver em modo simulação;
- token gerado no painel do PainelPizza em **Admin → Agente de impressão**.

A versão publicada é self-contained e não exige instalar o .NET 8 na pizzaria.

## Instalação

1. Gere um token no painel do PainelPizza.
2. Baixe `Setup_PainelPizzaPrintAgent.exe`.
3. Execute o instalador.
4. Na primeira execução, informe:
   - URL da API: `https://painelpizza.com.br/api`;
   - token do agente;
   - impressora instalada no Windows ou **Simulação (gravar arquivo)**;
   - largura do papel: 80 mm ou 58 mm.
5. Use **Imprimir teste**.
6. Salve.

O agente usa a opção **Iniciar com o Windows** da própria configuração. O instalador não força a inicialização automática.

## Token

O token é persistente. Não é necessário gerar um novo a cada inicialização.

Gere outro somente se:

- o token anterior for revogado no painel;
- o arquivo de configuração for perdido;
- o computador for reinstalado.

Cada computador pode ter seu próprio token. O token é isolado por pizzaria no servidor do PainelPizza.

## Simulação

Sem impressora, escolha:

```text
Simulação (gravar arquivo)
```

Cada cupom é anexado em:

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

## Assinatura de código

As releases públicas são assinadas pelo fluxo do **SignPath Foundation** para projetos open source. O certificado é emitido em nome da SignPath Foundation, não em nome da PainelPizza.

Veja [CODE_SIGNING_POLICY.md](CODE_SIGNING_POLICY.md) e [docs/SIGNPATH_APPLICATION.md](docs/SIGNPATH_APPLICATION.md).

## Licença

MIT. Veja [LICENSE](LICENSE).

## Segurança

Veja [SECURITY.md](SECURITY.md) e [PRIVACY.md](PRIVACY.md).
