using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using WhoPlayed.Domain.Repositories;
using WhoPlayed.Infrastructure.Game;
using WhoPlayed.Infrastructure.Repositories;
using WhoPlayed.Infrastructure.Transfermarkt;

namespace WhoPlayed.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMemoryCache();
        services.AddSingleton<TransfermarktRequestGate>();
        services.Configure<TransfermarktOptions>(configuration.GetSection(TransfermarktOptions.SectionName));

        services.AddHttpClient<ITransfermarktClient, TransfermarktClient>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<TransfermarktOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(Math.Max(5, options.TimeoutSeconds));
            client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
            client.DefaultRequestHeaders.UserAgent.ParseAdd("WhoPlayed/1.0");
        });

        services.AddScoped<IPlayerRepository, TransfermarktPlayerRepository>();
        services.AddSingleton<IPlayerCatalog, FamousPlayerCatalog>();
        services.AddSingleton<IGameRoundRepository, MemoryGameRoundRepository>();
        return services;
    }
}
