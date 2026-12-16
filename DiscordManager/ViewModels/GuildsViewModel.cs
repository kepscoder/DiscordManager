using System.Collections.ObjectModel;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DiscordManager.Helpers;
using DiscordManager.Models;
using DiscordManager.Services;

namespace DiscordManager.ViewModels;

public partial class GuildsViewModel : ObservableObject
{
    public LocalizationService Loc { get; }
    private readonly SettingsService _settings;
    private readonly DiscordApiService _api;
    public AppStateService State { get; }

    private readonly List<SelectableGuildItem> _allGuilds = new();
    private CancellationTokenSource? _cts;

    public ObservableCollection<SelectableGuildItem> FilteredGuilds { get; } = new();
    public ObservableCollection<DiscordGuildChannel> SelectedGuildChannels { get; } = new();
    public ObservableCollection<string> LogEntries { get; } = new();

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private SelectableGuildItem? _selectedGuild;

    [ObservableProperty]
    private DiscordGuildChannel? _selectedChannel;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _isLoadingChannels;

    [ObservableProperty]
    private bool _isRunning;

    [ObservableProperty]
    private double _progressValue;

    [ObservableProperty]
    private bool _isProgressIndeterminate;

    [ObservableProperty]
    private int _selectedGuildCount;

    [ObservableProperty]
    private int _deletedCount;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _isErrorStatus;

    public bool HasSelectedGuild => SelectedGuild is not null;
    public bool HasNoGuilds => !IsLoading && FilteredGuilds.Count == 0;
    public bool HasNoTextChannels => HasSelectedGuild && !IsLoadingChannels && SelectedGuildChannels.Count == 0;
    public bool CanCleanSelectedChannel => SelectedGuild is not null && SelectedChannel is not null && !IsRunning;
    public bool HasStatusMessage => !string.IsNullOrWhiteSpace(StatusMessage);

    public GuildsViewModel(
        LocalizationService loc,
        SettingsService settings,
        DiscordApiService api,
        AppStateService state)
    {
        Loc = loc;
        _settings = settings;
        _api = api;
        State = state;

        State.DataRefreshed += (_, _) => DispatcherHelper.RunOnUI(SyncGuildsFromState);
        _settings.WhitelistChanged += (_, _) => DispatcherHelper.RunOnUI(RefreshWhitelistFlags);
    }

    partial void OnSearchQueryChanged(string value) => ApplyFilter();

    partial void OnStatusMessageChanged(string value) => OnPropertyChanged(nameof(HasStatusMessage));

    partial void OnIsRunningChanged(bool value) => OnPropertyChanged(nameof(CanCleanSelectedChannel));

    partial void OnSelectedChannelChanged(DiscordGuildChannel? value) => OnPropertyChanged(nameof(CanCleanSelectedChannel));

    partial void OnIsLoadingChannelsChanged(bool value) => OnPropertyChanged(nameof(HasNoTextChannels));

    partial void OnSelectedGuildChanged(SelectableGuildItem? value)
    {
        OnPropertyChanged(nameof(HasSelectedGuild));
        OnPropertyChanged(nameof(HasNoTextChannels));
        OnPropertyChanged(nameof(CanCleanSelectedChannel));
        SelectedGuildChannels.Clear();
        SelectedChannel = null;
        if (value is not null)
        {
            _ = LoadChannelsForSelectedGuildAsync();
        }
    }

    public void SyncGuildsFromState()
    {
        var previousSelectedId = SelectedGuild?.Id;
        var checkedIds = _allGuilds.Where(g => g.IsSelected).Select(g => g.Id).ToHashSet(StringComparer.Ordinal);

        foreach (var item in _allGuilds)
            item.PropertyChanged -= GuildItemOnPropertyChanged;

        _allGuilds.Clear();
        foreach (var guild in State.Guilds)
        {
            var isProtected = _settings.IsWhitelisted(guild.Id);
            var item = new SelectableGuildItem(guild, isProtected)
            {
                IsSelected = checkedIds.Contains(guild.Id) && !isProtected && !guild.Owner
            };
            item.PropertyChanged += GuildItemOnPropertyChanged;
            _allGuilds.Add(item);
        }

        ApplyFilter();
        UpdateSelectedCount();

        if (!string.IsNullOrWhiteSpace(previousSelectedId))
        {
            SelectedGuild = FilteredGuilds.FirstOrDefault(g => g.Id == previousSelectedId);
        }
    }

