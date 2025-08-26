using SharedKernel;

namespace Set.Domain.MerchantAggregate.Events;
public class MerchantDeactivatedEvent : IDomainEvent
{
    public long MerchantId { get; }
    public string Reason { get; }

    public MerchantDeactivatedEvent(long merchantId, string reason)
    {
        MerchantId = merchantId;
        Reason = reason;
    }

    public DateTime OccurredOn { get; }
}