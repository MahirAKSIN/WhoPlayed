using System.Net;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using WhoPlayed.Domain.Exceptions;

namespace WhoPlayed.Infrastructure.Transfermarkt;

internal sealed class TransfermarktClient : ITransfermarktClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;
    private readonly TransfermarktOptions _options;
    private readonly TransfermarktRequestGate _requestGate;
    private readonly ILogger<TransfermarktClient> _logger;

    public TransfermarktClient(
        HttpClient httpClient,
        IMemoryCache cache,
        IOptions<TransfermarktOptions> options,
        TransfermarktRequestGate requestGate,
        ILogger<TransfermarktClient> logger)
    {
        _httpClient = httpClient;
        _cache = cache;
        _options = options.Value;
        _requestGate = requestGate;
        _logger = logger;
    }

    public Task<TransfermarktPlayerSearchResponse> SearchPlayersAsync(
        string name,
        int page,
        CancellationToken cancellationToken)
    {
        var encodedName = Uri.EscapeDataString(name);
        return GetRequiredAsync<TransfermarktPlayerSearchResponse>(
            $"players/search/{encodedName}?page_number={page}",
            cancellationToken);
    }

    public Task<TransfermarktPlayerProfile?> GetPlayerProfileAsync(
        string playerId,
        CancellationToken cancellationToken)
        => GetOptionalAsync<TransfermarktPlayerProfile>($"players/{playerId}/profile", cancellationToken);

    public Task<TransfermarktPlayerTransfersResponse?> GetPlayerTransfersAsync(
        string playerId,
        CancellationToken cancellationToken)
        => GetOptionalAsync<TransfermarktPlayerTransfersResponse>($"players/{playerId}/transfers", cancellationToken);

    public Task<TransfermarktPlayerStatsResponse?> GetPlayerStatsAsync(
        string playerId,
        CancellationToken cancellationToken)
        => GetOptionalAsync<TransfermarktPlayerStatsResponse>($"players/{playerId}/stats", cancellationToken);

    public Task<TransfermarktNationalCareerResponse?> GetNationalCareerAsync(
        string playerId,
        CancellationToken cancellationToken)
        => GetOptionalAsync<TransfermarktNationalCareerResponse>($"players/{playerId}/national_career", cancellationToken);

    public Task<TransfermarktAchievementsResponse?> GetPlayerAchievementsAsync(
        string playerId,
        CancellationToken cancellationToken)
        => GetOptionalAsync<TransfermarktAchievementsResponse>($"players/{playerId}/achievements", cancellationToken);

    public Task<TransfermarktClubProfile?> GetClubProfileAsync(
        string clubId,
        CancellationToken cancellationToken)
        => GetOptionalAsync<TransfermarktClubProfile>($"clubs/{clubId}/profile", cancellationToken);

    private async Task<T> GetRequiredAsync<T>(string path, CancellationToken cancellationToken)
        where T : class
    {
        var result = await GetOptionalAsync<T>(path, cancellationToken);
        if (result is null)
        {
            throw new FootballDataException(404, "Kayıt bulunamadı.");
        }

        return result;
    }

    private async Task<T?> GetOptionalAsync<T>(string path, CancellationToken cancellationToken)
        where T : class
    {
        var cacheKey = $"tm:{path}";
        if (_cache.TryGetValue(cacheKey, out T? cached))
        {
            return cached;
        }

        var payload = await SendWithRetryAsync(path, cancellationToken);
        if (payload is null)
        {
            return null;
        }

        var deserialized = JsonSerializer.Deserialize<T>(payload, JsonOptions);
        if (deserialized is not null)
        {
            _cache.Set(cacheKey, deserialized, TimeSpan.FromMinutes(Math.Max(1, _options.CacheMinutes)));
        }

        return deserialized;
    }

    private async Task<string?> SendWithRetryAsync(string path, CancellationToken cancellationToken)
    {
        var attempts = Math.Max(1, _options.MaxRetryAttempts);

        for (var attempt = 1; attempt <= attempts; attempt++)
        {
            await _requestGate.WaitAsync(cancellationToken);

            using var response = await _httpClient.GetAsync(path, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            if (response.IsSuccessStatusCode)
            {
                return body;
            }

            var retryable = response.StatusCode is HttpStatusCode.TooManyRequests
                or HttpStatusCode.BadGateway
                or HttpStatusCode.ServiceUnavailable
                or HttpStatusCode.GatewayTimeout;

            if (!retryable || attempt == attempts)
            {
                _logger.LogWarning(
                    "Transfermarkt isteği başarısız oldu. Path: {Path}, Status: {StatusCode}",
                    path,
                    (int)response.StatusCode);

                throw new FootballDataException(
                    (int)response.StatusCode,
                    $"Transfermarkt API hatası: {(int)response.StatusCode}");
            }

            var delay = GetRetryDelay(response, attempt);
            _logger.LogInformation(
                "Transfermarkt isteği yeniden denenecek. Path: {Path}, Deneme: {Attempt}, Bekleme: {Delay}ms",
                path,
                attempt,
                delay.TotalMilliseconds);

            await Task.Delay(delay, cancellationToken);
        }

        throw new FootballDataException(502, "Transfermarkt API yanıt vermedi.");
    }

    private static TimeSpan GetRetryDelay(HttpResponseMessage response, int attempt)
    {
        if (response.Headers.RetryAfter?.Delta is { } retryAfter)
        {
            return retryAfter;
        }

        return TimeSpan.FromSeconds(Math.Pow(2, attempt));
    }
}
