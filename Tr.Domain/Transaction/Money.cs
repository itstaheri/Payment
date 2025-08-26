using SharedKernel;

namespace Tr.Domain.Transaction;

public class Money : ValueObject
{
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = "IRR";

    public Money(decimal amount, string currency = "IRR")
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive.");

        Amount = amount;
        Currency = currency;
    }

    public static Money Zero(string currency = "IRR") => new(0, currency);
    protected override IEnumerable<object> GetEqualityComponents()
    {
        throw new NotImplementedException();
    }
}
