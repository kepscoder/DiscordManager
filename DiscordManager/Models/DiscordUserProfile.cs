using System.Globalization;
using System.Text.Json.Serialization;

namespace DiscordManager.Models;

public sealed class DiscordUserProfileResponse
{
    [JsonPropertyName("user")]
    public DiscordUser? User { get; set; }

    [JsonPropertyName("user_profile")]
    public DiscordUserProfileDetail? UserProfile { get; set; }

    [JsonPropertyName("connected_accounts")]
    public List<DiscordConnectedAccount> ConnectedAccounts { get; set; } = new();

    [JsonPropertyName("badges")]
    public List<DiscordProfileBadge> Badges { get; set; } = new();

    [JsonPropertyName("premium_since")]
    public DateTimeOffset? PremiumSince { get; set; }

    [JsonPropertyName("premium_guild_since")]
    public DateTimeOffset? PremiumGuildSince { get; set; }

    [JsonPropertyName("premium_type")]
    public int? PremiumType { get; set; }

    [JsonPropertyName("mutual_guilds")]
    public List<DiscordMutualGuild> MutualGuilds { get; set; } = new();

    [JsonPropertyName("mutual_friends_count")]
    public int? MutualFriendsCount { get; set; }

    [JsonPropertyName("mutual_friends")]
    public List<DiscordUser> MutualFriends { get; set; } = new();
}

public sealed class DiscordUserProfileDetail
{
    [JsonPropertyName("bio")]
    public string? Bio { get; set; }

    [JsonPropertyName("pronouns")]
    public string? Pronouns { get; set; }

    [JsonPropertyName("banner")]
    public string? Banner { get; set; }

    [JsonPropertyName("accent_color")]
    public int? AccentColor { get; set; }
}

public sealed class DiscordConnectedAccount
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("verified")]
    public bool Verified { get; set; }

    [JsonIgnore]
    public string PlatformLabel => string.IsNullOrWhiteSpace(Type)
        ? "Account"
        : CultureInfo.InvariantCulture.TextInfo.ToTitleCase(Type.Replace('_', ' '));
}

public sealed class DiscordProfileBadge
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("icon")]
    public string? Icon { get; set; }
}

public sealed class DiscordMutualGuild
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("nick")]
    public string? Nick { get; set; }
}

public sealed class MutualGuildDisplayItem
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string IconUrl { get; set; } = string.Empty;
    public string Nickname { get; set; } = string.Empty;
    public bool HasNickname => !string.IsNullOrWhiteSpace(Nickname);
}
