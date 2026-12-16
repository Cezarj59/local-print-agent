# Local Print Agent

Open-source Windows agent that polls a print-queue REST API, formats receipts and prints them to a local thermal printer using ESC/POS.

This repository contains only the desktop agent. The server, print-queue backend, authentication service and printer provisioning remain outside this project.

## Features

- runs in the Windows notification area;
- configurable API URL, device token, printer and paper width;
- device token protected with Windows DPAPI;
- raw ESC/POS printing through `winspool.Drv`;
- simulation mode that writes receipts to a text file;
- polling with reconnect and backoff;
- optional start with Windows, controlled by the user;
- one revocable token per computer;
- local logs.

## Requirements

- Windows 10/11 x64;
- a thermal printer compatible with ESC/POS (or simulation mode);
- an API URL and a device token issued by your print-queue server.

The published build is self-contained and does not require installing .NET 8.

## API contract

The agent uses the following REST endpoints:

```http
GET {apiBaseUrl}/v1/agent/print/jobs
Authorization: Bearer <device-token>
```

```http
PATCH {apiBaseUrl}/v1/agent/print/jobs/{id}/printed
PATCH {apiBaseUrl}/v1/agent/print/jobs/{id}/failed
Authorization: Bearer <device-token>
```

A job returned by `GET` has this shape:

```json
{
  "id": "job-id",
  "type": "ORDER",
  "payload": {
    "orderNumber": 123,
    "customerName": "Cliente",
    "customerPhone": "11999999999",
    "fulfillmentType": "DELIVERY",
    "address": "Rua Exemplo, 100",
    "notes": "Sem cebola",
    "totalCents": 8990,
    "items": [
      { "quantity": 1, "name": "Pizza Calabresa", "notes": "Bem assada" }
    ]
  }
}
```

`type` can be `ORDER` or `TEST`. The device token identifies the tenant and printer on the server. The agent never stores an administrator password.

## Install

1. Get an API URL and a device token from your server.
2. Download the latest installer from the releases page.
3. Run the installer.
4. Open the agent from the notification area.
5. Configure API URL, token, printer and paper width.
6. Run Test print and save.

The token is stored in:

```text
%LocalAppData%\LocalPrintAgent\config.json
```

It is protected with Windows DPAPI for the current user. The token does not expire automatically and does not need to be regenerated on every start.

## Simulation mode

Choose:

```text
Simulação (gravar arquivo)
```

Simulated receipts are appended to:

```text
%LocalAppData%\LocalPrintAgent\print-output.txt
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

Installer:

```powershell
iscc .\installer\Setup_LocalPrintAgent.iss
```

## Code signing

Free code signing provided by SignPath.io, certificate by SignPath Foundation.

Public releases are built on GitHub Actions. The project applied to SignPath Foundation in December 2026, but the application was not approved at that time because the project is early-stage and still building public adoption. The project may reapply when it has broader community use and references. Current releases are unsigned.

See [CODE_SIGNING_POLICY.md](CODE_SIGNING_POLICY.md).

## License

MIT. See [LICENSE](LICENSE).

## Security and privacy

See [SECURITY.md](SECURITY.md) and [PRIVACY.md](PRIVACY.md).
