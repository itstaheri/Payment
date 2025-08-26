using Set.Domain.MerchantAggregate.Enums;

namespace Set.Domain.MerchantAggregate.Entities;

public class MerchantSettlementConfig
{
    public long MerchantId { get; private set; }
    public SettlementType Type { get; private set; }
    public TimeSpan? SettlementTime { get; private set; } 

    public MerchantSettlementConfig(long merchantId, SettlementType type, TimeSpan? settlementTime = null)
    {
        MerchantId = merchantId;
        Type = type;
        SettlementTime = settlementTime;
    }
}