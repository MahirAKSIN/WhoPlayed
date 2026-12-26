namespace WhoPlayed.Application.Game.Dtos;

public sealed class GameRoundDto
{
    public string RoundId { get; set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; set; }
    public int[] WordLengths { get; set; } = [];
    public List<GameClubClueDto> Clubs { get; set; } = [];
    public List<GameClubStatClueDto> ClubStats { get; set; } = [];
    public List<GameSeasonStatClueDto> SeasonStats { get; set; } = [];
}

public sealed class GameClubClueDto
{
    public string ClubName { get; set; } = string.Empty;
    public string? Country { get; set; }
    public string? League { get; set; }
    public string? Joined { get; set; }
    public string? Left { get; set; }
}

public sealed class GameClubStatClueDto
{
    public string ClubName { get; set; } = string.Empty;
    public int Appearances { get; set; }
    public int Goals { get; set; }
    public int Assists { get; set; }
    public int MinutesPlayed { get; set; }
}

public sealed class GameSeasonStatClueDto
{
    public string Season { get; set; } = string.Empty;
    public int Appearances { get; set; }
    public int Goals { get; set; }
    public int Assists { get; set; }
}

public sealed class GuessResultDto
{
    public bool Correct { get; set; }
    public string? PlayerName { get; set; }
}

public sealed class LetterCheckResultDto
{
    public bool Correct { get; set; }
    public bool Completed { get; set; }
    public string? PlayerName { get; set; }
}
