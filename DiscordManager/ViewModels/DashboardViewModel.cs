using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DiscordManager.Services;

namespace DiscordManager.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    public LocalizationService Loc { get; }
    private readonly SettingsService _settings;
    private readonly TokenStorageService _tokenStorage;
    private readonly DiscordApiService _api;
    public AppStateService State { get; }

    [ObservableProperty]
    private string _tokenInput = string.Empty;

    [ObservableProperty]
    private bool _rememberMe;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _isErrorStatus;

    [ObservableProperty]
    private bool _hasSavedToken;

    public bool HasStatusMessage => !string.IsNullOrWhiteSpace(StatusMessage);

    public string UserDisplayName => State.CurrentUser?.DisplayName ?? "-";
    public string UserHandle => State.CurrentUser?.Handle ?? "-";
    public string UserId => State.CurrentUser?.Id ?? "-";
    public string UserShortId => State.CurrentUser?.ShortId ?? "-";
    public string UserAvatarUrl => State.CurrentUser?.AvatarUrl ?? "https://cdn.discordapp.com/embed/avatars/0.png";
    public bool HasNitro => State.CurrentUser?.HasNitro == true;
    public bool HasMfa => State.CurrentUser?.MfaEnabled == true;
    public bool HasPhone => State.CurrentUser?.HasPhone == true;
    public string MfaStatusText => HasMfa ? Loc.Get("MfaActive") : Loc.Get("MfaInactive");
    public string PhoneStatusText => HasPhone ? Loc.Get("PhoneLinked") : Loc.Get("PhoneNotLinked");
    public string AccountAgeDaysText => State.CurrentUser?.FormatAccountAgeDays(Loc.IsTurkish) ?? "-";

    public DashboardViewModel(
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

        _rememberMe = _settings.Settings.RememberToken;
        _hasSavedToken = _tokenStorage.HasSavedToken();

        State.AuthenticationChanged += (_, _) => RaiseAccountPropertiesChanged();
        Loc.LanguageChanged += (_, _) => RaiseAccountPropertiesChanged();
    }

    private void RaiseAccountPropertiesChanged()
    {
        OnPropertyChanged(nameof(UserDisplayName));
        OnPropertyChanged(nameof(UserHandle));
        OnPropertyChanged(nameof(UserId));
        OnPropertyChanged(nameof(UserShortId));
        OnPropertyChanged(nameof(UserAvatarUrl));
        OnPropertyChanged(nameof(HasNitro));
        OnPropertyChanged(nameof(HasMfa));
        OnPropertyChanged(nameof(HasPhone));
        OnPropertyChanged(nameof(MfaStatusText));
        OnPropertyChanged(nameof(PhoneStatusText));
        OnPropertyChanged(nameof(AccountAgeDaysText));
    }

    partial void OnStatusMessageChanged(string value) => OnPropertyChanged(nameof(HasStatusMessage));

    partial void OnRememberMeChanged(bool value) => _settings.SetRememberToken(value);

    public async Task TryAutoLoginAsync()
    {
        var saved = _tokenStorage.LoadToken();
        HasSavedToken = !string.IsNullOrWhiteSpace(saved);
        if (string.IsNullOrWhiteSpace(saved))
            return;

        TokenInput = saved;
        SetStatus(Loc.Get("SavedTokenLoaded"), false);
        await LoginAsync();
    }

    [RelayCommand]
    public async Task LoginAsync()
    {
        var cleanToken = TokenInput.Trim().Trim('"');
        if (string.IsNullOrWhiteSpace(cleanToken))
        {
            SetStatus(Loc.Get("TokenEmptyError"), true);
            return;
        }

        IsBusy = true;
        SetStatus(Loc.Get("ValidatingToken"), false);

        try
        {
            var user = await _api.ValidateTokenAsync(cleanToken);
            if (RememberMe)
            {
                _tokenStorage.SaveOrUpdateAccount(user, cleanToken);
                HasSavedToken = true;
            }
            else
            {
                _tokenStorage.SaveToken(string.Empty);
                HasSavedToken = _tokenStorage.HasSavedToken();
            }

            await State.SignInAsync(user);
            StatusMessage = string.Empty;
        }
        catch (Exception ex)
        {
            SetStatus(Loc.Format("LoginFailed", ex.Message), true);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void Logout()
    {
        State.SignOut();
        if (!_tokenStorage.HasSavedToken())
        {
            TokenInput = string.Empty;
        }
        SetStatus(Loc.Get("LoggedOutMessage"), false);
    }

    [RelayCommand]
    private async Task RefreshStatsAsync()
    {
        if (!State.IsAuthenticated || IsBusy)
            return;

        IsBusy = true;
        try
        {
            await State.RefreshAllDataAsync();
        }
        catch (Exception ex)
        {
            SetStatus(Loc.Format("LogError", ex.Message), true);
        }
        finally
        {
            IsBusy = false;
        }
    }

    // Quick Action & Stat Card Navigation Commands
    [RelayCommand]
    private void OpenDmCleaner() => State.RequestNavigation("dmcleaner");

    [RelayCommand]
    private void OpenGroupDms() => State.RequestNavigation("groupdms");

    [RelayCommand]
    private void OpenMyGroups() => State.RequestNavigation("mygroups");

    [RelayCommand]
    private void OpenFriends() => State.RequestNavigation("friends");

    [RelayCommand]
    private void OpenBlocked() => State.RequestNavigation("blocked");

    [RelayCommand]
    private void OpenFriendRequests() => State.RequestNavigation("requests");

    [RelayCommand]
    private void OpenGuilds() => State.RequestNavigation("guilds");

    [RelayCommand]
    private void OpenArchive() => State.RequestNavigation("archive");

    private void SetStatus(string message, bool isError)
    {
        IsErrorStatus = isError;
        StatusMessage = message;
    }
}
