using WhoPlayed.Application.Abstractions;
using WhoPlayed.Application.Game.Dtos;
using WhoPlayed.Domain.Entities;
using WhoPlayed.Domain.Exceptions;
using WhoPlayed.Domain.Repositories;
using WhoPlayed.Domain.Services;

namespace WhoPlayed.Application.Game.Queries.StartGameRound;

public sealed class StartGameRoundQueryHandler : IQueryHandler<StartGameRoundQuery, GameRoundDto>
{
    private const int MaxAttempts = 6;
    private static readonly TimeSpan RoundLifetime = TimeSpan.FromMinutes(30);

    private readonly IPlayerCatalog _catalog;
    private readonly IPlayerRepository _players;
    private readonly IGameRoundRepository _rounds;

    public StartGameRoundQueryHandler(
        IPlayerCatalog catalog,
        IPlayerRepository players,
        IGameRoundRepository rounds)
    {
        _catalog = catalog;
        _players = players;
        _rounds = rounds;
    }

    public async Task<GameRoundDto> Handle(StartGameRoundQuery query, CancellationToken cancellationToken)
    {
        var tried = new HashSet<string>(StringComparer.Ordinal);

        for (var attempt = 0; attempt < MaxAttempts; attempt++)
        {
            var playerId = PickUntriedId(tried);
            var snapshot = await _players.GetCareerSnapshotAsync(playerId, cancellationToken);
            var lines = await _players.GetStatLinesAsync(playerId, cancellationToken);
            if (snapshot is null || lines is null || string.IsNullOrWhiteSpace(snapshot.Player.Name))
            {
                continue;
            }

            var career = CareerFactory.Create(snapshot);
            var stats = StatsAggregator.Aggregate(playerId, lines);
            var clue = GameClueFactory.Create(career, stats);
            if (clue.Clubs.Count == 0)
            {
                continue;
            }

            var round = new GameRound
            {
                Id = Guid.NewGuid().ToString("N"),
                PlayerId = snapshot.Player.Id,
                PlayerName = snapshot.Player.Name,
                ExpiresAt = DateTimeOffset.UtcNow.Add(RoundLifetime)
            };
            _rounds.Save(round);

            return ToDto(round, clue);
        }

        throw new FootballDataException(503, "Oyun turu için oyuncu verisi alınamadı.");
    }

    private string PickUntriedId(HashSet<string> tried)
    {
        for (var index = 0; index < 20; index++)
        {
            var playerId = _catalog.PickRandomId();
            if (tried.Add(playerId))
            {
                return playerId;
            }
        }

        return _catalog.PickRandomId();
    }

    private static GameRoundDto ToDto(GameRound round, GameClue clue)
        => new()
        {
            RoundId = round.Id,
            ExpiresAt = round.ExpiresAt,
            WordLengths = PlayerNameMatcher.WordLengths(round.PlayerName),
            Clubs = clue.Clubs.Select(club => new GameClubClueDto
            {
                ClubName = club.ClubName,
                Country = club.Country,
                League = club.League,
                Joined = club.Joined,
                Left = club.Left
            }).ToList(),
            ClubStats = clue.ClubStats.Select(stat => new GameClubStatClueDto
            {
                ClubName = stat.ClubName,
                Appearances = stat.Appearances,
                Goals = stat.Goals,
                Assists = stat.Assists,
                MinutesPlayed = stat.MinutesPlayed
            }).ToList(),
            SeasonStats = clue.SeasonStats.Select(stat => new GameSeasonStatClueDto
            {
                Season = stat.Season,
                Appearances = stat.Appearances,
                Goals = stat.Goals,
                Assists = stat.Assists
            }).ToList()
        };
}
