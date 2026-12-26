using Microsoft.Extensions.DependencyInjection;
using WhoPlayed.Application.Abstractions;
using WhoPlayed.Application.Common;
using WhoPlayed.Application.Game.Commands.CheckLetter;
using WhoPlayed.Application.Game.Commands.GuessPlayer;
using WhoPlayed.Application.Game.Dtos;
using WhoPlayed.Application.Game.Queries.StartGameRound;
using WhoPlayed.Application.Players.Queries.GetPlayerAchievements;
using WhoPlayed.Application.Players.Queries.GetPlayerCareer;
using WhoPlayed.Application.Players.Queries.GetPlayerProfile;
using WhoPlayed.Application.Players.Queries.GetPlayerStats;
using WhoPlayed.Application.Players.Queries.SearchPlayers;

namespace WhoPlayed.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IMediator, Mediator>();
        services.AddScoped<IQueryHandler<SearchPlayersQuery, Players.Dtos.PlayerSearchResponseDto>, SearchPlayersQueryHandler>();
        services.AddScoped<IQueryHandler<GetPlayerProfileQuery, Players.Dtos.PlayerProfileDto>, GetPlayerProfileQueryHandler>();
        services.AddScoped<IQueryHandler<GetPlayerCareerQuery, Players.Dtos.PlayerCareerDto>, GetPlayerCareerQueryHandler>();
        services.AddScoped<IQueryHandler<GetPlayerStatsQuery, Players.Dtos.PlayerStatsDto>, GetPlayerStatsQueryHandler>();
        services.AddScoped<IQueryHandler<GetPlayerAchievementsQuery, Players.Dtos.PlayerAchievementsDto>, GetPlayerAchievementsQueryHandler>();
        services.AddScoped<IQueryHandler<StartGameRoundQuery, GameRoundDto>, StartGameRoundQueryHandler>();
        services.AddScoped<ICommandHandler<GuessPlayerCommand, GuessResultDto>, GuessPlayerCommandHandler>();
        services.AddScoped<ICommandHandler<CheckLetterCommand, LetterCheckResultDto>, CheckLetterCommandHandler>();
        return services;
    }
}
