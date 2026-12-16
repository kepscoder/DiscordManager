using System.Collections.ObjectModel;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DiscordManager.Helpers;
using DiscordManager.Models;
using DiscordManager.Services;

namespace DiscordManager.ViewModels;

public partial class DmCleanerViewModel : ObservableObject
{
    public LocalizationService Loc { get; }
    private readonly SettingsService _settings;
    private readonly DiscordApiService _api;
    public AppStateService State { get; }

    private readonly List<SelectableChannelItem> _allChannels = new();
    private CancellationTokenSource? _cts;

    public ObservableCollection<SelectableChannelItem> FilteredChannels { get; } = new();
    public ObservableCollection<string> LogEntries { get; } = new();

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _isRunning;

    [ObservableProperty]
    private bool _isProgressIndeterminate;

    [ObservableProperty]
    private double _progressValue;

    [ObservableProperty]
    private int _deletedCount;

    [ObservableProperty]
    private int _scannedCount;

    [ObservableProperty]
    private int _selectedCount;

    [ObservableProperty]
    private string _statusText = string.Empty;

    [ObservableProperty]
    private int _currentDelayMs;

    public bool HasNoChannels => !IsLoading && FilteredChannels.Count == 0;

    public DmCleanerViewModel(
        LocalizationService loc,
        SettingsService settings,
        DiscordApiService api,
        AppStateService state)
    {
        Loc = loc;
        _settings = settings;
        _api = api;
        State = state;

        _currentDelayMs = _settings.Settings.DeleteDelayMs;
        _statusText = Loc.Get("StatusIdle");

        State.DataRefreshed += (_, _) => DispatcherHelper.RunOnUI(SyncChannelsFromState);
        _settings.WhitelistChanged += (_, _) => DispatcherHelper.RunOnUI(RefreshWhitelistFlags);
        _settings.SettingsChanged += (_, _) => DispatcherHelper.RunOnUI(() =>
        {
            CurrentDelayMs = _settings.Settings.DeleteDelayMs;
        });
        Loc.LanguageChanged += (_, _) =>
        {
            if (!IsRunning)
                StatusText = Loc.Get("StatusIdle");
        };
    }

    partial void OnSearchQueryChanged(string value)
    {
        ApplyFilter();
    }

    partial void OnIsLoadingChanged(bool value)
    {
        OnPropertyChanged(nameof(HasNoChannels));
    }

    public void SyncChannelsFromState()
    {
        var previouslySelected = _allChannels
            .Where(c => c.IsSelected)
            .Select(c => c.Id)
            .ToHashSet(StringComparer.Ordinal);

        foreach (var existing in _allChannels)
        {
            existing.PropertyChanged -= ChannelItemOnPropertyChanged;
        }

        _allChannels.Clear();
        foreach (var ch in State.Channels)
        {
            var isProtected = _settings.IsChannelProtected(ch);
            var item = new SelectableChannelItem(ch, isProtected)
            {
                IsSelected = previouslySelected.Contains(ch.Id) && !isProtected
            };
            item.PropertyChanged += ChannelItemOnPropertyChanged;
            _allChannels.Add(item);
        }

        ApplyFilter();
        UpdateSelectedCount();
    }

    private void RefreshWhitelistFlags()
    {
        foreach (var item in _allChannels)
        {
            item.IsWhitelisted = _settings.IsChannelProtected(item.Channel);
            if (item.IsWhitelisted && item.IsSelected)
            {
                item.IsSelected = false;
            }
        }
        ApplyFilter();
        UpdateSelectedCount();
    }

