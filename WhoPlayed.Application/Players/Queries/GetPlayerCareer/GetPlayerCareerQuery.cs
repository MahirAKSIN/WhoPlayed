using WhoPlayed.Application.Abstractions;
using WhoPlayed.Application.Players.Dtos;

namespace WhoPlayed.Application.Players.Queries.GetPlayerCareer;

public sealed record GetPlayerCareerQuery(string PlayerId) : IQuery<PlayerCareerDto>;
