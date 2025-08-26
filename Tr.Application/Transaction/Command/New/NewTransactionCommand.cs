namespace Tr.Application.Transaction.Command.New;

public record NewTransactionCommand : ICommand<NewTransactionResult>
{
    public Guid Source {get; init; }
    public Guid Destination {get; init; }
    public decimal Amount { get; init; }
    
}