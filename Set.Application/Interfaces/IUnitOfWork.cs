using Set.Domain.MerchantAggregate.Repositories.Read;
using Set.Domain.MerchantAggregate.Repositories.Write;
using SharedKernal;

namespace Set.Application.Interfaces;

public interface IUnitOfWork : IUnitOfWorkBase
{
    IMerchantReadRepository MerchantReadRepository { get; }
    IMerchantWriteRepository MerchantWriteRepository { get; }
}