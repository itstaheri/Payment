using Set.Domain.MerchantAggregate.Entities;
using Set.Domain.MerchantAggregate.Repositories.Write;
using Set.Infrastructure.Persistence.Database;

namespace Set.Infrastructure.Repositories.Write;

public class MerchantWriteRepository : WriteRepository<Merchant,long>, IMerchantWriteRepository
{
    public MerchantWriteRepository(MerchantDBContext context) : base(context)
    {
    }
}