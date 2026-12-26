using WhoPlayed.Domain.Entities;

namespace WhoPlayed.Domain.Services;

public static class StatsAggregator
{
    public static PlayerStats Aggregate(string playerId, IReadOnlyList<PlayerStatLine> lines)
    {
        var competitions = lines
            .Select(line => new CompetitionStat
            {
                Season = line.SeasonId ?? string.Empty,
                ClubId = line.ClubId,
                ClubName = string.IsNullOrWhiteSpace(line.ClubName)
                    ? line.ClubId ?? "Bilinmeyen kulüp"
                    : line.ClubName,
                CompetitionId = line.CompetitionId,
                CompetitionName = line.CompetitionName ?? string.Empty,
                Appearances = line.Appearances,
                Goals = line.Goals,
                Assists = line.Assists,
                MinutesPlayed = line.MinutesPlayed,
                YellowCards = line.YellowCards,
                SecondYellowCards = line.SecondYellowCards,
                RedCards = line.RedCards,
                GoalsConceded = line.GoalsConceded,
                CleanSheets = line.CleanSheets
            })
            .OrderByDescending(item => item.Season)
            .ThenBy(item => item.CompetitionName)
            .ToList();

        return new PlayerStats
        {
            PlayerId = playerId,
            Totals = Sum(competitions),
            ByClub = competitions
                .GroupBy(item => item.ClubId ?? item.ClubName)
                .Select(group => new ClubStatTotals
                {
                    ClubId = group.First().ClubId,
                    ClubName = group.First().ClubName,
                    Totals = Sum(group)
                })
                .OrderByDescending(item => item.Totals.Appearances)
                .ToList(),
            BySeason = competitions
                .GroupBy(item => item.Season)
                .Select(group => new SeasonStatTotals
                {
                    Season = group.Key,
                    Totals = Sum(group)
                })
                .OrderByDescending(item => item.Season)
                .ToList(),
            Competitions = competitions
        };
    }

    private static StatTotals Sum(IEnumerable<CompetitionStat> items)
    {
        var appearances = 0;
        var goals = 0;
        var assists = 0;
        var minutesPlayed = 0;
        var yellowCards = 0;
        var secondYellowCards = 0;
        var redCards = 0;
        var goalsConceded = 0;
        var cleanSheets = 0;

        foreach (var item in items)
        {
            appearances += item.Appearances;
            goals += item.Goals;
            assists += item.Assists;
            minutesPlayed += item.MinutesPlayed;
            yellowCards += item.YellowCards;
            secondYellowCards += item.SecondYellowCards;
            redCards += item.RedCards;
            goalsConceded += item.GoalsConceded ?? 0;
            cleanSheets += item.CleanSheets ?? 0;
        }

        return new StatTotals
        {
            Appearances = appearances,
            Goals = goals,
            Assists = assists,
            MinutesPlayed = minutesPlayed,
            YellowCards = yellowCards,
            SecondYellowCards = secondYellowCards,
            RedCards = redCards,
            GoalsConceded = goalsConceded,
            CleanSheets = cleanSheets
        };
    }
}
