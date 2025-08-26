using SharedKernel.Repositories;

namespace Tr.Domain.Repositories.Read;

public interface ITransactionWriteRepository : IWriteRepository<global::Transaction, long>
{
    
}