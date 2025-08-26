using Set.Domain.MerchantAggregate.Events;
using SharedKernel;

namespace Set.Application.Merchant.EventHandlers;

public class MerchantReactivatedEventHandler : IDomainEventHandler<MerchantReactivatedEvent>
{
    public Task HandleAsync(MerchantReactivatedEvent domainEvent)
    {
        throw new NotImplementedException();
    }
}