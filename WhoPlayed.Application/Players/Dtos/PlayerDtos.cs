namespace WhoPlayed.Application.Players.Dtos;

public sealed class PlayerSearchResponseDto
{
    public string Query { get; set; } = string.Empty;
    public int Page { get; set; }
    public int LastPage { get; set; }
    public List<PlayerSearchItemDto> Results { get; set; } = [];
}

public sealed class PlayerSearchItemDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Position { get; set; }
    public string? ClubId { get; set; }
    public string? ClubName { get; set; }
    public int? Age { get; set; }
    public List<string> Nationalities { get; set; } = [];
    public long? MarketValue { get; set; }
}

public sealed class PlayerProfileDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? ImageUrl { get; set; }
    public string? DateOfBirth { get; set; }
    public string? BirthCity { get; set; }
    public string? BirthCountry { get; set; }
    public int? Age { get; set; }
    public int? HeightCm { get; set; }
    public List<string> Nationalities { get; set; } = [];
    public bool IsRetired { get; set; }
    public string? Position { get; set; }
    public string? PositionGroup { get; set; }
    public List<string> OtherPositions { get; set; } = [];
    public string? PreferredFoot { get; set; }
    public string? ShirtNumber { get; set; }
    public string? ClubId { get; set; }
    public string? ClubName { get; set; }
    public string? ClubJoined { get; set; }
    public bool? IsCaptain { get; set; }
    public string? ContractExpires { get; set; }
    public long? MarketValue { get; set; }
    public string? ProfileUrl { get; set; }
}

public sealed class PlayerCareerDto
{
    public string PlayerId { get; set; } = string.Empty;
    public string PlayerName { get; set; } = string.Empty;
    public ClubSpellDto? CurrentClub { get; set; }
    public List<ClubSpellDto> Clubs { get; set; } = [];
    public List<TransferDto> Transfers { get; set; } = [];
    public List<string> YouthClubs { get; set; } = [];
    public List<NationalTeamCareerDto> NationalTeams { get; set; } = [];
}

public sealed class ClubSpellDto
{
    public string? ClubId { get; set; }
    public string ClubName { get; set; } = string.Empty;
    public string? Country { get; set; }
    public string? League { get; set; }
    public string? Joined { get; set; }
    public string? Left { get; set; }
    public bool IsCurrent { get; set; }
}

public sealed class TransferDto
{
    public string? Date { get; set; }
    public string? Season { get; set; }
    public string? FromClubId { get; set; }
    public string? FromClubName { get; set; }
    public string? ToClubId { get; set; }
    public string? ToClubName { get; set; }
    public string? TransferType { get; set; }
    public long? Fee { get; set; }
    public long? MarketValue { get; set; }
    public int? Age { get; set; }
    public bool Upcoming { get; set; }
}

public sealed class NationalTeamCareerDto
{
    public string? TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public int? Appearances { get; set; }
    public int? Goals { get; set; }
    public int? ShirtNumber { get; set; }
    public bool? IsCaptain { get; set; }
    public string? Debut { get; set; }
    public string? LastMatch { get; set; }
    public string? Status { get; set; }
}

public sealed class PlayerStatsDto
{
    public string PlayerId { get; set; } = string.Empty;
    public StatTotalsDto Totals { get; set; } = new();
    public List<ClubStatTotalsDto> ByClub { get; set; } = [];
    public List<SeasonStatTotalsDto> BySeason { get; set; } = [];
    public List<CompetitionStatDto> Competitions { get; set; } = [];
}

public sealed class StatTotalsDto
{
    public int Appearances { get; set; }
    public int Goals { get; set; }
    public int Assists { get; set; }
    public int MinutesPlayed { get; set; }
    public int YellowCards { get; set; }
    public int SecondYellowCards { get; set; }
    public int RedCards { get; set; }
    public int GoalsConceded { get; set; }
    public int CleanSheets { get; set; }
}

public sealed class ClubStatTotalsDto
{
    public string? ClubId { get; set; }
    public string ClubName { get; set; } = string.Empty;
    public StatTotalsDto Totals { get; set; } = new();
}

public sealed class SeasonStatTotalsDto
{
    public string Season { get; set; } = string.Empty;
    public StatTotalsDto Totals { get; set; } = new();
}

public sealed class CompetitionStatDto
{
    public string Season { get; set; } = string.Empty;
    public string? ClubId { get; set; }
    public string ClubName { get; set; } = string.Empty;
    public string? CompetitionId { get; set; }
    public string CompetitionName { get; set; } = string.Empty;
    public int Appearances { get; set; }
    public int Goals { get; set; }
    public int Assists { get; set; }
    public int MinutesPlayed { get; set; }
    public int YellowCards { get; set; }
    public int SecondYellowCards { get; set; }
    public int RedCards { get; set; }
    public int? GoalsConceded { get; set; }
    public int? CleanSheets { get; set; }
}

public sealed class PlayerAchievementsDto
{
    public string PlayerId { get; set; } = string.Empty;
    public List<AchievementDto> Achievements { get; set; } = [];
}

public sealed class AchievementDto
{
    public string Title { get; set; } = string.Empty;
    public int Count { get; set; }
    public List<AchievementDetailDto> Details { get; set; } = [];
}

public sealed class AchievementDetailDto
{
    public string? Season { get; set; }
    public string? ClubName { get; set; }
    public string? CompetitionName { get; set; }
}
