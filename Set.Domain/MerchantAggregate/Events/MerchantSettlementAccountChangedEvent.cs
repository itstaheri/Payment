using SharedKernel;

namespace Set.Domain.MerchantAggregate.Events;

public class MerchantSettlementAccountChangedEvent : IDomainEvent
{
    public long MerchantId { get; }
    public SettlementAccount NewAccount { get; }

    public MerchantSettlementAccountChangedEvent(long merchantId, SettlementAccount newAccount)
    {
        MerchantId = merchantId;
        NewAccount = newAccount;
    }

    public DateTime OccurredOn { get; }
}