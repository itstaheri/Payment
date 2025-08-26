using Tr.Domain.Repositories.Write;
using Tr.Infrastrucure.Persistence.Database;

namespace Infrastructure.Repositories.Transaction;
public class TransactionReadRepository(TransactionDBContext context) : ReadRepository<global::Transaction,long>(context) , ITransactionReadRepository

{
    
}