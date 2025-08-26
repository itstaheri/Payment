using Set.Domain.MerchantAggregate.Enums;
using Set.Domain.MerchantAggregate.Events;
using Set.Domain.MerchantAggregate.ValueObjects;
using SharedKernel;

namespace Set.Domain.MerchantAggregate.Entities;

public class Merchant : AggregateRoot<long>
{
    public string Name { get; private set; }
    public Email Email { get; private set; }
    public PhoneNumber Phone { get; private set; }
    public MerchantStatus Status { get; private set; }

    private readonly List<MerchantBankAccount> _bankAccounts = new();
    public IReadOnlyCollection<MerchantBankAccount> BankAccounts => _bankAccounts.AsReadOnly();

    private readonly List<MerchantContact> _contacts = new();
    public IReadOnlyCollection<MerchantContact> Contacts => _contacts.AsReadOnly();

    public Merchant(string name, Email email, PhoneNumber phone)
    {
        Name = name;
        Email = email;
        Phone = phone;
        Status = MerchantStatus.Pending;
        
        AddDomainEvent(new MerchantRegisteredEvent(Id,name,email.Value));
    }

    public void Activate() => Status = MerchantStatus.Active;
    public void Suspend() => Status = MerchantStatus.Suspended;
    public void Deactivate() => Status = MerchantStatus.Deactivated;

    public void AddBankAccount(MerchantBankAccount account) => _bankAccounts.Add(account);
    public void AddContact(MerchantContact contact) => _contacts.Add(contact);
}