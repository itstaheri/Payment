using Set.Domain.MerchantAggregate.Entities;
using SharedKernel.Repositories;

namespace Set.Domain.MerchantAggregate.Repositories.Read;

public interface IMerchantReadRepository : IReadRepository<Merchant,long>
{
    
}