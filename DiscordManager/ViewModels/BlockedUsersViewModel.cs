using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DiscordManager.Helpers;
using DiscordManager.Models;
using DiscordManager.Services;

namespace DiscordManager.ViewModels;

public partial class BlockedUsersViewModel : ObservableObject
{
    public LocalizationService Loc { get; }
    private readonly SettingsService _settings;
    private readonly DiscordApiService _api;
    public AppStateService State { get; }

    private readonly List<DiscordRelationship> _allBlocked = new();
    private CancellationTokenSource? _cts;

    public ObservableCollection<DiscordRelationship> FilteredBlocked { get; } = new();

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private bool _isBatchRunning;

    [ObservableProperty]
    private double _batchProgress;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _isErrorStatus;

    public bool HasNoBlocked => !IsBusy && FilteredBlocked.Count == 0;
    public bool HasBlockedUsers => _allBlocked.Count > 0;
    public bool HasStatusMessage => !string.IsNullOrWhiteSpace(StatusMessage);

    public BlockedUsersViewModel(
        LocalizationService loc,
        SettingsService settings,
        DiscordApiService api,
        AppStateService state)
    {
        Loc = loc;
        _settings = settings;
        _api = api;
        State = state;

        State.DataRefreshed += (_, _) => DispatcherHelper.RunOnUI(SyncBlockedFromState);
        _settings.WhitelistChanged += (_, _) => DispatcherHelper.RunOnUI(ApplyFilter);
    }

    partial void OnSearchQueryChanged(string value) => ApplyFilter();

    partial void OnStatusMessageChanged(string value) => OnPropertyChanged(nameof(HasStatusMessage));

    partial void OnIsBusyChanged(bool value) => OnPropertyChanged(nameof(HasNoBlocked));

    public void SyncBlockedFromState()
    {
        _allBlocked.Clear();
        _allBlocked.AddRange(State.Relationships
            .Where(r => r.Type == 2)
            .OrderBy(r => r.DisplayName, StringComparer.OrdinalIgnoreCase));
        ApplyFilter();
        OnPropertyChanged(nameof(HasBlockedUsers));
    }

    private void ApplyFilter()
    {
        var query = SearchQuery.Trim();
        var hideWhitelisted = _settings.Settings.HideWhitelistedInLists;
        FilteredBlocked.Clear();
        foreach (var item in _allBlocked)
        {
            if (hideWhitelisted && _settings.IsWhitelisted(item.UserId))
                continue;

            if (string.IsNullOrEmpty(query) ||
                item.DisplayName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                item.Handle.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                item.UserId.Contains(query, StringComparison.OrdinalIgnoreCase))
            {
                FilteredBlocked.Add(item);
            }
        }
        OnPropertyChanged(nameof(HasNoBlocked));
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

    public async Task UnblockUserAsync(DiscordRelationship user)
    {
        if (IsBusy || IsBatchRunning) return;

        IsBusy = true;
        try
        {
            await _api.RemoveRelationshipAsync(user.UserId);
            await State.RefreshRelationshipsAsync();
            SetStatus(Loc.Format("UnblockSuccess", user.DisplayName), false);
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

    public async Task UnblockAllAsync()
    {
        if (IsBusy || IsBatchRunning || _allBlocked.Count == 0) return;

        var targets = _allBlocked.ToList();
        _cts?.Dispose();
        _cts = new CancellationTokenSource();
        var ct = _cts.Token;

        IsBatchRunning = true;
        BatchProgress = 0;
        var unblocked = 0;

        try
        {
            for (var i = 0; i < targets.Count; i++)
            {
                ct.ThrowIfCancellationRequested();
                var target = targets[i];
                SetStatus(Loc.Format("UnblockAllProgress", i + 1, targets.Count, target.DisplayName), false);

                await _api.RemoveRelationshipAsync(target.UserId, null, ct);
                unblocked++;
                BatchProgress = (i + 1) * 100.0 / targets.Count;

                if (i < targets.Count - 1)
                {
                    await Task.Delay(Math.Max(400, _settings.Settings.DeleteDelayMs / 2), ct);
                }
            }

            await State.RefreshRelationshipsAsync(ct);
            SetStatus(Loc.Format("UnblockAllDone", unblocked), false);
        }
        catch (OperationCanceledException)
        {
            await State.RefreshRelationshipsAsync();
            SetStatus(Loc.Format("LogCancelled", unblocked), false);
        }
        catch (Exception ex)
        {
            SetStatus(ex.Message, true);
        }
        finally
        {
            IsBatchRunning = false;
        }
    }

    [RelayCommand]
    private void StopBatch()
    {
        _cts?.Cancel();
    }

    [RelayCommand]
    private void NavigateToDashboard() => State.RequestNavigation("dashboard");

    private void SetStatus(string message, bool isError)
    {
        IsErrorStatus = isError;
        StatusMessage = message;
    }
}
