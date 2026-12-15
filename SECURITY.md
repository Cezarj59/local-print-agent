# Security policy

## Reporting a vulnerability

Do not open a public issue with exploit details. Contact the project maintainer privately and include:

- affected version;
- Windows version;
- reproduction steps;
- whether the issue involves a token, a printer or the API connection.

## Security model

- The agent uses a per-computer device token, never an administrator password.
- The token is stored with Windows DPAPI for the current user.
- The token can be revoked in the PainelPizza panel.
- All API communication uses HTTPS.
- The agent runs with `asInvoker` and does not request administrator privileges.
- The agent sends print jobs only to the configured local printer; it does not listen on a public network port.
- Customer data is printed locally and stored in local logs only as required for troubleshooting.

The backend validates device tokens and tenant isolation. The agent is treated as an untrusted client.