    private void RefreshWhitelistFlags()
    {
        foreach (var item in _allGuilds)
        {
            item.IsWhitelisted = _settings.IsWhitelisted(item.Id);
            if (item.IsWhitelisted && item.IsSelected)
                item.IsSelected = false;
        }
        ApplyFilter();
        UpdateSelectedCount();
    }

    private void GuildItemOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SelectableGuildItem.IsSelected))
            UpdateSelectedCount();
    }

    private void ApplyFilter()
    {
        var q = SearchQuery.Trim();
        var hideWhitelisted = _settings.Settings.HideWhitelistedInLists;
        FilteredGuilds.Clear();

        foreach (var item in _allGuilds)
        {
            if (hideWhitelisted && item.IsWhitelisted)
                continue;

            if (string.IsNullOrEmpty(q)
                || item.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
                || item.Id.Contains(q, StringComparison.OrdinalIgnoreCase))
            {
                FilteredGuilds.Add(item);
            }
        }

        OnPropertyChanged(nameof(HasNoGuilds));
    }

    private void UpdateSelectedCount() => SelectedGuildCount = _allGuilds.Count(g => g.IsSelected);

    public List<SelectableGuildItem> GetSelectedGuildsToLeave() =>
        _allGuilds.Where(g => g.IsSelected && g.CanLeave).ToList();

    [RelayCommand]
    public async Task RefreshAsync()
    {
        if (!State.IsAuthenticated || IsLoading) return;
        IsLoading = true;
        try
        {
            await State.RefreshGuildsAsync();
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

    [RelayCommand]
    private void SelectAllLeavable()
    {
        foreach (var g in FilteredGuilds)
        {
            if (g.CanLeave) g.IsSelected = true;
        }
        UpdateSelectedCount();
    }

    [RelayCommand]
    private void ClearSelection()
    {
        foreach (var g in _allGuilds)
            g.IsSelected = false;
        UpdateSelectedCount();
    }

    [RelayCommand]
    public async Task LoadChannelsForSelectedGuildAsync()
    {
        if (SelectedGuild is null || IsLoadingChannels) return;
        var guildId = SelectedGuild.Id;
        IsLoadingChannels = true;
        SelectedGuildChannels.Clear();
        SelectedChannel = null;

        try
        {
            var channels = await _api.GetGuildChannelsAsync(guildId);
            foreach (var ch in channels.Where(c => c.IsTextChannel).OrderBy(c => c.Position))
            {
                SelectedGuildChannels.Add(ch);
            }
            if (SelectedGuildChannels.Count > 0)
            {
                SelectedChannel = SelectedGuildChannels[0];
            }
        }
        catch (Exception ex)
        {
            AppendLog(Loc.Format("LogError", ex.Message));
        }
        finally
        {
            IsLoadingChannels = false;
            OnPropertyChanged(nameof(HasNoTextChannels));
        }
    }

    public async Task LeaveGuildsAsync(List<SelectableGuildItem> targets)
    {
        if (IsRunning || targets.Count == 0) return;

        _cts?.Dispose();
        _cts = new CancellationTokenSource();
        var ct = _cts.Token;

        IsRunning = true;
        IsProgressIndeterminate = false;
        ProgressValue = 0;
        var leftCount = 0;

        try
        {
            for (var i = 0; i < targets.Count; i++)
            {
                ct.ThrowIfCancellationRequested();
                var target = targets[i];
                if (!target.CanLeave) continue;

                await _api.LeaveGuildAsync(
                    target.Id,
                    retryAfter => AppendLog(Loc.Format("LogRateLimit", retryAfter)),
                    ct);

                leftCount++;
                AppendLog(Loc.Format("GuildLeftSuccess", target.Name));
                ProgressValue = (i + 1) * 100.0 / targets.Count;

                if (i < targets.Count - 1)
                {
                    await Task.Delay(Math.Max(600, _settings.Settings.DeleteDelayMs), ct);
                }
            }

            await State.RefreshGuildsAsync(ct);
            SetStatus(
                targets.Count == 1
                    ? Loc.Format("GuildLeftSuccess", targets[0].Name)
                    : Loc.Format("GuildLeaveBatchDone", leftCount),
                false);
        }
        catch (OperationCanceledException)
        {
            await State.RefreshGuildsAsync();
            AppendLog(Loc.Format("LogCancelled", leftCount));
        }
        catch (Exception ex)
        {
            SetStatus(ex.Message, true);
            AppendLog(Loc.Format("LogError", ex.Message));
        }
        finally
        {
            IsRunning = false;
        }
    }

    public async Task CleanSelectedChannelMessagesAsync()
    {
        if (IsRunning || SelectedGuild is null || SelectedChannel is null || State.CurrentUser is null)
            return;

        var guild = SelectedGuild;
        var channel = SelectedChannel;
        var currentUserId = State.CurrentUser.Id;

        _cts?.Dispose();
        _cts = new CancellationTokenSource();
        var ct = _cts.Token;

        IsRunning = true;
        IsProgressIndeterminate = true;
        DeletedCount = 0;
        AppendLog(Loc.Format("LogScanningChannel", $"{guild.Name} / #{channel.Name}", channel.Id));

        try
        {
            string? beforeId = null;
            while (true)
            {
                ct.ThrowIfCancellationRequested();
                var page = await _api.GetMessagesAsync(
                    channel.Id,
                    beforeId,
                    100,
                    retryAfter => AppendLog(Loc.Format("LogRateLimit", retryAfter)),
                    ct);

                if (page.Count == 0) break;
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
                            channel.Id,
                            msg.Id,
                            retryAfter => AppendLog(Loc.Format("LogRateLimit", retryAfter)),
                            ct);
                        DeletedCount++;
                        AppendLog(Loc.Format("LogDeletedMessage", DeletedCount, $"#{channel.Name}", msg.Id));
                    }
                    catch (OperationCanceledException)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        AppendLog(Loc.Format("LogDeleteFailed", msg.Id, ex.Message));
                    }

                    await Task.Delay(_settings.Settings.DeleteDelayMs, ct);
                }

                if (page.Count < 100) break;
                await Task.Delay(350, ct);
            }

            AppendLog(Loc.Format("LogChannelDone", $"#{channel.Name}", DeletedCount));
            SetStatus(Loc.Format("LogChannelDone", $"#{channel.Name}", DeletedCount), false);
        }
        catch (OperationCanceledException)
        {
            AppendLog(Loc.Format("LogCancelled", DeletedCount));
        }
        catch (Exception ex)
        {
            AppendLog(Loc.Format("LogError", ex.Message));
            SetStatus(ex.Message, true);
        }
        finally
        {
            IsProgressIndeterminate = false;
            IsRunning = false;
        }
    }

    [RelayCommand]
    private void StopOperation() => _cts?.Cancel();

    [RelayCommand]
    private void ClearConsole() => LogEntries.Clear();

    private void AppendLog(string message)
    {
        var line = $"[{DateTime.Now:HH:mm:ss}] {message}";
        DispatcherHelper.RunOnUI(() =>
        {
            LogEntries.Insert(0, line);
            while (LogEntries.Count > 300)
                LogEntries.RemoveAt(LogEntries.Count - 1);
        });
    }

    private void SetStatus(string message, bool isError)
    {
        IsErrorStatus = isError;
        StatusMessage = message;
    }
}
