namespace WhoPlayed.Infrastructure.Transfermarkt;

internal sealed class TransfermarktPlayerSearchResponse
{
    public string? Query { get; set; }
    public int PageNumber { get; set; }
    public int LastPageNumber { get; set; }
    public List<TransfermarktPlayerSearchItem> Results { get; set; } = [];
}

internal sealed class TransfermarktPlayerSearchItem
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Position { get; set; }
    public TransfermarktClubRef? Club { get; set; }
    public int? Age { get; set; }
    public List<string> Nationalities { get; set; } = [];
    public long? MarketValue { get; set; }
}

internal sealed class TransfermarktClubRef
{
    public string? Id { get; set; }
    public string? Name { get; set; }
}

internal sealed class TransfermarktPlayerProfile
{
    public string Id { get; set; } = string.Empty;
    public string? Url { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? NameInHomeCountry { get; set; }
    public string? ImageUrl { get; set; }
    public string? DateOfBirth { get; set; }
    public TransfermarktBirthPlace? PlaceOfBirth { get; set; }
    public int? Age { get; set; }
    public int? Height { get; set; }
    public List<string> Citizenship { get; set; } = [];
    public bool IsRetired { get; set; }
    public string? RetiredSince { get; set; }
    public TransfermarktPosition? Position { get; set; }
    public string? Foot { get; set; }
    public string? ShirtNumber { get; set; }
    public TransfermarktCurrentClub? Club { get; set; }
    public long? MarketValue { get; set; }
}

internal sealed class TransfermarktBirthPlace
{
    public string? City { get; set; }
    public string? Country { get; set; }
}

internal sealed class TransfermarktPosition
{
    public string? Main { get; set; }
    public string? Group { get; set; }
    public List<string> Other { get; set; } = [];
}

internal sealed class TransfermarktCurrentClub
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public string? Joined { get; set; }
    public bool? IsCaptain { get; set; }
    public string? ContractExpires { get; set; }
}

internal sealed class TransfermarktPlayerTransfersResponse
{
    public string Id { get; set; } = string.Empty;
    public List<TransfermarktTransfer> Transfers { get; set; } = [];
    public List<string> YouthClubs { get; set; } = [];
}

internal sealed class TransfermarktTransfer
{
    public TransfermarktTransferClub? ClubFrom { get; set; }
    public TransfermarktTransferClub? ClubTo { get; set; }
    public string? Date { get; set; }
    public bool Upcoming { get; set; }
    public string? TransferType { get; set; }
    public string? Season { get; set; }
    public long? MarketValue { get; set; }
    public long? Fee { get; set; }
    public int? Age { get; set; }
}

internal sealed class TransfermarktTransferClub
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public string? CountryName { get; set; }
    public TransfermarktLeagueRef? League { get; set; }
}

internal sealed class TransfermarktLeagueRef
{
    public string? Name { get; set; }
}

internal sealed class TransfermarktPlayerStatsResponse
{
    public string Id { get; set; } = string.Empty;
    public List<TransfermarktPlayerStat> Stats { get; set; } = [];
}

internal sealed class TransfermarktPlayerStat
{
    public string? CompetitionId { get; set; }
    public string? CompetitionName { get; set; }
    public string? SeasonId { get; set; }
    public string? ClubId { get; set; }
    public int Appearances { get; set; }
    public int Goals { get; set; }
    public int Assists { get; set; }
    public int YellowCards { get; set; }
    public int SecondYellowCards { get; set; }
    public int RedCards { get; set; }
    public int MinutesPlayed { get; set; }
    public int? GoalsConceded { get; set; }
    public int? CleanSheets { get; set; }
}

internal sealed class TransfermarktNationalCareerResponse
{
    public string Id { get; set; } = string.Empty;
    public List<TransfermarktNationalTeamCareer> NationalTeams { get; set; } = [];
}

internal sealed class TransfermarktNationalTeamCareer
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public int? Appearances { get; set; }
    public int? Goals { get; set; }
    public int? ShirtNumber { get; set; }
    public bool? IsCaptain { get; set; }
    public string? Debut { get; set; }
    public string? LastMatch { get; set; }
    public string? Status { get; set; }
}

internal sealed class TransfermarktAchievementsResponse
{
    public string Id { get; set; } = string.Empty;
    public List<TransfermarktAchievement> Achievements { get; set; } = [];
}

internal sealed class TransfermarktAchievement
{
    public string Title { get; set; } = string.Empty;
    public int Count { get; set; }
    public List<TransfermarktAchievementDetail> Details { get; set; } = [];
}

internal sealed class TransfermarktAchievementDetail
{
    public TransfermarktSeasonRef? Season { get; set; }
    public TransfermarktClubRef? Club { get; set; }
    public TransfermarktCompetitionRef? Competition { get; set; }
}

internal sealed class TransfermarktSeasonRef
{
    public string? Id { get; set; }
    public string? Name { get; set; }
}

internal sealed class TransfermarktCompetitionRef
{
    public string? Name { get; set; }
}

internal sealed class TransfermarktClubProfile
{
    public string Id { get; set; } = string.Empty;
    public string? Name { get; set; }
}
