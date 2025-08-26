namespace SharedKernal;

public interface IUnitOfWorkBase
{
    Task CommitAsync();
    Task RollbackAsync();
    Task BeginTransactionAsync();

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}