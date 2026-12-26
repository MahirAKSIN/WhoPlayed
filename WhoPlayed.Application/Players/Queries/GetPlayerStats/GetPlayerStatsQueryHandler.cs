using WhoPlayed.Application.Abstractions;
using WhoPlayed.Application.Players.Dtos;
using WhoPlayed.Application.Players.Mappings;
using WhoPlayed.Application.Players.Queries.GetPlayerProfile;
using WhoPlayed.Domain.Exceptions;
using WhoPlayed.Domain.Repositories;
using WhoPlayed.Domain.Services;

namespace WhoPlayed.Application.Players.Queries.GetPlayerStats;

public sealed class GetPlayerStatsQueryHandler : IQueryHandler<GetPlayerStatsQuery, PlayerStatsDto>
{
    private readonly IPlayerRepository _players;

    public GetPlayerStatsQueryHandler(IPlayerRepository players)
    {
        _players = players;
    }

    public async Task<PlayerStatsDto> Handle(GetPlayerStatsQuery query, CancellationToken cancellationToken)
    {
        GetPlayerProfileQueryHandler.EnsurePlayerId(query.PlayerId);

        var lines = await _players.GetStatLinesAsync(query.PlayerId, cancellationToken);
        if (lines is null)
        {
            throw new PlayerNotFoundException(query.PlayerId);
        }

        return StatsAggregator.Aggregate(query.PlayerId, lines).ToDto();
    }
}
