using Set.Domain.MerchantAggregate.Events;
using SharedKernel;

namespace Set.Application.Merchant.EventHandlers;

public class MerchantSettlementAccountChangedEventHandler : IDomainEventHandler<MerchantSettlementAccountChangedEvent>
{
    public Task HandleAsync(MerchantSettlementAccountChangedEvent domainEvent)
    {
        throw new NotImplementedException();
    }
}