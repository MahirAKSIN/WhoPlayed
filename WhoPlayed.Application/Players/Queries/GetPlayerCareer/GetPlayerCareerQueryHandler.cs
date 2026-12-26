using WhoPlayed.Application.Abstractions;
using WhoPlayed.Application.Players.Dtos;
using WhoPlayed.Application.Players.Mappings;
using WhoPlayed.Application.Players.Queries.GetPlayerProfile;
using WhoPlayed.Domain.Exceptions;
using WhoPlayed.Domain.Repositories;
using WhoPlayed.Domain.Services;

namespace WhoPlayed.Application.Players.Queries.GetPlayerCareer;

public sealed class GetPlayerCareerQueryHandler : IQueryHandler<GetPlayerCareerQuery, PlayerCareerDto>
{
    private readonly IPlayerRepository _players;

    public GetPlayerCareerQueryHandler(IPlayerRepository players)
    {
        _players = players;
    }

    public async Task<PlayerCareerDto> Handle(GetPlayerCareerQuery query, CancellationToken cancellationToken)
    {
        GetPlayerProfileQueryHandler.EnsurePlayerId(query.PlayerId);

        var snapshot = await _players.GetCareerSnapshotAsync(query.PlayerId, cancellationToken);
        if (snapshot is null)
        {
            throw new PlayerNotFoundException(query.PlayerId);
        }

        return CareerFactory.Create(snapshot).ToDto();
    }
}
