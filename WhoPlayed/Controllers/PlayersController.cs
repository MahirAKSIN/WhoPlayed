using Microsoft.AspNetCore.Mvc;
using WhoPlayed.Application.Abstractions;
using WhoPlayed.Application.Players.Queries.GetPlayerAchievements;
using WhoPlayed.Application.Players.Queries.GetPlayerCareer;
using WhoPlayed.Application.Players.Queries.GetPlayerProfile;
using WhoPlayed.Application.Players.Queries.GetPlayerStats;
using WhoPlayed.Application.Players.Queries.SearchPlayers;

namespace WhoPlayed.Controllers;

[ApiController]
[Route("api/players")]
public sealed class PlayersController : ControllerBase
{
    private readonly IMediator _mediator;

    public PlayersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>Oyuncu adına göre arama yapar.</summary>
    [HttpGet("search")]
    [ProducesResponseType(typeof(WhoPlayed.Application.Players.Dtos.PlayerSearchResponseDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(
        [FromQuery] string name,
        [FromQuery] int page = 1,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new SearchPlayersQuery(name, page), cancellationToken);
        return Ok(result);
    }

    /// <summary>Oyuncu profilini getirir.</summary>
    [HttpGet("{playerId}")]
    [ProducesResponseType(typeof(WhoPlayed.Application.Players.Dtos.PlayerProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProfile(string playerId, CancellationToken cancellationToken)
    {
        var profile = await _mediator.Send(new GetPlayerProfileQuery(playerId), cancellationToken);
        return Ok(profile);
    }

    /// <summary>Oyuncunun kulüp kariyerini, transferlerini ve milli takım geçmişini getirir.</summary>
    [HttpGet("{playerId}/career")]
    [ProducesResponseType(typeof(WhoPlayed.Application.Players.Dtos.PlayerCareerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCareer(string playerId, CancellationToken cancellationToken)
    {
        var career = await _mediator.Send(new GetPlayerCareerQuery(playerId), cancellationToken);
        return Ok(career);
    }

    /// <summary>Oyuncunun sezon, kulüp ve turnuva istatistiklerini getirir.</summary>
    [HttpGet("{playerId}/stats")]
    [ProducesResponseType(typeof(WhoPlayed.Application.Players.Dtos.PlayerStatsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStats(string playerId, CancellationToken cancellationToken)
    {
        var stats = await _mediator.Send(new GetPlayerStatsQuery(playerId), cancellationToken);
        return Ok(stats);
    }

    /// <summary>Oyuncunun kupa ve ödüllerini getirir.</summary>
    [HttpGet("{playerId}/achievements")]
    [ProducesResponseType(typeof(WhoPlayed.Application.Players.Dtos.PlayerAchievementsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAchievements(string playerId, CancellationToken cancellationToken)
    {
        var achievements = await _mediator.Send(new GetPlayerAchievementsQuery(playerId), cancellationToken);
        return Ok(achievements);
    }
}
