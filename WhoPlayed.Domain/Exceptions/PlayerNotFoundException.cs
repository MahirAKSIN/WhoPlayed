namespace WhoPlayed.Domain.Exceptions;

public sealed class PlayerNotFoundException : Exception
{
    public PlayerNotFoundException(string playerId)
        : base($"Oyuncu bulunamadı: {playerId}")
    {
        PlayerId = playerId;
    }

    public string PlayerId { get; }
}
