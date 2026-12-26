using Microsoft.Extensions.Caching.Memory;
using WhoPlayed.Domain.Entities;
using WhoPlayed.Domain.Repositories;

namespace WhoPlayed.Infrastructure.Game;

internal sealed class MemoryGameRoundRepository : IGameRoundRepository
{
    private readonly IMemoryCache _cache;

    public MemoryGameRoundRepository(IMemoryCache cache)
    {
        _cache = cache;
    }

    public void Save(GameRound round)
        => _cache.Set(Key(round.Id), round, round.ExpiresAt);

    public GameRound? Get(string roundId)
        => _cache.TryGetValue(Key(roundId), out GameRound? round) ? round : null;

    private static string Key(string roundId) => $"game-round:{roundId}";
}
