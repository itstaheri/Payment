using Microsoft.EntityFrameworkCore;
using Set.Domain.MerchantAggregate.Entities;
using Set.Domain.MerchantAggregate.Repositories.Read;
using Set.Infrastructure.Persistence.Database;

namespace Set.Infrastructure.Repositories.Read;

public class MerchantReadRepository : ReadRepository<Merchant,long> ,IMerchantReadRepository
{
    public MerchantReadRepository(MerchantDBContext context) : base(context)
    {
    }
}