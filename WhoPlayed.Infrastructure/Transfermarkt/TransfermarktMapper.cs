using WhoPlayed.Domain.Entities;

namespace WhoPlayed.Infrastructure.Transfermarkt;

internal static class TransfermarktMapper
{
    public static PlayerSearchPage ToSearchPage(TransfermarktPlayerSearchResponse response, string fallbackQuery, int fallbackPage)
        => new()
        {
            Query = response.Query ?? fallbackQuery,
            Page = response.PageNumber == 0 ? fallbackPage : response.PageNumber,
            LastPage = response.LastPageNumber,
            Results = response.Results.Select(item => new PlayerSearchItem
            {
                Id = item.Id,
                Name = item.Name,
                Position = item.Position,
                ClubId = item.Club?.Id,
                ClubName = item.Club?.Name,
                Age = item.Age,
                Nationalities = item.Nationalities,
                MarketValue = item.MarketValue
            }).ToList()
        };

    public static Player ToPlayer(TransfermarktPlayerProfile profile)
        => new()
        {
            Id = profile.Id,
            Name = profile.Name,
            FullName = profile.FullName ?? profile.NameInHomeCountry,
            ImageUrl = profile.ImageUrl,
            DateOfBirth = profile.DateOfBirth,
            BirthCity = profile.PlaceOfBirth?.City,
            BirthCountry = profile.PlaceOfBirth?.Country,
            Age = profile.Age,
            HeightCm = profile.Height,
            Nationalities = profile.Citizenship,
            IsRetired = profile.IsRetired,
            RetiredSince = profile.RetiredSince,
            Position = profile.Position?.Main,
            PositionGroup = profile.Position?.Group,
            OtherPositions = profile.Position?.Other ?? [],
            PreferredFoot = profile.Foot,
            ShirtNumber = profile.ShirtNumber,
            ClubId = profile.Club?.Id,
            ClubName = profile.Club?.Name,
            ClubJoined = profile.Club?.Joined,
            IsCaptain = profile.Club?.IsCaptain,
            ContractExpires = profile.Club?.ContractExpires,
            MarketValue = profile.MarketValue,
            ProfileUrl = profile.Url
        };

    public static PlayerTransfer ToTransfer(TransfermarktTransfer transfer)
        => new()
        {
            Date = transfer.Date,
            Season = transfer.Season,
            FromClubId = transfer.ClubFrom?.Id,
            FromClubName = transfer.ClubFrom?.Name,
            FromCountry = transfer.ClubFrom?.CountryName,
            FromLeague = transfer.ClubFrom?.League?.Name,
            ToClubId = transfer.ClubTo?.Id,
            ToClubName = transfer.ClubTo?.Name,
            ToCountry = transfer.ClubTo?.CountryName,
            ToLeague = transfer.ClubTo?.League?.Name,
            TransferType = transfer.TransferType,
            Fee = transfer.Fee,
            MarketValue = transfer.MarketValue,
            Age = transfer.Age,
            Upcoming = transfer.Upcoming
        };

    public static NationalTeamCareer ToNationalTeam(TransfermarktNationalTeamCareer team)
        => new()
        {
            TeamId = team.Id,
            TeamName = team.Name ?? string.Empty,
            Appearances = team.Appearances,
            Goals = team.Goals,
            ShirtNumber = team.ShirtNumber,
            IsCaptain = team.IsCaptain,
            Debut = team.Debut,
            LastMatch = team.LastMatch,
            Status = team.Status
        };

    public static PlayerAchievements ToAchievements(TransfermarktAchievementsResponse response)
        => new()
        {
            PlayerId = response.Id,
            Achievements = response.Achievements.Select(item => new Achievement
            {
                Title = item.Title,
                Count = item.Count,
                Details = item.Details.Select(detail => new AchievementDetail
                {
                    Season = detail.Season?.Name ?? detail.Season?.Id,
                    ClubName = detail.Club?.Name,
                    CompetitionName = detail.Competition?.Name
                }).ToList()
            }).ToList()
        };
}
