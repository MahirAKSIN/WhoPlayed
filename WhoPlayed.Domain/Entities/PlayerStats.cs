namespace WhoPlayed.Domain.Entities;

public sealed class PlayerStats
{
    public required string PlayerId { get; init; }
    public required StatTotals Totals { get; init; }
    public IReadOnlyList<ClubStatTotals> ByClub { get; init; } = [];
    public IReadOnlyList<SeasonStatTotals> BySeason { get; init; } = [];
    public IReadOnlyList<CompetitionStat> Competitions { get; init; } = [];
}

public sealed class StatTotals
{
    public int Appearances { get; init; }
    public int Goals { get; init; }
    public int Assists { get; init; }
    public int MinutesPlayed { get; init; }
    public int YellowCards { get; init; }
    public int SecondYellowCards { get; init; }
    public int RedCards { get; init; }
    public int GoalsConceded { get; init; }
    public int CleanSheets { get; init; }
}

public sealed class ClubStatTotals
{
    public string? ClubId { get; init; }
    public required string ClubName { get; init; }
    public required StatTotals Totals { get; init; }
}

public sealed class SeasonStatTotals
{
    public required string Season { get; init; }
    public required StatTotals Totals { get; init; }
}

public sealed class CompetitionStat
{
    public required string Season { get; init; }
    public string? ClubId { get; init; }
    public required string ClubName { get; init; }
    public string? CompetitionId { get; init; }
    public required string CompetitionName { get; init; }
    public int Appearances { get; init; }
    public int Goals { get; init; }
    public int Assists { get; init; }
    public int MinutesPlayed { get; init; }
    public int YellowCards { get; init; }
    public int SecondYellowCards { get; init; }
    public int RedCards { get; init; }
    public int? GoalsConceded { get; init; }
    public int? CleanSheets { get; init; }
}

public sealed class PlayerStatLine
{
    public string? CompetitionId { get; init; }
    public string? CompetitionName { get; init; }
    public string? SeasonId { get; init; }
    public string? ClubId { get; init; }
    public string? ClubName { get; init; }
    public int Appearances { get; init; }
    public int Goals { get; init; }
    public int Assists { get; init; }
    public int YellowCards { get; init; }
    public int SecondYellowCards { get; init; }
    public int RedCards { get; init; }
    public int MinutesPlayed { get; init; }
    public int? GoalsConceded { get; init; }
    public int? CleanSheets { get; init; }
}
