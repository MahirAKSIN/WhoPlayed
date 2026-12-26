namespace WhoPlayed.Domain.Entities;

public sealed class GameRound
{
    public required string Id { get; init; }
    public required string PlayerId { get; init; }
    public required string PlayerName { get; init; }
    public required DateTimeOffset ExpiresAt { get; init; }
}

public sealed class GameClue
{
    public IReadOnlyList<GameClubClue> Clubs { get; init; } = [];
    public IReadOnlyList<GameClubStatClue> ClubStats { get; init; } = [];
    public IReadOnlyList<GameSeasonStatClue> SeasonStats { get; init; } = [];
}

public sealed class GameClubClue
{
    public required string ClubName { get; init; }
    public string? Country { get; init; }
    public string? League { get; init; }
    public string? Joined { get; init; }
    public string? Left { get; init; }
}

public sealed class GameClubStatClue
{
    public required string ClubName { get; init; }
    public int Appearances { get; init; }
    public int Goals { get; init; }
    public int Assists { get; init; }
    public int MinutesPlayed { get; init; }
}

public sealed class GameSeasonStatClue
{
    public required string Season { get; init; }
    public int Appearances { get; init; }
    public int Goals { get; init; }
    public int Assists { get; init; }
}
