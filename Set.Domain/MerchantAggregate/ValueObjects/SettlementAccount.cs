using SharedKernel;

public class SettlementAccount : ValueObject
{
    public string AccountNumber { get; private set; }
    public string IBAN { get; private set; }
    public string BankName { get; private set; }
    public string AccountHolderName { get; private set; }

    private SettlementAccount() { } // EF Core

    public SettlementAccount(string accountNumber, string iban, string bankName, string accountHolderName)
    {
        if (string.IsNullOrWhiteSpace(accountNumber))
            throw new ArgumentException("Account number is required.", nameof(accountNumber));

        if (string.IsNullOrWhiteSpace(iban))
            throw new ArgumentException("IBAN is required.", nameof(iban));

        AccountNumber = accountNumber;
        IBAN = iban;
        BankName = bankName;
        AccountHolderName = accountHolderName;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return AccountNumber;
        yield return IBAN;
        yield return BankName;
        yield return AccountHolderName;
    }
}