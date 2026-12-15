# Privacy

The agent stores the following locally on the pizzeria computer:

- API URL;
- device token, protected with Windows DPAPI;
- selected printer name and paper width;
- logs;
- simulated receipts in `print-output.txt`.

Print jobs can contain customer name, phone, address, order items and notes because that data is required to print the kitchen receipt. The agent does not send this data anywhere except the configured PainelPizza API and the local printer.

The token is unique per device and can be revoked by the pizzeria in the PainelPizza panel.
