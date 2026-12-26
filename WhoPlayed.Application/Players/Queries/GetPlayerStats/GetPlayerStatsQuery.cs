using WhoPlayed.Application.Abstractions;
using WhoPlayed.Application.Players.Dtos;

namespace WhoPlayed.Application.Players.Queries.GetPlayerStats;

public sealed record GetPlayerStatsQuery(string PlayerId) : IQuery<PlayerStatsDto>;
