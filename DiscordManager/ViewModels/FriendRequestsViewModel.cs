using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DiscordManager.Helpers;
using DiscordManager.Models;
using DiscordManager.Services;

namespace DiscordManager.ViewModels;

public partial class FriendRequestsViewModel : ObservableObject
{
    public LocalizationService Loc { get; }
    private readonly SettingsService _settings;
    private readonly DiscordApiService _api;
    public AppStateService State { get; }

    private readonly List<DiscordRelationship> _allIncoming = new();
    private readonly List<DiscordRelationship> _allOutgoing = new();
    private CancellationTokenSource? _cts;

    public ObservableCollection<DiscordRelationship> FilteredIncoming { get; } = new();
    public ObservableCollection<DiscordRelationship> FilteredOutgoing { get; } = new();

    [ObservableProperty]
    private int _activeTabIndex; // 0 = Incoming, 1 = Outgoing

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

    public bool IsIncomingTab => ActiveTabIndex == 0;
    public bool IsOutgoingTab => ActiveTabIndex == 1;
    public int IncomingCount => _allIncoming.Count;
    public int OutgoingCount => _allOutgoing.Count;
    public bool HasIncoming => _allIncoming.Count > 0;
    public bool HasOutgoing => _allOutgoing.Count > 0;
    public bool HasNoIncoming => !IsBusy && FilteredIncoming.Count == 0;
    public bool HasNoOutgoing => !IsBusy && FilteredOutgoing.Count == 0;
    public bool HasStatusMessage => !string.IsNullOrWhiteSpace(StatusMessage);

    public FriendRequestsViewModel(
        LocalizationService loc,
        SettingsService settings,
        DiscordApiService api,
        AppStateService state)
    {
        Loc = loc;
        _settings = settings;
        _api = api;
        State = state;

        State.DataRefreshed += (_, _) => DispatcherHelper.RunOnUI(SyncFromState);
    }

    partial void OnActiveTabIndexChanged(int value)
    {
        OnPropertyChanged(nameof(IsIncomingTab));
        OnPropertyChanged(nameof(IsOutgoingTab));
    }

    partial void OnSearchQueryChanged(string value) => ApplyFilter();

    partial void OnStatusMessageChanged(string value) => OnPropertyChanged(nameof(HasStatusMessage));

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(HasNoIncoming));
        OnPropertyChanged(nameof(HasNoOutgoing));
    }

    [RelayCommand]
    private void SwitchToIncoming() => ActiveTabIndex = 0;

    [RelayCommand]
    private void SwitchToOutgoing() => ActiveTabIndex = 1;

    public void SyncFromState()
    {
        _allIncoming.Clear();
        _allOutgoing.Clear();

        _allIncoming.AddRange(State.Relationships
            .Where(r => r.Type == 3)
            .OrderBy(r => r.DisplayName, StringComparer.OrdinalIgnoreCase));

        _allOutgoing.AddRange(State.Relationships
            .Where(r => r.Type == 4)
            .OrderBy(r => r.DisplayName, StringComparer.OrdinalIgnoreCase));

        OnPropertyChanged(nameof(IncomingCount));
        OnPropertyChanged(nameof(OutgoingCount));
        OnPropertyChanged(nameof(HasIncoming));
        OnPropertyChanged(nameof(HasOutgoing));
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        var q = SearchQuery.Trim();

        FilteredIncoming.Clear();
        foreach (var item in _allIncoming)
        {
            if (Matches(item, q)) FilteredIncoming.Add(item);
        }

        FilteredOutgoing.Clear();
        foreach (var item in _allOutgoing)
        {
            if (Matches(item, q)) FilteredOutgoing.Add(item);
        }

        OnPropertyChanged(nameof(HasNoIncoming));
        OnPropertyChanged(nameof(HasNoOutgoing));
    }

    private static bool Matches(DiscordRelationship r, string q) =>
        string.IsNullOrEmpty(q)
        || r.DisplayName.Contains(q, StringComparison.OrdinalIgnoreCase)
        || r.Handle.Contains(q, StringComparison.OrdinalIgnoreCase)
        || r.UserId.Contains(q, StringComparison.OrdinalIgnoreCase);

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

    public async Task AcceptRequestAsync(DiscordRelationship req)
    {
        if (IsBusy || IsBatchRunning) return;
        IsBusy = true;
        try
        {
            await _api.AcceptFriendRequestAsync(req.UserId);
            await State.RefreshRelationshipsAsync();
            SetStatus(Loc.Format("RequestAcceptedSuccess", req.DisplayName), false);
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

    public async Task DeclineOrCancelRequestAsync(DiscordRelationship req)
    {
        if (IsBusy || IsBatchRunning) return;
        IsBusy = true;
        try
        {
            await _api.RemoveRelationshipAsync(req.UserId);
            await State.RefreshRelationshipsAsync();
            SetStatus(Loc.Format("RequestDeclinedSuccess", req.DisplayName), false);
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

    public async Task BlockRequestUserAsync(DiscordRelationship req)
    {
        if (IsBusy || IsBatchRunning) return;
        IsBusy = true;
        try
        {
            await _api.BlockUserAsync(req.UserId);
            await State.RefreshRelationshipsAsync();
            SetStatus(Loc.Format("UserBlockedSuccess", req.DisplayName), false);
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

    public async Task AcceptAllIncomingAsync()
    {
        if (IsBusy || IsBatchRunning || _allIncoming.Count == 0) return;
        await RunBatchAsync(_allIncoming.ToList(), accept: true);
    }

    public async Task CancelAllOutgoingAsync()
    {
        if (IsBusy || IsBatchRunning || _allOutgoing.Count == 0) return;
        await RunBatchAsync(_allOutgoing.ToList(), accept: false);
    }

    private async Task RunBatchAsync(List<DiscordRelationship> targets, bool accept)
    {
        _cts?.Dispose();
        _cts = new CancellationTokenSource();
        var ct = _cts.Token;

        IsBatchRunning = true;
        BatchProgress = 0;
        var done = 0;

        try
        {
            for (var i = 0; i < targets.Count; i++)
            {
                ct.ThrowIfCancellationRequested();
                var item = targets[i];
                SetStatus(Loc.Format("RequestsBatchProgress", i + 1, targets.Count, item.DisplayName), false);

                if (accept)
                    await _api.AcceptFriendRequestAsync(item.UserId, null, ct);
                else
                    await _api.RemoveRelationshipAsync(item.UserId, null, ct);

                done++;
                BatchProgress = (i + 1) * 100.0 / targets.Count;

                if (i < targets.Count - 1)
                {
                    await Task.Delay(Math.Max(450, _settings.Settings.DeleteDelayMs / 2), ct);
                }
            }

            await State.RefreshRelationshipsAsync(ct);
            SetStatus(Loc.Format("RequestsBatchDone", done), false);
        }
        catch (OperationCanceledException)
        {
            await State.RefreshRelationshipsAsync();
            SetStatus(Loc.Format("LogCancelled", done), false);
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
    private void StopBatch() => _cts?.Cancel();

    private void SetStatus(string message, bool isError)
    {
        IsErrorStatus = isError;
        StatusMessage = message;
    }
}
