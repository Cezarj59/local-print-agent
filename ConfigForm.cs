using System.Drawing.Printing;
using System.Reflection;

namespace LocalPrintAgent;

public sealed class ConfigForm : Form
{
    public AgentConfig Result { get; private set; }

    private readonly TextBox apiUrl = new()
    {
        BorderStyle = BorderStyle.FixedSingle,
        Font = new Font("Segoe UI", 9.5F),
        PlaceholderText = "https://api.exemplo.com/api",
        BackColor = Color.White,
        ForeColor = Palette.Ink
    };
    private readonly TextBox token = new()
    {
        BorderStyle = BorderStyle.FixedSingle,
        Font = new Font("Segoe UI", 9.5F),
        PlaceholderText = "Cole o token gerado no painel",
        UseSystemPasswordChar = true,
        BackColor = Color.White,
        ForeColor = Palette.Ink
    };
    private readonly ComboBox printer = new()
    {
        Font = new Font("Segoe UI", 9.2F),
        FlatStyle = FlatStyle.Flat,
        DropDownStyle = ComboBoxStyle.DropDownList,
        IntegralHeight = false,
        BackColor = Color.White,
        ForeColor = Palette.Ink
    };
    private readonly ComboBox paper = new()
    {
        Font = new Font("Segoe UI", 9.2F),
        FlatStyle = FlatStyle.Flat,
        DropDownStyle = ComboBoxStyle.DropDownList,
        IntegralHeight = false,
        BackColor = Color.White,
        ForeColor = Palette.Ink
    };
    private readonly CheckBox startup = new()
    {
        Text = "Iniciar com o Windows",
        AutoSize = true,
        Font = new Font("Segoe UI", 9F),
        ForeColor = Palette.Ink,
        BackColor = Color.White,
        FlatStyle = FlatStyle.Flat,
        Cursor = Cursors.Hand
    };

    public ConfigForm(AgentConfig config)
    {
        Result = config;
        Text = "Local Print Agent — Configuração";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterScreen;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = true;
        AcceptButton = null;
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96F, 96F);
        ClientSize = new Size(620, 596);
        BackColor = Palette.Cream;
        Icon = AppIcon.Load(32);

        apiUrl.Text = config.ApiBaseUrl;
        token.Text = config.DeviceToken;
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

