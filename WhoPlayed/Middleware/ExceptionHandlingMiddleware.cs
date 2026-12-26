using WhoPlayed.Domain.Exceptions;

namespace WhoPlayed.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException exception)
        {
            await WriteAsync(context, StatusCodes.Status400BadRequest, exception.Message);
        }
        catch (PlayerNotFoundException)
        {
            await WriteAsync(context, StatusCodes.Status404NotFound, "Oyuncu bulunamadı.");
        }
        catch (GameRoundNotFoundException exception)
        {
            await WriteAsync(context, StatusCodes.Status404NotFound, exception.Message);
        }
        catch (FootballDataException exception)
        {
            if (exception.StatusCode == StatusCodes.Status404NotFound)
            {
                await WriteAsync(context, StatusCodes.Status404NotFound, "Oyuncu bulunamadı.");
                return;
            }

            if (exception.StatusCode == StatusCodes.Status429TooManyRequests)
            {
                await WriteAsync(
                    context,
                    StatusCodes.Status429TooManyRequests,
                    "Dış API istek limiti aşıldı. Kısa süre sonra tekrar deneyin.");
                return;
            }

            if (exception.StatusCode == StatusCodes.Status503ServiceUnavailable)
            {
                await WriteAsync(context, StatusCodes.Status503ServiceUnavailable, exception.Message);
                return;
            }

            _logger.LogWarning(exception, "Dış futbol veri kaynağı hata döndü.");
            await WriteAsync(context, StatusCodes.Status502BadGateway, "Futbolcu verisi şu anda alınamadı.");
        }
    }

    private static async Task WriteAsync(HttpContext context, int statusCode, string message)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { message });
    }
}
