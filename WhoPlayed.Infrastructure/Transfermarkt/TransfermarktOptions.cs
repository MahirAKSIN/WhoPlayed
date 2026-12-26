namespace WhoPlayed.Infrastructure.Transfermarkt;

public sealed class TransfermarktOptions
{
    public const string SectionName = "Transfermarkt";

    public string BaseUrl { get; set; } = "https://transfermarkt-api.fly.dev";

    public int CacheMinutes { get; set; } = 10;

    public int TimeoutSeconds { get; set; } = 30;

    public int MaxRetryAttempts { get; set; } = 3;
}