    private void ChannelItemOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SelectableChannelItem.IsSelected))
        {
            UpdateSelectedCount();
        }
    }

    private void ApplyFilter()
    {
        var query = SearchQuery.Trim();
        var hideWhitelisted = _settings.Settings.HideWhitelistedInLists;
        FilteredChannels.Clear();

        foreach (var item in _allChannels)
        {
            if (hideWhitelisted && item.IsWhitelisted)
                continue;

            if (string.IsNullOrEmpty(query) ||
                item.DisplayName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                item.Subtitle.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                item.Id.Contains(query, StringComparison.OrdinalIgnoreCase))
            {
                FilteredChannels.Add(item);
            }
        }

        OnPropertyChanged(nameof(HasNoChannels));
    }

    private void UpdateSelectedCount()
    {
        SelectedCount = _allChannels.Count(c => c.IsSelected);
    }

    [RelayCommand]
    public async Task RefreshChannelsAsync()
    {
        if (!State.IsAuthenticated || IsLoading)
            return;

        IsLoading = true;
        try
        {
            await State.RefreshChannelsAsync();
        }
        catch (Exception ex)
        {
            AppendLog(Loc.Format("LogError", ex.Message));
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void SelectAll()
    {
        foreach (var item in FilteredChannels)
        {
            if (!item.IsWhitelisted)
                item.IsSelected = true;
        }
        UpdateSelectedCount();
    }

    [RelayCommand]
    private void ClearSelection()
    {
        foreach (var item in _allChannels)
        {
            item.IsSelected = false;
        }
        UpdateSelectedCount();
    }

    [RelayCommand]
    private void ClearConsole()
    {
        LogEntries.Clear();
    }

    [RelayCommand]
    private void StopOperation()
    {
        if (_cts is not null && !_cts.IsCancellationRequested)
        {
            StatusText = Loc.Get("StatusStopping");
            _cts.Cancel();
        }
    }

    [RelayCommand]
    private void NavigateToDashboard()
    {
        State.RequestNavigation("dashboard");
    }

    public List<SelectableChannelItem> GetSelectedChannels()
    {
        return _allChannels.Where(c => c.IsSelected).ToList();
    }

    public async Task ExecuteDeletionForChannelsAsync(List<SelectableChannelItem> targets)
    {
        if (IsRunning || !State.IsAuthenticated || State.CurrentUser is null)
            return;

        if (targets.Count == 0)
        {
            AppendLog(Loc.Get("DmSelectAtLeastOne"));
            return;
        }

        var currentUserId = State.CurrentUser.Id;
        _cts?.Dispose();
        _cts = new CancellationTokenSource();
        var ct = _cts.Token;

        IsRunning = true;
        DeletedCount = 0;
        ScannedCount = 0;
        ProgressValue = 0;
        IsProgressIndeterminate = targets.Count == 1;

        var delayMs = _settings.Settings.DeleteDelayMs;
        AppendLog(Loc.Format("LogStartBatch", targets.Count, delayMs));

        try
        {
            for (var index = 0; index < targets.Count; index++)
            {
                ct.ThrowIfCancellationRequested();
                var target = targets[index];

                if (_settings.IsChannelProtected(target.Channel))
                {
                    AppendLog(Loc.Format("LogSkippingWhitelist", target.DisplayName, target.Id));
                    if (!IsProgressIndeterminate)
                        ProgressValue = (index + 1) * 100.0 / targets.Count;
                    continue;
                }

                StatusText = Loc.Format("StatusRunning", target.DisplayName);
                AppendLog(Loc.Format("LogScanningChannel", target.DisplayName, target.Id));

                var channelDeleted = 0;
                string? beforeId = null;

                while (true)
                {
                    ct.ThrowIfCancellationRequested();

                    var page = await _api.GetMessagesAsync(
                        target.Id,
                        beforeId,
                        100,
                        retryAfter => AppendLog(Loc.Format("LogRateLimit", retryAfter)),
                        ct);

                    if (page.Count == 0)
                        break;

                    ScannedCount += page.Count;
                    beforeId = page[^1].Id;

                    var ownMessages = page
                        .Where(m => m.Author is not null
                                    && string.Equals(m.Author.Id, currentUserId, StringComparison.Ordinal)
                                    && m.IsDeletableType)
                        .ToList();

                    AppendLog(Loc.Format("LogPageFetched", page.Count, ownMessages.Count));

                    foreach (var msg in ownMessages)
                    {
                        ct.ThrowIfCancellationRequested();

                        try
                        {
                            await _api.DeleteMessageAsync(
                                target.Id,
                                msg.Id,
                                retryAfter => AppendLog(Loc.Format("LogRateLimit", retryAfter)),
                                ct);

                            DeletedCount++;
                            channelDeleted++;
                            target.DeletedCount = channelDeleted;
                            AppendLog(Loc.Format("LogDeletedMessage", DeletedCount, target.DisplayName, msg.Id));
                        }
                        catch (OperationCanceledException)
                        {
                            throw;
                        }
                        catch (Exception ex)
                        {
                            AppendLog(Loc.Format("LogDeleteFailed", msg.Id, ex.Message));
                        }

                        var currentDelay = _settings.Settings.DeleteDelayMs;
                        await Task.Delay(currentDelay, ct);
                    }

                    if (page.Count < 100)
                        break;

                    await Task.Delay(350, ct);
                }

                AppendLog(Loc.Format("LogChannelDone", target.DisplayName, channelDeleted));
                if (!IsProgressIndeterminate)
                    ProgressValue = (index + 1) * 100.0 / targets.Count;
            }

            ProgressValue = 100;
            StatusText = Loc.Format("StatusDone", DeletedCount);
            AppendLog(Loc.Format("LogBatchComplete", DeletedCount));
        }
        catch (OperationCanceledException)
        {
            StatusText = Loc.Format("StatusDone", DeletedCount);
            AppendLog(Loc.Format("LogCancelled", DeletedCount));
        }
        catch (Exception ex)
        {
            StatusText = Loc.Get("StatusIdle");
            AppendLog(Loc.Format("LogError", ex.Message));
        }
        finally
        {
            IsProgressIndeterminate = false;
            IsRunning = false;
        }
    }

    private void AppendLog(string message)
    {
        var line = $"[{DateTime.Now:HH:mm:ss}] {message}";
        DispatcherHelper.RunOnUI(() =>
        {
            LogEntries.Insert(0, line);
            while (LogEntries.Count > 400)
            {
                LogEntries.RemoveAt(LogEntries.Count - 1);
            }
        });
    }
}
