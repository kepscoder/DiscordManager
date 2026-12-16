using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;

namespace DiscordManager.Models;

public sealed class SavedAccount
{
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Handle { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public DateTimeOffset LastUsedUtc { get; set; } = DateTimeOffset.UtcNow;
}

public partial class AccountProfileItem : ObservableObject
{
    public SavedAccount Account { get; }

    [ObservableProperty]
    private bool _isActive;

    public ImageSource? AvatarImage { get; }

    public AccountProfileItem(SavedAccount account, bool isActive)
    {
        Account = account;
        _isActive = isActive;

        if (!string.IsNullOrWhiteSpace(account.AvatarUrl) && Uri.TryCreate(account.AvatarUrl, UriKind.Absolute, out var uri))
        {
            try
            {
                AvatarImage = new BitmapImage(uri);
            }
            catch
            {
                AvatarImage = null;
            }
        }
    }

    public string UserId => Account.UserId;
    public string DisplayName => Account.DisplayName;
    public string Handle => Account.Handle;
    public string AvatarUrl => Account.AvatarUrl;
    public Visibility ActiveBadgeVisibility => IsActive ? Visibility.Visible : Visibility.Collapsed;

    partial void OnIsActiveChanged(bool value)
    {
        OnPropertyChanged(nameof(ActiveBadgeVisibility));
    }
}
