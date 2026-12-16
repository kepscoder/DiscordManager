using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.UI;

namespace DiscordManager.Models;

public sealed class DiscordSessionsResponse
{
    [JsonPropertyName("user_sessions")]
    public List<DiscordAuthSession> UserSessions { get; set; } = new();
}

public sealed class DiscordAuthSession
{
    [JsonPropertyName("id_hash")]
    public string IdHash { get; set; } = string.Empty;

    [JsonPropertyName("approx_last_used_time")]
    public DateTimeOffset? ApproxLastUsedTime { get; set; }

    [JsonPropertyName("client_info")]
    public DiscordSessionClientInfo ClientInfo { get; set; } = new();
}

public sealed class DiscordSessionClientInfo
{
    [JsonPropertyName("os")]
    public string Os { get; set; } = string.Empty;

    [JsonPropertyName("platform")]
    public string Platform { get; set; } = string.Empty;

    [JsonPropertyName("location")]
    public string Location { get; set; } = string.Empty;
}

public sealed class SessionLogoutResult
{
    public bool Succeeded { get; set; }
    public bool RequiresPassword { get; set; }
    public bool RequiresMfa { get; set; }
    public string? MfaTicket { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
}

public enum DevicePrimaryLogo
{
    Windows,
    Android,
    Apple,
    Linux,
    Chrome,
    Firefox,
    Edge,
    Safari,
    Opera,
    Brave,
    GenericBrowser,
    GenericDesktop
}

public enum DeviceCategory
{
    Desktop,
    Mobile,
    Browser
}

public enum CornerBadgeKind
{
    None,
    DiscordClient,
    WindowsOs,
    AppleOs,
    AndroidOs,
    LinuxOs
}

public partial class SessionDisplayItem : ObservableObject
{
    private static readonly ConcurrentDictionary<string, ImageSource?> IconCache = new(StringComparer.OrdinalIgnoreCase);

    private static readonly SolidColorBrush WindowsBg = new(Color.FromArgb(0x20, 0x38, 0xBD, 0xF8));
    private static readonly SolidColorBrush AndroidBg = new(Color.FromArgb(0x20, 0x3D, 0xDC, 0x84));
    private static readonly SolidColorBrush AppleBg = new(Color.FromArgb(0x1E, 0xE2, 0xE8, 0xF0));
    private static readonly SolidColorBrush LinuxBg = new(Color.FromArgb(0x20, 0xF9, 0x73, 0x16));
    private static readonly SolidColorBrush ChromeBg = new(Color.FromArgb(0x20, 0x42, 0x85, 0xF4));
    private static readonly SolidColorBrush FirefoxBg = new(Color.FromArgb(0x22, 0xFF, 0x71, 0x39));
    private static readonly SolidColorBrush EdgeBg = new(Color.FromArgb(0x22, 0x00, 0x78, 0xD4));
    private static readonly SolidColorBrush SafariBg = new(Color.FromArgb(0x22, 0x0F, 0xB5, 0xEE));
    private static readonly SolidColorBrush OperaBg = new(Color.FromArgb(0x22, 0xFF, 0x1B, 0x2D));
    private static readonly SolidColorBrush BraveBg = new(Color.FromArgb(0x22, 0xFB, 0x54, 0x2B));
    private static readonly SolidColorBrush BrowserBg = new(Color.FromArgb(0x22, 0xA7, 0x8B, 0xFA));
    private static readonly SolidColorBrush GenericBg = new(Color.FromArgb(0x22, 0x58, 0x65, 0xF2));

    private static readonly SolidColorBrush ActiveCardBorder = new(Color.FromArgb(0x55, 0x22, 0xC5, 0x5E));
    private static readonly SolidColorBrush DefaultCardBorder = new(Color.FromArgb(0xFF, 0x1C, 0x20, 0x32));

    public DiscordAuthSession Session { get; }
    public bool IsMostRecent { get; }
    public DevicePrimaryLogo PrimaryLogo { get; }
    public DeviceCategory Category { get; }
    public CornerBadgeKind CornerBadge { get; }

    public ImageSource? PrimaryLogoImage { get; }
    public ImageSource? CornerBadgeImage { get; }

    [ObservableProperty]
    private string _lastSeenDisplay = "-";

    [ObservableProperty]
    private string _categoryBadgeText = string.Empty;

