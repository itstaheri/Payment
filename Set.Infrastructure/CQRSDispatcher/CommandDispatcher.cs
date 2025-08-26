using Microsoft.Extensions.DependencyInjection;

namespace Set.Infrastructure.CQRSDispatcher;

public class CommandDispatcher : ICommandDispatcher
{
    private readonly IServiceProvider _serviceProvider;

    public CommandDispatcher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<TRes> DispatchAsync<TCommand,TRes>(TCommand command) where TCommand : ICommand<TRes>
    {
        var handler = _serviceProvider.GetService<ICommandHandler<TCommand,TRes>>();
        if (handler == null)
            throw new InvalidOperationException($"Handler for {typeof(TCommand).Name} not registered.");

        return await handler.HandleAsync(command);
    }
}