using System.Text.Json.Serialization;

namespace DiscordManager.Models;

public sealed class DiscordRelationship
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// 1 = Friend, 2 = Blocked, 3 = Incoming Request, 4 = Outgoing Request
    /// </summary>
    [JsonPropertyName("type")]
    public int Type { get; set; }

    [JsonPropertyName("nickname")]
    public string? Nickname { get; set; }

    [JsonPropertyName("user")]
    public DiscordUser User { get; set; } = new();

    [JsonIgnore]
    public string DisplayName => !string.IsNullOrWhiteSpace(Nickname) ? Nickname : User.DisplayName;

    [JsonIgnore]
    public string Handle => User.Handle;

    [JsonIgnore]
    public string AvatarUrl => User.AvatarUrl;

    [JsonIgnore]
    public string UserId => !string.IsNullOrWhiteSpace(User.Id) ? User.Id : Id;
}
