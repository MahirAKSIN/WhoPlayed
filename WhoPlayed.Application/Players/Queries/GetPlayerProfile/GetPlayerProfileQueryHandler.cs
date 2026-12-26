using WhoPlayed.Application.Abstractions;
using WhoPlayed.Application.Players.Dtos;
using WhoPlayed.Application.Players.Mappings;
using WhoPlayed.Domain.Exceptions;
using WhoPlayed.Domain.Repositories;

namespace WhoPlayed.Application.Players.Queries.GetPlayerProfile;

public sealed class GetPlayerProfileQueryHandler : IQueryHandler<GetPlayerProfileQuery, PlayerProfileDto>
{
    private readonly IPlayerRepository _players;

    public GetPlayerProfileQueryHandler(IPlayerRepository players)
    {
        _players = players;
    }

    public async Task<PlayerProfileDto> Handle(GetPlayerProfileQuery query, CancellationToken cancellationToken)
    {
        EnsurePlayerId(query.PlayerId);

        var player = await _players.GetByIdAsync(query.PlayerId, cancellationToken);
        if (player is null)
        {
            throw new PlayerNotFoundException(query.PlayerId);
        }

        return player.ToDto();
    }

    internal static void EnsurePlayerId(string playerId)
    {
        if (string.IsNullOrWhiteSpace(playerId))
        {
            throw new ValidationException("Oyuncu kimliği gerekli.");
        }
    }
}
