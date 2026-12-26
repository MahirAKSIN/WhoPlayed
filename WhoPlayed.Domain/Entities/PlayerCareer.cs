namespace WhoPlayed.Domain.Entities;

public sealed class PlayerCareer
{
    public required string PlayerId { get; init; }
    public required string PlayerName { get; init; }
    public ClubSpell? CurrentClub { get; init; }
    public IReadOnlyList<ClubSpell> Clubs { get; init; } = [];
    public IReadOnlyList<PlayerTransfer> Transfers { get; init; } = [];
    public IReadOnlyList<string> YouthClubs { get; init; } = [];
    public IReadOnlyList<NationalTeamCareer> NationalTeams { get; init; } = [];
}

public sealed class ClubSpell
{
    public string? ClubId { get; init; }
    public required string ClubName { get; init; }
    public string? Country { get; init; }
    public string? League { get; init; }
    public string? Joined { get; set; }
    public string? Left { get; set; }
    public bool IsCurrent { get; set; }
}

public sealed class PlayerTransfer
{
    public string? Date { get; init; }
    public string? Season { get; init; }
    public string? FromClubId { get; init; }
    public string? FromClubName { get; init; }
    public string? FromCountry { get; init; }
    public string? FromLeague { get; init; }
    public string? ToClubId { get; init; }
    public string? ToClubName { get; init; }
    public string? ToCountry { get; init; }
    public string? ToLeague { get; init; }
    public string? TransferType { get; init; }
    public long? Fee { get; init; }
    public long? MarketValue { get; init; }
    public int? Age { get; init; }
    public bool Upcoming { get; init; }
}

public sealed class NationalTeamCareer
{
    public string? TeamId { get; init; }
    public required string TeamName { get; init; }
    public int? Appearances { get; init; }
    public int? Goals { get; init; }
    public int? ShirtNumber { get; init; }
    public bool? IsCaptain { get; init; }
    public string? Debut { get; init; }
    public string? LastMatch { get; init; }
    public string? Status { get; init; }
}

public sealed class PlayerCareerSnapshot
{
    public required Player Player { get; init; }
    public IReadOnlyList<PlayerTransfer> Transfers { get; init; } = [];
    public IReadOnlyList<string> YouthClubs { get; init; } = [];
    public IReadOnlyList<NationalTeamCareer> NationalTeams { get; init; } = [];
}
