using DiscordManager.Models;
using DiscordManager.Services;
using DiscordManager.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DiscordManager.Views;

public sealed partial class MyGroupsPage : Page
{
    public GroupDmViewModel ViewModel { get; }

    public MyGroupsPage()
    {
        ViewModel = ServiceLocator.MyGroupsVm;
        InitializeComponent();
        ViewModel.SyncGroupsFromState();
    }

    public InfoBarSeverity GetSeverity(bool isError) =>
        isError ? InfoBarSeverity.Error : InfoBarSeverity.Success;

    private async void LeaveGroup_Click(object sender, RoutedEventArgs e)
    {
        if (ViewModel.SelectedGroup is null) return;

        var dialog = new ContentDialog
        {
            XamlRoot = XamlRoot,
            Title = ViewModel.Loc.Get("LeaveGroupConfirmTitle"),
            Content = ViewModel.Loc.Format("LeaveGroupConfirmMsg", ViewModel.SelectedGroup.DisplayName),
            PrimaryButtonText = ViewModel.Loc.Get("Confirm"),
            CloseButtonText = ViewModel.Loc.Get("Cancel"),
            DefaultButton = ContentDialogButton.Close
        };

        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
        {
            await ViewModel.LeaveSelectedGroupAsync();
        }
    }

    private async void KickMember_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is GroupMemberItem member)
        {
            var dialog = new ContentDialog
            {
                XamlRoot = XamlRoot,
                Title = ViewModel.Loc.Get("KickMemberConfirmTitle"),
                Content = ViewModel.Loc.Format("KickMemberConfirmMsg", member.DisplayName),
                PrimaryButtonText = ViewModel.Loc.Get("Confirm"),
                CloseButtonText = ViewModel.Loc.Get("Cancel"),
                DefaultButton = ContentDialogButton.Close
            };

            if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            {
                await ViewModel.KickMemberAsync(member);
            }
        }
    }
}