    public SessionDisplayItem(DiscordAuthSession session, bool isMostRecent, bool isTurkish)
    {
        Session = session;
        IsMostRecent = isMostRecent;
        (PrimaryLogo, Category, CornerBadge) = DetectDevice(session.ClientInfo.Os, session.ClientInfo.Platform);
        Location = FormatLocation(session.ClientInfo.Location);
        PrimaryLogoImage = LoadIcon(GetPrimaryIconFileName(PrimaryLogo));
        CornerBadgeImage = CornerBadge != CornerBadgeKind.None ? LoadIcon(GetCornerIconFileName(CornerBadge)) : null;
        UpdateLocalizedText(isTurkish);
    }

    public string IdHash => Session.IdHash;
    public string ShortHash => IdHash.Length > 10 ? $"#{IdHash[..10]}" : IdHash;
    public string Os => string.IsNullOrWhiteSpace(Session.ClientInfo.Os) ? "Unknown OS" : Session.ClientInfo.Os;
    public string Platform => string.IsNullOrWhiteSpace(Session.ClientInfo.Platform) ? "Discord" : Session.ClientInfo.Platform;
    public string Title => $"{Os}  •  {Platform}";
    public string Location { get; }

    public bool HasCornerBadge => CornerBadgeImage is not null;
    public Brush CardBorderBrush => IsMostRecent ? ActiveCardBorder : DefaultCardBorder;

    public Brush LogoBackground => PrimaryLogo switch
    {
        DevicePrimaryLogo.Windows => WindowsBg,
        DevicePrimaryLogo.Android => AndroidBg,
        DevicePrimaryLogo.Apple => AppleBg,
        DevicePrimaryLogo.Linux => LinuxBg,
        DevicePrimaryLogo.Chrome => ChromeBg,
        DevicePrimaryLogo.Firefox => FirefoxBg,
        DevicePrimaryLogo.Edge => EdgeBg,
        DevicePrimaryLogo.Safari => SafariBg,
        DevicePrimaryLogo.Opera => OperaBg,
        DevicePrimaryLogo.Brave => BraveBg,
        DevicePrimaryLogo.GenericBrowser => BrowserBg,
        _ => GenericBg
    };

    private static string GetPrimaryIconFileName(DevicePrimaryLogo logo) => logo switch
    {
        DevicePrimaryLogo.Windows => "windows.png",
        DevicePrimaryLogo.Android => "android.png",
        DevicePrimaryLogo.Apple => "apple.png",
        DevicePrimaryLogo.Linux => "linux.png",
        DevicePrimaryLogo.Chrome => "chrome.png",
        DevicePrimaryLogo.Firefox => "firefox.png",
        DevicePrimaryLogo.Edge => "edge.png",
        DevicePrimaryLogo.Safari => "safari.png",
        DevicePrimaryLogo.Opera => "opera.png",
        DevicePrimaryLogo.Brave => "brave.png",
        DevicePrimaryLogo.GenericBrowser => "web.png",
        _ => "discord.png"
    };

    private static string GetCornerIconFileName(CornerBadgeKind badge) => badge switch
    {
        CornerBadgeKind.DiscordClient => "discord.png",
        CornerBadgeKind.WindowsOs => "windows.png",
        CornerBadgeKind.AppleOs => "apple.png",
        CornerBadgeKind.AndroidOs => "android.png",
        CornerBadgeKind.LinuxOs => "linux.png",
        _ => "discord.png"
    };

    private static ImageSource? LoadIcon(string fileName)
    {
        return IconCache.GetOrAdd(fileName, static name =>
        {
            var fullPath = Path.Combine(AppContext.BaseDirectory, "Assets", "Icons", name);
            if (!File.Exists(fullPath))
                return null;

            try
            {
                return new BitmapImage(new Uri(fullPath));
            }
            catch
            {
                return null;
            }
        });
    }

