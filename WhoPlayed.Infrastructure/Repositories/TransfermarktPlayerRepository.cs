using WhoPlayed.Domain.Entities;
using WhoPlayed.Domain.Repositories;
using WhoPlayed.Infrastructure.Transfermarkt;

namespace WhoPlayed.Infrastructure.Repositories;

internal sealed class TransfermarktPlayerRepository : IPlayerRepository
{
    private readonly ITransfermarktClient _client;

    public TransfermarktPlayerRepository(ITransfermarktClient client)
    {
        _client = client;
    }

    public async Task<PlayerSearchPage> SearchAsync(string name, int page, CancellationToken cancellationToken)
    {
        var response = await _client.SearchPlayersAsync(name, page, cancellationToken);
        return TransfermarktMapper.ToSearchPage(response, name, page);
    }

    public async Task<Player?> GetByIdAsync(string playerId, CancellationToken cancellationToken)
    {
        var profile = await _client.GetPlayerProfileAsync(playerId, cancellationToken);
        return profile is null ? null : TransfermarktMapper.ToPlayer(profile);
    }

    public async Task<PlayerCareerSnapshot?> GetCareerSnapshotAsync(string playerId, CancellationToken cancellationToken)
    {
        var profile = await _client.GetPlayerProfileAsync(playerId, cancellationToken);
        if (profile is null)
        {
            return null;
        }

        var transfers = await _client.GetPlayerTransfersAsync(playerId, cancellationToken);
        var nationalCareer = await _client.GetNationalCareerAsync(playerId, cancellationToken);

        return new PlayerCareerSnapshot
        {
            Player = TransfermarktMapper.ToPlayer(profile),
            Transfers = (transfers?.Transfers ?? []).Select(TransfermarktMapper.ToTransfer).ToList(),
            YouthClubs = transfers?.YouthClubs ?? [],
            NationalTeams = (nationalCareer?.NationalTeams ?? []).Select(TransfermarktMapper.ToNationalTeam).ToList()
        };
    }

    public async Task<IReadOnlyList<PlayerStatLine>?> GetStatLinesAsync(string playerId, CancellationToken cancellationToken)
    {
        var statsResponse = await _client.GetPlayerStatsAsync(playerId, cancellationToken);
        if (statsResponse is null)
        {
            return null;
        }

        var clubNames = await ResolveClubNamesAsync(playerId, statsResponse.Stats, cancellationToken);

        return statsResponse.Stats.Select(stat => new PlayerStatLine
        {
            CompetitionId = stat.CompetitionId,
            CompetitionName = stat.CompetitionName,
            SeasonId = stat.SeasonId,
            ClubId = stat.ClubId,
            ClubName = ResolveClubName(stat.ClubId, clubNames),
            Appearances = stat.Appearances,
            Goals = stat.Goals,
            Assists = stat.Assists,
            YellowCards = stat.YellowCards,
            SecondYellowCards = stat.SecondYellowCards,
            RedCards = stat.RedCards,
            MinutesPlayed = stat.MinutesPlayed,
            GoalsConceded = stat.GoalsConceded,
            CleanSheets = stat.CleanSheets
        }).ToList();
    }

    public async Task<PlayerAchievements?> GetAchievementsAsync(string playerId, CancellationToken cancellationToken)
    {
        var response = await _client.GetPlayerAchievementsAsync(playerId, cancellationToken);
        return response is null ? null : TransfermarktMapper.ToAchievements(response);
    }

    private async Task<Dictionary<string, string>> ResolveClubNamesAsync(
        string playerId,
        IReadOnlyCollection<TransfermarktPlayerStat> stats,
        CancellationToken cancellationToken)
    {
        var names = new Dictionary<string, string>(StringComparer.Ordinal);

        var profile = await _client.GetPlayerProfileAsync(playerId, cancellationToken);
        AddClubName(names, profile?.Club?.Id, profile?.Club?.Name);

        var transfers = await _client.GetPlayerTransfersAsync(playerId, cancellationToken);
        foreach (var transfer in transfers?.Transfers ?? [])
        {
            AddClubName(names, transfer.ClubFrom?.Id, transfer.ClubFrom?.Name);
            AddClubName(names, transfer.ClubTo?.Id, transfer.ClubTo?.Name);
        }

        var missingIds = stats
            .Select(stat => stat.ClubId)
            .Where(id => !string.IsNullOrWhiteSpace(id) && !names.ContainsKey(id!))
            .Distinct(StringComparer.Ordinal)
            .ToList();

        foreach (var clubId in missingIds)
        {
            var club = await _client.GetClubProfileAsync(clubId!, cancellationToken);
            AddClubName(names, club?.Id ?? clubId, club?.Name);
        }

        return names;
    }

    private static void AddClubName(IDictionary<string, string> names, string? clubId, string? clubName)
    {
        if (string.IsNullOrWhiteSpace(clubId) || string.IsNullOrWhiteSpace(clubName))
        {
            return;
        }

        names[clubId] = clubName;
    }

    private static string ResolveClubName(string? clubId, IReadOnlyDictionary<string, string> names)
    {
        if (!string.IsNullOrWhiteSpace(clubId) && names.TryGetValue(clubId, out var name))
        {
            return name;
        }

        return clubId ?? "Bilinmeyen kulüp";
    }
}
