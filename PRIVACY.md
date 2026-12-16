# Privacy Policy

Local Print Agent is an open-source desktop application. It does not operate a cloud service, does not include analytics/telemetry, and does not sell personal data.

## Data stored locally

The agent stores the following on the computer where it is installed:

- API URL;
- device token, protected with Windows DPAPI;
- selected printer name and paper width;
- operational logs;
- simulated receipts written to `print-output.txt`.

## Print jobs

Print jobs can contain customer name, phone number, address, order items and notes because that information is needed to print the receipt. The agent sends this data only to the configured API and the local printer. The project maintainers do not receive it.

## Data controller

The operator of the configured API is responsible for the print-queue service and the data it stores. Local Print Agent is a client application and does not host or control that service.

## Retention and deletion

Configuration, logs and simulated receipts remain on the local computer until deleted by the user or uninstalled. Device tokens can be revoked by the API operator. Users can delete logs and `print-output.txt` at any time.

## Security

Device tokens are protected with Windows DPAPI for the current user. API communication should use HTTPS. The agent runs with standard user privileges and does not expose a network listener.

## Contact

Privacy questions can be opened as an issue in the public repository at <https://github.com/Cezarj59/local-print-agent/issues>.
