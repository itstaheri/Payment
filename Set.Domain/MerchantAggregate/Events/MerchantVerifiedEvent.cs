using SharedKernel;

namespace Set.Domain.MerchantAggregate.Events;

public class MerchantVerifiedEvent : IDomainEvent
{
    public long MerchantId { get; }

    public MerchantVerifiedEvent(long merchantId)
    {
        MerchantId = merchantId;
    }

    public DateTime OccurredOn { get; }
}