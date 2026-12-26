using Microsoft.Extensions.DependencyInjection;
using WhoPlayed.Application.Abstractions;

namespace WhoPlayed.Application.Common;

public sealed class Mediator : IMediator
{
    private readonly IServiceProvider _serviceProvider;

    public Mediator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public Task<TResponse> Send<TResponse>(IQuery<TResponse> query, CancellationToken cancellationToken = default)
        => InvokeHandler<TResponse>(
            typeof(IQueryHandler<,>).MakeGenericType(query.GetType(), typeof(TResponse)),
            query,
            cancellationToken);

    public async Task Send(ICommand command, CancellationToken cancellationToken = default)
    {
        var handlerType = typeof(ICommandHandler<>).MakeGenericType(command.GetType());
        var handler = _serviceProvider.GetRequiredService(handlerType);
        var method = handlerType.GetMethod(nameof(ICommandHandler<ICommand>.Handle))
            ?? throw new InvalidOperationException($"Handle metodu bulunamadı: {handlerType.Name}");

        var task = (Task?)method.Invoke(handler, [command, cancellationToken])
            ?? throw new InvalidOperationException("Komut işleyicisi sonuç döndürmedi.");

        await task;
    }

    public Task<TResponse> Send<TResponse>(ICommand<TResponse> command, CancellationToken cancellationToken = default)
        => InvokeHandler<TResponse>(
            typeof(ICommandHandler<,>).MakeGenericType(command.GetType(), typeof(TResponse)),
            command,
            cancellationToken);

    private async Task<TResponse> InvokeHandler<TResponse>(Type handlerType, object request, CancellationToken cancellationToken)
    {
        var handler = _serviceProvider.GetRequiredService(handlerType);
        var method = handlerType.GetMethod("Handle")
            ?? throw new InvalidOperationException($"Handle metodu bulunamadı: {handlerType.Name}");

        var task = (Task<TResponse>?)method.Invoke(handler, [request, cancellationToken])
            ?? throw new InvalidOperationException("İşleyici sonuç döndürmedi.");

        return await task;
    }
}
