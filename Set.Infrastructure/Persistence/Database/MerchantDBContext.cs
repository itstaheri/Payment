using Microsoft.EntityFrameworkCore;

namespace Set.Infrastructure.Persistence.Database;

public class MerchantDBContext : DbContext
{
    public MerchantDBContext(DbContextOptions<MerchantDBContext> options) : base(options){}
    
    
    
}