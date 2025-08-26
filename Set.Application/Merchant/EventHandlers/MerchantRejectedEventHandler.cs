using Set.Domain.MerchantAggregate.Events;
using SharedKernel;

namespace Set.Application.Merchant.EventHandlers;

public class MerchantRejectedEventHandler : IDomainEventHandler<MerchantRejectedEvent>
{
    public Task HandleAsync(MerchantRejectedEvent domainEvent)
    {
        throw new NotImplementedException();
    }
}