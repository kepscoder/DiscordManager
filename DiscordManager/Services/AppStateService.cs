using CommunityToolkit.Mvvm.ComponentModel;
using DiscordManager.Models;

namespace DiscordManager.Services;

public partial class AppStateService : ObservableObject
{
    private readonly DiscordApiService _api;
    private readonly ArchiveDatabaseService _archiveDb;

    [ObservableProperty]
    private DiscordUser? _currentUser;

    [ObservableProperty]
    private bool _isAuthenticated;

    [ObservableProperty]
    private int _totalDmCount;

    [ObservableProperty]
    private int _directDmCount;

    [ObservableProperty]
    private int _groupDmCount;

    [ObservableProperty]
    private int _ownedGroupCount;

    [ObservableProperty]
    private int _friendCount;

    [ObservableProperty]
    private int _blockedCount;

    [ObservableProperty]
    private int _incomingRequestCount;

    [ObservableProperty]
    private int _outgoingRequestCount;

    [ObservableProperty]
    private int _pendingRequestCount;

    [ObservableProperty]
    private int _guildCount;

    [ObservableProperty]
    private int _activeSessionCount;

    [ObservableProperty]
    private int _archivedMessageCount;

    public List<DiscordChannel> Channels { get; private set; } = new();
    public List<DiscordRelationship> Relationships { get; private set; } = new();
    public List<DiscordGuild> Guilds { get; private set; } = new();

    public event EventHandler? AuthenticationChanged;
    public event EventHandler? DataRefreshed;
    public event EventHandler<string>? NavigationRequested;

    public AppStateService(DiscordApiService api, ArchiveDatabaseService archiveDb)
    {
        _api = api;
        _archiveDb = archiveDb;
    }

    public void RequestNavigation(string pageTag)
    {
        NavigationRequested?.Invoke(this, pageTag);
    }

    public async Task SignInAsync(DiscordUser user, CancellationToken ct = default)
    {
        CurrentUser = user;
        IsAuthenticated = true;
        AuthenticationChanged?.Invoke(this, EventArgs.Empty);
        await RefreshAllDataAsync(ct);
    }

    public void SignOut()
    {
        _api.ClearToken();
        CurrentUser = null;
        IsAuthenticated = false;
        Channels = new List<DiscordChannel>();
        Relationships = new List<DiscordRelationship>();
        Guilds = new List<DiscordGuild>();
        TotalDmCount = 0;
        DirectDmCount = 0;
        GroupDmCount = 0;
        OwnedGroupCount = 0;
        FriendCount = 0;
        BlockedCount = 0;
        IncomingRequestCount = 0;
        OutgoingRequestCount = 0;
        PendingRequestCount = 0;
        GuildCount = 0;
        ActiveSessionCount = 0;
        AuthenticationChanged?.Invoke(this, EventArgs.Empty);
        DataRefreshed?.Invoke(this, EventArgs.Empty);
    }

    public async Task RefreshAllDataAsync(CancellationToken ct = default)
    {
        await RefreshArchivedCountAsync(ct);

        if (!IsAuthenticated)
        {
            DataRefreshed?.Invoke(this, EventArgs.Empty);
            return;
        }

        var channelsTask = _api.GetDmChannelsAsync(ct);
        var relationshipsTask = _api.GetRelationshipsAsync(ct);
        var guildsTask = _api.GetGuildsAsync(ct);

        await Task.WhenAll(channelsTask, relationshipsTask, guildsTask);

        Channels = (await channelsTask)
            .OrderByDescending(c => ulong.TryParse(c.LastMessageId, out var id) ? id : 0UL)
            .ToList();

        Relationships = await relationshipsTask;
        Guilds = (await guildsTask)
            .OrderBy(g => g.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        RecalculateCounts();
        DataRefreshed?.Invoke(this, EventArgs.Empty);
    }

    public async Task RefreshChannelsAsync(CancellationToken ct = default)
    {
        if (!IsAuthenticated) return;

        Channels = (await _api.GetDmChannelsAsync(ct))
            .OrderByDescending(c => ulong.TryParse(c.LastMessageId, out var id) ? id : 0UL)
            .ToList();

        RecalculateCounts();
        DataRefreshed?.Invoke(this, EventArgs.Empty);
    }

    public async Task RefreshRelationshipsAsync(CancellationToken ct = default)
    {
        if (!IsAuthenticated) return;

        Relationships = await _api.GetRelationshipsAsync(ct);
        RecalculateCounts();
        DataRefreshed?.Invoke(this, EventArgs.Empty);
    }

    public async Task RefreshGuildsAsync(CancellationToken ct = default)
    {
        if (!IsAuthenticated) return;

        Guilds = (await _api.GetGuildsAsync(ct))
            .OrderBy(g => g.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        RecalculateCounts();
        DataRefreshed?.Invoke(this, EventArgs.Empty);
    }

    public async Task RefreshArchivedCountAsync(CancellationToken ct = default)
    {
        try
        {
            ArchivedMessageCount = await _archiveDb.GetTotalArchivedCountAsync(ct);
        }
        catch
        {
            ArchivedMessageCount = 0;
        }
    }

    private void RecalculateCounts()
    {
        var userId = CurrentUser?.Id;
        TotalDmCount = Channels.Count;
        DirectDmCount = Channels.Count(c => c.Type == 1);
        GroupDmCount = Channels.Count(c => c.Type == 3);
        OwnedGroupCount = Channels.Count(c => c.Type == 3 && !string.IsNullOrWhiteSpace(userId) && string.Equals(c.OwnerId, userId, StringComparison.Ordinal));
        FriendCount = Relationships.Count(r => r.Type == 1);
        BlockedCount = Relationships.Count(r => r.Type == 2);
        IncomingRequestCount = Relationships.Count(r => r.Type == 3);
        OutgoingRequestCount = Relationships.Count(r => r.Type == 4);
        PendingRequestCount = IncomingRequestCount + OutgoingRequestCount;
        GuildCount = Guilds.Count;
    }
}
