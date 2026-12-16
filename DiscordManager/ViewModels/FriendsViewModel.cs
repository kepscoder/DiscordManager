using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DiscordManager.Helpers;
using DiscordManager.Models;
using DiscordManager.Services;
using Windows.ApplicationModel.DataTransfer;

namespace DiscordManager.ViewModels;

public partial class FriendsViewModel : ObservableObject
{
    public LocalizationService Loc { get; }
    private readonly SettingsService _settings;
    private readonly DiscordApiService _api;
    public AppStateService State { get; }

    private readonly List<DiscordRelationship> _allFriends = new();
    private CancellationTokenSource? _profileCts;

    public ObservableCollection<DiscordRelationship> FilteredFriends { get; } = new();

    // Profile Inspector Collections
    public ObservableCollection<DiscordProfileBadge> InspectedBadges { get; } = new();
    public ObservableCollection<DiscordConnectedAccount> InspectedConnections { get; } = new();
    public ObservableCollection<MutualGuildDisplayItem> InspectedMutualGuilds { get; } = new();

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _isErrorStatus;

    // Profile Inspector State
    [ObservableProperty]
    private bool _isProfileModalOpen;

    [ObservableProperty]
    private bool _isProfileLoading;

    [ObservableProperty]
    private DiscordRelationship? _inspectedRelationship;

    [ObservableProperty]
    private string _inspectedDisplayName = string.Empty;

    [ObservableProperty]
    private string _inspectedHandle = string.Empty;

    [ObservableProperty]
    private string _inspectedUserId = string.Empty;

    [ObservableProperty]
    private string _inspectedAvatarUrl = "https://cdn.discordapp.com/embed/avatars/0.png";

    [ObservableProperty]
    private string _inspectedBannerUrl = string.Empty;

    [ObservableProperty]
    private string _inspectedBio = string.Empty;

    [ObservableProperty]
    private string _inspectedPronouns = string.Empty;

    [ObservableProperty]
    private string _inspectedCreatedDate = "-";

    [ObservableProperty]
    private string _inspectedAccountAge = "-";

    [ObservableProperty]
    private bool _inspectedHasNitro;

    [ObservableProperty]
    private string _inspectedNitroSinceText = string.Empty;

    [ObservableProperty]
    private int _inspectedMutualFriendsCount;

    [ObservableProperty]
    private int _inspectedMutualGuildsCount;

    public bool HasNoFriends => !IsBusy && FilteredFriends.Count == 0;
    public bool HasStatusMessage => !string.IsNullOrWhiteSpace(StatusMessage);

    public bool HasInspectedBanner => !string.IsNullOrWhiteSpace(InspectedBannerUrl);
    public bool HasInspectedPronouns => !string.IsNullOrWhiteSpace(InspectedPronouns);
    public bool HasInspectedBio => !string.IsNullOrWhiteSpace(InspectedBio);
    public bool HasInspectedNitroSince => !string.IsNullOrWhiteSpace(InspectedNitroSinceText);
    public bool HasInspectedBadges => InspectedBadges.Count > 0;
    public bool HasInspectedConnections => InspectedConnections.Count > 0;
    public bool HasInspectedMutualGuilds => InspectedMutualGuilds.Count > 0;

    public FriendsViewModel(LocalizationService loc, SettingsService settings, DiscordApiService api, AppStateService state)
    {
        Loc = loc;
        _settings = settings;
        _api = api;
        State = state;

        State.DataRefreshed += (_, _) => DispatcherHelper.RunOnUI(SyncFriendsFromState);
        _settings.WhitelistChanged += (_, _) => DispatcherHelper.RunOnUI(ApplyFilter);
        Loc.LanguageChanged += (_, _) => RefreshInspectedLocalizedDates();
    }

    partial void OnSearchQueryChanged(string value) => ApplyFilter();

    partial void OnStatusMessageChanged(string value) => OnPropertyChanged(nameof(HasStatusMessage));

    partial void OnIsBusyChanged(bool value) => OnPropertyChanged(nameof(HasNoFriends));

