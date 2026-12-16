using DiscordManager.Models;
using Microsoft.Data.Sqlite;

namespace DiscordManager.Services;

public sealed class ArchiveDatabaseService
{
    public string DatabasePath { get; }
    private readonly string _connectionString;

    public ArchiveDatabaseService(SettingsService settingsService)
    {
        DatabasePath = Path.Combine(settingsService.DataDirectory, "archive.db");
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Cache = SqliteCacheMode.Shared
        }.ToString();
    }

    public async Task InitializeAsync()
    {
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync();

        var sql = """
            CREATE TABLE IF NOT EXISTS Messages (
                MessageId TEXT PRIMARY KEY,
                ChannelId TEXT NOT NULL,
                ChannelName TEXT NOT NULL,
                AuthorId TEXT NOT NULL,
                AuthorName TEXT NOT NULL,
                Content TEXT NOT NULL,
                Timestamp TEXT NOT NULL,
                AttachmentUrls TEXT NOT NULL
            );

            CREATE INDEX IF NOT EXISTS IX_Messages_ChannelId ON Messages (ChannelId);
            CREATE INDEX IF NOT EXISTS IX_Messages_Timestamp ON Messages (Timestamp DESC);
            CREATE INDEX IF NOT EXISTS IX_Messages_Content ON Messages (Content);
            """;

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task UpsertMessagesAsync(IEnumerable<ArchivedMessage> messages, CancellationToken ct = default)
    {
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var transaction = await conn.BeginTransactionAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = (SqliteTransaction)transaction;
        cmd.CommandText = """
            INSERT INTO Messages (MessageId, ChannelId, ChannelName, AuthorId, AuthorName, Content, Timestamp, AttachmentUrls)
            VALUES ($messageId, $channelId, $channelName, $authorId, $authorName, $content, $timestamp, $attachmentUrls)
            ON CONFLICT(MessageId) DO UPDATE SET
                ChannelName = excluded.ChannelName,
                AuthorName = excluded.AuthorName,
                Content = excluded.Content,
                Timestamp = excluded.Timestamp,
                AttachmentUrls = excluded.AttachmentUrls;
            """;

        var pMessageId = cmd.Parameters.Add("$messageId", SqliteType.Text);
        var pChannelId = cmd.Parameters.Add("$channelId", SqliteType.Text);
        var pChannelName = cmd.Parameters.Add("$channelName", SqliteType.Text);
        var pAuthorId = cmd.Parameters.Add("$authorId", SqliteType.Text);
        var pAuthorName = cmd.Parameters.Add("$authorName", SqliteType.Text);
        var pContent = cmd.Parameters.Add("$content", SqliteType.Text);
        var pTimestamp = cmd.Parameters.Add("$timestamp", SqliteType.Text);
        var pAttachmentUrls = cmd.Parameters.Add("$attachmentUrls", SqliteType.Text);

        foreach (var msg in messages)
        {
            ct.ThrowIfCancellationRequested();
            pMessageId.Value = msg.MessageId;
            pChannelId.Value = msg.ChannelId;
            pChannelName.Value = msg.ChannelName;
            pAuthorId.Value = msg.AuthorId;
            pAuthorName.Value = msg.AuthorName;
            pContent.Value = msg.Content;
            pTimestamp.Value = msg.Timestamp;
            pAttachmentUrls.Value = msg.AttachmentUrls;
            await cmd.ExecuteNonQueryAsync(ct);
        }

        await transaction.CommitAsync(ct);
    }

    public async Task<List<ArchivedChannelSummary>> GetArchivedChannelsAsync(CancellationToken ct = default)
    {
        var results = new List<ArchivedChannelSummary>();
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT ChannelId, MAX(ChannelName) AS ChannelName, COUNT(*) AS MsgCount, MAX(Timestamp) AS LastTs
            FROM Messages
            GROUP BY ChannelId
            ORDER BY LastTs DESC;
            """;

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            results.Add(new ArchivedChannelSummary
            {
                ChannelId = reader.GetString(0),
                ChannelName = reader.GetString(1),
                MessageCount = reader.GetInt32(2),
                LastTimestamp = reader.IsDBNull(3) ? string.Empty : reader.GetString(3)
            });
        }

        return results;
    }

    public async Task<List<ArchivedMessage>> SearchMessagesAsync(
        string? channelId,
        string? keyword,
        int limit = 1000,
        CancellationToken ct = default)
    {
        var results = new List<ArchivedMessage>();
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = conn.CreateCommand();
        var conditions = new List<string>();

        if (!string.IsNullOrWhiteSpace(channelId))
        {
            conditions.Add("ChannelId = $channelId");
            cmd.Parameters.AddWithValue("$channelId", channelId);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            conditions.Add("(Content LIKE $kw OR AuthorName LIKE $kw OR AttachmentUrls LIKE $kw OR ChannelName LIKE $kw)");
            cmd.Parameters.AddWithValue("$kw", $"%{keyword.Trim()}%");
        }

        var whereClause = conditions.Count > 0 ? "WHERE " + string.Join(" AND ", conditions) : string.Empty;
        var limitClause = limit > 0 ? $"LIMIT {limit}" : string.Empty;

        cmd.CommandText = $"""
            SELECT MessageId, ChannelId, ChannelName, AuthorId, AuthorName, Content, Timestamp, AttachmentUrls
            FROM Messages
            {whereClause}
            ORDER BY Timestamp DESC
            {limitClause};
            """;

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            results.Add(new ArchivedMessage
            {
                MessageId = reader.GetString(0),
                ChannelId = reader.GetString(1),
                ChannelName = reader.GetString(2),
                AuthorId = reader.GetString(3),
                AuthorName = reader.GetString(4),
                Content = reader.GetString(5),
                Timestamp = reader.GetString(6),
                AttachmentUrls = reader.GetString(7)
            });
        }

        return results;
    }

    public async Task<int> GetTotalArchivedCountAsync(CancellationToken ct = default)
    {
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Messages;";
        var result = await cmd.ExecuteScalarAsync(ct);
        return Convert.ToInt32(result);
    }

    public async Task DeleteChannelArchiveAsync(string channelId, CancellationToken ct = default)
    {
        await using var conn = new SqliteConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Messages WHERE ChannelId = $channelId;";
        cmd.Parameters.AddWithValue("$channelId", channelId);
        await cmd.ExecuteNonQueryAsync(ct);
    }
}
