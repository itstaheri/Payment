using SharedKernel;

namespace Set.Domain.MerchantAggregate.ValueObjects;

public class BankAccountNumber : ValueObject
{
    public string Value { get; }

    public BankAccountNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length < 10)
            throw new ArgumentException("Invalid bank account number");

        Value = value;
    }

    public override string ToString() => Value;
    protected override IEnumerable<object> GetEqualityComponents()
    {
        throw new NotImplementedException();
    }
}