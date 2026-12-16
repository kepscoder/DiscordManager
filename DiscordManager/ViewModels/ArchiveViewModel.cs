using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DiscordManager.Helpers;
using DiscordManager.Models;
using DiscordManager.Services;

namespace DiscordManager.ViewModels;

public partial class ArchiveViewModel : ObservableObject
{
    public LocalizationService Loc { get; }
    private readonly DiscordApiService _api;
    private readonly ArchiveDatabaseService _db;
    public AppStateService State { get; }

    private CancellationTokenSource? _cts;

    public ObservableCollection<SelectableChannelItem> LiveChannels { get; } = new();
    public ObservableCollection<string> BackupLogs { get; } = new();

    public ObservableCollection<ArchivedChannelSummary> ArchivedChannels { get; } = new();
    public ObservableCollection<ArchivedMessage> ReaderMessages { get; } = new();

    [ObservableProperty]
    private int _activeTabIndex; // 0 = Backup, 1 = Offline Reader

    [ObservableProperty]
    private bool _isBackingUp;

    [ObservableProperty]
    private double _backupProgress;

    [ObservableProperty]
    private int _sessionArchivedCount;

    [ObservableProperty]
    private int _totalArchivedCount;

    [ObservableProperty]
    private ArchivedChannelSummary? _selectedArchivedChannel;

    [ObservableProperty]
    private string _readerKeyword = string.Empty;

    [ObservableProperty]
    private bool _isReaderLoading;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _isErrorStatus;

    public bool IsBackupTab => ActiveTabIndex == 0;
    public bool IsReaderTab => ActiveTabIndex == 1;
    public bool HasNoReaderResults => !IsReaderLoading && ReaderMessages.Count == 0;
    public bool HasStatusMessage => !string.IsNullOrWhiteSpace(StatusMessage);
    public bool CanDeleteSelectedChannelArchive =>
        SelectedArchivedChannel is not null && !string.IsNullOrWhiteSpace(SelectedArchivedChannel.ChannelId);

    public ArchiveViewModel(
        LocalizationService loc,
        DiscordApiService api,
        ArchiveDatabaseService db,
        AppStateService state)
    {
        Loc = loc;
        _api = api;
        _db = db;
        State = state;

        State.DataRefreshed += (_, _) => DispatcherHelper.RunOnUI(SyncLiveChannels);
        Loc.LanguageChanged += (_, _) => DispatcherHelper.RunOnUI(async () => await RefreshArchivedChannelsOnlyAsync());
    }

    partial void OnActiveTabIndexChanged(int value)
    {
        OnPropertyChanged(nameof(IsBackupTab));
        OnPropertyChanged(nameof(IsReaderTab));
        if (value == 1)
        {
            _ = LoadArchiveReaderAsync();
        }
    }

    partial void OnStatusMessageChanged(string value) => OnPropertyChanged(nameof(HasStatusMessage));

    partial void OnSelectedArchivedChannelChanged(ArchivedChannelSummary? value)
    {
        OnPropertyChanged(nameof(CanDeleteSelectedChannelArchive));
        _ = SearchArchiveAsync();
    }

    partial void OnIsReaderLoadingChanged(bool value) => OnPropertyChanged(nameof(HasNoReaderResults));

    public void SyncLiveChannels()
    {
        var selectedIds = LiveChannels.Where(c => c.IsSelected).Select(c => c.Id).ToHashSet();
        LiveChannels.Clear();
        foreach (var ch in State.Channels)
        {
            LiveChannels.Add(new SelectableChannelItem(ch, false)
            {
                IsSelected = selectedIds.Contains(ch.Id)
            });
        }
    }

    [RelayCommand]
    private void SelectAllBackupChannels()
    {
        foreach (var item in LiveChannels)
            item.IsSelected = true;
    }

    [RelayCommand]
    private void ClearBackupSelection()
    {
        foreach (var item in LiveChannels)
            item.IsSelected = false;
    }

    [RelayCommand]
    private void SwitchToBackupTab() => ActiveTabIndex = 0;

    [RelayCommand]
    private void SwitchToReaderTab() => ActiveTabIndex = 1;

    [RelayCommand]
    private void NavigateToDashboard() => State.RequestNavigation("dashboard");

