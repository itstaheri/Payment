using SharedKernel;

namespace Set.Domain.MerchantAggregate.Events;

public class MerchantRejectedEvent : IDomainEvent
{
    public long MerchantId { get; }
    public string Reason { get; }

    public MerchantRejectedEvent(long merchantId, string reason)
    {
        MerchantId = merchantId;
        Reason = reason;
    }

    public DateTime OccurredOn { get; }
}