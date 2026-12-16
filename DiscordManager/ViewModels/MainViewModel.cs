using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DiscordManager.Helpers;
using DiscordManager.Models;
using DiscordManager.Services;

namespace DiscordManager.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public LocalizationService Loc { get; }
    private readonly SettingsService _settings;
    private readonly TokenStorageService _tokenStorage;
    private readonly DiscordApiService _api;
    public AppStateService State { get; }

    public ObservableCollection<AccountProfileItem> SavedAccounts { get; } = new();

    [ObservableProperty]
    private string _selectedTag = "dashboard";

    [ObservableProperty]
    private bool _isSwitchingAccount;

    [ObservableProperty]
    private string _switchStatusMessage = string.Empty;

    public bool HasSavedAccounts => SavedAccounts.Count > 0;
    public bool HasSwitchStatus => !string.IsNullOrWhiteSpace(SwitchStatusMessage);

    public bool IsNavDashboard => SelectedTag == "dashboard";
    public bool IsNavDmCleaner => SelectedTag == "dmcleaner";
    public bool IsNavGroupDms => SelectedTag == "groupdms";
    public bool IsNavMyGroups => SelectedTag == "mygroups";
    public bool IsNavFriends => SelectedTag == "friends";
    public bool IsNavFriendRequests => SelectedTag == "requests";
    public bool IsNavBlocked => SelectedTag == "blocked";
    public bool IsNavGuilds => SelectedTag == "guilds";
    public bool IsNavArchive => SelectedTag == "archive";
    public bool IsNavSessions => SelectedTag == "sessions";
    public bool IsNavSettings => SelectedTag == "settings";

    // Profile Sidebar & Mini Card Properties
    public string UserDisplayName => State.CurrentUser?.DisplayName ?? "-";
    public string UserHandle => State.CurrentUser?.Handle ?? "-";
    public string UserAvatarUrl => State.CurrentUser?.AvatarUrl ?? "https://cdn.discordapp.com/embed/avatars/0.png";
    public string UserBannerUrl => State.CurrentUser?.BannerUrl ?? string.Empty;
    public bool HasBannerImage => State.CurrentUser?.HasBannerImage == true;
    public bool HasNitro => State.CurrentUser?.HasNitro == true;
    public bool HasMfa => State.CurrentUser?.MfaEnabled == true;
    public bool HasPhone => State.CurrentUser?.HasPhone == true;
    public bool IsVerified => State.CurrentUser?.Verified == true;
    public string UserId => State.CurrentUser?.Id ?? "-";
    public string UserShortId => State.CurrentUser?.ShortId ?? "-";
    public string MaskedEmail => State.CurrentUser?.MaskedEmail ?? "-";
    public string LocaleText => string.IsNullOrWhiteSpace(State.CurrentUser?.Locale) ? "-" : State.CurrentUser!.Locale!;
    public string PhoneStatusText => HasPhone ? Loc.Get("PhoneLinked") : Loc.Get("PhoneNotLinked");
    public string VerifiedText => IsVerified ? Loc.Get("VerifiedYes") : Loc.Get("VerifiedNo");
    public string MfaStatusText => HasMfa ? Loc.Get("MfaActive") : Loc.Get("MfaInactive");
    public string ShortAccountAge => State.CurrentUser?.FormatShortAge(Loc.IsTurkish) ?? "-";
    public string AccountAgeDaysText => State.CurrentUser?.FormatAccountAgeDays(Loc.IsTurkish) ?? "-";
    public string AccountCreatedDateText => State.CurrentUser?.FormatCreatedDate(Loc.IsTurkish) ?? "-";

    public MainViewModel(
        LocalizationService loc,
        SettingsService settings,
        TokenStorageService tokenStorage,
        DiscordApiService api,
        AppStateService state)
    {
        Loc = loc;
        _settings = settings;
        _tokenStorage = tokenStorage;
        _api = api;
        State = state;

        Loc.LanguageChanged += (_, _) => RaiseProfilePropertiesChanged();
        State.AuthenticationChanged += (_, _) =>
        {
            RaiseProfilePropertiesChanged();
            DispatcherHelper.RunOnUI(RefreshSavedAccounts);
        };
        _tokenStorage.AccountsChanged += (_, _) => DispatcherHelper.RunOnUI(RefreshSavedAccounts);

        RefreshSavedAccounts();
    }

    partial void OnSelectedTagChanged(string value)
    {
        OnPropertyChanged(nameof(IsNavDashboard));
        OnPropertyChanged(nameof(IsNavDmCleaner));
        OnPropertyChanged(nameof(IsNavGroupDms));
        OnPropertyChanged(nameof(IsNavMyGroups));
        OnPropertyChanged(nameof(IsNavFriends));
        OnPropertyChanged(nameof(IsNavFriendRequests));
        OnPropertyChanged(nameof(IsNavBlocked));
        OnPropertyChanged(nameof(IsNavGuilds));
        OnPropertyChanged(nameof(IsNavArchive));
        OnPropertyChanged(nameof(IsNavSessions));
        OnPropertyChanged(nameof(IsNavSettings));
    }

    partial void OnSwitchStatusMessageChanged(string value) => OnPropertyChanged(nameof(HasSwitchStatus));

    public void RefreshSavedAccounts()
    {
        var currentId = State.CurrentUser?.Id;
        SavedAccounts.Clear();
        foreach (var acc in _tokenStorage.GetSavedAccounts())
        {
            SavedAccounts.Add(new AccountProfileItem(
                acc,
                !string.IsNullOrWhiteSpace(currentId) && string.Equals(acc.UserId, currentId, StringComparison.Ordinal)));
        }
        OnPropertyChanged(nameof(HasSavedAccounts));
    }

    public async Task SwitchToAccountAsync(AccountProfileItem profile)
    {
        if (IsSwitchingAccount) return;
        if (profile.IsActive && State.IsAuthenticated) return;

        IsSwitchingAccount = true;
        SwitchStatusMessage = Loc.Format("SwitchingAccountStatus", profile.DisplayName);

        try
        {
            var user = await _api.ValidateTokenAsync(profile.Account.Token);
            _tokenStorage.SaveOrUpdateAccount(user, profile.Account.Token);
            ServiceLocator.DashboardVm.TokenInput = profile.Account.Token;
            await State.SignInAsync(user);
            SwitchStatusMessage = string.Empty;
        }
        catch (Exception ex)
        {
            SwitchStatusMessage = Loc.Format("LoginFailed", ex.Message);
        }
        finally
        {
            IsSwitchingAccount = false;
            RefreshSavedAccounts();
        }
    }

    public async Task<string?> AddAccountWithTokenAsync(string rawToken)
    {
        var clean = rawToken.Trim().Trim('"');
        if (string.IsNullOrWhiteSpace(clean))
            return Loc.Get("TokenEmptyError");

        IsSwitchingAccount = true;
        try
        {
            var user = await _api.ValidateTokenAsync(clean);
            _tokenStorage.SaveOrUpdateAccount(user, clean);
            ServiceLocator.DashboardVm.TokenInput = clean;
            await State.SignInAsync(user);
            SwitchStatusMessage = string.Empty;
            return null;
        }
        catch (Exception ex)
        {
            return Loc.Format("LoginFailed", ex.Message);
        }
        finally
        {
            IsSwitchingAccount = false;
            RefreshSavedAccounts();
        }
    }

    public void RemoveSavedAccount(AccountProfileItem profile)
    {
        _tokenStorage.RemoveAccount(profile.UserId);
        RefreshSavedAccounts();
    }

    private void RaiseProfilePropertiesChanged()
    {
        OnPropertyChanged(nameof(UserDisplayName));
        OnPropertyChanged(nameof(UserHandle));
        OnPropertyChanged(nameof(UserAvatarUrl));
        OnPropertyChanged(nameof(UserBannerUrl));
        OnPropertyChanged(nameof(HasBannerImage));
        OnPropertyChanged(nameof(HasNitro));
        OnPropertyChanged(nameof(HasMfa));
        OnPropertyChanged(nameof(HasPhone));
        OnPropertyChanged(nameof(IsVerified));
        OnPropertyChanged(nameof(UserId));
        OnPropertyChanged(nameof(UserShortId));
        OnPropertyChanged(nameof(MaskedEmail));
        OnPropertyChanged(nameof(LocaleText));
        OnPropertyChanged(nameof(PhoneStatusText));
        OnPropertyChanged(nameof(VerifiedText));
        OnPropertyChanged(nameof(MfaStatusText));
        OnPropertyChanged(nameof(ShortAccountAge));
        OnPropertyChanged(nameof(AccountAgeDaysText));
        OnPropertyChanged(nameof(AccountCreatedDateText));
    }

    [RelayCommand]
    private void ToggleLanguage()
    {
        Loc.ToggleLanguage();
        _settings.SetLanguage(Loc.CurrentLanguage);
    }

    [RelayCommand]
    private void Logout()
    {
        State.SignOut();
    }
}
