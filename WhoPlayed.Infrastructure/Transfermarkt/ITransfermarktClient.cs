namespace WhoPlayed.Infrastructure.Transfermarkt;

internal interface ITransfermarktClient
{
    Task<TransfermarktPlayerSearchResponse> SearchPlayersAsync(string name, int page, CancellationToken cancellationToken);

    Task<TransfermarktPlayerProfile?> GetPlayerProfileAsync(string playerId, CancellationToken cancellationToken);

    Task<TransfermarktPlayerTransfersResponse?> GetPlayerTransfersAsync(string playerId, CancellationToken cancellationToken);

    Task<TransfermarktPlayerStatsResponse?> GetPlayerStatsAsync(string playerId, CancellationToken cancellationToken);

    Task<TransfermarktNationalCareerResponse?> GetNationalCareerAsync(string playerId, CancellationToken cancellationToken);

    Task<TransfermarktAchievementsResponse?> GetPlayerAchievementsAsync(string playerId, CancellationToken cancellationToken);

    Task<TransfermarktClubProfile?> GetClubProfileAsync(string clubId, CancellationToken cancellationToken);
}