    partial void OnInspectedBannerUrlChanged(string value) => OnPropertyChanged(nameof(HasInspectedBanner));
    partial void OnInspectedPronounsChanged(string value) => OnPropertyChanged(nameof(HasInspectedPronouns));
    partial void OnInspectedBioChanged(string value) => OnPropertyChanged(nameof(HasInspectedBio));
    partial void OnInspectedNitroSinceTextChanged(string value) => OnPropertyChanged(nameof(HasInspectedNitroSince));

    public void SyncFriendsFromState()
    {
        _allFriends.Clear();
        _allFriends.AddRange(State.Relationships
            .Where(r => r.Type == 1)
            .OrderBy(r => r.DisplayName, StringComparer.OrdinalIgnoreCase));
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        var query = SearchQuery.Trim();
        var hideWhitelisted = _settings.Settings.HideWhitelistedInLists;
        FilteredFriends.Clear();
        foreach (var friend in _allFriends)
        {
            if (hideWhitelisted && _settings.IsWhitelisted(friend.UserId))
                continue;

            if (string.IsNullOrEmpty(query) ||
                friend.DisplayName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                friend.Handle.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                friend.UserId.Contains(query, StringComparison.OrdinalIgnoreCase))
            {
                FilteredFriends.Add(friend);
            }
        }
        OnPropertyChanged(nameof(HasNoFriends));
    }

    public async Task InspectFriendProfileAsync(DiscordRelationship friend)
    {
        _profileCts?.Cancel();
        _profileCts?.Dispose();
        _profileCts = new CancellationTokenSource();
        var ct = _profileCts.Token;

        InspectedRelationship = friend;
        InspectedDisplayName = friend.DisplayName;
        InspectedHandle = friend.Handle;
        InspectedUserId = friend.UserId;
        InspectedAvatarUrl = friend.AvatarUrl;
        InspectedBannerUrl = friend.User.BannerUrl ?? string.Empty;
        InspectedBio = friend.User.Bio ?? string.Empty;
        InspectedPronouns = string.Empty;
        InspectedHasNitro = friend.User.HasNitro;
        InspectedNitroSinceText = string.Empty;
        InspectedMutualFriendsCount = 0;
        InspectedMutualGuildsCount = 0;

        InspectedBadges.Clear();
        InspectedConnections.Clear();
        InspectedMutualGuilds.Clear();
        RaiseInspectorCollectionFlags();

        RefreshInspectedLocalizedDates();
        IsProfileModalOpen = true;
        IsProfileLoading = true;

        try
        {
            var profile = await _api.GetUserProfileAsync(friend.UserId, ct);
            if (ct.IsCancellationRequested || profile is null)
                return;

            var user = profile.User ?? friend.User;
            InspectedDisplayName = !string.IsNullOrWhiteSpace(friend.Nickname)
                ? friend.Nickname
                : user.DisplayName;
            InspectedHandle = user.Handle;
            InspectedAvatarUrl = user.AvatarUrl;

            var bannerHash = !string.IsNullOrWhiteSpace(profile.UserProfile?.Banner)
                ? profile.UserProfile!.Banner
                : user.Banner;

            if (!string.IsNullOrWhiteSpace(bannerHash) && !string.IsNullOrWhiteSpace(user.Id))
            {
                var ext = bannerHash.StartsWith("a_", StringComparison.Ordinal) ? "gif" : "png";
                InspectedBannerUrl = $"https://cdn.discordapp.com/banners/{user.Id}/{bannerHash}.{ext}?size=600";
            }

            InspectedBio = !string.IsNullOrWhiteSpace(profile.UserProfile?.Bio)
                ? profile.UserProfile!.Bio!
                : (user.Bio ?? string.Empty);

            InspectedPronouns = profile.UserProfile?.Pronouns?.Trim() ?? string.Empty;

            InspectedHasNitro = profile.PremiumSince.HasValue
                || (profile.PremiumType ?? 0) > 0
                || user.HasNitro;

            if (profile.PremiumSince.HasValue)
            {
                var culture = Loc.IsTurkish ? new CultureInfo("tr-TR") : new CultureInfo("en-US");
                InspectedNitroSinceText = profile.PremiumSince.Value.ToLocalTime().ToString("d MMMM yyyy", culture);
            }

            InspectedBadges.Clear();
            foreach (var badge in profile.Badges.Where(b => !string.IsNullOrWhiteSpace(b.Description)))
            {
                InspectedBadges.Add(badge);
            }

            InspectedConnections.Clear();
            foreach (var conn in profile.ConnectedAccounts)
            {
                InspectedConnections.Add(conn);
            }

            InspectedMutualGuilds.Clear();
            var guildLookup = State.Guilds.ToDictionary(g => g.Id, StringComparer.Ordinal);
            foreach (var mg in profile.MutualGuilds)
            {
                guildLookup.TryGetValue(mg.Id, out var fullGuild);
                InspectedMutualGuilds.Add(new MutualGuildDisplayItem
                {
                    Id = mg.Id,
                    Name = fullGuild?.Name ?? $"Server ({mg.Id})",
                    IconUrl = fullGuild?.IconUrl ?? string.Empty,
                    Nickname = mg.Nick ?? string.Empty
                });
            }

            InspectedMutualGuildsCount = profile.MutualGuilds.Count;
            InspectedMutualFriendsCount = profile.MutualFriendsCount ?? profile.MutualFriends.Count;
            RaiseInspectorCollectionFlags();
        }
        catch (OperationCanceledException)
        {
            // Superseded by another selection.
        }
        catch
        {
            // Keep basic profile info visible even if Discord restricts /profile endpoint.
        }
        finally
        {
            if (!ct.IsCancellationRequested)
                IsProfileLoading = false;
        }
    }

