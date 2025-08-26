using SharedKernel;

namespace Set.Domain.MerchantAggregate.Events;
public class MerchantRegisteredEvent : IDomainEvent
{
    public long MerchantId { get; }
    public string Name { get; }
    public string Email { get; }

    public MerchantRegisteredEvent(long merchantId, string name, string email)
    {
        MerchantId = merchantId;
        Name = name;
        Email = email;
    }

    public DateTime OccurredOn { get; }
}