using Infrastructure.Repositories.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Tr.Application.Interfaces;
using Tr.Domain.Repositories.Read;
using Tr.Domain.Repositories.Write;
using Tr.Infrastrucure.Persistence.Database;

namespace Tr.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TransactionDBContext _dbContext;
        private IDbContextTransaction? _transaction;

        public ITransactionReadRepository TransactionReadRepository { get; }
        public ITransactionWriteRepository TransactionWriteRepository { get; }

        public UnitOfWork(TransactionDBContext dbContext)
        {
            _dbContext = dbContext;

            TransactionReadRepository = new TransactionReadRepository(_dbContext);
            TransactionWriteRepository = new TransactionWriteRepository(_dbContext);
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
    }
}