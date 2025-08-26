using Set.Domain.MerchantAggregate.Entities;
using SharedKernel.Repositories;

namespace Set.Domain.MerchantAggregate.Repositories.Write;

public interface IMerchantWriteRepository : IWriteRepository<Merchant,long>
{
    
}