using Set.Domain.MerchantAggregate.Events;
using SharedKernel;

namespace Set.Application.Merchant.EventHandlers;

public class MerchantRegisteredEventHandler : IDomainEventHandler<MerchantRegisteredEvent>
{
   

    public Task HandleAsync(MerchantRegisteredEvent domainEvent)
    {
        throw new NotImplementedException();
    }
}