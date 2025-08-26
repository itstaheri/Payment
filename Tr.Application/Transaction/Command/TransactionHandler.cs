using SharedKernel;
using Tr.Application.Interfaces;
using Tr.Application.Transaction.Command.New;
using Tr.Domain.Transaction;

namespace Tr.Application.Transaction.Command;

public class TransactionHandler(IUnitOfWork uow,IDomainEventDispatcher dispatcher) : ICommandHandler<NewTransactionCommand,NewTransactionResult>
{
    public async Task<NewTransactionResult> HandleAsync(NewTransactionCommand command,CancellationToken cancellationToken = default)
    {
       
        var transaction = new global::Transaction(command.Source, command.Destination, new Money(command.Amount));
        
        var res = await uow.TransactionWriteRepository.AddAsync(transaction);
        
        await uow.SaveChangesAsync(cancellationToken);

        await dispatcher.DispatchAsync(transaction.DomainEvents);
        transaction.ClearDomainEvents();
        
        return new NewTransactionResult(res.Id);
        
    }
}