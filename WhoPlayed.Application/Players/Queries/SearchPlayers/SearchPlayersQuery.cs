using WhoPlayed.Application.Abstractions;
using WhoPlayed.Application.Players.Dtos;

namespace WhoPlayed.Application.Players.Queries.SearchPlayers;

public sealed record SearchPlayersQuery(string Name, int Page) : IQuery<PlayerSearchResponseDto>;
