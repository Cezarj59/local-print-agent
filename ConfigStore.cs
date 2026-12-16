using System.Text;
using System.Text.Json;
using System.Security.Cryptography;

namespace LocalPrintAgent;

public sealed class AgentConfig
{
    public string ApiBaseUrl { get; set; } = "";
    public string DeviceToken { get; set; } = "";
    public string PrinterName { get; set; } = "";
    public int PaperWidth { get; set; } = 80;
    public int PollIntervalSeconds { get; set; } = 3;
    public bool StartWithWindows { get; set; } = true;
}

public static class ConfigStore
{
    public static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "LocalPrintAgent");

    public static string ConfigPath => Path.Combine(Folder, "config.json");
    public static string LogFolder => Path.Combine(Folder, "logs");

    private static readonly string LegacyFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "PainelPizzaPrintAgent");

    private static void MigrateLegacyConfig()
    {
        try
        {
            var legacyPath = Path.Combine(LegacyFolder, "config.json");
            if (File.Exists(ConfigPath) || !File.Exists(legacyPath)) return;
            Directory.CreateDirectory(Folder);
            File.Copy(legacyPath, ConfigPath);
            Log.Info("Configuração migrada da versão anterior.");
        }
        catch (Exception ex)
        {
            Log.Error("Falha ao migrar a configuração anterior", ex);
        }
    }

    private sealed class StoredConfig
    {
        public string ApiBaseUrl { get; set; } = "";
        public string TokenProtected { get; set; } = "";
        public string PrinterName { get; set; } = "";
        public int PaperWidth { get; set; } = 80;
        public int PollIntervalSeconds { get; set; } = 3;
        public bool StartWithWindows { get; set; } = true;
    }

    public static AgentConfig Load()
    {
        MigrateLegacyConfig();
        try
        {
            if (!File.Exists(ConfigPath)) return new AgentConfig();
            var stored = JsonSerializer.Deserialize<StoredConfig>(File.ReadAllText(ConfigPath));
            if (stored is null) return new AgentConfig();
            return new AgentConfig
            {
                ApiBaseUrl = string.IsNullOrWhiteSpace(stored.ApiBaseUrl) ? "" : stored.ApiBaseUrl,
                DeviceToken = Unprotect(stored.TokenProtected),
                PrinterName = stored.PrinterName ?? "",
                PaperWidth = stored.PaperWidth is 58 or 80 ? stored.PaperWidth : 80,
                PollIntervalSeconds = Math.Clamp(stored.PollIntervalSeconds, 1, 60),
                StartWithWindows = stored.StartWithWindows
            };
        }
        catch (Exception ex)
        {
            Log.Error("Falha ao carregar configuração", ex);
            return new AgentConfig();
        }
    }

    public static void Save(AgentConfig config)
    {
        Directory.CreateDirectory(Folder);
        var stored = new StoredConfig
        {
            ApiBaseUrl = config.ApiBaseUrl.TrimEnd('/'),
            TokenProtected = Protect(config.DeviceToken),
            PrinterName = config.PrinterName,
            PaperWidth = config.PaperWidth,
            PollIntervalSeconds = Math.Clamp(config.PollIntervalSeconds, 1, 60),
            StartWithWindows = config.StartWithWindows
        };
        File.WriteAllText(ConfigPath, JsonSerializer.Serialize(stored, new JsonSerializerOptions { WriteIndented = true }));
    }

    private static string Protect(string value)
    {
        if (string.IsNullOrEmpty(value)) return "";
        try
        {
            var bytes = Encoding.UTF8.GetBytes(value);
            return Convert.ToBase64String(ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser));
        }
        catch
        {
            return "";
        }
    }

    private static string Unprotect(string value)
    {
        if (string.IsNullOrEmpty(value)) return "";
        try
        {
            var bytes = ProtectedData.Unprotect(Convert.FromBase64String(value), null, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(bytes);
        }
        catch
        {
            return "";
        }
    }
}
