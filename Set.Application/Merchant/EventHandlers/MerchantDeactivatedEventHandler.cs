using Set.Domain.MerchantAggregate.Events;
using SharedKernel;

namespace Set.Application.Merchant.EventHandlers;

public class MerchantDeactivatedEventHandler : IDomainEventHandler<MerchantDeactivatedEvent>
{
    public Task HandleAsync(MerchantDeactivatedEvent domainEvent)
    {
        throw new NotImplementedException();
    }
}