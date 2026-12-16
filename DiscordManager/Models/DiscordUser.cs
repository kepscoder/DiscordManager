using System.Globalization;
using System.Text.Json.Serialization;

namespace DiscordManager.Models;

public sealed class DiscordUser
{
    private const long DiscordEpochMs = 1420070400000L;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;

    [JsonPropertyName("global_name")]
    public string? GlobalName { get; set; }

    [JsonPropertyName("discriminator")]
    public string? Discriminator { get; set; }

    [JsonPropertyName("avatar")]
    public string? Avatar { get; set; }

    [JsonPropertyName("banner")]
    public string? Banner { get; set; }

    [JsonPropertyName("banner_color")]
    public string? BannerColor { get; set; }

    [JsonPropertyName("accent_color")]
    public int? AccentColor { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("phone")]
    public string? Phone { get; set; }

    [JsonPropertyName("verified")]
    public bool Verified { get; set; }

    [JsonPropertyName("mfa_enabled")]
    public bool MfaEnabled { get; set; }

    [JsonPropertyName("locale")]
    public string? Locale { get; set; }

    /// <summary>
    /// 0 = None, 1 = Nitro Classic, 2 = Nitro, 3 = Nitro Basic
    /// </summary>
    [JsonPropertyName("premium_type")]
    public int PremiumType { get; set; }

    [JsonPropertyName("bio")]
    public string? Bio { get; set; }

    [JsonIgnore]
    public string DisplayName => !string.IsNullOrWhiteSpace(GlobalName) ? GlobalName : Username;

    [JsonIgnore]
    public string Handle =>
        string.IsNullOrEmpty(Discriminator) || Discriminator == "0"
            ? $"@{Username}"
            : $"{Username}#{Discriminator}";

    [JsonIgnore]
    public bool HasNitro => PremiumType > 0;

    [JsonIgnore]
    public bool HasPhone => !string.IsNullOrWhiteSpace(Phone);

    [JsonIgnore]
    public string AvatarUrl
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(Avatar) && !string.IsNullOrWhiteSpace(Id))
            {
                var ext = Avatar.StartsWith("a_", StringComparison.Ordinal) ? "gif" : "png";
                return $"https://cdn.discordapp.com/avatars/{Id}/{Avatar}.{ext}?size=256";
            }

            if (ulong.TryParse(Id, out var numericId))
            {
                var index = (int)((numericId >> 22) % 6);
                return $"https://cdn.discordapp.com/embed/avatars/{index}.png";
            }

            return "https://cdn.discordapp.com/embed/avatars/0.png";
        }
    }

    [JsonIgnore]
    public string? BannerUrl
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(Banner) && !string.IsNullOrWhiteSpace(Id))
            {
                var ext = Banner.StartsWith("a_", StringComparison.Ordinal) ? "gif" : "png";
                return $"https://cdn.discordapp.com/banners/{Id}/{Banner}.{ext}?size=600";
            }
            return null;
        }
    }

    [JsonIgnore]
    public bool HasBannerImage => !string.IsNullOrWhiteSpace(BannerUrl);

    [JsonIgnore]
    public string MaskedEmail
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Email)) return "-";
            var atIndex = Email.IndexOf('@');
            if (atIndex <= 0) return Email;

            var local = Email[..atIndex];
            var domain = Email[atIndex..];
            var visibleCount = Math.Min(2, local.Length);
            return $"{local[..visibleCount]}***{domain}";
        }
    }

    [JsonIgnore]
    public DateTimeOffset? CreatedAtUtc
    {
        get
        {
            if (ulong.TryParse(Id, out var snowflake))
            {
                var timestampMs = (long)(snowflake >> 22) + DiscordEpochMs;
                if (timestampMs > DiscordEpochMs)
                {
                    return DateTimeOffset.FromUnixTimeMilliseconds(timestampMs);
                }
            }
            return null;
        }
    }

    [JsonIgnore]
    public int AccountAgeDays
    {
        get
        {
            var created = CreatedAtUtc;
            if (created is null) return 0;
            return Math.Max(0, (int)(DateTimeOffset.UtcNow - created.Value).TotalDays);
        }
    }

    public string FormatShortAge(bool isTurkish)
    {
        var created = CreatedAtUtc;
        if (created is null) return "-";

        var now = DateTimeOffset.UtcNow;
        var totalDays = Math.Max(0, (int)(now - created.Value).TotalDays);
        var years = totalDays / 365;
        var months = (totalDays % 365) / 30;

        if (years > 0)
        {
            return isTurkish ? $"{years}y {months}a" : $"{years}y {months}m";
        }

        if (months > 0)
        {
            var remDays = (totalDays % 365) % 30;
            return isTurkish ? $"{months}a {remDays}g" : $"{months}m {remDays}d";
        }

        return isTurkish ? $"{totalDays}g" : $"{totalDays}d";
    }

    public string FormatCreatedDate(bool isTurkish)
    {
        var created = CreatedAtUtc;
        if (created is null) return "-";

        var culture = isTurkish ? new CultureInfo("tr-TR") : new CultureInfo("en-US");
        return created.Value.ToLocalTime().ToString("d MMMM yyyy", culture);
    }

    public string FormatAccountAgeDays(bool isTurkish)
    {
        var days = AccountAgeDays;
        return isTurkish ? $"{days} gün" : $"{days} days";
    }

    [JsonIgnore]
    public string ShortId =>
        Id.Length > 14 ? $"{Id[..12]}..." : Id;
}
