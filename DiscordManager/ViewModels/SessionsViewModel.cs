using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DiscordManager.Helpers;
using DiscordManager.Models;
using DiscordManager.Services;

namespace DiscordManager.ViewModels;

public partial class SessionsViewModel : ObservableObject
{
    public LocalizationService Loc { get; }
    private readonly DiscordApiService _api;
    public AppStateService State { get; }

    private readonly List<SessionDisplayItem> _allSessions = new();

    public ObservableCollection<SessionDisplayItem> FilteredSessions { get; } = new();

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private int _selectedCategoryFilter; // 0 = All, 1 = Desktop, 2 = Mobile, 3 = Browser

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private int _activeSessionCount;

    [ObservableProperty]
    private int _uniqueLocationCount;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _isErrorStatus;

    public bool HasOtherSessions => _allSessions.Count > 1;
    public int OtherSessionsCount => Math.Max(0, _allSessions.Count - 1);
    public bool HasNoSessions => !IsLoading && FilteredSessions.Count == 0;
    public bool HasStatusMessage => !string.IsNullOrWhiteSpace(StatusMessage);
    public bool HasMfa => State.CurrentUser?.MfaEnabled == true;
    public string MfaStatusText => HasMfa ? Loc.Get("MfaActive") : Loc.Get("MfaInactive");
    public bool IsFilterAll => SelectedCategoryFilter == 0;
    public bool IsFilterDesktop => SelectedCategoryFilter == 1;
    public bool IsFilterMobile => SelectedCategoryFilter == 2;
    public bool IsFilterBrowser => SelectedCategoryFilter == 3;

    public SessionsViewModel(LocalizationService loc, DiscordApiService api, AppStateService state)
    {
        Loc = loc;
        _api = api;
        State = state;

        State.AuthenticationChanged += (_, _) => DispatcherHelper.RunOnUI(() =>
        {
            OnPropertyChanged(nameof(HasMfa));
            OnPropertyChanged(nameof(MfaStatusText));
            if (State.IsAuthenticated)
            {
                _ = RefreshAsync();
            }
            else
            {
                _allSessions.Clear();
                FilteredSessions.Clear();
                ActiveSessionCount = 0;
                UniqueLocationCount = 0;
                RaiseSummaryFlags();
            }
        });

        Loc.LanguageChanged += (_, _) =>
        {
            foreach (var item in _allSessions)
                item.UpdateLocalizedText(Loc.IsTurkish);
            OnPropertyChanged(nameof(MfaStatusText));
        };
    }

    partial void OnSearchQueryChanged(string value) => ApplyFilter();

    partial void OnSelectedCategoryFilterChanged(int value)
    {
        OnPropertyChanged(nameof(IsFilterAll));
        OnPropertyChanged(nameof(IsFilterDesktop));
        OnPropertyChanged(nameof(IsFilterMobile));
        OnPropertyChanged(nameof(IsFilterBrowser));
        ApplyFilter();
    }

    [RelayCommand]
    private void SetFilterAll() => SelectedCategoryFilter = 0;

    [RelayCommand]
    private void SetFilterDesktop() => SelectedCategoryFilter = 1;

    [RelayCommand]
    private void SetFilterMobile() => SelectedCategoryFilter = 2;

    [RelayCommand]
    private void SetFilterBrowser() => SelectedCategoryFilter = 3;

    partial void OnStatusMessageChanged(string value) => OnPropertyChanged(nameof(HasStatusMessage));

    partial void OnIsLoadingChanged(bool value) => OnPropertyChanged(nameof(HasNoSessions));

    [RelayCommand]
    public async Task RefreshAsync()
    {
        if (!State.IsAuthenticated || IsLoading) return;

        IsLoading = true;
        try
        {
            var rawSessions = await _api.GetAuthSessionsAsync();
            var ordered = rawSessions
                .OrderByDescending(s => s.ApproxLastUsedTime ?? DateTimeOffset.MinValue)
                .ToList();

            _allSessions.Clear();
            for (var i = 0; i < ordered.Count; i++)
            {
                _allSessions.Add(new SessionDisplayItem(ordered[i], isMostRecent: i == 0, Loc.IsTurkish));
            }

            ActiveSessionCount = _allSessions.Count;
            UniqueLocationCount = _allSessions
                .Select(s => s.Location)
                .Where(loc => !string.IsNullOrWhiteSpace(loc) && loc != "-")
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count();

            State.ActiveSessionCount = ActiveSessionCount;
            ApplyFilter();
            RaiseSummaryFlags();
        }
        catch (Exception ex)
        {
            SetStatus(ex.Message, true);
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void ApplyFilter()
    {
        var q = SearchQuery.Trim();
        FilteredSessions.Clear();
        foreach (var s in _allSessions)
        {
            if (SelectedCategoryFilter == 1 && s.Category != DeviceCategory.Desktop) continue;
            if (SelectedCategoryFilter == 2 && s.Category != DeviceCategory.Mobile) continue;
            if (SelectedCategoryFilter == 3 && s.Category != DeviceCategory.Browser) continue;

            if (string.IsNullOrEmpty(q)
                || s.Title.Contains(q, StringComparison.OrdinalIgnoreCase)
                || s.Location.Contains(q, StringComparison.OrdinalIgnoreCase)
                || s.IdHash.Contains(q, StringComparison.OrdinalIgnoreCase))
            {
                FilteredSessions.Add(s);
            }
        }
        OnPropertyChanged(nameof(HasNoSessions));
    }

    public List<string> GetOtherSessionHashes() =>
        _allSessions.Skip(1).Select(s => s.IdHash).ToList();

    public async Task<SessionLogoutResult> TryLogoutSessionsAsync(
        List<string> hashes,
        string? password = null,
        string? mfaTicket = null,
        string? totpCode = null)
    {
        IsLoading = true;
        try
        {
            string? mfaTokenHeader = null;

            if (!string.IsNullOrWhiteSpace(mfaTicket))
            {
                if (!string.IsNullOrWhiteSpace(totpCode))
                {
                    mfaTokenHeader = await _api.FinishMfaAsync(mfaTicket, "totp", totpCode.Trim());
                }
                else if (!string.IsNullOrWhiteSpace(password))
                {
                    mfaTokenHeader = await _api.FinishMfaAsync(mfaTicket, "password", password);
                }
            }

            var result = await _api.LogoutSessionsAsync(
                hashes,
                string.IsNullOrWhiteSpace(mfaTokenHeader) ? password : null,
                mfaTokenHeader);

            if (result.Succeeded)
            {
                IsLoading = false;
                await RefreshAsync();
                SetStatus(
                    hashes.Count == 1
                        ? Loc.Get("SessionLogoutSuccess")
                        : Loc.Format("SessionLogoutAllSuccess", hashes.Count),
                    false);
            }
            else if (!result.RequiresPassword && !result.RequiresMfa)
            {
                SetStatus(result.ErrorMessage, true);
            }

            return result;
        }
        catch (Exception ex)
        {
            var err = Loc.Format("SessionVerifyFailed", ex.Message);
            SetStatus(err, true);
            return new SessionLogoutResult { Succeeded = false, ErrorMessage = err };
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void RaiseSummaryFlags()
    {
        OnPropertyChanged(nameof(HasOtherSessions));
        OnPropertyChanged(nameof(OtherSessionsCount));
        OnPropertyChanged(nameof(HasNoSessions));
    }

    private void SetStatus(string message, bool isError)
    {
        IsErrorStatus = isError;
        StatusMessage = message;
    }
}
