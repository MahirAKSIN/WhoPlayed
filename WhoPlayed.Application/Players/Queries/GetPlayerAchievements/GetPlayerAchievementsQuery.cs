using WhoPlayed.Application.Abstractions;
using WhoPlayed.Application.Players.Dtos;

namespace WhoPlayed.Application.Players.Queries.GetPlayerAchievements;

public sealed record GetPlayerAchievementsQuery(string PlayerId) : IQuery<PlayerAchievementsDto>;
