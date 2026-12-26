namespace WhoPlayed.Domain.Exceptions;

public sealed class GameRoundNotFoundException : Exception
{
    public GameRoundNotFoundException()
        : base("Oyun turu bulunamadı veya süresi doldu.")
    {
    }
}
