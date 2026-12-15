using System.Drawing.Printing;

namespace PainelPizzaPrintAgent;

public sealed class ConfigForm : Form
{
    public AgentConfig Result { get; private set; }

    private readonly TextBox apiUrl = new() { Width = 390 };
    private readonly TextBox token = new() { Width = 390 };
    private readonly ComboBox printer = new() { Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox paper = new() { Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly CheckBox startup = new() { Text = "Iniciar com o Windows", AutoSize = true };

    public ConfigForm(AgentConfig config)
    {
        Result = config;
        Text = "PainelPizza Print Agent";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = true;
        ClientSize = new Size(560, 380);
        Font = new Font("Segoe UI", 9F);

        apiUrl.Text = config.ApiBaseUrl;
        token.Text = config.DeviceToken;
        token.UseSystemPasswordChar = true;
        startup.Checked = config.StartWithWindows;
        paper.Items.AddRange(new object[] { "80 mm", "58 mm" });
        paper.SelectedIndex = config.PaperWidth == 58 ? 1 : 0;

        printer.Items.Add(PrintSink.SimulationName);
        try
        {
            foreach (string name in PrinterSettings.InstalledPrinters)
                printer.Items.Add(name);
        }
        catch (Exception ex)
        {
            Log.Error("Falha ao listar impressoras", ex);
        }
        printer.SelectedItem = config.PrinterName;
        if (printer.SelectedIndex < 0 && printer.Items.Count > 0) printer.SelectedIndex = 0;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18),
            ColumnCount = 2,
            AutoSize = true
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddRow(layout, "URL da API", apiUrl);
        AddRow(layout, "Token do agente", token);
        AddRow(layout, "Impressora térmica", printer);
        AddRow(layout, "Largura do papel", paper);
        layout.Controls.Add(new Label { Text = "", AutoSize = true }, 0, layout.RowCount++);
        layout.Controls.Add(startup, 1, layout.RowCount - 1);

        var test = new Button { Text = "Imprimir teste", AutoSize = true };
        test.Click += (_, _) => TestPrint();
        var save = new Button { Text = "Salvar", AutoSize = true };
        save.Click += (_, _) => Save();
        var cancel = new Button { Text = "Cancelar", AutoSize = true, DialogResult = DialogResult.Cancel };

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            Height = 46,
            Padding = new Padding(12, 8, 12, 8)
        };
        buttons.Controls.Add(cancel);
        buttons.Controls.Add(save);
        buttons.Controls.Add(test);
        Controls.Add(layout);
        Controls.Add(buttons);
        AcceptButton = save;
        CancelButton = cancel;

        var hint = new Label
        {
            Text = "O token é gerado em Admin → Horários e automação. A senha administrativa não é usada no agente.",
            Dock = DockStyle.Bottom,
            Height = 38,
            Padding = new Padding(18, 4, 18, 0),
            ForeColor = Color.DimGray
        };
        Controls.Add(hint);
    }

    private static void AddRow(TableLayoutPanel layout, string label, Control control)
    {
        layout.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left }, 0, layout.RowCount);
        control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        layout.Controls.Add(control, 1, layout.RowCount);
        layout.RowCount++;
    }

    private byte[] TestPayload()
    {
        var payload = $$"""
        {
          "orderNumber": 0,
          "customerName": "Teste de impressão",
          "customerPhone": "",
          "fulfillmentType": "PICKUP",
          "address": null,
          "notes": "Se você está vendo este cupom, o agente está funcionando.",
          "totalCents": 0,
          "items": [{ "quantity": 1, "name": "Cupom de teste", "notes": null }]
        }
        """;
        using var doc = System.Text.Json.JsonDocument.Parse(payload);
        return PrintJobFormatter.Build(doc.RootElement, SelectedPaper());
    }

    private void TestPrint()
    {
        try
        {
            var name = printer.SelectedItem?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(name)) throw new InvalidOperationException("Escolha uma impressora.");
            var result = PrintSink.Test(name, SelectedPaper());
            MessageBox.Show(result, "PainelPizza", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            Log.Error("Falha no teste de impressão", ex);
            MessageBox.Show(ex.Message, "Erro na impressão", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private int SelectedPaper() => paper.SelectedIndex == 1 ? 58 : 80;

    private void Save()
    {
        if (string.IsNullOrWhiteSpace(apiUrl.Text) || !Uri.TryCreate(apiUrl.Text.Trim(), UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            MessageBox.Show("Informe uma URL válida para a API.", "PainelPizza", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(token.Text))
        {
            MessageBox.Show("Informe o token do agente.", "PainelPizza", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(printer.SelectedItem?.ToString()))
        {
            MessageBox.Show("Selecione a impressora térmica.", "PainelPizza", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Result = new AgentConfig
        {
            ApiBaseUrl = apiUrl.Text.Trim(),
            DeviceToken = token.Text.Trim(),
            PrinterName = printer.SelectedItem!.ToString()!,
            PaperWidth = SelectedPaper(),
            PollIntervalSeconds = 3,
            StartWithWindows = startup.Checked
        };
        DialogResult = DialogResult.OK;
        Close();
    }
}
