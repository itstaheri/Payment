
using SharedKernel;
using Tr.Domain.Transaction;

namespace Tr.Application.EventHandlers
{
    public class TransactionCreatedEventHandler : IDomainEventHandler<TransactionCreatedEvent>
    {
        public async Task HandleAsync(TransactionCreatedEvent domainEvent)
        {
            Console.WriteLine($"Transaction created: {domainEvent.Transaction.Id}");
            await Task.CompletedTask;
        }
    }
}