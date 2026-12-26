using WhoPlayed.Application.Players.Dtos;
using WhoPlayed.Domain.Entities;

namespace WhoPlayed.Application.Players.Mappings;

internal static class PlayerMappings
{
    public static PlayerSearchResponseDto ToDto(this PlayerSearchPage page)
        => new()
        {
            Query = page.Query,
            Page = page.Page,
            LastPage = page.LastPage,
            Results = page.Results.Select(item => new PlayerSearchItemDto
            {
                Id = item.Id,
                Name = item.Name,
                Position = item.Position,
                ClubId = item.ClubId,
                ClubName = item.ClubName,
                Age = item.Age,
                Nationalities = item.Nationalities.ToList(),
                MarketValue = item.MarketValue
            }).ToList()
        };

    public static PlayerProfileDto ToDto(this Player player)
        => new()
        {
            Id = player.Id,
            Name = player.Name,
            FullName = player.FullName,
            ImageUrl = player.ImageUrl,
            DateOfBirth = player.DateOfBirth,
            BirthCity = player.BirthCity,
            BirthCountry = player.BirthCountry,
            Age = player.Age,
            HeightCm = player.HeightCm,
            Nationalities = player.Nationalities.ToList(),
            IsRetired = player.IsRetired,
            Position = player.Position,
            PositionGroup = player.PositionGroup,
            OtherPositions = player.OtherPositions.ToList(),
            PreferredFoot = player.PreferredFoot,
            ShirtNumber = player.ShirtNumber,
            ClubId = player.ClubId,
            ClubName = player.ClubName,
            ClubJoined = player.ClubJoined,
            IsCaptain = player.IsCaptain,
            ContractExpires = player.ContractExpires,
            MarketValue = player.MarketValue,
            ProfileUrl = player.ProfileUrl
        };

    public static PlayerCareerDto ToDto(this PlayerCareer career)
        => new()
        {
            PlayerId = career.PlayerId,
            PlayerName = career.PlayerName,
            CurrentClub = career.CurrentClub?.ToDto(),
            Clubs = career.Clubs.Select(item => item.ToDto()).ToList(),
            Transfers = career.Transfers.Select(item => new TransferDto
            {
                Date = item.Date,
                Season = item.Season,
                FromClubId = item.FromClubId,
                FromClubName = item.FromClubName,
                ToClubId = item.ToClubId,
                ToClubName = item.ToClubName,
                TransferType = item.TransferType,
                Fee = item.Fee,
                MarketValue = item.MarketValue,
                Age = item.Age,
                Upcoming = item.Upcoming
            }).ToList(),
            YouthClubs = career.YouthClubs.ToList(),
            NationalTeams = career.NationalTeams.Select(item => new NationalTeamCareerDto
            {
                TeamId = item.TeamId,
                TeamName = item.TeamName,
                Appearances = item.Appearances,
                Goals = item.Goals,
                ShirtNumber = item.ShirtNumber,
                IsCaptain = item.IsCaptain,
                Debut = item.Debut,
                LastMatch = item.LastMatch,
                Status = item.Status
            }).ToList()
        };

    public static PlayerStatsDto ToDto(this PlayerStats stats)
        => new()
        {
            PlayerId = stats.PlayerId,
            Totals = stats.Totals.ToDto(),
            ByClub = stats.ByClub.Select(item => new ClubStatTotalsDto
            {
                ClubId = item.ClubId,
                ClubName = item.ClubName,
                Totals = item.Totals.ToDto()
            }).ToList(),
            BySeason = stats.BySeason.Select(item => new SeasonStatTotalsDto
            {
                Season = item.Season,
                Totals = item.Totals.ToDto()
            }).ToList(),
            Competitions = stats.Competitions.Select(item => new CompetitionStatDto
            {
                Season = item.Season,
                ClubId = item.ClubId,
                ClubName = item.ClubName,
                CompetitionId = item.CompetitionId,
                CompetitionName = item.CompetitionName,
                Appearances = item.Appearances,
                Goals = item.Goals,
                Assists = item.Assists,
                MinutesPlayed = item.MinutesPlayed,
                YellowCards = item.YellowCards,
                SecondYellowCards = item.SecondYellowCards,
                RedCards = item.RedCards,
                GoalsConceded = item.GoalsConceded,
                CleanSheets = item.CleanSheets
            }).ToList()
        };

    public static PlayerAchievementsDto ToDto(this PlayerAchievements achievements)
        => new()
        {
            PlayerId = achievements.PlayerId,
            Achievements = achievements.Achievements.Select(item => new AchievementDto
            {
                Title = item.Title,
                Count = item.Count,
                Details = item.Details.Select(detail => new AchievementDetailDto
                {
                    Season = detail.Season,
                    ClubName = detail.ClubName,
                    CompetitionName = detail.CompetitionName
                }).ToList()
            }).ToList()
        };

    private static ClubSpellDto ToDto(this ClubSpell spell)
        => new()
        {
            ClubId = spell.ClubId,
            ClubName = spell.ClubName,
            Country = spell.Country,
            League = spell.League,
            Joined = spell.Joined,
            Left = spell.Left,
            IsCurrent = spell.IsCurrent
        };

    private static StatTotalsDto ToDto(this StatTotals totals)
        => new()
        {
            Appearances = totals.Appearances,
            Goals = totals.Goals,
            Assists = totals.Assists,
            MinutesPlayed = totals.MinutesPlayed,
            YellowCards = totals.YellowCards,
            SecondYellowCards = totals.SecondYellowCards,
            RedCards = totals.RedCards,
            GoalsConceded = totals.GoalsConceded,
            CleanSheets = totals.CleanSheets
        };
}
