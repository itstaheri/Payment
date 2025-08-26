using SharedKernal;
using Tr.Domain.Repositories.Read;
using Tr.Domain.Repositories.Write;

namespace Tr.Application.Interfaces;

public interface IUnitOfWork : IUnitOfWorkBase
{
    ITransactionReadRepository TransactionReadRepository { get; }
    ITransactionWriteRepository TransactionWriteRepository { get; }
    
    
}