    private static (DevicePrimaryLogo Logo, DeviceCategory Category, CornerBadgeKind Badge) DetectDevice(string? osRaw, string? platformRaw)
    {
        var os = (osRaw ?? string.Empty).Trim().ToLowerInvariant();
        var platform = (platformRaw ?? string.Empty).Trim().ToLowerInvariant();

        var osCorner = CornerBadgeKind.None;
        if (os.Contains("win")) osCorner = CornerBadgeKind.WindowsOs;
        else if (os.Contains("mac") || os.Contains("osx") || os.Contains("os x") || os.Contains("ios") || os.Contains("iphone") || os.Contains("ipad")) osCorner = CornerBadgeKind.AppleOs;
        else if (os.Contains("android")) osCorner = CornerBadgeKind.AndroidOs;
        else if (os.Contains("linux") || os.Contains("ubuntu") || os.Contains("debian") || os.Contains("fedora") || os.Contains("arch")) osCorner = CornerBadgeKind.LinuxOs;

        // Authentic browser logo + OS corner badge
        if (platform.Contains("chrome") || platform.Contains("chromium"))
            return (DevicePrimaryLogo.Chrome, DeviceCategory.Browser, osCorner);
        if (platform.Contains("firefox"))
            return (DevicePrimaryLogo.Firefox, DeviceCategory.Browser, osCorner);
        if (platform.Contains("edge"))
            return (DevicePrimaryLogo.Edge, DeviceCategory.Browser, osCorner);
        if (platform.Contains("safari"))
            return (DevicePrimaryLogo.Safari, DeviceCategory.Browser, osCorner);
        if (platform.Contains("opera"))
            return (DevicePrimaryLogo.Opera, DeviceCategory.Browser, osCorner);
        if (platform.Contains("brave"))
            return (DevicePrimaryLogo.Brave, DeviceCategory.Browser, osCorner);
        if (platform.Contains("vivaldi") || platform.Contains("browser") || platform.Contains("web"))
            return (DevicePrimaryLogo.GenericBrowser, DeviceCategory.Browser, osCorner);

        var isDiscordApp = platform.Contains("discord");
        var clientCorner = isDiscordApp ? CornerBadgeKind.DiscordClient : CornerBadgeKind.None;

        // Mobile OS
        if (os.Contains("android") || platform.Contains("android"))
            return (DevicePrimaryLogo.Android, DeviceCategory.Mobile, clientCorner);

        if (os.Contains("ios") || os.Contains("iphone") || os.Contains("ipad") || platform.Contains("ios"))
            return (DevicePrimaryLogo.Apple, DeviceCategory.Mobile, clientCorner);

        // Desktop OS
        if (os.Contains("win"))
            return (DevicePrimaryLogo.Windows, DeviceCategory.Desktop, clientCorner);

        if (os.Contains("mac") || os.Contains("osx") || os.Contains("os x") || os.Contains("darwin"))
            return (DevicePrimaryLogo.Apple, DeviceCategory.Desktop, clientCorner);

        if (os.Contains("linux") || os.Contains("ubuntu") || os.Contains("debian") || os.Contains("fedora") || os.Contains("arch"))
            return (DevicePrimaryLogo.Linux, DeviceCategory.Desktop, clientCorner);

        return (DevicePrimaryLogo.GenericDesktop, DeviceCategory.Desktop, clientCorner);
    }

    private static string FormatLocation(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return "-";
        var parts = raw.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Trim())
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .ToList();

        var deduped = new List<string>();
        foreach (var part in parts)
        {
            if (deduped.Count == 0 || !string.Equals(deduped[^1], part, StringComparison.OrdinalIgnoreCase))
            {
                deduped.Add(part);
            }
        }

        return deduped.Count > 0 ? string.Join(", ", deduped) : "-";
    }

    public void UpdateLocalizedText(bool isTurkish)
    {
        CategoryBadgeText = Category switch
        {
            DeviceCategory.Browser => isTurkish ? "TARAYICI" : "BROWSER",
            DeviceCategory.Mobile => isTurkish ? "MOBİL" : "MOBILE",
            _ => isTurkish ? "MASAÜSTÜ" : "DESKTOP"
        };

        if (Session.ApproxLastUsedTime is null)
        {
            LastSeenDisplay = "-";
            return;
        }

        var local = Session.ApproxLastUsedTime.Value.ToLocalTime();
        var diff = DateTimeOffset.Now - local;
        var culture = isTurkish ? new CultureInfo("tr-TR") : new CultureInfo("en-US");
        var exact = local.ToString("d MMM yyyy HH:mm", culture);

        string relative;
        if (diff.TotalMinutes < 2)
            relative = isTurkish ? "Az önce" : "Just now";
        else if (diff.TotalHours < 1)
            relative = isTurkish ? $"{(int)diff.TotalMinutes} dk önce" : $"{(int)diff.TotalMinutes}m ago";
        else if (diff.TotalDays < 1)
            relative = isTurkish ? $"{(int)diff.TotalHours} sa önce" : $"{(int)diff.TotalHours}h ago";
        else
            relative = isTurkish ? $"{(int)diff.TotalDays} gün önce" : $"{(int)diff.TotalDays}d ago";

        LastSeenDisplay = $"{relative}  •  {exact}";
    }
}
