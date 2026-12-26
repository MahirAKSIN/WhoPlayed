namespace WhoPlayed.Domain.Entities;

public sealed class PlayerSearchItem
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public string? Position { get; init; }
    public string? ClubId { get; init; }
    public string? ClubName { get; init; }
    public int? Age { get; init; }
    public IReadOnlyList<string> Nationalities { get; init; } = [];
    public long? MarketValue { get; init; }
}

public sealed class PlayerSearchPage
{
    public required string Query { get; init; }
    public int Page { get; init; }
    public int LastPage { get; init; }
    public IReadOnlyList<PlayerSearchItem> Results { get; init; } = [];
}
