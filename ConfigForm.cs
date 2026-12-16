using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Reflection;

namespace LocalPrintAgent;

public sealed class ConfigForm : Form
{
    public AgentConfig Result { get; private set; }

    private readonly TextBox apiUrl = new()
    {
        BorderStyle = BorderStyle.None,
        Font = new Font("Segoe UI", 9.5F),
        PlaceholderText = "https://api.exemplo.com/api",
        AutoSize = false,
        Height = 24
    };
    private readonly TextBox token = new()
    {
        BorderStyle = BorderStyle.None,
        Font = new Font("Segoe UI", 9.5F),
        PlaceholderText = "Cole o token gerado no painel",
        UseSystemPasswordChar = true,
        AutoSize = false,
        Height = 24
    };
    private readonly ComboBox printer = new()
    {
        Font = new Font("Segoe UI", 9.2F),
        FlatStyle = FlatStyle.Flat,
        DropDownStyle = ComboBoxStyle.DropDownList,
        IntegralHeight = false,
        Height = 30
    };
    private readonly ComboBox paper = new()
    {
        Font = new Font("Segoe UI", 9.2F),
        FlatStyle = FlatStyle.Flat,
        DropDownStyle = ComboBoxStyle.DropDownList,
        IntegralHeight = false,
        Height = 30
    };
    private readonly CheckBox startup = new()
    {
        Text = "Iniciar com o Windows",
        AutoSize = true,
        Font = new Font("Segoe UI", 9F),
        ForeColor = Palette.Ink,
        FlatStyle = FlatStyle.Flat,
        BackColor = Color.Transparent,
        Cursor = Cursors.Hand
    };

