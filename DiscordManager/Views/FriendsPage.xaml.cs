using DiscordManager.Models;
using DiscordManager.Services;
using DiscordManager.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace DiscordManager.Views;

public sealed partial class FriendsPage : Page
{
    public FriendsViewModel ViewModel { get; }

    public FriendsPage()
    {
        ViewModel = ServiceLocator.FriendsVm;
        InitializeComponent();
        ViewModel.SyncFriendsFromState();
    }

    public InfoBarSeverity GetSeverity(bool isError) =>
        isError ? InfoBarSeverity.Error : InfoBarSeverity.Success;

    private async void InspectProfile_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is DiscordRelationship friend)
        {
            await ViewModel.InspectFriendProfileAsync(friend);
        }
    }

    private void ModalBackdrop_Tapped(object sender, TappedRoutedEventArgs e)
    {
        ViewModel.CloseProfileCommand.Execute(null);
    }

    private void ModalCard_Tapped(object sender, TappedRoutedEventArgs e)
    {
        e.Handled = true;
    }

    private async void ModalOpenDm_Click(object sender, RoutedEventArgs e)
    {
        if (ViewModel.InspectedRelationship is not null)
        {
            await ViewModel.OpenDmAsync(ViewModel.InspectedRelationship);
        }
    }

    private async void ModalRemoveFriend_Click(object sender, RoutedEventArgs e)
    {
        if (ViewModel.InspectedRelationship is not null)
        {
            await ConfirmAndRemoveFriendAsync(ViewModel.InspectedRelationship);
        }
    }

    private async void ModalBlockFriend_Click(object sender, RoutedEventArgs e)
    {
        if (ViewModel.InspectedRelationship is not null)
        {
            await ConfirmAndBlockFriendAsync(ViewModel.InspectedRelationship);
        }
    }

    private async void OpenDm_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is DiscordRelationship friend)
        {
            await ViewModel.OpenDmAsync(friend);
        }
    }

    private async void RemoveFriend_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is DiscordRelationship friend)
        {
            await ConfirmAndRemoveFriendAsync(friend);
        }
    }

    private async void BlockFriend_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is DiscordRelationship friend)
        {
            await ConfirmAndBlockFriendAsync(friend);
        }
    }

    private async Task ConfirmAndRemoveFriendAsync(DiscordRelationship friend)
    {
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = ViewModel.Loc.Get("RemoveFriendConfirmTitle"),
            Content = ViewModel.Loc.Format("RemoveFriendConfirmMsg", friend.DisplayName),
            PrimaryButtonText = ViewModel.Loc.Get("Confirm"),
            CloseButtonText = ViewModel.Loc.Get("Cancel"),
            DefaultButton = ContentDialogButton.Close
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            await ViewModel.RemoveFriendAsync(friend);
        }
    }

    private async Task ConfirmAndBlockFriendAsync(DiscordRelationship friend)
    {
        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = ViewModel.Loc.Get("BlockUserConfirmTitle"),
            Content = ViewModel.Loc.Format("BlockUserConfirmMsg", friend.DisplayName),
            PrimaryButtonText = ViewModel.Loc.Get("Confirm"),
            CloseButtonText = ViewModel.Loc.Get("Cancel"),
            DefaultButton = ContentDialogButton.Close
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            await ViewModel.BlockFriendAsync(friend);
        }
    }
}
