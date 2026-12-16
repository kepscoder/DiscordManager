using System.Text.Json.Serialization;

namespace DiscordManager.Models;

public sealed class DiscordChannel
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// 1 = DM, 3 = Group DM
    /// </summary>
    [JsonPropertyName("type")]
    public int Type { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("icon")]
    public string? Icon { get; set; }

    [JsonPropertyName("owner_id")]
    public string? OwnerId { get; set; }

    [JsonPropertyName("last_message_id")]
    public string? LastMessageId { get; set; }

    [JsonPropertyName("recipients")]
    public List<DiscordUser> Recipients { get; set; } = new();

    [JsonIgnore]
    public bool IsGroupDm => Type == 3;

    [JsonIgnore]
    public bool IsDirectMessage => Type == 1;

    [JsonIgnore]
    public int MemberCount => Recipients.Count + 1;

    [JsonIgnore]
    public string DisplayName
    {
        get
        {
            if (IsGroupDm)
            {
                if (!string.IsNullOrWhiteSpace(Name))
                    return Name;

                if (Recipients.Count > 0)
                    return string.Join(", ", Recipients.Select(r => r.DisplayName));

                return $"Group ({Id})";
            }

            var recipient = Recipients.FirstOrDefault();
            return recipient?.DisplayName ?? $"DM ({Id})";
        }
    }

    [JsonIgnore]
    public string Subtitle
    {
        get
        {
            if (IsGroupDm)
            {
                return $"ID: {Id}";
            }

            var recipient = Recipients.FirstOrDefault();
            return recipient is not null
                ? $"{recipient.Handle}  •  ID: {Id}"
                : $"ID: {Id}";
        }
    }

    [JsonIgnore]
    public string PrimaryRecipientId => Recipients.FirstOrDefault()?.Id ?? string.Empty;

    [JsonIgnore]
    public string IconUrl
    {
        get
        {
            if (IsGroupDm)
            {
                if (!string.IsNullOrWhiteSpace(Icon) && !string.IsNullOrWhiteSpace(Id))
                {
                    return $"https://cdn.discordapp.com/channel-icons/{Id}/{Icon}.png?size=128";
                }

                var first = Recipients.FirstOrDefault();
                return first?.AvatarUrl ?? "https://cdn.discordapp.com/embed/avatars/1.png";
            }

            var recipient = Recipients.FirstOrDefault();
            return recipient?.AvatarUrl ?? "https://cdn.discordapp.com/embed/avatars/0.png";
        }
    }

    [JsonIgnore]
    public string Initials
    {
        get
        {
            var name = DisplayName.Trim();
            if (string.IsNullOrEmpty(name)) return "?";
            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
                return $"{char.ToUpperInvariant(parts[0][0])}{char.ToUpperInvariant(parts[1][0])}";
            return name.Length >= 2 ? name[..2].ToUpperInvariant() : name.ToUpperInvariant();
        }
    }
}
