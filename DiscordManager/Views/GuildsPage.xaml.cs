using DiscordManager.Models;
using DiscordManager.Services;
using DiscordManager.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DiscordManager.Views;

public sealed partial class GuildsPage : Page
{
    public GuildsViewModel ViewModel { get; }

    public GuildsPage()
    {
        ViewModel = ServiceLocator.GuildsVm;
        InitializeComponent();
        ViewModel.SyncGuildsFromState();
    }

    public InfoBarSeverity GetSeverity(bool isError) =>
        isError ? InfoBarSeverity.Error : InfoBarSeverity.Success;

    private async void LeaveSingleGuild_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is SelectableGuildItem item && item.CanLeave)
        {
            if (await ConfirmLeaveAsync(1))
                await ViewModel.LeaveGuildsAsync(new List<SelectableGuildItem> { item });
        }
    }

    private async void LeaveSelectedGuilds_Click(object sender, RoutedEventArgs e)
    {
        var targets = ViewModel.GetSelectedGuildsToLeave();
        if (targets.Count == 0) return;
        if (await ConfirmLeaveAsync(targets.Count))
            await ViewModel.LeaveGuildsAsync(targets);
    }

    private async void CleanGuildChannel_Click(object sender, RoutedEventArgs e)
    {
        if (ViewModel.SelectedGuild is null || ViewModel.SelectedChannel is null) return;

        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = ViewModel.Loc.Get("DmConfirmTitle"),
            Content = ViewModel.Loc.Format("GuildChannelCleanConfirmMsg", ViewModel.SelectedGuild.Name, ViewModel.SelectedChannel.Name),
            PrimaryButtonText = ViewModel.Loc.Get("Confirm"),
            CloseButtonText = ViewModel.Loc.Get("Cancel"),
            DefaultButton = ContentDialogButton.Close
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            await ViewModel.CleanSelectedChannelMessagesAsync();
    }

    private async Task<bool> ConfirmLeaveAsync(int count)
    {
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = ViewModel.Loc.Get("LeaveGuildConfirmTitle"),
            Content = ViewModel.Loc.Format("LeaveGuildConfirmMsg", count),
            PrimaryButtonText = ViewModel.Loc.Get("Confirm"),
            CloseButtonText = ViewModel.Loc.Get("Cancel"),
            DefaultButton = ContentDialogButton.Close
        };

        return await dialog.ShowAsync() == ContentDialogResult.Primary;
    }
}
