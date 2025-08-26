using Microsoft.EntityFrameworkCore.Storage;
using Set.Application.Interfaces;
using Set.Domain.MerchantAggregate.Repositories.Read;
using Set.Domain.MerchantAggregate.Repositories.Write;
using Set.Infrastructure.Persistence.Database;
using Set.Infrastructure.Repositories;
using Set.Infrastructure.Repositories.Read;
using Set.Infrastructure.Repositories.Write;

namespace Set.Infrastructure.InterfaceImp;


public class UnitOfWork : IUnitOfWork
{
    private readonly MerchantDBContext _dbContext;
    private IDbContextTransaction? _transaction;
    public UnitOfWork(MerchantDBContext merchantDBContext)
    {
        _dbContext = merchantDBContext;
        MerchantReadRepository = new MerchantReadRepository(merchantDBContext);
        MerchantWriteRepository = new MerchantWriteRepository(merchantDBContext);
        
    }
    public async Task BeginTransactionAsync()
    {
        if (_transaction != null) return;

        _transaction = await _dbContext.Database.BeginTransactionAsync();
    }

    public async Task CommitAsync()
    {
        if (_transaction == null)
            throw new InvalidOperationException("No transaction started.");

        await _dbContext.SaveChangesAsync();
        await _transaction.CommitAsync();
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    public async Task RollbackAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public IMerchantReadRepository MerchantReadRepository { get; }
    public IMerchantWriteRepository MerchantWriteRepository { get; }
}