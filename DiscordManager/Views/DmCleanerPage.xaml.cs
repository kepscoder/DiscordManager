using DiscordManager.Models;
using DiscordManager.Services;
using DiscordManager.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DiscordManager.Views;

public sealed partial class DmCleanerPage : Page
{
    public DmCleanerViewModel ViewModel { get; }

    public DmCleanerPage()
    {
        ViewModel = ServiceLocator.DmCleanerVm;
        InitializeComponent();
        ViewModel.SyncChannelsFromState();
    }

    private async void StartBatchDelete_Click(object sender, RoutedEventArgs e)
    {
        var selected = ViewModel.GetSelectedChannels();
        if (selected.Count == 0)
        {
            await ViewModel.ExecuteDeletionForChannelsAsync(selected);
            return;
        }

        if (await ConfirmDeletionAsync(selected.Count))
        {
            await ViewModel.ExecuteDeletionForChannelsAsync(selected);
        }
    }

    private async void DeleteSingleChannel_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is SelectableChannelItem item)
        {
            if (ViewModel.IsRunning) return;
            if (await ConfirmDeletionAsync(1))
            {
                await ViewModel.ExecuteDeletionForChannelsAsync(new List<SelectableChannelItem> { item });
            }
        }
    }

    private async Task<bool> ConfirmDeletionAsync(int channelCount)
    {
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = ViewModel.Loc.Get("DmConfirmTitle"),
            Content = ViewModel.Loc.Format("DmConfirmMessage", channelCount),
            PrimaryButtonText = ViewModel.Loc.Get("Confirm"),
            CloseButtonText = ViewModel.Loc.Get("Cancel"),
            DefaultButton = ContentDialogButton.Close
        };

        var result = await dialog.ShowAsync();
        return result == ContentDialogResult.Primary;
    }
}
