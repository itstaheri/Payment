using SharedKernel.Repositories;

namespace Tr.Domain.Repositories.Write;

public interface ITransactionReadRepository : IReadRepository<global::Transaction,long>
{
    
}