    private void RefreshInspectedLocalizedDates()
    {
        var user = InspectedRelationship?.User;
        if (user is null) return;

        InspectedCreatedDate = user.FormatCreatedDate(Loc.IsTurkish);
        InspectedAccountAge = $"{user.FormatShortAge(Loc.IsTurkish)}  •  {user.FormatAccountAgeDays(Loc.IsTurkish)}";
    }

    private void RaiseInspectorCollectionFlags()
    {
        OnPropertyChanged(nameof(HasInspectedBadges));
        OnPropertyChanged(nameof(HasInspectedConnections));
        OnPropertyChanged(nameof(HasInspectedMutualGuilds));
    }

    [RelayCommand]
    private void CloseProfile()
    {
        _profileCts?.Cancel();
        IsProfileModalOpen = false;
        IsProfileLoading = false;
    }

    [RelayCommand]
    private void CopyInspectedUserId()
    {
        if (string.IsNullOrWhiteSpace(InspectedUserId)) return;

        var dp = new DataPackage();
        dp.SetText(InspectedUserId);
        Clipboard.SetContent(dp);
        SetStatus(Loc.Format("ProfileInspectorIdCopied", InspectedUserId), false);
    }

    [RelayCommand]
    public async Task RefreshAsync()
    {
        if (!State.IsAuthenticated || IsBusy) return;

        IsBusy = true;
        try
        {
            await State.RefreshRelationshipsAsync();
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

    public async Task OpenDmAsync(DiscordRelationship friend)
    {
        if (IsBusy) return;

        IsBusy = true;
        try
        {
            var channel = await _api.OpenOrCreateDmAsync(friend.UserId);
            await State.RefreshChannelsAsync();
            SetStatus(Loc.Format("DmOpenedSuccess", friend.DisplayName, channel?.Id ?? "-"), false);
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

    public async Task RemoveFriendAsync(DiscordRelationship friend)
    {
        if (IsBusy) return;

        IsBusy = true;
        try
        {
            await _api.RemoveRelationshipAsync(friend.UserId);
            if (InspectedRelationship?.UserId == friend.UserId)
                CloseProfile();
            await State.RefreshRelationshipsAsync();
            SetStatus(Loc.Format("FriendRemovedSuccess", friend.DisplayName), false);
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

    public async Task BlockFriendAsync(DiscordRelationship friend)
    {
        if (IsBusy) return;

        IsBusy = true;
        try
        {
            await _api.BlockUserAsync(friend.UserId);
            if (InspectedRelationship?.UserId == friend.UserId)
                CloseProfile();
            await State.RefreshRelationshipsAsync();
            SetStatus(Loc.Format("UserBlockedSuccess", friend.DisplayName), false);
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
