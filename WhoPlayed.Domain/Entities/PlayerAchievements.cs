namespace WhoPlayed.Domain.Entities;

public sealed class PlayerAchievements
{
    public required string PlayerId { get; init; }
    public IReadOnlyList<Achievement> Achievements { get; init; } = [];
}

public sealed class Achievement
{
    public required string Title { get; init; }
    public int Count { get; init; }
    public IReadOnlyList<AchievementDetail> Details { get; init; } = [];
}

public sealed class AchievementDetail
{
    public string? Season { get; init; }
    public string? ClubName { get; init; }
    public string? CompetitionName { get; init; }
}
