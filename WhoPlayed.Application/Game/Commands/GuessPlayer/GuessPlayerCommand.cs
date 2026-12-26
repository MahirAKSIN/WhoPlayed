using WhoPlayed.Application.Abstractions;
using WhoPlayed.Application.Game.Dtos;

namespace WhoPlayed.Application.Game.Commands.GuessPlayer;

public sealed record GuessPlayerCommand(string RoundId, string Name) : ICommand<GuessResultDto>;
