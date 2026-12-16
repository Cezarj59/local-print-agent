using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

namespace LocalPrintAgent;

public static class Log
{
    public static void Info(string message) => Write("INFO", message, null);
    public static void Error(string message, Exception? ex = null) => Write("ERROR", message, ex);

    private static void Write(string level, string message, Exception? ex)
    {
        try
        {
            Directory.CreateDirectory(ConfigStore.LogFolder);
            var file = Path.Combine(ConfigStore.LogFolder, $"agent-{DateTime.Now:yyyyMMdd}.log");
            var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message}";
            if (ex is not null) line += Environment.NewLine + ex;
            File.AppendAllText(file, line + Environment.NewLine);
        }
        catch
        {
            // Log não pode derrubar o agente.
        }
    }
}

public sealed class PrintJob
{
    public string Id { get; set; } = "";
    public string Type { get; set; } = "ORDER";
    public JsonElement Payload { get; set; }
}

public sealed class AgentApiClient : IDisposable
{
    private readonly HttpClient http;

    public AgentApiClient(string apiBaseUrl, string token)
    {
        http = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
        http.BaseAddress = new Uri(apiBaseUrl.TrimEnd('/') + "/");
        http.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<List<PrintJob>> GetPendingAsync(CancellationToken ct)
    {
        using var response = await http.GetAsync("v1/agent/print/jobs", ct);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync(ct);
        return JsonSerializer.Deserialize<List<PrintJob>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? new List<PrintJob>();
    }

    public async Task MarkPrintedAsync(string id, CancellationToken ct)
    {
        using var response = await http.PatchAsync($"v1/agent/print/jobs/{Uri.EscapeDataString(id)}/printed", null, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task MarkFailedAsync(string id, CancellationToken ct)
    {
        using var response = await http.PatchAsync($"v1/agent/print/jobs/{Uri.EscapeDataString(id)}/failed", null, ct);
        response.EnsureSuccessStatusCode();
    }

    public void Dispose() => http.Dispose();
}

public static class PrintJobFormatter
{
    static PrintJobFormatter()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }

    private static Encoding Encoding850 =>
        Encoding.GetEncoding(850, EncoderFallback.ReplacementFallback, DecoderFallback.ReplacementFallback);

    public static string RenderText(JsonElement payload, int paperWidth)
    {
        var columns = paperWidth == 58 ? 32 : 48;
        var sb = new StringBuilder();
        string Text(string name, string fallback = "")
        {
            if (payload.ValueKind != JsonValueKind.Object) return fallback;
            return payload.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
                ? value.GetString() ?? fallback
                : fallback;
        }
        int Number(string name)
        {
            if (payload.ValueKind != JsonValueKind.Object) return 0;
            return payload.TryGetProperty(name, out var value) && value.TryGetInt32(out var number) ? number : 0;
        }

        var orderNumber = Number("orderNumber");
        var customer = Text("customerName");
        var phone = Text("customerPhone");
        var type = Text("fulfillmentType");
        var address = Text("address");
        var notes = Text("notes");
        var total = Number("totalCents");

        sb.AppendLine("================================================");
        sb.AppendLine("                     PEDIDO");
        sb.AppendLine("================================================");
        sb.AppendLine($"Pedido: #{orderNumber}");
        sb.AppendLine($"Cliente: {customer}");
        if (!string.IsNullOrWhiteSpace(phone)) sb.AppendLine($"Telefone: {phone}");
        sb.AppendLine($"Tipo: {(type == "DELIVERY" ? "ENTREGA" : "RETIRADA")}");
        if (!string.IsNullOrWhiteSpace(address)) sb.AppendLine($"Endereco: {address}");
        sb.AppendLine("------------------------------------------------");

        if (payload.ValueKind == JsonValueKind.Object && payload.TryGetProperty("items", out var items) && items.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in items.EnumerateArray())
            {
                var qty = item.TryGetProperty("quantity", out var q) && q.TryGetInt32(out var qtyNumber) ? qtyNumber : 1;
                var name = item.TryGetProperty("name", out var n) ? n.GetString() ?? "" : "";
                var itemNotes = item.TryGetProperty("notes", out var ni) && ni.ValueKind == JsonValueKind.String ? ni.GetString() : "";
                sb.AppendLine($"{qty}x {name}");
                if (!string.IsNullOrWhiteSpace(itemNotes)) sb.AppendLine($"   Obs: {itemNotes}");
            }
        }

        sb.AppendLine("------------------------------------------------");
        sb.AppendLine($"Total: R$ {(total / 100m).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',')}");
        if (!string.IsNullOrWhiteSpace(notes)) sb.AppendLine($"Obs. pedido: {notes}");
        sb.AppendLine("================================================");

        return Wrap(sb.ToString(), columns);
    }

    public static byte[] Build(JsonElement payload, int paperWidth)
    {
        var text = RenderText(payload, paperWidth);
        var bytes = new List<byte> { 0x1B, 0x40 };
        bytes.AddRange(Encoding850.GetBytes(text));
        bytes.AddRange(new byte[] { 0x0A, 0x0A, 0x0A, 0x1D, 0x56, 0x42, 0x00 });
        return bytes.ToArray();
    }

    public static string TestText() =>
        "================================================\n             LOCAL PRINT AGENT\n================================================\n              TESTE DE IMPRESSAO\n\nSe este cupom saiu, o agente esta funcionando.\n\nImpressora configurada com sucesso.\n================================================\n";

    public static byte[] Test(int paperWidth)
    {
        var bytes = new List<byte> { 0x1B, 0x40 };
        bytes.AddRange(Encoding850.GetBytes(TestText()));
        bytes.AddRange(new byte[] { 0x0A, 0x0A, 0x1D, 0x56, 0x42, 0x00 });
        return bytes.ToArray();
    }

    private static string Wrap(string text, int columns)
    {
        var result = new StringBuilder();
        foreach (var rawLine in text.Replace("\r", "").Split('\n'))
        {
            if (rawLine.Length <= columns)
            {
                result.AppendLine(rawLine);
                continue;
            }
            for (var i = 0; i < rawLine.Length; i += columns)
            {
                result.AppendLine(rawLine.Substring(i, Math.Min(columns, rawLine.Length - i)));
            }
        }
        return result.ToString();
    }
}

public static class PrintSink
{
    public const string SimulationName = "Simulação (gravar arquivo)";
    public static string SimulationFile => Path.Combine(ConfigStore.Folder, "print-output.txt");

