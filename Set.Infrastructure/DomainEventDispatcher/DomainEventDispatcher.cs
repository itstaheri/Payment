using SharedKernel;

namespace Set.Infrastructure.DomainEventDispatcher;

public class DomainEventDispatcher : IDomainEventDispatcher
{
    private readonly IServiceProvider _serviceProvider;

    public DomainEventDispatcher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task DispatchAsync(IEnumerable<IDomainEvent> events)
    {
        foreach (var domainEvent in events)
        {
            var handlerType = typeof(IDomainEventHandler<>).MakeGenericType(domainEvent.GetType());
            var handlers = (IEnumerable<object>)_serviceProvider.GetService(typeof(IEnumerable<>).MakeGenericType(handlerType))!;

            foreach (var handler in handlers)
            {
                await ((Task)handler.GetType().GetMethod("HandleAsync")!.Invoke(handler, new object[] { domainEvent })!);
            }
        }
    }
}