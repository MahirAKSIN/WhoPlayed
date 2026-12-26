using WhoPlayed.Application.Abstractions;
using WhoPlayed.Application.Game.Dtos;
using WhoPlayed.Domain.Exceptions;
using WhoPlayed.Domain.Repositories;
using WhoPlayed.Domain.Services;

namespace WhoPlayed.Application.Game.Commands.CheckLetter;

public sealed class CheckLetterCommandHandler : ICommandHandler<CheckLetterCommand, LetterCheckResultDto>
{
    private readonly IGameRoundRepository _rounds;

    public CheckLetterCommandHandler(IGameRoundRepository rounds)
    {
        _rounds = rounds;
    }

    public Task<LetterCheckResultDto> Handle(CheckLetterCommand command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.RoundId))
        {
            throw new ValidationException("Oyun turu kimliği gerekli.");
        }

        if (command.Index < 0)
        {
            throw new ValidationException("Harf sırası geçersiz.");
        }

        if (string.IsNullOrWhiteSpace(command.Letter))
        {
            throw new ValidationException("Harf gerekli.");
        }

        var round = _rounds.Get(command.RoundId);
        if (round is null || round.ExpiresAt <= DateTimeOffset.UtcNow)
        {
            throw new GameRoundNotFoundException();
        }

        var letterCount = PlayerNameMatcher.WordLengths(round.PlayerName).Sum();
        if (command.Index >= letterCount)
        {
            throw new ValidationException("Harf sırası geçersiz.");
        }

        var correct = PlayerNameMatcher.MatchesLetter(round.PlayerName, command.Index, command.Letter);
        var completed = correct && PlayerNameMatcher.IsLastLetter(round.PlayerName, command.Index);

        return Task.FromResult(new LetterCheckResultDto
        {
            Correct = correct,
            Completed = completed,
            PlayerName = completed ? round.PlayerName : null
        });
    }
}
