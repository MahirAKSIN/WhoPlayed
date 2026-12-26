using WhoPlayed.Domain.Entities;

namespace WhoPlayed.Domain.Services;

public static class GameClueFactory
{
    public static GameClue Create(PlayerCareer career, PlayerStats stats)
    {
        var clubs = career.Clubs
            .Where(club => !IsYouthClub(club.ClubName))
            .Select(club => new GameClubClue
            {
                ClubName = club.ClubName,
                Country = club.Country,
                League = club.League,
                Joined = club.Joined,
                Left = club.Left
            })
            .ToList();

        if (clubs.Count == 0)
        {
            clubs = career.Clubs.Select(club => new GameClubClue
            {
                ClubName = club.ClubName,
                Country = club.Country,
                League = club.League,
                Joined = club.Joined,
                Left = club.Left
            }).ToList();
        }

        var visibleClubs = clubs
            .Select(club => club.ClubName)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return new GameClue
        {
            Clubs = clubs,
            ClubStats = stats.ByClub
                .Where(item => visibleClubs.Contains(item.ClubName) && !IsYouthClub(item.ClubName))
                .Select(item => new GameClubStatClue
                {
                    ClubName = item.ClubName,
                    Appearances = item.Totals.Appearances,
                    Goals = item.Totals.Goals,
                    Assists = item.Totals.Assists,
                    MinutesPlayed = item.Totals.MinutesPlayed
                })
                .ToList(),
            SeasonStats = stats.BySeason
                .Where(item => item.Totals.Appearances > 0)
                .Select(item => new GameSeasonStatClue
                {
                    Season = item.Season,
                    Appearances = item.Totals.Appearances,
                    Goals = item.Totals.Goals,
                    Assists = item.Totals.Assists
                })
                .ToList()
        };
    }

    private static bool IsYouthClub(string clubName)
    {
        var name = clubName.ToLowerInvariant();
        return name.Contains("youth")
            || name.Contains(" u1")
            || name.Contains(" u2")
            || name.Contains("reserve")
            || name.Contains("juvenil");
    }
}
