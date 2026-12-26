using WhoPlayed.Application.Abstractions;
using WhoPlayed.Application.Players.Dtos;

namespace WhoPlayed.Application.Players.Queries.GetPlayerProfile;

public sealed record GetPlayerProfileQuery(string PlayerId) : IQuery<PlayerProfileDto>;
