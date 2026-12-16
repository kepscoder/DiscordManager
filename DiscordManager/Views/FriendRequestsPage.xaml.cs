using DiscordManager.Models;
using DiscordManager.Services;
using DiscordManager.ViewModels;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace DiscordManager.Views;

public sealed partial class FriendRequestsPage : Page
{
    private static readonly SolidColorBrush TabActiveBg = new(Color.FromArgb(0xFF, 0x18, 0x1D, 0x35));
    private static readonly SolidColorBrush TabInactiveBg = new(Colors.Transparent);
    private static readonly SolidColorBrush TabActiveFg = new(Colors.White);
    private static readonly SolidColorBrush TabInactiveFg = new(Color.FromArgb(0xFF, 0x88, 0x91, 0xA6));

    public FriendRequestsViewModel ViewModel { get; }

    public FriendRequestsPage()
    {
        ViewModel = ServiceLocator.FriendRequestsVm;
        InitializeComponent();
        ViewModel.SyncFromState();
    }

    public InfoBarSeverity GetSeverity(bool isError) =>
        isError ? InfoBarSeverity.Error : InfoBarSeverity.Success;

    public Brush GetTabBg(bool isActive) => isActive ? TabActiveBg : TabInactiveBg;
    public Brush GetTabFg(bool isActive) => isActive ? TabActiveFg : TabInactiveFg;

    private async void AcceptIncoming_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is DiscordRelationship req)
            await ViewModel.AcceptRequestAsync(req);
    }

    private async void DeclineIncoming_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is DiscordRelationship req)
            await ViewModel.DeclineOrCancelRequestAsync(req);
    }

    private async void BlockIncoming_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is DiscordRelationship req)
        {
            var dialog = new ContentDialog
            {
                XamlRoot = XamlRoot,
                Title = ViewModel.Loc.Get("BlockUserConfirmTitle"),
                Content = ViewModel.Loc.Format("BlockUserConfirmMsg", req.DisplayName),
                PrimaryButtonText = ViewModel.Loc.Get("Confirm"),
                CloseButtonText = ViewModel.Loc.Get("Cancel"),
                DefaultButton = ContentDialogButton.Close
            };
            if (await dialog.ShowAsync() == ContentDialogResult.Primary)
                await ViewModel.BlockRequestUserAsync(req);
        }
    }

    private async void CancelOutgoing_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is DiscordRelationship req)
            await ViewModel.DeclineOrCancelRequestAsync(req);
    }

    private async void AcceptAll_Click(object sender, RoutedEventArgs e)
    {
        if (ViewModel.IncomingCount <= 0) return;
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = ViewModel.Loc.Get("RequestsBatchConfirmTitle"),
            Content = ViewModel.Loc.Format("AcceptAllConfirmMsg", ViewModel.IncomingCount),
            PrimaryButtonText = ViewModel.Loc.Get("Confirm"),
            CloseButtonText = ViewModel.Loc.Get("Cancel"),
            DefaultButton = ContentDialogButton.Close
        };
        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            await ViewModel.AcceptAllIncomingAsync();
    }

    private async void CancelAllOutgoing_Click(object sender, RoutedEventArgs e)
    {
        if (ViewModel.OutgoingCount <= 0) return;
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = ViewModel.Loc.Get("RequestsBatchConfirmTitle"),
            Content = ViewModel.Loc.Format("CancelAllOutgoingConfirmMsg", ViewModel.OutgoingCount),
            PrimaryButtonText = ViewModel.Loc.Get("Confirm"),
            CloseButtonText = ViewModel.Loc.Get("Cancel"),
            DefaultButton = ContentDialogButton.Close
        };
        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            await ViewModel.CancelAllOutgoingAsync();
    }
}