        BuildUi();
    }

    private void BuildUi()
    {
        var header = new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(ClientSize.Width, 96),
            BackColor = Palette.Navy
        };
        Controls.Add(header);

        var tile = new Panel
        {
            Location = new Point(24, 21),
            Size = new Size(54, 54),
            BackColor = Color.White
        };
        using (var icon = AppIcon.Load(64))
        {
            tile.Controls.Add(new PictureBox
            {
                Image = new Bitmap(icon.ToBitmap(), new Size(40, 40)),
                Size = new Size(40, 40),
                Location = new Point(7, 7),
                BackColor = Color.White,
                SizeMode = PictureBoxSizeMode.Zoom
            });
        }
        header.Controls.Add(tile);

        header.Controls.Add(new Label
        {
            Text = "IMPRESSÃO LOCAL",
            Font = new Font("Segoe UI", 7F, FontStyle.Bold),
            ForeColor = Color.FromArgb(251, 146, 60),
            BackColor = Palette.Navy,
            AutoSize = true,
            Location = new Point(92, 19)
        });
        header.Controls.Add(new Label
        {
            Text = "Agente de impressão local",
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Palette.Navy,
            AutoSize = true,
            Location = new Point(90, 34)
        });
        header.Controls.Add(new Label
        {
            Text = "Configuração deste computador",
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.FromArgb(203, 213, 225),
            BackColor = Palette.Navy,
            AutoSize = true,
            Location = new Point(92, 68)
        });

        Controls.Add(new Label
        {
            Text = "Conexão com o seu sistema",
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = Palette.Ink,
            BackColor = Palette.Cream,
            AutoSize = true,
            Location = new Point(28, 112)
        });
        Controls.Add(new Label
        {
            Text = "A URL e o token vêm do painel do seu sistema. O agente imprime somente os pedidos desta pizzaria.",
            Font = new Font("Segoe UI", 8.2F),
            ForeColor = Palette.Muted,
            BackColor = Palette.Cream,
            AutoSize = true,
            Location = new Point(28, 136)
        });

        var card = new Panel
        {
            Location = new Point(24, 164),
            Size = new Size(572, 334),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };
        Controls.Add(card);

        AddLabel(card, "URL da API", 20, 18);
        apiUrl.Location = new Point(20, 40);
        apiUrl.Size = new Size(530, 28);
        apiUrl.TabIndex = 0;
        card.Controls.Add(apiUrl);

        AddLabel(card, "Token do agente", 20, 82);
        token.Location = new Point(20, 104);
        token.Size = new Size(420, 28);
        token.TabIndex = 1;
        card.Controls.Add(token);

        var showToken = new LinkLabel
        {
            Text = "Mostrar",
            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
            LinkColor = Palette.Accent,
            ActiveLinkColor = Palette.AccentDark,
            BackColor = Color.White,
            AutoSize = true,
            Location = new Point(510, 109),
            LinkBehavior = LinkBehavior.HoverUnderline
        };
        showToken.Click += (_, _) =>
        {
            token.UseSystemPasswordChar = !token.UseSystemPasswordChar;
            showToken.Text = token.UseSystemPasswordChar ? "Mostrar" : "Ocultar";
        };
        card.Controls.Add(showToken);

        card.Controls.Add(new Label
        {
            Text = "O token não expira. Gere outro só se revogar ou perder.",
            Font = new Font("Segoe UI", 8F),
            ForeColor = Palette.Muted,
            BackColor = Color.White,
            AutoSize = true,
            Location = new Point(22, 139)
        });

        AddLabel(card, "Impressora térmica", 20, 170);
        printer.Location = new Point(20, 192);
        printer.Size = new Size(336, 28);
        printer.TabIndex = 2;
        card.Controls.Add(printer);

        AddLabel(card, "Papel", 380, 170);
        paper.Location = new Point(380, 192);
        paper.Size = new Size(170, 28);
        paper.TabIndex = 3;
        card.Controls.Add(paper);

        startup.Location = new Point(20, 242);
        startup.TabIndex = 4;
        card.Controls.Add(startup);
        card.Controls.Add(new Label
        {
            Text = "Abre junto com o Windows e fica disponível na bandeja.",
            Font = new Font("Segoe UI", 8F),
            ForeColor = Palette.Muted,
            BackColor = Color.White,
            AutoSize = true,
            Location = new Point(38, 263)
        });
        card.Controls.Add(new Label
        {
            Text = "Token protegido pelo Windows · conexão HTTPS · um token por computador",
            Font = new Font("Segoe UI", 8F),
            ForeColor = Palette.Muted,
            BackColor = Color.White,
            AutoSize = true,
            Location = new Point(20, 290)
        });
        card.Controls.Add(new Label
        {
            Text = "O agente continua ativo na bandeja; use “Encerrar agente” para sair.",
            Font = new Font("Segoe UI", 8F),
            ForeColor = Palette.Muted,
            BackColor = Color.White,
            AutoSize = true,
            Location = new Point(20, 310)
        });

        var test = new Button
        {
            Text = "Testar impressão",
            Location = new Point(28, 514),
            Size = new Size(160, 40),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            BackColor = Color.FromArgb(255, 247, 237),
            ForeColor = Palette.AccentDark,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            TabIndex = 5
        };
        test.FlatAppearance.BorderColor = Color.FromArgb(232, 211, 186);
        test.FlatAppearance.BorderSize = 1;
        test.Click += (_, _) => TestPrint();
        Controls.Add(test);

        var cancel = new Button
        {
            Text = "Cancelar",
            Location = new Point(354, 514),
            Size = new Size(90, 40),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            BackColor = Color.FromArgb(243, 237, 229),
            ForeColor = Color.FromArgb(68, 64, 60),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            DialogResult = DialogResult.Cancel,
            TabIndex = 6
        };
        cancel.FlatAppearance.BorderSize = 0;
        Controls.Add(cancel);

        var save = new Button
        {
            Text = "Salvar e conectar",
            Location = new Point(454, 514),
            Size = new Size(138, 40),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            BackColor = Palette.Accent,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            TabIndex = 7
        };
        save.FlatAppearance.BorderSize = 0;
        save.Click += (_, _) => Save();
        Controls.Add(save);

        var version = typeof(ConfigForm).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
            .Split('+')[0] ?? Application.ProductVersion.Split('+')[0];
        Controls.Add(new Label
        {
            Text = $"Configuração local · agente v{version}",
            Font = new Font("Segoe UI", 8F),
            ForeColor = Color.FromArgb(134, 123, 112),
            BackColor = Palette.Cream,
            AutoSize = true,
            Location = new Point(28, 568)
        });
        AcceptButton = save;
        CancelButton = cancel;
        Shown += (_, _) => token.Focus();
    }

    private static void AddLabel(Control parent, string text, int x, int y)
    {
        parent.Controls.Add(new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(68, 64, 60),
            BackColor = Color.White,
            AutoSize = true,
            Location = new Point(x, y)
        });
    }

    private void TestPrint()
    {
        try
        {
            var name = printer.SelectedItem?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(name)) throw new InvalidOperationException("Escolha uma impressora.");
            var result = PrintSink.Test(name, SelectedPaper());
            MessageBox.Show(result, "Local Print Agent", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            MessageBox.Show("Informe uma URL válida para a API.", "Local Print Agent", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(token.Text))
        {
            MessageBox.Show("Informe o token do agente.", "Local Print Agent", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(printer.SelectedItem?.ToString()))
        {
            MessageBox.Show("Selecione a impressora térmica.", "Local Print Agent", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
