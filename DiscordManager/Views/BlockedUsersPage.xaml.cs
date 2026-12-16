using DiscordManager.Models;
using DiscordManager.Services;
using DiscordManager.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DiscordManager.Views;

public sealed partial class BlockedUsersPage : Page
{
    public BlockedUsersViewModel ViewModel { get; }

    public BlockedUsersPage()
    {
        ViewModel = ServiceLocator.BlockedUsersVm;
        InitializeComponent();
        ViewModel.SyncBlockedFromState();
    }

    public InfoBarSeverity GetSeverity(bool isError) =>
        isError ? InfoBarSeverity.Error : InfoBarSeverity.Success;

    private async void UnblockSingle_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is DiscordRelationship user)
        {
            await ViewModel.UnblockUserAsync(user);
        }
    }

    private async void UnblockAll_Click(object sender, RoutedEventArgs e)
    {
        var count = ViewModel.State.BlockedCount;
        if (count <= 0) return;

        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = ViewModel.Loc.Get("UnblockAllConfirmTitle"),
            Content = ViewModel.Loc.Format("UnblockAllConfirmMsg", count),
            PrimaryButtonText = ViewModel.Loc.Get("Confirm"),
            CloseButtonText = ViewModel.Loc.Get("Cancel"),
            DefaultButton = ContentDialogButton.Close
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            await ViewModel.UnblockAllAsync();
        }
    }
}
