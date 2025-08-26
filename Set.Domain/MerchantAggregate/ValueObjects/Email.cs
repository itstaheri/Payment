using SharedKernel;

namespace Set.Domain.MerchantAggregate.ValueObjects;


public class Email : ValueObject
{
    public string Value { get; }

    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !value.Contains("@"))
            throw new ArgumentException("Invalid email address");

        Value = value;
    }

    public override string ToString() => Value;
    protected override IEnumerable<object> GetEqualityComponents()
    {
        throw new NotImplementedException();
    }
}