    public ConfigForm(AgentConfig config)
    {
        Result = config;

        Text = "Local Print Agent — Configuração";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        ShowInTaskbar = true;
        KeyPreview = true;
        DoubleBuffered = true;
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96F, 96F);
        ClientSize = new Size(640, 648);
        BackColor = Palette.Cream;
        Icon = AppIcon.Load(32);
        HandleCreated += (_, _) => ApplyRoundedShape();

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

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ClassStyle |= 0x20000; // CS_DROPSHADOW
            return cp;
        }
    }

    private void BuildUi()
    {
        var header = new HeaderPanel { Location = new Point(0, 0), Size = new Size(Width, 112) };
        Controls.Add(header);

        var tile = new ModernPanel
        {
            Location = new Point(28, 25),
            Size = new Size(62, 62),
            FillColor = Color.White,
            BorderColor = Color.Transparent,
            BorderWidth = 0,
            CornerRadius = 17
        };
        using (var icon = AppIcon.Load(64))
        {
            tile.Controls.Add(new PictureBox
            {
                Image = new Bitmap(icon.ToBitmap(), new Size(46, 46)),
                Size = new Size(46, 46),
                Location = new Point(8, 8),
                BackColor = Color.Transparent,
                SizeMode = PictureBoxSizeMode.Zoom
            });
        }
        header.Controls.Add(tile);

        header.Controls.Add(new Label
        {
            Text = "IMPRESSÃO LOCAL",
            Font = new Font("Segoe UI", 7F, FontStyle.Bold),
            ForeColor = Color.FromArgb(251, 146, 60),
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(106, 23)
        });
        header.Controls.Add(new Label
        {
            Text = "Agente de impressão local",
            Font = new Font("Segoe UI", 15.5F, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(104, 40)
        });
        header.Controls.Add(new Label
        {
            Text = "Configuração deste computador",
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.FromArgb(203, 213, 225),
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(106, 73)
        });

        var close = new ModernButton
        {
            Text = "×",
            Font = new Font("Segoe UI", 16F, FontStyle.Regular),
            Location = new Point(590, 22),
            Size = new Size(30, 30),
            FillColor = Color.FromArgb(19, 45, 61),
            HoverColor = Color.FromArgb(42, 79, 99),
            PressedColor = Color.FromArgb(12, 30, 42),
            SurfaceColor = Palette.Navy,
            TextColor = Color.White,
            CornerRadius = 15,
            TabStop = false
        };
        close.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };
        header.Controls.Add(close);

        AttachDrag(header);
        foreach (Control control in header.Controls)
        {
            if (control != close) AttachDrag(control);
        }

        Controls.Add(new Label
        {
            Text = "Conexão com o seu sistema",
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
            ForeColor = Palette.Ink,
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(32, 128)
        });
        Controls.Add(new Label
        {
            Text = "A URL e o token vêm do painel do seu sistema. O agente imprime somente os pedidos desta pizzaria.",
            Font = new Font("Segoe UI", 8.2F),
            ForeColor = Palette.Muted,
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(32, 152)
        });

        var card = new ModernPanel
        {
            Location = new Point(28, 178),
            Size = new Size(584, 360),
            FillColor = Palette.Card,
            BorderColor = Palette.Border,
            CornerRadius = 18
        };
        Controls.Add(card);

        AddLabel(card, "URL da API", 24, 22);
        card.Controls.Add(MakeInput(apiUrl, 24, 46, 536, 44));

        AddLabel(card, "Token do agente", 24, 104);
        var tokenInput = MakeInput(token, 24, 126, 536, 44);
        card.Controls.Add(tokenInput);

        card.Controls.Add(new Label
        {
            Text = "O token não expira. Gere outro só se revogar ou perder.",
            Font = new Font("Segoe UI", 7.8F),
            ForeColor = Palette.Muted,
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(26, 177)
        });

        var showToken = new LinkLabel
        {
            Text = "Mostrar",
            Font = new Font("Segoe UI", 7.8F, FontStyle.Bold),
            LinkColor = Palette.Accent,
            ActiveLinkColor = Palette.AccentDark,
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(536, 177),
            LinkBehavior = LinkBehavior.HoverUnderline
        };
        showToken.Click += (_, _) =>
        {
            token.UseSystemPasswordChar = !token.UseSystemPasswordChar;
            showToken.Text = token.UseSystemPasswordChar ? "Mostrar" : "Ocultar";
        };
        card.Controls.Add(showToken);

        AddLabel(card, "Impressora térmica", 24, 204);
        card.Controls.Add(MakeInput(printer, 24, 226, 336, 42));

        AddLabel(card, "Papel", 392, 204);
        card.Controls.Add(MakeInput(paper, 392, 226, 168, 42));

        startup.Location = new Point(24, 286);
        startup.TabIndex = 5;
        card.Controls.Add(startup);
        card.Controls.Add(new Label
        {
            Text = "Abre junto com o Windows e fica disponível na bandeja.",
            Font = new Font("Segoe UI", 7.8F),
            ForeColor = Palette.Muted,
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(42, 307)
        });

        card.Controls.Add(new Label
        {
            Text = "Token protegido pelo Windows · conexão HTTPS · um token por computador",
            Font = new Font("Segoe UI", 7.8F),
            ForeColor = Palette.Muted,
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(24, 331)
        });

        var test = new ModernButton
        {
            Text = "Testar impressão",
            Location = new Point(32, 554),
            Size = new Size(160, 42),
            FillColor = Palette.AccentSoft,
            HoverColor = Color.FromArgb(254, 232, 211),
            PressedColor = Color.FromArgb(253, 215, 181),
            TextColor = Palette.AccentDark,
            BorderColor = Color.FromArgb(232, 211, 186),
            SurfaceColor = Palette.Cream,
            CornerRadius = 11,
            TabIndex = 6
        };
        test.Click += (_, _) => TestPrint();
        Controls.Add(test);

        var cancel = new ModernButton
        {
            Text = "Cancelar",
            Location = new Point(360, 554),
            Size = new Size(92, 42),
            FillColor = Color.FromArgb(243, 237, 229),
            HoverColor = Color.FromArgb(233, 223, 211),
            PressedColor = Color.FromArgb(222, 208, 192),
            TextColor = Color.FromArgb(68, 64, 60),
            SurfaceColor = Palette.Cream,
            CornerRadius = 11,
            DialogResult = DialogResult.Cancel,
            TabIndex = 7
        };
        Controls.Add(cancel);

        var save = new ModernButton
        {
            Text = "Salvar e conectar",
            Location = new Point(464, 554),
            Size = new Size(144, 42),
            SurfaceColor = Palette.Cream,
            TabIndex = 4
        };
        save.Click += (_, _) => Save();
        Controls.Add(save);

        var version = typeof(ConfigForm).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
            .Split('+')[0] ?? Application.ProductVersion.Split('+')[0];
        Controls.Add(new Label
        {
            Text = $"Configuração local · agente v{version}",
            Font = new Font("Segoe UI", 7.6F),
            ForeColor = Color.FromArgb(134, 123, 112),
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(32, 611)
        });

        AcceptButton = save;
        CancelButton = cancel;
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        };
        Shown += (_, _) => token.Focus();

        // Mantém a borda do campo com foco em destaque.
        AttachFocus(tokenInput, token);
        AttachFocus(card.Controls.OfType<ModernPanel>().FirstOrDefault(p => p.Controls.Contains(apiUrl))!, apiUrl);
        AttachFocus(card.Controls.OfType<ModernPanel>().FirstOrDefault(p => p.Controls.Contains(printer))!, printer);
        AttachFocus(card.Controls.OfType<ModernPanel>().FirstOrDefault(p => p.Controls.Contains(paper))!, paper);
    }

    private void AttachDrag(Control control)
    {
        control.MouseDown += (_, e) =>
        {
            if (e.Button == MouseButtons.Left) AppWindow.Drag(this);
        };
    }

    private static void AddLabel(Control parent, string text, int x, int y)
    {
        parent.Controls.Add(new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(68, 64, 60),
            BackColor = Color.Transparent,
            AutoSize = true,
            Location = new Point(x, y)
        });
    }

    private static void AttachFocus(ModernPanel panel, Control control)
    {
        control.Enter += (_, _) => { panel.BorderColor = Color.FromArgb(251, 146, 60); panel.Invalidate(); };
        control.Leave += (_, _) => { panel.BorderColor = Palette.Border; panel.Invalidate(); };
    }

    private static ModernPanel MakeInput(Control control, int x, int y, int width, int height)
    {
        var panel = new ModernPanel
        {
            Location = new Point(x, y),
            Size = new Size(width, height),
            FillColor = Color.White,
            BorderColor = Palette.Border,
            CornerRadius = 10,
            Padding = new Padding(12, 0, 12, 0)
        };
        control.Location = new Point(12, Math.Max(4, (height - control.Height) / 2));
        control.Width = width - 24;
        control.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
        panel.Controls.Add(control);
        return panel;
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

    private void ApplyRoundedShape()
    {
        if (!IsHandleCreated || WindowState == FormWindowState.Minimized) return;
        var scale = DeviceDpi / 96F;
        using var path = RoundRect.Create(new RectangleF(0, 0, Width, Height), 22F * scale);
        var old = Region;
        Region = new Region(path);
        old?.Dispose();
        Invalidate();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (IsHandleCreated && WindowState != FormWindowState.Minimized) ApplyRoundedShape();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var scale = DeviceDpi / 96F;
        using var path = RoundRect.Create(new RectangleF(0.5F, 0.5F, Width - 1F, Height - 1F), 22F * scale);
        using var pen = new Pen(Color.FromArgb(226, 214, 199), 1F);
        e.Graphics.DrawPath(pen, path);
    }
}
