using WhoPlayed.Application.Abstractions;
using WhoPlayed.Application.Players.Dtos;
using WhoPlayed.Application.Players.Mappings;
using WhoPlayed.Application.Players.Queries.GetPlayerProfile;
using WhoPlayed.Domain.Exceptions;
using WhoPlayed.Domain.Repositories;

namespace WhoPlayed.Application.Players.Queries.GetPlayerAchievements;

public sealed class GetPlayerAchievementsQueryHandler
    : IQueryHandler<GetPlayerAchievementsQuery, PlayerAchievementsDto>
{
    private readonly IPlayerRepository _players;

    public GetPlayerAchievementsQueryHandler(IPlayerRepository players)
    {
        _players = players;
    }

    public async Task<PlayerAchievementsDto> Handle(
        GetPlayerAchievementsQuery query,
        CancellationToken cancellationToken)
    {
        GetPlayerProfileQueryHandler.EnsurePlayerId(query.PlayerId);

        var achievements = await _players.GetAchievementsAsync(query.PlayerId, cancellationToken);
        if (achievements is null)
        {
            throw new PlayerNotFoundException(query.PlayerId);
        }

        return achievements.ToDto();
    }
}
