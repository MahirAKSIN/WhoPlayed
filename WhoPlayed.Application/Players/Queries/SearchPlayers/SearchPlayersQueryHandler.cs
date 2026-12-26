using WhoPlayed.Application.Abstractions;
using WhoPlayed.Application.Players.Dtos;
using WhoPlayed.Application.Players.Mappings;
using WhoPlayed.Domain.Exceptions;
using WhoPlayed.Domain.Repositories;

namespace WhoPlayed.Application.Players.Queries.SearchPlayers;

public sealed class SearchPlayersQueryHandler : IQueryHandler<SearchPlayersQuery, PlayerSearchResponseDto>
{
    private readonly IPlayerRepository _players;

    public SearchPlayersQueryHandler(IPlayerRepository players)
    {
        _players = players;
    }

    public async Task<PlayerSearchResponseDto> Handle(SearchPlayersQuery query, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query.Name))
        {
            throw new ValidationException("Oyuncu adı gerekli.");
        }

        if (query.Page < 1)
        {
            throw new ValidationException("Sayfa numarası 1 veya daha büyük olmalı.");
        }

        var result = await _players.SearchAsync(query.Name.Trim(), query.Page, cancellationToken);
        return result.ToDto();
    }
}
