using Set.Domain.MerchantAggregate.ValueObjects;
using SharedKernel;

namespace Set.Domain.MerchantAggregate.Entities;

public class MerchantBankAccount : BaseEntity<long>
{
    public long MerchantId { get; private set; }
    public BankAccountNumber AccountNumber { get; private set; }
    public string BankName { get; private set; }
    public bool IsDefault { get; private set; }

    public MerchantBankAccount(long merchantId, BankAccountNumber accountNumber, string bankName, bool isDefault = false)
    {
        MerchantId = merchantId;
        AccountNumber = accountNumber;
        BankName = bankName;
        IsDefault = isDefault;
    }

}