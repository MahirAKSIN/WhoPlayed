namespace WhoPlayed.Domain.Exceptions;

public sealed class FootballDataException : Exception
{
    public FootballDataException(int statusCode, string message)
        : base(message)
    {
        StatusCode = statusCode;
    }

    public int StatusCode { get; }
}
