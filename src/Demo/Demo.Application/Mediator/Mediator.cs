namespace Demo.Application.Mediator;

public class Mediator(IServiceProvider serviceProvider)
{
    private readonly IServiceProvider _serviceProvider = serviceProvider;

    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        if (cancellationToken.IsCancellationRequested)
            return default;

        await Task.Yield();
        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
        var handler = _serviceProvider.GetService(handlerType);
        if (handler == null)
            throw new InvalidOperationException($"No handler registered for {request.GetType().Name}");

        var resultTask = handlerType
            .GetMethod("Handle")!
            .Invoke(handler, [request, cancellationToken])!;

        return await (Task<TResponse>)resultTask;
    }
}