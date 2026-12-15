# PainelPizza Print Agent

Agente local de impressão para a pizzaria. Ele roda na bandeja do Windows, consulta a fila de impressão da API com um **token de dispositivo** e envia o cupom em RAW ESC/POS diretamente para a impressora térmica.

## Requisitos

- Windows 10/11 x64
- Impressora térmica instalada no Windows (Elgin, Bematech, Tanca, Epson ou genérica compatível com ESC/POS)
- Token de dispositivo gerado no painel: **Admin → Horários e automação → Computadores autorizados**

O agente é publicado como **self-contained**: não exige instalar o .NET 8 na pizzaria.

## Configuração

1. No painel, gere um token para o computador.
2. Copie o token.
3. Instale o `Setup_PainelPizzaPrintAgent.exe`.
4. Na primeira execução, informe:
   - URL da API: `https://painelpizza.com.br/api`
   - token do dispositivo
   - impressora instalada no Windows
   - largura do papel: 80 mm ou 58 mm
5. Clique em **Imprimir teste**.
6. Salve.

O token é protegido com DPAPI do usuário do Windows e salvo em:

```text
%LocalAppData%\PainelPizzaPrintAgent\config.json
```

## Desenvolvimento

```powershell
dotnet restore
dotnet build -c Release
```

Publicação:

```powershell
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

## Simulação sem impressora

Na lista de impressoras, escolha:

```text
Simulação (gravar arquivo)
```

Cada cupom é gravado em:

```text
%LocalAppData%\PainelPizzaPrintAgent\print-output.txt
```

Isso permite testar fila, token, formatação e reconexão sem comprar a impressora. Quando a impressora chegar, troque a opção pela impressora física.

## Início automático e token

Na configuração do agente existe a opção:

```text
Iniciar com o Windows
```

Ela grava/remove a entrada `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`.
O instalador não força a inicialização; a decisão fica no agente.

O token é persistente e protegido com DPAPI. Ele não é renovado a cada inicialização. Gere um novo token somente se:

```text
o token for revogado
o arquivo de configuração for perdido
o computador for reinstalado
```

Você pode ter um token por computador. Cada token é isolado pela pizzaria.

## Segurança

- o agente usa token de dispositivo, nunca senha de administrador;
- o token fica protegido com DPAPI na conta do usuário;
- o token pode ser revogado no painel a qualquer momento;
- nenhum dado de cartão é armazenado;
- a comunicação usa HTTPS;
- o agente não pede privilégios de administrador (`asInvoker`);
- o instalador instala por usuário em `%LocalAppData%\Programs`.

## Limitações

- impressão silenciosa depende do driver da impressora aceitar RAW;
- larguras diferentes de 58/80 mm podem exigir ajuste fino do layout;
- impressoras que não aceitam ESC/POS podem não imprimir corretamente;
- o agente não é assinado digitalmente nesta versão; o Windows pode mostrar aviso do SmartScreen.
