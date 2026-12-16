using DiscordManager.Models;
using DiscordManager.Services;
using DiscordManager.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace DiscordManager.Views;

public sealed partial class SessionsPage : Page
{
    private static readonly SolidColorBrush GreenBrush = new(Color.FromArgb(0xFF, 0x22, 0xC5, 0x5E));
    private static readonly SolidColorBrush RedBrush = new(Color.FromArgb(0xFF, 0xE0, 0x48, 0x4D));
    private static readonly SolidColorBrush MutedBrush = new(Color.FromArgb(0xFF, 0x88, 0x91, 0xA6));
    private static readonly SolidColorBrush ChipActiveBg = new(Color.FromArgb(0xFF, 0x1A, 0x1F, 0x38));
    private static readonly SolidColorBrush ChipInactiveBg = new(Color.FromArgb(0x00, 0x00, 0x00, 0x00));
    private static readonly SolidColorBrush ChipActiveFg = new(Color.FromArgb(0xFF, 0x8F, 0x9B, 0xFF));

    public SessionsViewModel ViewModel { get; }

    public SessionsPage()
    {
        ViewModel = ServiceLocator.SessionsVm;
        InitializeComponent();
        _ = ViewModel.RefreshAsync();
    }

    public InfoBarSeverity GetSeverity(bool isError) =>
        isError ? InfoBarSeverity.Error : InfoBarSeverity.Success;

    public Brush GetMfaBrush(bool hasMfa) => hasMfa ? GreenBrush : RedBrush;
    public Brush GetChipBg(bool isActive) => isActive ? ChipActiveBg : ChipInactiveBg;
    public Brush GetChipFg(bool isActive) => isActive ? ChipActiveFg : MutedBrush;

    private async void LogoutSingleSession_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is SessionDisplayItem item)
        {
            var confirm = new ContentDialog
            {
                XamlRoot = XamlRoot,
                Title = ViewModel.Loc.Get("SessionLogoutConfirmTitle"),
                Content = ViewModel.Loc.Format("SessionLogoutConfirmMsg", item.Title, item.Location),
                PrimaryButtonText = ViewModel.Loc.Get("Confirm"),
                CloseButtonText = ViewModel.Loc.Get("Cancel"),
                DefaultButton = ContentDialogButton.Close
            };

            if (await confirm.ShowAsync() == ContentDialogResult.Primary)
            {
                await ExecuteLogoutFlowAsync(new List<string> { item.IdHash });
            }
        }
    }

    private async void LogoutAllOther_Click(object sender, RoutedEventArgs e)
    {
        var hashes = ViewModel.GetOtherSessionHashes();
        if (hashes.Count == 0) return;

        var confirm = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = ViewModel.Loc.Get("SessionLogoutConfirmTitle"),
            Content = ViewModel.Loc.Format("SessionLogoutAllConfirmMsg", hashes.Count),
            PrimaryButtonText = ViewModel.Loc.Get("Confirm"),
            CloseButtonText = ViewModel.Loc.Get("Cancel"),
            DefaultButton = ContentDialogButton.Close
        };

        if (await confirm.ShowAsync() == ContentDialogResult.Primary)
        {
            await ExecuteLogoutFlowAsync(hashes);
        }
    }

    private async Task ExecuteLogoutFlowAsync(List<string> hashes)
    {
        var result = await ViewModel.TryLogoutSessionsAsync(hashes);
        if (result.Succeeded) return;

        if (!result.RequiresPassword && !result.RequiresMfa)
            return;

        // Discord asked for password or MFA verification
        var passwordBox = new PasswordBox
        {
            PlaceholderText = ViewModel.Loc.Get("SessionPasswordPlaceholder"),
            PasswordRevealMode = PasswordRevealMode.Peek
        };

        var totpBox = new TextBox
        {
            PlaceholderText = ViewModel.Loc.Get("SessionTotpPlaceholder"),
            Visibility = result.RequiresMfa ? Visibility.Visible : Visibility.Collapsed
        };

        var panel = new StackPanel { Spacing = 10, MinWidth = 360 };
        panel.Children.Add(new TextBlock
        {
            Text = result.RequiresMfa
                ? ViewModel.Loc.Get("SessionVerifyMfaDesc")
                : ViewModel.Loc.Get("SessionVerifyPasswordDesc"),
            TextWrapping = TextWrapping.Wrap,
            FontSize = 12,
            Foreground = MutedBrush
        });
        panel.Children.Add(passwordBox);
        if (result.RequiresMfa)
        {
            panel.Children.Add(totpBox);
        }

        var verifyDialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = ViewModel.Loc.Get("SessionVerifyTitle"),
            Content = panel,
            PrimaryButtonText = ViewModel.Loc.Get("Confirm"),
            CloseButtonText = ViewModel.Loc.Get("Cancel"),
            DefaultButton = ContentDialogButton.Primary
        };

        if (await verifyDialog.ShowAsync() == ContentDialogResult.Primary)
        {
            await ViewModel.TryLogoutSessionsAsync(
                hashes,
                passwordBox.Password,
                result.MfaTicket,
                totpBox.Text);
        }
    }
}
