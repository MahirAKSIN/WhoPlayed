namespace WhoPlayed.Domain.Entities;

public sealed class Player
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public string? FullName { get; init; }
    public string? ImageUrl { get; init; }
    public string? DateOfBirth { get; init; }
    public string? BirthCity { get; init; }
    public string? BirthCountry { get; init; }
    public int? Age { get; init; }
    public int? HeightCm { get; init; }
    public IReadOnlyList<string> Nationalities { get; init; } = [];
    public bool IsRetired { get; init; }
    public string? RetiredSince { get; init; }
    public string? Position { get; init; }
    public string? PositionGroup { get; init; }
    public IReadOnlyList<string> OtherPositions { get; init; } = [];
    public string? PreferredFoot { get; init; }
    public string? ShirtNumber { get; init; }
    public string? ClubId { get; init; }
    public string? ClubName { get; init; }
    public string? ClubJoined { get; init; }
    public bool? IsCaptain { get; init; }
    public string? ContractExpires { get; init; }
    public long? MarketValue { get; init; }
    public string? ProfileUrl { get; init; }
}
