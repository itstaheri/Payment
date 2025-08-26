using Microsoft.Extensions.DependencyInjection;

namespace Set.Infrastructure.CQRSDispatcher;

public class QueryDispatcher : IQueryDispatcher
{
    private readonly IServiceProvider _serviceProvider;

    public QueryDispatcher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<TResult> DispatchAsync<TQuery, TResult>(TQuery query) where TQuery : IQuery<TResult>
    {
        var handler = _serviceProvider.GetService<IQueryHandler<TQuery, TResult>>();
        if (handler == null)
            throw new InvalidOperationException($"Handler for {typeof(TQuery).Name} not registered.");

        return await handler.HandleAsync(query);
    }
}