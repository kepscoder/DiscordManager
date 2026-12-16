using System.Text.Json.Serialization;

namespace DiscordManager.Models;

public sealed class DiscordMessage
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("channel_id")]
    public string ChannelId { get; set; } = string.Empty;

    /// <summary>
    /// Deletable user message types: 0 (Default) and 19 (Reply).
    /// </summary>
    [JsonPropertyName("type")]
    public int Type { get; set; }

    [JsonPropertyName("content")]
    public string Content { get; set; } = string.Empty;

    [JsonPropertyName("timestamp")]
    public DateTimeOffset Timestamp { get; set; }

    [JsonPropertyName("author")]
    public DiscordUser? Author { get; set; }

    [JsonPropertyName("attachments")]
    public List<DiscordAttachment> Attachments { get; set; } = new();

    [JsonIgnore]
    public bool IsDeletableType => Type == 0 || Type == 19;
}

public sealed class DiscordAttachment
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("filename")]
    public string Filename { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("size")]
    public long Size { get; set; }

    [JsonPropertyName("content_type")]
    public string? ContentType { get; set; }
}
