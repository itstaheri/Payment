using Grpc.Core;
using Tr.Application.Transaction.Command.New;

namespace Tr.Endpoint.Grpc.Services;

public class TransactionRpcService( ICommandDispatcher commandDispatcher) : Transaction.TransactionBase
{
    
    public override async Task<NewTransactionRes> NewTransaction(NewTransactionReq request, ServerCallContext context)
    {
        var res = await commandDispatcher.DispatchAsync<NewTransactionCommand,NewTransactionResult>(new NewTransactionCommand
        {
            Destination = Guid.Parse(request.Destination),
            Amount = Convert.ToDecimal(request.Amount),
            Source=Guid.Parse(request.Source)
        });

        return new NewTransactionRes
        {
            Id = res.Id,
        };
    }
}