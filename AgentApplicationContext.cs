using System.Diagnostics;
using Microsoft.Win32;

namespace LocalPrintAgent;

public sealed class AgentApplicationContext : ApplicationContext
{
    private readonly Icon appIcon = AppIcon.Load();
    private readonly NotifyIcon tray;
    private readonly ToolStripMenuItem statusItem;
    private readonly SynchronizationContext? uiContext;
    private readonly CancellationTokenSource lifetime = new();
    private AgentConfig config;
    private CancellationTokenSource? pollCts;
    private AgentApiClient? client;
    private Task? pollTask;
    private bool exiting;

    public AgentApplicationContext()
    {
        config = ConfigStore.Load();
        uiContext = SynchronizationContext.Current;

        statusItem = new ToolStripMenuItem("Desconectado") { Enabled = false };
        var menu = new ContextMenuStrip
        {
            Renderer = new ToolStripProfessionalRenderer(new ModernMenuColorTable()),
            Font = new Font("Segoe UI", 9F),
            ShowImageMargin = false,
            Padding = new Padding(4)
        };
        menu.Items.Add(statusItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Configurar…", null, (_, _) => ShowConfig());
        menu.Items.Add("Imprimir teste", null, (_, _) => TestPrint());
        menu.Items.Add("Abrir pasta do agente", null, (_, _) => OpenFolder());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Encerrar agente", null, (_, _) => ExitAgent());

        tray = new NotifyIcon
        {
            Icon = appIcon,
            Text = "Local Print Agent",
            Visible = true,
            ContextMenuStrip = menu
        };
        tray.DoubleClick += (_, _) => ShowConfig();

        ApplyStartup();
        RestartPolling();

        if (string.IsNullOrWhiteSpace(config.DeviceToken) || string.IsNullOrWhiteSpace(config.PrinterName))
            ShowConfig();
    }

    private void ShowConfig()
    {
        if (exiting) return;
        using var form = new ConfigForm(config);
        if (form.ShowDialog() != DialogResult.OK) return;
        config = form.Result;
        ConfigStore.Save(config);
        ApplyStartup();
        RestartPolling();
    }

    private void TestPrint()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(config.PrinterName))
                throw new InvalidOperationException("Escolha uma impressora primeiro.");
            var result = PrintSink.Test(config.PrinterName, config.PaperWidth);
            MessageBox.Show(result, "Local Print Agent",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            Log.Error("Falha no teste de impressão", ex);
            MessageBox.Show(ex.Message, "Erro na impressão", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OpenFolder()
    {
        Directory.CreateDirectory(ConfigStore.Folder);
        Process.Start(new ProcessStartInfo("explorer.exe", ConfigStore.Folder) { UseShellExecute = true });
    }

    private void RestartPolling()
    {
        pollCts?.Cancel();
        client?.Dispose();
        client = null;
        pollTask = null;
        pollCts = CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token);
        if (!string.IsNullOrWhiteSpace(config.DeviceToken) && !string.IsNullOrWhiteSpace(config.ApiBaseUrl))
        {
            var token = pollCts.Token;
            pollTask = Task.Run(() => PollAsync(token));
        }
        else
        {
            SetStatus("Aguardando configuração");
        }
    }

    private async Task PollAsync(CancellationToken ct)
    {
        var failures = 0;
        while (!ct.IsCancellationRequested)
        {
            try
            {
                client ??= new AgentApiClient(config.ApiBaseUrl, config.DeviceToken);
                var jobs = await client.GetPendingAsync(ct);
                SetStatus("Conectado");
                failures = 0;

                foreach (var job in jobs)
                {
                    if (ct.IsCancellationRequested) break;
                    try
                    {
                        if (string.IsNullOrWhiteSpace(config.PrinterName))
                            throw new InvalidOperationException("Nenhuma impressora configurada.");
                        PrintSink.Job(job, config.PrinterName, config.PaperWidth);
                        await client.MarkPrintedAsync(job.Id, ct);
                        Log.Info($"Impresso job {job.Id} ({job.Type})");
                    }
                    catch (Exception ex)
                    {
                        Log.Error($"Falha ao imprimir job {job.Id}", ex);
                        try { await client.MarkFailedAsync(job.Id, ct); } catch { /* melhor esforço */ }
                    }
                }

                await Task.Delay(TimeSpan.FromSeconds(config.PollIntervalSeconds), ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                failures++;
                Log.Error("Falha de comunicação com a API", ex);
                SetStatus(failures > 2 ? "Sem conexão" : "Reconectando");
                var waitSeconds = Math.Min(30, Math.Max(3, failures * 3));
                try { await Task.Delay(TimeSpan.FromSeconds(waitSeconds), ct); } catch { break; }
            }
        }
    }

    private void SetStatus(string text)
    {
        uiContext?.Post(_ =>
        {
            if (exiting) return;
            statusItem.Text = text;
            tray.Icon = appIcon;
            tray.Text = Truncate($"Local Print Agent - {text}", 63);
        }, null);
    }

    private static string Truncate(string value, int max) => value.Length <= max ? value : value[..max];

    public void ApplyStartup()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Run", writable: true);
            if (key is null) return;
            key.DeleteValue("PainelPizzaPrintAgent", throwOnMissingValue: false);
            if (config.StartWithWindows)
                key.SetValue("LocalPrintAgent", $"\"{Application.ExecutablePath}\"");
            else
                key.DeleteValue("LocalPrintAgent", throwOnMissingValue: false);
        }
        catch (Exception ex)
        {
            Log.Error("Falha ao ajustar inicialização automática", ex);
        }
    }

    private void ExitAgent()
    {
        exiting = true;
        lifetime.Cancel();
        pollCts?.Cancel();
        try { pollTask?.Wait(1500); } catch { }
        client?.Dispose();
        tray.Visible = false;
        tray.Dispose();
        appIcon.Dispose();
        ExitThread();
    }
}
