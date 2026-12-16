using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DiscordManager.Models;
using DiscordManager.Services;

namespace DiscordManager.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    public LocalizationService Loc { get; }
    private readonly SettingsService _settings;
    private readonly TokenStorageService _tokenStorage;
    public AppStateService State { get; }

    public ObservableCollection<WhitelistEntry> WhitelistEntries { get; } = new();

    [ObservableProperty]
    private int _selectedLanguageIndex; // 0 = tr-TR, 1 = en-US

    [ObservableProperty]
    private double _deleteDelayMs;

    [ObservableProperty]
    private bool _hideWhitelistedInLists;

    [ObservableProperty]
    private string _newWhitelistId = string.Empty;

    [ObservableProperty]
    private string _newWhitelistLabel = string.Empty;

    [ObservableProperty]
    private int _newWhitelistKindIndex; // 0 = User, 1 = Channel

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _isErrorStatus;

    private bool _initializing = true;

    public bool HasNoWhitelistEntries => WhitelistEntries.Count == 0;
    public bool HasStatusMessage => !string.IsNullOrWhiteSpace(StatusMessage);
    public string DataDirectoryPath => _settings.DataDirectory;

    public string DelayDisplayText => $"{(int)Math.Round(DeleteDelayMs)}ms";
    public bool IsDelay800 => (int)Math.Round(DeleteDelayMs) == 800;
    public bool IsDelay1200 => (int)Math.Round(DeleteDelayMs) == 1200;
    public bool IsDelay2000 => (int)Math.Round(DeleteDelayMs) == 2000;
    public bool IsDelay3000 => (int)Math.Round(DeleteDelayMs) == 3000;

    public bool HasSavedToken => _tokenStorage.HasSavedToken();
    public string TokenStatusTitle => HasSavedToken ? Loc.Get("TokenSavedTitle") : Loc.Get("TokenNotSavedTitle");
    public string TokenUserHandle => State.CurrentUser?.Handle ?? "-";

    public SettingsViewModel(
        LocalizationService loc,
        SettingsService settings,
        TokenStorageService tokenStorage,
        AppStateService state)
    {
        Loc = loc;
        _settings = settings;
        _tokenStorage = tokenStorage;
        State = state;

        _selectedLanguageIndex = Loc.IsTurkish ? 0 : 1;
        _deleteDelayMs = _settings.Settings.DeleteDelayMs;
        _hideWhitelistedInLists = _settings.Settings.HideWhitelistedInLists;
        SyncWhitelist();
        _initializing = false;

        Loc.LanguageChanged += (_, _) =>
        {
            _initializing = true;
            SelectedLanguageIndex = Loc.IsTurkish ? 0 : 1;
            _initializing = false;
            OnPropertyChanged(nameof(TokenStatusTitle));
        };

        State.AuthenticationChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(HasSavedToken));
            OnPropertyChanged(nameof(TokenStatusTitle));
            OnPropertyChanged(nameof(TokenUserHandle));
        };
    }

    partial void OnSelectedLanguageIndexChanged(int value)
    {
        if (_initializing) return;

        var lang = value == 1 ? "en-US" : "tr-TR";
        Loc.SetLanguage(lang);
        _settings.SetLanguage(lang);
        SetStatus(Loc.Get("SettingsSavedToast"), false);
    }

    partial void OnDeleteDelayMsChanged(double value)
    {
        OnPropertyChanged(nameof(DelayDisplayText));
        OnPropertyChanged(nameof(IsDelay800));
        OnPropertyChanged(nameof(IsDelay1200));
        OnPropertyChanged(nameof(IsDelay2000));
        OnPropertyChanged(nameof(IsDelay3000));

        if (_initializing || double.IsNaN(value)) return;
        var clamped = Math.Clamp((int)Math.Round(value), 500, 5000);
        if (clamped != _settings.Settings.DeleteDelayMs)
        {
            _settings.SetDeleteDelay(clamped);
        }
    }

    partial void OnHideWhitelistedInListsChanged(bool value)
    {
        if (_initializing) return;
        _settings.SetHideWhitelistedInLists(value);
    }

    partial void OnStatusMessageChanged(string value) => OnPropertyChanged(nameof(HasStatusMessage));

    [RelayCommand]
    private void SetDelay800() => DeleteDelayMs = 800;

    [RelayCommand]
    private void SetDelay1200() => DeleteDelayMs = 1200;

    [RelayCommand]
    private void SetDelay2000() => DeleteDelayMs = 2000;

    [RelayCommand]
    private void SetDelay3000() => DeleteDelayMs = 3000;

    [RelayCommand]
    private void SaveSettings()
    {
        _settings.SetDeleteDelay((int)Math.Round(DeleteDelayMs));
        _settings.SetHideWhitelistedInLists(HideWhitelistedInLists);
        _settings.SetLanguage(SelectedLanguageIndex == 1 ? "en-US" : "tr-TR");
        SetStatus(Loc.Get("SettingsSavedToast"), false);
    }

    [RelayCommand]
    private void ClearTokenAndLogout()
    {
        _tokenStorage.ClearToken();
        State.SignOut();
        ServiceLocator.DashboardVm.TokenInput = string.Empty;
        ServiceLocator.DashboardVm.HasSavedToken = false;
        OnPropertyChanged(nameof(HasSavedToken));
        OnPropertyChanged(nameof(TokenStatusTitle));
        OnPropertyChanged(nameof(TokenUserHandle));
    }

    private void SyncWhitelist()
    {
        WhitelistEntries.Clear();
        foreach (var entry in _settings.Settings.Whitelist)
        {
            WhitelistEntries.Add(entry);
        }
        OnPropertyChanged(nameof(HasNoWhitelistEntries));
    }

    [RelayCommand]
    private void AddWhitelist()
    {
        var cleanId = NewWhitelistId.Trim();
        if (string.IsNullOrWhiteSpace(cleanId) || !ulong.TryParse(cleanId, out _))
        {
            SetStatus(Loc.Get("WhitelistInvalidId"), true);
            return;
        }

        var kind = NewWhitelistKindIndex switch
        {
            1 => "Channel",
            2 => "Server",
            _ => "User"
        };
        var added = _settings.AddWhitelist(cleanId, NewWhitelistLabel, kind);
        if (!added)
        {
            SetStatus(Loc.Get("WhitelistDuplicate"), true);
            return;
        }

        NewWhitelistId = string.Empty;
        NewWhitelistLabel = string.Empty;
        SyncWhitelist();
        SetStatus(Loc.Format("WhitelistAdded", cleanId), false);
    }

    public void RemoveWhitelist(WhitelistEntry entry)
    {
        if (_settings.RemoveWhitelist(entry.Id))
        {
            SyncWhitelist();
            SetStatus(Loc.Get("SettingsSavedToast"), false);
        }
    }

    [RelayCommand]
    private void OpenDataFolder()
    {
        try
        {
            Directory.CreateDirectory(_settings.DataDirectory);
            Process.Start(new ProcessStartInfo
            {
                FileName = _settings.DataDirectory,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            SetStatus(ex.Message, true);
        }
    }

    private void SetStatus(string message, bool isError)
    {
        IsErrorStatus = isError;
        StatusMessage = message;
    }
}
