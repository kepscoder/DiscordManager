namespace DiscordManager.Models;

public sealed class AppSettings
{
    public string Language { get; set; } = "tr-TR";
    public int DeleteDelayMs { get; set; } = 1200;
    public bool RememberToken { get; set; } = true;
    public bool HideWhitelistedInLists { get; set; } = false;
    public List<WhitelistEntry> Whitelist { get; set; } = new();
}

public sealed class WhitelistEntry
{
    public string Id { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Kind { get; set; } = "User"; // "Channel" or "User"
    public string AddedAt { get; set; } = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

    public string DisplayLabel => string.IsNullOrWhiteSpace(Label) ? Id : Label;
}
