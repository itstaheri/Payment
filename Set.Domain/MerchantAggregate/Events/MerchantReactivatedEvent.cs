using SharedKernel;

namespace Set.Domain.MerchantAggregate.Events;

public class MerchantReactivatedEvent : IDomainEvent
{
    public long MerchantId { get; }

    public MerchantReactivatedEvent(long merchantId)
    {
        MerchantId = merchantId;
    }
    public DateTime OccurredOn { get; }
}