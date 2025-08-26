using Set.Domain.MerchantAggregate.Events;
using SharedKernel;

namespace Set.Application.Merchant.EventHandlers;

public class MerchantVerifiedEventHandler : IDomainEventHandler<MerchantVerifiedEvent>
{
    public Task HandleAsync(MerchantVerifiedEvent domainEvent)
    {
        throw new NotImplementedException();
    }
}