using SharedKernel;

namespace Tr.Domain.Transaction;

public class TransactionCreatedEvent : IDomainEvent
{
    public global::Transaction Transaction { get; }

    public TransactionCreatedEvent(global::Transaction transaction)
    {
        Transaction = transaction;
    }

    public DateTime OccurredOn { get; }
}
