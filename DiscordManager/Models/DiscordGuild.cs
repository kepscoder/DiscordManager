using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace DiscordManager.Models;

public sealed class DiscordGuild
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("icon")]
    public string? Icon { get; set; }

    [JsonPropertyName("owner")]
    public bool Owner { get; set; }

    [JsonPropertyName("permissions")]
    public string? Permissions { get; set; }

    [JsonIgnore]
    public string IconUrl
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(Icon) && !string.IsNullOrWhiteSpace(Id))
            {
                var ext = Icon.StartsWith("a_", StringComparison.Ordinal) ? "gif" : "png";
                return $"https://cdn.discordapp.com/icons/{Id}/{Icon}.{ext}?size=128";
            }
            return string.Empty;
        }
    }

    [JsonIgnore]
    public string Subtitle => $"ID: {Id}";
}

public sealed class DiscordGuildChannel
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("guild_id")]
    public string? GuildId { get; set; }

    /// <summary>
    /// 0 = Guild Text, 5 = Guild Announcement
    /// </summary>
    [JsonPropertyName("type")]
    public int Type { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("position")]
    public int Position { get; set; }

    [JsonPropertyName("topic")]
    public string? Topic { get; set; }

    [JsonIgnore]
    public bool IsTextChannel => Type == 0 || Type == 5;

    [JsonIgnore]
    public string DisplayName => $"# {Name}";
}

public partial class SelectableGuildItem : ObservableObject
{
    public DiscordGuild Guild { get; }

    [ObservableProperty]
    private bool _isSelected;

    [ObservableProperty]
    private bool _isWhitelisted;

    public SelectableGuildItem(DiscordGuild guild, bool isWhitelisted)
    {
        Guild = guild;
        _isWhitelisted = isWhitelisted;
    }

    public string Id => Guild.Id;
    public string Name => Guild.Name;
    public string Subtitle => Guild.Subtitle;
    public string IconUrl => Guild.IconUrl;
    public bool IsOwner => Guild.Owner;
    public bool CanLeave => !IsOwner && !IsWhitelisted;

    partial void OnIsWhitelistedChanged(bool value)
    {
        OnPropertyChanged(nameof(CanLeave));
    }
}
