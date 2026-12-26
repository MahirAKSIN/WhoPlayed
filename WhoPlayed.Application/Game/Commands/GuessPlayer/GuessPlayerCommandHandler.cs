using WhoPlayed.Application.Abstractions;
using WhoPlayed.Application.Game.Dtos;
using WhoPlayed.Domain.Exceptions;
using WhoPlayed.Domain.Repositories;
using WhoPlayed.Domain.Services;

namespace WhoPlayed.Application.Game.Commands.GuessPlayer;

public sealed class GuessPlayerCommandHandler : ICommandHandler<GuessPlayerCommand, GuessResultDto>
{
    private readonly IGameRoundRepository _rounds;

    public GuessPlayerCommandHandler(IGameRoundRepository rounds)
    {
        _rounds = rounds;
    }

    public Task<GuessResultDto> Handle(GuessPlayerCommand command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.RoundId))
        {
            throw new ValidationException("Oyun turu kimliği gerekli.");
        }

        if (string.IsNullOrWhiteSpace(command.Name))
        {
            throw new ValidationException("Tahmin edilen oyuncu adı gerekli.");
        }

        var round = _rounds.Get(command.RoundId);
        if (round is null || round.ExpiresAt <= DateTimeOffset.UtcNow)
        {
            throw new GameRoundNotFoundException();
        }

        var correct = PlayerNameMatcher.Matches(round.PlayerName, command.Name);
        return Task.FromResult(new GuessResultDto
        {
            Correct = correct,
            PlayerName = correct ? round.PlayerName : null
        });
    }
}
