using WhoPlayed.Domain.Entities;

namespace WhoPlayed.Domain.Repositories;

public interface IPlayerRepository
{
    Task<PlayerSearchPage> SearchAsync(string name, int page, CancellationToken cancellationToken);

    Task<Player?> GetByIdAsync(string playerId, CancellationToken cancellationToken);

    Task<PlayerCareerSnapshot?> GetCareerSnapshotAsync(string playerId, CancellationToken cancellationToken);

    Task<IReadOnlyList<PlayerStatLine>?> GetStatLinesAsync(string playerId, CancellationToken cancellationToken);

    Task<PlayerAchievements?> GetAchievementsAsync(string playerId, CancellationToken cancellationToken);
}
