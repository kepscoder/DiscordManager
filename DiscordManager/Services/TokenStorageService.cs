using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DiscordManager.Models;

namespace DiscordManager.Services;

public sealed class TokenStorageService
{
    private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("DiscordManager.WinUI3.DPAPI.v1.Salt");
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public string ConfigFilePath { get; }
    public string AccountsFilePath { get; }

    public event EventHandler? AccountsChanged;

    public TokenStorageService(SettingsService settingsService)
    {
        ConfigFilePath = Path.Combine(settingsService.DataDirectory, "config.dat");
        AccountsFilePath = Path.Combine(settingsService.DataDirectory, "accounts.dat");
    }

    public bool HasSavedToken() => File.Exists(ConfigFilePath) || GetSavedAccounts().Count > 0;

    public void SaveToken(string token)
    {
        var dir = Path.GetDirectoryName(ConfigFilePath);
        if (!string.IsNullOrWhiteSpace(dir))
            Directory.CreateDirectory(dir);

        var plainBytes = Encoding.UTF8.GetBytes(token.Trim());
        var encrypted = ProtectedData.Protect(plainBytes, Entropy, DataProtectionScope.CurrentUser);
        File.WriteAllBytes(ConfigFilePath, encrypted);
    }

    public string? LoadToken()
    {
        if (File.Exists(ConfigFilePath))
        {
            try
            {
                var encrypted = File.ReadAllBytes(ConfigFilePath);
                if (encrypted.Length > 0)
                {
                    var plainBytes = ProtectedData.Unprotect(encrypted, Entropy, DataProtectionScope.CurrentUser);
                    var token = Encoding.UTF8.GetString(plainBytes).Trim();
                    if (!string.IsNullOrWhiteSpace(token))
                        return token;
                }
            }
            catch
            {
                // Fall back to multi-account vault.
            }
        }

        var latest = GetSavedAccounts().OrderByDescending(a => a.LastUsedUtc).FirstOrDefault();
        return latest?.Token;
    }

    public List<SavedAccount> GetSavedAccounts()
    {
        if (!File.Exists(AccountsFilePath))
            return new List<SavedAccount>();

        try
        {
            var encrypted = File.ReadAllBytes(AccountsFilePath);
            if (encrypted.Length == 0)
                return new List<SavedAccount>();

            var plainBytes = ProtectedData.Unprotect(encrypted, Entropy, DataProtectionScope.CurrentUser);
            var json = Encoding.UTF8.GetString(plainBytes);
            var accounts = JsonSerializer.Deserialize<List<SavedAccount>>(json, JsonOptions);
            return (accounts ?? new List<SavedAccount>())
                .Where(a => !string.IsNullOrWhiteSpace(a.UserId) && !string.IsNullOrWhiteSpace(a.Token))
                .OrderByDescending(a => a.LastUsedUtc)
                .ToList();
        }
        catch
        {
            return new List<SavedAccount>();
        }
    }

    public void SaveOrUpdateAccount(DiscordUser user, string token)
    {
        var cleanToken = token.Trim().Trim('"');
        if (string.IsNullOrWhiteSpace(user.Id) || string.IsNullOrWhiteSpace(cleanToken))
            return;

        SaveToken(cleanToken);

        var accounts = GetSavedAccounts();
        var existing = accounts.FirstOrDefault(a => string.Equals(a.UserId, user.Id, StringComparison.Ordinal));
        if (existing is not null)
        {
            existing.Username = user.Username;
            existing.DisplayName = user.DisplayName;
            existing.Handle = user.Handle;
            existing.AvatarUrl = user.AvatarUrl;
            existing.Token = cleanToken;
            existing.LastUsedUtc = DateTimeOffset.UtcNow;
        }
        else
        {
            accounts.Add(new SavedAccount
            {
                UserId = user.Id,
                Username = user.Username,
                DisplayName = user.DisplayName,
                Handle = user.Handle,
                AvatarUrl = user.AvatarUrl,
                Token = cleanToken,
                LastUsedUtc = DateTimeOffset.UtcNow
            });
        }

        PersistAccounts(accounts);
        AccountsChanged?.Invoke(this, EventArgs.Empty);
    }

    public void RemoveAccount(string userId)
    {
        var accounts = GetSavedAccounts();
        var removed = accounts.RemoveAll(a => string.Equals(a.UserId, userId, StringComparison.Ordinal)) > 0;
        if (!removed)
            return;

        if (accounts.Count == 0)
        {
            ClearToken();
        }
        else
        {
            PersistAccounts(accounts);
            var next = accounts.OrderByDescending(a => a.LastUsedUtc).First();
            SaveToken(next.Token);
        }

        AccountsChanged?.Invoke(this, EventArgs.Empty);
    }

    public void ClearToken()
    {
        try
        {
            if (File.Exists(ConfigFilePath))
                File.Delete(ConfigFilePath);
            if (File.Exists(AccountsFilePath))
                File.Delete(AccountsFilePath);
        }
        catch
        {
            // Ignore IO cleanup errors.
        }
        AccountsChanged?.Invoke(this, EventArgs.Empty);
    }

    private void PersistAccounts(List<SavedAccount> accounts)
    {
        var dir = Path.GetDirectoryName(AccountsFilePath);
        if (!string.IsNullOrWhiteSpace(dir))
            Directory.CreateDirectory(dir);

        var json = JsonSerializer.Serialize(accounts, JsonOptions);
        var plainBytes = Encoding.UTF8.GetBytes(json);
        var encrypted = ProtectedData.Protect(plainBytes, Entropy, DataProtectionScope.CurrentUser);
        File.WriteAllBytes(AccountsFilePath, encrypted);
    }
}
