using System.Text.Json;
using DiscordManager.Models;

namespace DiscordManager.Services;

public sealed class SettingsService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public string DataDirectory { get; }
    public string SettingsFilePath { get; }
    public AppSettings Settings { get; private set; } = new();

    public event EventHandler? WhitelistChanged;
    public event EventHandler? SettingsChanged;

    public SettingsService()
    {
        DataDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "DiscordManager");
        Directory.CreateDirectory(DataDirectory);
        SettingsFilePath = Path.Combine(DataDirectory, "settings.json");
        Load();
    }

    public void Load()
    {
        try
        {
            if (File.Exists(SettingsFilePath))
            {
                var json = File.ReadAllText(SettingsFilePath);
                var loaded = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);
                if (loaded is not null)
                {
                    loaded.DeleteDelayMs = Math.Clamp(loaded.DeleteDelayMs, 500, 5000);
                    loaded.Language = string.IsNullOrWhiteSpace(loaded.Language) ? "tr-TR" : loaded.Language;
                    loaded.Whitelist ??= new List<WhitelistEntry>();
                    Settings = loaded;
                    return;
                }
            }
        }
        catch
        {
            // Fall back to default settings if corrupted.
        }

        Settings = new AppSettings();
        Save();
    }

    public void Save()
    {
        Directory.CreateDirectory(DataDirectory);
        Settings.DeleteDelayMs = Math.Clamp(Settings.DeleteDelayMs, 500, 5000);
        var json = JsonSerializer.Serialize(Settings, JsonOptions);
        File.WriteAllText(SettingsFilePath, json);
        SettingsChanged?.Invoke(this, EventArgs.Empty);
    }

    public void SetLanguage(string language)
    {
        Settings.Language = language;
        Save();
    }

    public void SetDeleteDelay(int delayMs)
    {
        Settings.DeleteDelayMs = Math.Clamp(delayMs, 500, 5000);
        Save();
    }

    public void SetRememberToken(bool remember)
    {
        Settings.RememberToken = remember;
        Save();
    }

    public void SetHideWhitelistedInLists(bool hide)
    {
        Settings.HideWhitelistedInLists = hide;
        Save();
        WhitelistChanged?.Invoke(this, EventArgs.Empty);
    }

    public bool IsWhitelisted(string? id)
    {
        if (string.IsNullOrWhiteSpace(id)) return false;
        return Settings.Whitelist.Any(w => string.Equals(w.Id, id.Trim(), StringComparison.Ordinal));
    }

    public bool IsChannelProtected(DiscordChannel channel)
    {
        if (IsWhitelisted(channel.Id))
            return true;

        foreach (var recipient in channel.Recipients)
        {
            if (IsWhitelisted(recipient.Id))
                return true;
        }

        return false;
    }

    public bool AddWhitelist(string id, string label, string kind)
    {
        var cleanId = id.Trim();
        if (string.IsNullOrWhiteSpace(cleanId) || IsWhitelisted(cleanId))
            return false;

        Settings.Whitelist.Add(new WhitelistEntry
        {
            Id = cleanId,
            Label = label.Trim(),
            Kind = kind,
            AddedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
        });
        Save();
        WhitelistChanged?.Invoke(this, EventArgs.Empty);
        return true;
    }

    public bool RemoveWhitelist(string id)
    {
        var removed = Settings.Whitelist.RemoveAll(w => string.Equals(w.Id, id, StringComparison.Ordinal)) > 0;
        if (removed)
        {
            Save();
            WhitelistChanged?.Invoke(this, EventArgs.Empty);
        }
        return removed;
    }
}
