using Microsoft.EntityFrameworkCore;

namespace Tr.Infrastrucure.Persistence.Database;

public class TransactionDBContext : DbContext
{
    
    public TransactionDBContext(DbContextOptions<TransactionDBContext> options) : base(options){}


    public DbSet<Transaction> Transactions { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}