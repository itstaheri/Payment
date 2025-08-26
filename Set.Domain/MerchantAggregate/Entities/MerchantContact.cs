using Set.Domain.MerchantAggregate.ValueObjects;
using SharedKernel;

namespace Set.Domain.MerchantAggregate.Entities;

public class MerchantContact : BaseEntity<long>
{
    public long MerchantId { get; private set; }
    public string Name { get; private set; }
    public Email Email { get; private set; }
    public PhoneNumber Phone { get; private set; }

    public MerchantContact(long merchantId, string name, Email email, PhoneNumber phone)
    {
        MerchantId = merchantId;
        Name = name;
        Email = email;
        Phone = phone;
    }
}