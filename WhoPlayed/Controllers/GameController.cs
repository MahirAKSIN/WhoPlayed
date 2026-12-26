using Microsoft.AspNetCore.Mvc;
using WhoPlayed.Application.Abstractions;
using WhoPlayed.Application.Game.Commands.CheckLetter;
using WhoPlayed.Application.Game.Commands.GuessPlayer;
using WhoPlayed.Application.Game.Dtos;
using WhoPlayed.Application.Game.Queries.StartGameRound;

namespace WhoPlayed.Controllers;

[ApiController]
[Route("api/game")]
public sealed class GameController : ControllerBase
{
    private readonly IMediator _mediator;

    public GameController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Rastgele bir futbolcu seçer. Yanıtta yalnızca oynadığı takımlar, istatistikler ve tarihler bulunur.
    /// </summary>
    [HttpGet("round")]
    [ProducesResponseType(typeof(GameRoundDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> StartRound(CancellationToken cancellationToken)
    {
        var round = await _mediator.Send(new StartGameRoundQuery(), cancellationToken);
        return Ok(round);
    }

    /// <summary>Tur kimliğiyle oyuncu tahmini gönderir. Doğruysa isim açılır.</summary>
    [HttpPost("round/{roundId}/guess")]
    [ProducesResponseType(typeof(GuessResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Guess(
        string roundId,
        [FromBody] GuessPlayerRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GuessPlayerCommand(roundId, request.Name), cancellationToken);
        return Ok(result);
    }

    /// <summary>Sıradaki harfi kontrol eder. Doğruysa yeşil, yanlışsa kırmızı kabul edilir.</summary>
    [HttpPost("round/{roundId}/letter")]
    [ProducesResponseType(typeof(LetterCheckResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CheckLetter(
        string roundId,
        [FromBody] CheckLetterRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new CheckLetterCommand(roundId, request.Index, request.Letter),
            cancellationToken);
        return Ok(result);
    }
}

public sealed class GuessPlayerRequest
{
    public string Name { get; set; } = string.Empty;
}

public sealed class CheckLetterRequest
{
    public int Index { get; set; }
    public string Letter { get; set; } = string.Empty;
}
