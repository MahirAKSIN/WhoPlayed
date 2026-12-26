using WhoPlayed.Application.Abstractions;
using WhoPlayed.Application.Game.Dtos;

namespace WhoPlayed.Application.Game.Commands.CheckLetter;

public sealed record CheckLetterCommand(string RoundId, int Index, string Letter) : ICommand<LetterCheckResultDto>;
