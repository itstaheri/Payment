using SharedKernel;
using Tr.Domain.Transaction;

public class Transaction : AggregateRoot<long>
{
    public Guid SourceAccountId { get; private set; }
    public Guid DestinationAccountId { get; private set; }
    public Money Amount { get; private set; }
    public TransactionStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }

    protected Transaction() {}

    public Transaction(Guid sourceAccountId, Guid destinationAccountId, Money amount)
    {
        SourceAccountId = sourceAccountId;
        DestinationAccountId = destinationAccountId;
        Amount = amount;
        Status = TransactionStatus.Pending;
        CreatedAt = DateTime.UtcNow;

        AddDomainEvent(new TransactionCreatedEvent(this));
    }

    public void MarkCompleted()
    {
        if (Status != TransactionStatus.Pending)
            throw new InvalidOperationException("Only pending transactions can be completed.");

        Status = TransactionStatus.Completed;
    }

    public void MarkFailed()
    {
        if (Status != TransactionStatus.Pending)
            throw new InvalidOperationException("Only pending transactions can be failed.");

        Status = TransactionStatus.Failed;
    }
}