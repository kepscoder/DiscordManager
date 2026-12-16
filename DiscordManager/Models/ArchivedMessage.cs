namespace DiscordManager.Models;

public sealed class ArchivedMessage
{
    public string MessageId { get; set; } = string.Empty;
    public string ChannelId { get; set; } = string.Empty;
    public string ChannelName { get; set; } = string.Empty;
    public string AuthorId { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
    public string AttachmentUrls { get; set; } = string.Empty;

    public string FormattedTimestamp
    {
        get
        {
            if (DateTimeOffset.TryParse(Timestamp, out var dto))
            {
                return dto.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
            }
            return Timestamp;
        }
    }

    public bool HasAttachments => !string.IsNullOrWhiteSpace(AttachmentUrls);

    public string DisplayContent =>
        !string.IsNullOrWhiteSpace(Content)
            ? Content
            : (HasAttachments ? "[Attachment]" : "[Empty]");
}

public sealed class ArchivedChannelSummary
{
    public string ChannelId { get; set; } = string.Empty;
    public string ChannelName { get; set; } = string.Empty;
    public int MessageCount { get; set; }
    public string LastTimestamp { get; set; } = string.Empty;

    public string DisplayLabel => $"{ChannelName} ({MessageCount})";
}