    private static bool IsSimulation(string printer) => printer.StartsWith("Simula", StringComparison.OrdinalIgnoreCase);

    private static string WriteSimulation(string text)
    {
        Directory.CreateDirectory(ConfigStore.Folder);
        File.AppendAllText(SimulationFile, $"\n===== {DateTime.Now:dd/MM/yyyy HH:mm:ss} =====\n{text}\n");
        return SimulationFile;
    }

    public static string Test(string printerName, int paperWidth)
    {
        var text = PrintJobFormatter.TestText();
        if (IsSimulation(printerName)) return $"Cupom de teste gravado em {WriteSimulation(text)}";
        RawPrinter.Send(printerName, PrintJobFormatter.Test(paperWidth));
        return "Cupom de teste enviado para a impressora.";
    }

    public static void Job(PrintJob job, string printerName, int paperWidth)
    {
        var text = job.Type == "TEST"
            ? PrintJobFormatter.TestText()
            : PrintJobFormatter.RenderText(job.Payload, paperWidth);
        if (IsSimulation(printerName))
        {
            WriteSimulation(text);
            return;
        }
        RawPrinter.Send(printerName, job.Type == "TEST" ? PrintJobFormatter.Test(paperWidth) : PrintJobFormatter.Build(job.Payload, paperWidth));
    }
}

public static class RawPrinter
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct DOC_INFO_1
    {
        [MarshalAs(UnmanagedType.LPWStr)] public string pDocName;
        [MarshalAs(UnmanagedType.LPWStr)] public string? pOutputFile;
        [MarshalAs(UnmanagedType.LPWStr)] public string pDatatype;
    }

    [DllImport("winspool.Drv", EntryPoint = "OpenPrinterW", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool OpenPrinter(string pPrinterName, out IntPtr phPrinter, IntPtr pDefault);

    [DllImport("winspool.Drv", SetLastError = true)]
    private static extern bool ClosePrinter(IntPtr hPrinter);

    [DllImport("winspool.Drv", EntryPoint = "StartDocPrinterW", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern int StartDocPrinter(IntPtr hPrinter, int level, [In] ref DOC_INFO_1 pDocInfo);

    [DllImport("winspool.Drv", SetLastError = true)]
    private static extern bool EndDocPrinter(IntPtr hPrinter);

    [DllImport("winspool.Drv", SetLastError = true)]
    private static extern bool StartPagePrinter(IntPtr hPrinter);

    [DllImport("winspool.Drv", SetLastError = true)]
    private static extern bool EndPagePrinter(IntPtr hPrinter);

    [DllImport("winspool.Drv", SetLastError = true)]
    private static extern bool WritePrinter(IntPtr hPrinter, byte[] pBytes, int dwCount, out int dwWritten);

    public static void Send(string printerName, byte[] data)
    {
        if (string.IsNullOrWhiteSpace(printerName)) throw new InvalidOperationException("Nenhuma impressora configurada.");
        if (!OpenPrinter(printerName, out var handle, IntPtr.Zero))
            throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error(), "Não foi possível abrir a impressora.");
        try
        {
            var doc = new DOC_INFO_1 { pDocName = "Local Print Agent", pDatatype = "RAW" };
            if (StartDocPrinter(handle, 1, ref doc) == 0)
                throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error(), "Não foi possível iniciar a impressão.");
            try
            {
                if (!StartPagePrinter(handle))
                    throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error(), "Não foi possível iniciar a página.");
                try
                {
                    if (!WritePrinter(handle, data, data.Length, out var written) || written != data.Length)
                        throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error(), "Não foi possível enviar todos os bytes.");
                }
                finally { EndPagePrinter(handle); }
            }
            finally { EndDocPrinter(handle); }
        }
        finally { ClosePrinter(handle); }
    }
}
