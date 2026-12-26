using WhoPlayed.Domain.Entities;

namespace WhoPlayed.Domain.Repositories;

public interface IGameRoundRepository
{
    void Save(GameRound round);

    GameRound? Get(string roundId);
}
