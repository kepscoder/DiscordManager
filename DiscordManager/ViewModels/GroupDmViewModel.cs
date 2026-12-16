using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DiscordManager.Helpers;
using DiscordManager.Models;
using DiscordManager.Services;

namespace DiscordManager.ViewModels;

public partial class GroupDmViewModel : ObservableObject
{
    public LocalizationService Loc { get; }
    private readonly DiscordApiService _api;
    public AppStateService State { get; }
    public bool OwnedOnly { get; }

    private readonly List<DiscordChannel> _allGroups = new();

    public ObservableCollection<DiscordChannel> FilteredGroups { get; } = new();
    public ObservableCollection<GroupMemberItem> SelectedGroupMembers { get; } = new();

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private DiscordChannel? _selectedGroup;

    [ObservableProperty]
    private string _renameInput = string.Empty;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _isErrorStatus;

    public string PageTitle => OwnedOnly ? Loc.MyGroupsHeader : Loc.GroupDmHeader;
    public string PageSubtitle => OwnedOnly ? Loc.MyGroupsSubheader : Loc.GroupDmSubheader;
    public string EmptyText => OwnedOnly ? Loc.NoOwnedGroupsFound : Loc.NoGroupsFound;

    public bool HasSelectedGroup => SelectedGroup is not null;
    public bool HasNoGroups => !IsBusy && FilteredGroups.Count == 0;
    public bool HasStatusMessage => !string.IsNullOrWhiteSpace(StatusMessage);

    public bool IsCurrentUserOwner =>
        SelectedGroup is not null
        && State.CurrentUser is not null
        && string.Equals(SelectedGroup.OwnerId, State.CurrentUser.Id, StringComparison.Ordinal);

    public string SelectedGroupMemberCountText =>
        SelectedGroup is null ? string.Empty : Loc.Format("MemberCountFormat", SelectedGroup.MemberCount);

    public GroupDmViewModel(LocalizationService loc, DiscordApiService api, AppStateService state, bool ownedOnly = false)
    {
        Loc = loc;
        _api = api;
        State = state;
        OwnedOnly = ownedOnly;

        State.DataRefreshed += (_, _) => DispatcherHelper.RunOnUI(SyncGroupsFromState);
        Loc.LanguageChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(PageTitle));
            OnPropertyChanged(nameof(PageSubtitle));
            OnPropertyChanged(nameof(EmptyText));
            OnPropertyChanged(nameof(SelectedGroupMemberCountText));
        };
    }

    partial void OnSearchQueryChanged(string value) => ApplyFilter();

    partial void OnStatusMessageChanged(string value) => OnPropertyChanged(nameof(HasStatusMessage));

    partial void OnSelectedGroupChanged(DiscordChannel? value)
    {
        OnPropertyChanged(nameof(HasSelectedGroup));
        OnPropertyChanged(nameof(IsCurrentUserOwner));
        OnPropertyChanged(nameof(SelectedGroupMemberCountText));
        RenameInput = value?.Name ?? string.Empty;
        PopulateMembers();
    }

    public void SyncGroupsFromState()
    {
        var previousId = SelectedGroup?.Id;
        var currentUserId = State.CurrentUser?.Id;

        _allGroups.Clear();
        var groups = State.Channels.Where(c => c.Type == 3);
        if (OwnedOnly)
        {
            groups = groups.Where(c =>
                !string.IsNullOrWhiteSpace(currentUserId)
                && string.Equals(c.OwnerId, currentUserId, StringComparison.Ordinal));
        }

        _allGroups.AddRange(groups);
        ApplyFilter();

        if (!string.IsNullOrWhiteSpace(previousId))
        {
            SelectedGroup = FilteredGroups.FirstOrDefault(g => g.Id == previousId);
        }
        else if (SelectedGroup is null && FilteredGroups.Count > 0)
        {
            SelectedGroup = FilteredGroups[0];
        }
    }

    private void ApplyFilter()
    {
        var query = SearchQuery.Trim();
        FilteredGroups.Clear();
        foreach (var g in _allGroups)
        {
            if (string.IsNullOrEmpty(query) ||
                g.DisplayName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                g.Id.Contains(query, StringComparison.OrdinalIgnoreCase))
            {
                FilteredGroups.Add(g);
            }
        }
        OnPropertyChanged(nameof(HasNoGroups));
    }

    private void PopulateMembers()
    {
        SelectedGroupMembers.Clear();
        if (SelectedGroup is null) return;

        var currentUser = State.CurrentUser;
        var ownerId = SelectedGroup.OwnerId;
        var isOwner = IsCurrentUserOwner;

        if (currentUser is not null)
        {
            SelectedGroupMembers.Add(new GroupMemberItem(
                currentUser,
                string.Equals(currentUser.Id, ownerId, StringComparison.Ordinal),
                false));
        }

        foreach (var recipient in SelectedGroup.Recipients)
        {
            var memberIsOwner = string.Equals(recipient.Id, ownerId, StringComparison.Ordinal);
            SelectedGroupMembers.Add(new GroupMemberItem(
                recipient,
                memberIsOwner,
                isOwner && !memberIsOwner));
        }
    }

    [RelayCommand]
    public async Task RefreshAsync()
    {
        if (!State.IsAuthenticated || IsBusy) return;

        IsBusy = true;
        try
        {
            await State.RefreshChannelsAsync();
        }
        catch (Exception ex)
        {
            SetStatus(ex.Message, true);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    public async Task RenameGroupAsync()
    {
        if (SelectedGroup is null || !IsCurrentUserOwner || IsBusy)
            return;

        var newName = RenameInput.Trim();
        if (string.IsNullOrWhiteSpace(newName))
            return;

        IsBusy = true;
        try
        {
            await _api.RenameGroupDmAsync(SelectedGroup.Id, newName);
            await State.RefreshChannelsAsync();
            SetStatus(Loc.Format("GroupRenamedSuccess", newName), false);
        }
        catch (Exception ex)
        {
            SetStatus(ex.Message, true);
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task LeaveSelectedGroupAsync()
    {
        if (SelectedGroup is null || IsBusy)
            return;

        var group = SelectedGroup;
        IsBusy = true;
        try
        {
            await _api.LeaveOrCloseChannelAsync(group.Id);
            SelectedGroup = null;
            await State.RefreshChannelsAsync();
            SetStatus(Loc.Format("GroupLeftSuccess", group.DisplayName), false);
        }
        catch (Exception ex)
        {
            SetStatus(ex.Message, true);
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task KickMemberAsync(GroupMemberItem member)
    {
        if (SelectedGroup is null || !IsCurrentUserOwner || IsBusy)
            return;

        IsBusy = true;
        try
        {
            await _api.KickGroupMemberAsync(SelectedGroup.Id, member.Id);
            await State.RefreshChannelsAsync();
            SetStatus(Loc.Format("MemberKickedSuccess", member.DisplayName), false);
        }
        catch (Exception ex)
        {
            SetStatus(ex.Message, true);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void NavigateToDashboard() => State.RequestNavigation("dashboard");

    private void SetStatus(string message, bool isError)
    {
        IsErrorStatus = isError;
        StatusMessage = message;
    }
}