    [RelayCommand]
    public async Task StartBackupAsync()
    {
        if (IsBackingUp || !State.IsAuthenticated) return;

        var targets = LiveChannels.Where(c => c.IsSelected).ToList();
        if (targets.Count == 0)
        {
            SetStatus(Loc.Get("ArchiveSelectAtLeastOne"), true);
            return;
        }

        _cts?.Dispose();
        _cts = new CancellationTokenSource();
        var ct = _cts.Token;

        IsBackingUp = true;
        BackupProgress = 0;
        SessionArchivedCount = 0;
        AppendLog(Loc.Format("ArchiveBackupStarted", targets.Count));

        try
        {
            for (var i = 0; i < targets.Count; i++)
            {
                ct.ThrowIfCancellationRequested();
                var target = targets[i];
                var channelCount = 0;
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

                    beforeId = page[^1].Id;

                    var records = page.Select(m => new ArchivedMessage
                    {
                        MessageId = m.Id,
                        ChannelId = target.Id,
                        ChannelName = target.DisplayName,
                        AuthorId = m.Author?.Id ?? "unknown",
                        AuthorName = m.Author?.DisplayName ?? "Unknown",
                        Content = m.Content ?? string.Empty,
                        Timestamp = m.Timestamp.ToString("O"),
                        AttachmentUrls = string.Join("\n", m.Attachments.Select(a => a.Url).Where(u => !string.IsNullOrWhiteSpace(u)))
                    }).ToList();

                    await _db.UpsertMessagesAsync(records, ct);
                    channelCount += records.Count;
                    SessionArchivedCount += records.Count;
                    target.DeletedCount = channelCount;

                    AppendLog(Loc.Format("ArchiveChannelProgress", target.DisplayName, channelCount));

                    if (page.Count < 100)
                        break;

                    await Task.Delay(350, ct);
                }

                AppendLog(Loc.Format("ArchiveChannelCompleted", target.DisplayName, channelCount));
                BackupProgress = (i + 1) * 100.0 / targets.Count;
            }

            AppendLog(Loc.Format("ArchiveBackupDone", SessionArchivedCount));
            await State.RefreshArchivedCountAsync(ct);
            await LoadArchiveReaderAsync();
        }
        catch (OperationCanceledException)
        {
            AppendLog(Loc.Format("LogCancelled", SessionArchivedCount));
            await State.RefreshArchivedCountAsync();
            await LoadArchiveReaderAsync();
        }
        catch (Exception ex)
        {
            AppendLog(Loc.Format("LogError", ex.Message));
            SetStatus(ex.Message, true);
        }
        finally
        {
            IsBackingUp = false;
        }
    }

    [RelayCommand]
    private void StopBackup()
    {
        _cts?.Cancel();
    }

    public async Task LoadArchiveReaderAsync()
    {
        await RefreshArchivedChannelsOnlyAsync();
        await SearchArchiveAsync();
    }

    private async Task RefreshArchivedChannelsOnlyAsync()
    {
        var previousId = SelectedArchivedChannel?.ChannelId;
        var channels = await _db.GetArchivedChannelsAsync();
        TotalArchivedCount = await _db.GetTotalArchivedCountAsync();

        ArchivedChannels.Clear();
        ArchivedChannels.Add(new ArchivedChannelSummary
        {
            ChannelId = string.Empty,
            ChannelName = Loc.AllChannelsOption,
            MessageCount = TotalArchivedCount
        });

        foreach (var ch in channels)
        {
            ArchivedChannels.Add(ch);
        }

        SelectedArchivedChannel = ArchivedChannels.FirstOrDefault(c => c.ChannelId == previousId)
            ?? ArchivedChannels.FirstOrDefault();
    }

    [RelayCommand]
    public async Task SearchArchiveAsync()
    {
        IsReaderLoading = true;
        try
        {
            var channelId = SelectedArchivedChannel?.ChannelId;
            var messages = await _db.SearchMessagesAsync(
                string.IsNullOrWhiteSpace(channelId) ? null : channelId,
                ReaderKeyword,
                1000);

            ReaderMessages.Clear();
            foreach (var msg in messages)
            {
                ReaderMessages.Add(msg);
            }
            TotalArchivedCount = await _db.GetTotalArchivedCountAsync();
            OnPropertyChanged(nameof(HasNoReaderResults));
        }
        catch (Exception ex)
        {
            SetStatus(ex.Message, true);
        }
        finally
        {
            IsReaderLoading = false;
        }
    }

    [RelayCommand]
    public async Task DeleteSelectedChannelArchiveAsync()
    {
        if (SelectedArchivedChannel is null || string.IsNullOrWhiteSpace(SelectedArchivedChannel.ChannelId))
            return;

        var ch = SelectedArchivedChannel;
        await _db.DeleteChannelArchiveAsync(ch.ChannelId);
        await State.RefreshArchivedCountAsync();
        await LoadArchiveReaderAsync();
        SetStatus(Loc.Format("ArchiveChannelDeleted", ch.ChannelName), false);
    }

    public async Task<int> ExportToJsonAsync(string filePath)
    {
        var channelId = SelectedArchivedChannel?.ChannelId;
        var messages = await _db.SearchMessagesAsync(
            string.IsNullOrWhiteSpace(channelId) ? null : channelId,
            ReaderKeyword,
            0);

        var json = JsonSerializer.Serialize(messages, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        await File.WriteAllTextAsync(filePath, json, Encoding.UTF8);
        SetStatus(Loc.Format("ArchiveExportSuccess", messages.Count, filePath), false);
        return messages.Count;
    }

    public async Task<int> ExportToTxtAsync(string filePath)
    {
        var channelId = SelectedArchivedChannel?.ChannelId;
        var messages = await _db.SearchMessagesAsync(
            string.IsNullOrWhiteSpace(channelId) ? null : channelId,
            ReaderKeyword,
            0);

        var sb = new StringBuilder();
        foreach (var msg in messages.OrderBy(m => m.Timestamp, StringComparer.Ordinal))
        {
            sb.AppendLine($"[{msg.FormattedTimestamp}] [{msg.ChannelName}] {msg.AuthorName} ({msg.AuthorId}):");
            if (!string.IsNullOrWhiteSpace(msg.Content))
            {
                sb.AppendLine($"  {msg.Content}");
            }
            if (msg.HasAttachments)
            {
                foreach (var url in msg.AttachmentUrls.Split('\n', StringSplitOptions.RemoveEmptyEntries))
                {
                    sb.AppendLine($"  [Attachment] {url}");
                }
            }
            sb.AppendLine();
        }

        await File.WriteAllTextAsync(filePath, sb.ToString(), Encoding.UTF8);
        SetStatus(Loc.Format("ArchiveExportSuccess", messages.Count, filePath), false);
        return messages.Count;
    }

    private void AppendLog(string message)
    {
        var line = $"[{DateTime.Now:HH:mm:ss}] {message}";
        DispatcherHelper.RunOnUI(() =>
        {
            BackupLogs.Insert(0, line);
            while (BackupLogs.Count > 300)
            {
                BackupLogs.RemoveAt(BackupLogs.Count - 1);
            }
        });
    }

    private void SetStatus(string message, bool isError)
    {
        IsErrorStatus = isError;
        StatusMessage = message;
    }
}
