using WhoPlayed.Application.Abstractions;
using WhoPlayed.Application.Game.Dtos;

namespace WhoPlayed.Application.Game.Queries.StartGameRound;

public sealed record StartGameRoundQuery : IQuery<GameRoundDto>;
