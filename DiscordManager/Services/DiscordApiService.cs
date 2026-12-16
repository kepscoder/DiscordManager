using System.Net;
using System.Text;
using System.Text.Json;
using DiscordManager.Models;

namespace DiscordManager.Services;

public sealed class DiscordApiException : Exception
{
    public HttpStatusCode StatusCode { get; }
    public string ResponseBody { get; }

    public DiscordApiException(HttpStatusCode statusCode, string message, string responseBody)
        : base(message)
    {
        StatusCode = statusCode;
        ResponseBody = responseBody;
    }
}

public sealed class DiscordApiService : IDisposable
{
    private const string BaseUrl = "https://discord.com/api/v9/";
    private const string UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36";

    private static readonly string SuperPropertiesBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(
        JsonSerializer.Serialize(new
        {
            os = "Windows",
            browser = "Chrome",
            device = "",
            system_locale = "en-US",
            browser_user_agent = UserAgent,
            browser_version = "131.0.0.0",
            os_version = "10",
            referrer = "",
            referring_domain = "",
            referrer_current = "",
            referring_domain_current = "",
            release_channel = "stable",
            client_build_number = 349821,
            client_event_source = (string?)null
        })));

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private string _token = string.Empty;

    public bool HasToken => !string.IsNullOrWhiteSpace(_token);

    public DiscordApiService()
    {
        var handler = new SocketsHttpHandler
        {
            AutomaticDecompression = DecompressionMethods.All,
            PooledConnectionLifetime = TimeSpan.FromMinutes(10)
        };

        _httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri(BaseUrl),
            Timeout = TimeSpan.FromSeconds(30)
        };
    }

    public void SetToken(string token)
    {
        _token = token.Trim().Trim('"');
    }

    public void ClearToken()
    {
        _token = string.Empty;
    }

    public async Task<DiscordUser> ValidateTokenAsync(string token, CancellationToken ct = default)
    {
        var previousToken = _token;
        SetToken(token);
        try
        {
            var user = await GetAsync<DiscordUser>("users/@me", null, ct);
            if (user is null || string.IsNullOrWhiteSpace(user.Id))
            {
                SetToken(previousToken);
                throw new DiscordApiException(HttpStatusCode.Unauthorized, "Invalid Discord token response.", string.Empty);
            }
            return user;
        }
        catch
        {
            SetToken(previousToken);
            throw;
        }
    }

    public async Task<List<DiscordChannel>> GetDmChannelsAsync(CancellationToken ct = default)
    {
        var channels = await GetAsync<List<DiscordChannel>>("users/@me/channels", null, ct);
        return channels ?? new List<DiscordChannel>();
    }

    public async Task<List<DiscordMessage>> GetMessagesAsync(
        string channelId,
        string? beforeId = null,
        int limit = 100,
        Action<double>? onRateLimit = null,
        CancellationToken ct = default)
    {
        var clampedLimit = Math.Clamp(limit, 1, 100);
        var url = string.IsNullOrWhiteSpace(beforeId)
            ? $"channels/{channelId}/messages?limit={clampedLimit}"
            : $"channels/{channelId}/messages?limit={clampedLimit}&before={beforeId}";

        var messages = await GetAsync<List<DiscordMessage>>(url, onRateLimit, ct);
        return messages ?? new List<DiscordMessage>();
    }

    public async Task DeleteMessageAsync(
        string channelId,
        string messageId,
        Action<double>? onRateLimit = null,
        CancellationToken ct = default)
    {
        await SendWithRateLimitAsync(
            HttpMethod.Delete,
            $"channels/{channelId}/messages/{messageId}",
            null,
            onRateLimit,
            ct);
    }

    public async Task LeaveOrCloseChannelAsync(
        string channelId,
        Action<double>? onRateLimit = null,
        CancellationToken ct = default)
    {
        await SendWithRateLimitAsync(
            HttpMethod.Delete,
            $"channels/{channelId}",
            null,
            onRateLimit,
            ct);
    }

    public async Task KickGroupMemberAsync(
        string channelId,
        string userId,
        Action<double>? onRateLimit = null,
        CancellationToken ct = default)
    {
        await SendWithRateLimitAsync(
            HttpMethod.Delete,
            $"channels/{channelId}/recipients/{userId}",
            null,
            onRateLimit,
            ct);
    }

    public async Task<DiscordChannel?> RenameGroupDmAsync(
        string channelId,
        string newName,
        Action<double>? onRateLimit = null,
        CancellationToken ct = default)
    {
        var payload = JsonSerializer.Serialize(new { name = newName.Trim() });
        var body = await SendWithRateLimitAsync(
            HttpMethod.Patch,
            $"channels/{channelId}",
            payload,
            onRateLimit,
            ct);

        return string.IsNullOrWhiteSpace(body)
            ? null
            : JsonSerializer.Deserialize<DiscordChannel>(body, JsonOptions);
    }

    public async Task<List<DiscordRelationship>> GetRelationshipsAsync(CancellationToken ct = default)
    {
        var rels = await GetAsync<List<DiscordRelationship>>("users/@me/relationships", null, ct);
        return rels ?? new List<DiscordRelationship>();
    }

    public async Task<DiscordChannel?> OpenOrCreateDmAsync(
        string recipientUserId,
        Action<double>? onRateLimit = null,
        CancellationToken ct = default)
    {
        var payload = JsonSerializer.Serialize(new { recipient_id = recipientUserId });
        var body = await SendWithRateLimitAsync(
            HttpMethod.Post,
            "users/@me/channels",
            payload,
            onRateLimit,
            ct);

        return string.IsNullOrWhiteSpace(body)
            ? null
            : JsonSerializer.Deserialize<DiscordChannel>(body, JsonOptions);
    }

    public async Task RemoveRelationshipAsync(
        string userId,
        Action<double>? onRateLimit = null,
        CancellationToken ct = default)
    {
        await SendWithRateLimitAsync(
            HttpMethod.Delete,
            $"users/@me/relationships/{userId}",
            null,
            onRateLimit,
            ct);
    }

    public async Task BlockUserAsync(
        string userId,
        Action<double>? onRateLimit = null,
        CancellationToken ct = default)
    {
        var payload = JsonSerializer.Serialize(new { type = 2 });
        await SendWithRateLimitAsync(
            HttpMethod.Put,
            $"users/@me/relationships/{userId}",
            payload,
            onRateLimit,
            ct);
    }

    public async Task AcceptFriendRequestAsync(
        string userId,
        Action<double>? onRateLimit = null,
        CancellationToken ct = default)
    {
        await SendWithRateLimitAsync(
            HttpMethod.Put,
            $"users/@me/relationships/{userId}",
            "{}",
            onRateLimit,
            ct);
    }

    public async Task<List<DiscordGuild>> GetGuildsAsync(CancellationToken ct = default)
    {
        var guilds = await GetAsync<List<DiscordGuild>>("users/@me/guilds", null, ct);
        return guilds ?? new List<DiscordGuild>();
    }

    public async Task LeaveGuildAsync(
        string guildId,
        Action<double>? onRateLimit = null,
        CancellationToken ct = default)
    {
        await SendWithRateLimitAsync(
            HttpMethod.Delete,
            $"users/@me/guilds/{guildId}",
            null,
            onRateLimit,
            ct);
    }

    public async Task<List<DiscordGuildChannel>> GetGuildChannelsAsync(
        string guildId,
        CancellationToken ct = default)
    {
        var channels = await GetAsync<List<DiscordGuildChannel>>($"guilds/{guildId}/channels", null, ct);
        return channels ?? new List<DiscordGuildChannel>();
    }

    public async Task<DiscordUserProfileResponse?> GetUserProfileAsync(
        string userId,
        CancellationToken ct = default)
    {
        return await GetAsync<DiscordUserProfileResponse>(
            $"users/{userId}/profile?with_mutual_guilds=true&with_mutual_friends=true&with_mutual_friends_count=true",
            null,
            ct);
    }

    public async Task<List<DiscordAuthSession>> GetAuthSessionsAsync(CancellationToken ct = default)
    {
        var resp = await GetAsync<DiscordSessionsResponse>("auth/sessions", null, ct);
        return resp?.UserSessions ?? new List<DiscordAuthSession>();
    }

    public async Task<SessionLogoutResult> LogoutSessionsAsync(
        IEnumerable<string> sessionIdHashes,
        string? password = null,
        string? mfaTokenHeader = null,
        CancellationToken ct = default)
    {
        var hashes = sessionIdHashes.Where(h => !string.IsNullOrWhiteSpace(h)).ToList();
        if (hashes.Count == 0)
            return new SessionLogoutResult { Succeeded = true };

        var payloadObj = string.IsNullOrWhiteSpace(password)
            ? (object)new { session_id_hashes = hashes }
            : new { session_id_hashes = hashes, password };

        var jsonBody = JsonSerializer.Serialize(payloadObj);

        using var request = new HttpRequestMessage(HttpMethod.Post, "auth/sessions/logout");
        request.Headers.TryAddWithoutValidation("Authorization", _token);
        request.Headers.TryAddWithoutValidation("User-Agent", UserAgent);
        request.Headers.TryAddWithoutValidation("X-Super-Properties", SuperPropertiesBase64);
        request.Headers.TryAddWithoutValidation("X-Discord-Locale", "en-US");
        request.Headers.TryAddWithoutValidation("Accept", "*/*");
        request.Headers.TryAddWithoutValidation("Origin", "https://discord.com");
        request.Headers.TryAddWithoutValidation("Referer", "https://discord.com/channels/@me");

        if (!string.IsNullOrWhiteSpace(mfaTokenHeader))
        {
            request.Headers.TryAddWithoutValidation("X-Discord-MFA-Authorization", mfaTokenHeader);
        }

        request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

        using var response = await _httpClient.SendAsync(request, ct);
        var body = await response.Content.ReadAsStringAsync(ct);

        if (response.IsSuccessStatusCode)
        {
            return new SessionLogoutResult { Succeeded = true };
        }

        // Check if Discord asks for MFA ticket or password verification
        try
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;

            if (root.TryGetProperty("mfa", out var mfaProp) && mfaProp.TryGetProperty("ticket", out var ticketProp))
            {
                return new SessionLogoutResult
                {
                    Succeeded = false,
                    RequiresMfa = true,
                    MfaTicket = ticketProp.GetString(),
                    ErrorMessage = ExtractDiscordErrorMessage(response.StatusCode, body)
                };
            }

            if (body.Contains("password", StringComparison.OrdinalIgnoreCase)
                || (root.TryGetProperty("code", out var codeProp) && codeProp.ValueKind == JsonValueKind.Number && codeProp.GetInt32() == 60003))
            {
                return new SessionLogoutResult
                {
                    Succeeded = false,
                    RequiresPassword = true,
                    ErrorMessage = ExtractDiscordErrorMessage(response.StatusCode, body)
                };
            }
        }
        catch
        {
            // Ignore parse issues and surface API error below.
        }

        return new SessionLogoutResult
        {
            Succeeded = false,
            ErrorMessage = ExtractDiscordErrorMessage(response.StatusCode, body)
        };
    }

    public async Task<string?> FinishMfaAsync(
        string ticket,
        string mfaType,
        string data,
        CancellationToken ct = default)
    {
        var payload = JsonSerializer.Serialize(new
        {
            ticket,
            mfa_type = mfaType,
            data
        });

        var body = await SendWithRateLimitAsync(HttpMethod.Post, "mfa/finish", payload, null, ct);
        if (string.IsNullOrWhiteSpace(body)) return null;

        using var doc = JsonDocument.Parse(body);
        if (doc.RootElement.TryGetProperty("token", out var tokenProp))
            return tokenProp.GetString();

        return null;
    }

    private async Task<T?> GetAsync<T>(string relativeUrl, Action<double>? onRateLimit, CancellationToken ct)
    {
        var json = await SendWithRateLimitAsync(HttpMethod.Get, relativeUrl, null, onRateLimit, ct);
        if (string.IsNullOrWhiteSpace(json))
            return default;

        return JsonSerializer.Deserialize<T>(json, JsonOptions);
    }

    private async Task<string> SendWithRateLimitAsync(
        HttpMethod method,
        string relativeUrl,
        string? jsonBody,
        Action<double>? onRateLimit,
        CancellationToken ct)
    {
        const int maxAttempts = 10;

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            ct.ThrowIfCancellationRequested();

            using var request = new HttpRequestMessage(method, relativeUrl);
            request.Headers.TryAddWithoutValidation("Authorization", _token);
            request.Headers.TryAddWithoutValidation("User-Agent", UserAgent);
            request.Headers.TryAddWithoutValidation("X-Super-Properties", SuperPropertiesBase64);
            request.Headers.TryAddWithoutValidation("X-Discord-Locale", "en-US");
            request.Headers.TryAddWithoutValidation("Accept", "*/*");
            request.Headers.TryAddWithoutValidation("Origin", "https://discord.com");
            request.Headers.TryAddWithoutValidation("Referer", "https://discord.com/channels/@me");

            if (jsonBody is not null)
            {
                request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            }

            using var response = await _httpClient.SendAsync(request, ct);
            var responseBody = await response.Content.ReadAsStringAsync(ct);

            if (response.StatusCode == HttpStatusCode.TooManyRequests)
            {
                var retryAfterSeconds = ParseRetryAfterSeconds(response, responseBody);
                onRateLimit?.Invoke(retryAfterSeconds);
                var delayMs = (int)Math.Ceiling((retryAfterSeconds + 0.25) * 1000);
                await Task.Delay(Math.Max(delayMs, 500), ct);
                continue;
            }

            if ((int)response.StatusCode >= 500 && attempt < maxAttempts)
            {
                await Task.Delay(1500 * attempt, ct);
                continue;
            }

            if (response.IsSuccessStatusCode)
            {
                return responseBody;
            }

            var errorMessage = ExtractDiscordErrorMessage(response.StatusCode, responseBody);
            throw new DiscordApiException(response.StatusCode, errorMessage, responseBody);
        }

        throw new DiscordApiException(
            HttpStatusCode.TooManyRequests,
            "Exceeded maximum rate-limit retry attempts.",
            string.Empty);
    }

    private static double ParseRetryAfterSeconds(HttpResponseMessage response, string responseBody)
    {
        try
        {
            using var doc = JsonDocument.Parse(responseBody);
            if (doc.RootElement.TryGetProperty("retry_after", out var prop))
            {
                if (prop.ValueKind == JsonValueKind.Number && prop.TryGetDouble(out var seconds))
                {
                    // Discord v9 returns retry_after in seconds (float). Guard against millisecond values just in case.
                    return seconds > 600 ? seconds / 1000.0 : Math.Max(seconds, 0.25);
                }
            }
        }
        catch
        {
            // Fall through to header parsing.
        }

        if (response.Headers.TryGetValues("Retry-After", out var values))
        {
            var raw = values.FirstOrDefault();
            if (double.TryParse(raw, System.Globalization.CultureInfo.InvariantCulture, out var headerSeconds))
            {
                return Math.Max(headerSeconds, 0.5);
            }
        }

        return 2.0;
    }

    private static string ExtractDiscordErrorMessage(HttpStatusCode statusCode, string responseBody)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(responseBody))
            {
                using var doc = JsonDocument.Parse(responseBody);
                if (doc.RootElement.TryGetProperty("message", out var msgProp))
                {
                    var msg = msgProp.GetString();
                    if (!string.IsNullOrWhiteSpace(msg))
                        return $"HTTP {(int)statusCode}: {msg}";
                }
            }
        }
        catch
        {
            // Ignore malformed JSON errors.
        }

        return $"HTTP {(int)statusCode} ({statusCode})";
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }
}
